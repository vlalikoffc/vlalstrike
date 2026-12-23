using System;
using LiteNetLib;
using Vlbs.Protocol;

public sealed partial class VlbsClient
{
    internal bool SendSocialRequest(byte action, int targetId, int value, ulong clientMessageId, long cursor,
        string text, string extra, Action<VlbsSocialResponse> onResponse, Action<VlbsClientError> onError)
    {
        if (!IsReady || _peer == null || _net == null)
        {
            return false;
        }
        ulong requestId = NextRequestId();
        if (!RegisterPending(requestId, RequestKind.Social, onResponse, onError))
        {
            return false;
        }
        VlbsSocialRequest request = new VlbsSocialRequest
        {
            RequestId = requestId,
            Action = action,
            TargetId = targetId,
            Value = value,
            ClientMessageId = clientMessageId,
            Cursor = cursor,
            Text = text ?? string.Empty,
            Extra = extra ?? string.Empty
        };
        byte[] datagram = VlbsMessageCodec.EncodeDatagram(
            VlbsPacketType.SocialRequest,
            request,
            _sessionId,
            ++_sequence);
        _peer.Send(datagram, 0, DeliveryMethod.ReliableOrdered);
        return true;
    }

    private void HandleSocialResponse(VlbsSocialResponse response)
    {
        if (response == null)
        {
            return;
        }
        PendingRequest pending = TakePending(response.RequestId, RequestKind.Social);
        if (pending == null)
        {
            return;
        }
        if (response.Ok)
        {
            if (response.Friends != null)
            {
                VlbsSocialStore.ApplyFriends(response.Friends);
            }
            if (response.Clan != null)
            {
                VlbsSocialStore.ApplyClan(response.Clan);
            }
            if (response.ChatHistory != null)
            {
                VlbsSocialStore.ApplyClanChatHistory(response.ChatHistory);
            }
            if (response.Message != null && response.Action == (byte)VlbsSocialAction.ClanChatSend)
            {
                VlbsSocialStore.AddClanChatMessage(response.Message);
            }
        }
        if (pending.Social != null)
        {
            InvokePendingCallback(pending.Social, response);
        }
    }

    private void HandleSocialSync(VlbsSocialSync sync)
    {
        if (sync != null)
        {
            VlbsSocialStore.ApplySync(sync);
        }
    }
}
