using System.Collections.Generic;
using Vlbs.Protocol;
using Vlbs.Server.Storage;

namespace Vlbs.Server.Social
{
    public sealed partial class ClanService
    {
        public SocialDispatch ClanCreate(long accountId, string rawTag, string rawName, ulong requestId)
        {
            long nowSeconds = _clock().ToUnixTimeSeconds();
            SocialExecuteResult executed = _store.Execute(
                accountId,
                requestId,
                (byte)VlbsSocialAction.ClanCreate,
                nowSeconds,
                tx => CreateInTx(tx, accountId, rawTag, rawName));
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
            return new SocialDispatch(response, syncs);
        }

        private static SocialReceipt CreateInTx(ClanTx tx, long accountId, string rawTag, string rawName)
        {
            VlbsErrorCode tagError = ClanRules.ValidateTag(rawTag, out string tag);
            if (tagError != VlbsErrorCode.None)
            {
                return SocialReceipt.Fail(tagError);
            }
            VlbsErrorCode nameError = ClanRules.ValidateName(rawName, out string name);
            if (nameError != VlbsErrorCode.None)
            {
                return SocialReceipt.Fail(nameError);
            }
            if (tx.IsInAnyClan(accountId))
            {
                return SocialReceipt.Fail(VlbsErrorCode.AlreadyInClan);
            }
            if (tx.IsTagTaken(tag))
            {
                return SocialReceipt.Fail(VlbsErrorCode.ClanTagTaken);
            }
            if (tx.GetGold(accountId) < ClanRules.CreationCostGold
                || !tx.DeductGold(accountId, ClanRules.CreationCostGold))
            {
                return SocialReceipt.Fail(VlbsErrorCode.InsufficientFunds);
            }
            long clanId = tx.InsertClan(tag, name, accountId);
            tx.InsertMember(clanId, accountId);
            tx.BumpRevisionAndSocial(accountId);
            return SocialReceipt.Success(clanId);
        }
    }
}
