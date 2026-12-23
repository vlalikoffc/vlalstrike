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
using Vlbs.Server.Menu;
using Vlbs.Server.Net;
using Vlbs.Server.Security;
using Vlbs.Server.Storage;

namespace Vlbs.Tests
{
    public sealed class TempDatabase : IDisposable
    {
        public string Path { get; }

        public TempDatabase()
        {
            Path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "vlbs-test-" + Guid.NewGuid().ToString("N") + ".db");
        }

        public void Dispose()
        {
            DeleteIfExists(Path);
            DeleteIfExists(Path + "-wal");
            DeleteIfExists(Path + "-shm");
        }

        private static void DeleteIfExists(string path)
        {
            try
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
            catch (IOException)
            {
            }
        }
    }

    public sealed class TestServer : IDisposable
    {
        public VlbsServer Server { get; }
        public AccountStore Store { get; }
        public TempDatabase Database { get; }
        public int Port { get; }
        public ManualClock Clock { get; }
        public SessionRegistry Registry { get; }
        public CatalogData Catalog { get; }

        private readonly bool _ownsDatabase;

        private TestServer(TempDatabase database, AccountStore store, VlbsServer server, int port,
            ManualClock clock, SessionRegistry registry, CatalogData catalog, bool ownsDatabase)
        {
            Database = database;
            Store = store;
            Server = server;
            Port = port;
            Clock = clock;
            Registry = registry;
            Catalog = catalog;
            _ownsDatabase = ownsDatabase;
        }

        public static TestServer Start(
            int maxPlayers = 8,
            int rateLimit = 1000,
            int passwordIterations = 2000,
            bool withMenu = false,
            int startMoney = 999999,
            int startGold = 999999,
            TempDatabase database = null,
            IconStore iconStore = null)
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
                DatabasePath = db.Path
            };
            RateLimiter limiter = new RateLimiter(rateLimit, TimeSpan.FromSeconds(60));
            SessionRegistry registry = new SessionRegistry();
            CatalogData catalog = withMenu ? MenuTestSupport.LoadCatalog() : null;
            MenuRequestHandler menuHandler = null;
            if (withMenu)
            {
                MenuService menu = new MenuService(inventory, store, catalog, clock.Now);
                RateLimiter menuLimiter = new RateLimiter(
                    MenuRequestHandler.DefaultLimit, MenuRequestHandler.DefaultWindow);
                menuHandler = new MenuRequestHandler(menu, registry, menuLimiter, clock.Now);
            }
            VlbsServer server = new VlbsServer(
                options, auth, clock.Now, limiter, null, registry, menuHandler, iconStore);
            server.Start();
            return new TestServer(db, store, server, port, clock, registry, catalog, ownsDatabase);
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

    public sealed class ManualClock
    {
        private DateTimeOffset _now = new DateTimeOffset(2026, 12, 22, 12, 0, 0, TimeSpan.Zero);

        public DateTimeOffset Now()
        {
            return _now;
        }

        public void Advance(TimeSpan delta)
        {
            _now = _now.Add(delta);
        }
    }

    public sealed class ReceivedPacket
    {
        public VlbsPacket Packet { get; }

        public ReceivedPacket(VlbsPacket packet)
        {
            Packet = packet;
        }

        public T As<T>()
        {
            return (T)VlbsMessageCodec.DecodePayload(Packet.Type, Packet.Payload);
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

        public TestClient()
        {
            _net = new NetManager(this, null)
            {
                UnconnectedMessagesEnabled = true,
                AutoRecycle = false,
                UpdateTime = 10,
                DisconnectTimeout = 5000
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
                _incoming.Add(new ReceivedPacket(VlbsPacketCodec.Decode(data)));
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
