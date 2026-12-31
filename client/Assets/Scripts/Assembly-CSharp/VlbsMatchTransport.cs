using System;
using UnityEngine;
using Vlbs.Protocol;

internal sealed class VlbsMatchTransport
{
    public const byte MasterChangedEventCode = 208;
    public const byte InternalPropsCode = 249;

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
        if (relayEvent.RoomId != 0 && _roomId != 0 && relayEvent.RoomId != _roomId)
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

    private void Deliver(VlbsRelayEvent relayEvent)
    {
        if (relayEvent.EventCode == MasterChangedEventCode)
        {
            DeliverMasterChanged(relayEvent);
            return;
        }
        VlbsProps props = relayEvent.Payload != null && relayEvent.Payload.Length > 0
            ? VlbsEventCodec.DecodeProps(relayEvent.Payload)
            : new VlbsProps();
        if (relayEvent.EventCode == InternalPropsCode)
        {
            props[(byte)254] = VlbsRoomState.ActorFromAccount(relayEvent.SenderActor);
            _peer.OnEvent(new VlbsEventData { Code = 253, Parameters = props });
            return;
        }
        props[(byte)254] = VlbsRoomState.ActorFromAccount(relayEvent.SenderActor);
        _peer.OnEvent(new VlbsEventData { Code = relayEvent.EventCode, Parameters = props });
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
