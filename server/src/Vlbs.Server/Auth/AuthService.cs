using System;
using Vlbs.Protocol;
using Vlbs.Server.Menu;
using Vlbs.Server.Security;
using Vlbs.Server.Storage;

namespace Vlbs.Server.Auth
{
    public sealed class AuthService
    {
        private readonly AccountStore _store;
        private readonly InventoryStore _inventory;
        private readonly PasswordHasher _hasher;
        private readonly Func<DateTimeOffset> _clock;

        public AuthService(AccountStore store, PasswordHasher hasher, Func<DateTimeOffset> clock,
            InventoryStore inventory = null)
        {
            _store = store;
            _hasher = hasher;
            _clock = clock;
            _inventory = inventory ?? new InventoryStore(store.DatabasePath);
        }

        public AuthOutcome Register(string login, string password, string displayName, ulong sessionId = 0)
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
            _store.UpdateLastSeenAt(account.Id, now);
            return IssueSession(account, now, sessionId);
        }

        public AuthOutcome Login(string login, string password, ulong sessionId = 0)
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
            DateTimeOffset now = _clock();
            _store.UpdateLastSeenAt(credentials.Account.Id, now);
            return IssueSession(credentials.Account, now, sessionId);
        }

        public AuthOutcome Resume(string token, ulong sessionId = 0)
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
            _store.UpdateLastSeenAt(account.Id, now);
            return AuthOutcome.Success(token, BuildProfile(account, sessionId));
        }

        private AuthOutcome IssueSession(Account account, DateTimeOffset now, ulong sessionId)
        {
            string token = TokenGenerator.GenerateToken();
            DateTimeOffset expiresAt = now.AddDays(VlbsConstants.SessionLifetimeDays);
            _store.CreateSession(account.Id, TokenGenerator.HashToken(token), now, expiresAt);
            return AuthOutcome.Success(token, BuildProfile(account, sessionId));
        }

        private VlbsProfile BuildProfile(Account account, ulong sessionId)
        {
            MenuState state = _inventory.LoadState(account.Id);
            return ProfileBuilder.Build(
                account,
                state,
                _store.GetClanTag(account.Id),
                _store.GetFriendIds(account.Id),
                sessionId);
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
    }
}
