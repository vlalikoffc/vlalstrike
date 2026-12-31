using Vlbs.Protocol;
using Vlbs.Server.Rooms;
using Xunit;

namespace Vlbs.Tests
{
    public class RoomRulesIntegrationTests
    {
        [Fact]
        public void AllGameModes_AcceptedAndMaskContainsAllModes()
        {
            using TestServer server = TestServer.Start(withRooms: true);
            using TestClient client = RoomUdp.Connect(server.Port);
            RoomUdp.Register(client, "modes", "Режимы");

            VlbsRoomResponse list = RoomUdp.List(client);
            Assert.True(list.Ok);
            Assert.Equal(RoomRules.AllModeMask, list.AvailableModeMask);
            Assert.NotEqual(0u, list.AvailableModeMask & (1u << 17));
            Assert.NotEqual(0u, list.AvailableModeMask & (1u << 20));
            Assert.Equal(0u, list.AvailableModeMask & (1u << 13));

            for (int mode = 0; mode <= 22; mode++)
            {
                if (mode == 13)
                {
                    continue;
                }
                string map = "Карта " + mode;
                VlbsRoomResponse created = RoomUdp.Create(
                    client, "Режим " + mode, (byte)mode, map, 12);
                Assert.True(created.Ok, "mode " + mode + " failed: " + created.ErrorCode);
                Assert.Equal(mode, created.Room.Summary.Mode);
                Assert.Equal(map, created.Room.Summary.Map);
                Assert.True(RoomUdp.Leave(client, created.Room.Summary.RoomId).Ok);
            }

            VlbsRoomResponse invalid = RoomUdp.Create(client, "Режим 13", 13, "Dust 2", 12);
            Assert.False(invalid.Ok);
            Assert.Equal(VlbsErrorCode.InvalidRoomSettings, invalid.ErrorCode);
        }

        [Fact]
        public void CustomAndMeetingRooms_ListedAndQuickJoinedByRegularPlayer()
        {
            using TestServer server = TestServer.Start(withRooms: true, admins: new[] { "boss" });
            using TestClient creator = RoomUdp.Connect(server.Port);
            using TestClient observer = RoomUdp.Connect(server.Port);
            using TestClient guest = RoomUdp.Connect(server.Port);
            RoomUdp.Register(creator, "creator", "Создатель");
            RoomUdp.Register(observer, "observer", "Наблюдатель");
            RoomUdp.Register(guest, "guest", "Гость");

            VlbsRoomSettings settings = RoomUdp.Settings(
                "Своя сходка", 20, "c1", 12,
                previousMap: "Dust 2", nextMap: "Mirage",
                of: true, ml: 7, c1: new[] { 1, 2, 3 }, c2: 42, c3: "bundle://x");
            VlbsRoomResponse created = RoomUdp.Send(creator, VlbsRoomAction.Create, settings: settings);
            Assert.True(created.Ok, "create failed: " + created.ErrorCode);
            VlbsRoomSummary summary = created.Room.Summary;
            Assert.Equal(20, summary.Mode);
            Assert.Equal("c1", summary.Map);
            Assert.False(summary.InMatch);
            Assert.Equal("Dust 2", summary.PreviousMap);
            Assert.Equal("Mirage", summary.NextMap);
            Assert.True(summary.Of);
            Assert.Equal(7, summary.Ml);
            Assert.Equal(new[] { 1, 2, 3 }, summary.C1);
            Assert.Equal(42, summary.C2);
            Assert.Equal("bundle://x", summary.C3);
            VlbsRoomListPush push = RoomUdp.ExpectListPush(observer);
            Assert.Equal(summary.RoomId, push.RoomId);
            Assert.Equal(20, push.Room.Mode);
            RoomUdp.Drain(creator);
            RoomUdp.Drain(observer);
            RoomUdp.Drain(guest);

            VlbsRoomResponse list = RoomUdp.List(
                observer, RoomUdp.Filter(modeMask: 1u << 20, map: "c1"));
            Assert.True(list.Ok);
            Assert.Single(list.Rooms);
            Assert.Equal(summary.RoomId, list.Rooms[0].RoomId);
            Assert.Equal("c1", list.Rooms[0].Map);
            Assert.Equal(new[] { 1, 2, 3 }, list.Rooms[0].C1);

            VlbsRoomResponse find = RoomUdp.Find(observer, RoomUdp.Filter(map: "c1"));
            Assert.True(find.Ok);
            Assert.Single(find.Rooms);

            VlbsRoomResponse quick = RoomUdp.QuickJoin(guest);
            Assert.True(quick.Ok, "quick join failed: " + quick.ErrorCode);
            Assert.Equal(summary.RoomId, quick.Room.Summary.RoomId);
            Assert.Equal(2, quick.Room.Summary.PlayerCount);
            Assert.Equal(20, quick.Room.Summary.Mode);
            Assert.Equal("c1", quick.Room.Summary.Map);

            VlbsRoomSync sync = RoomUdp.ExpectSync(creator);
            Assert.Equal((byte)VlbsRoomSyncEvent.Updated, sync.Event);
            Assert.Equal(2, sync.Room.Summary.PlayerCount);
            Assert.Equal(20, sync.Room.Summary.Mode);
            Assert.Equal("c1", sync.Room.Summary.Map);
            Assert.Equal("Dust 2", sync.Room.Summary.PreviousMap);
            Assert.Equal(new[] { 1, 2, 3 }, sync.Room.Summary.C1);
            RoomUdp.ExpectListPush(creator);
            RoomUdp.ExpectListPush(observer);
        }

        [Fact]
        public void SetSettings_UpdatesCustomProperties()
        {
            using TestServer server = TestServer.Start(withRooms: true);
            using TestClient host = RoomUdp.Connect(server.Port);
            RoomUdp.Register(host, "host", "Хост");

            VlbsRoomDetail room = RoomUdp.CreateRoom(host, "Настройки");
            VlbsRoomSettings updated = RoomUdp.Settings(
                "Настройки", 17, "My Map", 12,
                previousMap: "A", nextMap: "B",
                of: true, ml: 4, c1: new[] { 9, 8 }, c2: 7, c3: "bundle://y");
            VlbsRoomResponse response = RoomUdp.SetSettings(host, room.Summary.RoomId, updated);
            Assert.True(response.Ok, "update failed: " + response.ErrorCode);
            VlbsRoomSummary summary = response.Room.Summary;
            Assert.Equal(17, summary.Mode);
            Assert.Equal("My Map", summary.Map);
            Assert.Equal("A", summary.PreviousMap);
            Assert.Equal("B", summary.NextMap);
            Assert.True(summary.Of);
            Assert.Equal(4, summary.Ml);
            Assert.Equal(new[] { 9, 8 }, summary.C1);
            Assert.Equal(7, summary.C2);
            Assert.Equal("bundle://y", summary.C3);
        }
    }
}
