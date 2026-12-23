using System;
using System.Text;
using Vlbs.Protocol;
using Vlbs.Server.Chat;
using Xunit;

namespace Vlbs.Tests
{
    public class ChatTests
    {
        private static readonly string[] TestBadWords = { "мат", "матер", "fuck" };

        [Fact]
        public void Normalize_CollapsesSpacesAndControlChars()
        {
            Assert.Equal("a b c d", ChatRules.Normalize("  a\r\n\tb\u0001c   d  "));
            Assert.Equal("привет мир", ChatRules.Normalize("привет\u007fмир"));
            Assert.Equal(string.Empty, ChatRules.Normalize(null));
            Assert.Equal(string.Empty, ChatRules.Normalize(" \r\n\t\u0000 "));
        }

        [Fact]
        public void StripTags_RemovesNguiTagsAndBrackets()
        {
            Assert.Equal("красный", ChatRules.StripTags("[ff0000]красный[/c]"));
            Assert.Equal("жирный", ChatRules.StripTags("[b]жирный[/b]"));
            Assert.Equal("abcde", ChatRules.StripTags("a<b>c[d]e"));
            Assert.Equal("xyz", ChatRules.StripTags("x[b]y[/b]z"));
            Assert.Equal("обычный", ChatRules.StripTags("[-]обычный"));
            Assert.Equal("белый", ChatRules.StripTags("[ffffffff]белый"));
            Assert.Equal("ссылка", ChatRules.StripTags("[url=http://a.b]ссылка[/url]"));
            ChatValidation empty = ChatRules.ValidateGlobal("[b][/b] <>", TestBadWords);
            Assert.False(empty.Ok);
            Assert.Equal(VlbsErrorCode.InvalidText, empty.Error);
        }

        [Fact]
        public void Censor_MasksCaseInsensitive_SameLength_LongestFirst()
        {
            Assert.Equal(
                "***** и ***, ****!",
                ChatRules.Censor("Матер и мат, FUCK!", TestBadWords));
            Assert.Equal(
                "***** и ***",
                ChatRules.Censor("Матер и мат", new[] { "мат", "матер", "МАТ", " мат " }));
            Assert.Equal("без слов", ChatRules.Censor("без слов", null));
            Assert.Equal("без слов", ChatRules.Censor("без слов", new string[0]));
        }

        [Fact]
        public void ValidateGlobal_LimitsSymbolsAndBytes()
        {
            Assert.True(ChatRules.ValidateGlobal(new string('a', 100), TestBadWords).Ok);
            Assert.Equal(VlbsErrorCode.MessageTooLong,
                ChatRules.ValidateGlobal(new string('a', 101), TestBadWords).Error);
            Assert.True(ChatRules.ValidateGlobal(new string('я', 100), TestBadWords).Ok);
            Assert.True(ChatRules.ValidateGlobal(new string('€', 100), TestBadWords).Ok);
            Assert.True(ChatRules.ValidateGlobal(RepeatEmoji("😀", 50), TestBadWords).Ok);
            Assert.Equal(VlbsErrorCode.MessageTooLong,
                ChatRules.ValidateGlobal(RepeatEmoji("😀", 100), TestBadWords).Error);
            Assert.Equal(VlbsErrorCode.InvalidText,
                ChatRules.ValidateGlobal(" \r\n\t ", TestBadWords).Error);
        }

        [Fact]
        public void ValidateClan_Allows200SymbolsAnd512Bytes()
        {
            ChatValidation ascii = ChatRules.ValidateClan(new string('a', 200), TestBadWords);
            Assert.True(ascii.Ok);
            Assert.Equal(VlbsErrorCode.MessageTooLong,
                ChatRules.ValidateClan(new string('a', 201), TestBadWords).Error);
            Assert.True(ChatRules.ValidateClan(new string('я', 200), TestBadWords).Ok);
            Assert.True(ChatRules.ValidateClan(new string('€', 170), TestBadWords).Ok);
            Assert.Equal(VlbsErrorCode.MessageTooLong,
                ChatRules.ValidateClan(new string('€', 171), TestBadWords).Error);
            ChatValidation cleaned = ChatRules.ValidateClan(
                "  [b]Привет[/b]\r\n МАТ  ", TestBadWords);
            Assert.True(cleaned.Ok);
            Assert.Equal("Привет ***", cleaned.Clean);
        }

        [Fact]
        public void ChatServiceSend_PersistsAuthorFromDb_AndServerTime()
        {
            using SocialTestContext context = new SocialTestContext(badWords: TestBadWords);
            long author = context.Register("author", "Алиса");
            long other = context.Register("other", "Борис");

            VlbsChatResult first = context.SendChat(author, 11, "привет [b]мир[/b]");
            Assert.True(first.Ok);
            Assert.Equal(11UL, first.RequestId);
            Assert.Equal(VlbsErrorCode.None, first.ErrorCode);
            Assert.True(first.Message.Id > 0);
            Assert.Equal((int)author, first.Message.AccountId);
            Assert.Equal("Алиса", first.Message.Name);
            Assert.Equal("привет мир", first.Message.Text);
            Assert.Equal(context.Clock.Now().ToUnixTimeMilliseconds(), first.Message.SentAt);
            Assert.Equal(author, StorageTestSupport.Scalar(
                context.Database.Path, "SELECT account_id FROM chat_messages WHERE id = $id",
                command => command.Parameters.AddWithValue("$id", first.Message.Id)));
            Assert.Equal("Алиса", ReadText(context, "display_name", first.Message.Id));

            StorageTestSupport.Execute(
                context.Database.Path,
                "UPDATE accounts SET display_name = 'НовоеИмя' WHERE id = $id",
                command => command.Parameters.AddWithValue("$id", author));
            VlbsChatResult second = context.SendChat(other, 52, "ответ");
            Assert.True(second.Ok);
            Assert.Equal("Борис", second.Message.Name);
            VlbsChatResult renamed = context.SendChat(author, 12, "после смены");
            Assert.True(renamed.Ok);
            Assert.Equal("НовоеИмя", renamed.Message.Name);

            VlbsChatMessage[] history = context.ChatService.History(10).Messages;
            Assert.Equal(3, history.Length);
            Assert.Equal("Алиса", history[0].Name);
            Assert.Equal("Борис", history[1].Name);
            Assert.Equal("НовоеИмя", history[2].Name);
        }

        [Fact]
        public void ChatServiceSend_InvalidTextOrAccount_DoesNotInsert()
        {
            using SocialTestContext context = new SocialTestContext(badWords: TestBadWords);
            long author = context.Register("author", "Алиса");

            VlbsChatResult empty = context.SendChat(author, 21, " \r\n\t ");
            Assert.False(empty.Ok);
            Assert.Equal(VlbsErrorCode.InvalidText, empty.ErrorCode);
            Assert.Equal(21UL, empty.RequestId);
            VlbsChatResult tooLong = context.SendChat(author, 22, new string('a', 101));
            Assert.False(tooLong.Ok);
            Assert.Equal(VlbsErrorCode.MessageTooLong, tooLong.ErrorCode);
            VlbsChatResult unknown = context.SendChat(99999, 23, "текст");
            Assert.False(unknown.Ok);
            Assert.Equal(VlbsErrorCode.NotAuthenticated, unknown.ErrorCode);
            Assert.Equal(0, StorageTestSupport.Scalar(
                context.Database.Path, "SELECT COUNT(*) FROM chat_messages"));

            VlbsChatResult anonymous = context.ChatHandler.Send(0, 24, "текст");
            Assert.False(anonymous.Ok);
            Assert.Equal(VlbsErrorCode.NotAuthenticated, anonymous.ErrorCode);
            Assert.Equal(24UL, anonymous.RequestId);
        }

        [Fact]
        public void ChatServiceRateLimit_FivePerTenSeconds_IsolatedPerAccount()
        {
            using SocialTestContext context = new SocialTestContext(badWords: TestBadWords);
            long first = context.Register("first", "Первый");
            long second = context.Register("second", "Второй");

            for (ulong id = 1; id <= 5; id++)
            {
                VlbsChatResult result = context.SendChat(first, id, "msg " + id);
                Assert.True(result.Ok, "сообщение " + id + " должно пройти");
            }
            VlbsChatResult blocked = context.SendChat(first, 6, "шестое");
            Assert.False(blocked.Ok);
            Assert.Equal(VlbsErrorCode.RateLimited, blocked.ErrorCode);
            Assert.Equal(6UL, blocked.RequestId);
            Assert.True(context.SendChat(second, 7, "другой аккаунт").Ok);

            context.Clock.Advance(TimeSpan.FromSeconds(9));
            Assert.Equal(VlbsErrorCode.RateLimited, context.SendChat(first, 8, "ещё рано").ErrorCode);
            context.Clock.Advance(TimeSpan.FromSeconds(1));
            Assert.True(context.SendChat(first, 9, "после окна").Ok);
            Assert.Equal(6, StorageTestSupport.Scalar(
                context.Database.Path,
                "SELECT COUNT(*) FROM chat_messages WHERE account_id = $id",
                command => command.Parameters.AddWithValue("$id", first)));
        }

        [Fact]
        public void ChatHistory_ReturnsLast100Chronological_AndClampsLimit()
        {
            using SocialTestContext context = new SocialTestContext(badWords: TestBadWords);
            long author = context.Register("author", "Алиса");
            long baseSeconds = context.Clock.Now().ToUnixTimeSeconds();
            for (int i = 1; i <= 150; i++)
            {
                context.ChatStore.Insert(author, "Алиса", "m" + i.ToString("000"), baseSeconds + i);
            }

            VlbsChatMessage[] last100 = context.ChatService.History(100).Messages;
            Assert.Equal(100, last100.Length);
            Assert.Equal("m051", last100[0].Text);
            Assert.Equal("m150", last100[99].Text);
            for (int i = 1; i < last100.Length; i++)
            {
                Assert.True(last100[i].Id > last100[i - 1].Id);
                Assert.Equal((baseSeconds + 51 + i) * 1000, last100[i].SentAt);
            }
            Assert.Equal(100, context.ChatService.History(0).Messages.Length);
            Assert.Equal(100, context.ChatService.History(101).Messages.Length);
            Assert.Equal(100, context.ChatService.History(-5).Messages.Length);
            Assert.Equal("m150", context.ChatService.History(100).Messages[99].Text);
            VlbsChatMessage[] last5 = context.ChatService.History(5).Messages;
            Assert.Equal(5, last5.Length);
            Assert.Equal("m146", last5[0].Text);
            Assert.Equal("m150", last5[4].Text);
            Assert.Empty(context.ChatStore.LoadRecent(0));

            using SocialTestContext empty = new SocialTestContext(badWords: TestBadWords);
            Assert.Empty(empty.ChatService.History(10).Messages);
        }

        [Fact]
        public void ChatStore_PurgeOlderThanSevenDays_KeepsFreshAndBoundary()
        {
            using SocialTestContext context = new SocialTestContext(badWords: TestBadWords);
            long author = context.Register("author", "Алиса");
            long now = context.Clock.Now().ToUnixTimeSeconds();
            long cutoff = now - 7 * 24 * 60 * 60;
            context.ChatStore.Insert(author, "Алиса", "старое", cutoff - 1);
            context.ChatStore.Insert(author, "Алиса", "граница", cutoff);
            context.ChatStore.Insert(author, "Алиса", "свежее", cutoff + 1);

            int deleted = context.ChatStore.PurgeOlderThan(cutoff);
            Assert.Equal(1, deleted);
            VlbsChatMessage[] remaining = context.ChatService.History(10).Messages;
            Assert.Equal(2, remaining.Length);
            Assert.Equal("граница", remaining[0].Text);
            Assert.Equal("свежее", remaining[1].Text);
            Assert.Equal(0, context.ChatStore.PurgeOlderThan(cutoff));
        }

        [Fact]
        public void ChatServiceRestart_PreservesHistory()
        {
            using SocialTestContext context = new SocialTestContext(badWords: TestBadWords);
            long author = context.Register("author", "Алиса");
            VlbsChatResult sent = context.SendChat(author, 31, "до рестарта");
            Assert.True(sent.Ok);

            context.Restart();
            VlbsChatMessage[] history = context.ChatService.History(10).Messages;
            Assert.Single(history);
            Assert.Equal("до рестарта", history[0].Text);
            Assert.Equal((int)author, history[0].AccountId);
            VlbsChatResult after = context.SendChat(author, 32, "после рестарта");
            Assert.True(after.Ok);
            Assert.True(after.Message.Id > sent.Message.Id);
            Assert.Equal(2, context.ChatService.History(10).Messages.Length);
        }

        private static string ReadText(SocialTestContext context, string column, long id)
        {
            using Microsoft.Data.Sqlite.SqliteConnection connection =
                StorageTestSupport.Open(context.Database.Path);
            using Microsoft.Data.Sqlite.SqliteCommand command = connection.CreateCommand();
            command.CommandText = "SELECT " + column + " FROM chat_messages WHERE id = $id";
            command.Parameters.AddWithValue("$id", id);
            return Convert.ToString(command.ExecuteScalar());
        }

        private static string RepeatEmoji(string symbol, int count)
        {
            StringBuilder builder = new StringBuilder(symbol.Length * count);
            for (int i = 0; i < count; i++)
            {
                builder.Append(symbol);
            }
            return builder.ToString();
        }
    }
}
