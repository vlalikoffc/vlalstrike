using System;
using LiteNetLib;
using UnityEngine;
using Vlbs.Protocol;

public sealed partial class VlbsClient
{
    private sealed class PendingIcon
    {
        public ulong RequestId;
        public int TotalSize;
        public byte[] Buffer;
        public int Offset;
        public Action<byte[]> OnSuccess;
        public Action<VlbsClientError> OnError;
        public float Deadline;
    }

    private const float IconChunkTimeout = 8f;

    private PendingIcon _pendingIcon;

    public bool RequestIcon(Action<byte[]> onSuccess, Action<VlbsClientError> onError)
    {
        if (_state != ClientState.Ready || _peer == null || _net == null)
        {
            return false;
        }
        if (_pendingIcon != null)
        {
            return false;
        }
        _pendingIcon = new PendingIcon
        {
            RequestId = NextRequestId(),
            OnSuccess = onSuccess,
            OnError = onError
        };
        SendIconRequest(0);
        return true;
    }

    private void SendIconRequest(int offset)
    {
        if (_pendingIcon == null || _peer == null)
        {
            return;
        }
        _pendingIcon.Deadline = Time.unscaledTime + IconChunkTimeout;
        VlbsIconRequest request = new VlbsIconRequest
        {
            RequestId = _pendingIcon.RequestId,
            Offset = offset
        };
        byte[] datagram = VlbsMessageCodec.EncodeDatagram(
            VlbsPacketType.IconRequest,
            request,
            _sessionId,
            ++_sequence);
        _peer.Send(datagram, 0, DeliveryMethod.ReliableOrdered);
    }

    private void UpdateIcon(float now)
    {
        if (_pendingIcon == null)
        {
            return;
        }
        if (now >= _pendingIcon.Deadline)
        {
            FinishIconError(VlbsClientError.Timeout);
        }
    }

    private void HandleIconChunk(VlbsIconChunk chunk)
    {
        PendingIcon pending = _pendingIcon;
        if (pending == null || chunk == null || chunk.RequestId != pending.RequestId)
        {
            return;
        }
        pending.Deadline = Time.unscaledTime + IconChunkTimeout;
        int dataLength = chunk.Data != null ? chunk.Data.Length : 0;
        if (chunk.TotalSize == 0)
        {
            if (chunk.Offset == 0 && dataLength == 0 && chunk.Last)
            {
                FinishIconSuccess(null);
            }
            else
            {
                FinishIconError(VlbsClientError.BadResponse);
            }
            return;
        }
        if (chunk.TotalSize < 0 || chunk.TotalSize > VlbsConstants.MaxIconBytes)
        {
            FinishIconError(VlbsClientError.BadResponse);
            return;
        }
        if (chunk.Offset < 0 || chunk.Offset != pending.Offset)
        {
            FinishIconError(VlbsClientError.BadResponse);
            return;
        }
        if (pending.Buffer == null)
        {
            pending.Buffer = new byte[chunk.TotalSize];
        }
        else if (pending.Buffer.Length != chunk.TotalSize)
        {
            FinishIconError(VlbsClientError.BadResponse);
            return;
        }
        if (dataLength > chunk.TotalSize - pending.Offset)
        {
            FinishIconError(VlbsClientError.BadResponse);
            return;
        }
        if (dataLength > 0)
        {
            Buffer.BlockCopy(chunk.Data, 0, pending.Buffer, pending.Offset, dataLength);
            pending.Offset += dataLength;
        }
        if (!chunk.Last)
        {
            if (dataLength == 0)
            {
                FinishIconError(VlbsClientError.BadResponse);
                return;
            }
            SendIconRequest(pending.Offset);
            return;
        }
        if (pending.Offset != chunk.TotalSize)
        {
            FinishIconError(VlbsClientError.BadResponse);
            return;
        }
        FinishIconSuccess(pending.Buffer);
    }

    private void FinishIconSuccess(byte[] data)
    {
        PendingIcon pending = _pendingIcon;
        _pendingIcon = null;
        if (pending == null || pending.OnSuccess == null)
        {
            return;
        }
        try
        {
            pending.OnSuccess(data);
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
        }
    }

    private void FinishIconError(VlbsClientError error)
    {
        PendingIcon pending = _pendingIcon;
        _pendingIcon = null;
        if (pending == null || pending.OnError == null)
        {
            return;
        }
        try
        {
            pending.OnError(error);
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
        }
    }

    private void CancelIcon()
    {
        _pendingIcon = null;
    }
}
