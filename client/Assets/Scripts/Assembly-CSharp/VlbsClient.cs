using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using LiteNetLib;
using UnityEngine;
using Vlbs.Protocol;

public sealed partial class VlbsClient : MonoBehaviour
{
    private enum ClientState
    {
        Idle,
        Connecting,
        Handshaking,
        Ready
    }

    private sealed class PendingAuth
    {
        public VlbsPacketType Type;
        public VlbsAuthRegister Register;
        public VlbsAuthLogin Login;
        public VlbsAuthResume Resume;
        public Action<VlbsAuthOutcome> Callback;
        public float Deadline;
    }

    private const float ConnectionTimeout = 5f;
    private const float AuthTimeout = 10f;
    private const float MinHeartbeatSeconds = 2f;
    private const string ClientIdKey = "vlbs_client_id";
    private const int ServerClockSampleCount = 5;
    private const long ServerClockOutlierMs = 5000;

    private static readonly System.Random NonceRandom = new System.Random();

    private static VlbsClient _instance;

    private NetManager _net;
    private ClientState _state = ClientState.Idle;
    private PendingAuth _pending;
    private NetPeer _peer;
    private float _phaseDeadline;
    private float _heartbeatInterval = VlbsConstants.HeartbeatIntervalMs / 1000f;
    private float _nextPingTime;
    private float _lastPongTime;
    private ulong _sessionId;
    private ulong _pingNonce;
    private uint _sequence;
    private string _serverName = string.Empty;
    private bool _startFailed;
    private int _connectionGeneration;
    private readonly List<long> _serverClockSamples = new List<long>();
    private long _serverClockOffsetMs;
    private bool _hasServerClock;
    private bool _serverClockLogged;

    public static VlbsClient Instance
    {
        get { return EnsureExists(); }
    }

    public event Action<VlbsClientError> ConnectionLost;

    public string ServerName
    {
        get { return _serverName; }
    }

    public long AccountId { get; private set; }

    public string DisplayName { get; private set; } = string.Empty;

    public bool IsConnected
    {
        get { return _state == ClientState.Ready && _peer != null; }
    }

    public int ServerClockMs
    {
        get
        {
            if (!_hasServerClock)
            {
                return Environment.TickCount;
            }
            return unchecked((int)(Environment.TickCount + _serverClockOffsetMs));
        }
    }

    public int ConnectionGeneration
    {
        get { return _connectionGeneration; }
    }

    public static VlbsClient EnsureExists()
    {
        if (_instance != null)
        {
            return _instance;
        }
        GameObject host = new GameObject("VlbsClient");
        DontDestroyOnLoad(host);
        _instance = host.AddComponent<VlbsClient>();
        return _instance;
    }

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        DontDestroyOnLoad(gameObject);
        _net = new NetManager(this, null)
        {
            ChannelsCount = 3,
            UnconnectedMessagesEnabled = true,
            IPv6Enabled = false,
            UpdateTime = 15,
            DisconnectTimeout = 10000,
            AutoRecycle = false
        };
        if (!_net.Start())
        {
            _net = null;
            _startFailed = true;
            Debug.LogError("[VLBS] Failed to start network");
        }
    }

    private void OnDestroy()
    {
        if (_net != null)
        {
            _net.Stop();
            _net = null;
        }
        if (_instance == this)
        {
            _instance = null;
        }
    }

    private void Update()
    {
        if (_net != null)
        {
            try
            {
                _net.PollEvents();
            }
            catch (Exception exception)
            {
                Debug.LogError("[VLBS] poll error: " + exception.Message);
            }
        }
        float now = Time.unscaledTime;
        UpdateStateDeadline(now);
        if (_pending != null)
        {
            UpdateAuthPending(now);
        }
        UpdatePending(Time.time);
        UpdateIcon(now);
        UpdateProbes();
        if (_state == ClientState.Ready)
        {
            UpdateHeartbeat(now);
        }
    }

    public bool ConnectDirect(string host, int port)
    {
        if (_startFailed || _net == null || string.IsNullOrEmpty(host) || port < 1 || port > 65535)
        {
            return false;
        }
        IPAddress address;
        if (!IPAddress.TryParse(host, out address) || address.AddressFamily != AddressFamily.InterNetwork)
        {
            return false;
        }
        VlbsSocialStore.Reset();
        VlbsChatGateway.Clear();
        VlbsRoomStore.Reset();
        ResetMatch();
        ResetServerClock();
        if (_state != ClientState.Idle)
        {
            DropConnectionState(VlbsClientError.Disconnected, false);
        }
        _connectionGeneration++;
        _state = ClientState.Connecting;
        _phaseDeadline = Time.unscaledTime + ConnectionTimeout;
        _peer = null;
        _sessionId = 0;
        _authenticated = false;
        _revision = 0;
        _serverName = string.Empty;
        _net.Connect(new IPEndPoint(address, port), VlbsConstants.ConnectionKey);
        return true;
    }

    public void Disconnect()
    {
        DropConnectionState(VlbsClientError.Disconnected, false);
    }

    public void Register(string login, string password, string displayName, Action<VlbsAuthOutcome> callback)
    {
        PendingAuth request = new PendingAuth
        {
            Type = VlbsPacketType.AuthRegister,
            Register = new VlbsAuthRegister
            {
                Login = login,
                Password = password,
                DisplayName = displayName
            },
            Callback = callback
        };
        StartRequest(request);
    }

    public void Login(string login, string password, Action<VlbsAuthOutcome> callback)
    {
        PendingAuth request = new PendingAuth
        {
            Type = VlbsPacketType.AuthLogin,
            Login = new VlbsAuthLogin
            {
                Login = login,
                Password = password
            },
            Callback = callback
        };
        StartRequest(request);
    }

    public void Resume(string token, Action<VlbsAuthOutcome> callback)
    {
        PendingAuth request = new PendingAuth
        {
            Type = VlbsPacketType.AuthResume,
            Resume = new VlbsAuthResume { Token = token },
            Callback = callback
        };
        StartRequest(request);
    }

    private void StartRequest(PendingAuth request)
    {
        if (_startFailed || _net == null)
        {
            SafeInvoke(request.Callback, VlbsAuthOutcome.Fail(VlbsClientError.Internal));
            return;
        }
        if (_pending != null)
        {
            SafeInvoke(request.Callback, VlbsAuthOutcome.Fail(VlbsClientError.Busy));
            return;
        }
        if (_state != ClientState.Ready || _peer == null)
        {
            SafeInvoke(request.Callback, VlbsAuthOutcome.Fail(VlbsClientError.Disconnected));
            return;
        }
        _pending = request;
        SendPendingAuth();
    }

    private void UpdateStateDeadline(float now)
    {
        if (_state != ClientState.Connecting && _state != ClientState.Handshaking)
        {
            return;
        }
        if (now >= _phaseDeadline)
        {
            DropConnection(VlbsClientError.Timeout, true);
        }
    }

    private void UpdateAuthPending(float now)
    {
        if (_state != ClientState.Ready || _pending == null)
        {
            return;
        }
        if (now >= _pending.Deadline)
        {
            FailPending(VlbsClientError.Timeout);
        }
    }

    private void SendPendingAuth()
    {
        PendingAuth pending = _pending;
        pending.Deadline = Time.unscaledTime + AuthTimeout;
        byte[] datagram;
        if (pending.Type == VlbsPacketType.AuthRegister)
        {
            datagram = VlbsMessageCodec.EncodeDatagram(pending.Type, pending.Register, _sessionId, ++_sequence);
        }
        else if (pending.Type == VlbsPacketType.AuthLogin)
        {
            datagram = VlbsMessageCodec.EncodeDatagram(pending.Type, pending.Login, _sessionId, ++_sequence);
        }
        else
        {
            datagram = VlbsMessageCodec.EncodeDatagram(pending.Type, pending.Resume, _sessionId, ++_sequence);
        }
        _peer.Send(datagram, 0, DeliveryMethod.ReliableOrdered);
    }

    private void UpdateHeartbeat(float now)
    {
        if (_peer == null)
        {
            return;
        }
        if (now >= _nextPingTime)
        {
            _nextPingTime = now + _heartbeatInterval;
            _pingNonce = NextNonce();
            byte[] datagram = VlbsMessageCodec.EncodeDatagram(
                VlbsPacketType.Ping,
                new VlbsPing { Nonce = _pingNonce },
                _sessionId,
                ++_sequence);
            _peer.Send(datagram, 0, DeliveryMethod.ReliableOrdered);
        }
        float deadAfter = Mathf.Max(_heartbeatInterval * 3f, 15f);
        if (now - _lastPongTime > deadAfter)
        {
            DropConnection(VlbsClientError.Disconnected, true);
        }
    }

    private void HandleWelcome(VlbsWelcome welcome)
    {
        if (_state != ClientState.Handshaking)
        {
            return;
        }
        _sessionId = welcome.SessionId;
        _serverName = welcome.ServerName ?? string.Empty;
        _heartbeatInterval = Mathf.Max(welcome.HeartbeatMs / 1000f, MinHeartbeatSeconds);
        _lastPongTime = Time.unscaledTime;
        _nextPingTime = _lastPongTime + _heartbeatInterval;
        _state = ClientState.Ready;
        UpdateServerClock(welcome.ServerTime, "welcome");
        if (_pending != null)
        {
            SendPendingAuth();
        }
    }

    private void UpdateServerClock(long serverTimeSeconds, string source)
    {
        if (serverTimeSeconds <= 0)
        {
            return;
        }
        int latency = LatencyMs;
        long halfRoundTrip = latency > 0 ? latency / 2 : 0;
        long sample = serverTimeSeconds * 1000L + halfRoundTrip - Environment.TickCount;
        if (!_hasServerClock)
        {
            _serverClockSamples.Clear();
            _serverClockSamples.Add(sample);
            _serverClockOffsetMs = sample;
            _hasServerClock = true;
            LogServerClockOnce(source);
            return;
        }
        long median = MedianServerClockOffset();
        if (Math.Abs(sample - median) > ServerClockOutlierMs)
        {
            return;
        }
        _serverClockSamples.Add(sample);
        if (_serverClockSamples.Count > ServerClockSampleCount)
        {
            _serverClockSamples.RemoveAt(0);
        }
        _serverClockOffsetMs = MedianServerClockOffset();
    }

    private long MedianServerClockOffset()
    {
        if (_serverClockSamples.Count == 0)
        {
            return _serverClockOffsetMs;
        }
        List<long> sorted = new List<long>(_serverClockSamples);
        sorted.Sort();
        return sorted[sorted.Count / 2];
    }

    private void LogServerClockOnce(string source)
    {
        if (_serverClockLogged)
        {
            return;
        }
        _serverClockLogged = true;
        Debug.Log("[VLBS] Server clock synced from " + source + ": offset=" + _serverClockOffsetMs
            + "ms, ServerClockMs=" + ServerClockMs);
    }

    private void ResetServerClock()
    {
        _serverClockSamples.Clear();
        _serverClockOffsetMs = 0;
        _hasServerClock = false;
        _serverClockLogged = false;
    }

    private void HandleAuthResult(VlbsAuthResult result)
    {
        if (_state != ClientState.Ready || _pending == null)
        {
            return;
        }
        PendingAuth pending = _pending;
        _pending = null;
        _authenticated = result.Ok;
        if (result.Ok)
        {
            _revision = result.Profile != null ? result.Profile.Revision : 0;
            ApplyIdentity(result.Profile);
            SafeInvoke(pending.Callback, VlbsAuthOutcome.Success(result));
            return;
        }
        SafeInvoke(pending.Callback, VlbsAuthOutcome.Fail(VlbsAuthOutcome.FromServerCode(result.ErrorCode)));
    }

    private void HandleServerError(VlbsError error)
    {
        bool fatal = error.Code == VlbsErrorCode.BadVersion || error.Code == VlbsErrorCode.BadProtocol;
        PendingAuth pending = _pending;
        _pending = null;
        if (fatal)
        {
            VlbsClientError reason = error.Code == VlbsErrorCode.BadVersion
                ? VlbsClientError.BadVersion
                : VlbsClientError.BadProtocol;
            DropConnectionState(reason, false);
        }
        else if (pending == null)
        {
            if (IsMatchErrorCode(error.Code))
            {
                HandleMatchError(error.Code);
            }
            else
            {
                FailAllPending(VlbsClientError.Internal);
            }
        }
        if (pending != null)
        {
            SafeInvoke(pending.Callback, VlbsAuthOutcome.Fail(VlbsAuthOutcome.FromServerCode(error.Code)));
        }
    }

    private static bool IsMatchErrorCode(VlbsErrorCode code)
    {
        return code == VlbsErrorCode.RelayForbidden
            || code == VlbsErrorCode.SnapshotTooLarge
            || code == VlbsErrorCode.RateLimited
            || code == VlbsErrorCode.Internal
            || code == VlbsErrorCode.InvalidRoomSettings;
    }

    private void FailPending(VlbsClientError error)
    {
        PendingAuth pending = _pending;
        _pending = null;
        if (pending != null)
        {
            SafeInvoke(pending.Callback, VlbsAuthOutcome.Fail(error));
        }
    }

    private void DropConnection(VlbsClientError reason, bool notifyLost)
    {
        DropConnectionState(reason, notifyLost);
    }

    private void DropConnectionState(VlbsClientError reason, bool notifyLost)
    {
        NetPeer peer = _peer;
        _peer = null;
        _state = ClientState.Idle;
        _sessionId = 0;
        _authenticated = false;
        _revision = 0;
        _serverName = string.Empty;
        _connectionGeneration++;
        CancelIcon();
        VlbsSocialStore.Reset();
        VlbsChatGateway.Clear();
        VlbsRoomStore.Reset();
        ResetMatch();
        ResetServerClock();
        FailPending(reason);
        FailAllPending(reason);
        if (peer != null && _net != null)
        {
            _net.DisconnectPeer(peer);
        }
        if (notifyLost)
        {
            RaiseConnectionLost(reason);
        }
    }

    private void RaiseConnectionLost(VlbsClientError reason)
    {
        Action<VlbsClientError> handler = ConnectionLost;
        if (handler == null)
        {
            return;
        }
        try
        {
            handler(reason);
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
        }
    }

    private static void SafeInvoke(Action<VlbsAuthOutcome> callback, VlbsAuthOutcome outcome)
    {
        if (callback == null)
        {
            return;
        }
        try
        {
            callback(outcome);
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
        }
    }

    private static ulong NextNonce()
    {
        byte[] bytes = new byte[8];
        NonceRandom.NextBytes(bytes);
        ulong value = BitConverter.ToUInt64(bytes, 0);
        return value == 0UL ? 1UL : value;
    }

    private static string LoadClientId()
    {
        string id = PlayerPrefs.GetString(ClientIdKey, string.Empty);
        if (id.Length == 0)
        {
            id = Guid.NewGuid().ToString("N");
            PlayerPrefs.SetString(ClientIdKey, id);
            PlayerPrefs.Save();
        }
        return id;
    }
}
