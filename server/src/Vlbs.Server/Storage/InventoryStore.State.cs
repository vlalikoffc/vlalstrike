using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using Vlbs.Server.Menu;

namespace Vlbs.Server.Storage
{
    public sealed partial class InventoryStore
    {
        public MenuState LoadState(long accountId)
        {
            using SqliteConnection connection = Open();
            return LoadState(connection, null, accountId);
        }

        private static MenuState LoadState(SqliteConnection connection, SqliteTransaction transaction, long accountId)
        {
            AccountMenuMetaRow meta = ReadMeta(connection, transaction, accountId);
            MenuState state = new MenuState
            {
                DisplayName = meta.DisplayName,
                Money = meta.Money,
                Gold = meta.Gold,
                Xp = meta.Xp,
                Level = meta.Level,
                Revision = meta.Revision,
                LastNameChangeAt = meta.LastNameChangeAt
            };
            foreach (AccountWeaponRow row in ReadWeapons(connection, transaction, accountId))
            {
                state.Weapons.Add(new MenuWeapon
                {
                    Id = row.WeaponId,
                    Owned = row.Owned,
                    SelectedSkin = row.SelectedSkin,
                    LastSkin = row.LastSkin
                });
            }
            foreach (AccountWeaponSkinRow row in ReadWeaponSkins(connection, transaction, accountId))
            {
                state.OwnedSkins.Add(new MenuWeaponSkin
                {
                    WeaponId = row.WeaponId,
                    SkinId = row.SkinId,
                    Firestat = row.Firestat,
                    AcquiredAt = row.AcquiredAt
                });
            }
            foreach (AccountWeaponStickerRow row in ReadWeaponStickers(connection, transaction, accountId))
            {
                state.WeaponStickers.Add(new MenuWeaponSticker
                {
                    WeaponId = row.WeaponId,
                    SkinId = row.SkinId,
                    Slot = row.Slot,
                    StickerId = row.StickerId
                });
            }
            foreach (AccountStickerRow row in ReadStickers(connection, transaction, accountId))
            {
                state.Stickers.Add(new MenuSticker { Id = row.StickerId, Count = row.Count });
            }
            foreach (AccountPlayerSkinRow row in ReadPlayerSkins(connection, transaction, accountId))
            {
                if (!state.PlayerSkins.TryGetValue(row.Part, out List<int> skins))
                {
                    skins = new List<int>();
                    state.PlayerSkins[row.Part] = skins;
                }
                skins.Add(row.SkinId);
            }
            AccountSelectionsRow selections = ReadSelections(connection, transaction, accountId);
            if (selections != null)
            {
                state.Selections = new MenuSelections
                {
                    Rifle = selections.Rifle,
                    Pistol = selections.Pistol,
                    Knife = selections.Knife,
                    Head = selections.Head,
                    Body = selections.Body,
                    Legs = selections.Legs
                };
            }
            AccountRewardRow reward = ReadReward(connection, transaction, accountId);
            state.LastAdAt = reward == null ? 0 : reward.LastAdAt;
            return state;
        }

        private static AccountMenuMetaRow ReadMeta(SqliteConnection connection, SqliteTransaction transaction, long accountId)
        {
            using SqliteCommand command = CreateCommand(connection, transaction, @"
SELECT display_name, money, gold, xp, level, revision, last_name_change_at
FROM accounts WHERE id = $accountId");
            command.Parameters.AddWithValue("$accountId", accountId);
            using SqliteDataReader reader = command.ExecuteReader();
            if (!reader.Read())
            {
                throw new InvalidOperationException("Account " + accountId + " not found");
            }
            return new AccountMenuMetaRow
            {
                AccountId = accountId,
                DisplayName = reader.GetString(0),
                Money = reader.GetInt64(1),
                Gold = reader.GetInt64(2),
                Xp = reader.GetInt64(3),
                Level = reader.GetInt32(4),
                Revision = reader.GetInt64(5),
                LastNameChangeAt = reader.GetInt64(6)
            };
        }

        private static List<AccountWeaponRow> ReadWeapons(SqliteConnection connection, SqliteTransaction transaction, long accountId)
        {
            List<AccountWeaponRow> rows = new List<AccountWeaponRow>();
            using SqliteCommand command = CreateCommand(connection, transaction, @"
SELECT weapon_id, owned, selected_skin, last_skin
FROM account_weapons WHERE account_id = $accountId ORDER BY weapon_id");
            command.Parameters.AddWithValue("$accountId", accountId);
            using SqliteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                rows.Add(new AccountWeaponRow
                {
                    AccountId = accountId,
                    WeaponId = reader.GetInt32(0),
                    Owned = reader.GetInt64(1) != 0,
                    SelectedSkin = reader.GetInt32(2),
                    LastSkin = reader.GetInt32(3)
                });
            }
            return rows;
        }

        private static List<AccountWeaponSkinRow> ReadWeaponSkins(SqliteConnection connection, SqliteTransaction transaction, long accountId)
        {
            List<AccountWeaponSkinRow> rows = new List<AccountWeaponSkinRow>();
            using SqliteCommand command = CreateCommand(connection, transaction, @"
SELECT weapon_id, skin_id, firestat, acquired_at
FROM account_weapon_skins WHERE account_id = $accountId ORDER BY weapon_id, skin_id");
            command.Parameters.AddWithValue("$accountId", accountId);
            using SqliteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                rows.Add(new AccountWeaponSkinRow
                {
                    AccountId = accountId,
                    WeaponId = reader.GetInt32(0),
                    SkinId = reader.GetInt32(1),
                    Firestat = reader.GetInt32(2),
                    AcquiredAt = reader.GetInt64(3)
                });
            }
            return rows;
        }

        private static List<AccountWeaponStickerRow> ReadWeaponStickers(SqliteConnection connection, SqliteTransaction transaction, long accountId)
        {
            List<AccountWeaponStickerRow> rows = new List<AccountWeaponStickerRow>();
            using SqliteCommand command = CreateCommand(connection, transaction, @"
SELECT weapon_id, skin_id, slot, sticker_id
FROM account_weapon_stickers WHERE account_id = $accountId ORDER BY weapon_id, skin_id, slot");
            command.Parameters.AddWithValue("$accountId", accountId);
            using SqliteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                rows.Add(new AccountWeaponStickerRow
                {
                    AccountId = accountId,
                    WeaponId = reader.GetInt32(0),
                    SkinId = reader.GetInt32(1),
                    Slot = reader.GetInt32(2),
                    StickerId = reader.GetInt32(3)
                });
            }
            return rows;
        }

        private static List<AccountStickerRow> ReadStickers(SqliteConnection connection, SqliteTransaction transaction, long accountId)
        {
            List<AccountStickerRow> rows = new List<AccountStickerRow>();
            using SqliteCommand command = CreateCommand(connection, transaction, @"
SELECT sticker_id, count FROM account_stickers WHERE account_id = $accountId ORDER BY sticker_id");
            command.Parameters.AddWithValue("$accountId", accountId);
            using SqliteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                rows.Add(new AccountStickerRow
                {
                    AccountId = accountId,
                    StickerId = reader.GetInt32(0),
                    Count = reader.GetInt32(1)
                });
            }
            return rows;
        }

        private static List<AccountPlayerSkinRow> ReadPlayerSkins(SqliteConnection connection, SqliteTransaction transaction, long accountId)
        {
            List<AccountPlayerSkinRow> rows = new List<AccountPlayerSkinRow>();
            using SqliteCommand command = CreateCommand(connection, transaction, @"
SELECT part, skin_id FROM account_player_skins WHERE account_id = $accountId ORDER BY part, skin_id");
            command.Parameters.AddWithValue("$accountId", accountId);
            using SqliteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                rows.Add(new AccountPlayerSkinRow
                {
                    AccountId = accountId,
                    Part = reader.GetInt32(0),
                    SkinId = reader.GetInt32(1)
                });
            }
            return rows;
        }

        private static AccountSelectionsRow ReadSelections(SqliteConnection connection, SqliteTransaction transaction, long accountId)
        {
            using SqliteCommand command = CreateCommand(connection, transaction, @"
SELECT rifle, pistol, knife, head, body, legs FROM account_selections WHERE account_id = $accountId");
            command.Parameters.AddWithValue("$accountId", accountId);
            using SqliteDataReader reader = command.ExecuteReader();
            if (!reader.Read())
            {
                return null;
            }
            return new AccountSelectionsRow
            {
                AccountId = accountId,
                Rifle = reader.GetInt32(0),
                Pistol = reader.GetInt32(1),
                Knife = reader.GetInt32(2),
                Head = reader.GetInt32(3),
                Body = reader.GetInt32(4),
                Legs = reader.GetInt32(5)
            };
        }

        private static AccountRewardRow ReadReward(SqliteConnection connection, SqliteTransaction transaction, long accountId)
        {
            using SqliteCommand command = CreateCommand(connection, transaction,
                "SELECT last_ad_at FROM account_rewards WHERE account_id = $accountId");
            command.Parameters.AddWithValue("$accountId", accountId);
            using SqliteDataReader reader = command.ExecuteReader();
            if (!reader.Read())
            {
                return null;
            }
            return new AccountRewardRow { AccountId = accountId, LastAdAt = reader.GetInt64(0) };
        }
    }
}
