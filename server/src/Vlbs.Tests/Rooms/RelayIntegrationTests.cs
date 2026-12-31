using System;
using Vlbs.Protocol;
using Xunit;

namespace Vlbs.Tests
{
    internal sealed class RelayFixture : IDisposable
    {
        public TestServer Server { get; }
        public TestClient[] Clients { get; }
        public VlbsProfile[] Profiles { get; }
        public VlbsRoomDetail Room { get; }

        public int RoomId => Room.Summary.RoomId;

        public RelayFixture(
            int playerCount, int relayRateLimit = 600, int roomGraceSeconds = 30)
        {
            Server = TestServer.Start(
                withRooms: true,
                relayRateLimit: relayRateLimit,
                roomGraceSeconds: roomGraceSeconds);
            Clients = new TestClient[playerCount];
            Profiles = new VlbsProfile[playerCount];
            for (int i = 0; i < playerCount; i++)
            {
                Clients[i] = RoomUdp.Connect(Server.Port);
                Profiles[i] = RoomUdp.Register(
                    Clients[i], "player" + (i + 1), "Игрок" + (i + 1));
            }
            VlbsRoomResponse created = RoomUdp.Create(Clients[0], "Матч", maxPlayers: 12);
            Assert.True(created.Ok, "create failed: " + created.ErrorCode);
            Room = created.Room;
            for (int i = 1; i < playerCount; i++)
            {
                VlbsRoomResponse joined = RoomUdp.Join(Clients[i], Room.Summary.Name);
                Assert.True(joined.Ok, "join failed: " + joined.ErrorCode);
            }
            DrainAll();
        }

        public void DrainAll()
        {
            for (int i = 0; i < Clients.Length; i++)
            {
                RoomUdp.Drain(Clients[i]);
            }
        }

        public void Dispose()
        {
            for (int i = 0; i < Clients.Length; i++)
            {
                Clients[i]?.Dispose();
            }
            Server.Dispose();
        }
    }

    public class RelayIntegrationTests
    {
        [Fact]
        public void RelayRequest_BroadcastsToOtherOnlineMembersWithGrowingSeq()
        {
            using RelayFixture fixture = new RelayFixture(3);
            VlbsProfile first = fixture.Profiles[0];
            VlbsProfile second = fixture.Profiles[1];

            RoomUdp.SendRelay(fixture.Clients[0], fixture.RoomId, 200, new byte[] { 1, 2, 3 }, flags: 2);
            VlbsRelayEvent toSecond = RoomUdp.ExpectRelayEvent(fixture.Clients[1]);
            VlbsRelayEvent toThird = RoomUdp.ExpectRelayEvent(fixture.Clients[2]);
            AssertRelayEvent(toSecond, fixture.RoomId, 1u, (int)first.AccountId, 200, 2, 0);
            AssertRelayEvent(toThird, fixture.RoomId, 1u, (int)first.AccountId, 200, 2, 0);
            Assert.Equal(new byte[] { 1, 2, 3 }, toSecond.Payload);
            Assert.Equal(new byte[] { 1, 2, 3 }, toThird.Payload);
            RoomUdp.ExpectNoPacket(fixture.Clients[0], 250);

            RoomUdp.SendRelay(fixture.Clients[1], fixture.RoomId, 202, new byte[] { 9 });
            VlbsRelayEvent backToFirst = RoomUdp.ExpectRelayEvent(fixture.Clients[0]);
            VlbsRelayEvent toThirdAgain = RoomUdp.ExpectRelayEvent(fixture.Clients[2]);
            AssertRelayEvent(backToFirst, fixture.RoomId, 2u, (int)second.AccountId, 202, 0, 0);
            AssertRelayEvent(toThirdAgain, fixture.RoomId, 2u, (int)second.AccountId, 202, 0, 0);
            Assert.Equal(new byte[] { 9 }, backToFirst.Payload);
            RoomUdp.ExpectNoPacket(fixture.Clients[1], 250);
        }

        [Fact]
        public void RelayRequest_TargetedDelivery_ReachesOnlyTargetMember()
        {
            using RelayFixture fixture = new RelayFixture(3);
            int target = (int)fixture.Profiles[2].AccountId;

            RoomUdp.SendRelay(
                fixture.Clients[0], fixture.RoomId, 203, new byte[] { 7 }, targetActor: target);
            VlbsRelayEvent toTarget = RoomUdp.ExpectRelayEvent(fixture.Clients[2]);
            AssertRelayEvent(toTarget, fixture.RoomId, 1u, (int)fixture.Profiles[0].AccountId, 203, 0, target);
            Assert.Equal(new byte[] { 7 }, toTarget.Payload);
            RoomUdp.ExpectNoPacket(fixture.Clients[1], 250);
            RoomUdp.ExpectNoPacket(fixture.Clients[0], 250);

            RoomUdp.SendRelay(fixture.Clients[0], fixture.RoomId, 204, new byte[] { 1 }, targetActor: 987654);
            RoomUdp.ExpectNoPacket(fixture.Clients[1], 200);
            RoomUdp.ExpectNoPacket(fixture.Clients[2], 200);
        }

        [Fact]
        public void RelayRequest_ViewState201_UsesUnorderedChannelAndOthersUseReliable()
        {
            using RelayFixture fixture = new RelayFixture(2);

            RoomUdp.SendRelay(fixture.Clients[0], fixture.RoomId, 201, new byte[] { 5 }, channel: 1);
            ReceivedPacket viewState = fixture.Clients[1].Next();
            Assert.Equal(VlbsPacketType.RelayEvent, viewState.Packet.Type);
            Assert.Equal(VlbsRelayRouting.ChannelUnordered, viewState.Channel);
            VlbsRelayEvent parsed = viewState.As<VlbsRelayEvent>();
            AssertRelayEvent(parsed, fixture.RoomId, 1u, (int)fixture.Profiles[0].AccountId, 201, 0, 0);
            Assert.Equal(new byte[] { 5 }, parsed.Payload);

            RoomUdp.SendRelay(fixture.Clients[0], fixture.RoomId, 200, new byte[] { 6 });
            ReceivedPacket reliable = fixture.Clients[1].Next();
            Assert.Equal(VlbsPacketType.RelayEvent, reliable.Packet.Type);
            Assert.Equal(VlbsRelayRouting.ChannelReliable, reliable.Channel);
            Assert.Equal(2u, reliable.As<VlbsRelayEvent>().Seq);
        }

        [Theory]
        [InlineData((byte)208)]
        [InlineData((byte)226)]
        [InlineData((byte)248)]
        [InlineData((byte)253)]
        [InlineData((byte)254)]
        [InlineData((byte)255)]
        public void RelayRequest_ServerOnlyEvents_ReturnRelayForbidden(byte eventCode)
        {
            using RelayFixture fixture = new RelayFixture(2);
            RoomUdp.SendRelay(fixture.Clients[0], fixture.RoomId, eventCode, new byte[] { 1 });
            VlbsError error = RoomUdp.ExpectError(fixture.Clients[0]);
            Assert.Equal(VlbsErrorCode.RelayForbidden, error.Code);
            RoomUdp.ExpectNoPacket(fixture.Clients[1], 200);
        }

        [Fact]
        public void RelayRequest_NotMemberOrForeignRoom_ReturnsRelayForbidden()
        {
            using RelayFixture fixture = new RelayFixture(2);
            using TestClient outsider = RoomUdp.Connect(fixture.Server.Port);
            RoomUdp.Register(outsider, "outsider", "Чужой");

            RoomUdp.SendRelay(outsider, fixture.RoomId, 200, new byte[] { 1 });
            Assert.Equal(VlbsErrorCode.RelayForbidden, RoomUdp.ExpectError(outsider).Code);

            RoomUdp.SendRelay(fixture.Clients[0], fixture.RoomId + 100, 200, new byte[] { 1 });
            Assert.Equal(VlbsErrorCode.RelayForbidden, RoomUdp.ExpectError(fixture.Clients[0]).Code);
            RoomUdp.ExpectNoPacket(fixture.Clients[1], 200);
        }

        [Fact]
        public void RelayRequest_RateLimited_ReturnsRateLimitedError()
        {
            using RelayFixture fixture = new RelayFixture(2, relayRateLimit: 2);
            RoomUdp.SendRelay(fixture.Clients[0], fixture.RoomId, 200, new byte[] { 1 });
            Assert.Equal(1u, RoomUdp.ExpectRelayEvent(fixture.Clients[1]).Seq);
            RoomUdp.SendRelay(fixture.Clients[0], fixture.RoomId, 200, new byte[] { 2 });
            Assert.Equal(2u, RoomUdp.ExpectRelayEvent(fixture.Clients[1]).Seq);

            RoomUdp.SendRelay(fixture.Clients[0], fixture.RoomId, 200, new byte[] { 3 });
            VlbsError error = RoomUdp.ExpectError(fixture.Clients[0]);
            Assert.Equal(VlbsErrorCode.RateLimited, error.Code);
            RoomUdp.ExpectNoPacket(fixture.Clients[1], 250);

            fixture.Server.Clock.Advance(TimeSpan.FromSeconds(10));
            RoomUdp.Drain(fixture.Clients[1]);
            RoomUdp.SendRelay(fixture.Clients[0], fixture.RoomId, 200, new byte[] { 4 });
            Assert.Equal(3u, RoomUdp.ExpectRelayEvent(fixture.Clients[1]).Seq);
        }

        [Fact]
        public void RelayRequest_TooLargePayloadOnWire_ReturnsBadProtocolError()
        {
            using RelayFixture fixture = new RelayFixture(2);
            byte[] body = BuildRawRelayRequest(fixture.RoomId, 200, new byte[4097]);
            VlbsPacket packet = new VlbsPacket
            {
                Type = VlbsPacketType.RelayRequest,
                SessionId = fixture.Clients[0].SessionId,
                Sequence = 1,
                Payload = body
            };
            fixture.Clients[0].SendRaw(VlbsPacketCodec.Encode(packet));
            VlbsError error = RoomUdp.ExpectError(fixture.Clients[0]);
            Assert.Equal(VlbsErrorCode.BadProtocol, error.Code);
            RoomUdp.ExpectNoPacket(fixture.Clients[1], 200);
        }

        [Fact]
        public void ServerInfo_ReportsMatchFeatureOnlyWhenRoomsAndRelayEnabled()
        {
            using TestServer plain = TestServer.Start();
            VlbsServerInfo plainInfo = RoomUdp.Discover(plain.Port, 11);
            Assert.Equal(0u, plainInfo.Features);

            using TestServer server = TestServer.Start(withRooms: true);
            VlbsServerInfo roomsInfo = RoomUdp.Discover(server.Port, 12);
            Assert.Equal(
                VlbsConstants.FeatureRooms | VlbsConstants.FeatureMatch,
                roomsInfo.Features);
        }

        [Fact]
        public void RelayState_NewRoomAfterClose_StartsFreshSeq()
        {
            using RelayFixture fixture = new RelayFixture(2);
            VlbsProfile first = fixture.Profiles[0];
            VlbsProfile second = fixture.Profiles[1];
            RoomUdp.SendRelay(fixture.Clients[0], fixture.RoomId, 200, new byte[] { 1 });
            Assert.Equal(1u, RoomUdp.ExpectRelayEvent(fixture.Clients[1]).Seq);
            Assert.True(RoomUdp.Leave(fixture.Clients[0], fixture.RoomId).Ok);
            RoomUdp.Drain(fixture.Clients[1]);
            Assert.True(RoomUdp.Leave(fixture.Clients[1], fixture.RoomId).Ok);

            VlbsRoomDetail next = RoomUdp.CreateRoom(fixture.Clients[0], "Новая");
            RoomUdp.Drain(fixture.Clients[0]);
            Assert.NotEqual(fixture.RoomId, next.Summary.RoomId);
            Assert.True(RoomUdp.Join(fixture.Clients[1], "Новая").Ok);
            fixture.DrainAll();
            RoomUdp.SendRelay(fixture.Clients[0], next.Summary.RoomId, 200, new byte[] { 2 });
            Assert.Equal(1u, RoomUdp.ExpectRelayEvent(fixture.Clients[1]).Seq);
        }

        private static void AssertRelayEvent(
            VlbsRelayEvent relayEvent,
            int roomId,
            uint seq,
            int senderActor,
            byte eventCode,
            byte flags,
            int targetActor)
        {
            Assert.Equal(roomId, relayEvent.RoomId);
            Assert.Equal(seq, relayEvent.Seq);
            Assert.Equal(senderActor, relayEvent.SenderActor);
            Assert.Equal(eventCode, relayEvent.EventCode);
            Assert.Equal(flags, relayEvent.Flags);
            Assert.Equal(targetActor, relayEvent.TargetActor);
        }

        private static byte[] BuildRawRelayRequest(int roomId, byte eventCode, byte[] payload)
        {
            VlbsWriter writer = new VlbsWriter();
            writer.WriteInt32(roomId);
            writer.WriteByte(eventCode);
            writer.WriteByte(0);
            writer.WriteInt32(0);
            writer.WriteUInt16((ushort)payload.Length);
            writer.WriteRaw(payload);
            return writer.ToArray();
        }
    }
}
