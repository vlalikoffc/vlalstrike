using System;
using System.Collections.Generic;
using UnityEngine;
using Vlbs.Protocol;

internal sealed class VlbsMatchTransport
{
    public const byte MasterChangedEventCode = 208;
    public const byte InternalPropsCode = 249;
    public const byte InstantiateEventCode = 202;
    public const byte DestroyEventCode = 204;

    private Class378 _peer;
    private VlbsRoomState _roomState;
    private bool _subscribed;
    private int _roomId;

    public int RoomId { get { return _roomId; } }

    public void Attach(Class378 peer, VlbsRoomState roomState)
    {
        _peer = peer;
        _roomState = roomState;
        Subscribe();
    }

    public void Detach()
    {
        if (!_subscribed)
        {
            return;
        }
        VlbsClient client = VlbsClient.Instance;
        client.MatchEventReceived -= OnMatchEvent;
        client.MatchError -= OnMatchError;
        client.ConnectionLost -= OnConnectionLost;
        _subscribed = false;
    }

    public void SetRoom(int roomId)
    {
        _roomId = roomId;
    }

    public bool Send(byte eventCode, VlbsProps eventProps, bool reliable, Class112 flags)
    {
        if (_roomId == 0 || _peer == null || _roomState == null)
        {
            return false;
        }
        byte[] payload;
        try
        {
            payload = VlbsEventCodec.Encode(eventProps ?? new VlbsProps());
        }
        catch (VlbsProtocolException exception)
        {
            Debug.LogWarning("[VLBS] Event encode failed: " + exception.Message);
            return false;
        }
        int targetAccountId = ResolveTargetAccount(eventProps);
        return VlbsClient.Instance.SendRelayRequest(_roomId, eventCode, payload, 0, targetAccountId);
    }

    public bool SendInternal(VlbsProps envelope)
    {
        return Send(InternalPropsCode, envelope, true, null);
    }

    private int ResolveTargetAccount(VlbsProps eventProps)
    {
        if (eventProps == null)
        {
            return 0;
        }
        object rawTargets;
        if (!eventProps.TryGetValue((byte)252, out rawTargets))
        {
            return 0;
        }
        int[] targets = rawTargets as int[];
        if (targets == null || targets.Length != 1)
        {
            return 0;
        }
        return _roomState.AccountIdForActor(targets[0]);
    }

    private void Subscribe()
    {
        if (_subscribed)
        {
            return;
        }
        VlbsClient client = VlbsClient.Instance;
        client.MatchEventReceived += OnMatchEvent;
        client.MatchError += OnMatchError;
        client.ConnectionLost += OnConnectionLost;
        _subscribed = true;
    }

    private void OnMatchEvent(VlbsRelayEvent relayEvent)
    {
        if (_peer == null || relayEvent == null)
        {
            return;
        }
        if (_roomId == 0 || relayEvent.RoomId != _roomId)
        {
            return;
        }
        try
        {
            Deliver(relayEvent);
        }
        catch (VlbsProtocolException exception)
        {
            Debug.LogWarning("[VLBS] Event decode failed: " + exception.Message);
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
        }
    }

    internal bool DeliverCachedEvent(VlbsRelayEvent relayEvent)
    {
        if (relayEvent == null || _peer == null || _roomId == 0 || relayEvent.RoomId != _roomId)
        {
            return false;
        }
        if (relayEvent.EventCode != InstantiateEventCode && relayEvent.EventCode != DestroyEventCode)
        {
            return false;
        }
        VlbsClient client = VlbsClient.Instance;
        if (client != null && relayEvent.SenderActor == (int)client.AccountId)
        {
            return false;
        }
        VlbsProps props = DecodeEventProps(relayEvent);
        byte viewIdKey = relayEvent.EventCode == InstantiateEventCode ? (byte)7 : (byte)0;
        int viewId = ReadViewId(props, viewIdKey);
        MonoBehaviour346 view = _peer.Method07079(viewId);
        if (relayEvent.EventCode == InstantiateEventCode)
        {
            if (view != null)
            {
                return false;
            }
        }
        else if (view == null)
        {
            return false;
        }
        DeliverEvent(relayEvent, props);
        return true;
    }

    internal int ReplayCachedEvents(List<VlbsRelayEvent> events, out int skipped)
    {
        int delivered = 0;
        skipped = 0;
        if (events == null)
        {
            return 0;
        }
        for (int i = 0; i < events.Count; i++)
        {
            VlbsRelayEvent relayEvent = events[i];
            if (relayEvent == null)
            {
                continue;
            }
            try
            {
                if (DeliverCachedEvent(relayEvent))
                {
                    delivered++;
                }
                else
                {
                    skipped++;
                }
            }
            catch (VlbsProtocolException exception)
            {
                skipped++;
                Debug.LogWarning("[VLBS] Cached event rejected: seq=" + relayEvent.Seq
                    + ", code=" + relayEvent.EventCode + ", " + exception.Message);
            }
        }
        return delivered;
    }

    private void Deliver(VlbsRelayEvent relayEvent)
    {
        if (relayEvent.EventCode == MasterChangedEventCode)
        {
            DeliverMasterChanged(relayEvent);
            return;
        }
        VlbsProps props = DecodeEventProps(relayEvent);
        DeliverEvent(relayEvent, props);
    }

    private static VlbsProps DecodeEventProps(VlbsRelayEvent relayEvent)
    {
        if (relayEvent.Payload == null || relayEvent.Payload.Length == 0)
        {
            return new VlbsProps();
        }
        return VlbsEventCodec.DecodeProps(relayEvent.Payload);
    }

    private void DeliverEvent(VlbsRelayEvent relayEvent, VlbsProps props)
    {
        props[(byte)254] = VlbsRoomState.ActorFromAccount(relayEvent.SenderActor);
        byte code = relayEvent.EventCode == InternalPropsCode ? (byte)253 : relayEvent.EventCode;
        _peer.OnEvent(new VlbsEventData { Code = code, Parameters = props });
    }

    private static int ReadViewId(VlbsProps props, byte viewIdKey)
    {
        object rawNested;
        if (props == null || !props.TryGetValue((byte)245, out rawNested))
        {
            throw new VlbsProtocolException("Cached event is missing properties");
        }
        VlbsProps nested = rawNested as VlbsProps;
        if (nested == null)
        {
            throw new VlbsProtocolException("Cached event properties are invalid");
        }
        object rawViewId;
        if (!nested.TryGetValue(viewIdKey, out rawViewId) || !(rawViewId is int))
        {
            throw new VlbsProtocolException("Cached event view id is invalid");
        }
        return (int)rawViewId;
    }

    private void DeliverMasterChanged(VlbsRelayEvent relayEvent)
    {
        byte[] payload = relayEvent.Payload;
        if (payload == null || payload.Length < 4)
        {
            return;
        }
        int masterAccountId = payload[0] | (payload[1] << 8) | (payload[2] << 16) | (payload[3] << 24);
        VlbsProps masterProps = new VlbsProps();
        masterProps[(byte)1] = VlbsRoomState.ActorFromAccount(masterAccountId);
        VlbsProps eventProps = new VlbsProps();
        eventProps[(byte)245] = masterProps;
        _peer.OnEvent(new VlbsEventData { Code = MasterChangedEventCode, Parameters = eventProps });
    }

    private void OnMatchError(VlbsErrorCode code)
    {
        Debug.LogWarning("[VLBS] Match error: " + code);
    }

    private void OnConnectionLost(VlbsClientError error)
    {
        if (_roomState != null)
        {
            _roomState.HandleConnectionLost();
        }
    }
}
