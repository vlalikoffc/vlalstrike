using System;
using Vlbs.Protocol;
using Vlbs.Server;
using Xunit;

namespace Vlbs.Tests
{
    public class RoomLifecycleIntegrationTests
    {
        [Fact]
        public void MasterMigration_OnLeaveAndImmediateDisconnect()
        {
            using TestServer server = TestServer.Start(withRooms: true);
            using TestClient first = RoomUdp.Connect(server.Port);
            using TestClient second = RoomUdp.Connect(server.Port);
            VlbsProfile firstProfile = RoomUdp.Register(first, "first", "Первый");
            VlbsProfile secondProfile = RoomUdp.Register(second, "second", "Второй");

            VlbsRoomDetail room = RoomUdp.CreateRoom(first, "Мастер");
            int roomId = room.Summary.RoomId;
            RoomUdp.ExpectListPush(second);
            RoomUdp.Drain(second);
            Assert.True(RoomUdp.Join(second, "Мастер").Ok);
            ExpectUpdated(first, 2, 2, firstProfile.AccountId);

            VlbsRoomResponse left = RoomUdp.Leave(first, roomId);
            Assert.True(left.Ok);
            VlbsRoomSync promoted = ExpectUpdatedWithMasterEvent(
                second, 1, 1, secondProfile.AccountId);
            Assert.True(promoted.Room.Players[0].IsMaster);
            Assert.Equal(secondProfile.AccountId, promoted.Room.Players[0].AccountId);

            using TestClient third = RoomUdp.Connect(server.Port);
            VlbsProfile thirdProfile = RoomUdp.Register(third, "third", "Третий");
            Assert.True(RoomUdp.Join(third, "Мастер").Ok);
            ExpectUpdated(second, 2, 2, secondProfile.AccountId);

            second.Dispose();
            VlbsRoomSync migrated = ExpectUpdatedWithMasterEvent(
                third, 2, 1, thirdProfile.AccountId);
            VlbsRoomPlayer promotedThird = Array.Find(
                migrated.Room.Players, player => player.AccountId == thirdProfile.AccountId);
            VlbsRoomPlayer offlineSecond = Array.Find(
                migrated.Room.Players, player => player.AccountId == secondProfile.AccountId);
            Assert.NotNull(promotedThird);
            Assert.True(promotedThird.IsMaster);
            Assert.True(promotedThird.Online);
            Assert.NotNull(offlineSecond);
            Assert.False(offlineSecond.IsMaster);
            Assert.False(offlineSecond.Online);
        }

        [Fact]
        public void GraceLobby_KeepsOfflineMemberAndReconnectRestoresOnline()
        {
            using TestServer server = TestServer.Start(withRooms: true, roomGraceSeconds: 30);
            using TestClient owner = RoomUdp.Connect(server.Port);
            using TestClient guest = RoomUdp.Connect(server.Port);
            VlbsProfile ownerProfile = RoomUdp.Register(owner, "owner", "Владелец");
            VlbsProfile guestProfile = RoomUdp.Register(guest, "guest", "Гость");

            VlbsRoomDetail room = RoomUdp.CreateRoom(owner, "Grace");
            int roomId = room.Summary.RoomId;
            RoomUdp.ExpectListPush(guest);
            RoomUdp.Drain(guest);
            Assert.True(RoomUdp.Join(guest, "Grace").Ok);
            ExpectUpdated(owner, 2, 2, ownerProfile.AccountId);

            guest.Dispose();
            VlbsRoomSync offline = ExpectUpdated(owner, 2, 1, ownerProfile.AccountId);
            Assert.Equal(2, offline.Room.Summary.PlayerCount);
            Assert.False(offline.Room.Players[1].Online);

            VlbsRoomResponse own = RoomUdp.List(owner);
            Assert.True(own.Ok);
            Assert.NotNull(own.Room);
            Assert.Equal(2, own.Room.Summary.PlayerCount);
            Assert.Equal(1, own.Room.Summary.OnlineCount);
            Assert.False(own.Room.Players[1].Online);

            using TestClient reconnected = RoomUdp.Connect(server.Port);
            VlbsProfile profile = RoomUdp.Login(reconnected, "guest");
            Assert.Equal(guestProfile.AccountId, profile.AccountId);
            VlbsRoomSync restored = RoomUdp.ExpectSync(reconnected);
            Assert.Equal((byte)VlbsRoomSyncEvent.Updated, restored.Event);
            Assert.Equal(roomId, restored.RoomId);
            Assert.Equal(2, restored.Room.Summary.OnlineCount);
            Assert.Equal(2, restored.Room.Summary.PlayerCount);
            Assert.True(restored.Room.Players[1].Online);
            Assert.Equal(ownerProfile.AccountId, restored.Room.Summary.MasterAccountId);
            RoomUdp.ExpectListPush(reconnected);

            VlbsRoomSync ownerSync = RoomUdp.ExpectSync(owner);
            Assert.Equal(2, ownerSync.Room.Summary.OnlineCount);
            Assert.True(ownerSync.Room.Players[1].Online);
            RoomUdp.ExpectListPush(owner);
        }

        [Fact]
        public void GraceExpiry_RemovesOfflineMemberAndClosesEmptyRoom()
        {
            using TestServer server = TestServer.Start(withRooms: true, roomGraceSeconds: 30);
            using TestClient owner = RoomUdp.Connect(server.Port);
            using TestClient guest = RoomUdp.Connect(server.Port);
            VlbsProfile ownerProfile = RoomUdp.Register(owner, "owner", "Владелец");
            RoomUdp.Register(guest, "guest", "Гость");

            VlbsRoomDetail room = RoomUdp.CreateRoom(owner, "Истечение");
            int roomId = room.Summary.RoomId;
            RoomUdp.ExpectListPush(guest);
            RoomUdp.Drain(guest);
            Assert.True(RoomUdp.Join(guest, "Истечение").Ok);
            ExpectUpdated(owner, 2, 2, ownerProfile.AccountId);

            using TestClient observer = RoomUdp.Connect(server.Port);
            RoomUdp.Register(observer, "observer", "Наблюдатель");

            guest.Dispose();
            ExpectUpdated(owner, 2, 1, ownerProfile.AccountId);
            VlbsRoomListPush offlinePush = RoomUdp.ExpectListPush(observer);
            Assert.Equal((byte)VlbsRoomListChange.Upsert, offlinePush.Change);
            Assert.Equal(2, offlinePush.Room.PlayerCount);
            Assert.Equal(1, offlinePush.Room.OnlineCount);

            server.Clock.Advance(TimeSpan.FromSeconds(31));
            VlbsRoomSync expired = RoomUdp.ExpectSync(owner, 5000);
            Assert.Equal((byte)VlbsRoomSyncEvent.Updated, expired.Event);
            Assert.Equal(1, expired.Room.Summary.PlayerCount);
            Assert.Equal(1, expired.Room.Summary.OnlineCount);
            Assert.Single(expired.Room.Players);
            Assert.Equal(ownerProfile.AccountId, expired.Room.Players[0].AccountId);
            RoomUdp.ExpectListPush(owner);
            VlbsRoomListPush afterExpiry = RoomUdp.ExpectListPush(observer);
            Assert.Equal((byte)VlbsRoomListChange.Upsert, afterExpiry.Change);
            Assert.Equal(1, afterExpiry.Room.PlayerCount);
            Assert.Equal(1, afterExpiry.Room.OnlineCount);

            owner.Dispose();
            VlbsRoomListPush ownerOffline = RoomUdp.ExpectListPush(observer);
            Assert.Equal((byte)VlbsRoomListChange.Upsert, ownerOffline.Change);
            Assert.Equal(1, ownerOffline.Room.PlayerCount);
            Assert.Equal(0, ownerOffline.Room.OnlineCount);
            Assert.Equal(1, server.Rooms.RoomCount);

            server.Clock.Advance(TimeSpan.FromSeconds(31));
            VlbsRoomListPush closed = RoomUdp.ExpectListPush(observer, 5000);
            Assert.Equal((byte)VlbsRoomListChange.Remove, closed.Change);
            Assert.Equal(roomId, closed.RoomId);
            Assert.Equal(0, server.Rooms.RoomCount);
        }

        [Fact]
        public void GraceZero_RemovesMemberAndClosesRoomImmediately()
        {
            using TestServer server = TestServer.Start(withRooms: true, roomGraceSeconds: 0);
            using TestClient owner = RoomUdp.Connect(server.Port);
            using TestClient guest = RoomUdp.Connect(server.Port);
            VlbsProfile ownerProfile = RoomUdp.Register(owner, "owner", "Владелец");
            RoomUdp.Register(guest, "guest", "Гость");

            VlbsRoomDetail room = RoomUdp.CreateRoom(owner, "Без grace");
            int roomId = room.Summary.RoomId;
            RoomUdp.ExpectListPush(guest);
            RoomUdp.Drain(guest);
            Assert.True(RoomUdp.Join(guest, "Без grace").Ok);
            ExpectUpdated(owner, 2, 2, ownerProfile.AccountId);

            using TestClient observer = RoomUdp.Connect(server.Port);
            RoomUdp.Register(observer, "observer", "Наблюдатель");

            guest.Dispose();
            VlbsRoomSync removed = ExpectUpdated(owner, 1, 1, ownerProfile.AccountId);
            Assert.Single(removed.Room.Players);
            VlbsRoomListPush leftPush = RoomUdp.ExpectListPush(observer);
            Assert.Equal((byte)VlbsRoomListChange.Upsert, leftPush.Change);
            Assert.Equal(1, leftPush.Room.PlayerCount);

            owner.Dispose();
            VlbsRoomListPush closed = RoomUdp.ExpectListPush(observer);
            Assert.Equal((byte)VlbsRoomListChange.Remove, closed.Change);
            Assert.Equal(roomId, closed.RoomId);
            Assert.Equal(0, server.Rooms.RoomCount);
        }

        [Fact]
        public void ServerRestart_LosesRoomsButKeepsAccounts()
        {
            using TempDatabase database = new TempDatabase();
            int oldRoomId;
            long accountId;
            using (TestServer first = TestServer.Start(withRooms: true, database: database))
            {
                using TestClient client = RoomUdp.Connect(first.Port);
                VlbsProfile profile = RoomUdp.Register(client, "restart", "Рестарт");
                accountId = profile.AccountId;
                VlbsRoomDetail room = RoomUdp.CreateRoom(client, "Временная");
                oldRoomId = room.Summary.RoomId;
                Assert.Equal(1, first.Rooms.RoomCount);
            }

            using TestServer second = TestServer.Start(withRooms: true, database: database);
            using TestClient resumed = RoomUdp.Connect(second.Port);
            VlbsProfile logged = RoomUdp.Login(resumed, "restart");
            Assert.Equal(accountId, logged.AccountId);
            VlbsRoomResponse list = RoomUdp.List(resumed);
            Assert.True(list.Ok);
            Assert.Empty(list.Rooms);
            VlbsRoomResponse join = RoomUdp.Join(resumed, "Временная");
            Assert.False(join.Ok);
            Assert.Equal(VlbsErrorCode.RoomNotFound, join.ErrorCode);
            VlbsRoomResponse quick = RoomUdp.QuickJoin(resumed);
            Assert.Equal(VlbsErrorCode.RoomNotFound, quick.ErrorCode);
            Assert.True(quick.SuggestCreate);
            VlbsRoomResponse created = RoomUdp.Create(resumed, "Новая");
            Assert.True(created.Ok);
            Assert.Equal(1, second.Rooms.RoomCount);
        }

        private static VlbsRoomSync ExpectUpdatedWithMasterEvent(
            TestClient client, int playerCount, int onlineCount, long masterAccountId)
        {
            VlbsRoomSync sync = RoomUdp.ExpectSync(client);
            Assert.Equal((byte)VlbsRoomSyncEvent.Updated, sync.Event);
            Assert.Equal(playerCount, sync.Room.Summary.PlayerCount);
            Assert.Equal(onlineCount, sync.Room.Summary.OnlineCount);
            Assert.Equal(masterAccountId, sync.Room.Summary.MasterAccountId);
            VlbsRelayEvent relayEvent = RoomUdp.ExpectRelayEvent(client);
            Assert.Equal(208, relayEvent.EventCode);
            Assert.Equal(0, relayEvent.SenderActor);
            Assert.Equal((int)masterAccountId, BitConverter.ToInt32(relayEvent.Payload, 0));
            VlbsRoomListPush push = RoomUdp.ExpectListPush(client);
            Assert.Equal((byte)VlbsRoomListChange.Upsert, push.Change);
            Assert.Equal(playerCount, push.Room.PlayerCount);
            Assert.Equal(onlineCount, push.Room.OnlineCount);
            return sync;
        }

        private static VlbsRoomSync ExpectUpdated(
            TestClient client, int playerCount, int onlineCount, long masterAccountId)
        {
            VlbsRoomSync sync = RoomUdp.ExpectSync(client);
            Assert.Equal((byte)VlbsRoomSyncEvent.Updated, sync.Event);
            Assert.Equal(playerCount, sync.Room.Summary.PlayerCount);
            Assert.Equal(onlineCount, sync.Room.Summary.OnlineCount);
            Assert.Equal(masterAccountId, sync.Room.Summary.MasterAccountId);
            VlbsRoomListPush push = RoomUdp.ExpectListPush(client);
            Assert.Equal((byte)VlbsRoomListChange.Upsert, push.Change);
            Assert.Equal(playerCount, push.Room.PlayerCount);
            Assert.Equal(onlineCount, push.Room.OnlineCount);
            return sync;
        }
    }
}
