using System;
using FreeJSON;
using UnityEngine;
using Vlbs.Protocol;

public static class VlbsMenuGateway
{
    private const byte WeaponSkinPrizeKind = 1;
    private const byte StickerPrizeKind = 2;
    private const byte GoldPrizeKind = 3;

    public static void BuyWeapon(int weaponId, Action onSuccess, Action<string> onError)
    {
        Request(VlbsMenuAction.BuyWeapon, weaponId, 0, 0, 0, 0, string.Empty, onSuccess, onError);
    }

    public static void BuyPlayerSkin(int skinId, Enum055 part, Action onSuccess, Action<string> onError)
    {
        Request(VlbsMenuAction.BuyPlayerSkin, (int)part, skinId, 0, 0, 0, string.Empty, onSuccess, onError);
    }

    public static void SelectWeapon(int weaponId, Enum104 slot, Action onSuccess, Action<string> onError)
    {
        Request(VlbsMenuAction.SelectWeapon, weaponId, 0, (int)slot, 0, 0, string.Empty, onSuccess, onError);
    }

    public static void SelectWeaponSkin(int weaponId, int skinId, Action onSuccess, Action<string> onError)
    {
        Request(VlbsMenuAction.SelectWeaponSkin, weaponId, skinId, 0, 0, 0, string.Empty, onSuccess, onError);
    }

    public static void SelectPlayerSkin(int skinId, Enum055 part, Action onSuccess, Action<string> onError)
    {
        Request(VlbsMenuAction.SelectPlayerSkin, (int)part, skinId, 0, 0, 0, string.Empty, onSuccess, onError);
    }

    public static void AttachSticker(int weaponId, int skinId, int slot, int stickerId, Action onSuccess, Action<string> onError)
    {
        Request(VlbsMenuAction.AttachSticker, weaponId, skinId, slot, stickerId, 0, string.Empty, onSuccess, onError);
    }

    public static void RemoveSticker(int weaponId, int skinId, int slot, Action onSuccess, Action<string> onError)
    {
        Request(VlbsMenuAction.RemoveSticker, weaponId, skinId, slot, 0, 0, string.Empty, onSuccess, onError);
    }

    public static void OpenCase(byte kind, int index, Action<string> onSuccess, Action<string> onError)
    {
        Request(VlbsMenuAction.OpenCase, index, 0, 0, 0, kind, string.Empty,
            outcome => Invoke(onSuccess, BuildCasePrize(outcome)), onError);
    }

    public static void ChangeName(string name, Action<string> onSuccess, Action<string> onError)
    {
        Request(VlbsMenuAction.ChangeName, 0, 0, 0, 0, 0, name ?? string.Empty,
            () => Invoke(onSuccess, name ?? string.Empty), onError);
    }

    public static void RewardAd(Enum005 currency, Action onSuccess, Action<string> onError)
    {
        int itemId = currency == Enum005.Gold ? 1 : 0;
        Request(VlbsMenuAction.RewardAd, itemId, 0, 0, 0, 0, string.Empty, onSuccess, onError);
    }

    public static void Refresh(Action onSuccess, Action<string> onError)
    {
        Request(VlbsMenuAction.RefreshProfile, 0, 0, 0, 0, 0, string.Empty, onSuccess, onError);
    }

    private static string BuildCasePrize(VlbsMenuOutcome outcome)
    {
        if (outcome == null)
        {
            return string.Empty;
        }
        if (outcome.PrizeKind == WeaponSkinPrizeKind)
        {
            JsonObject prize = new JsonObject();
            prize.Add("Weapon", outcome.WeaponId);
            prize.Add("Skin", outcome.SkinId);
            prize.Add("Firestat", outcome.Firestat);
            return prize.ToString();
        }
        if (outcome.PrizeKind == StickerPrizeKind)
        {
            return outcome.StickerId.ToString();
        }
        if (outcome.PrizeKind == GoldPrizeKind)
        {
            return "gold";
        }
        return string.Empty;
    }

    private static void Request(VlbsMenuAction action, int itemId, int subItemId, int slot, int extra, byte kind, string text,
        Action onSuccess, Action<string> onError)
    {
        Request(action, itemId, subItemId, slot, extra, kind, text, outcome => Invoke(onSuccess), onError);
    }

    private static void Request(VlbsMenuAction action, int itemId, int subItemId, int slot, int extra, byte kind, string text,
        Action<VlbsMenuOutcome> onSuccess, Action<string> onError)
    {
        bool sent = VlbsClient.Instance.SendMenuRequest(
            (byte)action, itemId, subItemId, slot, extra, kind, text,
            response =>
            {
                if (!response.Ok)
                {
                    Invoke(onError, VlbsErrorText.For(response.ErrorCode));
                    return;
                }
                Invoke(onSuccess, response.Outcome ?? new VlbsMenuOutcome());
            },
            error => Invoke(onError, VlbsErrorText.For(error)));
        if (!sent)
        {
            Invoke(onError, VlbsErrorText.NotConnected());
        }
    }

    private static void Invoke(Action callback)
    {
        if (callback == null)
        {
            return;
        }
        try
        {
            callback();
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
        }
    }

    private static void Invoke(Action<string> callback, string text)
    {
        if (callback == null)
        {
            return;
        }
        try
        {
            callback(text);
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
        }
    }

    private static void Invoke(Action<VlbsMenuOutcome> callback, VlbsMenuOutcome outcome)
    {
        if (callback == null)
        {
            return;
        }
        try
        {
            callback(outcome);
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
        }
    }
}
