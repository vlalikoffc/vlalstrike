using System;
using Microsoft.Data.Sqlite;

namespace Vlbs.Server.Storage
{
    public sealed class SocialTx
    {
        private readonly SqliteConnection _connection;
        private readonly SqliteTransaction _transaction;

        public long NowSeconds { get; }

        public SocialTx(SqliteConnection connection, SqliteTransaction transaction, long nowSeconds)
        {
            _connection = connection ?? throw new ArgumentNullException(nameof(connection));
            _transaction = transaction ?? throw new ArgumentNullException(nameof(transaction));
            NowSeconds = nowSeconds;
        }

        public bool AccountExists(long accountId)
        {
            using SqliteCommand command = Command("SELECT 1 FROM accounts WHERE id = $accountId LIMIT 1");
            command.Parameters.AddWithValue("$accountId", accountId);
            return command.ExecuteScalar() != null;
        }

        public bool AreFriends(long firstId, long secondId)
        {
            long low = Math.Min(firstId, secondId);
            long high = Math.Max(firstId, secondId);
            using SqliteCommand command = Command(
                "SELECT 1 FROM account_friends WHERE account_id = $low AND friend_id = $high LIMIT 1");
            command.Parameters.AddWithValue("$low", low);
            command.Parameters.AddWithValue("$high", high);
            return command.ExecuteScalar() != null;
        }

        public bool HasRequest(long fromId, long toId)
        {
            using SqliteCommand command = Command(
                "SELECT 1 FROM friend_requests WHERE from_id = $fromId AND to_id = $toId LIMIT 1");
            command.Parameters.AddWithValue("$fromId", fromId);
            command.Parameters.AddWithValue("$toId", toId);
            return command.ExecuteScalar() != null;
        }

        public int CountFriends(long accountId)
        {
            using SqliteCommand command = Command(@"
SELECT COUNT(*) FROM account_friends WHERE account_id = $accountId OR friend_id = $accountId");
            command.Parameters.AddWithValue("$accountId", accountId);
            return Convert.ToInt32(command.ExecuteScalar());
        }

        public int CountOutgoing(long accountId)
        {
            using SqliteCommand command = Command("SELECT COUNT(*) FROM friend_requests WHERE from_id = $accountId");
            command.Parameters.AddWithValue("$accountId", accountId);
            return Convert.ToInt32(command.ExecuteScalar());
        }

        public void InsertRequest(long fromId, long toId)
        {
            using SqliteCommand command = Command(@"
INSERT INTO friend_requests (from_id, to_id, created_at) VALUES ($fromId, $toId, $createdAt)");
            command.Parameters.AddWithValue("$fromId", fromId);
            command.Parameters.AddWithValue("$toId", toId);
            command.Parameters.AddWithValue("$createdAt", NowSeconds);
            command.ExecuteNonQuery();
        }

        public void DeleteRequest(long fromId, long toId)
        {
            using SqliteCommand command = Command(
                "DELETE FROM friend_requests WHERE from_id = $fromId AND to_id = $toId");
            command.Parameters.AddWithValue("$fromId", fromId);
            command.Parameters.AddWithValue("$toId", toId);
            command.ExecuteNonQuery();
        }

        public void DeleteRequestsBetween(long firstId, long secondId)
        {
            using SqliteCommand command = Command(@"
DELETE FROM friend_requests
WHERE (from_id = $firstId AND to_id = $secondId) OR (from_id = $secondId AND to_id = $firstId)");
            command.Parameters.AddWithValue("$firstId", firstId);
            command.Parameters.AddWithValue("$secondId", secondId);
            command.ExecuteNonQuery();
        }

        public void InsertFriend(long firstId, long secondId)
        {
            long low = Math.Min(firstId, secondId);
            long high = Math.Max(firstId, secondId);
            using SqliteCommand command = Command(@"
INSERT INTO account_friends (account_id, friend_id, created_at) VALUES ($low, $high, $createdAt)");
            command.Parameters.AddWithValue("$low", low);
            command.Parameters.AddWithValue("$high", high);
            command.Parameters.AddWithValue("$createdAt", NowSeconds);
            command.ExecuteNonQuery();
        }

        public void DeleteFriend(long firstId, long secondId)
        {
            long low = Math.Min(firstId, secondId);
            long high = Math.Max(firstId, secondId);
            using SqliteCommand command = Command(
                "DELETE FROM account_friends WHERE account_id = $low AND friend_id = $high");
            command.Parameters.AddWithValue("$low", low);
            command.Parameters.AddWithValue("$high", high);
            command.ExecuteNonQuery();
        }

        public void BumpSocialRevision(long accountId)
        {
            using SqliteCommand command = Command(
                "UPDATE accounts SET social_revision = social_revision + 1 WHERE id = $accountId");
            command.Parameters.AddWithValue("$accountId", accountId);
            command.ExecuteNonQuery();
        }

        public string GetDisplayName(long accountId)
        {
            using SqliteCommand command = Command("SELECT display_name FROM accounts WHERE id = $accountId");
            command.Parameters.AddWithValue("$accountId", accountId);
            object value = command.ExecuteScalar();
            return value == null || value == DBNull.Value ? string.Empty : Convert.ToString(value);
        }

        private SqliteCommand Command(string sql)
        {
            return SocialStore.CreateCommand(_connection, _transaction, sql);
        }
    }
}
