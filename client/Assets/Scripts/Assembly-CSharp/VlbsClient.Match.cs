using System;
using System.Collections.Generic;
using LiteNetLib;
using UnityEngine;
using Vlbs.Protocol;

public sealed partial class VlbsClient
{
    private readonly VlbsMatchSnapshotBuffer _matchBuffer = new VlbsMatchSnapshotBuffer();
    private bool _resyncInFlight;
    private bool _staleLogged;
    private uint _staleLogSeq;

    public event Action<VlbsMatchSnapshot> MatchSnapshotReceived;
    public event Action<VlbsRelayEvent> MatchEventReceived;
    public event Action<VlbsErrorCode> MatchError;

    public bool IsMatchAssembling
    {
        get { return _matchBuffer.IsAssembling; }
    }

    public bool SendRelayRequest(int roomId, byte eventCode, byte[] payload, byte flags = 0, int targetActor = 0)
    {
        if (!IsReady || _peer == null || _net == null)
        {
            return false;
        }
        byte[] data = payload ?? new byte[0];
        if (data.Length > VlbsConstants.MaxEventBytes)
        {
            return false;
        }
        byte channel = VlbsRelayRouting.ChannelFor(eventCode);
        VlbsRelayRequest request = new VlbsRelayRequest
        {
            RoomId = roomId,
            EventCode = eventCode,
            Flags = flags,
            TargetActor = targetActor,
            Payload = data
        };
        byte[] datagram;
        try
        {
            datagram = VlbsMessageCodec.EncodeDatagram(
                VlbsPacketType.RelayRequest, request, _sessionId, ++_sequence);
        }
        catch (VlbsProtocolException)
        {
            return false;
        }
        _peer.Send(datagram, channel, DeliveryFor(channel));
        return true;
    }

    public void RequestResync(int roomId, Action<VlbsRoomResponse> onResponse, Action<VlbsClientError> onError)
    {
        bool sent = SendRoomRequest(VlbsRoomAction.Resync, roomId, 0, false, string.Empty, null, null,
            onResponse, onError);
        if (sent)
        {
            Debug.Log("[VLBS] RequestResync sent: room=" + roomId);
            return;
        }
        Debug.LogWarning("[VLBS] RequestResync not sent: room=" + roomId);
        if (onError == null)
        {
            return;
        }
        try
        {
            onError(VlbsClientError.Disconnected);
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
        }
    }

    internal void RequestSceneResync()
    {
        if (!IsReady || _resyncInFlight)
        {
            return;
        }
        Class378 peer = Class033.class378_1;
        VlbsRoomState roomState = peer != null ? peer.VlbsRoomState : null;
        if (roomState == null || !roomState.Joined || roomState.RoomId == 0)
        {
            return;
        }
        int roomId = roomState.RoomId;
        _resyncInFlight = true;
        RequestResync(roomId, delegate(VlbsRoomResponse response)
        {
            _resyncInFlight = false;
            if (response != null && response.Ok)
            {
                return;
            }
            Debug.LogWarning("[VLBS] Resync failed: room=" + roomId
                + ", error=" + (response != null ? response.ErrorCode.ToString() : "no response"));
        }, delegate(VlbsClientError error)
        {
            _resyncInFlight = false;
            Debug.LogWarning("[VLBS] Resync failed: room=" + roomId + ", error=" + error);
        });
    }

    private static DeliveryMethod DeliveryFor(byte channel)
    {
        if (channel == VlbsRelayRouting.ChannelEphemeral)
        {
            return DeliveryMethod.Unreliable;
        }
        if (channel == VlbsRelayRouting.ChannelUnordered)
        {
            return DeliveryMethod.Sequenced;
        }
        return DeliveryMethod.ReliableOrdered;
    }

    private void ResetMatch()
    {
        _matchBuffer.Reset();
        _resyncInFlight = false;
        _staleLogged = false;
        _staleLogSeq = 0;
    }

    internal void ResetMatchSnapshotRoom(int roomId)
    {
        _matchBuffer.ResetForRoom(roomId);
        _staleLogged = false;
        _staleLogSeq = 0;
    }

    private void HandleRelayEvent(VlbsRelayEvent relayEvent)
    {
        if (relayEvent == null)
        {
            return;
        }
        if (_matchBuffer.IsAssembling)
        {
            _matchBuffer.BufferEvent(relayEvent);
            return;
        }
        if (_matchBuffer.IsStaleEvent(relayEvent))
        {
            LogStaleMatchEvent(relayEvent);
            return;
        }
        if (RaiseMatchEvent(relayEvent))
        {
            _matchBuffer.MarkEventApplied(relayEvent);
        }
    }

    private void LogStaleMatchEvent(VlbsRelayEvent relayEvent)
    {
        uint appliedSeq = _matchBuffer.LastAppliedSeq;
        if (_staleLogged && _staleLogSeq == appliedSeq)
        {
            return;
        }
        _staleLogged = true;
        _staleLogSeq = appliedSeq;
        Debug.Log("[VLBS] Stale match event skipped: room=" + relayEvent.RoomId
            + ", seq=" + relayEvent.Seq + ", appliedSeq=" + appliedSeq);
    }

    private void HandleMatchSnapshotPayload(byte[] payload)
    {
        VlbsMatchSnapshot chunk;
        try
        {
            chunk = VlbsMatchMessages.ParseSnapshot(payload);
        }
        catch (VlbsProtocolException exception)
        {
            VlbsErrorCode errorCode = exception.ErrorCode == VlbsErrorCode.SnapshotTooLarge
                ? VlbsErrorCode.SnapshotTooLarge
                : VlbsErrorCode.BadProtocol;
            Debug.LogWarning("[VLBS] Snapshot packet rejected: " + exception.Message);
            HandleMatchError(errorCode);
            return;
        }
        VlbsMatchSnapshot completed;
        VlbsErrorCode error;
        MatchSnapshotResult result = _matchBuffer.AddChunk(chunk, out completed, out error);
        if (result == MatchSnapshotResult.Error)
        {
            HandleMatchError(error);
            return;
        }
        if (result == MatchSnapshotResult.Completed)
        {
            CompleteMatchSnapshot(completed);
        }
    }

    private void CompleteMatchSnapshot(VlbsMatchSnapshot snapshot)
    {
        if (_matchBuffer.IsSnapshotOlder(snapshot))
        {
            Debug.Log("[VLBS] Stale snapshot skipped: room=" + snapshot.RoomId
                + ", seq=" + snapshot.Seq + ", appliedSeq=" + _matchBuffer.LastAppliedSeq);
            return;
        }
        VlbsMatchSnapshotData data;
        try
        {
            data = VlbsMatchSnapshotCodec.Decode(snapshot.RoomId, snapshot.Data);
        }
        catch (VlbsProtocolException exception)
        {
            Debug.LogWarning("[VLBS] Snapshot body rejected: room=" + snapshot.RoomId
                + ", seq=" + snapshot.Seq + ", " + exception.Message);
            VlbsErrorCode errorCode = exception.ErrorCode == VlbsErrorCode.SnapshotTooLarge
                ? VlbsErrorCode.SnapshotTooLarge
                : VlbsErrorCode.BadProtocol;
            HandleMatchError(errorCode);
            return;
        }
        Class378 peer = Class033.class378_1;
        VlbsRoomState roomState = peer != null ? peer.VlbsRoomState : null;
        if (roomState == null || !roomState.Joined || roomState.RoomId != snapshot.RoomId)
        {
            Debug.LogWarning("[VLBS] Snapshot ignored: room state not ready: room="
                + snapshot.RoomId + ", seq=" + snapshot.Seq);
            return;
        }
        roomState.ApplySnapshotState(data);
        int delivered = 0;
        int skipped = 0;
        VlbsMatchTransport transport = peer.VlbsTransport;
        if (transport != null)
        {
            delivered = transport.ReplayCachedEvents(data.Events, out skipped);
        }
        _matchBuffer.ApplySnapshot(snapshot);
        List<VlbsRelayEvent> buffered = _matchBuffer.DrainBufferedAfter(snapshot);
        Debug.Log("[VLBS] Snapshot applied: room=" + snapshot.RoomId + ", seq=" + snapshot.Seq
            + ", bytes=" + (snapshot.Data != null ? snapshot.Data.Length : 0)
            + ", events=" + data.Events.Count + ", delivered=" + delivered
            + ", skipped=" + skipped + ", buffered=" + buffered.Count);
        RaiseMatchSnapshot(snapshot);
        for (int i = 0; i < buffered.Count; i++)
        {
            if (RaiseMatchEvent(buffered[i]))
            {
                _matchBuffer.MarkEventApplied(buffered[i]);
            }
        }
    }

    private void HandleMatchError(VlbsErrorCode code)
    {
        if (code == VlbsErrorCode.SnapshotTooLarge || code == VlbsErrorCode.BadProtocol)
        {
            _matchBuffer.Reset();
        }
        Action<VlbsErrorCode> handler = MatchError;
        if (handler == null)
        {
            return;
        }
        try
        {
            handler(code);
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
        }
    }

    private void RaiseMatchSnapshot(VlbsMatchSnapshot snapshot)
    {
        Action<VlbsMatchSnapshot> handler = MatchSnapshotReceived;
        if (handler == null)
        {
            return;
        }
        try
        {
            handler(snapshot);
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
        }
    }

    private bool RaiseMatchEvent(VlbsRelayEvent relayEvent)
    {
        Action<VlbsRelayEvent> handler = MatchEventReceived;
        if (handler == null)
        {
            return false;
        }
        try
        {
            handler(relayEvent);
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
        }
        return true;
    }
}
