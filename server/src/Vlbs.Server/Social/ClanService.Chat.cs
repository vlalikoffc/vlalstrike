using System.Collections.Generic;
using Vlbs.Protocol;
using Vlbs.Server.Chat;
using Vlbs.Server.Storage;

namespace Vlbs.Server.Social
{
    public sealed partial class ClanService
    {
        public SocialDispatch ClanChatSend(long accountId, string rawText, ulong clientMessageId, ulong requestId)
        {
            long nowSeconds = _clock().ToUnixTimeSeconds();
            ClanMessageRow sentMessage = null;
            List<long> memberIds = null;
            long sentClanId = 0;
            SocialExecuteResult executed = _store.Execute(
                accountId,
                requestId,
                (byte)VlbsSocialAction.ClanChatSend,
                nowSeconds,
                tx =>
                {
                    ClanRow clan = tx.GetClanByAccount(accountId);
                    if (clan == null)
                    {
                        return SocialReceipt.Fail(VlbsErrorCode.NotInClan);
                    }
                    ChatValidation validation = ChatRules.ValidateClan(rawText, _badWords);
                    if (!validation.Ok)
                    {
                        return SocialReceipt.Fail(validation.Error);
                    }
                    long effectiveClientId = clientMessageId != 0
                        ? unchecked((long)clientMessageId)
                        : unchecked((long)requestId);
                    ClanMessageInsert inserted = tx.InsertMessage(
                        clan.Id, accountId, effectiveClientId, validation.Clean);
                    sentMessage = inserted.Row;
                    sentClanId = clan.Id;
                    if (inserted.Created)
                    {
                        memberIds = tx.GetMemberIds(clan.Id);
                    }
                    return SocialReceipt.Success(clan.Id, inserted.Row.Id, inserted.Created);
                });
            SocialReceipt receipt = executed.Receipt;
            VlbsSocialResponse response = new VlbsSocialResponse
            {
                Ok = receipt.Ok,
                Error = receipt.Error
            };
            if (receipt.Ok)
            {
                ClanMessageRow row = sentMessage ?? _store.GetMessageById(receipt.MessageId);
                response.Message = row == null ? null : ClanStore.ToChatMessage(row);
            }
            if (executed.Replayed || !receipt.Ok || !receipt.Flag || sentMessage == null)
            {
                return SocialDispatch.Empty(response);
            }
            VlbsChatMessage chat = ClanStore.ToChatMessage(sentMessage);
            List<SocialSyncTarget> syncs = new List<SocialSyncTarget>();
            if (memberIds != null)
            {
                for (int i = 0; i < memberIds.Count; i++)
                {
                    syncs.Add(new SocialSyncTarget(
                        memberIds[i],
                        SocialSyncFactory.ClanChatMessage(sentClanId, chat)));
                }
            }
            return new SocialDispatch(response, syncs);
        }

        public SocialDispatch ClanChatHistory(long accountId, long cursor)
        {
            ClanRow clan = _store.GetClanByAccount(accountId);
            if (clan == null)
            {
                return SocialDispatch.Empty(new VlbsSocialResponse
                {
                    Ok = false,
                    Error = VlbsErrorCode.NotInClan
                });
            }
            long beforeId = cursor > 0 ? cursor : 0;
            VlbsSocialResponse response = new VlbsSocialResponse
            {
                Ok = true,
                ChatHistory = ToArray(_store.GetHistory(clan.Id, HistoryLimit, beforeId))
            };
            return SocialDispatch.Empty(response);
        }
    }
}
