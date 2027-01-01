using Vlbs.Protocol;
using Xunit;

namespace Vlbs.Tests
{
    public class RoomRoundIntegrationTests
    {
        [Fact]
        public void Round_IsStoredInSummary_SurvivesSetMap_AndChangesBySetSettings()
        {
            using TestServer server = TestServer.Start(withRooms: true);
            using TestClient master = RoomUdp.Connect(server.Port);
            RoomUdp.Register(master, "master", "Мастер");

            VlbsRoomResponse created = RoomUdp.Send(
                master, VlbsRoomAction.Create,
                settings: RoomUdp.Settings("Раунды", round: 2));
            Assert.True(created.Ok, "create failed: " + created.ErrorCode);
            Assert.Equal((byte)2, created.Room.Summary.Round);
            int roomId = created.Room.Summary.RoomId;

            VlbsRoomResponse listed = RoomUdp.List(master);
            Assert.True(listed.Ok);
            Assert.Equal((byte)2, listed.Rooms[0].Round);

            VlbsRoomResponse setMap = RoomUdp.SetMap(master, roomId, "Mirage");
            Assert.True(setMap.Ok, "setmap failed: " + setMap.ErrorCode);
            Assert.Equal((byte)2, setMap.Room.Summary.Round);

            VlbsRoomResponse setSettings = RoomUdp.SetSettings(
                master, roomId, RoomUdp.Settings("Раунды", round: 3));
            Assert.True(setSettings.Ok, "set settings failed: " + setSettings.ErrorCode);
            Assert.Equal((byte)3, setSettings.Room.Summary.Round);

            VlbsRoomResponse reset = RoomUdp.SetSettings(
                master, roomId, RoomUdp.Settings("Раунды", round: 0));
            Assert.True(reset.Ok, "reset failed: " + reset.ErrorCode);
            Assert.Equal((byte)0, reset.Room.Summary.Round);
        }

        [Fact]
        public void Round_OutOfRange_IsRejectedWithInvalidRoomSettings()
        {
            using TestServer server = TestServer.Start(withRooms: true);
            using TestClient master = RoomUdp.Connect(server.Port);
            using TestClient guest = RoomUdp.Connect(server.Port);
            RoomUdp.Register(master, "master", "Мастер");
            RoomUdp.Register(guest, "guest", "Гость");

            VlbsRoomResponse created = RoomUdp.Send(
                master, VlbsRoomAction.Create,
                settings: RoomUdp.Settings("Раунды"));
            Assert.True(created.Ok, "create failed: " + created.ErrorCode);
            int roomId = created.Room.Summary.RoomId;

            VlbsRoomResponse tooHigh = RoomUdp.SetSettings(
                master, roomId, RoomUdp.Settings("Раунды", round: 4));
            Assert.False(tooHigh.Ok);
            Assert.Equal(VlbsErrorCode.InvalidRoomSettings, tooHigh.ErrorCode);

            VlbsRoomResponse createTooHigh = RoomUdp.Send(
                guest, VlbsRoomAction.Create,
                settings: RoomUdp.Settings("Другая", round: 4));
            Assert.False(createTooHigh.Ok);
            Assert.Equal(VlbsErrorCode.InvalidRoomSettings, createTooHigh.ErrorCode);
        }
    }
}
