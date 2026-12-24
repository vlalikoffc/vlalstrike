using System;
using UnityEngine;
using UnityEngine.Events;

public sealed class ClanPlayerBarView
{
    public GameObject Root;
    public MonoBehaviour180 Input;
    public MonoBehaviour208 InviteClick;
    public MonoBehaviour208 TransferClick;
    public MonoBehaviour419 InviteLabel;
    public MonoBehaviour419 TransferLabel;
}

public static class ClanPanelUi
{
    private const int InputMaxLength = 10;
    private const float ButtonWidth = 180f;
    private const float ButtonHeight = 40f;

    public static ClanPlayerBarView BuildPlayerBar(Transform parent)
    {
        MonoBehaviour416 template = AuthPanelLayout.FindInputTemplate();
        if (template == null)
        {
            Debug.LogError("[VLBS] Clan player bar template not found");
            return null;
        }
        GameObject root = UnityEngine.Object.Instantiate(template.gameObject, parent);
        root.name = "ClanPlayerBar";
        root.transform.localPosition = new Vector3(0f, 210f, 0f);
        root.transform.localScale = Vector3.one;
        root.transform.localRotation = Quaternion.identity;

        ClanPlayerBarView view = new ClanPlayerBarView { Root = root };
        AuthPanelLayout.ConfigureRoot(root, 110);
        DisableChild(root.transform, "Background");
        DisableChild(root.transform, "Header");
        ConfigureBarPanel(root.transform, view);
        root.SetActive(false);
        return view;
    }

    public static void ConfigureInput(MonoBehaviour180 input, string placeholderKey, int maxLength, bool resetEvents)
    {
        if (input == null)
        {
            return;
        }
        if (!string.IsNullOrEmpty(placeholderKey))
        {
            input.TextProp32 = VlbsLocalization.Get(placeholderKey);
        }
        input.TextProp34 = string.Empty;
        input.enum043_1 = MonoBehaviour180.Enum043.Standard;
        input.enum044_1 = MonoBehaviour180.Enum044.None;
        input.number364 = maxLength;
        input.text147 = string.Empty;
        if (resetEvents)
        {
            input.listOfEventDelegate20.Clear();
            input.listOfEventDelegate21.Clear();
        }
    }

    public static void ShowToast(string message)
    {
        if (string.IsNullOrEmpty(message))
        {
            return;
        }
        MonoBehaviour067.Method00549(message);
    }

    public static void Confirm(string messageKey, Action onConfirm)
    {
        string message = VlbsLocalization.Get(messageKey);
        string title = VlbsLocalization.Get("Clans");
        MonoBehaviour316.Method00212(message, title, confirmed =>
        {
            if (confirmed && onConfirm != null)
            {
                onConfirm();
            }
        });
    }

    public static int CurrentAccountId()
    {
        MonoBehaviour047 holder = MonoBehaviour047.monoBehaviour047_1;
        if (holder == null || holder.accountData1 == null)
        {
            return 0;
        }
        return CryptoInt2.Method00074(holder.accountData1.ID);
    }

    public static string FormatTimestamp(long unixMilliseconds)
    {
        DateTime local = ToLocalTime(unixMilliseconds);
        if (local == DateTime.MinValue)
        {
            return string.Empty;
        }
        DateTime now = DateTime.Now;
        if (local.Year != now.Year)
        {
            return FormatDatePart(local) + "/" + local.Year + " " + FormatTimePart(local);
        }
        if (local.Month != now.Month || local.Day != now.Day)
        {
            return local.Day.ToString("D2") + "/" + local.Month.ToString("D2") + " " + FormatTimePart(local);
        }
        return FormatTimePart(local);
    }

    public static string FormatDate(long unixMilliseconds)
    {
        DateTime local = ToLocalTime(unixMilliseconds);
        if (local == DateTime.MinValue)
        {
            return string.Empty;
        }
        return FormatDatePart(local) + "/" + local.Year + " " + FormatTimePart(local);
    }

    public static string FormatDuration(long seconds)
    {
        if (seconds < 0)
        {
            seconds = 0;
        }
        TimeSpan duration = TimeSpan.FromSeconds(seconds);
        long hours = duration.Days * 24 + duration.Hours;
        if (hours > 0)
        {
            return hours + " " + VlbsLocalization.Get("h") + ".";
        }
        if (duration.Minutes > 0)
        {
            return duration.Minutes + " " + VlbsLocalization.Get("m") + ".";
        }
        return duration.Seconds + " " + VlbsLocalization.Get("s") + ".";
    }

    private static void ConfigureBarPanel(Transform root, ClanPlayerBarView view)
    {
        Transform panel = root.Find("Panel");
        if (panel == null)
        {
            return;
        }
        panel.localPosition = Vector3.zero;
        AuthPanelLayout.SetWidgetSize(panel, 400, 100);
        Transform row = panel.Find("Text");
        if (row != null)
        {
            AuthPanelLayout.ConfigureInputRow(row.gameObject, "PlayerIdRow", "social_input_placeholder", false, InputMaxLength);
            AuthPanelLayout.SetRowPosition(row.gameObject, 22f);
            view.Input = row.GetComponent<MonoBehaviour180>();
        }
        Transform grid = panel.Find("Grid");
        if (grid == null)
        {
            return;
        }
        MonoBehaviour203 gridComponent = grid.GetComponent<MonoBehaviour203>();
        if (gridComponent != null)
        {
            gridComponent.enabled = false;
        }
        grid.localPosition = Vector3.zero;
        ConfigureBarButton(grid.Find("Yes"), "social_invite", new Vector3(-96f, -26f, -0.06f), view, true);
        ConfigureBarButton(grid.Find("No"), "social_transfer", new Vector3(96f, -26f, -0.06f), view, false);
    }

    private static void ConfigureBarButton(Transform button, string labelKey, Vector3 position,
        ClanPlayerBarView view, bool invite)
    {
        if (button == null)
        {
            return;
        }
        BoxCollider collider = button.GetComponent<BoxCollider>();
        if (collider != null)
        {
            collider.center = Vector3.zero;
            collider.size = new Vector3(ButtonWidth, ButtonHeight, collider.size.z);
        }
        MonoBehaviour419 label = button.GetComponent<MonoBehaviour419>();
        if (label != null)
        {
            AuthPanelLayout.StyleLabel(label, 18, (int)ButtonWidth, 36);
            label.Enum067Prop1 = Class232.Enum067.Center;
            label.Enum074Prop2 = MonoBehaviour301.Enum074.Center;
            label.TextProp75 = VlbsLocalization.Get(labelKey);
            if (invite)
            {
                view.InviteLabel = label;
            }
            else
            {
                view.TransferLabel = label;
            }
        }
        button.localPosition = position;
        MonoBehaviour208 click = button.GetComponent<MonoBehaviour208>();
        if (click == null)
        {
            click = button.gameObject.AddComponent<MonoBehaviour208>();
        }
        click.value37 = new UnityEvent();
        if (invite)
        {
            view.InviteClick = click;
        }
        else
        {
            view.TransferClick = click;
        }
    }

    private static void DisableChild(Transform root, string childName)
    {
        Transform child = root.Find(childName);
        if (child != null)
        {
            child.gameObject.SetActive(false);
        }
    }

    private static DateTime ToLocalTime(long unixMilliseconds)
    {
        if (unixMilliseconds <= 0)
        {
            return DateTime.MinValue;
        }
        DateTime epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        return epoch.AddMilliseconds(unixMilliseconds).ToLocalTime();
    }

    private static string FormatDatePart(DateTime local)
    {
        return local.Day.ToString("D2") + "/" + local.Month.ToString("D2");
    }

    private static string FormatTimePart(DateTime local)
    {
        return local.Hour.ToString("D2") + ":" + local.Minute.ToString("D2") + ":" + local.Second.ToString("D2");
    }
}
