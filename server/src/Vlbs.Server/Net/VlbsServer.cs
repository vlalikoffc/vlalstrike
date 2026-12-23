using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Threading;
using LiteNetLib;
using LiteNetLib.Utils;
using Vlbs.Protocol;
using Vlbs.Server.Auth;
using Vlbs.Server.Security;
using Vlbs.Server.Storage;

namespace Vlbs.Server.Net
{
    public sealed partial class VlbsServer : INetEventListener, IDisposable
    {
        private sealed class ClientSession
        {
            public NetPeer Peer;
            public ulong SessionId;
            public long AccountId;
            public bool Welcomed;
            public uint Sequence;
        }

        private readonly ServerOptions _options;
        private readonly AuthService _auth;
        private readonly RateLimiter _rateLimiter;
        private readonly SessionRegistry _registry;
        private readonly MenuRequestHandler _menuHandler;
        private readonly IconStore _iconStore;
        private readonly Func<DateTimeOffset> _clock;
        private readonly Action<string> _log;
        private readonly object _sessionsLock = new object();
        private readonly Dictionary<int, ClientSession> _sessions = new Dictionary<int, ClientSession>();
        private readonly ulong _serverId;
        private long _lastSessionId;

        private NetManager _net;
        private Thread _pollThread;
        private volatile bool _running;

        public VlbsServer(
            ServerOptions options,
            AuthService auth,
            Func<DateTimeOffset> clock = null,
            RateLimiter rateLimiter = null,
            Action<string> log = null,
            SessionRegistry sessionRegistry = null,
            MenuRequestHandler menuHandler = null,
            IconStore iconStore = null)
        {
            _options = options ?? throw new ArgumentNullException(nameof(options));
            _auth = auth ?? throw new ArgumentNullException(nameof(auth));
            _clock = clock ?? (() => DateTimeOffset.UtcNow);
            _rateLimiter = rateLimiter ?? new RateLimiter(10, TimeSpan.FromSeconds(60));
            _registry = sessionRegistry ?? new SessionRegistry();
            _menuHandler = menuHandler;
            _iconStore = iconStore ?? new IconStore();
            _log = log ?? (_ => { });
            _serverId = BitConverter.ToUInt64(RandomNumberGenerator.GetBytes(8), 0);
            _lastSessionId = (long)(_serverId & 0x0000FFFFFFFFFFFFUL);
        }

        public bool IsRunning => _running;

        public SessionRegistry Registry => _registry;

        public int ConnectedClients
        {
            get
            {
                lock (_sessionsLock)
                {
                    return _sessions.Count;
                }
            }
        }

        public void Start()
        {
            if (_running)
            {
                throw new InvalidOperationException("Server is already running");
            }
            _net = new NetManager(this, null)
            {
                UnconnectedMessagesEnabled = true,
                BroadcastReceiveEnabled = true,
                IPv6Enabled = false,
                UpdateTime = 15,
                DisconnectTimeout = 15000,
                AutoRecycle = false,
                ReuseAddress = true
            };
            if (!_net.Start(_options.Port))
            {
                throw new InvalidOperationException("Failed to bind UDP port " + _options.Port);
            }
            _running = true;
            _pollThread = new Thread(PollLoop)
            {
                IsBackground = true,
                Name = "VlbsPoll"
            };
            _pollThread.Start();
            _log("listening on UDP " + _options.Port + ", max players " + _options.MaxPlayers);
        }

        public void Stop()
        {
            if (!_running)
            {
                return;
            }
            _running = false;
            if (_pollThread != null && _pollThread.IsAlive)
            {
                _pollThread.Join(2000);
            }
            _net?.Stop();
            lock (_sessionsLock)
            {
                _sessions.Clear();
            }
            _log("stopped");
        }

        public void Dispose()
        {
            Stop();
        }

        private void PollLoop()
        {
            while (_running)
            {
                try
                {
                    _net.PollEvents();
                }
                catch (Exception exception)
                {
                    _log("poll error: " + exception.GetType().Name + ": " + exception.Message);
                }
                Thread.Sleep(_options.TickDelayMs);
            }
        }

        public void OnConnectionRequest(ConnectionRequest request)
        {
            if (ConnectedClients >= _options.MaxPlayers)
            {
                request.Reject();
                return;
            }
            request.AcceptIfKey(VlbsConstants.ConnectionKey);
        }

        public void OnPeerConnected(NetPeer peer)
        {
            ClientSession session = new ClientSession
            {
                Peer = peer,
                SessionId = NextSessionId()
            };
            lock (_sessionsLock)
            {
                _sessions[peer.Id] = session;
            }
            _log("client connected, id " + peer.Id + ", total " + ConnectedClients);
        }

        public void OnPeerDisconnected(NetPeer peer, DisconnectInfo disconnectInfo)
        {
            lock (_sessionsLock)
            {
                _sessions.Remove(peer.Id);
            }
            _registry.Detach(peer.Id);
            _log("client disconnected, reason " + disconnectInfo.Reason + ", total " + ConnectedClients);
        }

        public void OnNetworkError(IPEndPoint endPoint, SocketError socketError)
        {
            _log("network error: " + socketError);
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
            HandleDatagram(peer, data);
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
            HandleUnconnected(remoteEndPoint, data);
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

        private void HandleUnconnected(IPEndPoint remoteEndPoint, byte[] data)
        {
            VlbsPacket packet;
            try
            {
                packet = VlbsPacketCodec.Decode(data);
            }
            catch (VlbsProtocolException)
            {
                return;
            }
            if (packet.Type != VlbsPacketType.Discover)
            {
                return;
            }
            try
            {
                VlbsDiscover discover = VlbsMessages.ParseDiscover(packet.Payload);
                VlbsServerInfo info = new VlbsServerInfo
                {
                    Nonce = discover.Nonce,
                    ServerId = _serverId,
                    ServerName = _options.ServerName,
                    ProtocolVersion = VlbsConstants.ProtocolVersion,
                    AppVersion = VlbsConstants.AppVersion,
                    Players = (ushort)Math.Min(_registry.OnlinePeerCount, ushort.MaxValue),
                    MaxPlayers = (ushort)_options.MaxPlayers,
                    Rooms = 0,
                    Features = 0,
                    Timestamp = _clock().ToUnixTimeSeconds()
                };
                byte[] response = VlbsMessageCodec.EncodeDatagram(VlbsPacketType.ServerInfo, info);
                _net.SendUnconnectedMessage(response, remoteEndPoint);
            }
            catch (VlbsProtocolException)
            {
            }
        }

        private void HandleDatagram(NetPeer peer, byte[] data)
        {
            VlbsPacket packet;
            try
            {
                packet = VlbsPacketCodec.Decode(data);
            }
            catch (VlbsProtocolException exception)
            {
                SendError(peer, exception.ErrorCode, "Bad packet");
                return;
            }

            ClientSession session = FindSession(peer);
            if (session == null)
            {
                return;
            }

            if (packet.Type == VlbsPacketType.Hello)
            {
                HandleHello(session, packet);
                return;
            }
            if (!session.Welcomed)
            {
                SendError(peer, VlbsErrorCode.BadProtocol, "Hello required");
                return;
            }
            if (packet.SessionId != session.SessionId)
            {
                SendError(peer, VlbsErrorCode.BadProtocol, "Unknown session");
                return;
            }

            try
            {
                switch (packet.Type)
                {
                    case VlbsPacketType.AuthRegister:
                        HandleRegister(session, VlbsMessages.ParseAuthRegister(packet.Payload));
                        break;
                    case VlbsPacketType.AuthLogin:
                        HandleLogin(session, VlbsMessages.ParseAuthLogin(packet.Payload));
                        break;
                    case VlbsPacketType.AuthResume:
                        HandleResume(session, VlbsMessages.ParseAuthResume(packet.Payload));
                        break;
                    case VlbsPacketType.Ping:
                        HandlePing(session, VlbsMessages.ParsePing(packet.Payload));
                        break;
                    case VlbsPacketType.MenuRequest:
                        HandleMenuRequest(session, VlbsMenuMessages.ParseRequest(packet.Payload));
                        break;
                    case VlbsPacketType.IconRequest:
                        HandleIconRequest(session, VlbsIconMessages.ParseRequest(packet.Payload));
                        break;
                    default:
                        SendError(peer, VlbsErrorCode.BadProtocol, "Unsupported packet");
                        break;
                }
            }
            catch (VlbsProtocolException exception)
            {
                SendError(peer, exception.ErrorCode, "Malformed packet");
            }
        }

        private void HandleHello(ClientSession session, VlbsPacket packet)
        {
            if (session.Welcomed)
            {
                SendError(session.Peer, VlbsErrorCode.BadProtocol, "Already welcomed");
                return;
            }
            VlbsHello hello;
            try
            {
                hello = VlbsMessages.ParseHello(packet.Payload);
            }
            catch (VlbsProtocolException)
            {
                SendError(session.Peer, VlbsErrorCode.BadProtocol, "Malformed hello");
                return;
            }
            if (hello.ClientVersion != VlbsConstants.ProtocolVersion)
            {
                SendError(session.Peer, VlbsErrorCode.BadVersion, "Protocol version mismatch");
                return;
            }
            session.Welcomed = true;
            VlbsWelcome welcome = new VlbsWelcome
            {
                SessionId = session.SessionId,
                ServerName = _options.ServerName,
                ServerTime = _clock().ToUnixTimeSeconds(),
                MaxPlayers = (ushort)_options.MaxPlayers,
                HeartbeatMs = VlbsConstants.HeartbeatIntervalMs
            };
            Send(session, VlbsPacketType.Welcome, welcome);
        }

        private void HandleRegister(ClientSession session, VlbsAuthRegister request)
        {
            if (!AllowAuth(session))
            {
                SendAuthResult(session, AuthOutcome.Fail(VlbsErrorCode.RateLimited));
                return;
            }
            AuthOutcome outcome = _auth.Register(request.Login, request.Password, request.DisplayName, session.SessionId);
            ApplyAuthOutcome(session, outcome);
        }

        private void HandleLogin(ClientSession session, VlbsAuthLogin request)
        {
            if (!AllowAuth(session))
            {
                SendAuthResult(session, AuthOutcome.Fail(VlbsErrorCode.RateLimited));
                return;
            }
            AuthOutcome outcome = _auth.Login(request.Login, request.Password, session.SessionId);
            ApplyAuthOutcome(session, outcome);
        }

        private void HandleResume(ClientSession session, VlbsAuthResume request)
        {
            if (!AllowAuth(session))
            {
                SendAuthResult(session, AuthOutcome.Fail(VlbsErrorCode.RateLimited));
                return;
            }
            AuthOutcome outcome = _auth.Resume(request.Token, session.SessionId);
            ApplyAuthOutcome(session, outcome);
        }

        private void HandlePing(ClientSession session, VlbsPing ping)
        {
            Send(session, VlbsPacketType.Pong, new VlbsPong
            {
                Nonce = ping.Nonce,
                ServerTime = _clock().ToUnixTimeSeconds()
            });
        }

        private bool AllowAuth(ClientSession session)
        {
            IPAddress address = session.Peer.Address;
            string key = address == null ? string.Empty : address.ToString();
            return _rateLimiter.Allow(key, _clock());
        }

        private void LogAuthResult(AuthOutcome outcome)
        {
            if (outcome.Ok)
            {
                _log("auth ok, account " + outcome.Profile.AccountId);
            }
            else
            {
                _log("auth failed: " + outcome.Error);
            }
        }

        private void SendAuthResult(ClientSession session, AuthOutcome outcome)
        {
            Send(session, VlbsPacketType.AuthResult, outcome.ToResult());
        }

        private void SendError(NetPeer peer, VlbsErrorCode code, string message)
        {
            ClientSession session = FindSession(peer);
            if (session == null)
            {
                return;
            }
            Send(session, VlbsPacketType.Error, new VlbsError { Code = code, Message = message });
        }

        private void Send(ClientSession session, VlbsPacketType type, object message)
        {
            byte[] payload = VlbsMessageCodec.EncodePayload(type, message);
            VlbsPacket packet = new VlbsPacket
            {
                Type = type,
                SessionId = session.SessionId,
                Sequence = ++session.Sequence,
                Payload = payload
            };
            byte[] datagram = VlbsPacketCodec.Encode(packet);
            session.Peer.Send(datagram, 0, DeliveryMethod.ReliableOrdered);
        }

        private ClientSession FindSession(NetPeer peer)
        {
            lock (_sessionsLock)
            {
                ClientSession session;
                return _sessions.TryGetValue(peer.Id, out session) ? session : null;
            }
        }

        private ulong NextSessionId()
        {
            long value = Interlocked.Increment(ref _lastSessionId);
            return unchecked((ulong)value);
        }
    }
}
