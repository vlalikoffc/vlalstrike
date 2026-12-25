using System;
using Vlbs.Protocol;
using Vlbs.Server.Auth;

namespace Vlbs.Server.Net
{
    public sealed partial class VlbsServer
    {
        private void HandleMenuRequest(ClientSession session, VlbsMenuRequest request)
        {
            if (_menuHandler == null)
            {
                SendError(session.Peer, VlbsErrorCode.NotAvailable, "Menu is not available");
                return;
            }
            MenuDispatchResult result = _menuHandler.Handle(
                session.Peer.Id, session.AccountId, session.SessionId, request);
            Send(session, VlbsPacketType.MenuResponse, result.Response);
            if (result.Response.Ok && request.Action == (byte)VlbsMenuAction.ChangeName
                && _socialHandler != null)
            {
                SendSocialSyncs(_socialHandler.NotifyNameChanged(session.AccountId), -1);
            }
            if (result.Sync == null)
            {
                return;
            }
            for (int i = 0; i < result.SyncPeerIds.Count; i++)
            {
                SendToPeer(result.SyncPeerIds[i], VlbsPacketType.ProfileSync, result.Sync);
            }
        }

        private void SendToPeer(int peerId, VlbsPacketType type, object message)
        {
            ClientSession session = FindSessionById(peerId);
            if (session != null)
            {
                Send(session, type, message);
            }
        }

        private ClientSession FindSessionById(int peerId)
        {
            lock (_sessionsLock)
            {
                ClientSession session;
                return _sessions.TryGetValue(peerId, out session) ? session : null;
            }
        }

        private void ApplyAuthOutcome(ClientSession session, AuthOutcome outcome)
        {
            bool cameOnline = false;
            if (outcome.Ok)
            {
                session.AccountId = outcome.Profile.AccountId;
                session.Login = outcome.Profile.Login;
                session.DisplayName = outcome.Profile.DisplayName;
                cameOnline = _registry.Attach(session.AccountId, session.Peer.Id);
                if (cameOnline && _socialHandler != null)
                {
                    SendSocialSyncs(_socialHandler.NotifyOnline(session.AccountId), session.Peer.Id);
                }
            }
            LogAuthResult(outcome);
            SendAuthResult(session, outcome);
            if (outcome.Ok && cameOnline)
            {
                NotifyRoomsOnline(session.AccountId, session.DisplayName);
            }
        }
    }
}
