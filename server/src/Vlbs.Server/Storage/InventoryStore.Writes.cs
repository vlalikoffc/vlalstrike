using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using Vlbs.Server.Menu;

namespace Vlbs.Server.Storage
{
    public sealed partial class InventoryStore
    {
        private static void SaveState(
            SqliteConnection connection,
            SqliteTransaction transaction,
            long accountId,
            MenuState state,
            long now)
        {
            UpdateAccount(connection, transaction, accountId, state);
            ReplaceWeapons(connection, transaction, accountId, state.Weapons);
            ReplaceWeaponSkins(connection, transaction, accountId, state.OwnedSkins, now);
            ReplaceWeaponStickers(connection, transaction, accountId, state.WeaponStickers);
            ReplaceStickers(connection, transaction, accountId, state.Stickers);
            ReplacePlayerSkins(connection, transaction, accountId, state.PlayerSkins);
            SaveSelections(connection, transaction, accountId, state.Selections);
            if (state.LastAdAt > 0)
            {
                SaveReward(connection, transaction, accountId, state.LastAdAt);
            }
        }

        private static void UpdateAccount(SqliteConnection connection, SqliteTransaction transaction, long accountId, MenuState state)
        {
            using SqliteCommand command = CreateCommand(connection, transaction, @"
UPDATE accounts
SET display_name = $displayName, money = $money, gold = $gold, xp = $xp, level = $level,
    last_name_change_at = $lastNameChangeAt, revision = revision + 1
WHERE id = $accountId");
            command.Parameters.AddWithValue("$displayName", state.DisplayName);
            command.Parameters.AddWithValue("$money", state.Money);
            command.Parameters.AddWithValue("$gold", state.Gold);
            command.Parameters.AddWithValue("$xp", state.Xp);
            command.Parameters.AddWithValue("$level", state.Level);
            command.Parameters.AddWithValue("$lastNameChangeAt", state.LastNameChangeAt);
            command.Parameters.AddWithValue("$accountId", accountId);
            command.ExecuteNonQuery();
        }

        private static void ReplaceWeapons(SqliteConnection connection, SqliteTransaction transaction, long accountId, List<MenuWeapon> weapons)
        {
            DeleteAccountRows(connection, transaction, "account_weapons", accountId);
            if (weapons == null)
            {
                return;
            }
            using SqliteCommand command = CreateCommand(connection, transaction, @"
INSERT INTO account_weapons (account_id, weapon_id, owned, selected_skin, last_skin)
VALUES ($accountId, $weaponId, $owned, $selectedSkin, $lastSkin);");
            command.Parameters.AddWithValue("$accountId", accountId);
            SqliteParameter weaponId = command.Parameters.Add("$weaponId", SqliteType.Integer);
            SqliteParameter owned = command.Parameters.Add("$owned", SqliteType.Integer);
            SqliteParameter selectedSkin = command.Parameters.Add("$selectedSkin", SqliteType.Integer);
            SqliteParameter lastSkin = command.Parameters.Add("$lastSkin", SqliteType.Integer);
            foreach (MenuWeapon weapon in weapons)
            {
                weaponId.Value = weapon.Id;
                owned.Value = weapon.Owned ? 1 : 0;
                selectedSkin.Value = weapon.SelectedSkin;
                lastSkin.Value = weapon.LastSkin;
                command.ExecuteNonQuery();
            }
        }

        private static void ReplaceWeaponSkins(
            SqliteConnection connection,
            SqliteTransaction transaction,
            long accountId,
            List<MenuWeaponSkin> skins,
            long now)
        {
            DeleteAccountRows(connection, transaction, "account_weapon_skins", accountId);
            if (skins == null)
            {
                return;
            }
            using SqliteCommand command = CreateCommand(connection, transaction, @"
INSERT INTO account_weapon_skins (account_id, weapon_id, skin_id, firestat, acquired_at)
VALUES ($accountId, $weaponId, $skinId, $firestat, $acquiredAt);");
            command.Parameters.AddWithValue("$accountId", accountId);
            SqliteParameter weaponId = command.Parameters.Add("$weaponId", SqliteType.Integer);
            SqliteParameter skinId = command.Parameters.Add("$skinId", SqliteType.Integer);
            SqliteParameter firestat = command.Parameters.Add("$firestat", SqliteType.Integer);
            SqliteParameter acquiredAt = command.Parameters.Add("$acquiredAt", SqliteType.Integer);
            foreach (MenuWeaponSkin skin in skins)
            {
                weaponId.Value = skin.WeaponId;
                skinId.Value = skin.SkinId;
                firestat.Value = skin.Firestat;
                acquiredAt.Value = skin.AcquiredAt > 0 ? skin.AcquiredAt : now;
                command.ExecuteNonQuery();
            }
        }

        private static void ReplaceWeaponStickers(
            SqliteConnection connection,
            SqliteTransaction transaction,
            long accountId,
            List<MenuWeaponSticker> stickers)
        {
            DeleteAccountRows(connection, transaction, "account_weapon_stickers", accountId);
            if (stickers == null)
            {
                return;
            }
            using SqliteCommand command = CreateCommand(connection, transaction, @"
INSERT INTO account_weapon_stickers (account_id, weapon_id, skin_id, slot, sticker_id)
VALUES ($accountId, $weaponId, $skinId, $slot, $stickerId);");
            command.Parameters.AddWithValue("$accountId", accountId);
            SqliteParameter weaponId = command.Parameters.Add("$weaponId", SqliteType.Integer);
            SqliteParameter skinId = command.Parameters.Add("$skinId", SqliteType.Integer);
            SqliteParameter slot = command.Parameters.Add("$slot", SqliteType.Integer);
            SqliteParameter stickerId = command.Parameters.Add("$stickerId", SqliteType.Integer);
            foreach (MenuWeaponSticker sticker in stickers)
            {
                weaponId.Value = sticker.WeaponId;
                skinId.Value = sticker.SkinId;
                slot.Value = sticker.Slot;
                stickerId.Value = sticker.StickerId;
                command.ExecuteNonQuery();
            }
        }

        private static void ReplaceStickers(
            SqliteConnection connection,
            SqliteTransaction transaction,
            long accountId,
            List<MenuSticker> stickers)
        {
            DeleteAccountRows(connection, transaction, "account_stickers", accountId);
            if (stickers == null)
            {
                return;
            }
            using SqliteCommand command = CreateCommand(connection, transaction, @"
INSERT INTO account_stickers (account_id, sticker_id, count) VALUES ($accountId, $stickerId, $count);");
            command.Parameters.AddWithValue("$accountId", accountId);
            SqliteParameter stickerId = command.Parameters.Add("$stickerId", SqliteType.Integer);
            SqliteParameter count = command.Parameters.Add("$count", SqliteType.Integer);
            foreach (MenuSticker sticker in stickers)
            {
                stickerId.Value = sticker.Id;
                count.Value = sticker.Count;
                command.ExecuteNonQuery();
            }
        }

        private static void ReplacePlayerSkins(
            SqliteConnection connection,
            SqliteTransaction transaction,
            long accountId,
            Dictionary<int, List<int>> playerSkins)
        {
            DeleteAccountRows(connection, transaction, "account_player_skins", accountId);
            if (playerSkins == null)
            {
                return;
            }
            using SqliteCommand command = CreateCommand(connection, transaction, @"
INSERT INTO account_player_skins (account_id, part, skin_id) VALUES ($accountId, $part, $skinId);");
            command.Parameters.AddWithValue("$accountId", accountId);
            SqliteParameter part = command.Parameters.Add("$part", SqliteType.Integer);
            SqliteParameter skinId = command.Parameters.Add("$skinId", SqliteType.Integer);
            foreach (KeyValuePair<int, List<int>> entry in playerSkins)
            {
                if (entry.Value == null)
                {
                    continue;
                }
                part.Value = entry.Key;
                foreach (int id in entry.Value)
                {
                    skinId.Value = id;
                    command.ExecuteNonQuery();
                }
            }
        }

        private static void SaveSelections(SqliteConnection connection, SqliteTransaction transaction, long accountId, MenuSelections selections)
        {
            if (selections == null)
            {
                return;
            }
            using SqliteCommand command = CreateCommand(connection, transaction, @"
INSERT INTO account_selections (account_id, rifle, pistol, knife, head, body, legs)
VALUES ($accountId, $rifle, $pistol, $knife, $head, $body, $legs)
ON CONFLICT(account_id) DO UPDATE SET
    rifle = excluded.rifle, pistol = excluded.pistol, knife = excluded.knife,
    head = excluded.head, body = excluded.body, legs = excluded.legs;");
            command.Parameters.AddWithValue("$accountId", accountId);
            command.Parameters.AddWithValue("$rifle", selections.Rifle);
            command.Parameters.AddWithValue("$pistol", selections.Pistol);
            command.Parameters.AddWithValue("$knife", selections.Knife);
            command.Parameters.AddWithValue("$head", selections.Head);
            command.Parameters.AddWithValue("$body", selections.Body);
            command.Parameters.AddWithValue("$legs", selections.Legs);
            command.ExecuteNonQuery();
        }

        private static void SaveReward(SqliteConnection connection, SqliteTransaction transaction, long accountId, long lastAdAt)
        {
            using SqliteCommand command = CreateCommand(connection, transaction, @"
INSERT INTO account_rewards (account_id, last_ad_at) VALUES ($accountId, $lastAdAt)
ON CONFLICT(account_id) DO UPDATE SET last_ad_at = excluded.last_ad_at;");
            command.Parameters.AddWithValue("$accountId", accountId);
            command.Parameters.AddWithValue("$lastAdAt", lastAdAt);
            command.ExecuteNonQuery();
        }

        private static void DeleteAccountRows(SqliteConnection connection, SqliteTransaction transaction, string table, long accountId)
        {
            using SqliteCommand command = CreateCommand(connection, transaction,
                "DELETE FROM " + table + " WHERE account_id = $accountId");
            command.Parameters.AddWithValue("$accountId", accountId);
            command.ExecuteNonQuery();
        }
    }
}
