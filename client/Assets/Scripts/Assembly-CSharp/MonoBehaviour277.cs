using UnityEngine;

public class MonoBehaviour277 : MonoBehaviour
{
    private Enum005 currency;
    private bool requestPending;

    public void OnRewardedVideo(int currencyValue)
    {
        if (!MonoBehaviour047.flag119)
        {
            MonoBehaviour067.Method00549(Class214.Method00607("Connection account"));
            return;
        }
        if (requestPending)
        {
            return;
        }
        currency = (Enum005)currencyValue;
        if (currency == Enum005.Gold && MonoBehaviour047.Method01553() >= 8000)
        {
            return;
        }
        requestPending = true;
        MonoBehaviour067.Method00549(Class214.Method00607("Please wait") + "...");
        MonoBehaviour047.Method01571(currency, OnRewardGranted, OnRewardFailed);
    }

    private void OnRewardGranted()
    {
        string rewardText = currency == Enum005.Money ? "+50 BS Silver" : "+1 BS Coins";
        MonoBehaviour067.Method00549(rewardText);
        MonoBehaviour005.Method00376("AccountUpdate");
        requestPending = false;
    }

    private void OnRewardFailed(string errorText)
    {
        MonoBehaviour067.Method00549(errorText);
        requestPending = false;
    }
}
