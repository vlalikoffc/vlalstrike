using System;
using System.Collections.Generic;
using Vlbs.Protocol;
using Vlbs.Server.Relay;

namespace Vlbs.Server.Net
{
    public sealed class RelayDelivery
    {
        public int PeerId { get; }
        public VlbsRelayEvent Event { get; }
        public byte Channel { get; }

        public RelayDelivery(int peerId, VlbsRelayEvent relayEvent, byte channel)
        {
            PeerId = peerId;
            Event = relayEvent;
            Channel = channel;
        }
    }

    public sealed class RelayRequestResult
    {
        public VlbsErrorCode Error { get; }
        public IReadOnlyList<RelayDelivery> Deliveries { get; }

        private RelayRequestResult(VlbsErrorCode error, IReadOnlyList<RelayDelivery> deliveries)
        {
            Error = error;
            Deliveries = deliveries ?? Array.Empty<RelayDelivery>();
        }

        public static RelayRequestResult Fail(VlbsErrorCode error)
        {
            return new RelayRequestResult(error, null);
        }

        public static RelayRequestResult Ok(IReadOnlyList<RelayDelivery> deliveries)
        {
            return new RelayRequestResult(VlbsErrorCode.None, deliveries);
        }
    }

    public sealed class RelaySnapshotResult
    {
        public VlbsErrorCode Error { get; }
        public IReadOnlyList<VlbsMatchSnapshot> Chunks { get; }

        private RelaySnapshotResult(VlbsErrorCode error, IReadOnlyList<VlbsMatchSnapshot> chunks)
        {
            Error = error;
            Chunks = chunks ?? Array.Empty<VlbsMatchSnapshot>();
        }

        public static RelaySnapshotResult Fail(VlbsErrorCode error)
        {
            return new RelaySnapshotResult(error, null);
        }

        public static RelaySnapshotResult Ok(IReadOnlyList<VlbsMatchSnapshot> chunks)
        {
            return new RelaySnapshotResult(VlbsErrorCode.None, chunks);
        }
    }

    public sealed class RelayRequestHandler
    {
        private readonly RelayService _service;
        private readonly SessionRegistry _registry;
        private readonly Func<DateTimeOffset> _clock;

        public RelayRequestHandler(
            RelayService service, SessionRegistry registry, Func<DateTimeOffset> clock)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
            _registry = registry ?? throw new ArgumentNullException(nameof(registry));
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
        }

        public RelayRequestResult Handle(
            int peerId, long accountId, VlbsRelayRequest request)
        {
            if (accountId == 0)
            {
                return RelayRequestResult.Fail(VlbsErrorCode.NotAuthenticated);
            }
            RelayDispatch dispatch = _service.HandleRequest(accountId, request, _clock());
            if (dispatch.Error != VlbsErrorCode.None)
            {
                return RelayRequestResult.Fail(dispatch.Error);
            }
            return RelayRequestResult.Ok(ToDeliveries(dispatch.Event, dispatch.RecipientAccountIds));
        }

        public IReadOnlyList<RelayDelivery> PublishMasterChanged(
            int roomId, long masterAccountId)
        {
            RelayPublish publish = _service.PublishMasterChanged(roomId, masterAccountId);
            if (publish == null)
            {
                return Array.Empty<RelayDelivery>();
            }
            return ToDeliveries(publish.Event, publish.RecipientAccountIds);
        }

        public RelaySnapshotResult BuildSnapshot(int roomId)
        {
            RelaySnapshot snapshot = _service.BuildSnapshot(roomId);
            if (snapshot.Error != VlbsErrorCode.None)
            {
                return RelaySnapshotResult.Fail(snapshot.Error);
            }
            return RelaySnapshotResult.Ok(snapshot.Chunks);
        }

        public bool HasCachedEvents(int roomId)
        {
            return _service.HasCachedEvents(roomId);
        }

        public void RemoveRoom(int roomId)
        {
            _service.RemoveRoom(roomId);
        }

        private IReadOnlyList<RelayDelivery> ToDeliveries(
            VlbsRelayEvent relayEvent, IReadOnlyList<long> recipients)
        {
            byte channel = VlbsRelayRouting.ChannelFor(relayEvent.EventCode);
            List<RelayDelivery> deliveries = new List<RelayDelivery>();
            for (int i = 0; i < recipients.Count; i++)
            {
                IReadOnlyList<int> peers = _registry.PeersOf(recipients[i]);
                for (int j = 0; j < peers.Count; j++)
                {
                    deliveries.Add(new RelayDelivery(peers[j], relayEvent, channel));
                }
            }
            return deliveries;
        }
    }
}
