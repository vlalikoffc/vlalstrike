using UnityEngine;
using UnityEngine.Events;

public sealed class FriendsAddByIdView
{
    public GameObject Root;
    public MonoBehaviour180 Input;
    public MonoBehaviour208 SubmitClick;
    public MonoBehaviour419 TitleLabel;
    public MonoBehaviour419 ButtonLabel;

    private bool busy;

    public void Submit()
    {
        if (busy || Input == null)
        {
            return;
        }
        string raw = (Input.TextProp34 ?? string.Empty).Trim();
        int accountId;
        if (!int.TryParse(raw, out accountId) || accountId <= 0)
        {
            ShowError(VlbsLocalization.Get("social_error_invalid_id"));
            return;
        }
        busy = true;
        VlbsSocialGateway.SendFriendRequest(accountId, OnRequestSent, OnRequestFailed);
    }

    private void OnRequestSent()
    {
        busy = false;
        if (Input != null)
        {
            Input.TextProp34 = string.Empty;
        }
        MonoBehaviour067.Method00549(VlbsLocalization.Get("social_friend_request_sent"));
    }

    private void OnRequestFailed(string error)
    {
        busy = false;
        ShowError(error);
    }

    private static void ShowError(string error)
    {
        if (!string.IsNullOrEmpty(error))
        {
            MonoBehaviour067.Method00549(error);
        }
    }
}

public static class FriendsAddByIdLayout
{
    public static FriendsAddByIdView Build(Transform parent)
    {
        MonoBehaviour416 template = AuthPanelLayout.FindInputTemplate();
        if (template == null)
        {
            Debug.LogError("[VLBS] Friends add-by-id template not found");
            return null;
        }

        GameObject root = Object.Instantiate(template.gameObject, parent);
        root.name = "FriendsAddById";
        root.transform.localPosition = new Vector3(0f, -300f, -0.15f);
        root.transform.localRotation = Quaternion.identity;
        root.transform.localScale = new Vector3(0.68f, 0.68f, 1f);

        FriendsAddByIdView view = new FriendsAddByIdView { Root = root };
        AuthPanelLayout.ConfigureRoot(root, 106);
        ConfigureHeader(root.transform, view);
        ConfigurePanel(root.transform, view);
        ConfigureButton(root.transform, view);
        root.SetActive(true);
        return view;
    }

    private static void ConfigureHeader(Transform root, FriendsAddByIdView view)
    {
        Transform header = root.Find("Header");
        if (header == null)
        {
            return;
        }
        header.localPosition = new Vector3(0f, 72f, -0.01f);
        AuthPanelLayout.SetWidgetWidth(header, 420);
        Transform tile = header.Find("Tile");
        if (tile == null)
        {
            return;
        }
        MonoBehaviour419 label = tile.GetComponent<MonoBehaviour419>();
        if (label == null)
        {
            return;
        }
        AuthPanelLayout.StyleLabel(label, 18, 420, 28);
        label.Enum067Prop1 = Class232.Enum067.Left;
        label.Enum074Prop2 = MonoBehaviour301.Enum074.Left;
        label.TextProp75 = VlbsLocalization.Get("social_add_by_id");
        tile.localPosition = new Vector3(-210f, 22f, -0.05f);
        view.TitleLabel = label;
    }

    private static void ConfigurePanel(Transform root, FriendsAddByIdView view)
    {
        Transform panel = root.Find("Panel");
        if (panel == null)
        {
            return;
        }
        panel.localPosition = Vector3.zero;
        AuthPanelLayout.SetWidgetSize(panel, 460, 120);
        Transform textTemplate = panel.Find("Text");
        if (textTemplate == null)
        {
            return;
        }
        GameObject row = textTemplate.gameObject;
        AuthPanelLayout.ConfigureInputRow(row, "PlayerIdRow", "social_input_placeholder", false, 10);
        AuthPanelLayout.SetRowPosition(row, 6f);
        MonoBehaviour180 input = row.GetComponent<MonoBehaviour180>();
        if (input != null)
        {
            input.enum044_1 = MonoBehaviour180.Enum044.Integer;
        }
        view.Input = input;
    }

    private static void ConfigureButton(Transform root, FriendsAddByIdView view)
    {
        Transform grid = root.Find("Panel/Grid");
        if (grid == null)
        {
            return;
        }
        MonoBehaviour203 gridComponent = grid.GetComponent<MonoBehaviour203>();
        if (gridComponent != null)
        {
            gridComponent.enabled = false;
        }
        Transform no = grid.Find("No");
        if (no != null)
        {
            no.gameObject.SetActive(false);
        }
        Transform yes = grid.Find("Yes");
        if (yes == null)
        {
            return;
        }
        BoxCollider collider = yes.GetComponent<BoxCollider>();
        if (collider != null)
        {
            collider.center = Vector3.zero;
            collider.size = new Vector3(260f, 42f, collider.size.z);
        }
        MonoBehaviour419 label = yes.GetComponent<MonoBehaviour419>();
        if (label != null)
        {
            AuthPanelLayout.StyleLabel(label, 16, 260, 32);
            label.Enum067Prop1 = Class232.Enum067.Center;
            label.Enum074Prop2 = MonoBehaviour301.Enum074.Center;
            label.TextProp75 = VlbsLocalization.Get("social_add_friend");
            view.ButtonLabel = label;
        }
        yes.localPosition = new Vector3(0f, -42f, -0.06f);
        MonoBehaviour208 click = yes.GetComponent<MonoBehaviour208>();
        if (click == null)
        {
            click = yes.gameObject.AddComponent<MonoBehaviour208>();
        }
        click.value37 = new UnityEvent();
        view.SubmitClick = click;
    }
}
