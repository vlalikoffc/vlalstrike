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
            return state.Weapons
                .OrderBy(weapon => weapon.Id)
                .Select(weapon => BuildWeapon(state, weapon))
                .ToArray();
        }

        private static VlbsWeaponState BuildWeapon(MenuState state, MenuWeapon weapon)
        {
            MenuWeaponSkin[] skins = state.OwnedSkins
                .Where(skin => skin.WeaponId == weapon.Id)
                .OrderBy(skin => skin.SkinId)
                .ToArray();
            return new VlbsWeaponState
            {
                Id = weapon.Id,
                Owned = weapon.Owned,
                Skin = weapon.SelectedSkin,
                LastSkin = weapon.LastSkin,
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
