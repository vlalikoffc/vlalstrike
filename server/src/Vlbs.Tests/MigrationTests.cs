using System;
using Microsoft.Data.Sqlite;
using Vlbs.Server.Security;
using Vlbs.Server.Storage;
using Xunit;

namespace Vlbs.Tests
{
    public class MigrationTests
    {
        private static readonly string[] ExpectedTables =
        {
            "accounts", "sessions", "account_weapons", "account_weapon_skins", "account_weapon_stickers",
            "account_stickers", "account_player_skins", "account_selections", "menu_receipts",
            "account_rewards", "chat_messages", "account_friends", "friend_requests", "social_receipts",
            "clans", "clan_members", "clan_invites", "clan_messages"
        };

        [Fact]
        public void Initialize_MigratesLegacyDatabase_PreservesAccountAndSession()
        {
            using TempDatabase database = new TempDatabase();
            PasswordHash password = new PasswordHasher(1000).Hash("secret1");
            string tokenHash = TokenGenerator.HashToken("legacy-token");
            CreateLegacyDatabase(database.Path, password, tokenHash);

            AccountStore store = new AccountStore(database.Path);
            store.Initialize();
            store.Initialize();

            Assert.Equal(Migrations.LatestVersion, ReadUserVersion(database.Path));
            AccountCredentials credentials = store.FindCredentials("vlal");
            Assert.NotNull(credentials);
            Assert.Equal("vlal", credentials.Account.Login);
            Assert.Equal("vlal", credentials.Account.DisplayName);
            Assert.Equal(10, credentials.Account.Money);
            Assert.Equal(5, credentials.Account.Gold);
            Assert.Equal(0, credentials.Account.Revision);
            Assert.False(credentials.Account.StarterGranted);
            Assert.True(new PasswordHasher(1000).Verify("secret1", credentials.Password));

            Account sessionAccount = store.FindSessionAccount(
                tokenHash,
                new DateTimeOffset(2026, 12, 23, 0, 0, 0, TimeSpan.Zero));
            Assert.NotNull(sessionAccount);
            Assert.Equal(credentials.Account.Id, sessionAccount.Id);
            foreach (string table in ExpectedTables)
            {
                Assert.True(TableExists(database.Path, table), "Missing table " + table);
            }
        }

        [Fact]
        public void Initialize_NewDatabase_IsIdempotent()
        {
            using TempDatabase database = new TempDatabase();
            AccountStore store = new AccountStore(database.Path);
            store.Initialize();
            store.Initialize();

            Assert.Equal(Migrations.LatestVersion, ReadUserVersion(database.Path));
            foreach (string table in ExpectedTables)
            {
                Assert.True(TableExists(database.Path, table), "Missing table " + table);
            }
        }

        private static int ReadUserVersion(string databasePath)
        {
            using SqliteConnection connection = StorageTestSupport.Open(databasePath);
            return Migrations.GetUserVersion(connection);
        }

        private static bool TableExists(string databasePath, string table)
        {
            return StorageTestSupport.Scalar(
                databasePath,
                "SELECT COUNT(*) FROM sqlite_master WHERE type = 'table' AND name = $name",
                command => command.Parameters.AddWithValue("$name", table)) == 1;
        }

        private static void CreateLegacyDatabase(string databasePath, PasswordHash password, string tokenHash)
        {
            StorageTestSupport.Execute(databasePath, @"
CREATE TABLE accounts (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    login TEXT NOT NULL,
    login_lower TEXT NOT NULL UNIQUE,
    display_name TEXT NOT NULL,
    password_salt TEXT NOT NULL,
    password_hash TEXT NOT NULL,
    password_iterations INTEGER NOT NULL,
    money INTEGER NOT NULL DEFAULT 0,
    gold INTEGER NOT NULL DEFAULT 0,
    xp INTEGER NOT NULL DEFAULT 0,
    level INTEGER NOT NULL DEFAULT 1,
    kills INTEGER NOT NULL DEFAULT 0,
    deaths INTEGER NOT NULL DEFAULT 0,
    headshots INTEGER NOT NULL DEFAULT 0,
    play_time INTEGER NOT NULL DEFAULT 0,
    created_at INTEGER NOT NULL
);
CREATE TABLE sessions (
    token_hash TEXT PRIMARY KEY,
    account_id INTEGER NOT NULL REFERENCES accounts(id) ON DELETE CASCADE,
    created_at INTEGER NOT NULL,
    expires_at INTEGER NOT NULL,
    last_seen_at INTEGER NOT NULL
);
CREATE INDEX ix_sessions_account ON sessions(account_id);
CREATE INDEX ix_sessions_expires ON sessions(expires_at);");
            StorageTestSupport.Execute(databasePath, @"
INSERT INTO accounts (login, login_lower, display_name, password_salt, password_hash, password_iterations,
                      money, gold, created_at)
VALUES ('vlal', 'vlal', 'vlal', $salt, $hash, $iterations, 10, 5, 100);", command =>
            {
                command.Parameters.AddWithValue("$salt", Convert.ToBase64String(password.Salt));
                command.Parameters.AddWithValue("$hash", Convert.ToBase64String(password.Hash));
                command.Parameters.AddWithValue("$iterations", password.Iterations);
            });
            StorageTestSupport.Execute(databasePath, @"
INSERT INTO sessions (token_hash, account_id, created_at, expires_at, last_seen_at)
VALUES ($tokenHash, 1, 100, 2000000000, 100);", command =>
            {
                command.Parameters.AddWithValue("$tokenHash", tokenHash);
            });
        }
    }
}
