using System;
using System.Collections.Generic;
using LiteNetLib;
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
            if (result.Dispatch.ResyncRoomId != 0)
            {
                SendMatchSnapshot(session, result.Dispatch.ResyncRoomId);
            }
        }

        private void HandleRelayRequest(ClientSession session, VlbsRelayRequest request)
        {
            if (_relayHandler == null)
            {
                SendError(session.Peer, VlbsErrorCode.NotAvailable, "Match relay is not available");
                return;
            }
            RelayRequestResult result = _relayHandler.Handle(
                session.Peer.Id, session.AccountId, request);
            if (result.Error != VlbsErrorCode.None)
            {
                SendError(session.Peer, result.Error, "Relay request rejected");
                return;
            }
            SendRelayDeliveries(result.Deliveries);
        }

        private void SendRelayDeliveries(IReadOnlyList<RelayDelivery> deliveries)
        {
            if (deliveries == null)
            {
                return;
            }
            for (int i = 0; i < deliveries.Count; i++)
            {
                RelayDelivery delivery = deliveries[i];
                ClientSession target = FindSessionById(delivery.PeerId);
                if (target == null)
                {
                    continue;
                }
                DeliveryMethod method = delivery.Channel == VlbsRelayRouting.ChannelUnordered
                    ? DeliveryMethod.Sequenced
                    : DeliveryMethod.ReliableOrdered;
                SendOnChannel(
                    target, VlbsPacketType.RelayEvent, delivery.Event, delivery.Channel, method);
            }
        }

        private void SendMatchSnapshot(ClientSession session, int roomId)
        {
            if (_relayHandler == null)
            {
                SendError(session.Peer, VlbsErrorCode.NotAvailable, "Match relay is not available");
                return;
            }
            RelaySnapshotResult snapshot = _relayHandler.BuildSnapshot(roomId);
            if (snapshot.Error != VlbsErrorCode.None)
            {
                SendError(session.Peer, snapshot.Error, "Snapshot is too large");
                return;
            }
            for (int i = 0; i < snapshot.Chunks.Count; i++)
            {
                SendOnChannel(
                    session,
                    VlbsPacketType.MatchSnapshot,
                    snapshot.Chunks[i],
                    0,
                    DeliveryMethod.ReliableOrdered);
            }
        }

        private void NotifyRoomsOnline(ClientSession session)
        {
            if (_roomHandler == null)
            {
                return;
            }
            IReadOnlyList<RoomDispatch> dispatches = _roomHandler.NotifyOnline(
                session.AccountId, session.DisplayName, _clock());
            SendRoomDispatches(dispatches, -1);
            if (dispatches == null)
            {
                return;
            }
            for (int i = 0; i < dispatches.Count; i++)
            {
                if (dispatches[i].ResyncRoomId != 0)
                {
                    SendMatchSnapshot(session, dispatches[i].ResyncRoomId);
                }
            }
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
            ApplyRelayEffects(dispatch);
            if (dispatch.ListPush != null)
            {
                SendRoomListPush(dispatch.ListPush, listExceptPeerId);
            }
        }

        private void ApplyRelayEffects(RoomDispatch dispatch)
        {
            if (_relayHandler == null)
            {
                return;
            }
            if (dispatch.ClosedRoomId != 0)
            {
                _relayHandler.RemoveRoom(dispatch.ClosedRoomId);
            }
            if (dispatch.MasterChangedRoomId != 0 && dispatch.MasterChangedAccountId != 0)
            {
                SendRelayDeliveries(_relayHandler.PublishMasterChanged(
                    dispatch.MasterChangedRoomId, dispatch.MasterChangedAccountId));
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

        private void SendRoomListPush(VlbsRoomListPush push, int exceptPeerId)
        {
            IReadOnlyList<int> peers = _registry.OnlinePeersExcept(exceptPeerId);
            for (int i = 0; i < peers.Count; i++)
            {
                ClientSession session = FindSessionById(peers[i]);
                if (session == null)
                {
                    continue;
                }
                Send(session, VlbsPacketType.RoomListPush, push);
            }
        }
    }
}
