using Vlbs.Protocol;
using Xunit;

namespace Vlbs.Tests
{
    public class RoomSnapshotDeliveryIntegrationTests
    {
        [Fact]
        public void Join_IntoEmptyRoom_HasNoSnapshot_WithState_SendsSnapshotAfterResponse()
        {
            using TestServer server = TestServer.Start(withRooms: true);
            using TestClient first = RoomUdp.Connect(server.Port);
            using TestClient second = RoomUdp.Connect(server.Port);
            using TestClient third = RoomUdp.Connect(server.Port);
            VlbsProfile firstProfile = RoomUdp.Register(first, "first", "Первый");
            VlbsProfile secondProfile = RoomUdp.Register(second, "second", "Второй");
            VlbsProfile thirdProfile = RoomUdp.Register(third, "third", "Третий");

            VlbsRoomResponse created = RoomUdp.Send(
                first, VlbsRoomAction.Create, settings: RoomUdp.Settings("Комната"));
            Assert.True(created.Ok, "create failed: " + created.ErrorCode);
            int roomId = created.Room.Summary.RoomId;
            RoomUdp.Drain(first);
            RoomUdp.Drain(second);
            RoomUdp.Drain(third);

            VlbsRoomResponse joined = RoomUdp.Send(
                second, VlbsRoomAction.Join, roomName: "Комната");
            Assert.True(joined.Ok, "join failed: " + joined.ErrorCode);
            RoomUdp.ExpectNoPacket(second, 300);
            RoomUdp.Drain(first);
            RoomUdp.Drain(second);

            byte[] cached = PropsPayload.Cacheable(
                1, PropsPayload.ByteKey(9, PropsPayload.ByteValue(4)));
            RoomUdp.SendRelay(first, roomId, 200, cached);
            Assert.Equal(200u, (uint)RoomUdp.ExpectRelayEvent(second).EventCode);

            VlbsRoomResponse thirdJoined = RoomUdp.Send(
                third, VlbsRoomAction.Join, roomName: "Комната");
            Assert.True(thirdJoined.Ok, "third join failed: " + thirdJoined.ErrorCode);
            SnapshotChunks snapshot = SnapshotTestSupport.Collect(third);
            Assert.Equal(roomId, snapshot.First.RoomId);
            Assert.Equal(1u, snapshot.First.Seq);

            VlbsReader reader = new VlbsReader(snapshot.Data);
            Assert.Equal(2, reader.ReadByte());
            SnapshotTestSupport.SkipProperties(reader);
            Assert.Equal(3, reader.ReadUInt16());
            AssertMemberProps(reader, firstProfile.AccountId, "Первый", true, true, new byte[0]);
            AssertMemberProps(
                reader, secondProfile.AccountId, "Второй", true, false, new byte[0]);
            AssertMemberProps(
                reader, thirdProfile.AccountId, "Третий", true, false, new byte[0]);
            Assert.Equal(1, reader.ReadUInt16());
            AssertEvent(reader, 1u, (int)firstProfile.AccountId, 200, cached);
            reader.EnsureEnded();
        }

        [Fact]
        public void Reconnect_IntoRoomWithState_KeepsPropsAndSendsSnapshotAfterSyncAndListPush()
        {
            using TestServer server = TestServer.Start(withRooms: true, roomGraceSeconds: 30);
            using TestClient owner = RoomUdp.Connect(server.Port);
            using TestClient guest = RoomUdp.Connect(server.Port);
            VlbsProfile ownerProfile = RoomUdp.Register(owner, "owner", "Владелец");
            VlbsProfile guestProfile = RoomUdp.Register(guest, "guest", "Гость");

            VlbsRoomDetail room = RoomUdp.CreateRoom(owner, "Возврат");
            int roomId = room.Summary.RoomId;
            RoomUdp.ExpectListPush(guest);
            RoomUdp.Drain(guest);
            Assert.True(RoomUdp.Join(guest, "Возврат").Ok);
            RoomUdp.Drain(owner);
            RoomUdp.Drain(guest);

            byte[] guestProps = PropsPayload.Props(
                PropsPayload.StringKey("t", PropsPayload.ByteValue(1)),
                PropsPayload.ByteKey(77, PropsPayload.IntValue(555)));
            RoomUdp.SendRelay(
                guest, roomId, 249,
                PropsPayload.InternalProps(
                    SnapshotTestSupport.ActorFromAccount(guestProfile.AccountId), guestProps));
            Assert.Equal((byte)249, RoomUdp.ExpectRelayEvent(owner).EventCode);

            guest.Dispose();
            Assert.Equal((byte)VlbsRoomSyncEvent.Updated, RoomUdp.ExpectSync(owner).Event);
            RoomUdp.Drain(owner);

            VlbsRoomResponse offlineResync = RoomUdp.Resync(owner, roomId);
            Assert.True(offlineResync.Ok, "resync failed: " + offlineResync.ErrorCode);
            SnapshotChunks offlineSnapshot = SnapshotTestSupport.Collect(owner);
            VlbsReader offlineReader = new VlbsReader(offlineSnapshot.Data);
            Assert.Equal(2, offlineReader.ReadByte());
            SnapshotTestSupport.SkipProperties(offlineReader);
            Assert.Equal(2, offlineReader.ReadUInt16());
            AssertMemberProps(
                offlineReader, ownerProfile.AccountId, "Владелец", true, true, new byte[0]);
            AssertMemberProps(
                offlineReader, guestProfile.AccountId, "Гость", false, false, guestProps);
            Assert.Equal(0, offlineReader.ReadUInt16());
            offlineReader.EnsureEnded();

            using TestClient reconnected = RoomUdp.Connect(server.Port);
            VlbsProfile profile = RoomUdp.Login(reconnected, "guest");
            Assert.Equal(guestProfile.AccountId, profile.AccountId);
            VlbsRoomSync restored = RoomUdp.ExpectSync(reconnected);
            Assert.Equal(roomId, restored.RoomId);
            Assert.Equal(2, restored.Room.Summary.OnlineCount);
            RoomUdp.ExpectListPush(reconnected);
            SnapshotChunks snapshot = SnapshotTestSupport.Collect(reconnected);
            Assert.Equal(roomId, snapshot.First.RoomId);

            VlbsReader reader = new VlbsReader(snapshot.Data);
            Assert.Equal(2, reader.ReadByte());
            SnapshotTestSupport.SkipProperties(reader);
            Assert.Equal(2, reader.ReadUInt16());
            AssertMemberProps(
                reader, ownerProfile.AccountId, "Владелец", true, true, new byte[0]);
            AssertMemberProps(
                reader, guestProfile.AccountId, "Гость", true, false, guestProps);
            Assert.Equal(0, reader.ReadUInt16());
            reader.EnsureEnded();
            RoomUdp.Drain(owner);
        }

        [Fact]
        public void CacheBuffer_StoresOnlyBroadcastEventsWith247InRoot()
        {
            using RelayFixture fixture = new RelayFixture(2);
            int roomId = fixture.RoomId;
            VlbsProfile first = fixture.Profiles[0];
            VlbsProfile second = fixture.Profiles[1];
            byte[] cached200 = PropsPayload.Cacheable(
                1, PropsPayload.ByteKey(9, PropsPayload.ByteValue(4)));
            byte[] cached203 = PropsPayload.Cacheable(
                1, PropsPayload.ByteKey(5, PropsPayload.ByteValue(6)));
            byte[] memberProps = PropsPayload.Props(
                PropsPayload.ByteKey(77, PropsPayload.ByteValue(1)));

            RoomUdp.SendRelay(fixture.Clients[0], roomId, 200, new byte[] { 1, 2, 3 });
            RoomUdp.SendRelay(fixture.Clients[0], roomId, 200, cached200);
            RoomUdp.SendRelay(
                fixture.Clients[0], roomId, 201,
                PropsPayload.Props(PropsPayload.ByteKey(9, PropsPayload.ByteValue(1))),
                channel: 0);
            RoomUdp.SendRelay(
                fixture.Clients[0], roomId, 202, PropsPayload.Cacheable(1),
                targetActor: (int)second.AccountId);
            RoomUdp.SendRelay(fixture.Clients[0], roomId, 203, cached203);
            RoomUdp.SendRelay(
                fixture.Clients[0], roomId, 249,
                PropsPayload.InternalProps(
                    SnapshotTestSupport.ActorFromAccount(first.AccountId), memberProps));
            RoomUdp.SendRelay(fixture.Clients[0], roomId, 200, PropsPayload.Cacheable(0));
            for (int i = 0; i < 7; i++)
            {
                RoomUdp.ExpectRelayEvent(fixture.Clients[1]);
            }
            RoomUdp.Drain(fixture.Clients[0]);

            VlbsRoomResponse resync = RoomUdp.Resync(fixture.Clients[1], roomId);
            Assert.True(resync.Ok, "resync failed: " + resync.ErrorCode);
            SnapshotChunks snapshot = SnapshotTestSupport.Collect(fixture.Clients[1]);
            Assert.Equal(7u, snapshot.First.Seq);

            VlbsReader reader = new VlbsReader(snapshot.Data);
            Assert.Equal(2, reader.ReadByte());
            SnapshotTestSupport.SkipProperties(reader);
            Assert.Equal(2, reader.ReadUInt16());
            AssertMemberProps(
                reader, first.AccountId, "Игрок1", true, true, memberProps);
            AssertMemberProps(
                reader, second.AccountId, "Игрок2", true, false, new byte[0]);
            Assert.Equal(2, reader.ReadUInt16());
            AssertEvent(reader, 2u, (int)first.AccountId, 200, cached200);
            AssertEvent(reader, 5u, (int)first.AccountId, 203, cached203);
            reader.EnsureEnded();
        }

        [Fact]
        public void MasterChanged208_IsDeliveredLive_ButNotBufferedInSnapshot()
        {
            using RelayFixture fixture = new RelayFixture(2);
            int roomId = fixture.RoomId;
            VlbsProfile second = fixture.Profiles[1];

            VlbsRoomResponse transferred = RoomUdp.TransferMaster(
                fixture.Clients[0], roomId, second.AccountId);
            Assert.True(transferred.Ok, "transfer failed: " + transferred.ErrorCode);
            VlbsRelayEvent toMaster = RoomUdp.ExpectRelayEvent(fixture.Clients[0]);
            Assert.Equal(1u, toMaster.Seq);
            Assert.Equal((byte)208, toMaster.EventCode);
            RoomUdp.Drain(fixture.Clients[0]);

            VlbsRoomSync sync = RoomUdp.ExpectSync(fixture.Clients[1]);
            Assert.Equal((byte)VlbsRoomSyncEvent.Updated, sync.Event);
            VlbsRelayEvent toNewMaster = RoomUdp.ExpectRelayEvent(fixture.Clients[1]);
            Assert.Equal(1u, toNewMaster.Seq);
            Assert.Equal((byte)208, toNewMaster.EventCode);
            RoomUdp.ExpectListPush(fixture.Clients[1]);

            VlbsRoomResponse resync = RoomUdp.Resync(fixture.Clients[1], roomId);
            Assert.True(resync.Ok, "resync failed: " + resync.ErrorCode);
            SnapshotChunks snapshot = SnapshotTestSupport.Collect(fixture.Clients[1]);
            Assert.Equal(1u, snapshot.First.Seq);

            VlbsReader reader = new VlbsReader(snapshot.Data);
            Assert.Equal(2, reader.ReadByte());
            SnapshotTestSupport.SkipProperties(reader);
            Assert.Equal(2, reader.ReadUInt16());
            AssertMemberProps(
                reader, fixture.Profiles[0].AccountId, "Игрок1", true, false, new byte[0]);
            AssertMemberProps(
                reader, second.AccountId, "Игрок2", true, true, new byte[0]);
            Assert.Equal(0, reader.ReadUInt16());
            reader.EnsureEnded();
        }

        private static void AssertMemberProps(
            VlbsReader reader, long accountId, string name, bool online, bool isMaster,
            byte[] props)
        {
            Assert.Equal((int)accountId, reader.ReadInt32());
            Assert.Equal(name, reader.ReadString());
            Assert.Equal(online, reader.ReadBool());
            Assert.Equal(isMaster, reader.ReadBool());
            Assert.Equal(props, reader.ReadBytes(VlbsConstants.MaxEventBytes));
        }

        private static void AssertEvent(
            VlbsReader reader, uint seq, int senderActor, byte eventCode, byte[] payload)
        {
            Assert.Equal(seq, reader.ReadUInt32());
            Assert.Equal(senderActor, reader.ReadInt32());
            Assert.Equal(eventCode, reader.ReadByte());
            Assert.Equal(0, reader.ReadByte());
            Assert.Equal(0, reader.ReadInt32());
            Assert.Equal(payload, reader.ReadBytes(VlbsConstants.MaxEventBytes));
        }
    }
}
