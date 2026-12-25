using System;
using System.Collections.Generic;
using Vlbs.Protocol;
using Vlbs.Server.Rooms;

namespace Vlbs.Server.Net
{
    public sealed partial class VlbsServer
    {
        private static readonly TimeSpan RoomTickInterval = TimeSpan.FromMilliseconds(100);

        private void HandleRoomRequest(ClientSession session, VlbsRoomRequest request)
        {
            if (_roomHandler == null)
            {
                SendError(session.Peer, VlbsErrorCode.NotAvailable, "Rooms are not available");
                return;
            }
            RoomDispatchResult result = _roomHandler.Handle(
                session.Peer.Id,
                session.AccountId,
                session.Login,
                session.DisplayName,
                request);
            Send(session, VlbsPacketType.RoomResponse, result.Response);
            SendRoomDispatch(result.Dispatch, session.Peer.Id);
        }

        private void NotifyRoomsOnline(long accountId, string displayName)
        {
            if (_roomHandler == null)
            {
                return;
            }
            SendRoomDispatches(_roomHandler.NotifyOnline(accountId, displayName, _clock()), -1);
        }

        private void NotifyRoomsOffline(long accountId)
        {
            if (_roomHandler == null)
            {
                return;
            }
            SendRoomDispatches(_roomHandler.NotifyOffline(accountId, _clock()), -1);
        }

        private void TickRoomsIfDue()
        {
            if (_roomHandler == null)
            {
                return;
            }
            DateTimeOffset now = _clock();
            if (now < _lastRoomTick)
            {
                _lastRoomTick = now;
                return;
            }
            if (now - _lastRoomTick < RoomTickInterval)
            {
                return;
            }
            _lastRoomTick = now;
            SendRoomDispatches(_roomHandler.Tick(now), -1);
        }

        private void SendRoomDispatches(
            IReadOnlyList<RoomDispatch> dispatches, int listExceptPeerId)
        {
            if (dispatches == null)
            {
                return;
            }
            for (int i = 0; i < dispatches.Count; i++)
            {
                SendRoomDispatch(dispatches[i], listExceptPeerId);
            }
        }

        private void SendRoomDispatch(RoomDispatch dispatch, int listExceptPeerId)
        {
            if (dispatch == null)
            {
                return;
            }
            SendRoomSyncs(dispatch.Syncs);
            if (dispatch.ListPush != null)
            {
                SendRoomListPush(dispatch.ListPush, listExceptPeerId, dispatch.AdminOnlyListPush);
            }
        }

        private void SendRoomSyncs(IReadOnlyList<RoomSyncTarget> syncs)
        {
            if (syncs == null)
            {
                return;
            }
            for (int i = 0; i < syncs.Count; i++)
            {
                RoomSyncTarget target = syncs[i];
                if (target == null || target.Sync == null)
                {
                    continue;
                }
                IReadOnlyList<int> peers = _registry.PeersOf(target.AccountId);
                for (int j = 0; j < peers.Count; j++)
                {
                    if (target.ExceptPeerId < 0 || peers[j] != target.ExceptPeerId)
                    {
                        SendToPeer(peers[j], VlbsPacketType.RoomSync, target.Sync);
                    }
                }
            }
        }

        private void SendRoomListPush(
            VlbsRoomListPush push, int exceptPeerId, bool adminOnly)
        {
            IReadOnlyList<int> peers = _registry.OnlinePeersExcept(exceptPeerId);
            for (int i = 0; i < peers.Count; i++)
            {
                ClientSession session = FindSessionById(peers[i]);
                if (session == null)
                {
                    continue;
                }
                if (adminOnly && !_options.IsAdmin(session.Login))
                {
                    continue;
                }
                Send(session, VlbsPacketType.RoomListPush, push);
            }
        }
    }
}
