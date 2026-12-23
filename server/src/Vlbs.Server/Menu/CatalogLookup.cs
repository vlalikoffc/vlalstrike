using System;
using Vlbs.Server.Catalog;

namespace Vlbs.Server.Menu
{
    internal static class CatalogLookup
    {
        public static WeaponDefinition FindWeapon(CatalogData catalog, int weaponId)
        {
            foreach (WeaponDefinition weapon in catalog.Weapons)
            {
                if (weapon.Id == weaponId)
                {
                    return weapon;
                }
            }
            return null;
        }

        public static bool HasWeaponSkin(CatalogData catalog, int weaponId, int skinId)
        {
            foreach (WeaponSkinDefinition skin in catalog.WeaponSkins)
            {
                if (skin.WeaponId == weaponId && skin.SkinId == skinId)
                {
                    return true;
                }
            }
            return false;
        }

        public static PlayerSkinDefinition FindPlayerSkin(CatalogData catalog, int part, int skinId)
        {
            foreach (PlayerSkinDefinition skin in catalog.PlayerSkins)
            {
                if (skin.Part == part && skin.SkinId == skinId)
                {
                    return skin;
                }
            }
            return null;
        }

        public static StickerDefinition FindSticker(CatalogData catalog, int stickerId)
        {
            foreach (StickerDefinition sticker in catalog.Stickers)
            {
                if (sticker.StickerId == stickerId)
                {
                    return sticker;
                }
            }
            return null;
        }

        public static CaseDefinition FindCase(CatalogData catalog, int kind, int index)
        {
            foreach (CaseDefinition entry in catalog.Cases)
            {
                if (entry.Kind == kind && entry.Index == index)
                {
                    return entry;
                }
            }
            return null;
        }
    }
}
