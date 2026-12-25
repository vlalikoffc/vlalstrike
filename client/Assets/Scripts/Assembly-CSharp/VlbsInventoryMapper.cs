using System.Collections.Generic;
using Vlbs.Protocol;

public static class VlbsInventoryMapper
{
    public static void Apply(AccountData data, VlbsProfile profile)
    {
        if (data == null || profile == null)
        {
            return;
        }
        ApplySelections(data, profile);
        ApplyPlayerSkin(data, profile.PlayerSkin);
        ApplyWeapons(data, profile);
        ApplyStickers(data, profile.Stickers);
    }

    private static void ApplySelections(AccountData data, VlbsProfile profile)
    {
        data.SelectedKnife = CryptoInt.Method00074(profile.SelectedKnife);
        data.SelectedPistol = CryptoInt.Method00074(profile.SelectedPistol);
        data.SelectedRifle = CryptoInt.Method00074(profile.SelectedRifle);
    }

    private static void ApplyPlayerSkin(AccountData data, VlbsPlayerSkin skin)
    {
        if (data.PlayerSkin == null)
        {
            data.PlayerSkin = new AccountPlayerSkinData();
        }
        AccountPlayerSkinData target = data.PlayerSkin;
        if (skin == null)
        {
            target.Head = new List<CryptoInt>();
            target.Body = new List<CryptoInt>();
            target.Legs = new List<CryptoInt>();
            target.Select = BuildPartSelection(0, 0, 0);
            target.LastSelect = BuildPartSelection(0, 0, 0);
            return;
        }
        target.Head = ToCryptoList(skin.Head);
        target.Body = ToCryptoList(skin.Body);
        target.Legs = ToCryptoList(skin.Legs);
        target.Select = BuildPartSelection(skin.SelectHead, skin.SelectBody, skin.SelectLegs);
        target.LastSelect = BuildPartSelection(skin.SelectHead, skin.SelectBody, skin.SelectLegs);
    }

    private static List<CryptoInt> ToCryptoList(int[] values)
    {
        List<CryptoInt> list = new List<CryptoInt>();
        if (values == null)
        {
            return list;
        }
        for (int i = 0; i < values.Length; i++)
        {
            list.Add(CryptoInt.Method00074(values[i]));
        }
        return list;
    }

    private static List<CryptoInt> BuildPartSelection(int head, int body, int legs)
    {
        return new List<CryptoInt>
        {
            CryptoInt.Method00074(head),
            CryptoInt.Method00074(body),
            CryptoInt.Method00074(legs)
        };
    }

    private static void ApplyWeapons(AccountData data, VlbsProfile profile)
    {
        data.Weapons.Clear();
        GameSettings settings = GameSettings.instance;
        if (settings == null || settings.Weapons == null)
        {
            return;
        }
        for (int i = 0; i < settings.Weapons.Count; i++)
        {
            int weaponId = CryptoInt.Method00074(settings.Weapons[i].ID);
            VlbsWeaponState state = FindWeapon(profile.Weapons, weaponId);
            AccountWeapon entry = BuildWeapon(settings, i, weaponId, state);
            AttachStickerLayouts(entry, weaponId, profile.WeaponStickers);
            data.Weapons.Add(entry);
        }
    }

    private static VlbsWeaponState FindWeapon(VlbsWeaponState[] weapons, int weaponId)
    {
        if (weapons == null)
        {
            return null;
        }
        for (int i = 0; i < weapons.Length; i++)
        {
            if (weapons[i] != null && weapons[i].Id == weaponId)
            {
                return weapons[i];
            }
        }
        return null;
    }

    private static AccountWeapon BuildWeapon(GameSettings settings, int index, int weaponId, VlbsWeaponState state)
    {
        AccountWeapon entry = new AccountWeapon();
        entry.ID = CryptoInt.Method00074(weaponId);
        entry.Buy = state != null && state.Owned;
        entry.Skin = CryptoInt.Method00074(state != null ? state.Skin : 0);
        entry.LastSkin = CryptoInt.Method00074(state != null ? state.LastSkin : 0);
        int skinCount = CountSkins(settings, index);
        for (int i = 0; i < skinCount; i++)
        {
            entry.FireStats.Add(CryptoInt.Method00074(-1));
        }
        FillOwnedSkins(entry, state);
        return entry;
    }

    private static void FillOwnedSkins(AccountWeapon entry, VlbsWeaponState state)
    {
        if (state == null || state.OwnedSkins == null)
        {
            return;
        }
        for (int i = 0; i < state.OwnedSkins.Length; i++)
        {
            int skinId = state.OwnedSkins[i];
            entry.Skins.Add(CryptoInt.Method00074(skinId));
            int firestat = state.FireStats != null && i < state.FireStats.Length ? state.FireStats[i] : 0;
            if (firestat != 0 && skinId > 0 && skinId < entry.FireStats.Count)
            {
                entry.FireStats[skinId] = CryptoInt.Method00074(0);
            }
        }
    }

    private static int CountSkins(GameSettings settings, int weaponIndex)
    {
        if (settings.WeaponsStore == null || weaponIndex >= settings.WeaponsStore.Count)
        {
            return 0;
        }
        WeaponStoreData store = settings.WeaponsStore[weaponIndex];
        if (store == null || store.Skins == null)
        {
            return 0;
        }
        return store.Skins.Count;
    }

    private static void AttachStickerLayouts(AccountWeapon entry, int weaponId, VlbsWeaponSticker[] layouts)
    {
        if (!entry.Buy || layouts == null)
        {
            return;
        }
        for (int i = 0; i < layouts.Length; i++)
        {
            VlbsWeaponSticker layout = layouts[i];
            if (layout == null || layout.WeaponId <= 0 || layout.WeaponId != weaponId
                || !OwnsSkin(entry, layout.SkinId) || HasLayout(entry, layout.SkinId))
            {
                continue;
            }
            AccountWeaponStickers stickers = new AccountWeaponStickers();
            stickers.SkinID = CryptoInt.Method00074(layout.SkinId);
            if (layout.Slots != null)
            {
                for (int slotIndex = 0; slotIndex < layout.Slots.Length; slotIndex++)
                {
                    VlbsStickerSlot slot = layout.Slots[slotIndex];
                    if (slot == null)
                    {
                        continue;
                    }
                    AccountWeaponStickerData stickerData = new AccountWeaponStickerData();
                    stickerData.Index = CryptoInt.Method00074(slot.Slot);
                    stickerData.StickerID = CryptoInt.Method00074(slot.StickerId);
                    stickers.StickerData.Add(stickerData);
                }
            }
            stickers.Method00036();
            entry.Stickers.Add(stickers);
        }
    }

    private static bool OwnsSkin(AccountWeapon entry, int skinId)
    {
        if (skinId == 0)
        {
            return entry.Buy;
        }
        for (int i = 0; i < entry.Skins.Count; i++)
        {
            if (CryptoInt.Method00074(entry.Skins[i]) == skinId)
            {
                return true;
            }
        }
        return false;
    }

    private static bool HasLayout(AccountWeapon entry, int skinId)
    {
        for (int i = 0; i < entry.Stickers.Count; i++)
        {
            if (CryptoInt.Method00074(entry.Stickers[i].SkinID) == skinId)
            {
                return true;
            }
        }
        return false;
    }

    private static void ApplyStickers(AccountData data, VlbsStickerCount[] stickers)
    {
        data.Stickers.Clear();
        if (stickers != null)
        {
            for (int i = 0; i < stickers.Length; i++)
            {
                VlbsStickerCount source = stickers[i];
                if (source == null)
                {
                    continue;
                }
                AccountSticker sticker = new AccountSticker();
                sticker.ID = CryptoInt.Method00074(source.Id);
                sticker.Count = CryptoInt.Method00074(source.Count);
                data.Stickers.Add(sticker);
            }
        }
        data.Method00001();
    }
}
