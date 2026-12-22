using System;
using Vlbs.Protocol;
using Vlbs.Server.Security;
using Vlbs.Server.Storage;

namespace Vlbs.Server.Auth
{
    public sealed class AuthService
    {
        private readonly AccountStore _store;
        private readonly PasswordHasher _hasher;
        private readonly Func<DateTimeOffset> _clock;

        public AuthService(AccountStore store, PasswordHasher hasher, Func<DateTimeOffset> clock)
        {
            _store = store;
            _hasher = hasher;
            _clock = clock;
        }

        public AuthOutcome Register(string login, string password, string displayName)
        {
            if (!CredentialsValidator.IsValidLogin(login))
            {
                return AuthOutcome.Fail(VlbsErrorCode.InvalidLogin);
            }
            if (!CredentialsValidator.IsValidPassword(password))
            {
                return AuthOutcome.Fail(VlbsErrorCode.WeakPassword);
            }
            string name = ResolveDisplayName(displayName, login);
            if (!CredentialsValidator.IsValidDisplayName(name))
            {
                return AuthOutcome.Fail(VlbsErrorCode.InvalidLogin);
            }

            DateTimeOffset now = _clock();
            PasswordHash hash = _hasher.Hash(password);
            Account account = _store.CreateAccount(
                login,
                CredentialsValidator.NormalizeLogin(login),
                name,
                hash,
                now);
            if (account == null)
            {
                return AuthOutcome.Fail(VlbsErrorCode.LoginTaken);
            }
            return IssueSession(account, now);
        }

        public AuthOutcome Login(string login, string password)
        {
            if (!CredentialsValidator.IsValidLogin(login) || !CredentialsValidator.IsValidPassword(password))
            {
                return AuthOutcome.Fail(VlbsErrorCode.BadCredentials);
            }
            AccountCredentials credentials = _store.FindCredentials(CredentialsValidator.NormalizeLogin(login));
            if (credentials == null)
            {
                return AuthOutcome.Fail(VlbsErrorCode.BadCredentials);
            }
            if (!_hasher.Verify(password, credentials.Password))
            {
                return AuthOutcome.Fail(VlbsErrorCode.BadCredentials);
            }
            return IssueSession(credentials.Account, _clock());
        }

        public AuthOutcome Resume(string token)
        {
            if (string.IsNullOrEmpty(token))
            {
                return AuthOutcome.Fail(VlbsErrorCode.SessionExpired);
            }
            DateTimeOffset now = _clock();
            string tokenHash = TokenGenerator.HashToken(token);
            Account account = _store.FindSessionAccount(tokenHash, now);
            if (account == null)
            {
                return AuthOutcome.Fail(VlbsErrorCode.SessionExpired);
            }
            _store.TouchSession(tokenHash, now);
            return AuthOutcome.Success(token, ToProfile(account));
        }

        private AuthOutcome IssueSession(Account account, DateTimeOffset now)
        {
            string token = TokenGenerator.GenerateToken();
            DateTimeOffset expiresAt = now.AddDays(VlbsConstants.SessionLifetimeDays);
            _store.CreateSession(account.Id, TokenGenerator.HashToken(token), now, expiresAt);
            return AuthOutcome.Success(token, ToProfile(account));
        }

        private static string ResolveDisplayName(string displayName, string login)
        {
            if (displayName == null)
            {
                return login;
            }
            string trimmed = displayName.Trim();
            return trimmed.Length == 0 ? login : trimmed;
        }

        private static VlbsProfile ToProfile(Account account)
        {
            return new VlbsProfile
            {
                AccountId = account.Id,
                Login = account.Login,
                DisplayName = account.DisplayName,
                Money = account.Money,
                Gold = account.Gold,
                Xp = account.Xp,
                Level = account.Level,
                Kills = account.Kills,
                Deaths = account.Deaths,
                Headshots = account.Headshots,
                PlayTime = account.PlayTime
            };
        }
    }
}
