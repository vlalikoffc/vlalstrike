using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;

namespace Vlbs.Server.Storage
{
    public sealed class SocialStore
    {
        private readonly string _connectionString;
        private readonly Action<string> _log;

        public SocialStore(string databasePath, Action<string> log = null)
        {
            _connectionString = SqliteDatabase.BuildConnectionString(databasePath);
            _log = log;
        }

        public SocialExecuteResult Execute(
            long accountId,
            ulong requestId,
            byte action,
            long nowSeconds,
            Func<SocialTx, SocialReceipt> apply)
        {
            if (apply == null)
            {
                throw new ArgumentNullException(nameof(apply));
            }
            using SqliteConnection connection = Open();
            using SqliteTransaction transaction = connection.BeginTransaction(deferred: false);
            try
            {
                SocialReceipt cached;
                if (TryReadReceipt(connection, transaction, accountId, requestId, out cached))
                {
                    transaction.Commit();
                    return new SocialExecuteResult(cached, true);
                }
                SocialTx tx = new SocialTx(connection, transaction, nowSeconds);
                SocialReceipt receipt = apply(tx);
                if (receipt == null)
                {
                    throw new InvalidOperationException("Social apply returned no receipt");
                }
                InsertReceipt(connection, transaction, accountId, requestId, action, receipt, nowSeconds);
                transaction.Commit();
                return new SocialExecuteResult(receipt, false);
            }
            catch (Exception exception)
            {
                TryRollback(transaction);
                _log?.Invoke("social execute failed (account " + accountId + ", action " + action + "): "
                    + exception.GetType().Name + ": " + exception.Message);
                return new SocialExecuteResult(SocialReceipt.Fail(Vlbs.Protocol.VlbsErrorCode.Internal), false);
            }
        }

        public IReadOnlyList<FriendRow> GetFriends(long accountId)
        {
            using SqliteConnection connection = Open();
            using SqliteCommand command = CreateCommand(connection, null, @"
SELECT a.id, a.display_name, a.level, a.last_seen_at
FROM account_friends f
JOIN accounts a ON a.id = CASE WHEN f.account_id = $accountId THEN f.friend_id ELSE f.account_id END
WHERE f.account_id = $accountId OR f.friend_id = $accountId
ORDER BY a.display_name COLLATE NOCASE, a.id");
            command.Parameters.AddWithValue("$accountId", accountId);
            return ReadFriends(command);
        }

        public IReadOnlyList<FriendRequestRow> GetIncoming(long accountId)
        {
            return GetRequests(accountId, "from_id", "to_id");
        }

        public IReadOnlyList<FriendRequestRow> GetOutgoing(long accountId)
        {
            return GetRequests(accountId, "to_id", "from_id");
        }

        public long GetSocialRevision(long accountId)
        {
            using SqliteConnection connection = Open();
            using SqliteCommand command = CreateCommand(connection, null,
                "SELECT social_revision FROM accounts WHERE id = $accountId");
            command.Parameters.AddWithValue("$accountId", accountId);
            object value = command.ExecuteScalar();
            return value == null || value == DBNull.Value ? 0 : Convert.ToInt64(value);
        }

        public bool AreFriends(long firstId, long secondId)
        {
            long low = Math.Min(firstId, secondId);
            long high = Math.Max(firstId, secondId);
            using SqliteConnection connection = Open();
            using SqliteCommand command = CreateCommand(connection, null,
                "SELECT 1 FROM account_friends WHERE account_id = $low AND friend_id = $high LIMIT 1");
            command.Parameters.AddWithValue("$low", low);
            command.Parameters.AddWithValue("$high", high);
            return command.ExecuteScalar() != null;
        }

        public bool AreClanMates(long firstId, long secondId)
        {
            using SqliteConnection connection = Open();
            using SqliteCommand command = CreateCommand(connection, null, @"
SELECT 1
FROM clan_members first
JOIN clan_members second ON second.clan_id = first.clan_id
WHERE first.account_id = $firstId AND second.account_id = $secondId
LIMIT 1");
            command.Parameters.AddWithValue("$firstId", firstId);
            command.Parameters.AddWithValue("$secondId", secondId);
            return command.ExecuteScalar() != null;
        }

        internal static bool TryReadReceipt(
            SqliteConnection connection,
            SqliteTransaction transaction,
            long accountId,
            ulong requestId,
            out SocialReceipt receipt)
        {
            using SqliteCommand command = CreateCommand(connection, transaction,
                "SELECT outcome FROM social_receipts WHERE account_id = $accountId AND request_id = $requestId");
            command.Parameters.AddWithValue("$accountId", accountId);
            command.Parameters.AddWithValue("$requestId", unchecked((long)requestId));
            object value = command.ExecuteScalar();
            if (value == null || value == DBNull.Value)
            {
                receipt = null;
                return false;
            }
            receipt = SocialReceipt.FromBytes((byte[])value);
            return true;
        }

        internal static void InsertReceipt(
            SqliteConnection connection,
            SqliteTransaction transaction,
            long accountId,
            ulong requestId,
            byte action,
            SocialReceipt receipt,
            long nowSeconds)
        {
            using SqliteCommand command = CreateCommand(connection, transaction, @"
INSERT INTO social_receipts (account_id, request_id, action, outcome, created_at)
VALUES ($accountId, $requestId, $action, $outcome, $createdAt);");
            command.Parameters.AddWithValue("$accountId", accountId);
            command.Parameters.AddWithValue("$requestId", unchecked((long)requestId));
            command.Parameters.AddWithValue("$action", action);
            command.Parameters.AddWithValue("$outcome", receipt.ToBytes());
            command.Parameters.AddWithValue("$createdAt", nowSeconds);
            command.ExecuteNonQuery();
        }

        internal static SqliteCommand CreateCommand(
            SqliteConnection connection,
            SqliteTransaction transaction,
            string sql)
        {
            SqliteCommand command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = sql;
            return command;
        }

        internal static void TryRollback(SqliteTransaction transaction)
        {
            try
            {
                transaction.Rollback();
            }
            catch (InvalidOperationException)
            {
                // SQLite мог уже откатить транзакцию при ошибке команды.
            }
        }

        private IReadOnlyList<FriendRequestRow> GetRequests(long accountId, string selectColumn, string filterColumn)
        {
            using SqliteConnection connection = Open();
            string sql = "SELECT a.id, a.display_name, r.created_at "
                + "FROM friend_requests r "
                + "JOIN accounts a ON a.id = r." + selectColumn + " "
                + "WHERE r." + filterColumn + " = $accountId "
                + "ORDER BY r.created_at, a.id";
            using SqliteCommand command = CreateCommand(connection, null, sql);
            command.Parameters.AddWithValue("$accountId", accountId);
            List<FriendRequestRow> rows = new List<FriendRequestRow>();
            using SqliteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                rows.Add(new FriendRequestRow
                {
                    AccountId = reader.GetInt64(0),
                    Name = reader.GetString(1),
                    CreatedAt = reader.GetInt64(2)
                });
            }
            return rows;
        }

        private static IReadOnlyList<FriendRow> ReadFriends(SqliteCommand command)
        {
            List<FriendRow> rows = new List<FriendRow>();
            using SqliteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                rows.Add(new FriendRow
                {
                    AccountId = reader.GetInt64(0),
                    Name = reader.GetString(1),
                    Level = reader.GetInt32(2),
                    LastSeenAt = reader.GetInt64(3)
                });
            }
            return rows;
        }

        private SqliteConnection Open()
        {
            return SqliteDatabase.Open(_connectionString);
        }
    }
}
