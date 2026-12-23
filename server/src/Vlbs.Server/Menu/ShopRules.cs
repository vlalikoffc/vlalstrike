using System.Collections.Generic;
using Vlbs.Protocol;
using Vlbs.Server.Catalog;

namespace Vlbs.Server.Menu
{
    public static class ShopRules
    {
        public static MenuOutcome BuyWeapon(MenuState state, CatalogData catalog, int weaponId)
        {
            WeaponDefinition weapon = CatalogLookup.FindWeapon(catalog, weaponId);
            if (weapon == null)
            {
                return Fail(VlbsErrorCode.ItemNotFound);
            }
            if (weapon.Lock || weapon.Secret)
            {
                return Fail(VlbsErrorCode.Locked);
            }
            MenuWeapon owned = FindWeapon(state, weaponId);
            if (owned != null && owned.Owned)
            {
                return Fail(VlbsErrorCode.AlreadyOwned);
            }
            if (!TrySpend(state, weapon.Currency, weapon.Price))
            {
                return Fail(VlbsErrorCode.InsufficientFunds);
            }
            if (owned == null)
            {
                owned = new MenuWeapon { Id = weaponId };
                state.Weapons.Add(owned);
            }
            owned.Owned = true;
            return WithSpend(new MenuOutcome { Ok = true }, weapon.Currency, weapon.Price);
        }

        public static MenuOutcome BuyPlayerSkin(MenuState state, CatalogData catalog, int part, int skinId)
        {
            if (part < 0 || part > 2)
            {
                return Fail(VlbsErrorCode.BadState);
            }
            PlayerSkinDefinition skin = CatalogLookup.FindPlayerSkin(catalog, part, skinId);
            if (skin == null)
            {
                return Fail(VlbsErrorCode.ItemNotFound);
            }
            List<int> owned = GetPlayerSkins(state, part);
            if (owned.Contains(skinId))
            {
                return Fail(VlbsErrorCode.AlreadyOwned);
            }
            if (!TrySpend(state, skin.Currency, skin.Price))
            {
                return Fail(VlbsErrorCode.InsufficientFunds);
            }
            owned.Add(skinId);
            return WithSpend(new MenuOutcome { Ok = true }, skin.Currency, skin.Price);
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

        private static List<int> GetPlayerSkins(MenuState state, int part)
        {
            List<int> skins;
            if (!state.PlayerSkins.TryGetValue(part, out skins))
            {
                skins = new List<int>();
                state.PlayerSkins[part] = skins;
            }
            return skins;
        }

        private static bool TrySpend(MenuState state, int currency, long price)
        {
            if (currency == 0)
            {
                if (state.Money < price)
                {
                    return false;
                }
                state.Money -= price;
                return true;
            }
            if (state.Gold < price)
            {
                return false;
            }
            state.Gold -= price;
            return true;
        }

        private static MenuOutcome WithSpend(MenuOutcome outcome, int currency, long price)
        {
            if (currency == 0)
            {
                outcome.MoneyDelta = -(int)price;
            }
            else
            {
                outcome.GoldDelta = -(int)price;
            }
            return outcome;
        }

        private static MenuOutcome Fail(VlbsErrorCode code)
        {
            return new MenuOutcome { Ok = false, ErrorCode = code };
        }
    }
}
