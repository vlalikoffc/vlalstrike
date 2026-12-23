using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using Vlbs.Protocol;

namespace Vlbs.Server.Storage
{
    public sealed class ClanStore
    {
        private readonly string _connectionString;
        private readonly Action<string> _log;

        public ClanStore(string databasePath, Action<string> log = null)
        {
            _connectionString = SqliteDatabase.BuildConnectionString(databasePath);
            _log = log;
        }

        public SocialExecuteResult Execute(
            long accountId,
            ulong requestId,
            byte action,
            long nowSeconds,
            Func<ClanTx, SocialReceipt> apply)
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
                if (SocialStore.TryReadReceipt(connection, transaction, accountId, requestId, out cached))
                {
                    transaction.Commit();
                    return new SocialExecuteResult(cached, true);
                }
                ClanTx tx = new ClanTx(connection, transaction, nowSeconds);
                SocialReceipt receipt = apply(tx);
                if (receipt == null)
                {
                    throw new InvalidOperationException("Clan apply returned no receipt");
                }
                SocialStore.InsertReceipt(connection, transaction, accountId, requestId, action, receipt, nowSeconds);
                transaction.Commit();
                return new SocialExecuteResult(receipt, false);
            }
            catch (Exception exception)
            {
                SocialStore.TryRollback(transaction);
                _log?.Invoke("clan execute failed (account " + accountId + ", action " + action + "): "
                    + exception.GetType().Name + ": " + exception.Message);
                return new SocialExecuteResult(SocialReceipt.Fail(VlbsErrorCode.Internal), false);
            }
        }

        public ClanRow GetClanByAccount(long accountId)
        {
            using SqliteConnection connection = Open();
            using SqliteCommand command = SocialStore.CreateCommand(connection, null, @"
SELECT c.id, c.tag, c.name, c.leader_id, c.created_at
FROM clan_members m
JOIN clans c ON c.id = m.clan_id
WHERE m.account_id = $accountId");
            command.Parameters.AddWithValue("$accountId", accountId);
            using SqliteDataReader reader = command.ExecuteReader();
            return reader.Read() ? ReadClan(reader) : null;
        }

        public ClanRow GetClanById(long clanId)
        {
            using SqliteConnection connection = Open();
            using SqliteCommand command = SocialStore.CreateCommand(connection, null, @"
SELECT id, tag, name, leader_id, created_at FROM clans WHERE id = $clanId");
            command.Parameters.AddWithValue("$clanId", clanId);
            using SqliteDataReader reader = command.ExecuteReader();
            return reader.Read() ? ReadClan(reader) : null;
        }

        public IReadOnlyList<ClanMemberRow> GetMembers(long clanId)
        {
            using SqliteConnection connection = Open();
            using SqliteCommand command = SocialStore.CreateCommand(connection, null, @"
SELECT a.id, a.display_name, a.level, a.last_seen_at, m.joined_at
FROM clan_members m
JOIN accounts a ON a.id = m.account_id
JOIN clans c ON c.id = m.clan_id
WHERE m.clan_id = $clanId
ORDER BY CASE WHEN a.id = c.leader_id THEN 0 ELSE 1 END, a.display_name COLLATE NOCASE, a.id");
            command.Parameters.AddWithValue("$clanId", clanId);
            List<ClanMemberRow> rows = new List<ClanMemberRow>();
            using SqliteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                rows.Add(new ClanMemberRow
                {
                    AccountId = reader.GetInt64(0),
                    Name = reader.GetString(1),
                    Level = reader.GetInt32(2),
                    LastSeenAt = reader.GetInt64(3),
                    JoinedAt = reader.GetInt64(4)
                });
            }
            return rows;
        }

        public IReadOnlyList<ClanInviteRow> GetActiveInvitesForClan(long clanId, long nowSeconds)
        {
            return ReadInvites(@"
WHERE i.clan_id = $id AND i.expires_at > $now
ORDER BY i.expires_at, i.account_id", command =>
            {
                command.Parameters.AddWithValue("$id", clanId);
                command.Parameters.AddWithValue("$now", nowSeconds);
            });
        }

        public IReadOnlyList<ClanInviteRow> GetActiveInvitesForAccount(long accountId, long nowSeconds)
        {
            return ReadInvites(@"
WHERE i.account_id = $id AND i.expires_at > $now
ORDER BY i.expires_at, i.clan_id", command =>
            {
                command.Parameters.AddWithValue("$id", accountId);
                command.Parameters.AddWithValue("$now", nowSeconds);
            });
        }

        public ClanMessageRow GetMessageById(long messageId)
        {
            using SqliteConnection connection = Open();
            using SqliteCommand command = SocialStore.CreateCommand(connection, null, @"
SELECT m.id, m.clan_id, m.account_id, a.display_name, m.text, m.created_at
FROM clan_messages m
JOIN accounts a ON a.id = m.account_id
WHERE m.id = $messageId");
            command.Parameters.AddWithValue("$messageId", messageId);
            using SqliteDataReader reader = command.ExecuteReader();
            return reader.Read() ? ReadMessage(reader) : null;
        }

        public IReadOnlyList<VlbsChatMessage> GetHistory(long clanId, int limit, long beforeId)
        {
            if (limit <= 0)
            {
                return Array.Empty<VlbsChatMessage>();
            }
            using SqliteConnection connection = Open();
            string filter = beforeId > 0 ? "AND m.id < $beforeId" : string.Empty;
            using SqliteCommand command = SocialStore.CreateCommand(connection, null, @"
SELECT m.id, m.clan_id, m.account_id, a.display_name, m.text, m.created_at
FROM clan_messages m
JOIN accounts a ON a.id = m.account_id
WHERE m.clan_id = $clanId " + filter + @"
ORDER BY m.id DESC
LIMIT $limit");
            command.Parameters.AddWithValue("$clanId", clanId);
            command.Parameters.AddWithValue("$limit", limit);
            if (beforeId > 0)
            {
                command.Parameters.AddWithValue("$beforeId", beforeId);
            }
            List<VlbsChatMessage> messages = new List<VlbsChatMessage>();
            using SqliteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                messages.Add(ToChatMessage(ReadMessage(reader)));
            }
            messages.Reverse();
            return messages;
        }

        public long GetSocialRevision(long accountId)
        {
            using SqliteConnection connection = Open();
            using SqliteCommand command = SocialStore.CreateCommand(connection, null,
                "SELECT social_revision FROM accounts WHERE id = $accountId");
            command.Parameters.AddWithValue("$accountId", accountId);
            object value = command.ExecuteScalar();
            return value == null || value == DBNull.Value ? 0 : Convert.ToInt64(value);
        }

        public int PurgeExpiredInvites(long nowSeconds)
        {
            using SqliteConnection connection = Open();
            using SqliteCommand command = SocialStore.CreateCommand(connection, null,
                "DELETE FROM clan_invites WHERE expires_at <= $now");
            command.Parameters.AddWithValue("$now", nowSeconds);
            return command.ExecuteNonQuery();
        }

        public static VlbsChatMessage ToChatMessage(ClanMessageRow row)
        {
            return new VlbsChatMessage
            {
                Id = row.Id,
                AccountId = checked((int)row.AccountId),
                Name = row.Name ?? string.Empty,
                Text = row.Text ?? string.Empty,
                SentAt = unchecked(row.CreatedAt * 1000)
            };
        }

        private IReadOnlyList<ClanInviteRow> ReadInvites(string where, Action<SqliteCommand> bind)
        {
            using SqliteConnection connection = Open();
            using SqliteCommand command = SocialStore.CreateCommand(connection, null, @"
SELECT i.clan_id, c.tag, c.name, i.account_id, i.invited_by, inviter.display_name, i.created_at, i.expires_at
FROM clan_invites i
JOIN clans c ON c.id = i.clan_id
JOIN accounts inviter ON inviter.id = i.invited_by
" + where);
            bind(command);
            List<ClanInviteRow> rows = new List<ClanInviteRow>();
            using SqliteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                rows.Add(new ClanInviteRow
                {
                    ClanId = reader.GetInt64(0),
                    Tag = reader.GetString(1),
                    Name = reader.GetString(2),
                    AccountId = reader.GetInt64(3),
                    InvitedBy = reader.GetInt64(4),
                    InviterName = reader.GetString(5),
                    CreatedAt = reader.GetInt64(6),
                    ExpiresAt = reader.GetInt64(7)
                });
            }
            return rows;
        }

        private static ClanRow ReadClan(SqliteDataReader reader)
        {
            return new ClanRow
            {
                Id = reader.GetInt64(0),
                Tag = reader.GetString(1),
                Name = reader.GetString(2),
                LeaderId = reader.GetInt64(3),
                CreatedAt = reader.GetInt64(4)
            };
        }

        private static ClanMessageRow ReadMessage(SqliteDataReader reader)
        {
            return new ClanMessageRow
            {
                Id = reader.GetInt64(0),
                ClanId = reader.GetInt64(1),
                AccountId = reader.GetInt64(2),
                Name = reader.GetString(3),
                Text = reader.GetString(4),
                CreatedAt = reader.GetInt64(5)
            };
        }

        private SqliteConnection Open()
        {
            return SqliteDatabase.Open(_connectionString);
        }
    }
}
