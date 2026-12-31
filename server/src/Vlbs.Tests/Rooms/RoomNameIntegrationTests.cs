using Vlbs.Protocol;
using Xunit;

namespace Vlbs.Tests
{
    public class RoomNameIntegrationTests
    {
        [Fact]
        public void Create_RejectsDuplicateNameWithRoomNameTaken()
        {
            using TestServer server = TestServer.Start(withRooms: true);
            using TestClient host = RoomUdp.Connect(server.Port);
            using TestClient other = RoomUdp.Connect(server.Port);
            RoomUdp.Register(host, "host", "Хост");
            RoomUdp.Register(other, "other", "Гость");

            VlbsRoomResponse created = RoomUdp.Create(host, "Дом");
            Assert.True(created.Ok, "create failed: " + created.ErrorCode);
            int roomId = created.Room.Summary.RoomId;

            VlbsRoomResponse duplicate = RoomUdp.Create(other, "Дом");
            Assert.False(duplicate.Ok);
            Assert.Equal(VlbsErrorCode.RoomNameTaken, duplicate.ErrorCode);
            Assert.Equal(1, server.Rooms.RoomCount);

            VlbsRoomResponse padded = RoomUdp.Create(other, "  Дом  ");
            Assert.False(padded.Ok);
            Assert.Equal(VlbsErrorCode.RoomNameTaken, padded.ErrorCode);

            VlbsRoomResponse differentCase = RoomUdp.Create(other, "ДОМ");
            Assert.True(differentCase.Ok, "create failed: " + differentCase.ErrorCode);
            Assert.Equal("ДОМ", differentCase.Room.Summary.Name);
            Assert.Equal(2, server.Rooms.RoomCount);

            VlbsRoomResponse leave = RoomUdp.Leave(host, roomId);
            Assert.True(leave.Ok);
            using TestClient third = RoomUdp.Connect(server.Port);
            RoomUdp.Register(third, "third", "Третий");
            VlbsRoomResponse reused = RoomUdp.Create(third, "Дом");
            Assert.True(reused.Ok, "create failed: " + reused.ErrorCode);
            Assert.Equal("Дом", reused.Room.Summary.Name);
        }

        [Fact]
        public void SetSettings_RenameToTakenNameIsRejected()
        {
            using TestServer server = TestServer.Start(withRooms: true);
            using TestClient host = RoomUdp.Connect(server.Port);
            using TestClient guest = RoomUdp.Connect(server.Port);
            using TestClient late = RoomUdp.Connect(server.Port);
            RoomUdp.Register(host, "host", "Хост");
            RoomUdp.Register(guest, "guest", "Гость");
            RoomUdp.Register(late, "late", "Поздний");

            VlbsRoomResponse created = RoomUdp.Create(host, "Первая");
            Assert.True(created.Ok);
            int roomId = created.Room.Summary.RoomId;
            VlbsRoomResponse second = RoomUdp.Create(guest, "Вторая");
            Assert.True(second.Ok, "create failed: " + second.ErrorCode);

            VlbsRoomResponse taken = RoomUdp.SetSettings(
                host, roomId, RoomUdp.Settings("Вторая", 0, "Dust 2", 12));
            Assert.False(taken.Ok);
            Assert.Equal(VlbsErrorCode.RoomNameTaken, taken.ErrorCode);
            VlbsRoomResponse padded = RoomUdp.SetSettings(
                host, roomId, RoomUdp.Settings(" Вторая ", 0, "Dust 2", 12));
            Assert.Equal(VlbsErrorCode.RoomNameTaken, padded.ErrorCode);

            VlbsRoomResponse same = RoomUdp.SetSettings(
                host, roomId, RoomUdp.Settings("Первая", 0, "Dust 2", 12));
            Assert.True(same.Ok, "same-name update failed: " + same.ErrorCode);
            VlbsRoomResponse renamed = RoomUdp.SetSettings(
                host, roomId, RoomUdp.Settings("Третья", 0, "Dust 2", 12));
            Assert.True(renamed.Ok, "rename failed: " + renamed.ErrorCode);
            Assert.Equal("Третья", renamed.Room.Summary.Name);

            VlbsRoomResponse join = RoomUdp.Join(late, "Третья");
            Assert.True(join.Ok, "join failed: " + join.ErrorCode);
            Assert.Equal("Третья", join.Room.Summary.Name);
        }

        [Fact]
        public void JoinByName_TrimsNameAndIgnoresRoomId()
        {
            using TestServer server = TestServer.Start(withRooms: true);
            using TestClient host = RoomUdp.Connect(server.Port);
            using TestClient guest = RoomUdp.Connect(server.Port);
            using TestClient second = RoomUdp.Connect(server.Port);
            using TestClient third = RoomUdp.Connect(server.Port);
            RoomUdp.Register(host, "host", "Хост");
            RoomUdp.Register(guest, "guest", "Гость");
            RoomUdp.Register(second, "second", "Второй");
            RoomUdp.Register(third, "third", "Третий");

            VlbsRoomResponse created = RoomUdp.Create(host, "По имени");
            Assert.True(created.Ok);
            int roomId = created.Room.Summary.RoomId;

            VlbsRoomRequest join = RoomUdp.Request(
                VlbsRoomAction.Join, RoomUdp.NextRequestId(), roomId: 999999, roomName: " По имени ");
            VlbsRoomResponse joined = RoomUdp.Send(guest, join);
            Assert.True(joined.Ok, "join failed: " + joined.ErrorCode);
            Assert.Equal("По имени", joined.Room.Summary.Name);
            Assert.Equal(2, joined.Room.Summary.PlayerCount);

            VlbsRoomResponse unknown = RoomUdp.Send(second, RoomUdp.Request(
                VlbsRoomAction.Join, RoomUdp.NextRequestId(), roomId: roomId, roomName: "Нет такой"));
            Assert.False(unknown.Ok);
            Assert.Equal(VlbsErrorCode.RoomNotFound, unknown.ErrorCode);

            VlbsRoomResponse empty = RoomUdp.Send(third, RoomUdp.Request(
                VlbsRoomAction.Join, RoomUdp.NextRequestId(), roomId: roomId));
            Assert.False(empty.Ok);
            Assert.Equal(VlbsErrorCode.RoomNotFound, empty.ErrorCode);
        }

        [Fact]
        public void ActionTen_IsRejectedAsUnknown()
        {
            using TestServer server = TestServer.Start(withRooms: true);
            using TestClient client = RoomUdp.Connect(server.Port);
            RoomUdp.Register(client, "player1", "Игрок");

            VlbsRoomRequest request = RoomUdp.Request((VlbsRoomAction)10, RoomUdp.NextRequestId());
            client.Send(VlbsPacketType.RoomRequest, request, client.SessionId);
            VlbsError error = RoomUdp.ExpectError(client);
            Assert.Equal(VlbsErrorCode.UnknownAction, error.Code);
        }
    }
}
