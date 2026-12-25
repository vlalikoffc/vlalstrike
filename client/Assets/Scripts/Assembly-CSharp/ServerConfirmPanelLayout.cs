using UnityEngine;
using UnityEngine.Events;

public sealed class ServerConfirmPanelView
{
    public GameObject Root;
    public MonoBehaviour419 TitleLabel;
    public MonoBehaviour419 MessageLabel;
    public MonoBehaviour419 ConfirmLabel;
    public MonoBehaviour419 CancelLabel;
    public MonoBehaviour208 ConfirmClick;
    public MonoBehaviour208 CancelClick;
}

public static class ServerConfirmPanelLayout
{
    public static ServerConfirmPanelView Build()
    {
        MonoBehaviour416 template = AuthPanelLayout.FindInputTemplate();
        if (template == null)
        {
            Debug.LogError("[VLBS] Confirm UI template not found");
            return null;
        }
        GameObject root = Object.Instantiate(template.gameObject, template.transform.parent);
        root.name = "ServerConfirmPanel";
        root.transform.localPosition = Vector3.zero;
        root.transform.localScale = Vector3.one;
        root.transform.localRotation = Quaternion.identity;

        ServerConfirmPanelView view = new ServerConfirmPanelView { Root = root };
        AuthPanelLayout.ConfigureRoot(root, 106);
        Transform tile = ConfigureHeader(root.transform, view);
        Transform panel = ConfigurePanel(root.transform);
        if (panel != null && tile != null)
        {
            ConfigureMessage(panel, tile, view);
        }
        ConfigureButtons(root.transform, view);
        return view;
    }

    private static Transform ConfigureHeader(Transform root, ServerConfirmPanelView view)
    {
        Transform header = root.Find("Header");
        if (header == null)
        {
            return null;
        }
        header.localPosition = new Vector3(0f, 65f, -0.01f);
        AuthPanelLayout.SetWidgetWidth(header, 420);
        Transform tile = header.Find("Tile");
        if (tile == null)
        {
            return null;
        }
        MonoBehaviour419 label = tile.GetComponent<MonoBehaviour419>();
        if (label == null)
        {
            return null;
        }
        AuthPanelLayout.StyleLabel(label, 20, 420, 28);
        label.Enum067Prop1 = Class232.Enum067.Left;
        label.Enum074Prop2 = MonoBehaviour301.Enum074.Left;
        label.TextProp75 = string.Empty;
        tile.localPosition = new Vector3(-210f, 22f, -0.05f);
        view.TitleLabel = label;
        return tile;
    }

    private static Transform ConfigurePanel(Transform root)
    {
        Transform panel = root.Find("Panel");
        if (panel == null)
        {
            return null;
        }
        panel.localPosition = Vector3.zero;
        AuthPanelLayout.SetWidgetSize(panel, 500, 220);
        Transform textTemplate = panel.Find("Text");
        if (textTemplate != null)
        {
            textTemplate.gameObject.SetActive(false);
        }
        return panel;
    }

    private static void ConfigureMessage(Transform panel, Transform tile, ServerConfirmPanelView view)
    {
        GameObject messageObject = Object.Instantiate(tile.gameObject, panel);
        messageObject.name = "Message";
        messageObject.SetActive(true);
        messageObject.transform.localPosition = new Vector3(0f, 25f, -0.05f);
        messageObject.transform.localRotation = Quaternion.identity;
        messageObject.transform.localScale = Vector3.one;
        MonoBehaviour419 label = messageObject.GetComponent<MonoBehaviour419>();
        if (label == null)
        {
            return;
        }
        AuthPanelLayout.StyleLabel(label, 18, 460, 80);
        label.Enum067Prop1 = Class232.Enum067.Center;
        label.Enum074Prop2 = MonoBehaviour301.Enum074.Center;
        label.TextProp75 = string.Empty;
        view.MessageLabel = label;
    }

    private static void ConfigureButtons(Transform root, ServerConfirmPanelView view)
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
        ConfigureButton(grid.Find("Yes"), new Vector3(-120f, -70f, -0.06f), view, true);
        ConfigureButton(grid.Find("No"), new Vector3(120f, -70f, -0.06f), view, false);
    }

    private static void ConfigureButton(Transform button, Vector3 position, ServerConfirmPanelView view, bool confirm)
    {
        if (button == null)
        {
            return;
        }
        button.gameObject.SetActive(true);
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
            label.TextProp75 = string.Empty;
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
