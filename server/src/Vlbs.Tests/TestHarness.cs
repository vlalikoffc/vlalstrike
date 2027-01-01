using System;
using System.Collections.Concurrent;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using LiteNetLib;
using LiteNetLib.Utils;
using Vlbs.Protocol;
using Vlbs.Server;
using Vlbs.Server.Auth;
using Vlbs.Server.Catalog;
using Vlbs.Server.Chat;
using Vlbs.Server.Menu;
using Vlbs.Server.Net;
using Vlbs.Server.Realtime;
using Vlbs.Server.Relay;
using Vlbs.Server.Rooms;
using Vlbs.Server.Security;
using Vlbs.Server.Social;
using Vlbs.Server.Storage;

namespace Vlbs.Tests
{
    public sealed class TestServer : IDisposable
    {
        public VlbsServer Server { get; }
        public AccountStore Store { get; }
        public TempDatabase Database { get; }
        public int Port { get; }
        public ManualClock Clock { get; }
        public SessionRegistry Registry { get; }
        public CatalogData Catalog { get; }
        public RoomService Rooms { get; }

        private readonly bool _ownsDatabase;

        private TestServer(TempDatabase database, AccountStore store, VlbsServer server, int port,
            ManualClock clock, SessionRegistry registry, CatalogData catalog, bool ownsDatabase,
            RoomService rooms)
        {
            Database = database;
            Store = store;
            Server = server;
            Port = port;
            Clock = clock;
            Registry = registry;
            Catalog = catalog;
            _ownsDatabase = ownsDatabase;
            Rooms = rooms;
        }

        public static TestServer Start(
            int maxPlayers = 8,
            int rateLimit = 1000,
            int passwordIterations = 2000,
            bool withMenu = false,
            int startMoney = 999999,
            int startGold = 999999,
            TempDatabase database = null,
            IconStore iconStore = null,
            bool withSocial = false,
            bool withChat = false,
            bool withRooms = false,
            int roomGraceSeconds = 30,
            int roomRateLimit = 1000,
            int relayRateLimit = RelayRateLimiter.DefaultLimit,
            int maxRooms = VlbsConstants.MaxRooms,
            string[] admins = null,
            Action<string> log = null)
        {
            bool ownsDatabase = database == null;
            TempDatabase db = database ?? new TempDatabase();
            AccountStore store = new AccountStore(db.Path, null, startMoney, startGold);
            store.Initialize();
            ManualClock clock = new ManualClock();
            InventoryStore inventory = new InventoryStore(db.Path);
            AuthService auth = new AuthService(store, new PasswordHasher(passwordIterations), clock.Now, inventory);
            int port = FindFreeUdpPort();
            ServerOptions options = new ServerOptions
            {
                Port = port,
                ServerName = "Test Server",
                MaxPlayers = maxPlayers,
                TickDelayMs = 1,
                DatabasePath = db.Path,
                MaxRooms = maxRooms,
                RoomGraceSeconds = roomGraceSeconds,
                Admins = admins ?? Array.Empty<string>()
            };
            RateLimiter limiter = new RateLimiter(rateLimit, TimeSpan.FromSeconds(60));
            SessionRegistry registry = new SessionRegistry();
            CatalogData catalog = withMenu || withSocial || withChat ? MenuTestSupport.LoadCatalog() : null;
            MenuRequestHandler menuHandler = null;
            if (withMenu)
            {
                MenuService menu = new MenuService(inventory, store, catalog, clock.Now);
                RateLimiter menuLimiter = new RateLimiter(
                    MenuRequestHandler.DefaultLimit, MenuRequestHandler.DefaultWindow);
                menuHandler = new MenuRequestHandler(menu, registry, menuLimiter, clock.Now);
            }
            SocialRequestHandler socialHandler = null;
            ChatHandler chatHandler = null;
            if (withSocial)
            {
                System.Collections.Generic.IReadOnlyList<string> badWords = MenuTestSupport.LoadBadWords();
                SocialStore socialStore = new SocialStore(db.Path);
                ClanStore clanStore = new ClanStore(db.Path);
                SocialSnapshots snapshots = new SocialSnapshots(socialStore, clanStore, registry);
                SocialNotifications notifications = new SocialNotifications(socialStore, clanStore, store);
                FriendsService friends = new FriendsService(socialStore, store, snapshots, clock.Now);
                ClanService clans = new ClanService(clanStore, snapshots, badWords, clock.Now);
                RateLimiter socialLimiter = new RateLimiter(
                    SocialRequestHandler.DefaultLimit, SocialRequestHandler.DefaultWindow);
                ClanChatRateLimiter clanChatLimiter = new ClanChatRateLimiter();
                socialHandler = new SocialRequestHandler(
                    friends, clans, notifications, socialLimiter, clanChatLimiter, clock.Now);
            }
            if (withChat)
            {
                System.Collections.Generic.IReadOnlyList<string> badWords = MenuTestSupport.LoadBadWords();
                ChatStore chatStore = new ChatStore(db.Path);
                RateLimiter chatLimiter = new RateLimiter(5, TimeSpan.FromSeconds(10));
                ChatService chatService = new ChatService(
                    chatStore, store, chatLimiter, badWords, clock.Now);
                chatHandler = new ChatHandler(chatService);
            }
            RealtimeSyncPolicy realtimePolicy = new RealtimeSyncPolicy();
            RoomService roomService = null;
            RoomRequestHandler roomHandler = null;
            RelayRequestHandler relayHandler = null;
            if (withRooms)
            {
                RoomRegistry roomRegistry = new RoomRegistry(maxRooms);
                RoomRules roomRules = new RoomRules(admins);
                RoomRateLimiter roomLimiter = new RoomRateLimiter(
                    roomRateLimit, TimeSpan.FromSeconds(10));
                RelayService relayService = new RelayService(
                    roomRegistry,
                    new RelayRateLimiter(relayRateLimit, TimeSpan.FromSeconds(10)));
                roomService = new RoomService(
                    roomRegistry,
                    roomRules,
                    roomLimiter,
                    TimeSpan.FromSeconds(roomGraceSeconds),
                    realtimePolicy,
                    relayService.HasCachedEvents);
                roomHandler = new RoomRequestHandler(roomService, clock.Now, log);
                relayHandler = new RelayRequestHandler(relayService, registry, clock.Now);
            }
            VlbsServer server = new VlbsServer(
                options, auth, clock.Now, limiter, log, registry, menuHandler, iconStore,
                socialHandler, chatHandler, roomHandler, realtimePolicy, relayHandler);
            server.Start();
            return new TestServer(
                db, store, server, port, clock, registry, catalog, ownsDatabase, roomService);
        }

        public void Dispose()
        {
            Server.Dispose();
            if (_ownsDatabase)
            {
                Database.Dispose();
            }
        }

        private static int FindFreeUdpPort()
        {
            using UdpClient probe = new UdpClient(new IPEndPoint(IPAddress.Loopback, 0));
            return ((IPEndPoint)probe.Client.LocalEndPoint).Port;
        }
    }

    public sealed class TestClient : INetEventListener, IDisposable
    {
        private readonly NetManager _net;
        private readonly BlockingCollection<ReceivedPacket> _incoming = new BlockingCollection<ReceivedPacket>();
        private readonly BlockingCollection<ReceivedPacket> _unconnected = new BlockingCollection<ReceivedPacket>();
        private readonly ManualResetEventSlim _connected = new ManualResetEventSlim(false);
        private readonly ManualResetEventSlim _disconnected = new ManualResetEventSlim(false);
        private Thread _thread;
        private volatile bool _running;
        private bool _disposed;

        public TestClient()
        {
            _net = new NetManager(this, null)
            {
                UnconnectedMessagesEnabled = true,
                AutoRecycle = false,
                UpdateTime = 10,
                DisconnectTimeout = 5000,
                ChannelsCount = 3
            };
        }

        public bool Disconnected => _disconnected.IsSet;

        public void Start()
        {
            if (!_net.Start())
            {
                throw new InvalidOperationException("Client failed to start");
            }
            _running = true;
            _thread = new Thread(PollLoop) { IsBackground = true, Name = "TestClientPoll" };
            _thread.Start();
        }

        public bool Connect(int port, string key, int timeoutMs = 3000)
        {
            _net.Connect(new IPEndPoint(IPAddress.Loopback, port), key);
            return _connected.Wait(timeoutMs);
        }

        public void Send(VlbsPacketType type, object message, ulong sessionId = 0)
        {
            SendRaw(VlbsMessageCodec.EncodeDatagram(type, message, sessionId));
        }

        public void SendRaw(byte[] datagram)
        {
            NetPeer peer = _net.FirstPeer;
            if (peer == null)
            {
                throw new InvalidOperationException("Client is not connected");
            }
            peer.Send(datagram, 0, DeliveryMethod.ReliableOrdered);
        }

        public void SendOnChannel(VlbsPacketType type, object message, byte channel, ulong sessionId = 0)
        {
            NetPeer peer = _net.FirstPeer;
            if (peer == null)
            {
                throw new InvalidOperationException("Client is not connected");
            }
            byte[] datagram = VlbsMessageCodec.EncodeDatagram(type, message, sessionId);
            peer.Send(datagram, channel, DeliveryMethod.ReliableOrdered);
        }

        public bool SendUnconnected(byte[] datagram, IPEndPoint target)
        {
            return _net.SendUnconnectedMessage(datagram, target);
        }

        public ReceivedPacket NextUnconnected(int timeoutMs = 3000)
        {
            ReceivedPacket received;
            if (!_unconnected.TryTake(out received, timeoutMs))
            {
                throw new TimeoutException("No unconnected packet received within " + timeoutMs + " ms");
            }
            return received;
        }

        public ReceivedPacket Next(int timeoutMs = 3000)
        {
            ReceivedPacket received;
            if (!_incoming.TryTake(out received, timeoutMs))
            {
                throw new TimeoutException("No packet received within " + timeoutMs + " ms");
            }
            return received;
        }

        public ReceivedPacket Expect(VlbsPacketType type, int timeoutMs = 3000)
        {
            ReceivedPacket received = Next(timeoutMs);
            if (received.Packet.Type != type)
            {
                throw new InvalidOperationException("Expected " + type + " but got " + received.Packet.Type);
            }
            return received;
        }

        public void Handshake(int port)
        {
            if (!Connect(port, VlbsConstants.ConnectionKey))
            {
                throw new InvalidOperationException("Client failed to connect");
            }
            Send(VlbsPacketType.Hello, new VlbsHello
            {
                ClientVersion = VlbsConstants.ProtocolVersion,
                ClientId = "test-client",
                Nonce = 42
            });
            VlbsWelcome welcome = Expect(VlbsPacketType.Welcome).As<VlbsWelcome>();
            SessionId = welcome.SessionId;
        }

        public ulong SessionId { get; private set; }

        public VlbsAuthResult Authenticate(VlbsPacketType type, object message)
        {
            Send(type, message, SessionId);
            ReceivedPacket received = Next();
            if (received.Packet.Type == VlbsPacketType.AuthResult)
            {
                return received.As<VlbsAuthResult>();
            }
            if (received.Packet.Type == VlbsPacketType.Error)
            {
                VlbsError error = received.As<VlbsError>();
                throw new InvalidOperationException("Server error: " + error.Code + " " + error.Message);
            }
            throw new InvalidOperationException("Unexpected packet " + received.Packet.Type);
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }
            _disposed = true;
            if (_net.FirstPeer != null)
            {
                _net.DisconnectAll();
                _disconnected.Wait(1000);
            }
            _running = false;
            if (_thread != null && _thread.IsAlive)
            {
                _thread.Join(1000);
            }
            _net.Stop();
            _incoming.Dispose();
            _unconnected.Dispose();
        }

        private void PollLoop()
        {
            while (_running)
            {
                _net.PollEvents();
                Thread.Sleep(2);
            }
        }

        public void OnConnectionRequest(ConnectionRequest request)
        {
        }

        public void OnPeerConnected(NetPeer peer)
        {
            _connected.Set();
        }

        public void OnPeerDisconnected(NetPeer peer, DisconnectInfo disconnectInfo)
        {
            _disconnected.Set();
        }

        public void OnNetworkError(IPEndPoint endPoint, SocketError socketError)
        {
        }

        public void OnNetworkReceive(NetPeer peer, NetPacketReader reader, byte channel, DeliveryMethod deliveryMethod)
        {
            byte[] data;
            try
            {
                data = reader.GetRemainingBytes();
            }
            finally
            {
                reader.Recycle();
            }
            try
            {
                _incoming.Add(new ReceivedPacket(VlbsPacketCodec.Decode(data), channel));
            }
            catch (VlbsProtocolException)
            {
            }
        }

        public void OnNetworkReceiveUnconnected(IPEndPoint remoteEndPoint, NetPacketReader reader, UnconnectedMessageType messageType)
        {
            byte[] data;
            try
            {
                data = reader.GetRemainingBytes();
            }
            finally
            {
                reader.Recycle();
            }
            try
            {
                _unconnected.Add(new ReceivedPacket(VlbsPacketCodec.Decode(data)));
            }
            catch (VlbsProtocolException)
            {
            }
        }

        public void OnNetworkLatencyUpdate(NetPeer peer, int latency)
        {
        }

        public void OnMessageDelivered(NetPeer peer, object userData)
        {
        }

        public void OnPeerAddressChanged(NetPeer peer, IPEndPoint previousAddress)
        {
        }

        public void OnNtpResponse(NtpPacket packet)
        {
        }
    }
}
