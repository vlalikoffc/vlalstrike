using System;
using System.Collections.Generic;
using Vlbs.Server.Storage;

namespace Vlbs.Server.Social
{
    public sealed class SocialNotifications
    {
        private readonly SocialStore _social;
        private readonly ClanStore _clans;
        private readonly AccountStore _accounts;

        public SocialNotifications(SocialStore social, ClanStore clans, AccountStore accounts)
        {
            _social = social ?? throw new ArgumentNullException(nameof(social));
            _clans = clans ?? throw new ArgumentNullException(nameof(clans));
            _accounts = accounts ?? throw new ArgumentNullException(nameof(accounts));
        }

        public IReadOnlyList<SocialSyncTarget> Online(long accountId)
        {
            Account account = _accounts.FindById(accountId);
            string name = account == null ? string.Empty : account.DisplayName;
            long lastSeenAt = account == null ? 0 : account.LastSeenAt;
            IReadOnlyList<FriendRow> friends = _social.GetFriends(accountId);
            List<SocialSyncTarget> targets = new List<SocialSyncTarget>(friends.Count);
            for (int i = 0; i < friends.Count; i++)
            {
                targets.Add(new SocialSyncTarget(
                    friends[i].AccountId,
                    SocialSyncFactory.FriendPresence(accountId, true, false, lastSeenAt, name)));
            }
            return targets;
        }

        public IReadOnlyList<SocialSyncTarget> Offline(long accountId, DateTimeOffset now)
        {
            _accounts.UpdateLastSeenAt(accountId, now);
            long lastSeenAt = now.ToUnixTimeMilliseconds();
            Account account = _accounts.FindById(accountId);
            string name = account == null ? string.Empty : account.DisplayName;
            IReadOnlyList<FriendRow> friends = _social.GetFriends(accountId);
            List<SocialSyncTarget> targets = new List<SocialSyncTarget>(friends.Count);
            for (int i = 0; i < friends.Count; i++)
            {
                targets.Add(new SocialSyncTarget(
                    friends[i].AccountId,
                    SocialSyncFactory.FriendPresence(accountId, false, false, lastSeenAt, name)));
            }
            return targets;
        }

        public IReadOnlyList<SocialSyncTarget> NameChanged(long accountId)
        {
            Account account = _accounts.FindById(accountId);
            string name = account == null ? string.Empty : account.DisplayName;
            HashSet<long> recipientIds = new HashSet<long>();
            IReadOnlyList<FriendRow> friends = _social.GetFriends(accountId);
            for (int i = 0; i < friends.Count; i++)
            {
                recipientIds.Add(friends[i].AccountId);
            }
            ClanRow clan = _clans.GetClanByAccount(accountId);
            if (clan != null)
            {
                IReadOnlyList<ClanMemberRow> members = _clans.GetMembers(clan.Id);
                for (int i = 0; i < members.Count; i++)
                {
                    recipientIds.Add(members[i].AccountId);
                }
            }
            recipientIds.Remove(accountId);
            List<SocialSyncTarget> targets = new List<SocialSyncTarget>(recipientIds.Count);
            foreach (long recipientId in recipientIds)
            {
                targets.Add(new SocialSyncTarget(
                    recipientId,
                    SocialSyncFactory.PlayerNameChanged(accountId, name)));
            }
            return targets;
        }
    }
}
