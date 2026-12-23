using System.Collections.Generic;
using Vlbs.Protocol;
using Vlbs.Server.Storage;

namespace Vlbs.Server.Social
{
    public sealed partial class ClanService
    {
        public SocialDispatch ClanKick(long accountId, int targetId, ulong requestId)
        {
            long nowSeconds = _clock().ToUnixTimeSeconds();
            SocialExecuteResult executed = _store.Execute(
                accountId,
                requestId,
                (byte)VlbsSocialAction.ClanKick,
                nowSeconds,
                tx => KickInTx(tx, accountId, targetId));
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
            ClanRow clan = _store.GetClanByAccount(accountId);
            if (clan != null)
            {
                AddClanSyncs(syncs, added, clan.Id, nowSeconds);
            }
            AddAccountSync(syncs, added, targetId, _snapshots.BuildClan(targetId, nowSeconds));
            return new SocialDispatch(response, syncs);
        }

        public SocialDispatch ClanLeave(long accountId, ulong requestId)
        {
            long nowSeconds = _clock().ToUnixTimeSeconds();
            SocialExecuteResult executed = _store.Execute(
                accountId,
                requestId,
                (byte)VlbsSocialAction.ClanLeave,
                nowSeconds,
                tx => LeaveInTx(tx, accountId));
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
            AddClanSyncs(syncs, added, receipt.TargetId, nowSeconds);
            return new SocialDispatch(response, syncs);
        }

        public SocialDispatch ClanDelete(long accountId, ulong requestId)
        {
            long nowSeconds = _clock().ToUnixTimeSeconds();
            List<long> formerMembers = new List<long>();
            SocialExecuteResult executed = _store.Execute(
                accountId,
                requestId,
                (byte)VlbsSocialAction.ClanDelete,
                nowSeconds,
                tx => DeleteInTx(tx, accountId, formerMembers));
            SocialReceipt receipt = executed.Receipt;
            VlbsSocialResponse response = BuildResponse(accountId, nowSeconds, receipt);
            if (executed.Replayed || !receipt.Ok)
            {
                return SocialDispatch.Empty(response);
            }
            List<SocialSyncTarget> syncs = new List<SocialSyncTarget>();
            HashSet<long> added = new HashSet<long>();
            for (int i = 0; i < formerMembers.Count; i++)
            {
                long formerId = formerMembers[i];
                if (!added.Add(formerId))
                {
                    continue;
                }
                syncs.Add(new SocialSyncTarget(
                    formerId,
                    SocialSyncFactory.ClanChanged(formerId, _snapshots.BuildClan(formerId, nowSeconds))));
            }
            return new SocialDispatch(response, syncs);
        }

        public SocialDispatch ClanTransferLeadership(long accountId, int targetId, ulong requestId)
        {
            long nowSeconds = _clock().ToUnixTimeSeconds();
            SocialExecuteResult executed = _store.Execute(
                accountId,
                requestId,
                (byte)VlbsSocialAction.ClanTransferLeadership,
                nowSeconds,
                tx => TransferInTx(tx, accountId, targetId));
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
            ClanRow clan = _store.GetClanByAccount(accountId);
            if (clan != null)
            {
                AddClanSyncs(syncs, added, clan.Id, nowSeconds);
            }
            return new SocialDispatch(response, syncs);
        }

        private static SocialReceipt KickInTx(ClanTx tx, long accountId, int targetId)
        {
            ClanRow clan = tx.GetClanByAccount(accountId);
            if (clan == null || !tx.IsLeader(clan.Id, accountId))
            {
                return SocialReceipt.Fail(VlbsErrorCode.NotClanLeader);
            }
            long target = targetId;
            if (target == accountId)
            {
                return SocialReceipt.Fail(VlbsErrorCode.BadState);
            }
            if (target <= 0 || !tx.AccountExists(target))
            {
                return SocialReceipt.Fail(VlbsErrorCode.PlayerNotFound);
            }
            if (!tx.IsMember(clan.Id, target))
            {
                return SocialReceipt.Fail(VlbsErrorCode.NotInClan);
            }
            tx.DeleteMember(clan.Id, target);
            tx.BumpSocialRevisionForClan(clan.Id);
            tx.BumpSocialRevision(target);
            return SocialReceipt.Success(target, flag: true);
        }

        private static SocialReceipt LeaveInTx(ClanTx tx, long accountId)
        {
            ClanRow clan = tx.GetClanByAccount(accountId);
            if (clan == null)
            {
                return SocialReceipt.Fail(VlbsErrorCode.NotInClan);
            }
            if (tx.IsLeader(clan.Id, accountId))
            {
                return SocialReceipt.Fail(VlbsErrorCode.LeaderCannotLeave);
            }
            tx.DeleteMember(clan.Id, accountId);
            tx.BumpSocialRevisionForClan(clan.Id);
            tx.BumpSocialRevision(accountId);
            return SocialReceipt.Success(clan.Id, flag: true);
        }

        private static SocialReceipt DeleteInTx(ClanTx tx, long accountId, List<long> formerMembers)
        {
            ClanRow clan = tx.GetClanByAccount(accountId);
            if (clan == null || !tx.IsLeader(clan.Id, accountId))
            {
                return SocialReceipt.Fail(VlbsErrorCode.NotClanLeader);
            }
            List<long> memberIds = tx.GetMemberIds(clan.Id);
            tx.DeleteClan(clan.Id);
            for (int i = 0; i < memberIds.Count; i++)
            {
                tx.BumpSocialRevision(memberIds[i]);
            }
            formerMembers.AddRange(memberIds);
            return SocialReceipt.Success(clan.Id, flag: true);
        }

        private static SocialReceipt TransferInTx(ClanTx tx, long accountId, int targetId)
        {
            ClanRow clan = tx.GetClanByAccount(accountId);
            if (clan == null || !tx.IsLeader(clan.Id, accountId))
            {
                return SocialReceipt.Fail(VlbsErrorCode.NotClanLeader);
            }
            long target = targetId;
            if (target == accountId)
            {
                return SocialReceipt.Fail(VlbsErrorCode.BadState);
            }
            if (target <= 0 || !tx.AccountExists(target))
            {
                return SocialReceipt.Fail(VlbsErrorCode.PlayerNotFound);
            }
            if (!tx.IsMember(clan.Id, target))
            {
                return SocialReceipt.Fail(VlbsErrorCode.NotInClan);
            }
            tx.SetLeader(clan.Id, target);
            tx.BumpSocialRevisionForClan(clan.Id);
            tx.BumpRevision(accountId);
            tx.BumpRevision(target);
            return SocialReceipt.Success(target, flag: true);
        }
    }
}
