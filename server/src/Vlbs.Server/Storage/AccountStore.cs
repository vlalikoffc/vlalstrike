using System;
using Microsoft.Data.Sqlite;
using Vlbs.Server.Catalog;
using Vlbs.Server.Security;

namespace Vlbs.Server.Storage
{
    public sealed class AccountStore
    {
        private const int SqliteConstraintError = 19;

        private const string SelectAccountColumns = @"
SELECT a.id, a.login, a.display_name, a.money, a.gold, a.xp, a.level,
       a.kills, a.deaths, a.headshots, a.play_time,
       a.revision, a.starter_granted, a.last_name_change_at, a.last_seen_at, a.social_revision
FROM accounts a";

        private readonly string _connectionString;
        private readonly StarterLoadout _starter;
        private readonly int _startMoney;
        private readonly int _startGold;

        public string DatabasePath { get; }

        public AccountStore(string databasePath, StarterLoadout starter = null, int startMoney = 999999, int startGold = 999999)
        {
            if (startMoney < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(startMoney));
            }
            if (startGold < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(startGold));
            }
            DatabasePath = databasePath;
            _connectionString = SqliteDatabase.BuildConnectionString(databasePath);
            _starter = starter ?? StarterDefaults.Create();
            _startMoney = startMoney;
            _startGold = startGold;
        }

        public void Initialize()
        {
            using SqliteConnection connection = Open();
            using (SqliteCommand pragma = connection.CreateCommand())
            {
                pragma.CommandText = "PRAGMA journal_mode=WAL; PRAGMA synchronous=NORMAL;";
                pragma.ExecuteNonQuery();
            }
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = @"
CREATE TABLE IF NOT EXISTS accounts (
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
CREATE TABLE IF NOT EXISTS sessions (
    token_hash TEXT PRIMARY KEY,
    account_id INTEGER NOT NULL REFERENCES accounts(id) ON DELETE CASCADE,
    created_at INTEGER NOT NULL,
    expires_at INTEGER NOT NULL,
    last_seen_at INTEGER NOT NULL
);
CREATE INDEX IF NOT EXISTS ix_sessions_account ON sessions(account_id);
CREATE INDEX IF NOT EXISTS ix_sessions_expires ON sessions(expires_at);
";
            command.ExecuteNonQuery();
            Migrations.Apply(connection);
        }

        public Account CreateAccount(string login, string loginLower, string displayName, PasswordHash password, DateTimeOffset now)
        {
            using SqliteConnection connection = Open();
            using SqliteTransaction transaction = connection.BeginTransaction(deferred: false);
            using (SqliteCommand command = connection.CreateCommand())
            {
                command.Transaction = transaction;
                command.CommandText = @"
INSERT INTO accounts (login, login_lower, display_name, password_salt, password_hash, password_iterations, money, gold, created_at)
VALUES ($login, $loginLower, $displayName, $salt, $hash, $iterations, $money, $gold, $createdAt);";
                command.Parameters.AddWithValue("$login", login);
                command.Parameters.AddWithValue("$loginLower", loginLower);
                command.Parameters.AddWithValue("$displayName", displayName);
                command.Parameters.AddWithValue("$salt", Convert.ToBase64String(password.Salt));
                command.Parameters.AddWithValue("$hash", Convert.ToBase64String(password.Hash));
                command.Parameters.AddWithValue("$iterations", password.Iterations);
                command.Parameters.AddWithValue("$money", _startMoney);
                command.Parameters.AddWithValue("$gold", _startGold);
                command.Parameters.AddWithValue("$createdAt", now.ToUnixTimeSeconds());
                try
                {
                    command.ExecuteNonQuery();
                }
                catch (SqliteException exception) when (exception.SqliteErrorCode == SqliteConstraintError)
                {
                    return null;
                }
            }
            long id;
            using (SqliteCommand idCommand = connection.CreateCommand())
            {
                idCommand.Transaction = transaction;
                idCommand.CommandText = "SELECT last_insert_rowid();";
                id = (long)idCommand.ExecuteScalar();
            }
            InventoryStore.GrantStarterSet(connection, transaction, id, _starter);
            transaction.Commit();
            return GetById(connection, id);
        }

        public AccountCredentials FindCredentials(string loginLower)
        {
            using SqliteConnection connection = Open();
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = @"
SELECT id, login, display_name, money, gold, xp, level, kills, deaths, headshots, play_time,
       revision, starter_granted, last_name_change_at, last_seen_at, social_revision,
       password_salt, password_hash, password_iterations
FROM accounts
WHERE login_lower = $loginLower";
            command.Parameters.AddWithValue("$loginLower", loginLower);
            using SqliteDataReader reader = command.ExecuteReader();
            if (!reader.Read())
            {
                return null;
            }
            return new AccountCredentials
            {
                Account = ReadAccount(reader),
                Password = new PasswordHash
                {
                    Salt = Convert.FromBase64String(reader.GetString(16)),
                    Hash = Convert.FromBase64String(reader.GetString(17)),
                    Iterations = reader.GetInt32(18)
                }
            };
        }

        public Account FindById(long id)
        {
            using SqliteConnection connection = Open();
            return GetById(connection, id);
        }

        public void CreateSession(long accountId, string tokenHash, DateTimeOffset now, DateTimeOffset expiresAt)
        {
            using SqliteConnection connection = Open();
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = @"
INSERT INTO sessions (token_hash, account_id, created_at, expires_at, last_seen_at)
VALUES ($tokenHash, $accountId, $createdAt, $expiresAt, $lastSeenAt);";
            command.Parameters.AddWithValue("$tokenHash", tokenHash);
            command.Parameters.AddWithValue("$accountId", accountId);
            command.Parameters.AddWithValue("$createdAt", now.ToUnixTimeSeconds());
            command.Parameters.AddWithValue("$expiresAt", expiresAt.ToUnixTimeSeconds());
            command.Parameters.AddWithValue("$lastSeenAt", now.ToUnixTimeSeconds());
            command.ExecuteNonQuery();
        }

        public Account FindSessionAccount(string tokenHash, DateTimeOffset now)
        {
            using SqliteConnection connection = Open();
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = @"
SELECT a.id, a.login, a.display_name, a.money, a.gold, a.xp, a.level,
       a.kills, a.deaths, a.headshots, a.play_time,
       a.revision, a.starter_granted, a.last_name_change_at, a.last_seen_at, a.social_revision
FROM sessions s
JOIN accounts a ON a.id = s.account_id
WHERE s.token_hash = $tokenHash AND s.expires_at > $now";
            command.Parameters.AddWithValue("$tokenHash", tokenHash);
            command.Parameters.AddWithValue("$now", now.ToUnixTimeSeconds());
            using SqliteDataReader reader = command.ExecuteReader();
            return reader.Read() ? ReadAccount(reader) : null;
        }

        public void TouchSession(string tokenHash, DateTimeOffset now)
        {
            using SqliteConnection connection = Open();
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = "UPDATE sessions SET last_seen_at = $now WHERE token_hash = $tokenHash";
            command.Parameters.AddWithValue("$now", now.ToUnixTimeSeconds());
            command.Parameters.AddWithValue("$tokenHash", tokenHash);
            command.ExecuteNonQuery();
        }

        public void DeleteExpiredSessions(DateTimeOffset now)
        {
            using SqliteConnection connection = Open();
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = "DELETE FROM sessions WHERE expires_at <= $now";
            command.Parameters.AddWithValue("$now", now.ToUnixTimeSeconds());
            command.ExecuteNonQuery();
        }

        public void UpdateLastSeenAt(long accountId, DateTimeOffset now)
        {
            using SqliteConnection connection = Open();
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = "UPDATE accounts SET last_seen_at = $now WHERE id = $accountId";
            command.Parameters.AddWithValue("$now", now.ToUnixTimeMilliseconds());
            command.Parameters.AddWithValue("$accountId", accountId);
            command.ExecuteNonQuery();
        }

        public string GetClanTag(long accountId)
        {
            using SqliteConnection connection = Open();
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = @"
SELECT c.tag FROM clan_members m
JOIN clans c ON c.id = m.clan_id
WHERE m.account_id = $accountId";
            command.Parameters.AddWithValue("$accountId", accountId);
            object value = command.ExecuteScalar();
            return value == null || value == DBNull.Value ? string.Empty : Convert.ToString(value);
        }

        public int[] GetFriendIds(long accountId)
        {
            using SqliteConnection connection = Open();
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = @"
SELECT CASE WHEN account_id = $accountId THEN friend_id ELSE account_id END AS friend_id
FROM account_friends
WHERE account_id = $accountId OR friend_id = $accountId
ORDER BY friend_id";
            command.Parameters.AddWithValue("$accountId", accountId);
            using SqliteDataReader reader = command.ExecuteReader();
            System.Collections.Generic.List<int> ids = new System.Collections.Generic.List<int>();
            while (reader.Read())
            {
                ids.Add(checked((int)reader.GetInt64(0)));
            }
            return ids.ToArray();
        }

        private SqliteConnection Open()
        {
            return SqliteDatabase.Open(_connectionString);
        }

        private static Account GetById(SqliteConnection connection, long id)
        {
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = SelectAccountColumns + " WHERE a.id = $id";
            command.Parameters.AddWithValue("$id", id);
            using SqliteDataReader reader = command.ExecuteReader();
            return reader.Read() ? ReadAccount(reader) : null;
        }

        private static Account ReadAccount(SqliteDataReader reader)
        {
            return new Account
            {
                Id = reader.GetInt64(0),
                Login = reader.GetString(1),
                DisplayName = reader.GetString(2),
                Money = reader.GetInt64(3),
                Gold = reader.GetInt64(4),
                Xp = reader.GetInt64(5),
                Level = reader.GetInt32(6),
                Kills = reader.GetInt32(7),
                Deaths = reader.GetInt32(8),
                Headshots = reader.GetInt32(9),
                PlayTime = reader.GetInt64(10),
                Revision = reader.GetInt64(11),
                StarterGranted = reader.GetInt64(12) != 0,
                LastNameChangeAt = reader.GetInt64(13),
                LastSeenAt = reader.GetInt64(14),
                SocialRevision = reader.GetInt64(15)
            };
        }
    }
}
