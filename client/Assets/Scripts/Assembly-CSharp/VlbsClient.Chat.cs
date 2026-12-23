using System;
using LiteNetLib;
using Vlbs.Protocol;

public sealed partial class VlbsClient
{
    internal bool SendChatRequest(string text, Action<VlbsChatResult> onResult, Action<VlbsClientError> onError)
    {
        if (!IsReady || _peer == null || _net == null)
        {
            return false;
        }
        ulong requestId = NextRequestId();
        if (!RegisterPending(requestId, RequestKind.Chat, onResult, onError))
        {
            return false;
        }
        VlbsChatSend request = new VlbsChatSend
        {
            RequestId = requestId,
            Text = text ?? string.Empty
        };
        byte[] datagram = VlbsMessageCodec.EncodeDatagram(
            VlbsPacketType.ChatSend,
            request,
            _sessionId,
            ++_sequence);
        _peer.Send(datagram, 0, DeliveryMethod.ReliableOrdered);
        return true;
    }

    internal bool SendChatHistoryRequest(int limit, Action<VlbsChatHistoryResult> onResult, Action<VlbsClientError> onError)
    {
        if (!IsReady || _peer == null || _net == null)
        {
            return false;
        }
        if (!RegisterChatHistoryPending(onResult, onError))
        {
            return false;
        }
        VlbsChatHistory request = new VlbsChatHistory { Limit = limit };
        byte[] datagram = VlbsMessageCodec.EncodeDatagram(
            VlbsPacketType.ChatHistory,
            request,
            _sessionId,
            ++_sequence);
        _peer.Send(datagram, 0, DeliveryMethod.ReliableOrdered);
        return true;
    }

    private void HandleChatResult(VlbsChatResult result)
    {
        if (result == null)
        {
            return;
        }
        PendingRequest pending = TakePending(result.RequestId, RequestKind.Chat);
        if (pending == null)
        {
            return;
        }
        if (pending.Chat != null)
        {
            InvokePendingCallback(pending.Chat, result);
        }
    }

    private void HandleChatHistoryResult(VlbsChatHistoryResult result)
    {
        PendingRequest pending = TakeChatHistoryPending();
        if (pending == null)
        {
            return;
        }
        if (pending.ChatHistory != null)
        {
            InvokePendingCallback(pending.ChatHistory, result ?? new VlbsChatHistoryResult());
        }
    }

    private void HandleChatPush(VlbsChatPush push)
    {
        if (push == null || push.Message == null)
        {
            return;
        }
        VlbsChatGateway.HandlePush(push.Message);
    }
}
