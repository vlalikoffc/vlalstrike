using System;
using System.Collections.Generic;
using Vlbs.Protocol;
using Vlbs.Server.Net;
using Vlbs.Server.Social;
using Xunit;

namespace Vlbs.Tests
{
    public class ClanChatTests
    {
        [Fact]
        public void ClanChat_NonMember_GetsNotInClan_ForSendAndHistory()
        {
            using SocialTestContext context = new SocialTestContext(badWords: new[] { "мат" });
            long leader = context.Register("leader");
            long outsider = context.Register("outsider");
            long clanId = ClanMembershipTests.CreateClan(context, leader, "CHT", "Chat Clan");

            SocialDispatch invalidSend = context.ClansService.ClanChatSend(outsider, "   ", 1, 10);
            Assert.False(invalidSend.Response.Ok);
            Assert.Equal(VlbsErrorCode.NotInClan, invalidSend.Response.Error);
            Assert.Empty(invalidSend.Syncs);
            SocialDispatch send = context.ClansService.ClanChatSend(outsider, "привет", 2, 11);
            Assert.Equal(VlbsErrorCode.NotInClan, send.Response.Error);
            SocialDispatch history = context.ClansService.ClanChatHistory(outsider, 0);
            Assert.Equal(VlbsErrorCode.NotInClan, history.Response.Error);
            Assert.True(context.ClansService.GetClan(leader).Response.Clan.InClan);
            Assert.Equal(0, StorageTestSupport.Scalar(
                context.Database.Path, "SELECT COUNT(*) FROM clan_messages WHERE clan_id = $id",
                command => command.Parameters.AddWithValue("$id", clanId)));
        }

        [Fact]
        public void ClanChat_Send_NormalizesCensorsAndPushesAllMembers()
        {
            using SocialTestContext context = new SocialTestContext(badWords: new[] { "мат" });
            long leader = context.Register("leader", "Лидер");
            long member = context.Register("member", "Участник");
            long clanId = ClanMembershipTests.CreateClan(context, leader, "MSG", "Message Clan");
            ClanMembershipTests.AddMember(context, leader, member, clanId, 20);

            SocialDispatch dispatch = context.ClansService.ClanChatSend(
                leader, "  [b]Привет[/b]\r\n\tмат  <злой>  ", 77, 30);
            Assert.True(dispatch.Response.Ok);
            VlbsChatMessage message = dispatch.Response.Message;
            Assert.NotNull(message);
            Assert.True(message.Id > 0);
            Assert.Equal((int)leader, message.AccountId);
            Assert.Equal("Лидер", message.Name);
            Assert.Equal("Привет *** злой", message.Text);
            Assert.Equal(context.Clock.Now().ToUnixTimeMilliseconds(), message.SentAt);
            Assert.Equal(2, dispatch.Syncs.Count);
            foreach (long recipient in new[] { leader, member })
            {
                VlbsSocialSync sync = null;
                foreach (SocialSyncTarget target in dispatch.Syncs)
                {
                    if (target.AccountId == recipient)
                    {
                        sync = target.Sync;
                    }
                }
                Assert.NotNull(sync);
                Assert.Equal((byte)VlbsSocialEvent.ClanChatMessage, sync.Event);
                Assert.Equal((int)clanId, sync.AccountId);
                Assert.Equal(message.Id, sync.Chat.Id);
                Assert.Equal(message.Text, sync.Chat.Text);
                Assert.Equal("Лидер", sync.Chat.Name);
            }

            StorageTestSupport.Execute(
                context.Database.Path,
                "UPDATE accounts SET display_name = 'НовоеИмя' WHERE id = $id",
                command => command.Parameters.AddWithValue("$id", leader));
            VlbsSocialResponse second = context.ClansService.ClanChatSend(
                leader, "второе", 78, 31).Response;
            Assert.True(second.Ok);
            Assert.Equal("НовоеИмя", second.Message.Name);
            Assert.Equal(2, StorageTestSupport.Scalar(
                context.Database.Path, "SELECT COUNT(*) FROM clan_messages"));
        }

        [Fact]
        public void ClanChat_Validation_LimitsAndErrors()
        {
            using SocialTestContext context = new SocialTestContext(badWords: new[] { "мат" });
            long leader = context.Register("leader");
            ClanMembershipTests.CreateClan(context, leader, "VAL", "Validate Clan");
            string[] invalidTexts = { "", "   ", "\r\n\t", "\u0001\u0002", "[b][/b]", "<>" };
            ulong requestId = 100;
            ulong clientId = 1;
            foreach (string raw in invalidTexts)
            {
                SocialDispatch result = context.ClansService.ClanChatSend(
                    leader, raw, clientId++, requestId++);
                Assert.False(result.Response.Ok, "текст должен быть отклонён: " + raw);
                Assert.Equal(VlbsErrorCode.InvalidText, result.Response.Error);
                Assert.Empty(result.Syncs);
            }
            Assert.Equal(0, StorageTestSupport.Scalar(
                context.Database.Path, "SELECT COUNT(*) FROM clan_messages"));

            string tooLong = new string('a', 201);
            Assert.Equal(VlbsErrorCode.MessageTooLong, context.ClansService.ClanChatSend(
                leader, tooLong, clientId++, requestId++).Response.Error);
            Assert.True(context.ClansService.ClanChatSend(
                leader, new string('a', 200), clientId++, requestId++).Response.Ok);
            Assert.True(context.ClansService.ClanChatSend(
                leader, new string('я', 200), clientId++, requestId++).Response.Ok);
            Assert.Equal(VlbsErrorCode.MessageTooLong, context.ClansService.ClanChatSend(
                leader, new string('€', 171), clientId++, requestId++).Response.Error);
            Assert.True(context.ClansService.ClanChatSend(
                leader, new string('€', 170), clientId++, requestId++).Response.Ok);

            VlbsChatMessage cleaned = context.ClansService.ClanChatSend(
                leader, "a\r\nb\tc [ff0000]red[/c] [b]bold[/b] <x> МАТ", clientId++, requestId++)
                .Response.Message;
            Assert.Equal("a b c red bold x ***", cleaned.Text);
        }

        [Fact]
        public void ClanChat_DedupByClientMessageId_AndReplayByRequestId()
        {
            using SocialTestContext context = new SocialTestContext(badWords: new[] { "мат" });
            long leader = context.Register("leader");
            ClanMembershipTests.CreateClan(context, leader, "DED", "Dedup Clan");

            SocialDispatch first = context.ClansService.ClanChatSend(leader, "первое", 500, 10);
            Assert.True(first.Response.Ok);
            Assert.NotEmpty(first.Syncs);
            long messageId = first.Response.Message.Id;

            SocialDispatch duplicate = context.ClansService.ClanChatSend(leader, "второе", 500, 11);
            Assert.True(duplicate.Response.Ok);
            Assert.Equal(messageId, duplicate.Response.Message.Id);
            Assert.Equal("первое", duplicate.Response.Message.Text);
            Assert.Empty(duplicate.Syncs);

            SocialDispatch replay = context.ClansService.ClanChatSend(leader, "первое", 500, 10);
            Assert.True(replay.Response.Ok);
            Assert.Equal(messageId, replay.Response.Message.Id);
            Assert.Empty(replay.Syncs);
            Assert.Equal(1, StorageTestSupport.Scalar(
                context.Database.Path, "SELECT COUNT(*) FROM clan_messages"));

            SocialDispatch fallback = context.ClansService.ClanChatSend(leader, "третье", 0, 12);
            Assert.True(fallback.Response.Ok);
            Assert.True(fallback.Response.Message.Id != messageId);
            SocialDispatch fallbackNext = context.ClansService.ClanChatSend(leader, "четвёртое", 0, 13);
            Assert.True(fallbackNext.Response.Message.Id != fallback.Response.Message.Id);
            Assert.Equal(3, StorageTestSupport.Scalar(
                context.Database.Path, "SELECT COUNT(*) FROM clan_messages"));
        }

        [Fact]
        public void ClanChat_History_ReturnsLast50Chronological_WithCursor()
        {
            using SocialTestContext context = new SocialTestContext();
            long leader = context.Register("leader");
            ClanMembershipTests.CreateClan(context, leader, "HIS", "History Clan");
            List<long> ids = new List<long>();
            for (int i = 1; i <= 55; i++)
            {
                VlbsSocialResponse sent = context.ClansService.ClanChatSend(
                    leader, "m" + i.ToString("00"), (ulong)i, (ulong)(100 + i)).Response;
                Assert.True(sent.Ok);
                ids.Add(sent.Message.Id);
            }

            SocialDispatch history = context.ClansService.ClanChatHistory(leader, 0);
            Assert.True(history.Response.Ok);
            VlbsChatMessage[] messages = history.Response.ChatHistory;
            Assert.Equal(50, messages.Length);
            Assert.Equal("m06", messages[0].Text);
            Assert.Equal("m55", messages[49].Text);
            for (int i = 1; i < messages.Length; i++)
            {
                Assert.True(messages[i].Id > messages[i - 1].Id);
            }

            VlbsChatMessage[] older = context.ClansService
                .ClanChatHistory(leader, messages[0].Id).Response.ChatHistory;
            Assert.Equal(5, older.Length);
            Assert.Equal("m01", older[0].Text);
            Assert.Equal("m05", older[4].Text);
            Assert.Empty(context.ClansService.ClanChatHistory(leader, ids[0]).Response.ChatHistory);

            VlbsSocialResponse clan = context.Social(leader, VlbsSocialAction.GetClan, 500);
            Assert.Equal(50, clan.ChatHistory.Length);
            Assert.Equal("m06", clan.ChatHistory[0].Text);
            Assert.Equal("m55", clan.ChatHistory[49].Text);
        }

        [Fact]
        public void ClanChatRateLimiter_BurstPerSecondAndPerMinute_AreIndependentPerKey()
        {
            ClanChatRateLimiter limiter = new ClanChatRateLimiter();
            DateTimeOffset start = new DateTimeOffset(2026, 12, 22, 12, 0, 0, TimeSpan.Zero);
            Assert.True(limiter.Allow("clanchat:1", start));
            Assert.True(limiter.Allow("clanchat:1", start));
            Assert.True(limiter.Allow("clanchat:1", start));
            Assert.False(limiter.Allow("clanchat:1", start));
            Assert.True(limiter.Allow("clanchat:2", start));
            Assert.False(limiter.Allow("clanchat:1", start.AddMilliseconds(500)));
            Assert.True(limiter.Allow("clanchat:1", start.AddSeconds(1)));

            int allowedInMinute = 4;
            for (int second = 2; second <= 17; second++)
            {
                Assert.True(limiter.Allow("clanchat:1", start.AddSeconds(second)));
                allowedInMinute++;
            }
            Assert.Equal(20, allowedInMinute);
            Assert.False(limiter.Allow("clanchat:1", start.AddSeconds(18)));
            Assert.False(limiter.Allow("clanchat:1", start.AddSeconds(59)));
            Assert.True(limiter.Allow("clanchat:1", start.AddSeconds(60)));
        }

        [Fact]
        public void Handler_ClanChat_UsesSeparateLimiterFromSocial()
        {
            using SocialTestContext context = new SocialTestContext();
            long leader = context.Register("leader");
            long member = context.Register("member");
            long clanId = ClanMembershipTests.CreateClan(context, leader, "SEP", "Separate Clan");
            ClanMembershipTests.AddMember(context, leader, member, clanId, 10);
            SocialRequestHandler handler = context.CreateHandler(2);

            Assert.True(handler.Handle(leader, SocialUdp.Request(VlbsSocialAction.GetClan, 20)).Response.Ok);
            Assert.True(handler.Handle(leader, SocialUdp.Request(VlbsSocialAction.GetClan, 21)).Response.Ok);
            VlbsSocialResponse limited = handler.Handle(
                leader, SocialUdp.Request(VlbsSocialAction.GetClan, 22)).Response;
            Assert.False(limited.Ok);
            Assert.Equal(VlbsErrorCode.RateLimited, limited.Error);

            for (int i = 0; i < 3; i++)
            {
                VlbsSocialResponse sent = handler.Handle(leader, SocialUdp.Request(
                    VlbsSocialAction.ClanChatSend, (ulong)(30 + i),
                    text: "msg" + i, clientMessageId: (ulong)(100 + i))).Response;
                Assert.True(sent.Ok, "клановый чат " + i + " не должен упираться в social-лимит");
            }
            VlbsSocialResponse clanLimited = handler.Handle(leader, SocialUdp.Request(
                VlbsSocialAction.ClanChatSend, 40, text: "msg4", clientMessageId: 104)).Response;
            Assert.False(clanLimited.Ok);
            Assert.Equal(VlbsErrorCode.RateLimited, clanLimited.Error);

            VlbsSocialResponse other = handler.Handle(
                member, SocialUdp.Request(VlbsSocialAction.GetClan, 41)).Response;
            Assert.True(other.Ok);
            context.Clock.Advance(TimeSpan.FromSeconds(10));
            Assert.True(handler.Handle(leader, SocialUdp.Request(VlbsSocialAction.GetClan, 42)).Response.Ok);
        }

        [Fact]
        public void ClanChat_KickedMember_CannotReadOrWrite()
        {
            using SocialTestContext context = new SocialTestContext();
            long leader = context.Register("leader");
            long member = context.Register("member");
            long clanId = ClanMembershipTests.CreateClan(context, leader, "KIC", "Kick Chat");
            ClanMembershipTests.AddMember(context, leader, member, clanId, 10);
            Assert.True(context.ClansService.ClanChatSend(member, "до кика", 1, 20).Response.Ok);

            Assert.True(context.Social(leader, VlbsSocialAction.ClanKick, 21, targetId: (int)member).Ok);
            Assert.Equal(VlbsErrorCode.NotInClan, context.ClansService
                .ClanChatSend(member, "после кика", 2, 22).Response.Error);
            Assert.Equal(VlbsErrorCode.NotInClan, context.ClansService
                .ClanChatHistory(member, 0).Response.Error);
            VlbsChatMessage[] history = context.ClansService
                .ClanChatHistory(leader, 0).Response.ChatHistory;
            Assert.Single(history);
            Assert.Equal("до кика", history[0].Text);
        }
    }
}
