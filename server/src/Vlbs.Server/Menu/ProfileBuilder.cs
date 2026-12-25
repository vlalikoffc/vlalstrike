using System;
using System.Collections.Generic;
using System.Linq;
using Vlbs.Protocol;
using Vlbs.Server.Storage;

namespace Vlbs.Server.Menu
{
    public static class ProfileBuilder
    {
        public static VlbsProfile Build(Account account, MenuState state, string clanTag, int[] friendIds, ulong sessionId)
        {
            if (account == null)
            {
                throw new ArgumentNullException(nameof(account));
            }
            if (state == null)
            {
                throw new ArgumentNullException(nameof(state));
            }
            return new VlbsProfile
            {
                AccountId = account.Id,
                Login = account.Login,
                DisplayName = state.DisplayName ?? account.DisplayName,
                Money = state.Money,
                Gold = state.Gold,
                Xp = state.Xp,
                Level = state.Level,
                Kills = account.Kills,
                Deaths = account.Deaths,
                Headshots = account.Headshots,
                PlayTime = account.PlayTime,
                Revision = unchecked((ulong)state.Revision),
                SelectedRifle = state.Selections.Rifle,
                SelectedPistol = state.Selections.Pistol,
                SelectedKnife = state.Selections.Knife,
                Session = unchecked((int)(sessionId & 0xFFFFFFFFUL)),
                Clan = clanTag ?? string.Empty,
                Friends = friendIds ?? new int[0],
                PlayerSkin = BuildPlayerSkin(state),
                Weapons = BuildWeapons(state),
                WeaponStickers = BuildWeaponStickers(state),
                Stickers = BuildStickers(state)
            };
        }

        private static VlbsPlayerSkin BuildPlayerSkin(MenuState state)
        {
            return new VlbsPlayerSkin
            {
                Head = SortedSkins(state, 0),
                Body = SortedSkins(state, 1),
                Legs = SortedSkins(state, 2),
                SelectHead = state.Selections.Head,
                SelectBody = state.Selections.Body,
                SelectLegs = state.Selections.Legs
            };
        }

        private static int[] SortedSkins(MenuState state, int part)
        {
            List<int> skins;
            if (!state.PlayerSkins.TryGetValue(part, out skins) || skins == null)
            {
                return new int[0];
            }
            return skins.Distinct().OrderBy(id => id).ToArray();
        }

        private static VlbsWeaponState[] BuildWeapons(MenuState state)
        {
            List<int> weaponIds = state.Weapons.Select(weapon => weapon.Id).ToList();
            foreach (MenuWeaponSkin skin in state.OwnedSkins)
            {
                if (!weaponIds.Contains(skin.WeaponId))
                {
                    weaponIds.Add(skin.WeaponId);
                }
            }
            weaponIds.Sort();
            return weaponIds.Select(id => BuildWeapon(state, id)).ToArray();
        }

        private static VlbsWeaponState BuildWeapon(MenuState state, int weaponId)
        {
            MenuWeapon weapon = state.Weapons.FirstOrDefault(entry => entry.Id == weaponId);
            MenuWeaponSkin[] skins = state.OwnedSkins
                .Where(skin => skin.WeaponId == weaponId)
                .OrderBy(skin => skin.SkinId)
                .ToArray();
            return new VlbsWeaponState
            {
                Id = weaponId,
                Owned = weapon != null && weapon.Owned,
                Skin = weapon != null ? weapon.SelectedSkin : 0,
                LastSkin = weapon != null ? weapon.LastSkin : 0,
                OwnedSkins = skins.Select(skin => skin.SkinId).ToArray(),
                FireStats = skins.Select(skin => skin.Firestat).ToArray()
            };
        }

        private static VlbsWeaponSticker[] BuildWeaponStickers(MenuState state)
        {
            return state.WeaponStickers
                .GroupBy(sticker => new { sticker.WeaponId, sticker.SkinId })
                .OrderBy(group => group.Key.WeaponId)
                .ThenBy(group => group.Key.SkinId)
                .Select(group => new VlbsWeaponSticker
                {
                    WeaponId = group.Key.WeaponId,
                    SkinId = group.Key.SkinId,
                    Slots = group
                        .OrderBy(sticker => sticker.Slot)
                        .Select(sticker => new VlbsStickerSlot
                        {
                            Slot = sticker.Slot,
                            StickerId = sticker.StickerId
                        })
                        .ToArray()
                })
                .ToArray();
        }

        private static VlbsStickerCount[] BuildStickers(MenuState state)
        {
            return state.Stickers
                .OrderBy(sticker => sticker.Id)
                .Select(sticker => new VlbsStickerCount { Id = sticker.Id, Count = sticker.Count })
                .ToArray();
        }
    }
}
