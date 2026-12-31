using System;
using LiteNetLib;
using UnityEngine;
using Vlbs.Protocol;

public sealed partial class VlbsClient
{
    internal bool SendRoomRequest(VlbsRoomAction action, int roomId, int targetAccountId, bool open,
        string password, VlbsRoomFilter filter, VlbsRoomSettings settings,
        Action<VlbsRoomResponse> onResponse, Action<VlbsClientError> onError, string roomName = "")
    {
        if (!IsReady || _peer == null || _net == null)
        {
            return false;
        }
        ulong requestId = NextRequestId();
        if (!RegisterPending(requestId, RequestKind.Rooms, onResponse, onError))
        {
            return false;
        }
        VlbsRoomRequest request = new VlbsRoomRequest
        {
            RequestId = requestId,
            Action = (byte)action,
            RoomId = roomId,
            RoomName = roomName ?? string.Empty,
            TargetAccountId = targetAccountId,
            Open = open,
            Password = password ?? string.Empty,
            Filter = filter,
            Settings = settings
        };
        byte[] datagram = VlbsMessageCodec.EncodeDatagram(
            VlbsPacketType.RoomRequest,
            request,
            _sessionId,
            ++_sequence);
        _peer.Send(datagram, 0, DeliveryMethod.ReliableOrdered);
        return true;
    }

    private void HandleRoomResponse(VlbsRoomResponse response)
    {
        if (response == null)
        {
            return;
        }
        PendingRequest pending = TakePending(response.RequestId, RequestKind.Rooms);
        if (pending == null)
        {
            return;
        }
        VlbsRoomStore.ApplyResponse(response);
        if (pending.Rooms != null)
        {
            InvokePendingCallback(pending.Rooms, response);
        }
    }

    private void HandleRoomSync(VlbsRoomSync sync)
    {
        if (sync == null)
        {
            return;
        }
        bool clearedOwnRoom = VlbsRoomStore.ApplySync(sync);
        if (clearedOwnRoom && (VlbsRoomSyncEvent)sync.Event == VlbsRoomSyncEvent.Kicked)
        {
            MonoBehaviour067.Method00549(VlbsLocalization.Get("room_kicked"));
        }
    }

    private void HandleRoomListPush(VlbsRoomListPush push)
    {
        VlbsRoomStore.ApplyListPush(push);
    }

    public int LatencyMs
    {
        get { return _peer != null ? _peer.RoundTripTime : -1; }
    }

    public string PingText()
    {
        int latency = LatencyMs;
        if (latency < 0)
        {
            return VlbsLocalization.Get("server_ping_unknown");
        }
        return string.Format(VlbsLocalization.Get("server_ping"), latency);
    }
}
