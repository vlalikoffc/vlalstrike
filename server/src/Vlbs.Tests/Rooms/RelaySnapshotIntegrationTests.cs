using System;
using System.Collections.Generic;
using Vlbs.Protocol;
using Xunit;

namespace Vlbs.Tests
{
    public class RelaySnapshotIntegrationTests
    {
        [Fact]
        public void Resync_SendsChunksWithPropertiesMembersAndBroadcastEvents()
        {
            using TestServer server = TestServer.Start(withRooms: true);
            using TestClient first = RoomUdp.Connect(server.Port);
            using TestClient second = RoomUdp.Connect(server.Port);
            VlbsProfile firstProfile = RoomUdp.Register(first, "first", "Первый");
            VlbsProfile secondProfile = RoomUdp.Register(second, "second", "Второй");

            VlbsRoomSettings settings = RoomUdp.Settings(
                "Матч", 0, "Office", 12,
                onlyWeaponId: 5, bomb2: true,
                previousMap: "Dust 2", nextMap: "Mirage",
                of: true, ml: 7, c1: new[] { 1, 2, 3 }, c2: 42, c3: "bundle://x",
                round: 2);
            VlbsRoomResponse created = RoomUdp.Send(
                first, VlbsRoomAction.Create, settings: settings);
            Assert.True(created.Ok, "create failed: " + created.ErrorCode);
            int roomId = created.Room.Summary.RoomId;
            Assert.Equal((byte)2, created.Room.Summary.Round);
            Assert.True(RoomUdp.Join(second, "Матч").Ok);
            RoomUdp.Drain(first);
            RoomUdp.Drain(second);

            byte[] cacheable201 = PropsPayload.Cacheable(
                2, PropsPayload.ByteKey(100, PropsPayload.ByteValue(5)));
            byte[] cacheable202 = PropsPayload.Cacheable(
                1, PropsPayload.ByteKey(3, PropsPayload.ByteValue(7)));
            byte[] firstProps = PropsPayload.Props(
                PropsPayload.StringKey("t", PropsPayload.ByteValue(1)),
                PropsPayload.ByteKey(77, PropsPayload.IntValue(12345)),
                PropsPayload.StringKey("note", PropsPayload.StringValue("привет")));
            byte[] secondProps = PropsPayload.Props(
                PropsPayload.StringKey("t", PropsPayload.ByteValue(2)),
                PropsPayload.ByteKey(1, PropsPayload.StringValue("red")));

            RoomUdp.SendRelay(first, roomId, 200, new byte[] { 0xAA, 0xBB });
            RoomUdp.SendRelay(first, roomId, 201, cacheable201, channel: 0);
            RoomUdp.SendRelay(
                first, roomId, 203, PropsPayload.Cacheable(5),
                targetActor: (int)secondProfile.AccountId);
            RoomUdp.SendRelay(first, roomId, 200, PropsPayload.Cacheable(0));
            RoomUdp.SendRelay(
                first, roomId, 249,
                PropsPayload.InternalProps(ActorFromAccount(firstProfile.AccountId), firstProps));
            List<VlbsRelayEvent> toSecond = new List<VlbsRelayEvent>();
            for (int i = 0; i < 5; i++)
            {
                toSecond.Add(RoomUdp.ExpectRelayEvent(second));
            }
            Assert.Contains(toSecond, e => e.EventCode == 200 && e.Seq == 1u
                && e.Payload.Length == 2);
            Assert.Contains(toSecond, e => e.EventCode == 201 && e.Seq == 2u);
            Assert.Contains(toSecond, e => e.EventCode == 203 && e.Seq == 3u
                && e.TargetActor == (int)secondProfile.AccountId);
            Assert.Contains(toSecond, e => e.EventCode == 249 && e.Seq == 5u);

            RoomUdp.SendRelay(
                second, roomId, 249,
                PropsPayload.InternalProps(ActorFromAccount(secondProfile.AccountId), secondProps));
            VlbsRelayEvent toFirst = RoomUdp.ExpectRelayEvent(first);
            Assert.Equal(6u, toFirst.Seq);
            Assert.Equal((byte)249, toFirst.EventCode);

            RoomUdp.SendRelay(
                first, roomId, 200, PropsPayload.Props(
                    PropsPayload.ByteKey(1, PropsPayload.ByteValue(9))));
            RoomUdp.SendRelay(first, roomId, 202, cacheable202);
            for (int i = 0; i < 2; i++)
            {
                toSecond.Add(RoomUdp.ExpectRelayEvent(second));
            }
            Assert.Contains(toSecond, e => e.EventCode == 200 && e.Seq == 7u);
            Assert.Contains(toSecond, e => e.EventCode == 202 && e.Seq == 8u);

            VlbsRoomResponse resync = RoomUdp.Resync(second, roomId);
            Assert.True(resync.Ok, "resync failed: " + resync.ErrorCode);
            Assert.Equal((byte)VlbsRoomAction.Resync, resync.Action);
            Assert.NotNull(resync.Room);
            Assert.Equal(roomId, resync.Room.Summary.RoomId);
            Assert.Equal((byte)2, resync.Room.Summary.Round);

            SnapshotData snapshot = CollectSnapshot(second);
            Assert.Equal(roomId, snapshot.First.RoomId);
            Assert.True(snapshot.First.SnapshotId > 0);
            Assert.Equal(8u, snapshot.First.Seq);
            Assert.Equal((uint)snapshot.Data.Length, snapshot.First.TotalBytes);

            VlbsReader reader = new VlbsReader(snapshot.Data);
            Assert.Equal(2, reader.ReadByte());
            Assert.Equal("Office", reader.ReadString());
            Assert.Equal("Dust 2", reader.ReadString());
            Assert.Equal("Mirage", reader.ReadString());
            Assert.True(reader.ReadBool());
            Assert.Equal(7, reader.ReadByte());
            Assert.Equal(new[] { 1, 2, 3 }, ReadIntArray(reader));
            Assert.Equal(42, reader.ReadInt32());
            Assert.Equal("bundle://x", reader.ReadString());
            Assert.Equal((int)firstProfile.AccountId, reader.ReadInt32());
            Assert.Equal(8u, reader.ReadUInt32());
            Assert.Equal(0, reader.ReadByte());
            Assert.Equal(5, reader.ReadInt32());
            Assert.Equal(2, reader.ReadByte());
            Assert.Equal(12, reader.ReadByte());
            Assert.True(reader.ReadBool());
            Assert.Equal(2, reader.ReadUInt16());
            AssertMember(reader, firstProfile, true, true, firstProps);
            AssertMember(reader, secondProfile, false, true, secondProps);
            Assert.Equal(2, reader.ReadUInt16());
            AssertEvent(reader, 2u, (int)firstProfile.AccountId, 201, cacheable201);
            AssertEvent(reader, 8u, (int)firstProfile.AccountId, 202, cacheable202);
            reader.EnsureEnded();

            RoomUdp.SendRelay(first, roomId, 202, new byte[] { 0xEE });
            VlbsRelayEvent live = RoomUdp.ExpectRelayEvent(second);
            Assert.Equal(9u, live.Seq);
            Assert.True(live.Seq > snapshot.First.Seq);
        }

        [Fact]
        public void Resync_IsNotCachedByRequestId_AndSnapshotIdIncreases()
        {
            using RelayFixture fixture = new RelayFixture(2);
            TestClient second = fixture.Clients[1];
            ulong requestId = RoomUdp.NextRequestId();

            VlbsRoomResponse firstResponse = RoomUdp.Send(
                second, RoomUdp.Request(VlbsRoomAction.Resync, requestId, fixture.RoomId));
            Assert.True(firstResponse.Ok);
            SnapshotData first = CollectSnapshot(second);

            VlbsRoomResponse secondResponse = RoomUdp.Send(
                second, RoomUdp.Request(VlbsRoomAction.Resync, requestId, fixture.RoomId));
            Assert.True(secondResponse.Ok);
            SnapshotData secondSnapshot = CollectSnapshot(second);

            Assert.True(secondSnapshot.First.SnapshotId > first.First.SnapshotId);
            Assert.Equal(first.First.Seq, secondSnapshot.First.Seq);
        }

        [Fact]
        public void Resync_NotMemberOrForeignRoom_ReturnsRelayForbidden()
        {
            using RelayFixture fixture = new RelayFixture(2);
            using TestClient outsider = RoomUdp.Connect(fixture.Server.Port);
            RoomUdp.Register(outsider, "outsider", "Чужой");

            VlbsRoomResponse notMember = RoomUdp.Resync(outsider, fixture.RoomId);
            Assert.False(notMember.Ok);
            Assert.Equal(VlbsErrorCode.RelayForbidden, notMember.ErrorCode);
            RoomUdp.ExpectNoPacket(outsider, 200);

            VlbsRoomResponse foreign = RoomUdp.Resync(fixture.Clients[1], fixture.RoomId + 100);
            Assert.False(foreign.Ok);
            Assert.Equal(VlbsErrorCode.RelayForbidden, foreign.ErrorCode);
            RoomUdp.ExpectNoPacket(fixture.Clients[1], 200);
        }

        [Fact]
        public void Resync_WhenSnapshotExceedsLimit_ReturnsSnapshotTooLargeError()
        {
            using RelayFixture fixture = new RelayFixture(2);
            byte[] payload = PropsPayload.Cacheable(
                5, PropsPayload.ByteKey(0, PropsPayload.BytesValue(new byte[4000])));
            for (int i = 0; i < 17; i++)
            {
                RoomUdp.SendRelay(fixture.Clients[0], fixture.RoomId, 200, payload);
            }
            RoomUdp.Drain(fixture.Clients[0]);

            VlbsRoomResponse resync = RoomUdp.Resync(fixture.Clients[0], fixture.RoomId);
            Assert.True(resync.Ok);
            VlbsError error = RoomUdp.ExpectError(fixture.Clients[0]);
            Assert.Equal(VlbsErrorCode.SnapshotTooLarge, error.Code);

            fixture.Clients[0].Send(
                VlbsPacketType.Ping, new VlbsPing { Nonce = 777 }, fixture.Clients[0].SessionId);
            VlbsPong pong = fixture.Clients[0].Expect(VlbsPacketType.Pong).As<VlbsPong>();
            Assert.Equal(777UL, pong.Nonce);
        }

        private static int ActorFromAccount(long accountId)
        {
            return 1 + (int)(accountId & 0xFFFFF);
        }

        private sealed class SnapshotData
        {
            public VlbsMatchSnapshot First;
            public byte[] Data;
        }

        private static SnapshotData CollectSnapshot(TestClient client)
        {
            VlbsMatchSnapshot first = ReadSnapshotChunk(client);
            Assert.True(first.ChunkCount >= 1);
            VlbsMatchSnapshot[] chunks = new VlbsMatchSnapshot[first.ChunkCount];
            chunks[first.ChunkIndex] = first;
            for (int i = 1; i < first.ChunkCount; i++)
            {
                VlbsMatchSnapshot chunk = ReadSnapshotChunk(client);
                Assert.Equal(first.RoomId, chunk.RoomId);
                Assert.Equal(first.SnapshotId, chunk.SnapshotId);
                Assert.Equal(first.Seq, chunk.Seq);
                Assert.Equal(first.TotalBytes, chunk.TotalBytes);
                Assert.Equal(first.ChunkCount, chunk.ChunkCount);
                Assert.True(chunk.ChunkIndex < chunk.ChunkCount);
                chunks[chunk.ChunkIndex] = chunk;
            }
            byte[] data = new byte[first.TotalBytes];
            int offset = 0;
            for (int i = 0; i < chunks.Length; i++)
            {
                Assert.NotNull(chunks[i]);
                Buffer.BlockCopy(chunks[i].Data, 0, data, offset, chunks[i].Data.Length);
                offset += chunks[i].Data.Length;
            }
            Assert.Equal(first.TotalBytes, (uint)offset);
            return new SnapshotData { First = first, Data = data };
        }

        private static VlbsMatchSnapshot ReadSnapshotChunk(TestClient client)
        {
            ReceivedPacket received = client.Next();
            Assert.Equal(VlbsPacketType.MatchSnapshot, received.Packet.Type);
            Assert.Equal((byte)0, received.Channel);
            return received.As<VlbsMatchSnapshot>();
        }

        private static int[] ReadIntArray(VlbsReader reader)
        {
            int count = reader.ReadUInt16();
            int[] values = new int[count];
            for (int i = 0; i < count; i++)
            {
                values[i] = reader.ReadInt32();
            }
            return values;
        }

        private static void AssertMember(
            VlbsReader reader, VlbsProfile profile, bool isMaster, bool online, byte[] props)
        {
            Assert.Equal((int)profile.AccountId, reader.ReadInt32());
            Assert.Equal(profile.DisplayName, reader.ReadString());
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
