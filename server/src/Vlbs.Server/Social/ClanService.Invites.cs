using System.Collections.Generic;
using Vlbs.Protocol;
using Vlbs.Server.Storage;

namespace Vlbs.Server.Social
{
    public sealed partial class ClanService
    {
        public SocialDispatch ClanInvite(long accountId, int targetId, ulong requestId)
        {
            long nowSeconds = _clock().ToUnixTimeSeconds();
            SocialExecuteResult executed = _store.Execute(
                accountId,
                requestId,
                (byte)VlbsSocialAction.ClanInvite,
                nowSeconds,
                tx => InviteInTx(tx, accountId, targetId));
            SocialReceipt receipt = executed.Receipt;
            VlbsClanSnapshot snapshot = _snapshots.BuildClan(accountId, nowSeconds);
            VlbsSocialResponse response = BuildResponse(accountId, nowSeconds, receipt);
            if (executed.Replayed || !receipt.Ok)
            {
                return SocialDispatch.Empty(response);
            }
            List<SocialSyncTarget> syncs = new List<SocialSyncTarget>();
            HashSet<long> added = new HashSet<long>();
            AddAccountSync(syncs, added, accountId, snapshot);
            VlbsClanInvite invite = FindInviteToClan(targetId, snapshot.ClanId, nowSeconds);
            if (invite != null && added.Add(targetId))
            {
                syncs.Add(new SocialSyncTarget(targetId, SocialSyncFactory.ClanInviteNew(targetId, invite)));
            }
            return new SocialDispatch(response, syncs);
        }

        public SocialDispatch ClanInviteRespond(long accountId, int clanId, bool accept, ulong requestId)
        {
            long nowSeconds = _clock().ToUnixTimeSeconds();
            SocialExecuteResult executed = _store.Execute(
                accountId,
                requestId,
                (byte)VlbsSocialAction.ClanInviteRespond,
                nowSeconds,
                tx => RespondInviteInTx(tx, accountId, clanId, accept));
            SocialReceipt receipt = executed.Receipt;
            VlbsClanSnapshot snapshot = _snapshots.BuildClan(accountId, nowSeconds);
            VlbsSocialResponse response = BuildResponse(accountId, nowSeconds, receipt);
            if (executed.Replayed || !receipt.Ok)
            {
                return SocialDispatch.Empty(response);
            }
            List<SocialSyncTarget> syncs = new List<SocialSyncTarget>();
            HashSet<long> added = new HashSet<long>();
            if (receipt.Flag)
            {
                AddClanSyncs(syncs, added, receipt.TargetId, nowSeconds);
                return new SocialDispatch(response, syncs);
            }
            AddAccountSync(syncs, added, accountId, snapshot);
            ClanRow clan = _store.GetClanById(receipt.TargetId);
            if (clan != null)
            {
                AddAccountSync(syncs, added, clan.LeaderId, _snapshots.BuildClan(clan.LeaderId, nowSeconds));
            }
            return new SocialDispatch(response, syncs);
        }

        private static SocialReceipt InviteInTx(ClanTx tx, long accountId, int targetId)
        {
            ClanRow clan = tx.GetClanByAccount(accountId);
            if (clan == null || !tx.IsLeader(clan.Id, accountId))
            {
                return SocialReceipt.Fail(VlbsErrorCode.NotClanLeader);
            }
            long target = targetId;
            if (target <= 0 || !tx.AccountExists(target))
            {
                return SocialReceipt.Fail(VlbsErrorCode.PlayerNotFound);
            }
            if (tx.IsInAnyClan(target))
            {
                return SocialReceipt.Fail(VlbsErrorCode.AlreadyInClan);
            }
            if (tx.GetMemberCount(clan.Id) >= ClanRules.MaxMembers)
            {
                return SocialReceipt.Fail(VlbsErrorCode.ClanFull);
            }
            if (tx.CountActiveInvites(clan.Id) >= ClanRules.MaxActiveInvites)
            {
                return SocialReceipt.Fail(VlbsErrorCode.BadState);
            }
            ClanInviteRow existing = tx.GetInvite(clan.Id, target);
            if (existing != null && existing.ExpiresAt > tx.NowSeconds)
            {
                return SocialReceipt.Fail(VlbsErrorCode.BadState);
            }
            long expiresAt = tx.NowSeconds + ClanRules.InviteLifetimeSeconds;
            tx.UpsertInvite(clan.Id, target, accountId, expiresAt);
            tx.BumpSocialRevision(accountId);
            tx.BumpSocialRevision(target);
            return SocialReceipt.Success(target);
        }

        private static SocialReceipt RespondInviteInTx(ClanTx tx, long accountId, int clanIdInt, bool accept)
        {
            long clanId = clanIdInt;
            if (clanId <= 0)
            {
                return SocialReceipt.Fail(VlbsErrorCode.InviteNotFound);
            }
            ClanInviteRow invite = tx.GetInvite(clanId, accountId);
            if (invite == null || invite.ExpiresAt <= tx.NowSeconds)
            {
                return SocialReceipt.Fail(VlbsErrorCode.InviteNotFound);
            }
            if (!accept)
            {
                tx.DeleteInvite(clanId, accountId);
                tx.BumpSocialRevision(accountId);
                ClanRow clan = tx.GetClanById(clanId);
                if (clan != null)
                {
                    tx.BumpSocialRevision(clan.LeaderId);
                }
                return SocialReceipt.Success(clanId);
            }
            if (tx.IsInAnyClan(accountId))
            {
                return SocialReceipt.Fail(VlbsErrorCode.AlreadyInClan);
            }
            if (tx.GetClanById(clanId) == null)
            {
                return SocialReceipt.Fail(VlbsErrorCode.InviteNotFound);
            }
            if (tx.GetMemberCount(clanId) >= ClanRules.MaxMembers)
            {
                return SocialReceipt.Fail(VlbsErrorCode.ClanFull);
            }
            tx.DeleteInvite(clanId, accountId);
            tx.InsertMember(clanId, accountId);
            tx.BumpSocialRevisionForClan(clanId);
            return SocialReceipt.Success(clanId, flag: true);
        }

        private VlbsClanInvite FindInviteToClan(int targetId, int clanId, long nowSeconds)
        {
            if (targetId <= 0 || clanId <= 0)
            {
                return null;
            }
            IReadOnlyList<ClanInviteRow> invites = _store.GetActiveInvitesForAccount(targetId, nowSeconds);
            for (int i = 0; i < invites.Count; i++)
            {
                if (invites[i].ClanId == clanId)
                {
                    return SocialSnapshots.ToInvite(invites[i]);
                }
            }
            return null;
        }
    }
}
