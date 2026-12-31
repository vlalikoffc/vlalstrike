using System;
using System.Text.Json;
using Vlbs.Protocol;
using Vlbs.Server;
using Xunit;

namespace Vlbs.Tests
{
    public class RoomRealtimeSyncIntegrationTests
    {
        [Fact]
        public void PeriodicSync_SendsCurrentRoomAndList_WithoutChanges()
        {
            using TestServer server = TestServer.Start(withRooms: true);
            using TestClient owner = RoomUdp.Connect(server.Port);
            using TestClient observer = RoomUdp.Connect(server.Port);
            VlbsProfile ownerProfile = RoomUdp.Register(owner, "owner", "Хозяин");
            RoomUdp.Register(observer, "observer", "Наблюдатель");
            const string password = "S3cret-Pass";

            VlbsRoomResponse created = RoomUdp.Create(
                owner, "Живая комната", maxPlayers: 8, password: password);
            Assert.True(created.Ok);
            int roomId = created.Room.Summary.RoomId;
            ReceivedPacket createdPush = observer.Expect(VlbsPacketType.RoomListPush);
            AssertUpsert(createdPush.As<VlbsRoomListPush>(), roomId, 1);
            Assert.False(RoomUdp.ContainsUtf8(createdPush.Packet.Payload, password));
            RoomUdp.Drain(observer);

            server.Clock.Advance(
                TimeSpan.FromMilliseconds(VlbsConstants.RealtimeSyncIntervalMs - 100));
            RoomUdp.ExpectNoPacket(owner, 150);
            RoomUdp.ExpectNoPacket(observer, 150);

            server.Clock.Advance(TimeSpan.FromMilliseconds(100));
            ReceivedPacket syncPacket = owner.Expect(VlbsPacketType.RoomSync, 3000);
            VlbsRoomSync sync = syncPacket.As<VlbsRoomSync>();
            Assert.Equal((byte)VlbsRoomSyncEvent.Updated, sync.Event);
            Assert.Equal(roomId, sync.RoomId);
            Assert.Equal("Живая комната", sync.Room.Summary.Name);
            Assert.Equal(1, sync.Room.Summary.PlayerCount);
            Assert.Equal(8, sync.Room.Summary.MaxPlayers);
            Assert.True(sync.Room.Summary.HasPassword);
            Assert.Equal(ownerProfile.AccountId, sync.Room.Summary.MasterAccountId);
            Assert.Single(sync.Room.Players);
            Assert.Equal(ownerProfile.AccountId, sync.Room.Players[0].AccountId);
            Assert.False(RoomUdp.ContainsUtf8(syncPacket.Packet.Payload, password));
            RoomProtocolChecks.AssertNoPasswordProperty(typeof(VlbsRoomSummary));
            RoomProtocolChecks.AssertNoPasswordProperty(typeof(VlbsRoomDetail));

            ReceivedPacket ownerListPacket = owner.Expect(VlbsPacketType.RoomListPush);
            AssertUpsert(ownerListPacket.As<VlbsRoomListPush>(), roomId, 1);
            Assert.False(RoomUdp.ContainsUtf8(ownerListPacket.Packet.Payload, password));
            ReceivedPacket observerListPacket = observer.Expect(VlbsPacketType.RoomListPush);
            AssertUpsert(observerListPacket.As<VlbsRoomListPush>(), roomId, 1);
            Assert.False(RoomUdp.ContainsUtf8(observerListPacket.Packet.Payload, password));

            server.Clock.Advance(TimeSpan.FromMilliseconds(VlbsConstants.RealtimeSyncIntervalMs));
            VlbsRoomSync repeatSync = RoomUdp.ExpectSync(owner);
            Assert.Equal(JsonSerializer.Serialize(sync), JsonSerializer.Serialize(repeatSync));
            VlbsRoomListPush repeatOwnerList = RoomUdp.ExpectListPush(owner);
            VlbsRoomListPush repeatObserverList = RoomUdp.ExpectListPush(observer);
            Assert.Equal(ownerListPacket.As<VlbsRoomListPush>().Revision, repeatOwnerList.Revision);
            Assert.Equal(roomId, repeatOwnerList.RoomId);
            Assert.Equal(roomId, repeatObserverList.RoomId);
        }

        [Fact]
        public void PeriodicSync_ReflectsMembershipChanges_AndStopsRoomSyncAfterLeave()
        {
            using TestServer server = TestServer.Start(withRooms: true);
            using TestClient owner = RoomUdp.Connect(server.Port);
            using TestClient guest = RoomUdp.Connect(server.Port);
            using TestClient observer = RoomUdp.Connect(server.Port);
            RoomUdp.Register(owner, "owner", "Хозяин");
            VlbsProfile guestProfile = RoomUdp.Register(guest, "guest", "Гость");
            RoomUdp.Register(observer, "observer", "Наблюдатель");

            VlbsRoomDetail room = RoomUdp.CreateRoom(owner, "Состав", maxPlayers: 8);
            int roomId = room.Summary.RoomId;
            RoomUdp.Drain(observer);

            Assert.True(RoomUdp.Join(guest, "Состав").Ok);
            ExpectUpdatedSync(owner, 2);
            RoomUdp.ExpectListPush(owner);
            RoomUdp.ExpectListPush(observer);
            RoomUdp.Drain(observer);

            server.Clock.Advance(TimeSpan.FromMilliseconds(VlbsConstants.RealtimeSyncIntervalMs));
            ExpectUpdatedSync(owner, 2);
            RoomUdp.ExpectListPush(owner);
            ExpectUpdatedSync(guest, 2);
            RoomUdp.ExpectListPush(guest);
            VlbsRoomListPush observerPush = RoomUdp.ExpectListPush(observer);
            Assert.Equal(roomId, observerPush.RoomId);
            Assert.Equal(2, observerPush.Room.PlayerCount);

            Assert.True(RoomUdp.Leave(guest, roomId).Ok);
            ExpectUpdatedSync(owner, 1);
            RoomUdp.ExpectListPush(owner);
            RoomUdp.ExpectListPush(observer);
            RoomUdp.Drain(observer);

            server.Clock.Advance(TimeSpan.FromMilliseconds(VlbsConstants.RealtimeSyncIntervalMs));
            ExpectUpdatedSync(owner, 1);
            RoomUdp.ExpectListPush(owner);
            VlbsRoomListPush afterLeaveList = RoomUdp.ExpectListPush(guest);
            Assert.Equal(roomId, afterLeaveList.RoomId);
            Assert.Equal(1, afterLeaveList.Room.PlayerCount);
            RoomUdp.ExpectNoPacket(guest, 150);
            RoomUdp.ExpectListPush(observer);

            guest.Dispose();
            SocialUdp.WaitUntil(
                () => server.Registry.OnlinePeerCount == 2,
                "guest peer must be removed from registry after disconnect");
            Assert.Empty(server.Registry.PeersOf(guestProfile.AccountId));
        }

        [Fact]
        public void PeriodicListPush_RefreshesEveryVisibleRoom()
        {
            using TestServer server = TestServer.Start(withRooms: true);
            using TestClient hostA = RoomUdp.Connect(server.Port);
            using TestClient hostB = RoomUdp.Connect(server.Port);
            using TestClient guest = RoomUdp.Connect(server.Port);
            using TestClient observer = RoomUdp.Connect(server.Port);
            RoomUdp.Register(hostA, "hosta", "Хост А");
            RoomUdp.Register(hostB, "hostb", "Хост Б");
            RoomUdp.Register(guest, "guest", "Гость");
            RoomUdp.Register(observer, "observer", "Наблюдатель");

            VlbsRoomDetail roomA = RoomUdp.CreateRoom(hostA, "Первая");
            VlbsRoomDetail roomB = RoomUdp.CreateRoom(hostB, "Вторая");
            Assert.True(RoomUdp.Join(guest, "Вторая").Ok);
            int firstRoomId = roomA.Summary.RoomId;
            int secondRoomId = roomB.Summary.RoomId;
            DrainObserverPushes(observer, firstRoomId, secondRoomId);

            server.Clock.Advance(TimeSpan.FromMilliseconds(VlbsConstants.RealtimeSyncIntervalMs));
            VlbsRoomListPush firstPush = RoomUdp.ExpectListPush(observer);
            VlbsRoomListPush secondPush = RoomUdp.ExpectListPush(observer);
            Assert.Equal(firstRoomId, firstPush.RoomId);
            Assert.Equal(1, firstPush.Room.PlayerCount);
            Assert.Equal(secondRoomId, secondPush.RoomId);
            Assert.Equal(2, secondPush.Room.PlayerCount);
            AssertUpsert(firstPush, firstRoomId, 1);
            AssertUpsert(secondPush, secondRoomId, 2);
        }

        [Fact]
        public void DiscoverAndPing_StayFreshDuringPeriodicSync()
        {
            using TestServer server = TestServer.Start(withRooms: true);
            using TestClient first = RoomUdp.Connect(server.Port);
            using TestClient second = RoomUdp.Connect(server.Port);
            SocialUdp.Ping(first);
            VlbsServerInfo empty = RoomUdp.Discover(server.Port, 11);
            Assert.Equal(0, empty.Players);
            Assert.Equal(0, empty.Rooms);
            Assert.Equal(11UL, empty.Nonce);

            RoomUdp.Register(first, "first", "Первый");
            RoomUdp.Register(second, "second", "Второй");
            VlbsRoomDetail room = RoomUdp.CreateRoom(first, "Комната");
            int roomId = room.Summary.RoomId;
            RoomUdp.Drain(second);

            VlbsServerInfo during = RoomUdp.Discover(server.Port, 12);
            Assert.Equal(2, during.Players);
            Assert.Equal(1, during.Rooms);
            Assert.Equal(VlbsConstants.ProtocolVersion, during.ProtocolVersion);

            server.Clock.Advance(TimeSpan.FromMilliseconds(VlbsConstants.RealtimeSyncIntervalMs));
            RoomUdp.ExpectSync(first);
            RoomUdp.ExpectListPush(first);
            RoomUdp.ExpectListPush(second);
            SocialUdp.Ping(first);

            VlbsServerInfo fresh = RoomUdp.Discover(server.Port, 13);
            Assert.Equal(2, fresh.Players);
            Assert.Equal(1, fresh.Rooms);

            Assert.True(RoomUdp.Leave(first, roomId).Ok);
            RoomUdp.ExpectListPush(second);
            VlbsServerInfo closed = RoomUdp.Discover(server.Port, 14);
            Assert.Equal(2, closed.Players);
            Assert.Equal(0, closed.Rooms);

            first.Dispose();
            SocialUdp.WaitUntil(() => server.Registry.OnlinePeerCount == 1, "first must go offline");
            VlbsServerInfo afterDisconnect = RoomUdp.Discover(server.Port, 15);
            Assert.Equal(1, afterDisconnect.Players);
            Assert.Equal(0, afterDisconnect.Rooms);
        }

        [Fact]
        public void PeriodicListPush_SendsMeetingRoomToAllSubscribers()
        {
            using TestServer server = TestServer.Start(withRooms: true, admins: new[] { "boss" });
            using TestClient admin = RoomUdp.Connect(server.Port);
            using TestClient regular = RoomUdp.Connect(server.Port);
            RoomUdp.Register(admin, "boss", "Админ");
            RoomUdp.Register(regular, "regular", "Обычный");

            VlbsRoomResponse create = RoomUdp.Send(admin, VlbsRoomAction.Create,
                settings: RoomUdp.Settings("Сходка", 20, "Meeting", 12));
            Assert.True(create.Ok);
            int roomId = create.Room.Summary.RoomId;
            VlbsRoomListPush regularCreatePush = RoomUdp.ExpectListPush(regular);
            Assert.Equal(roomId, regularCreatePush.RoomId);
            Assert.Equal(20, regularCreatePush.Room.Mode);
            RoomUdp.Drain(admin);
            RoomUdp.Drain(regular);

            server.Clock.Advance(TimeSpan.FromMilliseconds(VlbsConstants.RealtimeSyncIntervalMs));
            VlbsRoomSync sync = RoomUdp.ExpectSync(admin);
            Assert.Equal(roomId, sync.RoomId);
            Assert.Equal(20, sync.Room.Summary.Mode);
            VlbsRoomListPush adminPush = RoomUdp.ExpectListPush(admin);
            Assert.Equal(roomId, adminPush.RoomId);
            Assert.Equal(20, adminPush.Room.Mode);
            VlbsRoomListPush regularPush = RoomUdp.ExpectListPush(regular);
            Assert.Equal(roomId, regularPush.RoomId);
            Assert.Equal(20, regularPush.Room.Mode);
        }

        private static void ExpectUpdatedSync(TestClient client, int playerCount)
        {
            VlbsRoomSync sync = RoomUdp.ExpectSync(client);
            Assert.Equal((byte)VlbsRoomSyncEvent.Updated, sync.Event);
            Assert.Equal(playerCount, sync.Room.Summary.PlayerCount);
        }

        private static void AssertUpsert(VlbsRoomListPush push, int roomId, int playerCount)
        {
            Assert.Equal((byte)VlbsRoomListChange.Upsert, push.Change);
            Assert.Equal(roomId, push.RoomId);
            Assert.NotNull(push.Room);
            Assert.Equal(playerCount, push.Room.PlayerCount);
        }

        private static void DrainObserverPushes(TestClient observer, int firstRoomId, int secondRoomId)
        {
            int seenFirst = 0;
            int seenSecond = 0;
            while (seenFirst == 0 || seenSecond == 0)
            {
                VlbsRoomListPush push = RoomUdp.ExpectListPush(observer);
                Assert.Equal((byte)VlbsRoomListChange.Upsert, push.Change);
                if (push.RoomId == firstRoomId)
                {
                    seenFirst++;
                }
                else if (push.RoomId == secondRoomId)
                {
                    seenSecond++;
                }
            }
            RoomUdp.Drain(observer);
        }
    }
}
