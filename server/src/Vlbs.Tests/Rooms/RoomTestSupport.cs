using System;
using System.Net;
using System.Text;
using System.Threading;
using Vlbs.Protocol;
using Xunit;

namespace Vlbs.Tests
{
    internal static class RoomUdp
    {
        private static long _requestId = 1000;

        public static ulong NextRequestId()
        {
            return (ulong)Interlocked.Increment(ref _requestId);
        }

        public static VlbsRoomSettings Settings(
            string name,
            byte mode = 0,
            string map = "Dust 2",
            byte maxPlayers = 12,
            string password = "",
            bool closed = false,
            bool clearPassword = false,
            int onlyWeaponId = 0,
            bool bomb2 = false,
            string previousMap = "",
            string nextMap = "",
            bool of = false,
            byte ml = 0,
            int[] c1 = null,
            int c2 = 0,
            string c3 = "",
            byte round = 0)
        {
            return new VlbsRoomSettings
            {
                Name = name,
                Mode = mode,
                Map = map,
                MaxPlayers = maxPlayers,
                Password = password,
                ClearPassword = clearPassword,
                Closed = closed,
                OnlyWeaponId = onlyWeaponId,
                Bomb2 = bomb2,
                Round = round,
                PreviousMap = previousMap,
                NextMap = nextMap,
                Of = of,
                Ml = ml,
                C1 = c1 ?? new int[0],
                C2 = c2,
                C3 = c3
            };
        }

        public static VlbsRoomFilter Filter(
            uint modeMask = 0,
            string map = "",
            byte minPlayers = 0,
            byte maxPlayers = 0,
            bool openOnly = false,
            bool noPassword = false,
            bool joinableOnly = false)
        {
            return new VlbsRoomFilter
            {
                ModeMask = modeMask,
                Map = map,
                MinPlayers = minPlayers,
                MaxPlayers = maxPlayers,
                OpenOnly = openOnly,
                NoPassword = noPassword,
                JoinableOnly = joinableOnly
            };
        }

        public static VlbsRoomRequest Request(
            VlbsRoomAction action,
            ulong requestId,
            int roomId = 0,
            int targetAccountId = 0,
            bool open = false,
            string password = "",
            VlbsRoomFilter filter = null,
            VlbsRoomSettings settings = null,
            string roomName = "")
        {
            return new VlbsRoomRequest
            {
                RequestId = requestId,
                Action = (byte)action,
                RoomId = roomId,
                RoomName = roomName,
                TargetAccountId = targetAccountId,
                Open = open,
                Password = password,
                Filter = filter,
                Settings = settings
            };
        }

        public static TestClient Connect(int port)
        {
            return MenuIntegrationSupport.Connect(port);
        }

        public static VlbsProfile Register(TestClient client, string login, string displayName = null)
        {
            VlbsAuthResult result = MenuIntegrationSupport.Register(client, login, displayName ?? login);
            Assert.True(result.Ok, "register failed: " + result.ErrorCode);
            return result.Profile;
        }

        public static VlbsProfile Login(TestClient client, string login)
        {
            VlbsAuthResult result = MenuIntegrationSupport.Login(client, login);
            Assert.True(result.Ok, "login failed: " + result.ErrorCode);
            return result.Profile;
        }

        public static VlbsRoomResponse Send(TestClient client, VlbsRoomRequest request, byte channel = 0)
        {
            if (channel == 0)
            {
                client.Send(VlbsPacketType.RoomRequest, request, client.SessionId);
            }
            else
            {
                client.SendOnChannel(VlbsPacketType.RoomRequest, request, channel, client.SessionId);
            }
            while (true)
            {
                ReceivedPacket received = client.Next();
                if (received.Packet.Type == VlbsPacketType.RoomResponse)
                {
                    return received.As<VlbsRoomResponse>();
                }
                if (received.Packet.Type != VlbsPacketType.RoomListPush &&
                    received.Packet.Type != VlbsPacketType.RoomSync)
                {
                    throw new InvalidOperationException(
                        "Expected RoomResponse but got " + received.Packet.Type);
                }
            }
        }

        public static VlbsRoomResponse Send(
            TestClient client,
            VlbsRoomAction action,
            ulong requestId = 0,
            int roomId = 0,
            int targetAccountId = 0,
            bool open = false,
            string password = "",
            VlbsRoomFilter filter = null,
            VlbsRoomSettings settings = null,
            string roomName = "",
            byte channel = 0)
        {
            if (requestId == 0)
            {
                requestId = NextRequestId();
            }
            return Send(client, Request(
                action, requestId, roomId, targetAccountId, open, password, filter, settings,
                roomName), channel);
        }

        public static VlbsRoomResponse List(TestClient client, VlbsRoomFilter filter = null)
        {
            return Send(client, VlbsRoomAction.List, filter: filter);
        }

        public static VlbsRoomResponse Find(TestClient client, VlbsRoomFilter filter = null)
        {
            return Send(client, VlbsRoomAction.Find, filter: filter);
        }

        public static VlbsRoomResponse QuickJoin(TestClient client, VlbsRoomFilter filter = null)
        {
            return Send(client, VlbsRoomAction.QuickJoin, filter: filter);
        }

        public static VlbsRoomResponse Create(
            TestClient client,
            string name,
            byte mode = 0,
            string map = "Dust 2",
            byte maxPlayers = 12,
            string password = "",
            bool closed = false,
            int onlyWeaponId = 0,
            bool bomb2 = false,
            ulong requestId = 0,
            byte channel = 0)
        {
            VlbsRoomSettings settings = Settings(
                name, mode, map, maxPlayers, password, closed, false, onlyWeaponId, bomb2);
            return Send(client, VlbsRoomAction.Create, requestId, settings: settings, channel: channel);
        }

        public static VlbsRoomResponse Join(
            TestClient client, string roomName, string password = "", ulong requestId = 0)
        {
            return Send(
                client, VlbsRoomAction.Join, requestId, password: password, roomName: roomName);
        }

        public static VlbsRoomResponse Leave(TestClient client, int roomId = 0, ulong requestId = 0)
        {
            return Send(client, VlbsRoomAction.Leave, requestId, roomId: roomId);
        }

        public static VlbsRoomResponse Kick(
            TestClient client, int roomId, long targetAccountId, ulong requestId = 0)
        {
            return Send(client, VlbsRoomAction.Kick, requestId, roomId: roomId,
                targetAccountId: (int)targetAccountId);
        }

        public static VlbsRoomResponse SetSettings(
            TestClient client, int roomId, VlbsRoomSettings settings, ulong requestId = 0)
        {
            return Send(client, VlbsRoomAction.SetSettings, requestId, roomId: roomId, settings: settings);
        }

        public static VlbsRoomResponse SetOpen(
            TestClient client, int roomId, bool open, ulong requestId = 0)
        {
            return Send(client, VlbsRoomAction.SetOpen, requestId, roomId: roomId, open: open);
        }

        public static VlbsRoomResponse SetMap(
            TestClient client,
            int roomId,
            string map,
            string previousMap = "",
            string nextMap = "",
            ulong requestId = 0)
        {
            VlbsRoomSettings settings = new VlbsRoomSettings
            {
                Map = map,
                PreviousMap = previousMap,
                NextMap = nextMap
            };
            return Send(
                client, VlbsRoomAction.SetMap, requestId, roomId: roomId, settings: settings);
        }

        public static VlbsRoomResponse TransferMaster(
            TestClient client, int roomId, long targetAccountId, ulong requestId = 0)
        {
            return Send(
                client,
                VlbsRoomAction.TransferMaster,
                requestId,
                roomId: roomId,
                targetAccountId: (int)targetAccountId);
        }

        public static VlbsRoomResponse Resync(
            TestClient client, int roomId = 0, ulong requestId = 0)
        {
            return Send(client, VlbsRoomAction.Resync, requestId, roomId: roomId);
        }

        public static void SendRelay(
            TestClient client,
            int roomId,
            byte eventCode,
            byte[] payload = null,
            int targetActor = 0,
            byte flags = 0,
            byte? channel = null)
        {
            VlbsRelayRequest request = new VlbsRelayRequest
            {
                RoomId = roomId,
                EventCode = eventCode,
                Flags = flags,
                TargetActor = targetActor,
                Payload = payload ?? new byte[0]
            };
            byte sendChannel = channel ?? VlbsRelayRouting.ChannelFor(eventCode);
            if (sendChannel == 0)
            {
                client.Send(VlbsPacketType.RelayRequest, request, client.SessionId);
            }
            else
            {
                client.SendOnChannel(VlbsPacketType.RelayRequest, request, sendChannel, client.SessionId);
            }
        }

        public static VlbsRelayEvent ExpectRelayEvent(TestClient client, int timeoutMs = 3000)
        {
            return client.Expect(VlbsPacketType.RelayEvent, timeoutMs).As<VlbsRelayEvent>();
        }

        public static VlbsMatchSnapshot ExpectSnapshot(TestClient client, int timeoutMs = 3000)
        {
            return client.Expect(VlbsPacketType.MatchSnapshot, timeoutMs).As<VlbsMatchSnapshot>();
        }

        public static VlbsError ExpectError(TestClient client, int timeoutMs = 3000)
        {
            return client.Expect(VlbsPacketType.Error, timeoutMs).As<VlbsError>();
        }

        public static VlbsRoomDetail CreateRoom(
            TestClient client,
            string name,
            byte mode = 0,
            string map = "Dust 2",
            byte maxPlayers = 12,
            string password = "",
            byte channel = 0)
        {
            VlbsRoomResponse response = Create(
                client, name, mode, map, maxPlayers, password, channel: channel);
            Assert.True(response.Ok, "create failed: " + response.ErrorCode);
            Assert.NotNull(response.Room);
            return response.Room;
        }

        public static VlbsRoomDetail JoinRoom(
            TestClient client, string roomName, string password = "", byte channel = 0)
        {
            VlbsRoomResponse response = Send(
                client, VlbsRoomAction.Join, password: password, roomName: roomName, channel: channel);
            Assert.True(response.Ok, "join failed: " + response.ErrorCode);
            Assert.NotNull(response.Room);
            return response.Room;
        }

        public static void Drain(TestClient client)
        {
            SocialUdp.DrainToPong(client);
        }

        public static VlbsRoomListPush ExpectListPush(TestClient client, int timeoutMs = 3000)
        {
            return client.Expect(VlbsPacketType.RoomListPush, timeoutMs).As<VlbsRoomListPush>();
        }

        public static VlbsRoomSync ExpectSync(TestClient client, int timeoutMs = 3000)
        {
            return client.Expect(VlbsPacketType.RoomSync, timeoutMs).As<VlbsRoomSync>();
        }

        public static void ExpectNoPacket(TestClient client, int timeoutMs = 300)
        {
            try
            {
                ReceivedPacket packet = client.Next(timeoutMs);
                Assert.Fail("Unexpected packet " + packet.Packet.Type);
            }
            catch (TimeoutException)
            {
            }
        }

        public static VlbsServerInfo Discover(int port, ulong nonce)
        {
            using TestClient client = new TestClient();
            client.Start();
            byte[] request = VlbsMessageCodec.EncodeDatagram(
                VlbsPacketType.Discover, new VlbsDiscover { Nonce = nonce });
            Assert.True(client.SendUnconnected(request, new IPEndPoint(IPAddress.Loopback, port)));
            ReceivedPacket response = client.NextUnconnected();
            Assert.Equal(VlbsPacketType.ServerInfo, response.Packet.Type);
            return response.As<VlbsServerInfo>();
        }

        public static bool ContainsUtf8(byte[] bytes, string text)
        {
            byte[] needle = Encoding.UTF8.GetBytes(text);
            for (int i = 0; i + needle.Length <= bytes.Length; i++)
            {
                bool match = true;
                for (int j = 0; j < needle.Length; j++)
                {
                    if (bytes[i + j] != needle[j])
                    {
                        match = false;
                        break;
                    }
                }
                if (match)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
