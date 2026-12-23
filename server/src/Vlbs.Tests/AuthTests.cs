using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Vlbs.Protocol;
using Vlbs.Server.Auth;
using Vlbs.Server.Security;
using Vlbs.Server.Storage;
using Xunit;

namespace Vlbs.Tests
{
    public class AuthTests
    {
        private const string Login = "player_1";
        private const string Password = "secret1";

        [Fact]
        public void Register_CreatesAccountAndSession()
        {
            using TempDatabase database = new TempDatabase();
            ManualClock clock = new ManualClock();
            AuthService auth = CreateAuth(database, clock);

            AuthOutcome outcome = auth.Register(Login, Password, "  Игрок  ");

            Assert.True(outcome.Ok);
            Assert.Equal(VlbsErrorCode.None, outcome.Error);
            Assert.Equal(64, outcome.Token.Length);
            Assert.True(outcome.Token.All(c => Uri.IsHexDigit(c)));
            Assert.True(outcome.Profile.AccountId > 0);
            Assert.Equal(Login, outcome.Profile.Login);
            Assert.Equal("Игрок", outcome.Profile.DisplayName);
            Assert.Equal(1, outcome.Profile.Level);
            Assert.Equal(999999, outcome.Profile.Money);
            Assert.Equal(999999, outcome.Profile.Gold);
        }

        [Fact]
        public void Register_DefaultDisplayNameFallsBackToLogin()
        {
            using TempDatabase database = new TempDatabase();
            AuthService auth = CreateAuth(database, new ManualClock());

            Assert.Equal(Login, auth.Register(Login, Password, "").Profile.DisplayName);
            Assert.Equal("second", auth.Register("second", Password, "   ").Profile.DisplayName);
            Assert.Equal("third", auth.Register("third", Password, null).Profile.DisplayName);
        }

        [Theory]
        [InlineData("ab")]
        [InlineData("abcdefghijklmnopq")]
        [InlineData("bad login")]
        [InlineData("bad!login")]
        [InlineData("лог")]
        public void Register_RejectsInvalidLogin(string login)
        {
            using TempDatabase database = new TempDatabase();
            AuthOutcome outcome = CreateAuth(database, new ManualClock()).Register(login, Password, "");
            Assert.False(outcome.Ok);
            Assert.Equal(VlbsErrorCode.InvalidLogin, outcome.Error);
        }

        [Fact]
        public void Register_RejectsInvalidDisplayName()
        {
            using TempDatabase database = new TempDatabase();
            AuthService auth = CreateAuth(database, new ManualClock());
            Assert.Equal(VlbsErrorCode.InvalidLogin, auth.Register(Login, Password, new string('a', 33)).Error);
            Assert.Equal(VlbsErrorCode.InvalidLogin, auth.Register(Login, Password, "bad\nname").Error);
        }

        [Theory]
        [InlineData("12345")]
        [InlineData("")]
        [InlineData("bad\npass")]
        public void Register_RejectsWeakPassword(string password)
        {
            using TempDatabase database = new TempDatabase();
            AuthOutcome outcome = CreateAuth(database, new ManualClock()).Register(Login, password, "");
            Assert.False(outcome.Ok);
            Assert.Equal(VlbsErrorCode.WeakPassword, outcome.Error);
        }

        [Fact]
        public void Register_AcceptsBoundaryLengths()
        {
            using TempDatabase database = new TempDatabase();
            AuthService auth = CreateAuth(database, new ManualClock());
            Assert.True(auth.Register("abc", "123456", "").Ok);
            Assert.True(auth.Register("abcdefghijklmnop", new string('x', 64), "").Ok);
        }

        [Fact]
        public void Register_DuplicateLoginCaseInsensitiveIsRejected()
        {
            using TempDatabase database = new TempDatabase();
            AuthService auth = CreateAuth(database, new ManualClock());
            Assert.True(auth.Register("Player_One", Password, "").Ok);

            AuthOutcome duplicate = auth.Register("player_one", Password, "");
            Assert.False(duplicate.Ok);
            Assert.Equal(VlbsErrorCode.LoginTaken, duplicate.Error);
        }

        [Fact]
        public void Login_WorksCaseInsensitiveAndRejectsWrongCredentials()
        {
            using TempDatabase database = new TempDatabase();
            AuthService auth = CreateAuth(database, new ManualClock());
            auth.Register("Player_One", Password, "Nick");

            AuthOutcome ok = auth.Login("PLAYER_ONE", Password);
            Assert.True(ok.Ok);
            Assert.Equal("Player_One", ok.Profile.Login);
            Assert.Equal("Nick", ok.Profile.DisplayName);
            Assert.NotEqual(auth.Login("player_one", Password).Token, ok.Token);

            Assert.Equal(VlbsErrorCode.BadCredentials, auth.Login("player_one", "wrong12").Error);
            Assert.Equal(VlbsErrorCode.BadCredentials, auth.Login("unknown", Password).Error);
            Assert.Equal(VlbsErrorCode.BadCredentials, auth.Login("", Password).Error);
            Assert.Equal(VlbsErrorCode.BadCredentials, auth.Login("player_one", "123").Error);
        }

        [Fact]
        public void Resume_ReturnsSameProfileUntilExpiry()
        {
            using TempDatabase database = new TempDatabase();
            ManualClock clock = new ManualClock();
            AuthService auth = CreateAuth(database, clock);
            AuthOutcome registered = auth.Register(Login, Password, "Nick");

            clock.Advance(TimeSpan.FromDays(29));
            AuthOutcome resumed = auth.Resume(registered.Token);
            Assert.True(resumed.Ok);
            Assert.Equal(registered.Profile.AccountId, resumed.Profile.AccountId);
            Assert.Equal("Nick", resumed.Profile.DisplayName);
            Assert.Equal(registered.Token, resumed.Token);

            clock.Advance(TimeSpan.FromDays(1) + TimeSpan.FromSeconds(1));
            AuthOutcome expired = auth.Resume(registered.Token);
            Assert.False(expired.Ok);
            Assert.Equal(VlbsErrorCode.SessionExpired, expired.Error);
        }

        [Theory]
        [InlineData("")]
        [InlineData("not-a-token")]
        [InlineData("0000000000000000000000000000000000000000000000000000000000000000")]
        public void Resume_RejectsBadTokens(string token)
        {
            using TempDatabase database = new TempDatabase();
            AuthService auth = CreateAuth(database, new ManualClock());
            auth.Register(Login, Password, "");
            AuthOutcome outcome = auth.Resume(token);
            Assert.False(outcome.Ok);
            Assert.Equal(VlbsErrorCode.SessionExpired, outcome.Error);
        }

        [Fact]
        public void AccountsAndSessionsSurviveRestart()
        {
            using TempDatabase database = new TempDatabase();
            ManualClock clock = new ManualClock();
            AuthService first = CreateAuth(database, clock);
            AuthOutcome registered = first.Register(Login, Password, "Nick");

            AuthService second = CreateAuth(database, clock);
            AuthOutcome login = second.Login(Login, Password);
            Assert.True(login.Ok);
            Assert.Equal(registered.Profile.AccountId, login.Profile.AccountId);

            AuthOutcome resume = second.Resume(registered.Token);
            Assert.True(resume.Ok);
            Assert.Equal(registered.Profile.AccountId, resume.Profile.AccountId);
        }

        [Fact]
        public void Database_DoesNotStorePlaintextPasswordOrToken()
        {
            using TempDatabase database = new TempDatabase();
            AuthService auth = CreateAuth(database, new ManualClock());
            string password = "VerySecretPass123";
            AuthOutcome registered = auth.Register(Login, password, "");
            Assert.True(registered.Ok);

            byte[] passwordBytes = System.Text.Encoding.UTF8.GetBytes(password);
            byte[] tokenBytes = System.Text.Encoding.UTF8.GetBytes(registered.Token);
            foreach (string file in Directory.GetFiles(System.IO.Path.GetDirectoryName(database.Path), System.IO.Path.GetFileName(database.Path) + "*"))
            {
                byte[] content = File.ReadAllBytes(file);
                Assert.Equal(-1, IndexOf(content, passwordBytes));
                Assert.Equal(-1, IndexOf(content, tokenBytes));
            }
        }

        [Fact]
        public void Register_150Accounts_AllCanLogin()
        {
            using TempDatabase database = new TempDatabase();
            AuthService auth = CreateAuth(database, new ManualClock(), 1000);
            for (int i = 0; i < 150; i++)
            {
                Assert.True(auth.Register("user" + i, "password" + i, "Nick " + i).Ok);
            }
            for (int i = 0; i < 150; i++)
            {
                AuthOutcome outcome = auth.Login("user" + i, "password" + i);
                Assert.True(outcome.Ok);
                Assert.Equal("Nick " + i, outcome.Profile.DisplayName);
            }
        }

        [Fact]
        public async Task ConcurrentRegister_SameLogin_OnlyOneWins()
        {
            using TempDatabase database = new TempDatabase();
            AuthService auth = CreateAuth(database, new ManualClock(), 1000);
            Task<AuthOutcome>[] tasks = Enumerable.Range(0, 8)
                .Select(_ => Task.Run(() => auth.Register("racer", Password, "")))
                .ToArray();
            AuthOutcome[] outcomes = await Task.WhenAll(tasks);

            Assert.Equal(1, outcomes.Count(o => o.Ok));
            Assert.Equal(7, outcomes.Count(o => !o.Ok && o.Error == VlbsErrorCode.LoginTaken));
        }

        [Fact]
        public void ExpiredSessions_AreDeleted()
        {
            using TempDatabase database = new TempDatabase();
            ManualClock clock = new ManualClock();
            AuthService auth = CreateAuth(database, clock);
            AuthOutcome registered = auth.Register(Login, Password, "");
            clock.Advance(TimeSpan.FromDays(31));

            AccountStore store = new AccountStore(database.Path);
            store.DeleteExpiredSessions(clock.Now());
            Assert.Null(store.FindSessionAccount(TokenGenerator.HashToken(registered.Token), clock.Now()));
        }

        private static AuthService CreateAuth(TempDatabase database, ManualClock clock, int iterations = 2000)
        {
            AccountStore store = new AccountStore(database.Path);
            store.Initialize();
            return new AuthService(store, new PasswordHasher(iterations), clock.Now);
        }

        private static int IndexOf(byte[] haystack, byte[] needle)
        {
            for (int i = 0; i <= haystack.Length - needle.Length; i++)
            {
                bool match = true;
                for (int j = 0; j < needle.Length; j++)
                {
                    if (haystack[i + j] != needle[j])
                    {
                        match = false;
                        break;
                    }
                }
                if (match)
                {
                    return i;
                }
            }
            return -1;
        }
    }
}
