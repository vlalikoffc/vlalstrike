using System;
using Vlbs.Protocol;
using Xunit;

namespace Vlbs.Tests
{
    public class RoomMasterIntegrationTests
    {
        [Fact]
        public void SetMap_UpdatesOnlyMapFieldsAndBroadcastsSync()
        {
            using TestServer server = TestServer.Start(withRooms: true);
            using TestClient first = RoomUdp.Connect(server.Port);
            using TestClient second = RoomUdp.Connect(server.Port);
            VlbsProfile firstProfile = RoomUdp.Register(first, "first", "Первый");
            RoomUdp.Register(second, "second", "Второй");

            VlbsRoomSettings settings = RoomUdp.Settings(
                "Карта", 0, "Office", 12, previousMap: "Dust 2", nextMap: "Mirage",
                of: true, ml: 3, c1: new[] { 5 }, c2: 9, c3: "bundle://u");
            VlbsRoomResponse created = RoomUdp.Send(first, VlbsRoomAction.Create, settings: settings);
            Assert.True(created.Ok, "create failed: " + created.ErrorCode);
            int roomId = created.Room.Summary.RoomId;
            Assert.True(RoomUdp.Join(second, "Карта").Ok);
            RoomUdp.Drain(first);
            RoomUdp.Drain(second);

            VlbsRoomResponse updated = RoomUdp.SetMap(first, roomId, "District", "Office", "Villa");
            Assert.True(updated.Ok, "set map failed: " + updated.ErrorCode);
            VlbsRoomSummary summary = updated.Room.Summary;
            Assert.Equal("District", summary.Map);
            Assert.Equal("Office", summary.PreviousMap);
            Assert.Equal("Villa", summary.NextMap);
            Assert.True(summary.Of);
            Assert.Equal(3, summary.Ml);
            Assert.Equal(new[] { 5 }, summary.C1);
            Assert.Equal(9, summary.C2);
            Assert.Equal("bundle://u", summary.C3);
            Assert.Equal(firstProfile.AccountId, summary.MasterAccountId);
            RoomUdp.Drain(first);

            VlbsRoomSync sync = RoomUdp.ExpectSync(second);
            Assert.Equal((byte)VlbsRoomSyncEvent.Updated, sync.Event);
            Assert.Equal("District", sync.Room.Summary.Map);
            Assert.Equal("Office", sync.Room.Summary.PreviousMap);
            Assert.Equal("Villa", sync.Room.Summary.NextMap);
            Assert.True(sync.Room.Summary.Of);
            Assert.Equal(3, sync.Room.Summary.Ml);
            VlbsRoomListPush push = RoomUdp.ExpectListPush(second);
            Assert.Equal("District", push.Room.Map);
            Assert.Equal("Villa", push.Room.NextMap);
        }

        [Fact]
        public void SetMap_ValidatesMembershipMasterAndMapName()
        {
            using RelayFixture fixture = new RelayFixture(2);
            using TestClient outsider = RoomUdp.Connect(fixture.Server.Port);
            RoomUdp.Register(outsider, "outsider", "Чужой");

            Assert.Equal(VlbsErrorCode.NotRoomMaster, RoomUdp.SetMap(
                fixture.Clients[1], fixture.RoomId, "Office").ErrorCode);
            Assert.Equal(VlbsErrorCode.NotInRoom, RoomUdp.SetMap(
                outsider, fixture.RoomId, "Office").ErrorCode);
            Assert.Equal(VlbsErrorCode.RoomNotFound, RoomUdp.SetMap(
                fixture.Clients[0], fixture.RoomId + 100, "Office").ErrorCode);
            Assert.Equal(VlbsErrorCode.InvalidRoomSettings, RoomUdp.SetMap(
                fixture.Clients[0], fixture.RoomId, "   ").ErrorCode);
            Assert.Equal(VlbsErrorCode.InvalidRoomSettings, RoomUdp.SetMap(
                fixture.Clients[0], fixture.RoomId, "Office", "Bad\nMap").ErrorCode);
            RoomUdp.ExpectNoPacket(fixture.Clients[1], 250);
        }

        [Fact]
        public void TransferMaster_NotifiesSync208AndListPush()
        {
            using RelayFixture fixture = new RelayFixture(3);
            VlbsProfile first = fixture.Profiles[0];
            VlbsProfile second = fixture.Profiles[1];
            using TestClient outsider = RoomUdp.Connect(fixture.Server.Port);
            RoomUdp.Register(outsider, "outsider", "Чужой");

            Assert.Equal(VlbsErrorCode.NotRoomMaster, RoomUdp.TransferMaster(
                fixture.Clients[1], fixture.RoomId, first.AccountId).ErrorCode);
            Assert.Equal(VlbsErrorCode.NotInRoom, RoomUdp.TransferMaster(
                outsider, fixture.RoomId, first.AccountId).ErrorCode);
            Assert.Equal(VlbsErrorCode.RoomNotFound, RoomUdp.TransferMaster(
                fixture.Clients[0], fixture.RoomId + 100, second.AccountId).ErrorCode);
            Assert.Equal(VlbsErrorCode.PlayerNotFound, RoomUdp.TransferMaster(
                fixture.Clients[0], fixture.RoomId, 999999).ErrorCode);
            Assert.Equal(VlbsErrorCode.PlayerNotFound, RoomUdp.TransferMaster(
                fixture.Clients[0], fixture.RoomId, 0).ErrorCode);
            Assert.Equal(VlbsErrorCode.NotAllowed, RoomUdp.TransferMaster(
                fixture.Clients[0], fixture.RoomId, first.AccountId).ErrorCode);
            RoomUdp.ExpectNoPacket(fixture.Clients[1], 250);
            RoomUdp.ExpectNoPacket(fixture.Clients[2], 250);

            VlbsRoomResponse transferred = RoomUdp.TransferMaster(
                fixture.Clients[0], fixture.RoomId, second.AccountId);
            Assert.True(transferred.Ok, "transfer failed: " + transferred.ErrorCode);
            Assert.Equal((int)second.AccountId, transferred.Room.Summary.MasterAccountId);
            AssertMasterEvent(RoomUdp.ExpectRelayEvent(fixture.Clients[0]), 1u, second.AccountId);
            RoomUdp.Drain(fixture.Clients[0]);

            ExpectUpdatedWithMaster(fixture.Clients[1], second.AccountId, 1u);
            ExpectUpdatedWithMaster(fixture.Clients[2], second.AccountId, 1u);
        }

        [Fact]
        public void MasterLeave_PublishesSync208AndListPush()
        {
            using RelayFixture fixture = new RelayFixture(2);
            VlbsProfile second = fixture.Profiles[1];
            VlbsRoomResponse left = RoomUdp.Leave(fixture.Clients[0], fixture.RoomId);
            Assert.True(left.Ok);

            VlbsRoomSync sync = RoomUdp.ExpectSync(fixture.Clients[1]);
            Assert.Equal((byte)VlbsRoomSyncEvent.Updated, sync.Event);
            Assert.Equal((int)second.AccountId, sync.Room.Summary.MasterAccountId);
            Assert.Equal(1, sync.Room.Summary.PlayerCount);
            Assert.True(sync.Room.Players[0].IsMaster);
            AssertMasterEvent(RoomUdp.ExpectRelayEvent(fixture.Clients[1]), 1u, second.AccountId);
            VlbsRoomListPush push = RoomUdp.ExpectListPush(fixture.Clients[1]);
            Assert.Equal((byte)VlbsRoomListChange.Upsert, push.Change);
            Assert.Equal(1, push.Room.PlayerCount);
        }

        [Fact]
        public void MasterDisconnectWithGrace_PublishesSync208AndListPush()
        {
            using RelayFixture fixture = new RelayFixture(2, roomGraceSeconds: 30);
            VlbsProfile second = fixture.Profiles[1];
            fixture.Clients[0].Dispose();

            VlbsRoomSync sync = RoomUdp.ExpectSync(fixture.Clients[1], 5000);
            Assert.Equal((byte)VlbsRoomSyncEvent.Updated, sync.Event);
            Assert.Equal((int)second.AccountId, sync.Room.Summary.MasterAccountId);
            Assert.Equal(2, sync.Room.Summary.PlayerCount);
            Assert.Equal(1, sync.Room.Summary.OnlineCount);
            AssertMasterEvent(RoomUdp.ExpectRelayEvent(fixture.Clients[1]), 1u, second.AccountId);
            Assert.Equal((byte)VlbsRoomListChange.Upsert,
                RoomUdp.ExpectListPush(fixture.Clients[1]).Change);
        }

        [Fact]
        public void MasterDisconnectWithGraceZero_PublishesSync208AndListPush()
        {
            using RelayFixture fixture = new RelayFixture(2, roomGraceSeconds: 0);
            VlbsProfile second = fixture.Profiles[1];
            fixture.Clients[0].Dispose();

            VlbsRoomSync sync = RoomUdp.ExpectSync(fixture.Clients[1], 5000);
            Assert.Equal((byte)VlbsRoomSyncEvent.Updated, sync.Event);
            Assert.Equal((int)second.AccountId, sync.Room.Summary.MasterAccountId);
            Assert.Equal(1, sync.Room.Summary.PlayerCount);
            AssertMasterEvent(RoomUdp.ExpectRelayEvent(fixture.Clients[1]), 1u, second.AccountId);
            Assert.Equal((byte)VlbsRoomListChange.Upsert,
                RoomUdp.ExpectListPush(fixture.Clients[1]).Change);
        }

        [Fact]
        public void OfflineMemberGraceAndExpiry_DoNotPublishMasterEvent()
        {
            using RelayFixture fixture = new RelayFixture(3, roomGraceSeconds: 30);
            VlbsProfile first = fixture.Profiles[0];
            fixture.Clients[1].Dispose();

            VlbsRoomSync offlineFirst = RoomUdp.ExpectSync(fixture.Clients[0], 5000);
            Assert.Equal((byte)VlbsRoomSyncEvent.Updated, offlineFirst.Event);
            Assert.Equal((int)first.AccountId, offlineFirst.Room.Summary.MasterAccountId);
            Assert.Equal(3, offlineFirst.Room.Summary.PlayerCount);
            Assert.Equal(2, offlineFirst.Room.Summary.OnlineCount);
            RoomUdp.ExpectListPush(fixture.Clients[0]);
            RoomUdp.ExpectNoPacket(fixture.Clients[0], 200);
            RoomUdp.ExpectSync(fixture.Clients[2], 5000);
            RoomUdp.ExpectListPush(fixture.Clients[2]);

            fixture.Server.Clock.Advance(TimeSpan.FromSeconds(31));
            VlbsRoomSync expired = RoomUdp.ExpectSync(fixture.Clients[0], 5000);
            Assert.Equal((byte)VlbsRoomSyncEvent.Updated, expired.Event);
            Assert.Equal(2, expired.Room.Summary.PlayerCount);
            Assert.Equal(2, expired.Room.Summary.OnlineCount);
            Assert.Equal((int)first.AccountId, expired.Room.Summary.MasterAccountId);
            RoomUdp.ExpectListPush(fixture.Clients[0]);
            RoomUdp.ExpectNoPacket(fixture.Clients[0], 200);
            RoomUdp.ExpectSync(fixture.Clients[2], 5000);
            RoomUdp.ExpectListPush(fixture.Clients[2]);
            RoomUdp.ExpectNoPacket(fixture.Clients[2], 200);
        }

        private static void ExpectUpdatedWithMaster(
            TestClient client, long masterAccountId, uint expectedSeq)
        {
            VlbsRoomSync sync = RoomUdp.ExpectSync(client);
            Assert.Equal((byte)VlbsRoomSyncEvent.Updated, sync.Event);
            Assert.Equal((int)masterAccountId, sync.Room.Summary.MasterAccountId);
            VlbsRoomPlayer master = Array.Find(
                sync.Room.Players, player => player.AccountId == (int)masterAccountId);
            Assert.NotNull(master);
            Assert.True(master.IsMaster);
            AssertMasterEvent(RoomUdp.ExpectRelayEvent(client), expectedSeq, masterAccountId);
            VlbsRoomListPush push = RoomUdp.ExpectListPush(client);
            Assert.Equal((byte)VlbsRoomListChange.Upsert, push.Change);
            Assert.Equal((int)masterAccountId, push.Room.MasterAccountId);
        }

        private static void AssertMasterEvent(
            VlbsRelayEvent relayEvent, uint expectedSeq, long masterAccountId)
        {
            Assert.Equal(208, relayEvent.EventCode);
            Assert.Equal(expectedSeq, relayEvent.Seq);
            Assert.Equal(0, relayEvent.SenderActor);
            Assert.Equal(0, relayEvent.Flags);
            Assert.Equal(0, relayEvent.TargetActor);
            Assert.Equal(4, relayEvent.Payload.Length);
            Assert.Equal((int)masterAccountId, BitConverter.ToInt32(relayEvent.Payload, 0));
        }
    }
}
