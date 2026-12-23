using System;
using System.Collections.Generic;
using Vlbs.Protocol;
using Vlbs.Server.Storage;

namespace Vlbs.Server.Social
{
    public sealed class FriendsService
    {
        private readonly SocialStore _store;
        private readonly AccountStore _accounts;
        private readonly SocialSnapshots _snapshots;
        private readonly Func<DateTimeOffset> _clock;

        public FriendsService(
            SocialStore store,
            AccountStore accounts,
            SocialSnapshots snapshots,
            Func<DateTimeOffset> clock)
        {
            _store = store ?? throw new ArgumentNullException(nameof(store));
            _accounts = accounts ?? throw new ArgumentNullException(nameof(accounts));
            _snapshots = snapshots ?? throw new ArgumentNullException(nameof(snapshots));
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
        }

        public SocialDispatch GetFriends(long accountId)
        {
            VlbsSocialResponse response = new VlbsSocialResponse
            {
                Ok = true,
                Friends = _snapshots.BuildFriends(accountId)
            };
            return SocialDispatch.Empty(response);
        }

        public SocialDispatch GetSocial(long accountId)
        {
            long nowSeconds = _clock().ToUnixTimeSeconds();
            VlbsSocialResponse response = new VlbsSocialResponse
            {
                Ok = true,
                Friends = _snapshots.BuildFriends(accountId),
                Clan = _snapshots.BuildClan(accountId, nowSeconds)
            };
            return SocialDispatch.Empty(response);
        }

        public SocialDispatch PlayerInfo(long selfId, int targetId)
        {
            VlbsSocialResponse response = new VlbsSocialResponse();
            long target = targetId;
            if (targetId <= 0)
            {
                response.Ok = false;
                response.Error = VlbsErrorCode.PlayerNotFound;
                return SocialDispatch.Empty(response);
            }
            Account account = _accounts.FindById(target);
            if (account == null)
            {
                response.Ok = false;
                response.Error = VlbsErrorCode.PlayerNotFound;
                return SocialDispatch.Empty(response);
            }
            bool allowed = target == selfId || _store.AreFriends(selfId, target) || _store.AreClanMates(selfId, target);
            if (!allowed)
            {
                response.Ok = false;
                response.Error = VlbsErrorCode.NotAllowed;
                return SocialDispatch.Empty(response);
            }
            response.Ok = true;
            response.PlayerInfo = new VlbsPlayerInfo
            {
                AccountId = checked((int)account.Id),
                Name = account.DisplayName ?? string.Empty,
                Level = account.Level,
                Xp = unchecked((int)account.Xp),
                Kills = account.Kills,
                Deaths = account.Deaths,
                Headshots = account.Headshots,
                PlaySeconds = account.PlayTime,
                LastSeenAt = account.LastSeenAt,
                Online = _snapshots.IsOnline(account.Id)
            };
            return SocialDispatch.Empty(response);
        }

        public SocialDispatch FriendRequestSend(long accountId, int targetId, ulong requestId)
        {
            long nowSeconds = _clock().ToUnixTimeSeconds();
            SocialExecuteResult executed = _store.Execute(
                accountId,
                requestId,
                (byte)VlbsSocialAction.FriendRequestSend,
                nowSeconds,
                tx => SendRequestInTx(tx, accountId, targetId));
            VlbsFriendsSnapshot snapshot = _snapshots.BuildFriends(accountId);
            VlbsSocialResponse response = new VlbsSocialResponse
            {
                Ok = executed.Receipt.Ok,
                Error = executed.Receipt.Error,
                Friends = snapshot
            };
            if (executed.Replayed || !executed.Receipt.Ok)
            {
                return SocialDispatch.Empty(response);
            }
            List<SocialSyncTarget> syncs = new List<SocialSyncTarget>();
            syncs.Add(Changed(accountId, snapshot));
            if (executed.Receipt.Flag)
            {
                syncs.Add(Changed(targetId, _snapshots.BuildFriends(targetId)));
            }
            else
            {
                Account sender = _accounts.FindById(accountId);
                syncs.Add(new SocialSyncTarget(
                    targetId,
                    SocialSyncFactory.FriendRequestNew(accountId, sender == null ? string.Empty : sender.DisplayName)));
            }
            return new SocialDispatch(response, syncs);
        }

        public SocialDispatch FriendRequestRespond(long accountId, int fromId, bool accept, ulong requestId)
        {
            long nowSeconds = _clock().ToUnixTimeSeconds();
            SocialExecuteResult executed = _store.Execute(
                accountId,
                requestId,
                (byte)VlbsSocialAction.FriendRequestRespond,
                nowSeconds,
                tx => RespondInTx(tx, accountId, fromId, accept));
            VlbsFriendsSnapshot snapshot = _snapshots.BuildFriends(accountId);
            VlbsSocialResponse response = new VlbsSocialResponse
            {
                Ok = executed.Receipt.Ok,
                Error = executed.Receipt.Error,
                Friends = snapshot
            };
            if (executed.Replayed || !executed.Receipt.Ok)
            {
                return SocialDispatch.Empty(response);
            }
            List<SocialSyncTarget> syncs = new List<SocialSyncTarget>();
            syncs.Add(Changed(accountId, snapshot));
            syncs.Add(Changed(fromId, _snapshots.BuildFriends(fromId)));
            return new SocialDispatch(response, syncs);
        }

        public SocialDispatch FriendRemove(long accountId, int targetId, ulong requestId)
        {
            long nowSeconds = _clock().ToUnixTimeSeconds();
            SocialExecuteResult executed = _store.Execute(
                accountId,
                requestId,
                (byte)VlbsSocialAction.FriendRemove,
                nowSeconds,
                tx => RemoveInTx(tx, accountId, targetId));
            VlbsFriendsSnapshot snapshot = _snapshots.BuildFriends(accountId);
            VlbsSocialResponse response = new VlbsSocialResponse
            {
                Ok = executed.Receipt.Ok,
                Error = executed.Receipt.Error,
                Friends = snapshot
            };
            if (executed.Replayed || !executed.Receipt.Ok || !executed.Receipt.Flag)
            {
                return SocialDispatch.Empty(response);
            }
            List<SocialSyncTarget> syncs = new List<SocialSyncTarget>();
            syncs.Add(Changed(accountId, snapshot));
            syncs.Add(Changed(targetId, _snapshots.BuildFriends(targetId)));
            return new SocialDispatch(response, syncs);
        }

        private static SocialReceipt SendRequestInTx(SocialTx tx, long selfId, long targetId)
        {
            VlbsErrorCode targetError = FriendsRules.ValidateTarget(selfId, targetId);
            if (targetError != VlbsErrorCode.None)
            {
                return SocialReceipt.Fail(targetError);
            }
            if (!tx.AccountExists(targetId))
            {
                return SocialReceipt.Fail(VlbsErrorCode.PlayerNotFound);
            }
            if (tx.AreFriends(selfId, targetId))
            {
                return SocialReceipt.Fail(VlbsErrorCode.AlreadyFriends);
            }
            if (tx.HasRequest(selfId, targetId))
            {
                return SocialReceipt.Fail(VlbsErrorCode.AlreadyRequested);
            }
            if (tx.HasRequest(targetId, selfId))
            {
                VlbsErrorCode limit = FriendsRules.CheckCanAddFriend(
                    tx.CountFriends(selfId), tx.CountFriends(targetId));
                if (limit != VlbsErrorCode.None)
                {
                    return SocialReceipt.Fail(limit);
                }
                tx.DeleteRequestsBetween(selfId, targetId);
                tx.InsertFriend(selfId, targetId);
                tx.BumpSocialRevision(selfId);
                tx.BumpSocialRevision(targetId);
                return SocialReceipt.Success(targetId, flag: true);
            }
            VlbsErrorCode addError = FriendsRules.CheckCanAddFriend(
                tx.CountFriends(selfId), tx.CountFriends(targetId));
            if (addError != VlbsErrorCode.None)
            {
                return SocialReceipt.Fail(addError);
            }
            if (FriendsRules.IsOutgoingLimitReached(tx.CountOutgoing(selfId)))
            {
                return SocialReceipt.Fail(VlbsErrorCode.BadState);
            }
            tx.InsertRequest(selfId, targetId);
            tx.BumpSocialRevision(selfId);
            tx.BumpSocialRevision(targetId);
            return SocialReceipt.Success(targetId);
        }

        private static SocialReceipt RespondInTx(SocialTx tx, long selfId, long fromId, bool accept)
        {
            if (fromId == selfId)
            {
                return SocialReceipt.Fail(VlbsErrorCode.BadState);
            }
            if (fromId <= 0)
            {
                return SocialReceipt.Fail(VlbsErrorCode.RequestNotFound);
            }
            if (!tx.HasRequest(fromId, selfId))
            {
                return SocialReceipt.Fail(VlbsErrorCode.RequestNotFound);
            }
            if (!accept)
            {
                tx.DeleteRequest(fromId, selfId);
                tx.BumpSocialRevision(selfId);
                tx.BumpSocialRevision(fromId);
                return SocialReceipt.Success(fromId);
            }
            if (tx.AreFriends(fromId, selfId))
            {
                return SocialReceipt.Fail(VlbsErrorCode.AlreadyFriends);
            }
            VlbsErrorCode limit = FriendsRules.CheckCanAddFriend(tx.CountFriends(selfId), tx.CountFriends(fromId));
            if (limit != VlbsErrorCode.None)
            {
                return SocialReceipt.Fail(limit);
            }
            tx.DeleteRequestsBetween(fromId, selfId);
            tx.InsertFriend(fromId, selfId);
            tx.BumpSocialRevision(selfId);
            tx.BumpSocialRevision(fromId);
            return SocialReceipt.Success(fromId, flag: true);
        }

        private static SocialReceipt RemoveInTx(SocialTx tx, long selfId, long targetId)
        {
            VlbsErrorCode targetError = FriendsRules.ValidateTarget(selfId, targetId);
            if (targetError != VlbsErrorCode.None)
            {
                return SocialReceipt.Fail(targetError);
            }
            if (!tx.AccountExists(targetId))
            {
                return SocialReceipt.Fail(VlbsErrorCode.PlayerNotFound);
            }
            if (!tx.AreFriends(selfId, targetId))
            {
                return SocialReceipt.Success(targetId);
            }
            tx.DeleteFriend(selfId, targetId);
            tx.BumpSocialRevision(selfId);
            tx.BumpSocialRevision(targetId);
            return SocialReceipt.Success(targetId, flag: true);
        }

        private static SocialSyncTarget Changed(long accountId, VlbsFriendsSnapshot snapshot)
        {
            return new SocialSyncTarget(accountId, SocialSyncFactory.FriendsChanged(accountId, snapshot));
        }
    }
}
