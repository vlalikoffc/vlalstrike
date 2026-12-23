using System;
using System.Collections.Generic;
using System.Threading;
using Vlbs.Protocol;

namespace Vlbs.Server.Social
{
    public sealed class SocialSyncTarget
    {
        public long AccountId { get; }
        public VlbsSocialSync Sync { get; }

        public SocialSyncTarget(long accountId, VlbsSocialSync sync)
        {
            AccountId = accountId;
            Sync = sync ?? throw new ArgumentNullException(nameof(sync));
        }
    }

    public sealed class SocialDispatch
    {
        public VlbsSocialResponse Response { get; }
        public IReadOnlyList<SocialSyncTarget> Syncs { get; }

        public SocialDispatch(VlbsSocialResponse response, IReadOnlyList<SocialSyncTarget> syncs)
        {
            Response = response ?? throw new ArgumentNullException(nameof(response));
            Syncs = syncs ?? Array.Empty<SocialSyncTarget>();
        }

        public static SocialDispatch Empty(VlbsSocialResponse response)
        {
            return new SocialDispatch(response, Array.Empty<SocialSyncTarget>());
        }
    }

    internal static class SocialSyncFactory
    {
        private static long _nextSyncId;

        public static VlbsSocialSync FriendsChanged(long recipientAccountId, VlbsFriendsSnapshot friends)
        {
            return new VlbsSocialSync
            {
                SyncId = NextSyncId(),
                Event = (byte)VlbsSocialEvent.FriendsChanged,
                AccountId = checked((int)recipientAccountId),
                Friends = friends
            };
        }

        public static VlbsSocialSync FriendRequestNew(long fromAccountId, string fromName)
        {
            return new VlbsSocialSync
            {
                SyncId = NextSyncId(),
                Event = (byte)VlbsSocialEvent.FriendRequestNew,
                AccountId = checked((int)fromAccountId),
                Name = fromName ?? string.Empty
            };
        }

        public static VlbsSocialSync FriendPresence(
            long accountId,
            bool online,
            bool playing,
            long lastSeenAt,
            string name)
        {
            return new VlbsSocialSync
            {
                SyncId = NextSyncId(),
                Event = (byte)VlbsSocialEvent.FriendPresence,
                AccountId = checked((int)accountId),
                Online = online,
                Playing = playing,
                LastSeenAt = lastSeenAt,
                Name = name ?? string.Empty
            };
        }

        public static VlbsSocialSync PlayerNameChanged(long accountId, string name)
        {
            return new VlbsSocialSync
            {
                SyncId = NextSyncId(),
                Event = (byte)VlbsSocialEvent.PlayerNameChanged,
                AccountId = checked((int)accountId),
                Name = name ?? string.Empty
            };
        }

        public static VlbsSocialSync ClanChanged(long recipientAccountId, VlbsClanSnapshot clan)
        {
            return new VlbsSocialSync
            {
                SyncId = NextSyncId(),
                Event = (byte)VlbsSocialEvent.ClanChanged,
                AccountId = checked((int)recipientAccountId),
                Clan = clan
            };
        }

        public static VlbsSocialSync ClanInviteNew(long inviteeAccountId, VlbsClanInvite invite)
        {
            return new VlbsSocialSync
            {
                SyncId = NextSyncId(),
                Event = (byte)VlbsSocialEvent.ClanInviteNew,
                AccountId = checked((int)inviteeAccountId),
                Invite = invite
            };
        }

        public static VlbsSocialSync ClanChatMessage(long clanId, VlbsChatMessage chat)
        {
            return new VlbsSocialSync
            {
                SyncId = NextSyncId(),
                Event = (byte)VlbsSocialEvent.ClanChatMessage,
                AccountId = checked((int)clanId),
                Chat = chat
            };
        }

        private static ulong NextSyncId()
        {
            return unchecked((ulong)Interlocked.Increment(ref _nextSyncId));
        }
    }
}
