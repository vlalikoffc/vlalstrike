using Vlbs.Protocol;
using Xunit;

namespace Vlbs.Tests
{
    public class RoomFiltersIntegrationTests
    {
        [Fact]
        public void ListAndFind_ApplyFiltersAndSuggestCreate()
        {
            using TestServer server = TestServer.Start(withRooms: true);
            using TestClient a = CreateHost(server, "hosta", "Зомби 1", 7, "Battleforce", 12, out _);
            using TestClient b = CreateHost(server, "hostb", "Only 32", 12, "Dust 2", 32, out _);
            using TestClient c = CreateHost(server, "hostc", "Закрытая", 0, "Dust 2", 6, out _, closed: true);
            using TestClient d = CreateHost(server, "hostd", "Пароль", 0, "Dust 2", 12, out _, password: "pass1234");
            using TestClient e = CreateHost(server, "hoste", "Мини", 18, "Football", 12, out _);
            using TestClient query = RoomUdp.Connect(server.Port);
            RoomUdp.Register(query, "query", "Запрос");

            VlbsRoomResponse all = RoomUdp.List(query);
            Assert.True(all.Ok);
            Assert.Equal(5, all.Rooms.Length);
            Assert.NotEqual(0u, all.AvailableModeMask & (1u << 20));
            for (int i = 1; i < all.Rooms.Length; i++)
            {
                Assert.True(all.Rooms[i - 1].RoomId < all.Rooms[i].RoomId);
            }
            Assert.True(all.Rooms[3].HasPassword);
            Assert.False(all.Rooms[2].IsOpen);
            Assert.Equal(32, all.Rooms[1].MaxPlayers);

            AssertOnly(RoomUdp.List(query, RoomUdp.Filter(modeMask: 1u << 7)), "Зомби 1");
            AssertOnly(RoomUdp.List(query, RoomUdp.Filter(map: "Battleforce")), "Зомби 1");
            AssertOnly(RoomUdp.List(query, RoomUdp.Filter(map: "battleforce")), "Зомби 1");
            AssertOnly(RoomUdp.List(query, RoomUdp.Filter(modeMask: 1u << 12)), "Only 32");
            AssertOnly(RoomUdp.List(query, RoomUdp.Filter(modeMask: 1u << 18, map: "Football")), "Мини");

            VlbsRoomResponse minPlayers = RoomUdp.List(query, RoomUdp.Filter(minPlayers: 8));
            Assert.Equal(4, minPlayers.Rooms.Length);
            Assert.DoesNotContain(minPlayers.Rooms, room => room.Name == "Закрытая");

            VlbsRoomResponse maxPlayers = RoomUdp.List(query, RoomUdp.Filter(maxPlayers: 12));
            Assert.Equal(4, maxPlayers.Rooms.Length);
            Assert.DoesNotContain(maxPlayers.Rooms, room => room.Name == "Only 32");

            VlbsRoomResponse range = RoomUdp.List(
                query, RoomUdp.Filter(minPlayers: 12, maxPlayers: 12));
            Assert.Equal(3, range.Rooms.Length);

            VlbsRoomResponse openOnly = RoomUdp.List(query, RoomUdp.Filter(openOnly: true));
            Assert.Equal(4, openOnly.Rooms.Length);
            Assert.DoesNotContain(openOnly.Rooms, room => room.Name == "Закрытая");

            VlbsRoomResponse noPassword = RoomUdp.List(query, RoomUdp.Filter(noPassword: true));
            Assert.Equal(4, noPassword.Rooms.Length);
            Assert.DoesNotContain(noPassword.Rooms, room => room.Name == "Пароль");

            VlbsRoomResponse joinable = RoomUdp.List(query, RoomUdp.Filter(joinableOnly: true));
            Assert.Equal(3, joinable.Rooms.Length);
            Assert.DoesNotContain(joinable.Rooms, room => room.HasPassword || !room.IsOpen);

            VlbsRoomResponse found = RoomUdp.Find(query, RoomUdp.Filter(modeMask: 1u << 7));
            Assert.True(found.Ok);
            Assert.False(found.SuggestCreate);
            AssertOnly(found, "Зомби 1");

            VlbsRoomResponse notFound = RoomUdp.Find(
                query, RoomUdp.Filter(modeMask: 1u << 7, map: "Dust 2"));
            Assert.True(notFound.Ok);
            Assert.True(notFound.SuggestCreate);
            Assert.Empty(notFound.Rooms);

            VlbsRoomResponse strictFind = RoomUdp.Find(query,
                RoomUdp.Filter(modeMask: 1u << 0, map: "Dust 2", openOnly: true, noPassword: true));
            Assert.True(strictFind.Ok);
            Assert.True(strictFind.SuggestCreate);
            Assert.Empty(strictFind.Rooms);

            VlbsRoomResponse listNotFound = RoomUdp.List(query, RoomUdp.Filter(modeMask: 1u << 7, map: "Dust 2"));
            Assert.True(listNotFound.Ok);
            Assert.False(listNotFound.SuggestCreate);
            Assert.Empty(listNotFound.Rooms);
        }

        [Fact]
        public void QuickJoin_PicksMostPopulatedAndSkipsUnavailableRooms()
        {
            using TestServer server = TestServer.Start(withRooms: true, maxPlayers: 32);
            using TestClient roomA = CreateHost(server, "hosta", "Комната A", 0, "Dust 2", 8, out _);
            using TestClient roomB = CreateHost(server, "hostb", "Комната B", 0, "Dust 2", 4, out int roomBId);
            using TestClient member1 = RoomUdp.Connect(server.Port);
            RoomUdp.Register(member1, "member1", "Игрок1");
            Assert.True(RoomUdp.Join(member1, "Комната B").Ok);

            using TestClient closed = CreateHost(server, "hostc", "Закрытая", 0, "Dust 2", 8, out _, closed: true);
            using TestClient locked = CreateHost(server, "hostd", "Пароль", 0, "Dust 2", 8, out _, password: "pass1234");
            using TestClient fullHost = CreateHost(server, "hoste", "Полная", 0, "Dust 2", 4, out int fullId);
            for (int i = 1; i <= 3; i++)
            {
                using TestClient filler = RoomUdp.Connect(server.Port);
                RoomUdp.Register(filler, "filler" + i, "Фильтр" + i);
                Assert.True(RoomUdp.Join(filler, "Полная").Ok);
            }
            using TestClient query = RoomUdp.Connect(server.Port);
            RoomUdp.Register(query, "query", "Запрос");

            VlbsRoomResponse first = RoomUdp.QuickJoin(query);
            Assert.True(first.Ok);
            Assert.Equal(roomBId, first.Room.Summary.RoomId);
            Assert.Equal(3, first.Room.Summary.PlayerCount);
            Assert.Equal("Комната B", first.Room.Summary.Name);

            using TestClient query2 = RoomUdp.Connect(server.Port);
            RoomUdp.Register(query2, "query2", "Запрос2");
            Assert.Equal(VlbsErrorCode.AlreadyInRoom, RoomUdp.QuickJoin(query).ErrorCode);
            VlbsRoomResponse second = RoomUdp.QuickJoin(query2);
            Assert.True(second.Ok);
            Assert.Equal(roomBId, second.Room.Summary.RoomId);
            Assert.Equal(4, second.Room.Summary.PlayerCount);

            using TestClient query3 = RoomUdp.Connect(server.Port);
            RoomUdp.Register(query3, "query3", "Запрос3");
            VlbsRoomResponse third = RoomUdp.QuickJoin(query3);
            Assert.True(third.Ok);
            Assert.Equal("Комната A", third.Room.Summary.Name);
            Assert.Equal(2, third.Room.Summary.PlayerCount);

            using TestClient query4 = RoomUdp.Connect(server.Port);
            RoomUdp.Register(query4, "query4", "Запрос4");
            VlbsRoomResponse noMatch = RoomUdp.QuickJoin(
                query4, RoomUdp.Filter(modeMask: 1u << 7));
            Assert.False(noMatch.Ok);
            Assert.Equal(VlbsErrorCode.RoomNotFound, noMatch.ErrorCode);
            Assert.True(noMatch.SuggestCreate);

            VlbsRoomResponse full = RoomUdp.Join(query4, "Комната B");
            Assert.False(full.Ok);
            Assert.Equal(VlbsErrorCode.RoomFull, full.ErrorCode);

            VlbsRoomResponse joinable = RoomUdp.List(
                query4, RoomUdp.Filter(map: "Dust 2", joinableOnly: true));
            Assert.True(joinable.Ok);
            Assert.Single(joinable.Rooms);
            Assert.Equal("Комната A", joinable.Rooms[0].Name);

            VlbsRoomResponse openOnly = RoomUdp.List(query4, RoomUdp.Filter(openOnly: true));
            Assert.Equal(4, openOnly.Rooms.Length);
            Assert.DoesNotContain(openOnly.Rooms, room => room.Name == "Закрытая");

            VlbsRoomResponse noPassword = RoomUdp.List(query4, RoomUdp.Filter(noPassword: true));
            Assert.Equal(4, noPassword.Rooms.Length);
            Assert.DoesNotContain(noPassword.Rooms, room => room.Name == "Пароль");
        }

        private static TestClient CreateHost(
            TestServer server,
            string login,
            string roomName,
            byte mode,
            string map,
            byte maxPlayers,
            out int roomId,
            string password = null,
            bool closed = false)
        {
            TestClient client = RoomUdp.Connect(server.Port);
            RoomUdp.Register(client, login, login);
            VlbsRoomResponse response = RoomUdp.Create(
                client, roomName, mode, map, maxPlayers, password ?? string.Empty, closed);
            Assert.True(response.Ok, "create failed: " + response.ErrorCode);
            roomId = response.Room.Summary.RoomId;
            return client;
        }

        private static void AssertOnly(VlbsRoomResponse response, string roomName)
        {
            Assert.True(response.Ok);
            Assert.Single(response.Rooms);
            Assert.Equal(roomName, response.Rooms[0].Name);
        }
    }
}
