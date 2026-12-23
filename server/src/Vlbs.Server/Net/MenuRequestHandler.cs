using System;
using System.Collections.Generic;
using Vlbs.Protocol;
using Vlbs.Server.Menu;
using Vlbs.Server.Security;

namespace Vlbs.Server.Net
{
    public sealed class MenuDispatchResult
    {
        public VlbsMenuResponse Response { get; }
        public VlbsProfileSync Sync { get; }
        public IReadOnlyList<int> SyncPeerIds { get; }

        public MenuDispatchResult(VlbsMenuResponse response, VlbsProfileSync sync, IReadOnlyList<int> syncPeerIds)
        {
            Response = response;
            Sync = sync;
            SyncPeerIds = syncPeerIds;
        }
    }

    public sealed class MenuRequestHandler
    {
        public const int DefaultLimit = 20;
        public static readonly TimeSpan DefaultWindow = TimeSpan.FromSeconds(10);

        private readonly MenuService _service;
        private readonly SessionRegistry _registry;
        private readonly RateLimiter _limiter;
        private readonly Func<DateTimeOffset> _clock;
        private readonly Action<string> _log;

        public MenuRequestHandler(
            MenuService service,
            SessionRegistry registry,
            RateLimiter limiter,
            Func<DateTimeOffset> clock,
            Action<string> log = null)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
            _registry = registry ?? throw new ArgumentNullException(nameof(registry));
            _limiter = limiter ?? throw new ArgumentNullException(nameof(limiter));
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
            _log = log ?? (_ => { });
        }

        public MenuDispatchResult Handle(int peerId, long accountId, ulong sessionId, VlbsMenuRequest request)
        {
            if (accountId == 0)
            {
                return Reject(request, VlbsErrorCode.NotAuthenticated);
            }
            if (!_limiter.Allow("menu:" + accountId, _clock()))
            {
                return Reject(request, VlbsErrorCode.RateLimited);
            }
            VlbsMenuResponse response;
            try
            {
                response = _service.Handle(accountId, request, sessionId);
            }
            catch (Exception exception)
            {
                _log("menu request failed: " + exception.GetType().Name + ": " + exception.Message);
                return Reject(request, VlbsErrorCode.Internal);
            }
            if (!response.Ok || response.Action == (byte)VlbsMenuAction.RefreshProfile)
            {
                return new MenuDispatchResult(response, null, Array.Empty<int>());
            }
            VlbsProfileSync sync = new VlbsProfileSync
            {
                Revision = response.Profile.Revision,
                Profile = response.Profile
            };
            return new MenuDispatchResult(response, sync, OtherPeers(accountId, peerId));
        }

        private static MenuDispatchResult Reject(VlbsMenuRequest request, VlbsErrorCode error)
        {
            VlbsMenuResponse response = new VlbsMenuResponse
            {
                RequestId = request.RequestId,
                Action = request.Action,
                Ok = false,
                ErrorCode = error,
                Outcome = new VlbsMenuOutcome(),
                Profile = new VlbsProfile()
            };
            return new MenuDispatchResult(response, null, Array.Empty<int>());
        }

        private IReadOnlyList<int> OtherPeers(long accountId, int exceptPeerId)
        {
            IReadOnlyList<int> peers = _registry.PeersOf(accountId);
            List<int> others = new List<int>();
            for (int i = 0; i < peers.Count; i++)
            {
                if (peers[i] != exceptPeerId)
                {
                    others.Add(peers[i]);
                }
            }
            return others;
        }
    }
}
