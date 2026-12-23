using Vlbs.Protocol;

namespace Vlbs.Server.Net
{
    public sealed partial class VlbsServer
    {
        private void HandleChatSend(ClientSession session, VlbsChatSend request)
        {
            if (_chatHandler == null)
            {
                SendError(session.Peer, VlbsErrorCode.NotAvailable, "Chat is not available");
                return;
            }
            VlbsChatResult result = _chatHandler.Send(session.AccountId, request.RequestId, request.Text);
            Send(session, VlbsPacketType.ChatResult, result);
            if (result.Ok && result.Message != null)
            {
                BroadcastChat(session.Peer.Id, result.Message);
            }
        }

        private void HandleChatHistory(ClientSession session, VlbsChatHistory request)
        {
            if (_chatHandler == null)
            {
                SendError(session.Peer, VlbsErrorCode.NotAvailable, "Chat is not available");
                return;
            }
            if (session.AccountId == 0)
            {
                SendError(session.Peer, VlbsErrorCode.NotAuthenticated, "Not authenticated");
                return;
            }
            Send(session, VlbsPacketType.ChatHistoryResult, _chatHandler.History(request.Limit));
        }

        private void BroadcastChat(int exceptPeerId, VlbsChatMessage message)
        {
            VlbsChatPush push = new VlbsChatPush { Message = message };
            var peers = _registry.OnlinePeersExcept(exceptPeerId);
            for (int i = 0; i < peers.Count; i++)
            {
                SendToPeer(peers[i], VlbsPacketType.ChatPush, push);
            }
        }
    }
}
