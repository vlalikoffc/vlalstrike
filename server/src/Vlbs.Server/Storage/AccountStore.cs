using System;
using System.IO;
using Microsoft.Data.Sqlite;
using Vlbs.Server.Security;

namespace Vlbs.Server.Storage
{
    public sealed class AccountStore
    {
        private const int SqliteConstraintError = 19;

        private const string SelectAccountColumns = @"
SELECT a.id, a.login, a.display_name, a.money, a.gold, a.xp, a.level,
       a.kills, a.deaths, a.headshots, a.play_time
FROM accounts a";

        private readonly string _connectionString;

        public AccountStore(string databasePath)
        {
            string fullPath = Path.GetFullPath(databasePath);
            string directory = Path.GetDirectoryName(fullPath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }
            _connectionString = "Data Source=" + fullPath + ";Foreign Keys=True;Default Timeout=5";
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
        }

        public Account CreateAccount(string login, string loginLower, string displayName, PasswordHash password, DateTimeOffset now)
        {
            using SqliteConnection connection = Open();
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = @"
INSERT INTO accounts (login, login_lower, display_name, password_salt, password_hash, password_iterations, created_at)
VALUES ($login, $loginLower, $displayName, $salt, $hash, $iterations, $createdAt);";
            command.Parameters.AddWithValue("$login", login);
            command.Parameters.AddWithValue("$loginLower", loginLower);
            command.Parameters.AddWithValue("$displayName", displayName);
            command.Parameters.AddWithValue("$salt", Convert.ToBase64String(password.Salt));
            command.Parameters.AddWithValue("$hash", Convert.ToBase64String(password.Hash));
            command.Parameters.AddWithValue("$iterations", password.Iterations);
            command.Parameters.AddWithValue("$createdAt", now.ToUnixTimeSeconds());
            try
            {
                command.ExecuteNonQuery();
            }
            catch (SqliteException exception) when (exception.SqliteErrorCode == SqliteConstraintError)
            {
                return null;
            }
            using SqliteCommand idCommand = connection.CreateCommand();
            idCommand.CommandText = "SELECT last_insert_rowid();";
            long id = (long)idCommand.ExecuteScalar();
            return GetById(connection, id);
        }

        public AccountCredentials FindCredentials(string loginLower)
        {
            using SqliteConnection connection = Open();
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = @"
SELECT id, login, display_name, money, gold, xp, level, kills, deaths, headshots, play_time,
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
                    Salt = Convert.FromBase64String(reader.GetString(11)),
                    Hash = Convert.FromBase64String(reader.GetString(12)),
                    Iterations = reader.GetInt32(13)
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
       a.kills, a.deaths, a.headshots, a.play_time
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

        private SqliteConnection Open()
        {
            SqliteConnection connection = new SqliteConnection(_connectionString);
            connection.Open();
            return connection;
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
                PlayTime = reader.GetInt64(10)
            };
        }
    }
}
