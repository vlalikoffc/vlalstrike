using System;
using Microsoft.Data.Sqlite;

namespace Vlbs.Server.Storage
{
    public static class Migrations
    {
        public const int LatestVersion = 2;

        public static void Apply(SqliteConnection connection)
        {
            if (connection == null)
            {
                throw new ArgumentNullException(nameof(connection));
            }
            int version = GetUserVersion(connection);
            if (version < 1)
            {
                ApplyStep(connection, 1, ApplyMenuSchema);
            }
            if (version < 2)
            {
                ApplyStep(connection, 2, ApplySocialSchema);
            }
        }

        public static int GetUserVersion(SqliteConnection connection)
        {
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = "PRAGMA user_version;";
            return Convert.ToInt32(command.ExecuteScalar());
        }

        private static void ApplyStep(SqliteConnection connection, int version, Action<SqliteConnection, SqliteTransaction> step)
        {
            using SqliteTransaction transaction = connection.BeginTransaction(deferred: false);
            step(connection, transaction);
            using SqliteCommand command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = "PRAGMA user_version = " + version;
            command.ExecuteNonQuery();
            transaction.Commit();
        }

        private static void ApplyMenuSchema(SqliteConnection connection, SqliteTransaction transaction)
        {
            AddColumnIfMissing(connection, transaction, "accounts", "revision", "INTEGER NOT NULL DEFAULT 0");
            AddColumnIfMissing(connection, transaction, "accounts", "starter_granted", "INTEGER NOT NULL DEFAULT 0");
            AddColumnIfMissing(connection, transaction, "accounts", "last_name_change_at", "INTEGER NOT NULL DEFAULT 0");
            AddColumnIfMissing(connection, transaction, "accounts", "last_seen_at", "INTEGER NOT NULL DEFAULT 0");
            AddColumnIfMissing(connection, transaction, "accounts", "social_revision", "INTEGER NOT NULL DEFAULT 0");
            Execute(connection, transaction, @"
CREATE TABLE IF NOT EXISTS account_weapons (
    account_id INTEGER NOT NULL REFERENCES accounts(id) ON DELETE CASCADE,
    weapon_id INTEGER NOT NULL,
    owned INTEGER NOT NULL DEFAULT 0,
    selected_skin INTEGER NOT NULL DEFAULT 0,
    last_skin INTEGER NOT NULL DEFAULT 0,
    PRIMARY KEY (account_id, weapon_id)
);
CREATE TABLE IF NOT EXISTS account_weapon_skins (
    account_id INTEGER NOT NULL REFERENCES accounts(id) ON DELETE CASCADE,
    weapon_id INTEGER NOT NULL,
    skin_id INTEGER NOT NULL,
    firestat INTEGER NOT NULL DEFAULT 0,
    acquired_at INTEGER NOT NULL,
    PRIMARY KEY (account_id, weapon_id, skin_id)
);
CREATE TABLE IF NOT EXISTS account_weapon_stickers (
    account_id INTEGER NOT NULL REFERENCES accounts(id) ON DELETE CASCADE,
    weapon_id INTEGER NOT NULL,
    skin_id INTEGER NOT NULL,
    slot INTEGER NOT NULL,
    sticker_id INTEGER NOT NULL,
    PRIMARY KEY (account_id, weapon_id, skin_id, slot)
);
CREATE TABLE IF NOT EXISTS account_stickers (
    account_id INTEGER NOT NULL REFERENCES accounts(id) ON DELETE CASCADE,
    sticker_id INTEGER NOT NULL,
    count INTEGER NOT NULL DEFAULT 0,
    PRIMARY KEY (account_id, sticker_id)
);
CREATE TABLE IF NOT EXISTS account_player_skins (
    account_id INTEGER NOT NULL REFERENCES accounts(id) ON DELETE CASCADE,
    part INTEGER NOT NULL,
    skin_id INTEGER NOT NULL,
    PRIMARY KEY (account_id, part, skin_id)
);
CREATE TABLE IF NOT EXISTS account_selections (
    account_id INTEGER PRIMARY KEY REFERENCES accounts(id) ON DELETE CASCADE,
    rifle INTEGER NOT NULL DEFAULT 12,
    pistol INTEGER NOT NULL DEFAULT 3,
    knife INTEGER NOT NULL DEFAULT 4,
    head INTEGER NOT NULL DEFAULT 0,
    body INTEGER NOT NULL DEFAULT 0,
    legs INTEGER NOT NULL DEFAULT 0
);
CREATE TABLE IF NOT EXISTS menu_receipts (
    account_id INTEGER NOT NULL,
    request_id INTEGER NOT NULL,
    action INTEGER NOT NULL,
    outcome BLOB NOT NULL,
    created_at INTEGER NOT NULL,
    PRIMARY KEY (account_id, request_id)
);
CREATE TABLE IF NOT EXISTS account_rewards (
    account_id INTEGER PRIMARY KEY REFERENCES accounts(id) ON DELETE CASCADE,
    last_ad_at INTEGER NOT NULL DEFAULT 0
);");
        }

        private static void ApplySocialSchema(SqliteConnection connection, SqliteTransaction transaction)
        {
            Execute(connection, transaction, @"
CREATE TABLE IF NOT EXISTS chat_messages (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    account_id INTEGER NOT NULL REFERENCES accounts(id) ON DELETE CASCADE,
    display_name TEXT NOT NULL,
    text TEXT NOT NULL,
    created_at INTEGER NOT NULL
);
CREATE INDEX IF NOT EXISTS ix_chat_messages_created ON chat_messages(created_at);
CREATE TABLE IF NOT EXISTS account_friends (
    account_id INTEGER NOT NULL REFERENCES accounts(id) ON DELETE CASCADE,
    friend_id INTEGER NOT NULL REFERENCES accounts(id) ON DELETE CASCADE,
    created_at INTEGER NOT NULL,
    PRIMARY KEY (account_id, friend_id),
    CHECK (account_id < friend_id)
);
CREATE INDEX IF NOT EXISTS ix_friends_friend ON account_friends(friend_id);
CREATE TABLE IF NOT EXISTS friend_requests (
    from_id INTEGER NOT NULL REFERENCES accounts(id) ON DELETE CASCADE,
    to_id INTEGER NOT NULL REFERENCES accounts(id) ON DELETE CASCADE,
    created_at INTEGER NOT NULL,
    PRIMARY KEY (from_id, to_id),
    CHECK (from_id <> to_id)
);
CREATE INDEX IF NOT EXISTS ix_friend_requests_inbox ON friend_requests(to_id);
CREATE TABLE IF NOT EXISTS social_receipts (
    account_id INTEGER NOT NULL,
    request_id INTEGER NOT NULL,
    action INTEGER NOT NULL,
    outcome BLOB NOT NULL,
    created_at INTEGER NOT NULL,
    PRIMARY KEY (account_id, request_id)
);
CREATE TABLE IF NOT EXISTS clans (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    tag TEXT NOT NULL UNIQUE COLLATE NOCASE,
    name TEXT NOT NULL,
    leader_id INTEGER NOT NULL REFERENCES accounts(id),
    created_at INTEGER NOT NULL
);
CREATE TABLE IF NOT EXISTS clan_members (
    clan_id INTEGER NOT NULL REFERENCES clans(id) ON DELETE CASCADE,
    account_id INTEGER NOT NULL UNIQUE REFERENCES accounts(id) ON DELETE CASCADE,
    joined_at INTEGER NOT NULL,
    PRIMARY KEY (clan_id, account_id)
);
CREATE TABLE IF NOT EXISTS clan_invites (
    clan_id INTEGER NOT NULL REFERENCES clans(id) ON DELETE CASCADE,
    account_id INTEGER NOT NULL REFERENCES accounts(id) ON DELETE CASCADE,
    invited_by INTEGER NOT NULL REFERENCES accounts(id),
    created_at INTEGER NOT NULL,
    expires_at INTEGER NOT NULL,
    PRIMARY KEY (clan_id, account_id)
);
CREATE INDEX IF NOT EXISTS ix_clan_invites_target ON clan_invites(account_id);
CREATE TABLE IF NOT EXISTS clan_messages (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    clan_id INTEGER NOT NULL REFERENCES clans(id) ON DELETE CASCADE,
    account_id INTEGER NOT NULL REFERENCES accounts(id),
    client_message_id INTEGER NOT NULL DEFAULT 0,
    text TEXT NOT NULL,
    created_at INTEGER NOT NULL,
    UNIQUE (clan_id, account_id, client_message_id)
);
CREATE INDEX IF NOT EXISTS ix_clan_messages_clan ON clan_messages(clan_id, id);");
        }

        private static void AddColumnIfMissing(
            SqliteConnection connection,
            SqliteTransaction transaction,
            string table,
            string column,
            string definition)
        {
            if (HasColumn(connection, transaction, table, column))
            {
                return;
            }
            Execute(connection, transaction, "ALTER TABLE " + table + " ADD COLUMN " + column + " " + definition + ";");
        }

        private static bool HasColumn(SqliteConnection connection, SqliteTransaction transaction, string table, string column)
        {
            using SqliteCommand command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = "PRAGMA table_info(" + table + ");";
            using SqliteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                if (string.Equals(reader.GetString(1), column, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }

        private static void Execute(SqliteConnection connection, SqliteTransaction transaction, string sql)
        {
            using SqliteCommand command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = sql;
            command.ExecuteNonQuery();
        }
    }
}
