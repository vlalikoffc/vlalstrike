using System;
using System.Collections.Generic;
using LiteNetLib;
using UnityEngine;
using Vlbs.Protocol;

public sealed partial class VlbsClient
{
    private readonly VlbsMatchSnapshotBuffer _matchBuffer = new VlbsMatchSnapshotBuffer();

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
        if (sent || onError == null)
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
            return;
        }
        RaiseMatchEvent(relayEvent);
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
            if (exception.ErrorCode == VlbsErrorCode.SnapshotTooLarge)
            {
                HandleMatchError(exception.ErrorCode);
                return;
            }
            throw;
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
        _matchBuffer.ApplySnapshot(snapshot);
        List<VlbsRelayEvent> buffered = _matchBuffer.DrainBufferedAfter(snapshot);
        RaiseMatchSnapshot(snapshot);
        for (int i = 0; i < buffered.Count; i++)
        {
            RaiseMatchEvent(buffered[i]);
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

    private void RaiseMatchEvent(VlbsRelayEvent relayEvent)
    {
        Action<VlbsRelayEvent> handler = MatchEventReceived;
        if (handler == null)
        {
            return;
        }
        try
        {
            handler(relayEvent);
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
        }
    }
}
