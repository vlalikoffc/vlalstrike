using Vlbs.Protocol;
using Vlbs.Server.Catalog;

namespace Vlbs.Server.Menu
{
    public static class StickerRules
    {
        public const int MinSlot = 1;
        public const int MaxSlot = 16;

        public static MenuOutcome AttachSticker(
            MenuState state,
            CatalogData catalog,
            int weaponId,
            int skinId,
            int slot,
            int stickerId)
        {
            if (slot < MinSlot || slot > MaxSlot)
            {
                return Fail(VlbsErrorCode.BadState);
            }
            if (!HasWeaponAndSkin(state, weaponId, skinId))
            {
                return Fail(VlbsErrorCode.NotOwned);
            }
            WeaponDefinition weapon = CatalogLookup.FindWeapon(catalog, weaponId);
            if (weapon == null || slot > weapon.StickerSlots)
            {
                return Fail(VlbsErrorCode.BadState);
            }
            if (CatalogLookup.FindSticker(catalog, stickerId) == null)
            {
                return Fail(VlbsErrorCode.ItemNotFound);
            }
            MenuSticker sticker = FindSticker(state, stickerId);
            if (sticker == null || sticker.Count <= 0)
            {
                return Fail(VlbsErrorCode.BadState);
            }
            sticker.Count--;
            MenuWeaponSticker placed = FindPlaced(state, weaponId, skinId, slot);
            if (placed == null)
            {
                state.WeaponStickers.Add(new MenuWeaponSticker
                {
                    WeaponId = weaponId,
                    SkinId = skinId,
                    Slot = slot,
                    StickerId = stickerId
                });
            }
            else
            {
                placed.StickerId = stickerId;
            }
            return new MenuOutcome { Ok = true, StickerId = stickerId };
        }

        public static MenuOutcome RemoveSticker(MenuState state, int weaponId, int skinId, int slot)
        {
            if (slot < MinSlot || slot > MaxSlot)
            {
                return Fail(VlbsErrorCode.BadState);
            }
            if (!HasWeaponAndSkin(state, weaponId, skinId))
            {
                return Fail(VlbsErrorCode.NotOwned);
            }
            MenuWeaponSticker placed = FindPlaced(state, weaponId, skinId, slot);
            if (placed == null)
            {
                return Fail(VlbsErrorCode.BadState);
            }
            // Снятый стикер уничтожается, count не возвращаем (диалог MB011).
            state.WeaponStickers.Remove(placed);
            return new MenuOutcome { Ok = true, StickerId = placed.StickerId };
        }

        private static bool HasWeaponAndSkin(MenuState state, int weaponId, int skinId)
        {
            MenuWeapon weapon = null;
            foreach (MenuWeapon entry in state.Weapons)
            {
                if (entry.Id == weaponId)
                {
                    weapon = entry;
                    break;
                }
            }
            if (weapon == null || !weapon.Owned)
            {
                return false;
            }
            foreach (MenuWeaponSkin skin in state.OwnedSkins)
            {
                if (skin.WeaponId == weaponId && skin.SkinId == skinId)
                {
                    return true;
                }
            }
            return false;
        }

        private static MenuSticker FindSticker(MenuState state, int stickerId)
        {
            foreach (MenuSticker sticker in state.Stickers)
            {
                if (sticker.Id == stickerId)
                {
                    return sticker;
                }
            }
            return null;
        }

        private static MenuWeaponSticker FindPlaced(MenuState state, int weaponId, int skinId, int slot)
        {
            foreach (MenuWeaponSticker sticker in state.WeaponStickers)
            {
                if (sticker.WeaponId == weaponId && sticker.SkinId == skinId && sticker.Slot == slot)
                {
                    return sticker;
                }
            }
            return null;
        }

        private static MenuOutcome Fail(VlbsErrorCode code)
        {
            return new MenuOutcome { Ok = false, ErrorCode = code };
        }
    }
}
