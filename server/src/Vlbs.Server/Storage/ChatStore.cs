using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using Vlbs.Protocol;

namespace Vlbs.Server.Storage
{
    public sealed class ChatStore
    {
        private readonly string _connectionString;
        private readonly Action<string> _log;

        public ChatStore(string databasePath, Action<string> log = null)
        {
            _connectionString = SqliteDatabase.BuildConnectionString(databasePath);
            _log = log;
        }

        public VlbsChatMessage Insert(long accountId, string displayName, string text, long nowSeconds)
        {
            using SqliteConnection connection = Open();
            using SqliteTransaction transaction = connection.BeginTransaction(deferred: false);
            long id;
            try
            {
                using (SqliteCommand insert = connection.CreateCommand())
                {
                    insert.Transaction = transaction;
                    insert.CommandText = @"
INSERT INTO chat_messages (account_id, display_name, text, created_at)
VALUES ($accountId, $displayName, $text, $createdAt)";
                    insert.Parameters.AddWithValue("$accountId", accountId);
                    insert.Parameters.AddWithValue("$displayName", displayName ?? string.Empty);
                    insert.Parameters.AddWithValue("$text", text ?? string.Empty);
                    insert.Parameters.AddWithValue("$createdAt", nowSeconds);
                    insert.ExecuteNonQuery();
                }
                using SqliteCommand idCommand = connection.CreateCommand();
                idCommand.Transaction = transaction;
                idCommand.CommandText = "SELECT last_insert_rowid()";
                id = Convert.ToInt64(idCommand.ExecuteScalar());
                transaction.Commit();
            }
            catch (Exception exception)
            {
                SocialStore.TryRollback(transaction);
                _log?.Invoke("chat insert failed (account " + accountId + "): "
                    + exception.GetType().Name + ": " + exception.Message);
                throw;
            }
            return new VlbsChatMessage
            {
                Id = id,
                AccountId = checked((int)accountId),
                Name = displayName ?? string.Empty,
                Text = text ?? string.Empty,
                SentAt = unchecked(nowSeconds * 1000)
            };
        }

        public IReadOnlyList<VlbsChatMessage> LoadRecent(int limit)
        {
            if (limit <= 0)
            {
                return Array.Empty<VlbsChatMessage>();
            }
            using SqliteConnection connection = Open();
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = @"
SELECT id, account_id, display_name, text, created_at
FROM chat_messages
ORDER BY id DESC
LIMIT $limit";
            command.Parameters.AddWithValue("$limit", limit);
            List<VlbsChatMessage> messages = new List<VlbsChatMessage>();
            using SqliteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                messages.Add(new VlbsChatMessage
                {
                    Id = reader.GetInt64(0),
                    AccountId = reader.GetInt32(1),
                    Name = reader.GetString(2),
                    Text = reader.GetString(3),
                    SentAt = unchecked(reader.GetInt64(4) * 1000)
                });
            }
            messages.Reverse();
            return messages;
        }

        public int PurgeOlderThan(long olderThanUnix)
        {
            using SqliteConnection connection = Open();
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = "DELETE FROM chat_messages WHERE created_at < $olderThan";
            command.Parameters.AddWithValue("$olderThan", olderThanUnix);
            return command.ExecuteNonQuery();
        }

        private SqliteConnection Open()
        {
            return SqliteDatabase.Open(_connectionString);
        }
    }
}
