using UnityEngine;
using Vlbs.Protocol;

public static class VlbsAccountMapper
{
    public static void Apply(VlbsProfile profile)
    {
        if (profile == null)
        {
            return;
        }
        MonoBehaviour047 holder = MonoBehaviour047.monoBehaviour047_1;
        if (holder == null)
        {
            holder = Object.FindObjectOfType<MonoBehaviour047>();
            if (holder == null)
            {
                Debug.LogError("[VLBS] Account holder not found");
                return;
            }
            MonoBehaviour047.monoBehaviour047_1 = holder;
        }
        if (holder.accountData1 == null)
        {
            holder.accountData1 = new AccountData();
        }
        FillAccount(holder.accountData1, profile);
        MonoBehaviour047.flag119 = true;
    }

    private static void FillAccount(AccountData data, VlbsProfile profile)
    {
        string displayName = profile.DisplayName;
        if (string.IsNullOrEmpty(displayName))
        {
            displayName = profile.Login;
        }
        if (string.IsNullOrEmpty(displayName))
        {
            displayName = "Player";
        }
        data.GameVersion = CryptoString.Method00074(Class001.Method00239());
        data.AccountName = CryptoString.Method00074(displayName);
        data.ID = CryptoInt2.Method00074(ClampToInt(profile.AccountId));
        data.Money = CryptoInt2.Method00074(ClampToInt(profile.Money));
        data.Gold = CryptoInt2.Method00074(ClampToInt(profile.Gold));
        data.XP = CryptoInt2.Method00074(ClampToInt(profile.Xp));
        data.Level = CryptoInt2.Method00074(Mathf.Max(1, ClampToInt(profile.Level)));
        data.Kills = CryptoInt2.Method00074(ClampToInt(profile.Kills));
        data.Deaths = CryptoInt2.Method00074(ClampToInt(profile.Deaths));
        data.Headshot = CryptoInt2.Method00074(ClampToInt(profile.Headshots));
        data.Time = profile.PlayTime;
        data.Clan = CryptoString.Method00074(string.Empty);
        data.Session = CryptoInt.Method00074(Random.Range(1, int.MaxValue));
        FillWeapons(data);
    }

    private static void FillWeapons(AccountData data)
    {
        data.Weapons.Clear();
        GameSettings settings = GameSettings.instance;
        if (settings == null || settings.Weapons == null)
        {
            return;
        }
        for (int i = 0; i < settings.Weapons.Count; i++)
        {
            WeaponData weapon = settings.Weapons[i];
            AccountWeapon entry = new AccountWeapon();
            entry.ID = CryptoInt.Method00074(i + 1);
            bool locked = CryptoBool.Method00074(weapon.Lock);
            bool secret = CryptoBool.Method00074(weapon.Secret);
            entry.Buy = !locked && !secret;
            entry.Skin = CryptoInt.Method00074(0);
            entry.LastSkin = CryptoInt.Method00074(0);
            int skinCount = CountSkins(settings, i);
            for (int skinIndex = 0; skinIndex < skinCount; skinIndex++)
            {
                entry.FireStats.Add(CryptoInt.Method00074(-1));
            }
            data.Weapons.Add(entry);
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

    private static int ClampToInt(long value)
    {
        if (value > int.MaxValue)
        {
            return int.MaxValue;
        }
        if (value < int.MinValue)
        {
            return int.MinValue;
        }
        return (int)value;
    }
}
