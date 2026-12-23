using System;
using System.Collections.Generic;
using Vlbs.Protocol;
using Vlbs.Server.Net;
using Vlbs.Server.Storage;

namespace Vlbs.Server.Social
{
    public sealed class SocialSnapshots
    {
        private readonly SocialStore _social;
        private readonly ClanStore _clans;
        private readonly SessionRegistry _registry;

        public SocialSnapshots(SocialStore social, ClanStore clans, SessionRegistry registry)
        {
            _social = social ?? throw new ArgumentNullException(nameof(social));
            _clans = clans ?? throw new ArgumentNullException(nameof(clans));
            _registry = registry ?? throw new ArgumentNullException(nameof(registry));
        }

        public bool IsOnline(long accountId)
        {
            return _registry.IsOnline(accountId);
        }

        public VlbsFriendsSnapshot BuildFriends(long accountId)
        {
            IReadOnlyList<FriendRow> friends = _social.GetFriends(accountId);
            IReadOnlyList<FriendRequestRow> incoming = _social.GetIncoming(accountId);
            IReadOnlyList<FriendRequestRow> outgoing = _social.GetOutgoing(accountId);
            VlbsFriendEntry[] friendEntries = new VlbsFriendEntry[friends.Count];
            for (int i = 0; i < friends.Count; i++)
            {
                FriendRow row = friends[i];
                friendEntries[i] = new VlbsFriendEntry
                {
                    AccountId = checked((int)row.AccountId),
                    Name = row.Name ?? string.Empty,
                    Level = row.Level,
                    Online = _registry.IsOnline(row.AccountId),
                    Playing = false,
                    LastSeenAt = row.LastSeenAt
                };
            }
            return new VlbsFriendsSnapshot
            {
                Friends = friendEntries,
                Incoming = BuildRequests(incoming),
                Outgoing = BuildRequests(outgoing),
                Revision = unchecked((ulong)_social.GetSocialRevision(accountId))
            };
        }

        public VlbsClanSnapshot BuildClan(long accountId, long nowSeconds)
        {
            ClanRow clan = _clans.GetClanByAccount(accountId);
            long revision = _clans.GetSocialRevision(accountId);
            if (clan == null)
            {
                IReadOnlyList<ClanInviteRow> incoming = _clans.GetActiveInvitesForAccount(accountId, nowSeconds);
                VlbsClanInvite[] invites = new VlbsClanInvite[incoming.Count];
                for (int i = 0; i < incoming.Count; i++)
                {
                    invites[i] = ToInvite(incoming[i]);
                }
                return new VlbsClanSnapshot
                {
                    InClan = false,
                    Invites = invites,
                    Revision = unchecked((ulong)revision)
                };
            }
            IReadOnlyList<ClanMemberRow> memberRows = _clans.GetMembers(clan.Id);
            VlbsClanMember[] members = new VlbsClanMember[memberRows.Count];
            for (int i = 0; i < memberRows.Count; i++)
            {
                ClanMemberRow row = memberRows[i];
                members[i] = new VlbsClanMember
                {
                    AccountId = checked((int)row.AccountId),
                    Name = row.Name ?? string.Empty,
                    Level = row.Level,
                    Online = _registry.IsOnline(row.AccountId),
                    LastSeenAt = row.LastSeenAt
                };
            }
            VlbsClanInvite[] clanInvites = Array.Empty<VlbsClanInvite>();
            if (clan.LeaderId == accountId)
            {
                IReadOnlyList<ClanInviteRow> outgoing = _clans.GetActiveInvitesForClan(clan.Id, nowSeconds);
                clanInvites = new VlbsClanInvite[outgoing.Count];
                for (int i = 0; i < outgoing.Count; i++)
                {
                    clanInvites[i] = ToInvite(outgoing[i]);
                }
            }
            return new VlbsClanSnapshot
            {
                InClan = true,
                ClanId = checked((int)clan.Id),
                Tag = clan.Tag ?? string.Empty,
                Name = clan.Name ?? string.Empty,
                LeaderId = checked((int)clan.LeaderId),
                Members = members,
                Invites = clanInvites,
                Revision = unchecked((ulong)revision)
            };
        }

        public static VlbsClanInvite ToInvite(ClanInviteRow row)
        {
            return new VlbsClanInvite
            {
                ClanId = checked((int)row.ClanId),
                Tag = row.Tag ?? string.Empty,
                Name = row.Name ?? string.Empty,
                InvitedBy = checked((int)row.InvitedBy),
                InviterName = row.InviterName ?? string.Empty,
                ExpiresAt = unchecked(row.ExpiresAt * 1000)
            };
        }

        private static VlbsFriendRequestEntry[] BuildRequests(IReadOnlyList<FriendRequestRow> rows)
        {
            VlbsFriendRequestEntry[] entries = new VlbsFriendRequestEntry[rows.Count];
            for (int i = 0; i < rows.Count; i++)
            {
                FriendRequestRow row = rows[i];
                entries[i] = new VlbsFriendRequestEntry
                {
                    AccountId = checked((int)row.AccountId),
                    Name = row.Name ?? string.Empty,
                    CreatedAt = unchecked(row.CreatedAt * 1000)
                };
            }
            return entries;
        }
    }
}
