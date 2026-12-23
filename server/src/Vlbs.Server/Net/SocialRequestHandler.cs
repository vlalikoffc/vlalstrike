using System;
using System.Collections.Generic;
using Vlbs.Protocol;
using Vlbs.Server.Security;
using Vlbs.Server.Social;

namespace Vlbs.Server.Net
{
    public sealed class SocialDispatchResult
    {
        public VlbsSocialResponse Response { get; }
        public IReadOnlyList<SocialSyncTarget> Syncs { get; }

        public SocialDispatchResult(VlbsSocialResponse response, IReadOnlyList<SocialSyncTarget> syncs)
        {
            Response = response;
            Syncs = syncs ?? Array.Empty<SocialSyncTarget>();
        }
    }

    public sealed class SocialRequestHandler
    {
        public const int DefaultLimit = 20;
        public static readonly TimeSpan DefaultWindow = TimeSpan.FromSeconds(10);

        private readonly FriendsService _friends;
        private readonly ClanService _clans;
        private readonly SocialNotifications _notifications;
        private readonly RateLimiter _limiter;
        private readonly ClanChatRateLimiter _clanChatLimiter;
        private readonly Func<DateTimeOffset> _clock;
        private readonly Action<string> _log;

        public SocialRequestHandler(
            FriendsService friends,
            ClanService clans,
            SocialNotifications notifications,
            RateLimiter limiter,
            ClanChatRateLimiter clanChatLimiter,
            Func<DateTimeOffset> clock,
            Action<string> log = null)
        {
            _friends = friends ?? throw new ArgumentNullException(nameof(friends));
            _clans = clans ?? throw new ArgumentNullException(nameof(clans));
            _notifications = notifications ?? throw new ArgumentNullException(nameof(notifications));
            _limiter = limiter ?? throw new ArgumentNullException(nameof(limiter));
            _clanChatLimiter = clanChatLimiter ?? throw new ArgumentNullException(nameof(clanChatLimiter));
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
            _log = log ?? (_ => { });
        }

        public SocialDispatchResult Handle(long accountId, VlbsSocialRequest request)
        {
            if (accountId == 0)
            {
                return Reject(request, VlbsErrorCode.NotAuthenticated);
            }
            DateTimeOffset now = _clock();
            if ((VlbsSocialAction)request.Action != VlbsSocialAction.ClanChatSend
                && !_limiter.Allow("social:" + accountId, now))
            {
                return Reject(request, VlbsErrorCode.RateLimited);
            }
            try
            {
                SocialDispatch dispatch;
                switch ((VlbsSocialAction)request.Action)
                {
                    case VlbsSocialAction.GetFriends:
                        dispatch = _friends.GetFriends(accountId);
                        break;
                    case VlbsSocialAction.FriendRequestSend:
                        dispatch = _friends.FriendRequestSend(accountId, request.TargetId, request.RequestId);
                        break;
                    case VlbsSocialAction.FriendRequestRespond:
                        dispatch = _friends.FriendRequestRespond(
                            accountId, request.TargetId, request.Value != 0, request.RequestId);
                        break;
                    case VlbsSocialAction.FriendRemove:
                        dispatch = _friends.FriendRemove(accountId, request.TargetId, request.RequestId);
                        break;
                    case VlbsSocialAction.PlayerInfo:
                        dispatch = _friends.PlayerInfo(accountId, request.TargetId);
                        break;
                    case VlbsSocialAction.GetSocial:
                        dispatch = _friends.GetSocial(accountId);
                        break;
                    case VlbsSocialAction.GetClan:
                        dispatch = _clans.GetClan(accountId);
                        break;
                    case VlbsSocialAction.ClanCreate:
                        dispatch = _clans.ClanCreate(accountId, request.Text, request.Extra, request.RequestId);
                        break;
                    case VlbsSocialAction.ClanInvite:
                        dispatch = _clans.ClanInvite(accountId, request.TargetId, request.RequestId);
                        break;
                    case VlbsSocialAction.ClanInviteRespond:
                        dispatch = _clans.ClanInviteRespond(
                            accountId, request.TargetId, request.Value != 0, request.RequestId);
                        break;
                    case VlbsSocialAction.ClanKick:
                        dispatch = _clans.ClanKick(accountId, request.TargetId, request.RequestId);
                        break;
                    case VlbsSocialAction.ClanLeave:
                        dispatch = _clans.ClanLeave(accountId, request.RequestId);
                        break;
                    case VlbsSocialAction.ClanDelete:
                        dispatch = _clans.ClanDelete(accountId, request.RequestId);
                        break;
                    case VlbsSocialAction.ClanTransferLeadership:
                        dispatch = _clans.ClanTransferLeadership(accountId, request.TargetId, request.RequestId);
                        break;
                    case VlbsSocialAction.ClanChatSend:
                        if (!_clanChatLimiter.Allow("clanchat:" + accountId, now))
                        {
                            dispatch = new SocialDispatch(new VlbsSocialResponse
                            {
                                Ok = false,
                                Error = VlbsErrorCode.RateLimited
                            }, Array.Empty<SocialSyncTarget>());
                        }
                        else
                        {
                            dispatch = _clans.ClanChatSend(
                                accountId, request.Text, request.ClientMessageId, request.RequestId);
                        }
                        break;
                    case VlbsSocialAction.ClanChatHistory:
                        dispatch = _clans.ClanChatHistory(accountId, request.Cursor);
                        break;
                    default:
                        dispatch = new SocialDispatch(new VlbsSocialResponse
                        {
                            Ok = false,
                            Error = VlbsErrorCode.UnknownAction
                        }, Array.Empty<SocialSyncTarget>());
                        break;
                }
                dispatch.Response.RequestId = request.RequestId;
                dispatch.Response.Action = request.Action;
                return new SocialDispatchResult(dispatch.Response, dispatch.Syncs);
            }
            catch (Exception exception)
            {
                _log("social request failed (account " + accountId + ", action " + request.Action + "): "
                    + exception.GetType().Name + ": " + exception.Message);
                return Reject(request, VlbsErrorCode.Internal);
            }
        }

        public IReadOnlyList<SocialSyncTarget> NotifyOnline(long accountId)
        {
            return _notifications.Online(accountId);
        }

        public IReadOnlyList<SocialSyncTarget> NotifyOffline(long accountId)
        {
            return _notifications.Offline(accountId, _clock());
        }

        public IReadOnlyList<SocialSyncTarget> NotifyNameChanged(long accountId)
        {
            return _notifications.NameChanged(accountId);
        }

        private static SocialDispatchResult Reject(VlbsSocialRequest request, VlbsErrorCode error)
        {
            VlbsSocialResponse response = new VlbsSocialResponse
            {
                RequestId = request.RequestId,
                Action = request.Action,
                Ok = false,
                Error = error
            };
            return new SocialDispatchResult(response, Array.Empty<SocialSyncTarget>());
        }
    }
}
