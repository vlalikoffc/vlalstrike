using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using Vlbs.Protocol;
using Vlbs.Server.Catalog;
using Vlbs.Server.Menu;

namespace Vlbs.Server.Storage
{
    public sealed partial class InventoryStore
    {
        private readonly string _connectionString;
        private readonly StarterLoadout _starter;
        private readonly Action<string> _log;

        public InventoryStore(string databasePath, StarterLoadout starter = null, Action<string> log = null)
        {
            _connectionString = SqliteDatabase.BuildConnectionString(databasePath);
            _starter = starter ?? StarterDefaults.Create();
            _log = log;
        }

        public MenuOutcome Execute(long accountId, ulong requestId, byte action, Func<MenuState, MenuOutcome> apply)
        {
            if (apply == null)
            {
                throw new ArgumentNullException(nameof(apply));
            }
            using SqliteConnection connection = Open();
            using SqliteTransaction transaction = connection.BeginTransaction(deferred: false);
            try
            {
                MenuOutcome cached = TryReadReceipt(connection, transaction, accountId, requestId);
                if (cached != null)
                {
                    transaction.Commit();
                    return cached;
                }
                MenuState state = LoadState(connection, transaction, accountId);
                MenuOutcome outcome = apply(state);
                if (outcome == null)
                {
                    throw new InvalidOperationException("Menu apply returned no outcome");
                }
                long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                if (outcome.Ok)
                {
                    SaveState(connection, transaction, accountId, state, now);
                }
                InsertReceipt(connection, transaction, accountId, requestId, action, outcome, now);
                transaction.Commit();
                return outcome;
            }
            catch (Exception exception)
            {
                try
                {
                    transaction.Rollback();
                }
                catch (InvalidOperationException)
                {
                    // Транзакция могла быть уже откатана SQLite при ошибке команды.
                }
                _log?.Invoke("menu execute failed (account " + accountId + ", action " + action + "): "
                    + exception.GetType().Name + ": " + exception.Message);
                return new MenuOutcome { Ok = false, ErrorCode = VlbsErrorCode.Internal };
            }
        }

        public void GrantStarterSet(long accountId)
        {
            using SqliteConnection connection = Open();
            using SqliteTransaction transaction = connection.BeginTransaction(deferred: false);
            GrantStarterSet(connection, transaction, accountId, _starter);
            transaction.Commit();
        }

        public int BackfillExisting(int starterMoney, int starterGold)
        {
            if (starterMoney < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(starterMoney));
            }
            if (starterGold < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(starterGold));
            }
            using SqliteConnection connection = Open();
            using SqliteTransaction transaction = connection.BeginTransaction(deferred: false);
            List<long> accountIds = ReadAccountsWithoutStarter(connection, transaction);
            foreach (long accountId in accountIds)
            {
                UpdateBalances(connection, transaction, accountId, starterMoney, starterGold);
                GrantStarterSet(connection, transaction, accountId, _starter);
            }
            transaction.Commit();
            return accountIds.Count;
        }

        public int PurgeReceipts(long olderThanUnix)
        {
            using SqliteConnection connection = Open();
            using SqliteTransaction transaction = connection.BeginTransaction(deferred: false);
            int deleted = DeleteReceipts(connection, transaction, "menu_receipts", olderThanUnix);
            deleted += DeleteReceipts(connection, transaction, "social_receipts", olderThanUnix);
            transaction.Commit();
            return deleted;
        }

        internal static void GrantStarterSet(
            SqliteConnection connection,
            SqliteTransaction transaction,
            long accountId,
            StarterLoadout starter)
        {
            if (starter == null)
            {
                throw new ArgumentNullException(nameof(starter));
            }
            if (IsStarterGranted(connection, transaction, accountId))
            {
                return;
            }
            GrantWeapons(connection, transaction, accountId, starter.Weapons);
            GrantPlayerSkins(connection, transaction, accountId, 0, starter.Head);
            GrantPlayerSkins(connection, transaction, accountId, 1, starter.Body);
            GrantPlayerSkins(connection, transaction, accountId, 2, starter.Legs);
            using (SqliteCommand selections = CreateCommand(connection, transaction, @"
INSERT OR IGNORE INTO account_selections (account_id, rifle, pistol, knife, head, body, legs)
VALUES ($accountId, 12, 3, 4, 0, 0, 0);"))
            {
                selections.Parameters.AddWithValue("$accountId", accountId);
                selections.ExecuteNonQuery();
            }
            using SqliteCommand update = CreateCommand(connection, transaction,
                "UPDATE accounts SET starter_granted = 1, revision = revision + 1 WHERE id = $accountId");
            update.Parameters.AddWithValue("$accountId", accountId);
            update.ExecuteNonQuery();
        }

        private static bool IsStarterGranted(SqliteConnection connection, SqliteTransaction transaction, long accountId)
        {
            using SqliteCommand command = CreateCommand(connection, transaction,
                "SELECT starter_granted FROM accounts WHERE id = $accountId");
            command.Parameters.AddWithValue("$accountId", accountId);
            object value = command.ExecuteScalar();
            if (value == null)
            {
                throw new InvalidOperationException("Account " + accountId + " not found");
            }
            return Convert.ToInt64(value) != 0;
        }

        private static void GrantWeapons(
            SqliteConnection connection,
            SqliteTransaction transaction,
            long accountId,
            List<int> weaponIds)
        {
            if (weaponIds == null || weaponIds.Count == 0)
            {
                return;
            }
            using SqliteCommand command = CreateCommand(connection, transaction, @"
INSERT OR IGNORE INTO account_weapons (account_id, weapon_id, owned, selected_skin, last_skin)
VALUES ($accountId, $weaponId, 1, 0, 0);");
            command.Parameters.AddWithValue("$accountId", accountId);
            SqliteParameter weaponParameter = command.Parameters.Add("$weaponId", SqliteType.Integer);
            foreach (int weaponId in weaponIds)
            {
                weaponParameter.Value = weaponId;
                command.ExecuteNonQuery();
            }
        }

        private static void GrantPlayerSkins(
            SqliteConnection connection,
            SqliteTransaction transaction,
            long accountId,
            int part,
            List<int> skinIds)
        {
            if (skinIds == null || skinIds.Count == 0)
            {
                return;
            }
            using SqliteCommand command = CreateCommand(connection, transaction, @"
INSERT OR IGNORE INTO account_player_skins (account_id, part, skin_id)
VALUES ($accountId, $part, $skinId);");
            command.Parameters.AddWithValue("$accountId", accountId);
            command.Parameters.AddWithValue("$part", part);
            SqliteParameter skinParameter = command.Parameters.Add("$skinId", SqliteType.Integer);
            foreach (int skinId in skinIds)
            {
                skinParameter.Value = skinId;
                command.ExecuteNonQuery();
            }
        }

        private static List<long> ReadAccountsWithoutStarter(SqliteConnection connection, SqliteTransaction transaction)
        {
            List<long> accountIds = new List<long>();
            using SqliteCommand command = CreateCommand(connection, transaction,
                "SELECT id FROM accounts WHERE starter_granted = 0 ORDER BY id");
            using SqliteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                accountIds.Add(reader.GetInt64(0));
            }
            return accountIds;
        }

        private static void UpdateBalances(
            SqliteConnection connection,
            SqliteTransaction transaction,
            long accountId,
            int starterMoney,
            int starterGold)
        {
            using SqliteCommand command = CreateCommand(connection, transaction,
                "UPDATE accounts SET money = MAX(money, $money), gold = MAX(gold, $gold) WHERE id = $accountId");
            command.Parameters.AddWithValue("$money", starterMoney);
            command.Parameters.AddWithValue("$gold", starterGold);
            command.Parameters.AddWithValue("$accountId", accountId);
            command.ExecuteNonQuery();
        }

        private static int DeleteReceipts(
            SqliteConnection connection,
            SqliteTransaction transaction,
            string table,
            long olderThanUnix)
        {
            using SqliteCommand command = CreateCommand(connection, transaction,
                "DELETE FROM " + table + " WHERE created_at < $olderThan");
            command.Parameters.AddWithValue("$olderThan", olderThanUnix);
            return command.ExecuteNonQuery();
        }

        private static MenuOutcome TryReadReceipt(
            SqliteConnection connection,
            SqliteTransaction transaction,
            long accountId,
            ulong requestId)
        {
            using SqliteCommand command = CreateCommand(connection, transaction,
                "SELECT outcome FROM menu_receipts WHERE account_id = $accountId AND request_id = $requestId");
            command.Parameters.AddWithValue("$accountId", accountId);
            command.Parameters.AddWithValue("$requestId", unchecked((long)requestId));
            object value = command.ExecuteScalar();
            if (value == null || value == DBNull.Value)
            {
                return null;
            }
            return MenuOutcome.FromBytes((byte[])value);
        }

        private static void InsertReceipt(
            SqliteConnection connection,
            SqliteTransaction transaction,
            long accountId,
            ulong requestId,
            byte action,
            MenuOutcome outcome,
            long now)
        {
            using SqliteCommand command = CreateCommand(connection, transaction, @"
INSERT INTO menu_receipts (account_id, request_id, action, outcome, created_at)
VALUES ($accountId, $requestId, $action, $outcome, $createdAt);");
            command.Parameters.AddWithValue("$accountId", accountId);
            command.Parameters.AddWithValue("$requestId", unchecked((long)requestId));
            command.Parameters.AddWithValue("$action", action);
            command.Parameters.AddWithValue("$outcome", outcome.ToBytes());
            command.Parameters.AddWithValue("$createdAt", now);
            command.ExecuteNonQuery();
        }

        private SqliteConnection Open()
        {
            return SqliteDatabase.Open(_connectionString);
        }

        private static SqliteCommand CreateCommand(SqliteConnection connection, SqliteTransaction transaction, string sql)
        {
            SqliteCommand command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = sql;
            return command;
        }
    }
}
