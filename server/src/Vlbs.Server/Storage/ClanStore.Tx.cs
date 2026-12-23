using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;

namespace Vlbs.Server.Storage
{
    public sealed class ClanTx
    {
        private readonly SqliteConnection _connection;
        private readonly SqliteTransaction _transaction;

        public long NowSeconds { get; }

        public ClanTx(SqliteConnection connection, SqliteTransaction transaction, long nowSeconds)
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

        public string GetDisplayName(long accountId)
        {
            using SqliteCommand command = Command("SELECT display_name FROM accounts WHERE id = $accountId");
            command.Parameters.AddWithValue("$accountId", accountId);
            object value = command.ExecuteScalar();
            return value == null || value == DBNull.Value ? string.Empty : Convert.ToString(value);
        }

        public long GetGold(long accountId)
        {
            using SqliteCommand command = Command("SELECT gold FROM accounts WHERE id = $accountId");
            command.Parameters.AddWithValue("$accountId", accountId);
            object value = command.ExecuteScalar();
            return value == null || value == DBNull.Value ? 0 : Convert.ToInt64(value);
        }

        public bool DeductGold(long accountId, long amount)
        {
            using SqliteCommand command = Command(
                "UPDATE accounts SET gold = gold - $amount WHERE id = $accountId AND gold >= $amount");
            command.Parameters.AddWithValue("$amount", amount);
            command.Parameters.AddWithValue("$accountId", accountId);
            return command.ExecuteNonQuery() > 0;
        }

        public ClanRow GetClanByAccount(long accountId)
        {
            using SqliteCommand command = Command(@"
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
            using SqliteCommand command = Command(
                "SELECT id, tag, name, leader_id, created_at FROM clans WHERE id = $clanId");
            command.Parameters.AddWithValue("$clanId", clanId);
            using SqliteDataReader reader = command.ExecuteReader();
            return reader.Read() ? ReadClan(reader) : null;
        }

        public bool IsTagTaken(string tag)
        {
            using SqliteCommand command = Command("SELECT 1 FROM clans WHERE tag = $tag LIMIT 1");
            command.Parameters.AddWithValue("$tag", tag);
            return command.ExecuteScalar() != null;
        }

        public bool IsInAnyClan(long accountId)
        {
            using SqliteCommand command = Command(
                "SELECT 1 FROM clan_members WHERE account_id = $accountId LIMIT 1");
            command.Parameters.AddWithValue("$accountId", accountId);
            return command.ExecuteScalar() != null;
        }

        public int GetMemberCount(long clanId)
        {
            using SqliteCommand command = Command("SELECT COUNT(*) FROM clan_members WHERE clan_id = $clanId");
            command.Parameters.AddWithValue("$clanId", clanId);
            return Convert.ToInt32(command.ExecuteScalar());
        }

        public bool IsMember(long clanId, long accountId)
        {
            using SqliteCommand command = Command(
                "SELECT 1 FROM clan_members WHERE clan_id = $clanId AND account_id = $accountId LIMIT 1");
            command.Parameters.AddWithValue("$clanId", clanId);
            command.Parameters.AddWithValue("$accountId", accountId);
            return command.ExecuteScalar() != null;
        }

        public long InsertClan(string tag, string name, long leaderId)
        {
            using SqliteCommand command = Command(@"
INSERT INTO clans (tag, name, leader_id, created_at) VALUES ($tag, $name, $leaderId, $createdAt)");
            command.Parameters.AddWithValue("$tag", tag);
            command.Parameters.AddWithValue("$name", name);
            command.Parameters.AddWithValue("$leaderId", leaderId);
            command.Parameters.AddWithValue("$createdAt", NowSeconds);
            command.ExecuteNonQuery();
            using SqliteCommand idCommand = Command("SELECT last_insert_rowid()");
            return Convert.ToInt64(idCommand.ExecuteScalar());
        }

        public void DeleteClan(long clanId)
        {
            ExecuteForClan("DELETE FROM clan_messages WHERE clan_id = $clanId", clanId);
            ExecuteForClan("DELETE FROM clan_invites WHERE clan_id = $clanId", clanId);
            ExecuteForClan("DELETE FROM clan_members WHERE clan_id = $clanId", clanId);
            using SqliteCommand command = Command("DELETE FROM clans WHERE id = $clanId");
            command.Parameters.AddWithValue("$clanId", clanId);
            command.ExecuteNonQuery();
        }

        public void InsertMember(long clanId, long accountId)
        {
            using SqliteCommand command = Command(@"
INSERT INTO clan_members (clan_id, account_id, joined_at) VALUES ($clanId, $accountId, $joinedAt)");
            command.Parameters.AddWithValue("$clanId", clanId);
            command.Parameters.AddWithValue("$accountId", accountId);
            command.Parameters.AddWithValue("$joinedAt", NowSeconds);
            command.ExecuteNonQuery();
        }

        public void DeleteMember(long clanId, long accountId)
        {
            using SqliteCommand command = Command(
                "DELETE FROM clan_members WHERE clan_id = $clanId AND account_id = $accountId");
            command.Parameters.AddWithValue("$clanId", clanId);
            command.Parameters.AddWithValue("$accountId", accountId);
            command.ExecuteNonQuery();
        }

        public bool IsLeader(long clanId, long accountId)
        {
            using SqliteCommand command = Command(
                "SELECT 1 FROM clans WHERE id = $clanId AND leader_id = $accountId LIMIT 1");
            command.Parameters.AddWithValue("$clanId", clanId);
            command.Parameters.AddWithValue("$accountId", accountId);
            return command.ExecuteScalar() != null;
        }

        public void SetLeader(long clanId, long newLeaderId)
        {
            using SqliteCommand command = Command("UPDATE clans SET leader_id = $leaderId WHERE id = $clanId");
            command.Parameters.AddWithValue("$clanId", clanId);
            command.Parameters.AddWithValue("$leaderId", newLeaderId);
            command.ExecuteNonQuery();
        }

        public List<long> GetMemberIds(long clanId)
        {
            using SqliteCommand command = Command(
                "SELECT account_id FROM clan_members WHERE clan_id = $clanId ORDER BY account_id");
            command.Parameters.AddWithValue("$clanId", clanId);
            List<long> ids = new List<long>();
            using SqliteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                ids.Add(reader.GetInt64(0));
            }
            return ids;
        }

        public int CountActiveInvites(long clanId)
        {
            using SqliteCommand command = Command(
                "SELECT COUNT(*) FROM clan_invites WHERE clan_id = $clanId AND expires_at > $now");
            command.Parameters.AddWithValue("$clanId", clanId);
            command.Parameters.AddWithValue("$now", NowSeconds);
            return Convert.ToInt32(command.ExecuteScalar());
        }

        public ClanInviteRow GetInvite(long clanId, long accountId)
        {
            using SqliteCommand command = Command(@"
SELECT i.clan_id, c.tag, c.name, i.account_id, i.invited_by, inviter.display_name, i.created_at, i.expires_at
FROM clan_invites i
JOIN clans c ON c.id = i.clan_id
JOIN accounts inviter ON inviter.id = i.invited_by
WHERE i.clan_id = $clanId AND i.account_id = $accountId");
            command.Parameters.AddWithValue("$clanId", clanId);
            command.Parameters.AddWithValue("$accountId", accountId);
            using SqliteDataReader reader = command.ExecuteReader();
            if (!reader.Read())
            {
                return null;
            }
            return new ClanInviteRow
            {
                ClanId = reader.GetInt64(0),
                Tag = reader.GetString(1),
                Name = reader.GetString(2),
                AccountId = reader.GetInt64(3),
                InvitedBy = reader.GetInt64(4),
                InviterName = reader.GetString(5),
                CreatedAt = reader.GetInt64(6),
                ExpiresAt = reader.GetInt64(7)
            };
        }

        public void UpsertInvite(long clanId, long accountId, long invitedBy, long expiresAt)
        {
            using SqliteCommand command = Command(@"
INSERT INTO clan_invites (clan_id, account_id, invited_by, created_at, expires_at)
VALUES ($clanId, $accountId, $invitedBy, $createdAt, $expiresAt)
ON CONFLICT(clan_id, account_id) DO UPDATE SET
    invited_by = excluded.invited_by,
    created_at = excluded.created_at,
    expires_at = excluded.expires_at");
            command.Parameters.AddWithValue("$clanId", clanId);
            command.Parameters.AddWithValue("$accountId", accountId);
            command.Parameters.AddWithValue("$invitedBy", invitedBy);
            command.Parameters.AddWithValue("$createdAt", NowSeconds);
            command.Parameters.AddWithValue("$expiresAt", expiresAt);
            command.ExecuteNonQuery();
        }

        public void DeleteInvite(long clanId, long accountId)
        {
            using SqliteCommand command = Command(
                "DELETE FROM clan_invites WHERE clan_id = $clanId AND account_id = $accountId");
            command.Parameters.AddWithValue("$clanId", clanId);
            command.Parameters.AddWithValue("$accountId", accountId);
            command.ExecuteNonQuery();
        }

        public ClanMessageInsert InsertMessage(long clanId, long accountId, long clientMessageId, string text)
        {
            ClanMessageRow existing = FindMessageByClientId(clanId, accountId, clientMessageId);
            if (existing != null)
            {
                return new ClanMessageInsert { Row = existing, Created = false };
            }
            using (SqliteCommand command = Command(@"
INSERT INTO clan_messages (clan_id, account_id, client_message_id, text, created_at)
VALUES ($clanId, $accountId, $clientMessageId, $text, $createdAt)"))
            {
                command.Parameters.AddWithValue("$clanId", clanId);
                command.Parameters.AddWithValue("$accountId", accountId);
                command.Parameters.AddWithValue("$clientMessageId", unchecked((long)clientMessageId));
                command.Parameters.AddWithValue("$text", text);
                command.Parameters.AddWithValue("$createdAt", NowSeconds);
                command.ExecuteNonQuery();
            }
            long id;
            using (SqliteCommand idCommand = Command("SELECT last_insert_rowid()"))
            {
                id = Convert.ToInt64(idCommand.ExecuteScalar());
            }
            ClanMessageRow row = new ClanMessageRow
            {
                Id = id,
                ClanId = clanId,
                AccountId = accountId,
                Name = GetDisplayName(accountId),
                Text = text,
                CreatedAt = NowSeconds
            };
            return new ClanMessageInsert { Row = row, Created = true };
        }

        public void BumpSocialRevision(long accountId)
        {
            using SqliteCommand command = Command(
                "UPDATE accounts SET social_revision = social_revision + 1 WHERE id = $accountId");
            command.Parameters.AddWithValue("$accountId", accountId);
            command.ExecuteNonQuery();
        }

        public void BumpRevisionAndSocial(long accountId)
        {
            using SqliteCommand command = Command(@"
UPDATE accounts SET revision = revision + 1, social_revision = social_revision + 1 WHERE id = $accountId");
            command.Parameters.AddWithValue("$accountId", accountId);
            command.ExecuteNonQuery();
        }

        public void BumpRevision(long accountId)
        {
            using SqliteCommand command = Command(
                "UPDATE accounts SET revision = revision + 1 WHERE id = $accountId");
            command.Parameters.AddWithValue("$accountId", accountId);
            command.ExecuteNonQuery();
        }

        public void BumpSocialRevisionForClan(long clanId)
        {
            using SqliteCommand command = Command(@"
UPDATE accounts SET social_revision = social_revision + 1
WHERE id IN (SELECT account_id FROM clan_members WHERE clan_id = $clanId)");
            command.Parameters.AddWithValue("$clanId", clanId);
            command.ExecuteNonQuery();
        }

        private ClanMessageRow FindMessageByClientId(long clanId, long accountId, long clientMessageId)
        {
            using SqliteCommand command = Command(@"
SELECT m.id, m.clan_id, m.account_id, a.display_name, m.text, m.created_at
FROM clan_messages m
JOIN accounts a ON a.id = m.account_id
WHERE m.clan_id = $clanId AND m.account_id = $accountId AND m.client_message_id = $clientMessageId");
            command.Parameters.AddWithValue("$clanId", clanId);
            command.Parameters.AddWithValue("$accountId", accountId);
            command.Parameters.AddWithValue("$clientMessageId", unchecked((long)clientMessageId));
            using SqliteDataReader reader = command.ExecuteReader();
            if (!reader.Read())
            {
                return null;
            }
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

        private void ExecuteForClan(string sql, long clanId)
        {
            using SqliteCommand command = Command(sql);
            command.Parameters.AddWithValue("$clanId", clanId);
            command.ExecuteNonQuery();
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

        private SqliteCommand Command(string sql)
        {
            return SocialStore.CreateCommand(_connection, _transaction, sql);
        }
    }
}
