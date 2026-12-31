using System;
using System.Collections.Generic;
using Vlbs.Protocol;
using Vlbs.Server;
using Vlbs.Server.Rooms;
using Xunit;

namespace Vlbs.Tests
{
    public class RoomAccessIntegrationTests
    {
        [Fact]
        public void RoomRequest_WithoutAuth_ReturnsNotAuthenticated()
        {
            using TestServer server = TestServer.Start(withRooms: true);
            using TestClient client = RoomUdp.Connect(server.Port);
            VlbsRoomResponse response = RoomUdp.Send(
                client, RoomUdp.Request(VlbsRoomAction.List, 7));
            Assert.False(response.Ok);
            Assert.Equal(VlbsErrorCode.NotAuthenticated, response.ErrorCode);
            Assert.Equal(7UL, response.RequestId);
            Assert.Equal((byte)VlbsRoomAction.List, response.Action);
            Assert.NotEqual(0u, response.AvailableModeMask);
            Assert.NotEqual(0u, response.AvailableModeMask & (1u << 20));
            SocialUdp.Ping(client);

            VlbsProfile profile = RoomUdp.Register(client, "player1", "Игрок");
            Assert.True(profile.AccountId > 0);
            Assert.True(RoomUdp.List(client).Ok);
        }

        [Fact]
        public void ServerInfo_ReportsRoomsFeatureAndCount()
        {
            using TestServer server = TestServer.Start(withRooms: true);
            VlbsServerInfo before = RoomUdp.Discover(server.Port, 1);
            Assert.Equal(VlbsConstants.FeatureRooms, before.Features & VlbsConstants.FeatureRooms);
            Assert.Equal(0, before.Rooms);

            using TestClient client = RoomUdp.Connect(server.Port);
            RoomUdp.Register(client, "host", "Хост");
            VlbsRoomDetail room = RoomUdp.CreateRoom(client, "Первая");
            VlbsServerInfo during = RoomUdp.Discover(server.Port, 2);
            Assert.Equal(1, during.Rooms);
            Assert.Equal(VlbsConstants.FeatureRooms, during.Features & VlbsConstants.FeatureRooms);

            Assert.True(RoomUdp.Leave(client, room.Summary.RoomId).Ok);
            VlbsServerInfo after = RoomUdp.Discover(server.Port, 3);
            Assert.Equal(0, after.Rooms);
        }

        [Fact]
        public void Meeting_IsAvailableToRegularPlayersAndVisibleInList()
        {
            using TestServer server = TestServer.Start(withRooms: true, admins: new[] { "boss" });
            using TestClient creator = RoomUdp.Connect(server.Port);
            using TestClient regular = RoomUdp.Connect(server.Port);
            using TestClient guest = RoomUdp.Connect(server.Port);
            RoomUdp.Register(creator, "creator", "Создатель");
            RoomUdp.Register(regular, "regular", "Обычный");
            RoomUdp.Register(guest, "guest", "Гость");

            VlbsRoomResponse create = RoomUdp.Send(creator, VlbsRoomAction.Create,
                settings: RoomUdp.Settings("Сходка", 20, "Meeting", 12));
            Assert.True(create.Ok, "create failed: " + create.ErrorCode);
            int roomId = create.Room.Summary.RoomId;
            Assert.Equal((byte)20, create.Room.Summary.Mode);
            Assert.Equal("Meeting", create.Room.Summary.Map);
            VlbsRoomListPush regularPush = RoomUdp.ExpectListPush(regular);
            Assert.Equal((byte)VlbsRoomListChange.Upsert, regularPush.Change);
            Assert.Equal(roomId, regularPush.RoomId);
            Assert.Equal(20, regularPush.Room.Mode);
            RoomUdp.Drain(creator);
            RoomUdp.Drain(regular);
            RoomUdp.Drain(guest);

            VlbsRoomResponse list = RoomUdp.List(regular);
            Assert.True(list.Ok);
            Assert.Single(list.Rooms);
            Assert.Equal(roomId, list.Rooms[0].RoomId);
            Assert.Equal(RoomRules.AllModeMask, list.AvailableModeMask);
            Assert.NotEqual(0u, list.AvailableModeMask & (1u << 20));

            VlbsRoomResponse filtered = RoomUdp.List(
                regular, RoomUdp.Filter(modeMask: 1u << 20, map: "Meeting"));
            Assert.True(filtered.Ok);
            Assert.Single(filtered.Rooms);

            VlbsRoomResponse find = RoomUdp.Find(regular, RoomUdp.Filter(map: "Meeting"));
            Assert.True(find.Ok);
            Assert.Single(find.Rooms);

            VlbsRoomResponse join = RoomUdp.Join(guest, "Сходка");
            Assert.True(join.Ok, "join failed: " + join.ErrorCode);
            Assert.Equal(20, join.Room.Summary.Mode);
            VlbsRoomSync sync = RoomUdp.ExpectSync(creator);
            Assert.Equal((byte)VlbsRoomSyncEvent.Updated, sync.Event);
            Assert.Equal(2, sync.Room.Summary.PlayerCount);
            RoomUdp.ExpectListPush(creator);
            RoomUdp.ExpectListPush(regular);
            Assert.Equal(1, server.Rooms.RoomCount);
        }

        [Fact]
        public void CustomMapsAndFilters_AreAcceptedAndLimitsValidated()
        {
            using TestServer server = TestServer.Start(withRooms: true);
            using TestClient client = RoomUdp.Connect(server.Port);
            RoomUdp.Register(client, "player1", "Игрок");

            foreach (string map in new[] { "c1", "C2", "c3", "custom", "CustomMap" })
            {
                VlbsRoomResponse response = RoomUdp.Create(client, "Своя " + map, map: map);
                Assert.True(response.Ok, "create failed for " + map + ": " + response.ErrorCode);
                Assert.Equal(map, response.Room.Summary.Map);
                Assert.True(RoomUdp.Leave(client, response.Room.Summary.RoomId).Ok);
            }

            VlbsRoomResponse filterMap = RoomUdp.List(client, RoomUdp.Filter(map: "c2"));
            Assert.True(filterMap.Ok);
            Assert.Empty(filterMap.Rooms);
            VlbsRoomResponse unknownMap = RoomUdp.List(client, RoomUdp.Filter(map: "Nowhere"));
            Assert.True(unknownMap.Ok);
            VlbsRoomResponse buildBattle = RoomUdp.List(
                client, RoomUdp.Filter(modeMask: 1u << 17));
            Assert.True(buildBattle.Ok);
            VlbsRoomResponse badMode = RoomUdp.List(
                client, RoomUdp.Filter(modeMask: 1u << 13));
            Assert.Equal(VlbsErrorCode.InvalidRoomFilter, badMode.ErrorCode);
            VlbsRoomResponse minMax = RoomUdp.List(
                client, RoomUdp.Filter(minPlayers: 12, maxPlayers: 4));
            Assert.Equal(VlbsErrorCode.InvalidRoomFilter, minMax.ErrorCode);
            VlbsRoomResponse tooMany = RoomUdp.List(client, RoomUdp.Filter(maxPlayers: 33));
            Assert.Equal(VlbsErrorCode.InvalidRoomFilter, tooMany.ErrorCode);

            VlbsRoomResponse ok = RoomUdp.Create(client, "Обычная");
            Assert.True(ok.Ok);
        }

        [Fact]
        public void RoomLimit_ReachedWhenMaxRoomsIsOne()
        {
            using TestServer server = TestServer.Start(withRooms: true, maxRooms: 1);
            using TestClient first = RoomUdp.Connect(server.Port);
            using TestClient second = RoomUdp.Connect(server.Port);
            RoomUdp.Register(first, "first", "Первый");
            RoomUdp.Register(second, "second", "Второй");

            VlbsRoomDetail room = RoomUdp.CreateRoom(first, "Единственная");
            VlbsRoomResponse full = RoomUdp.Create(second, "Вторая");
            Assert.False(full.Ok);
            Assert.Equal(VlbsErrorCode.RoomLimitReached, full.ErrorCode);
            Assert.Equal(1, server.Rooms.RoomCount);

            VlbsRoomResponse list = RoomUdp.List(second);
            Assert.Single(list.Rooms);
            Assert.Equal(room.Summary.RoomId, list.Rooms[0].RoomId);

            Assert.True(RoomUdp.Leave(first, room.Summary.RoomId).Ok);
            Assert.Equal(0, server.Rooms.RoomCount);
            VlbsRoomResponse created = RoomUdp.Create(second, "Вторая");
            Assert.True(created.Ok);
        }

        [Fact]
        public void RequestId_IsIdempotent_AndZeroIsNotCached()
        {
            using TestServer server = TestServer.Start(withRooms: true);
            using TestClient creator = RoomUdp.Connect(server.Port);
            using TestClient observer = RoomUdp.Connect(server.Port);
            using TestClient zero = RoomUdp.Connect(server.Port);
            RoomUdp.Register(creator, "creator", "Создатель");
            RoomUdp.Register(observer, "observer", "Наблюдатель");
            RoomUdp.Register(zero, "zero", "Ноль");

            VlbsRoomRequest request = RoomUdp.Request(
                VlbsRoomAction.Create, 555, settings: RoomUdp.Settings("Идемпотентная"));
            VlbsRoomResponse first = RoomUdp.Send(creator, request);
            Assert.True(first.Ok);
            int roomId = first.Room.Summary.RoomId;
            ulong revision = first.Room.Summary.Revision;
            VlbsRoomListPush push = RoomUdp.ExpectListPush(observer);
            Assert.Equal((byte)VlbsRoomListChange.Upsert, push.Change);
            Assert.Equal(roomId, push.RoomId);
            RoomUdp.Drain(observer);

            VlbsRoomResponse repeat = RoomUdp.Send(creator, request);
            Assert.True(repeat.Ok);
            Assert.Equal(roomId, repeat.Room.Summary.RoomId);
            Assert.Equal(revision, repeat.Room.Summary.Revision);
            Assert.Single(repeat.Room.Players);
            RoomUdp.ExpectNoPacket(observer, 300);
            Assert.Equal(1, server.Rooms.RoomCount);

            VlbsRoomResponse otherId = RoomUdp.Send(creator, VlbsRoomAction.Create,
                settings: RoomUdp.Settings("Другая"));
            Assert.Equal(VlbsErrorCode.AlreadyInRoom, otherId.ErrorCode);

            VlbsRoomRequest zeroRequest = RoomUdp.Request(
                VlbsRoomAction.Create, 0, settings: RoomUdp.Settings("Ноль"));
            VlbsRoomResponse zeroFirst = RoomUdp.Send(zero, zeroRequest);
            Assert.True(zeroFirst.Ok);
            int zeroRoomId = zeroFirst.Room.Summary.RoomId;
            Assert.True(RoomUdp.Leave(zero, zeroRoomId).Ok);
            VlbsRoomResponse zeroSecond = RoomUdp.Send(zero, zeroRequest);
            Assert.True(zeroSecond.Ok);
            Assert.NotEqual(zeroRoomId, zeroSecond.Room.Summary.RoomId);
        }

        [Fact]
        public void Request_WorksOnChannelsOneAndTwo()
        {
            using TestServer server = TestServer.Start(withRooms: true);
            using TestClient first = RoomUdp.Connect(server.Port);
            using TestClient second = RoomUdp.Connect(server.Port);
            RoomUdp.Register(first, "first", "Первый");
            RoomUdp.Register(second, "second", "Второй");

            VlbsRoomResponse list = RoomUdp.Send(
                first, VlbsRoomAction.List, channel: 1);
            Assert.True(list.Ok);
            VlbsRoomDetail created = RoomUdp.CreateRoom(first, "Каналы", channel: 2);
            VlbsRoomResponse join = RoomUdp.Send(
                second, VlbsRoomAction.Join, roomName: "Каналы", channel: 1);
            Assert.True(join.Ok);
            VlbsRoomResponse open = RoomUdp.Send(
                first, VlbsRoomAction.SetOpen, roomId: created.Summary.RoomId, open: false, channel: 2);
            Assert.True(open.Ok);
            Assert.False(open.Room.Summary.IsOpen);
        }

        [Fact]
        public void MalformedRoomRequest_ReturnsErrorAndServerStaysAlive()
        {
            using TestServer server = TestServer.Start(withRooms: true);
            using TestClient client = RoomUdp.Connect(server.Port);
            RoomUdp.Register(client, "player1", "Игрок");

            VlbsWriter unknownAction = new VlbsWriter();
            unknownAction.WriteUInt64(1);
            unknownAction.WriteByte(99);
            client.SendRaw(VlbsPacketCodec.Encode(new VlbsPacket
            {
                Type = VlbsPacketType.RoomRequest,
                SessionId = client.SessionId,
                Payload = unknownAction.ToArray()
            }));
            VlbsError unknown = client.Expect(VlbsPacketType.Error).As<VlbsError>();
            Assert.Equal(VlbsErrorCode.UnknownAction, unknown.Code);

            client.SendRaw(VlbsPacketCodec.Encode(new VlbsPacket
            {
                Type = VlbsPacketType.RoomRequest,
                SessionId = client.SessionId,
                Payload = new byte[] { 1, 2, 3 }
            }));
            VlbsError truncated = client.Expect(VlbsPacketType.Error).As<VlbsError>();
            Assert.NotEqual(VlbsErrorCode.None, truncated.Code);

            byte[] valid = VlbsMessageCodec.EncodeDatagram(
                VlbsPacketType.RoomRequest,
                RoomUdp.Request(VlbsRoomAction.List, 2),
                client.SessionId);
            VlbsPacket packet = VlbsPacketCodec.Decode(valid);
            byte[] trailing = new byte[packet.Payload.Length + 1];
            Array.Copy(packet.Payload, trailing, packet.Payload.Length);
            client.SendRaw(VlbsPacketCodec.Encode(new VlbsPacket
            {
                Type = VlbsPacketType.RoomRequest,
                SessionId = client.SessionId,
                Payload = trailing
            }));
            VlbsError trailingError = client.Expect(VlbsPacketType.Error).As<VlbsError>();
            Assert.Equal(VlbsErrorCode.BadProtocol, trailingError.Code);

            SocialUdp.Ping(client);
            VlbsRoomResponse list = RoomUdp.List(client);
            Assert.True(list.Ok);
            VlbsRoomResponse created = RoomUdp.Create(client, "Живая");
            Assert.True(created.Ok);
        }

        [Fact]
        public void Password_IsNotLeakedIntoResponsesPushesOrLogs()
        {
            List<string> logs = new List<string>();
            using TestServer server = TestServer.Start(withRooms: true, log: logs.Add);
            using TestClient creator = RoomUdp.Connect(server.Port);
            using TestClient guest = RoomUdp.Connect(server.Port);
            RoomUdp.Register(creator, "creator", "Создатель");
            RoomUdp.Register(guest, "guest", "Гость");
            const string password = "S3cret-Room-Pass";

            VlbsRoomRequest create = RoomUdp.Request(
                VlbsRoomAction.Create, 100,
                settings: RoomUdp.Settings("Закрытая", 0, "Dust 2", 12, password));
            creator.Send(VlbsPacketType.RoomRequest, create, creator.SessionId);
            ReceivedPacket createPacket = creator.Expect(VlbsPacketType.RoomResponse);
            VlbsRoomResponse created = createPacket.As<VlbsRoomResponse>();
            Assert.True(created.Ok);
            Assert.True(created.Room.Summary.HasPassword);
            Assert.False(RoomUdp.ContainsUtf8(createPacket.Packet.Payload, password));
            int roomId = created.Room.Summary.RoomId;

            ReceivedPacket pushPacket = guest.Expect(VlbsPacketType.RoomListPush);
            VlbsRoomListPush push = pushPacket.As<VlbsRoomListPush>();
            Assert.True(push.Room.HasPassword);
            Assert.False(RoomUdp.ContainsUtf8(pushPacket.Packet.Payload, password));
            RoomUdp.Drain(guest);

            VlbsRoomResponse missing = RoomUdp.Join(guest, "Закрытая");
            Assert.Equal(VlbsErrorCode.RoomPasswordRequired, missing.ErrorCode);
            VlbsRoomResponse wrong = RoomUdp.Join(guest, "Закрытая", "wrong-pass");
            Assert.Equal(VlbsErrorCode.BadRoomPassword, wrong.ErrorCode);

            guest.Send(VlbsPacketType.RoomRequest,
                RoomUdp.Request(VlbsRoomAction.Join, 101, password: password, roomName: "Закрытая"),
                guest.SessionId);
            ReceivedPacket joinPacket = guest.Expect(VlbsPacketType.RoomResponse);
            VlbsRoomResponse joined = joinPacket.As<VlbsRoomResponse>();
            Assert.True(joined.Ok);
            Assert.False(RoomUdp.ContainsUtf8(joinPacket.Packet.Payload, password));
            Assert.False(RoomUdp.ContainsUtf8(joinPacket.Packet.Payload, "wrong-pass"));

            ReceivedPacket syncPacket = creator.Expect(VlbsPacketType.RoomSync);
            Assert.Equal((byte)VlbsRoomSyncEvent.Updated,
                syncPacket.As<VlbsRoomSync>().Event);
            Assert.False(RoomUdp.ContainsUtf8(syncPacket.Packet.Payload, password));
            creator.Expect(VlbsPacketType.RoomListPush);

            Assert.NotEmpty(logs);
            foreach (string line in logs)
            {
                Assert.False(line.Contains(password), "password leaked into server log");
                Assert.False(line.Contains("wrong-pass"), "password attempt leaked into log");
            }
        }
    }
}
