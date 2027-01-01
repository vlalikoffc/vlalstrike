using System;
using System.Collections.Generic;
using UnityEngine;

internal class Class175
{
    protected IVlbsPeerListener Listener { get; set; }
    public VlbsDebugLevel DebugOut { get; set; } = VlbsDebugLevel.ERROR;
    public VlbsConnectionProtocol TransportProtocol { get; set; } = VlbsConnectionProtocol.Udp;
    public string ServerAddress { get; protected set; } = string.Empty;
    public VlbsPeerStateValue PeerState { get; protected set; } = VlbsPeerStateValue.Disconnected;
    public int LimitOfUnreliableCommands { get; set; }
    public byte QuickResendAttempts { get; set; }
    public int SentCountAllowance { get; set; }
    public bool CrcEnabled { get; set; }
    public int PacketLossByCrc { get; protected set; }
    public int ResentReliableCommands { get; protected set; }
    public bool IsSendingOnlyAcks { get; set; } = true;
    public VlbsSupport.IntegerMillisecondsDelegate LocalMsTimestampDelegate { get; set; }
    public bool TrafficStatsEnabled { get; set; }
    public VlbsTrafficStats TrafficStatsIncoming { get; protected set; } = new VlbsTrafficStats();
    public VlbsTrafficStats TrafficStatsOutgoing { get; protected set; } = new VlbsTrafficStats();
    public VlbsTrafficStatsGameLevel TrafficStatsGameLevel { get; protected set; } = new VlbsTrafficStatsGameLevel();
    public long TrafficStatsElapsedMs { get; protected set; }
    public int ConnectionTime { get; protected set; }
    public int LastSendOutgoingTime { get; protected set; }

    protected readonly VlbsMatchTransport transport;
    protected readonly VlbsRoomState roomState;

    public bool FlagProp74
    {
        get { return Method03583(); }
    }

    public VlbsConnectionProtocol UsedProtocol
    {
        get { return TransportProtocol; }
    }

    public bool IsEncryptionAvailable
    {
        get { return false; }
    }

    public int ServerTimeInMilliSeconds
    {
        get { return VlbsClient.Instance != null ? VlbsClient.Instance.ServerClockMs : Environment.TickCount; }
    }

    public int RoundTripTime
    {
        get
        {
            int latency = VlbsClient.Instance.LatencyMs;
            return latency < 0 ? 0 : latency;
        }
    }

    public int RoundTripTimeVariance
    {
        get { return 0; }
    }

    public bool IsSimulationEnabled
    {
        get { return false; }
    }

    public Class175(VlbsConnectionProtocol protocol)
    {
        TransportProtocol = protocol;
        transport = new VlbsMatchTransport();
        roomState = new VlbsRoomState(this as Class378, transport);
    }

    public Class175(IVlbsPeerListener listener, VlbsConnectionProtocol protocol)
        : this(protocol)
    {
        Listener = listener;
    }

    public virtual bool Connect(string serverAddress, string appId, string authTicket)
    {
        return false;
    }

    public virtual bool Connect(string serverAddress, string appId)
    {
        return false;
    }

    public virtual void Disconnect()
    {
        PeerState = VlbsPeerStateValue.Disconnected;
    }

    public virtual bool OpCustom(byte operationCode, Dictionary<byte, object> parameters, bool sendReliable,
        byte channelId = 0, bool encrypt = false)
    {
        return false;
    }

    public virtual bool SendOutgoingCommands()
    {
        return false;
    }

    public virtual bool DispatchIncomingCommands()
    {
        return false;
    }

    public void SendAcksOnly()
    {
    }

    public void FetchServerTimestamp()
    {
    }

    public void TrafficStatsReset()
    {
        TrafficStatsElapsedMs = 0;
        TrafficStatsIncoming = new VlbsTrafficStats();
        TrafficStatsOutgoing = new VlbsTrafficStats();
        TrafficStatsGameLevel = new VlbsTrafficStatsGameLevel();
    }

    public string VitalStatsToString(bool all)
    {
        return string.Format("RTT: {0} ms, peers: {1}", RoundTripTime, roomState != null && roomState.Joined ? 1 : 0);
    }

    protected internal bool Method03563(VlbsProps roomProps, VlbsProps expected = null, bool broadcast = false)
    {
        if (roomProps != null)
        {
            roomState.SetRoomProps(roomProps);
        }
        return true;
    }

    protected internal void Method03564(byte key, object value)
    {
        VlbsProps props = new VlbsProps();
        props[key] = value;
        Method03579(props);
    }

    protected internal bool Method03565(int actorId, VlbsProps actorProps, VlbsProps expected = null, bool broadcast = false)
    {
        if (actorId <= 0 || actorProps == null)
        {
            return false;
        }
        roomState.SetActorProps(actorId, actorProps);
        return true;
    }

    public virtual bool Method03566(string appId, string appVersion, Class120 authValues, string region, EncryptionMode mode, VlbsConnectionProtocol protocol)
    {
        return false;
    }

    public virtual bool Method03567(Class202 request)
    {
        return false;
    }

    public virtual bool Method03568(Class173 lobby, string filter)
    {
        return true;
    }

    public virtual bool Method03569(bool flag)
    {
        return true;
    }

    public bool Method03570(int actorId, VlbsProps actorProps)
    {
        return Method03565(actorId, actorProps.Method07083());
    }

    public virtual bool Method03571(byte[] remove, byte[] add)
    {
        return true;
    }

    public virtual bool Method03572(string appId)
    {
        return false;
    }

    public virtual bool Method03573(string[] regions)
    {
        return false;
    }

    public virtual bool Method03574(string appId, string appVersion, Class120 authValues, string region, bool flag)
    {
        return false;
    }

    public virtual bool Method03575(bool becomeInactive)
    {
        return roomState.Leave(becomeInactive);
    }

    public virtual bool Method03576(OpJoinRandomRoomParams joinRandomRoomParams)
    {
        if (joinRandomRoomParams == null)
        {
            return false;
        }
        return roomState.JoinRandom(joinRandomRoomParams.ExpectedCustomRoomProperties, joinRandomRoomParams.ExpectedMaxPlayers);
    }

    public virtual bool Method03577(byte eventCode, object value, bool reliable, Class112 options)
    {
        if (eventCode == 0)
        {
            return true;
        }
        if (Class033.Method01096())
        {
            return false;
        }
        VlbsProps eventProps = BuildEventProps(eventCode, value, options);
        Class112 effective = options ?? Class112.class112_1;
        return transport.Send(eventCode, eventProps, reliable, effective);
    }

    private static VlbsProps BuildEventProps(byte eventCode, object value, Class112 options)
    {
        VlbsProps eventProps = new VlbsProps();
        if (value != null)
        {
            eventProps[(byte)245] = value;
        }
        if (options == null)
        {
            return eventProps;
        }
        if (options.eventCaching1 != EventCaching.DoNotCache)
        {
            eventProps[(byte)247] = Class345.arrayOfObject8[(uint)options.eventCaching1];
        }
        if (options.receiverGroup1 != ReceiverGroup.Others)
        {
            eventProps[(byte)246] = Class345.arrayOfObject8[(uint)options.receiverGroup1];
        }
        if (options.byteValue78 != 0)
        {
            eventProps[(byte)240] = Class345.arrayOfObject8[options.byteValue78];
        }
        if (options.arrayOfNumber7 != null)
        {
            eventProps[(byte)252] = options.arrayOfNumber7;
        }
        if (options.flag150)
        {
            eventProps[(byte)234] = true;
        }
        return eventProps;
    }

    public virtual bool Method03578(string[] friends)
    {
        return true;
    }

    protected internal bool Method03579(VlbsProps roomProps, VlbsProps expected = null, bool broadcast = false)
    {
        if (roomProps != null)
        {
            roomState.SetRoomProps(roomProps);
        }
        return true;
    }

    public virtual bool Method03581(Class202 request)
    {
        return roomState.Create(request);
    }

    internal bool Method03583()
    {
        return TransportProtocol == VlbsConnectionProtocol.WebSocketSecure;
    }

    public bool Method03584(VlbsProps roomProps, bool flag, byte byteValue)
    {
        return Method03579(roomProps.Method07083(), null, true);
    }

    public virtual bool Method03585(Class173 lobby = null)
    {
        return true;
    }

    public bool Method03586(VlbsProps roomProps, bool flag, byte byteValue)
    {
        return Method03579(roomProps.Method07083());
    }

    public bool Method03587(int actorId, VlbsProps actorProps)
    {
        return Method03565(actorId, actorProps.Method07083());
    }

    public virtual bool Method03588(string appId, string appVersion, Class120 authValues, string region, EncryptionMode mode, VlbsConnectionProtocol protocol)
    {
        return false;
    }

    public virtual bool Method03589(Class202 request)
    {
        return roomState.Join(request);
    }

    public virtual bool Method03590()
    {
        return true;
    }
}
