using UnityEngine;
using UnityEngine.Events;

public sealed class AddServerPanelView
{
    public GameObject Root;
    public GameObject NameRow;
    public GameObject AddressRow;
    public MonoBehaviour180 NameInput;
    public MonoBehaviour180 AddressInput;
    public MonoBehaviour419 TitleLabel;
    public MonoBehaviour419 ConfirmLabel;
    public MonoBehaviour419 CancelLabel;
    public MonoBehaviour208 ConfirmClick;
    public MonoBehaviour208 CancelClick;
}

public static class AddServerPanelLayout
{
    private const float RowWidth = 400f;

    public static AddServerPanelView Build()
    {
        MonoBehaviour416 template = AuthPanelLayout.FindInputTemplate();
        if (template == null)
        {
            Debug.LogError("[VLBS] Add server UI template not found");
            return null;
        }
        GameObject root = Object.Instantiate(template.gameObject, template.transform.parent);
        root.name = "AddServerPanel";
        root.transform.localPosition = Vector3.zero;
        root.transform.localScale = Vector3.one;
        root.transform.localRotation = Quaternion.identity;

        AddServerPanelView view = new AddServerPanelView { Root = root };
        AuthPanelLayout.ConfigureRoot(root, 105);
        ConfigureHeader(root.transform, view);
        ConfigurePanel(root.transform, view);
        ConfigureButtons(root.transform, view);
        return view;
    }

    private static void ConfigureHeader(Transform root, AddServerPanelView view)
    {
        Transform header = root.Find("Header");
        if (header == null)
        {
            return;
        }
        header.localPosition = new Vector3(0f, 65f, -0.01f);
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
        AuthPanelLayout.StyleLabel(label, 20, 420, 28);
        label.Enum067Prop1 = Class232.Enum067.Left;
        label.Enum074Prop2 = MonoBehaviour301.Enum074.Left;
        label.TextProp75 = VlbsLocalization.Get("server_add_title");
        tile.localPosition = new Vector3(-210f, 22f, -0.05f);
        view.TitleLabel = label;
    }

    private static void ConfigurePanel(Transform root, AddServerPanelView view)
    {
        Transform panel = root.Find("Panel");
        if (panel == null)
        {
            return;
        }
        panel.localPosition = Vector3.zero;
        AuthPanelLayout.SetWidgetSize(panel, 500, 220);
        Transform textTemplate = panel.Find("Text");
        if (textTemplate == null)
        {
            return;
        }
        view.NameRow = textTemplate.gameObject;
        AuthPanelLayout.ConfigureInputRow(view.NameRow, "NameRow", "server_add_name_placeholder", false, 24);
        AuthPanelLayout.SetRowPosition(view.NameRow, 45f);
        view.NameInput = view.NameRow.GetComponent<MonoBehaviour180>();

        view.AddressRow = AuthPanelLayout.CloneInputRow(textTemplate, "AddressRow", "server_add_address_placeholder", false, 21);
        AuthPanelLayout.SetRowPosition(view.AddressRow, -10f);
        view.AddressInput = view.AddressRow.GetComponent<MonoBehaviour180>();
    }

    private static void ConfigureButtons(Transform root, AddServerPanelView view)
    {
        Transform panel = root.Find("Panel");
        Transform grid = panel != null ? panel.Find("Grid") : null;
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
        ConfigureButton(grid.Find("Yes"), "server_add_confirm", new Vector3(-120f, -70f, -0.06f), view, true);
        ConfigureButton(grid.Find("No"), "server_add_cancel", new Vector3(120f, -70f, -0.06f), view, false);
    }

    private static void ConfigureButton(Transform button, string labelKey, Vector3 position,
        AddServerPanelView view, bool confirm)
    {
        if (button == null)
        {
            return;
        }
        BoxCollider collider = button.GetComponent<BoxCollider>();
        if (collider != null)
        {
            collider.center = Vector3.zero;
            collider.size = new Vector3(200f, 44f, collider.size.z);
        }
        MonoBehaviour419 label = button.GetComponent<MonoBehaviour419>();
        if (label != null)
        {
            AuthPanelLayout.StyleLabel(label, 18, 200, 36);
            label.Enum067Prop1 = Class232.Enum067.Center;
            label.Enum074Prop2 = MonoBehaviour301.Enum074.Center;
            label.TextProp75 = VlbsLocalization.Get(labelKey);
            if (confirm)
            {
                view.ConfirmLabel = label;
            }
            else
            {
                view.CancelLabel = label;
            }
        }
        button.localPosition = position;
        MonoBehaviour208 click = button.GetComponent<MonoBehaviour208>();
        if (click == null)
        {
            click = button.gameObject.AddComponent<MonoBehaviour208>();
        }
        click.value37 = new UnityEvent();
        if (confirm)
        {
            view.ConfirmClick = click;
        }
        else
        {
            view.CancelClick = click;
        }
    }
}
