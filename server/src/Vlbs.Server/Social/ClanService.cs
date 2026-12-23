using System;
using System.Collections.Generic;
using Vlbs.Protocol;
using Vlbs.Server.Storage;

namespace Vlbs.Server.Social
{
    public sealed partial class ClanService
    {
        private const int HistoryLimit = 50;

        private readonly ClanStore _store;
        private readonly SocialSnapshots _snapshots;
        private readonly IReadOnlyList<string> _badWords;
        private readonly Func<DateTimeOffset> _clock;

        public ClanService(
            ClanStore store,
            SocialSnapshots snapshots,
            IReadOnlyList<string> badWords,
            Func<DateTimeOffset> clock)
        {
            _store = store ?? throw new ArgumentNullException(nameof(store));
            _snapshots = snapshots ?? throw new ArgumentNullException(nameof(snapshots));
            _badWords = badWords ?? Array.Empty<string>();
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
        }

        public SocialDispatch GetClan(long accountId)
        {
            long nowSeconds = _clock().ToUnixTimeSeconds();
            VlbsClanSnapshot snapshot = _snapshots.BuildClan(accountId, nowSeconds);
            VlbsSocialResponse response = new VlbsSocialResponse
            {
                Ok = true,
                Clan = snapshot,
                ChatHistory = snapshot.InClan
                    ? ToArray(_store.GetHistory(snapshot.ClanId, HistoryLimit, 0))
                    : Array.Empty<VlbsChatMessage>()
            };
            return SocialDispatch.Empty(response);
        }

        private VlbsSocialResponse BuildResponse(long accountId, long nowSeconds, SocialReceipt receipt)
        {
            return new VlbsSocialResponse
            {
                Ok = receipt.Ok,
                Error = receipt.Error,
                Clan = _snapshots.BuildClan(accountId, nowSeconds)
            };
        }

        private void AddClanSyncs(
            List<SocialSyncTarget> syncs,
            HashSet<long> added,
            long clanId,
            long nowSeconds)
        {
            IReadOnlyList<ClanMemberRow> members = _store.GetMembers(clanId);
            for (int i = 0; i < members.Count; i++)
            {
                long memberId = members[i].AccountId;
                AddAccountSync(syncs, added, memberId, _snapshots.BuildClan(memberId, nowSeconds));
            }
        }

        private static void AddAccountSync(
            List<SocialSyncTarget> syncs,
            HashSet<long> added,
            long accountId,
            VlbsClanSnapshot snapshot)
        {
            if (!added.Add(accountId))
            {
                return;
            }
            syncs.Add(new SocialSyncTarget(accountId, SocialSyncFactory.ClanChanged(accountId, snapshot)));
        }

        private static VlbsChatMessage[] ToArray(IReadOnlyList<VlbsChatMessage> messages)
        {
            VlbsChatMessage[] array = new VlbsChatMessage[messages.Count];
            for (int i = 0; i < messages.Count; i++)
            {
                array[i] = messages[i];
            }
            return array;
        }
    }
}
