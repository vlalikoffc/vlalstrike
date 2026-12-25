using System;
using Vlbs.Protocol;
using Vlbs.Server;
using Xunit;

namespace Vlbs.Tests
{
    public class RoomLobbyIntegrationTests
    {
        [Fact]
        public void CreateJoinLeaveKick_BroadcastsSyncAndListPushes()
        {
            using TestServer server = TestServer.Start(withRooms: true);
            using TestClient first = RoomUdp.Connect(server.Port);
            using TestClient second = RoomUdp.Connect(server.Port);
            using TestClient third = RoomUdp.Connect(server.Port);
            VlbsProfile firstProfile = RoomUdp.Register(first, "first", "Первый");
            VlbsProfile secondProfile = RoomUdp.Register(second, "second", "Второй");
            VlbsProfile thirdProfile = RoomUdp.Register(third, "third", "Третий");

            VlbsRoomResponse created = RoomUdp.Create(first, "Лобби", maxPlayers: 8);
            Assert.True(created.Ok);
            VlbsRoomDetail detail = created.Room;
            int roomId = detail.Summary.RoomId;
            Assert.Equal(1, detail.Summary.PlayerCount);
            Assert.Equal(1, detail.Summary.OnlineCount);
            Assert.Equal(firstProfile.AccountId, detail.Summary.MasterAccountId);
            Assert.Single(detail.Players);
            Assert.True(detail.Players[0].IsMaster);
            Assert.True(detail.Players[0].Online);
            Assert.Equal("Первый", detail.Players[0].Name);
            AssertUpsert(RoomUdp.ExpectListPush(second), roomId, 1);
            AssertUpsert(RoomUdp.ExpectListPush(third), roomId, 1);
            RoomUdp.Drain(second);
            RoomUdp.Drain(third);

            VlbsRoomResponse joined = RoomUdp.Join(second, roomId);
            Assert.True(joined.Ok);
            Assert.Equal(2, joined.Room.Summary.PlayerCount);
            Assert.Equal(firstProfile.AccountId, joined.Room.Summary.MasterAccountId);
            ExpectMemberUpdate(first, 2);
            AssertUpsert(RoomUdp.ExpectListPush(third), roomId, 2);
            RoomUdp.Drain(third);

            VlbsRoomResponse joinedThird = RoomUdp.Join(third, roomId);
            Assert.True(joinedThird.Ok);
            Assert.Equal(3, joinedThird.Room.Summary.PlayerCount);
            ExpectMemberUpdate(first, 3);
            ExpectMemberUpdate(second, 3);

            VlbsRoomResponse left = RoomUdp.Leave(second, roomId);
            Assert.True(left.Ok);
            Assert.Null(left.Room);
            ExpectMemberUpdate(first, 2);
            ExpectMemberUpdate(third, 2);
            RoomUdp.ExpectNoPacket(second, 250);

            VlbsRoomResponse kicked = RoomUdp.Kick(first, roomId, thirdProfile.AccountId);
            Assert.True(kicked.Ok);
            Assert.Equal(1, kicked.Room.Summary.PlayerCount);
            VlbsRoomSync kickedSync = RoomUdp.ExpectSync(third);
            Assert.Equal((byte)VlbsRoomSyncEvent.Kicked, kickedSync.Event);
            Assert.Equal(roomId, kickedSync.RoomId);
            Assert.Null(kickedSync.Room);
            AssertUpsert(RoomUdp.ExpectListPush(third), roomId, 1);
            AssertUpsert(RoomUdp.ExpectListPush(second), roomId, 1);
            RoomUdp.ExpectNoPacket(first, 250);

            Assert.Equal(1, server.Rooms.RoomCount);
            VlbsRoomResponse closed = RoomUdp.Leave(first, roomId);
            Assert.True(closed.Ok);
            Assert.Equal(0, server.Rooms.RoomCount);
            VlbsRoomListPush removedSecond = RoomUdp.ExpectListPush(second);
            Assert.Equal((byte)VlbsRoomListChange.Remove, removedSecond.Change);
            Assert.Equal(roomId, removedSecond.RoomId);
            VlbsRoomListPush removedThird = RoomUdp.ExpectListPush(third);
            Assert.Equal((byte)VlbsRoomListChange.Remove, removedThird.Change);
            Assert.Equal(roomId, removedThird.RoomId);
            RoomUdp.ExpectNoPacket(first, 250);
        }

        [Fact]
        public void KickLeaveAndQueries_ValidateMembershipMasterAndRoomId()
        {
            using TestServer server = TestServer.Start(withRooms: true);
            using TestClient first = RoomUdp.Connect(server.Port);
            using TestClient second = RoomUdp.Connect(server.Port);
            using TestClient third = RoomUdp.Connect(server.Port);
            VlbsProfile firstProfile = RoomUdp.Register(first, "first", "Первый");
            VlbsProfile secondProfile = RoomUdp.Register(second, "second", "Второй");
            VlbsProfile thirdProfile = RoomUdp.Register(third, "third", "Третий");

            VlbsRoomDetail room = RoomUdp.CreateRoom(first, "Проверка");
            int roomId = room.Summary.RoomId;
            RoomUdp.ExpectListPush(second);
            RoomUdp.ExpectListPush(third);
            RoomUdp.Drain(second);
            RoomUdp.Drain(third);

            Assert.True(RoomUdp.Join(second, roomId).Ok);
            ExpectMemberUpdate(first, 2);
            RoomUdp.ExpectListPush(third);
            RoomUdp.Drain(third);

            Assert.Equal(VlbsErrorCode.NotRoomMaster,
                RoomUdp.Kick(second, roomId, thirdProfile.AccountId).ErrorCode);
            Assert.Equal(VlbsErrorCode.NotRoomMaster,
                RoomUdp.Kick(second, roomId, firstProfile.AccountId).ErrorCode);
            Assert.Equal(VlbsErrorCode.NotRoomMaster,
                RoomUdp.SetSettings(second, roomId, RoomUdp.Settings("Чужая")).ErrorCode);
            Assert.Equal(VlbsErrorCode.NotRoomMaster,
                RoomUdp.SetOpen(second, roomId, false).ErrorCode);

            Assert.Equal(VlbsErrorCode.NotAllowed,
                RoomUdp.Kick(first, roomId, firstProfile.AccountId).ErrorCode);
            Assert.Equal(VlbsErrorCode.PlayerNotFound,
                RoomUdp.Kick(first, roomId, 999999).ErrorCode);
            Assert.Equal(VlbsErrorCode.PlayerNotFound,
                RoomUdp.Kick(first, roomId, 0).ErrorCode);
            Assert.Equal(VlbsErrorCode.RoomNotFound,
                RoomUdp.Kick(first, roomId + 100, secondProfile.AccountId).ErrorCode);
            Assert.Equal(VlbsErrorCode.RoomNotFound,
                RoomUdp.Leave(second, roomId + 100).ErrorCode);
            Assert.Equal(VlbsErrorCode.RoomNotFound,
                RoomUdp.Leave(first, roomId + 100).ErrorCode);

            Assert.Equal(VlbsErrorCode.NotInRoom,
                RoomUdp.Leave(third, 0).ErrorCode);
            Assert.Equal(VlbsErrorCode.NotInRoom,
                RoomUdp.Kick(third, roomId, secondProfile.AccountId).ErrorCode);
            Assert.Equal(VlbsErrorCode.NotInRoom,
                RoomUdp.SetSettings(third, roomId, RoomUdp.Settings("Чужая")).ErrorCode);
            Assert.Equal(VlbsErrorCode.NotInRoom,
                RoomUdp.SetOpen(third, roomId, false).ErrorCode);
            Assert.Equal(VlbsErrorCode.RoomNotFound,
                RoomUdp.Join(third, 999).ErrorCode);
            Assert.Equal(VlbsErrorCode.RoomNotFound,
                RoomUdp.Join(third, 0).ErrorCode);

            Assert.Equal(VlbsErrorCode.AlreadyInRoom,
                RoomUdp.Create(first, "Дубль").ErrorCode);
            Assert.Equal(VlbsErrorCode.AlreadyInRoom,
                RoomUdp.Join(first, roomId).ErrorCode);
            Assert.Equal(VlbsErrorCode.AlreadyInRoom,
                RoomUdp.Join(first, 999).ErrorCode);

            Assert.True(RoomUdp.Leave(second, 0).Ok);
            ExpectMemberUpdate(first, 1);
            RoomUdp.ExpectListPush(third);
            RoomUdp.Drain(third);

            VlbsRoomDetail other = RoomUdp.CreateRoom(third, "Третья");
            Assert.Equal(VlbsErrorCode.AlreadyInRoom,
                RoomUdp.Create(third, "Ещё").ErrorCode);
            Assert.Equal(VlbsErrorCode.AlreadyInRoom,
                RoomUdp.Join(third, other.Summary.RoomId).ErrorCode);
            RoomUdp.ExpectListPush(first);
            RoomUdp.ExpectListPush(second);
            RoomUdp.Drain(first);
            RoomUdp.Drain(second);

            Assert.True(RoomUdp.Leave(third, other.Summary.RoomId).Ok);
            RoomUdp.ExpectListPush(first);
            RoomUdp.ExpectListPush(second);
            RoomUdp.Drain(first);
            RoomUdp.Drain(second);

            Assert.True(RoomUdp.Leave(first, roomId).Ok);
            RoomUdp.ExpectListPush(second);
            RoomUdp.ExpectListPush(third);
            Assert.Equal(0, server.Rooms.RoomCount);
        }

        [Fact]
        public void SetSettingsAndSetOpen_BroadcastChangesAndRejectInvalidValues()
        {
            using TestServer server = TestServer.Start(withRooms: true);
            using TestClient master = RoomUdp.Connect(server.Port);
            using TestClient member = RoomUdp.Connect(server.Port);
            using TestClient observer = RoomUdp.Connect(server.Port);
            VlbsProfile masterProfile = RoomUdp.Register(master, "master", "Мастер");
            RoomUdp.Register(member, "member", "Участник");
            RoomUdp.Register(observer, "observer", "Наблюдатель");

            VlbsRoomDetail room = RoomUdp.CreateRoom(master, "Настройки");
            int roomId = room.Summary.RoomId;
            RoomUdp.ExpectListPush(member);
            RoomUdp.ExpectListPush(observer);
            RoomUdp.Drain(member);
            RoomUdp.Drain(observer);
            Assert.True(RoomUdp.Join(member, roomId).Ok);
            ExpectMemberUpdate(master, 2);
            RoomUdp.ExpectListPush(observer);
            RoomUdp.Drain(observer);

            VlbsRoomSettings updated = RoomUdp.Settings(
                "Новая", 12, "Dust 2", 16, "pass1234", false, false, 5, true);
            VlbsRoomResponse settingsResponse = RoomUdp.SetSettings(master, roomId, updated);
            Assert.True(settingsResponse.Ok);
            VlbsRoomSummary summary = settingsResponse.Room.Summary;
            Assert.Equal("Новая", summary.Name);
            Assert.Equal(12, summary.Mode);
            Assert.Equal(16, summary.MaxPlayers);
            Assert.True(summary.HasPassword);
            Assert.True(summary.Bomb2);
            Assert.Equal(5, summary.OnlyWeaponId);
            Assert.True(summary.Revision > room.Summary.Revision);
            VlbsRoomSync memberSync = RoomUdp.ExpectSync(member);
            Assert.Equal((byte)VlbsRoomSyncEvent.Updated, memberSync.Event);
            Assert.Equal("Новая", memberSync.Room.Summary.Name);
            Assert.Equal((byte)VlbsRoomListChange.Upsert, RoomUdp.ExpectListPush(member).Change);
            VlbsRoomListPush observerPush = RoomUdp.ExpectListPush(observer);
            Assert.Equal("Новая", observerPush.Room.Name);
            Assert.True(observerPush.Room.HasPassword);
            RoomUdp.Drain(observer);

            VlbsRoomResponse invalid = RoomUdp.SetSettings(master, roomId,
                RoomUdp.Settings("Мало", 12, "Dust 2", 1));
            Assert.Equal(VlbsErrorCode.InvalidRoomSettings, invalid.ErrorCode);
            invalid = RoomUdp.SetSettings(master, roomId,
                RoomUdp.Settings("Плохое\nимя", 12, "Dust 2", 16));
            Assert.Equal(VlbsErrorCode.InvalidRoomSettings, invalid.ErrorCode);
            invalid = RoomUdp.SetSettings(master, roomId,
                RoomUdp.Settings("Карта", 12, "c1", 16));
            Assert.Equal(VlbsErrorCode.CustomMapForbidden, invalid.ErrorCode);
            invalid = RoomUdp.SetSettings(master, roomId,
                RoomUdp.Settings("Сходка", 20, "Meeting", 16));
            Assert.Equal(VlbsErrorCode.NotAdmin, invalid.ErrorCode);
            invalid = RoomUdp.SetSettings(master, roomId,
                RoomUdp.Settings("Сброс", 12, "Dust 2", 16, "pass1234", false, true));
            Assert.Equal(VlbsErrorCode.InvalidRoomSettings, invalid.ErrorCode);
            RoomUdp.ExpectNoPacket(member, 250);
            RoomUdp.ExpectNoPacket(observer, 250);

            VlbsRoomResponse closed = RoomUdp.SetOpen(master, roomId, false);
            Assert.True(closed.Ok);
            Assert.False(closed.Room.Summary.IsOpen);
            VlbsRoomSync closedSync = RoomUdp.ExpectSync(member);
            Assert.False(closedSync.Room.Summary.IsOpen);
            RoomUdp.ExpectListPush(member);
            RoomUdp.ExpectListPush(observer);

            VlbsRoomResponse start = RoomUdp.StartMatch(master, roomId);
            Assert.False(start.Ok);
            Assert.Equal(VlbsErrorCode.MatchUnavailable, start.ErrorCode);
            Assert.Equal(masterProfile.AccountId,
                settingsResponse.Room.Summary.MasterAccountId);
        }

        [Fact]
        public void PasswordFlow_RequiredWrongCorrectKeptAndCleared()
        {
            using TestServer server = TestServer.Start(withRooms: true);
            using TestClient master = RoomUdp.Connect(server.Port);
            using TestClient guest = RoomUdp.Connect(server.Port);
            RoomUdp.Register(master, "master", "Мастер");
            RoomUdp.Register(guest, "guest", "Гость");

            VlbsRoomResponse created = RoomUdp.Create(
                master, "Секретная", password: "pass1234");
            Assert.True(created.Ok);
            Assert.True(created.Room.Summary.HasPassword);
            int roomId = created.Room.Summary.RoomId;
            RoomUdp.ExpectListPush(guest);
            RoomUdp.Drain(guest);

            Assert.Equal(VlbsErrorCode.RoomPasswordRequired,
                RoomUdp.Join(guest, roomId).ErrorCode);
            Assert.Equal(VlbsErrorCode.BadRoomPassword,
                RoomUdp.Join(guest, roomId, "wrong-pass").ErrorCode);
            Assert.True(RoomUdp.Join(guest, roomId, "pass1234").Ok);
            ExpectMemberUpdate(master, 2);

            VlbsRoomResponse rename = RoomUdp.SetSettings(master, roomId,
                RoomUdp.Settings("Секретная", 0, "Dust 2", 12));
            Assert.True(rename.Ok);
            Assert.True(rename.Room.Summary.HasPassword);
            ExpectMemberUpdate(guest, 2);

            Assert.True(RoomUdp.SetOpen(master, roomId, false).Ok);
            ExpectMemberUpdate(guest, 2);
            using TestClient late = RoomUdp.Connect(server.Port);
            RoomUdp.Register(late, "late", "Поздний");
            Assert.Equal(VlbsErrorCode.RoomClosed,
                RoomUdp.Join(late, roomId, "pass1234").ErrorCode);
            Assert.True(RoomUdp.SetOpen(master, roomId, true).Ok);
            ExpectMemberUpdate(guest, 2);
            Assert.Equal(VlbsErrorCode.RoomPasswordRequired,
                RoomUdp.Join(late, roomId).ErrorCode);

            Assert.Equal(VlbsErrorCode.InvalidRoomSettings,
                RoomUdp.SetSettings(master, roomId,
                    RoomUdp.Settings("Секретная", 0, "Dust 2", 12, "pass1234", false, true)).ErrorCode);

            VlbsRoomResponse cleared = RoomUdp.SetSettings(master, roomId,
                RoomUdp.Settings("Секретная", 0, "Dust 2", 12, "", false, true));
            Assert.True(cleared.Ok);
            Assert.False(cleared.Room.Summary.HasPassword);
            ExpectMemberUpdate(guest, 2);
            Assert.True(RoomUdp.Join(late, roomId).Ok);
            ExpectMemberUpdate(master, 3);
            ExpectMemberUpdate(guest, 3);
        }

        [Fact]
        public void RateLimit_RejectsSeventhRequestAndResetsByClock()
        {
            using TestServer server = TestServer.Start(withRooms: true, roomRateLimit: 6);
            using TestClient first = RoomUdp.Connect(server.Port);
            using TestClient second = RoomUdp.Connect(server.Port);
            RoomUdp.Register(first, "first", "Первый");
            RoomUdp.Register(second, "second", "Второй");

            ulong sixthId = 0;
            for (int i = 1; i <= 6; i++)
            {
                ulong requestId = (ulong)(1000 + i);
                VlbsRoomResponse ok = RoomUdp.Send(first, VlbsRoomAction.List, requestId);
                Assert.True(ok.Ok);
                Assert.Equal(requestId, ok.RequestId);
                if (i == 6)
                {
                    sixthId = requestId;
                }
            }

            VlbsRoomResponse limited = RoomUdp.Send(first, VlbsRoomAction.List, 1007);
            Assert.False(limited.Ok);
            Assert.Equal(VlbsErrorCode.RateLimited, limited.ErrorCode);
            Assert.Equal(1007UL, limited.RequestId);
            Assert.Equal((byte)VlbsRoomAction.List, limited.Action);

            VlbsRoomResponse replay = RoomUdp.Send(first, VlbsRoomAction.List, sixthId);
            Assert.True(replay.Ok);
            Assert.Equal(sixthId, replay.RequestId);

            Assert.True(RoomUdp.Send(second, VlbsRoomAction.List, 1008).Ok);

            server.Clock.Advance(TimeSpan.FromSeconds(10));
            VlbsRoomResponse reset = RoomUdp.Send(first, VlbsRoomAction.List, 1009);
            Assert.True(reset.Ok);
            Assert.Equal(1009UL, reset.RequestId);
        }

        private static void ExpectMemberUpdate(TestClient client, int playerCount)
        {
            VlbsRoomSync sync = RoomUdp.ExpectSync(client);
            Assert.Equal((byte)VlbsRoomSyncEvent.Updated, sync.Event);
            Assert.Equal(playerCount, sync.Room.Summary.PlayerCount);
            AssertUpsert(RoomUdp.ExpectListPush(client), sync.RoomId, playerCount);
        }

        private static void AssertUpsert(VlbsRoomListPush push, int roomId, int playerCount)
        {
            Assert.Equal((byte)VlbsRoomListChange.Upsert, push.Change);
            Assert.Equal(roomId, push.RoomId);
            Assert.NotNull(push.Room);
            Assert.Equal(playerCount, push.Room.PlayerCount);
        }
    }
}
