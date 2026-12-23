using System.Collections.Generic;
using Vlbs.Protocol;
using Vlbs.Server.Social;

namespace Vlbs.Server.Net
{
    public sealed partial class VlbsServer
    {
        private void HandleSocialRequest(ClientSession session, VlbsSocialRequest request)
        {
            if (_socialHandler == null)
            {
                SendError(session.Peer, VlbsErrorCode.NotAvailable, "Social is not available");
                return;
            }
            SocialDispatchResult result = _socialHandler.Handle(session.AccountId, request);
            Send(session, VlbsPacketType.SocialResponse, result.Response);
            SendSocialSyncs(result.Syncs, session.Peer.Id);
        }

        private void SendSocialSyncs(IReadOnlyList<SocialSyncTarget> syncs, int exceptPeerId)
        {
            if (syncs == null)
            {
                return;
            }
            for (int i = 0; i < syncs.Count; i++)
            {
                SocialSyncTarget target = syncs[i];
                IReadOnlyList<int> peers = _registry.PeersOf(target.AccountId);
                for (int j = 0; j < peers.Count; j++)
                {
                    if (exceptPeerId < 0 || peers[j] != exceptPeerId)
                    {
                        SendToPeer(peers[j], VlbsPacketType.SocialSync, target.Sync);
                    }
                }
            }
        }
    }
}
