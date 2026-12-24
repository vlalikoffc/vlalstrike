using System;

public static class FriendsUiFormat
{
    public static string PlayTime(long seconds)
    {
        TimeSpan timeSpan = TimeSpan.FromSeconds(Math.Max(0L, seconds));
        if (timeSpan.Days * 24 + timeSpan.Hours > 0)
        {
            return (timeSpan.Days * 24 + timeSpan.Hours) + " " + VlbsLocalization.Get("h") + ".";
        }
        if (timeSpan.Minutes > 0)
        {
            return timeSpan.Minutes + " " + VlbsLocalization.Get("m") + ".";
        }
        return timeSpan.Seconds + " " + VlbsLocalization.Get("s") + ".";
    }

    public static string LastSeen(long milliseconds)
    {
        if (milliseconds <= 0)
        {
            return string.Empty;
        }
        DateTime local = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddMilliseconds(milliseconds).ToLocalTime();
        return local.Day.ToString("D2") + "/" + local.Month.ToString("D2") + "/" + local.Year + " " +
            local.Hour.ToString("D2") + ":" + local.Minute.ToString("D2") + ":" + local.Second.ToString("D2");
    }

    public static void SetText(MonoBehaviour419 label, string value)
    {
        if (label != null)
        {
            label.Method03820(value ?? string.Empty);
        }
    }

    public static void ShowError(string error)
    {
        if (!string.IsNullOrEmpty(error))
        {
            MonoBehaviour067.Method00549(error);
        }
    }
}
