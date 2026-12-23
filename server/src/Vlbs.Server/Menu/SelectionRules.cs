using System;
using Vlbs.Protocol;
using Vlbs.Server.Catalog;

namespace Vlbs.Server.Menu
{
    public static class SelectionRules
    {
        public static MenuOutcome SelectWeapon(MenuState state, CatalogData catalog, int weaponId, int slot)
        {
            string requiredType = SlotWeaponType(slot);
            if (requiredType == null)
            {
                return Fail(VlbsErrorCode.BadState);
            }
            WeaponDefinition weapon = CatalogLookup.FindWeapon(catalog, weaponId);
            if (weapon == null)
            {
                return Fail(VlbsErrorCode.ItemNotFound);
            }
            if (!string.Equals(weapon.Type, requiredType, StringComparison.OrdinalIgnoreCase))
            {
                return Fail(VlbsErrorCode.BadState);
            }
            MenuWeapon owned = FindWeapon(state, weaponId);
            if (owned == null || !owned.Owned)
            {
                return Fail(VlbsErrorCode.NotOwned);
            }
            if (slot == 1)
            {
                state.Selections.Knife = weaponId;
            }
            else if (slot == 2)
            {
                state.Selections.Pistol = weaponId;
            }
            else
            {
                state.Selections.Rifle = weaponId;
            }
            return new MenuOutcome { Ok = true };
        }

        public static MenuOutcome SelectWeaponSkin(MenuState state, CatalogData catalog, int weaponId, int skinId)
        {
            if (CatalogLookup.FindWeapon(catalog, weaponId) == null
                || !CatalogLookup.HasWeaponSkin(catalog, weaponId, skinId))
            {
                return Fail(VlbsErrorCode.ItemNotFound);
            }
            MenuWeapon weapon = FindWeapon(state, weaponId);
            if (weapon == null || !weapon.Owned || !OwnsSkin(state, weaponId, skinId))
            {
                return Fail(VlbsErrorCode.NotOwned);
            }
            // Как в клиентском Method01535: старый выбор храним для кнопки возврата.
            weapon.LastSkin = weapon.SelectedSkin;
            weapon.SelectedSkin = skinId;
            return new MenuOutcome { Ok = true };
        }

        public static MenuOutcome SelectPlayerSkin(MenuState state, CatalogData catalog, int part, int skinId)
        {
            if (part < 0 || part > 2)
            {
                return Fail(VlbsErrorCode.BadState);
            }
            if (CatalogLookup.FindPlayerSkin(catalog, part, skinId) == null)
            {
                return Fail(VlbsErrorCode.ItemNotFound);
            }
            if (!OwnsPlayerSkin(state, part, skinId))
            {
                return Fail(VlbsErrorCode.NotOwned);
            }
            if (part == 0)
            {
                state.Selections.Head = skinId;
            }
            else if (part == 1)
            {
                state.Selections.Body = skinId;
            }
            else
            {
                state.Selections.Legs = skinId;
            }
            return new MenuOutcome { Ok = true };
        }

        private static string SlotWeaponType(int slot)
        {
            if (slot == 1)
            {
                return "Knife";
            }
            if (slot == 2)
            {
                return "Pistol";
            }
            if (slot == 3)
            {
                return "Rifle";
            }
            return null;
        }

        private static MenuWeapon FindWeapon(MenuState state, int weaponId)
        {
            foreach (MenuWeapon weapon in state.Weapons)
            {
                if (weapon.Id == weaponId)
                {
                    return weapon;
                }
            }
            return null;
        }

        private static bool OwnsSkin(MenuState state, int weaponId, int skinId)
        {
            foreach (MenuWeaponSkin skin in state.OwnedSkins)
            {
                if (skin.WeaponId == weaponId && skin.SkinId == skinId)
                {
                    return true;
                }
            }
            return false;
        }

        private static bool OwnsPlayerSkin(MenuState state, int part, int skinId)
        {
            System.Collections.Generic.List<int> skins;
            return state.PlayerSkins.TryGetValue(part, out skins) && skins.Contains(skinId);
        }

        private static MenuOutcome Fail(VlbsErrorCode code)
        {
            return new MenuOutcome { Ok = false, ErrorCode = code };
        }
    }
}
