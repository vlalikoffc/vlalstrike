using System;
using System.Collections.Generic;
using Vlbs.Protocol;
using Vlbs.Server.Storage;
using Xunit;

namespace Vlbs.Tests
{
    public class ChatIntegrationTests
    {
        [Fact]
        public void ChatSend_OverUdp_ResultAndPushToOthers_AuthorFromSession()
        {
            using TestServer server = TestServer.Start(withChat: true);
            using TestClient alice = MenuIntegrationSupport.Connect(server.Port);
            using TestClient bob = MenuIntegrationSupport.Connect(server.Port);
            long aliceId = MenuIntegrationSupport.Register(alice, "alice", "Алиса").Profile.AccountId;
            long bobId = MenuIntegrationSupport.Register(bob, "bob", "Борис").Profile.AccountId;

            VlbsChatResult sent = SocialUdp.SendChat(alice, 10, " привет [b]мир[/b] ");
            Assert.True(sent.Ok);
            Assert.Equal(10UL, sent.RequestId);
            Assert.Equal(VlbsErrorCode.None, sent.ErrorCode);
            VlbsChatMessage message = sent.Message;
            Assert.True(message.Id > 0);
            Assert.Equal((int)aliceId, message.AccountId);
            Assert.Equal("Алиса", message.Name);
            Assert.Equal("привет мир", message.Text);
            Assert.Equal(server.Clock.Now().ToUnixTimeMilliseconds(), message.SentAt);
            VlbsChatPush push = bob.Expect(VlbsPacketType.ChatPush).As<VlbsChatPush>();
            Assert.Equal(message.Id, push.Message.Id);
            Assert.Equal("Алиса", push.Message.Name);
            Assert.Equal("привет мир", push.Message.Text);
            Assert.Equal(message.SentAt, push.Message.SentAt);
            SocialUdp.Ping(alice);

            VlbsChatResult reply = SocialUdp.SendChat(bob, 20, "ответ");
            Assert.True(reply.Ok);
            Assert.Equal((int)bobId, reply.Message.AccountId);
            Assert.Equal("Борис", reply.Message.Name);
            VlbsChatPush reverse = alice.Expect(VlbsPacketType.ChatPush).As<VlbsChatPush>();
            Assert.Equal("ответ", reverse.Message.Text);
            Assert.Equal("Борис", reverse.Message.Name);
            SocialUdp.Ping(bob);

            VlbsChatHistoryResult history = SocialUdp.History(alice, 10);
            Assert.Equal(2, history.Messages.Length);
            Assert.Equal("Алиса", history.Messages[0].Name);
            Assert.Equal("Борис", history.Messages[1].Name);
            Assert.Equal(aliceId, StorageTestSupport.Scalar(
                server.Database.Path, "SELECT account_id FROM chat_messages WHERE id = $id",
                command => command.Parameters.AddWithValue("$id", message.Id)));
        }

        [Fact]
        public void ChatPush_ReachesSecondPeerOfSameAccount_ButNotSenderPeer()
        {
            using TestServer server = TestServer.Start(withChat: true);
            using TestClient first = MenuIntegrationSupport.Connect(server.Port);
            using TestClient second = MenuIntegrationSupport.Connect(server.Port);
            using TestClient other = MenuIntegrationSupport.Connect(server.Port);
            MenuIntegrationSupport.Register(first, "alice", "Алиса");
            Assert.True(MenuIntegrationSupport.Login(second, "alice").Ok);
            MenuIntegrationSupport.Register(other, "bob", "Борис");

            VlbsChatResult fromFirst = SocialUdp.SendChat(first, 30, "первое");
            Assert.True(fromFirst.Ok);
            VlbsChatPush secondPush = second.Expect(VlbsPacketType.ChatPush).As<VlbsChatPush>();
            Assert.Equal(fromFirst.Message.Id, secondPush.Message.Id);
            VlbsChatPush otherPush = other.Expect(VlbsPacketType.ChatPush).As<VlbsChatPush>();
            Assert.Equal(fromFirst.Message.Id, otherPush.Message.Id);
            SocialUdp.Ping(first);

            VlbsChatResult fromSecond = SocialUdp.SendChat(second, 31, "второе");
            Assert.True(fromSecond.Ok);
            VlbsChatPush firstPush = first.Expect(VlbsPacketType.ChatPush).As<VlbsChatPush>();
            Assert.Equal(fromSecond.Message.Id, firstPush.Message.Id);
            Assert.Equal("второе", firstPush.Message.Text);
            VlbsChatPush otherSecond = other.Expect(VlbsPacketType.ChatPush).As<VlbsChatPush>();
            Assert.Equal(fromSecond.Message.Id, otherSecond.Message.Id);
            SocialUdp.Ping(second);
        }

        [Fact]
        public void ChatSend_OverUdp_ValidationCensorTagsAndUnicode()
        {
            using TestServer server = TestServer.Start(withChat: true);
            using TestClient alice = MenuIntegrationSupport.Connect(server.Port);
            using TestClient bob = MenuIntegrationSupport.Connect(server.Port);
            MenuIntegrationSupport.Register(alice, "alice", "Алиса");
            MenuIntegrationSupport.Register(bob, "bob", "Борис");
            string word = FindBadWord();

            server.Clock.Advance(TimeSpan.FromSeconds(10));
            VlbsChatResult censored = SocialUdp.SendChat(alice, 40, "до " + word.ToLowerInvariant() + " после");
            Assert.True(censored.Ok);
            Assert.Equal("до " + new string('*', word.Length) + " после", censored.Message.Text);
            Assert.Equal(censored.Message.Id,
                bob.Expect(VlbsPacketType.ChatPush).As<VlbsChatPush>().Message.Id);

            server.Clock.Advance(TimeSpan.FromSeconds(10));
            VlbsChatResult empty = SocialUdp.SendChat(alice, 41, " \r\n\t ");
            Assert.False(empty.Ok);
            Assert.Equal(VlbsErrorCode.InvalidText, empty.ErrorCode);
            SocialUdp.Ping(bob);

            server.Clock.Advance(TimeSpan.FromSeconds(10));
            VlbsChatResult tagged = SocialUdp.SendChat(
                alice, 42, "[ff0000]красный[/c] [b]жирный[/b] <тег>");
            Assert.True(tagged.Ok);
            Assert.Equal("красный жирный тег", tagged.Message.Text);
            Assert.Equal(tagged.Message.Id,
                bob.Expect(VlbsPacketType.ChatPush).As<VlbsChatPush>().Message.Id);

            server.Clock.Advance(TimeSpan.FromSeconds(10));
            VlbsChatResult tooLong = SocialUdp.SendChat(alice, 43, new string('a', 101));
            Assert.False(tooLong.Ok);
            Assert.Equal(VlbsErrorCode.MessageTooLong, tooLong.ErrorCode);
            VlbsChatResult tooManyEmoji = SocialUdp.SendChat(alice, 44, RepeatEmoji("😀", 100));
            Assert.False(tooManyEmoji.Ok);
            Assert.Equal(VlbsErrorCode.MessageTooLong, tooManyEmoji.ErrorCode);
            SocialUdp.Ping(bob);

            server.Clock.Advance(TimeSpan.FromSeconds(10));
            VlbsChatResult boundary = SocialUdp.SendChat(alice, 45, new string('a', 100));
            Assert.True(boundary.Ok);
            Assert.Equal(100, boundary.Message.Text.Length);
            Assert.Equal(boundary.Message.Id,
                bob.Expect(VlbsPacketType.ChatPush).As<VlbsChatPush>().Message.Id);
        }

        [Fact]
        public void ChatRateLimit_OverUdp_Blocks6th_AndIsSeparateFromOtherSystems()
        {
            using TestServer server = TestServer.Start(withMenu: true, withSocial: true, withChat: true);
            using TestClient alice = MenuIntegrationSupport.Connect(server.Port);
            using TestClient bob = MenuIntegrationSupport.Connect(server.Port);
            MenuIntegrationSupport.Register(alice, "alice", "Алиса");
            MenuIntegrationSupport.Register(bob, "bob", "Борис");

            for (ulong id = 1; id <= 5; id++)
            {
                VlbsChatResult result = SocialUdp.SendChat(alice, id, "msg " + id);
                Assert.True(result.Ok, "сообщение " + id + " должно пройти");
            }
            SocialUdp.DrainToPong(bob);
            VlbsChatResult blocked = SocialUdp.SendChat(alice, 6, "шестое");
            Assert.False(blocked.Ok);
            Assert.Equal(VlbsErrorCode.RateLimited, blocked.ErrorCode);
            Assert.Equal(6UL, blocked.RequestId);
            SocialUdp.Ping(bob);

            Assert.True(SocialUdp.SendChat(bob, 7, "другой аккаунт").Ok);
            Assert.Equal("другой аккаунт",
                alice.Expect(VlbsPacketType.ChatPush).As<VlbsChatPush>().Message.Text);

            alice.Send(VlbsPacketType.MenuRequest, MenuIntegrationSupport.Request(
                VlbsMenuAction.RefreshProfile, 8), alice.SessionId);
            Assert.True(alice.Expect(VlbsPacketType.MenuResponse).As<VlbsMenuResponse>().Ok);
            Assert.True(SocialUdp.Social(alice, VlbsSocialAction.GetFriends, 9).Ok);
            VlbsSocialResponse clanChat = SocialUdp.Social(
                alice, VlbsSocialAction.ClanChatSend, 10, text: "не в клане", clientMessageId: 99);
            Assert.False(clanChat.Ok);
            Assert.Equal(VlbsErrorCode.NotInClan, clanChat.Error);

            server.Clock.Advance(TimeSpan.FromSeconds(10));
            Assert.True(SocialUdp.SendChat(alice, 11, "после окна").Ok);
            Assert.Equal("после окна",
                bob.Expect(VlbsPacketType.ChatPush).As<VlbsChatPush>().Message.Text);
        }

        [Fact]
        public void ChatHistory_OverUdp_Last100Clamped_AndNoAuthRejected()
        {
            using TestServer server = TestServer.Start(withChat: true);
            using (TestClient anonymous = MenuIntegrationSupport.Connect(server.Port))
            {
                VlbsChatResult denied = SocialUdp.SendChat(anonymous, 77, "без авторизации");
                Assert.False(denied.Ok);
                Assert.Equal(VlbsErrorCode.NotAuthenticated, denied.ErrorCode);
                Assert.Equal(77UL, denied.RequestId);
                anonymous.Send(VlbsPacketType.ChatHistory, new VlbsChatHistory { Limit = 10 }, anonymous.SessionId);
                VlbsError error = anonymous.Expect(VlbsPacketType.Error).As<VlbsError>();
                Assert.Equal(VlbsErrorCode.NotAuthenticated, error.Code);
                SocialUdp.Ping(anonymous);
            }
            Assert.Equal(0, StorageTestSupport.Scalar(
                server.Database.Path, "SELECT COUNT(*) FROM chat_messages"));

            using TestClient alice = MenuIntegrationSupport.Connect(server.Port);
            long aliceId = MenuIntegrationSupport.Register(alice, "alice", "Алиса").Profile.AccountId;
            ChatStore store = new ChatStore(server.Database.Path);
            long baseSeconds = server.Clock.Now().ToUnixTimeSeconds();
            for (int i = 1; i <= 150; i++)
            {
                store.Insert(aliceId, "Алиса", "m" + i.ToString("000"), baseSeconds + i);
            }

            VlbsChatHistoryResult last100 = SocialUdp.History(alice, 100);
            Assert.Equal(100, last100.Messages.Length);
            Assert.Equal("m051", last100.Messages[0].Text);
            Assert.Equal("m150", last100.Messages[99].Text);
            Assert.Equal((baseSeconds + 51) * 1000, last100.Messages[0].SentAt);
            for (int i = 1; i < last100.Messages.Length; i++)
            {
                Assert.True(last100.Messages[i].Id > last100.Messages[i - 1].Id);
            }
            Assert.Equal(100, SocialUdp.History(alice, 0).Messages.Length);
            Assert.Equal(100, SocialUdp.History(alice, 101).Messages.Length);
            VlbsChatHistoryResult last5 = SocialUdp.History(alice, 5);
            Assert.Equal(5, last5.Messages.Length);
            Assert.Equal("m146", last5.Messages[0].Text);
            Assert.Equal("m150", last5.Messages[4].Text);
        }

        [Fact]
        public void Restart_PreservesChatHistory_OverUdp()
        {
            using TempDatabase database = new TempDatabase();
            long accountId;
            long messageId;
            using (TestServer server = TestServer.Start(withChat: true, database: database))
            using (TestClient alice = MenuIntegrationSupport.Connect(server.Port))
            {
                accountId = MenuIntegrationSupport.Register(alice, "alice", "Алиса").Profile.AccountId;
                VlbsChatResult sent = SocialUdp.SendChat(alice, 50, "до рестарта");
                Assert.True(sent.Ok);
                messageId = sent.Message.Id;
            }

            using (TestServer server = TestServer.Start(withChat: true, database: database))
            using (TestClient alice = MenuIntegrationSupport.Connect(server.Port))
            {
                VlbsAuthResult login = MenuIntegrationSupport.Login(alice, "alice");
                Assert.True(login.Ok);
                Assert.Equal(accountId, login.Profile.AccountId);
                VlbsChatHistoryResult history = SocialUdp.History(alice, 10);
                Assert.Single(history.Messages);
                Assert.Equal(messageId, history.Messages[0].Id);
                Assert.Equal("до рестарта", history.Messages[0].Text);
                Assert.Equal("Алиса", history.Messages[0].Name);
                VlbsChatResult after = SocialUdp.SendChat(alice, 51, "после рестарта");
                Assert.True(after.Ok);
                Assert.True(after.Message.Id > messageId);
                Assert.Equal(2, SocialUdp.History(alice, 10).Messages.Length);
            }
        }

        private static string FindBadWord()
        {
            IReadOnlyList<string> words = MenuTestSupport.LoadBadWords();
            for (int i = 0; i < words.Count; i++)
            {
                string word = words[i].Trim();
                if (word.Length < 3)
                {
                    continue;
                }
                bool lettersOnly = true;
                for (int k = 0; k < word.Length; k++)
                {
                    if (!char.IsLetter(word[k]))
                    {
                        lettersOnly = false;
                        break;
                    }
                }
                if (lettersOnly)
                {
                    return word;
                }
            }
            throw new InvalidOperationException("В badwords.txt не найдено слово из букв");
        }

        private static string RepeatEmoji(string symbol, int count)
        {
            System.Text.StringBuilder builder = new System.Text.StringBuilder(symbol.Length * count);
            for (int i = 0; i < count; i++)
            {
                builder.Append(symbol);
            }
            return builder.ToString();
        }
    }
}
