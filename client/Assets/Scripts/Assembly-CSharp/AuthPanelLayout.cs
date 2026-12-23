using UnityEngine;
using UnityEngine.Events;

public sealed class AuthPanelView
{
    public GameObject Root;
    public GameObject LoginRow;
    public GameObject PasswordRow;
    public GameObject RepeatRow;
    public MonoBehaviour180 LoginInput;
    public MonoBehaviour180 PasswordInput;
    public MonoBehaviour180 RepeatInput;
    public MonoBehaviour419 TitleLabel;
    public MonoBehaviour419 ButtonLabel;
    public MonoBehaviour419 ToggleLabel;
    public GameObject ToggleCheckmark;
    public MonoBehaviour208 ButtonClick;
    public MonoBehaviour208 ToggleClick;
}

public static class AuthPanelLayout
{
    private const float RowWidth = 400f;
    private const float RowHeight = 50f;
    private const float ToggleX = -160f;
    private const float ToggleColliderX = 145f;
    private const float ToggleColliderWidth = 350f;

    public static AuthPanelView Build()
    {
        MonoBehaviour416 template = FindInputTemplate();
        if (template == null)
        {
            Debug.LogError("[VLBS] Auth UI template not found");
            return null;
        }
        Transform toggleTemplate = FindToggleTemplate();
        if (toggleTemplate == null)
        {
            Debug.LogError("[VLBS] Toggle UI template not found");
            return null;
        }

        GameObject root = Object.Instantiate(template.gameObject, template.transform.parent);
        root.name = "AuthPanel";
        root.transform.localPosition = Vector3.zero;
        root.transform.localScale = Vector3.one;
        root.transform.localRotation = Quaternion.identity;

        AuthPanelView view = new AuthPanelView { Root = root };
        ConfigureRoot(root, 104);
        ConfigureHeader(root.transform, view);
        ConfigurePanel(root.transform, view);
        ConfigureToggle(root.transform, toggleTemplate, view);
        ConfigureButton(root.transform, view);
        return view;
    }

    public static void ApplyLayout(AuthPanelView view, bool loginMode)
    {
        if (view == null)
        {
            return;
        }
        SetRowPosition(view.LoginRow, loginMode ? 105f : 110f);
        SetRowPosition(view.PasswordRow, loginMode ? 35f : 50f);
        SetRowPosition(view.RepeatRow, -10f);
        if (view.RepeatRow != null)
        {
            view.RepeatRow.SetActive(!loginMode);
        }
        if (view.ToggleClick != null)
        {
            view.ToggleClick.transform.localPosition = new Vector3(ToggleX, loginMode ? -35f : -78f, -0.05f);
        }
        if (view.ToggleCheckmark != null)
        {
            view.ToggleCheckmark.SetActive(loginMode);
        }
        if (view.ButtonClick != null)
        {
            view.ButtonClick.transform.parent.localPosition = new Vector3(0f, loginMode ? -140f : -172f, 0f);
        }
    }

    internal static MonoBehaviour416 FindInputTemplate()
    {
        MonoBehaviour416[] panels = Resources.FindObjectsOfTypeAll<MonoBehaviour416>();
        for (int i = 0; i < panels.Length; i++)
        {
            MonoBehaviour416 panel = panels[i];
            if (panel == null || panel.name != "Input" || !panel.gameObject.scene.IsValid())
            {
                continue;
            }
            Transform parent = panel.transform.parent;
            if (parent != null && parent.name == "Elements")
            {
                return panel;
            }
        }
        return null;
    }

    private static Transform FindToggleTemplate()
    {
        GameObject cameraObject = GameObject.Find("UI Root/Camera");
        if (cameraObject != null)
        {
            Transform path = cameraObject.transform.Find("Settings/CrosshairSettings/Panel/Grid/Crosshair/Left");
            if (path != null)
            {
                return path;
            }
        }
        MonoBehaviour022[] toggles = Resources.FindObjectsOfTypeAll<MonoBehaviour022>();
        for (int i = 0; i < toggles.Length; i++)
        {
            MonoBehaviour022 toggle = toggles[i];
            if (toggle != null && toggle.name == "Left" && HasAncestor(toggle.transform, "Crosshair"))
            {
                return toggle.transform;
            }
        }
        return null;
    }

    private static bool HasAncestor(Transform transform, string ancestorName)
    {
        Transform current = transform.parent;
        while (current != null)
        {
            if (current.name == ancestorName)
            {
                return true;
            }
            current = current.parent;
        }
        return false;
    }

    internal static void ConfigureRoot(GameObject root, int depth)
    {
        MonoBehaviour416 panel = root.GetComponent<MonoBehaviour416>();
        if (panel == null)
        {
            return;
        }
        panel.NumberProp138 = depth;
        panel.NumberProp14 = 1f;
    }

    private static void ConfigureHeader(Transform root, AuthPanelView view)
    {
        Transform header = root.Find("Header");
        if (header == null)
        {
            return;
        }
        header.localPosition = new Vector3(0f, 180f, -0.01f);
        SetWidgetWidth(header, 420);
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
        StyleLabel(label, 20, 420, 28);
        label.Enum067Prop1 = Class232.Enum067.Left;
        label.Enum074Prop2 = MonoBehaviour301.Enum074.Left;
        label.TextProp75 = string.Empty;
        tile.localPosition = new Vector3(-210f, 22f, -0.05f);
        view.TitleLabel = label;
    }

    private static void ConfigurePanel(Transform root, AuthPanelView view)
    {
        Transform panel = root.Find("Panel");
        if (panel == null)
        {
            return;
        }
        panel.localPosition = Vector3.zero;
        SetWidgetSize(panel, 460, 430);
        Transform textTemplate = panel.Find("Text");
        if (textTemplate == null)
        {
            return;
        }
        view.LoginRow = textTemplate.gameObject;
        ConfigureInputRow(view.LoginRow, "LoginRow", "auth_login_placeholder", false, Vlbs.Protocol.VlbsConstants.MaxLoginLength);
        view.LoginInput = view.LoginRow.GetComponent<MonoBehaviour180>();

        view.PasswordRow = CloneInputRow(textTemplate, "PasswordRow", "auth_password_placeholder", true, Vlbs.Protocol.VlbsConstants.MaxPasswordLength);
        view.PasswordInput = view.PasswordRow.GetComponent<MonoBehaviour180>();

        view.RepeatRow = CloneInputRow(textTemplate, "RepeatRow", "auth_repeat_placeholder", true, Vlbs.Protocol.VlbsConstants.MaxPasswordLength);
        view.RepeatInput = view.RepeatRow.GetComponent<MonoBehaviour180>();
    }

    internal static GameObject CloneInputRow(Transform template, string name, string placeholderKey, bool password, int maxLength)
    {
        GameObject row = Object.Instantiate(template.gameObject, template.parent);
        row.name = name;
        ConfigureInputRow(row, name, placeholderKey, password, maxLength);
        return row;
    }

    internal static void ConfigureInputRow(GameObject row, string name, string placeholderKey, bool password, int maxLength)
    {
        row.name = name;
        BoxCollider collider = row.GetComponent<BoxCollider>();
        if (collider != null)
        {
            collider.center = Vector3.zero;
            collider.size = new Vector3(RowWidth, RowHeight, collider.size.z);
        }
        Transform sprite = row.transform.Find("Sprite");
        if (sprite != null)
        {
            SetWidgetWidth(sprite, (int)RowWidth);
        }
        MonoBehaviour419 label = row.GetComponent<MonoBehaviour419>();
        if (label != null)
        {
            StyleLabel(label, 19, (int)RowWidth, 30);
        }
        MonoBehaviour180 input = row.GetComponent<MonoBehaviour180>();
        if (input == null)
        {
            return;
        }
        input.TextProp34 = string.Empty;
        input.TextProp32 = VlbsLocalization.Get(placeholderKey);
        input.enum043_1 = password ? MonoBehaviour180.Enum043.Password : MonoBehaviour180.Enum043.Standard;
        input.enum044_1 = MonoBehaviour180.Enum044.None;
        input.number364 = maxLength;
        input.text147 = string.Empty;
        input.listOfEventDelegate20.Clear();
        input.listOfEventDelegate21.Clear();
    }

    private static void ConfigureToggle(Transform root, Transform toggleTemplate, AuthPanelView view)
    {
        Transform panel = root.Find("Panel");
        if (panel == null)
        {
            return;
        }
        GameObject toggle = Object.Instantiate(toggleTemplate.gameObject, panel);
        toggle.name = "AccountToggleRow";
        toggle.transform.localPosition = Vector3.zero;
        toggle.transform.localScale = Vector3.one;
        toggle.transform.localRotation = Quaternion.identity;

        MonoBehaviour022 oldToggle = toggle.GetComponent<MonoBehaviour022>();
        if (oldToggle != null)
        {
            oldToggle.enabled = false;
            Object.Destroy(oldToggle);
        }
        Transform checkmark = toggle.transform.Find("Checkmark");
        if (checkmark != null)
        {
            Animator animator = checkmark.GetComponent<Animator>();
            if (animator != null)
            {
                animator.enabled = false;
            }
            checkmark.gameObject.SetActive(false);
            view.ToggleCheckmark = checkmark.gameObject;
        }
        BoxCollider collider = toggle.GetComponent<BoxCollider>();
        if (collider != null)
        {
            collider.center = new Vector3(ToggleColliderX, 0f, 0f);
            collider.size = new Vector3(ToggleColliderWidth, RowHeight, collider.size.z);
        }
        MonoBehaviour208 click = toggle.AddComponent<MonoBehaviour208>();
        click.value37 = new UnityEvent();
        view.ToggleClick = click;

        ConfigureToggleLabel(root, toggle.transform, view);
    }

    private static void ConfigureToggleLabel(Transform root, Transform toggle, AuthPanelView view)
    {
        Transform tile = root.Find("Header/Tile");
        if (tile == null)
        {
            return;
        }
        GameObject labelObject = Object.Instantiate(tile.gameObject, toggle);
        labelObject.name = "Label";
        labelObject.transform.localScale = Vector3.one;
        labelObject.transform.localRotation = Quaternion.identity;
        MonoBehaviour419 label = labelObject.GetComponent<MonoBehaviour419>();
        if (label == null)
        {
            return;
        }
        StyleLabel(label, 16, 270, 28);
        label.Enum067Prop1 = Class232.Enum067.Left;
        label.Enum074Prop2 = MonoBehaviour301.Enum074.Left;
        label.TextProp75 = VlbsLocalization.Get("auth_have_account");
        labelObject.transform.localPosition = new Vector3(42f, 0f, -0.05f);
        view.ToggleLabel = label;
    }

    private static void ConfigureButton(Transform root, AuthPanelView view)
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
            collider.size = new Vector3(320f, 54f, collider.size.z);
        }
        MonoBehaviour419 label = yes.GetComponent<MonoBehaviour419>();
        if (label != null)
        {
            StyleLabel(label, 18, 320, 40);
            label.Enum067Prop1 = Class232.Enum067.Center;
            label.Enum074Prop2 = MonoBehaviour301.Enum074.Center;
            label.TextProp75 = string.Empty;
            view.ButtonLabel = label;
        }
        yes.localPosition = new Vector3(0f, 0f, -0.06f);
        MonoBehaviour208 click = yes.GetComponent<MonoBehaviour208>();
        if (click == null)
        {
            click = yes.gameObject.AddComponent<MonoBehaviour208>();
        }
        click.value37 = new UnityEvent();
        view.ButtonClick = click;
    }

    internal static void SetRowPosition(GameObject row, float y)
    {
        if (row != null)
        {
            row.transform.localPosition = new Vector3(0f, y, -0.05f);
        }
    }

    internal static void StyleLabel(MonoBehaviour419 label, int fontSize, int width, int height)
    {
        label.NumberProp145 = fontSize;
        label.NumberProp83 = width;
        label.NumberProp84 = height;
    }

    internal static void SetWidgetWidth(Transform transform, int width)
    {
        MonoBehaviour301 widget = transform.GetComponent<MonoBehaviour301>();
        if (widget != null)
        {
            widget.NumberProp83 = width;
        }
    }

    internal static void SetWidgetSize(Transform transform, int width, int height)
    {
        MonoBehaviour301 widget = transform.GetComponent<MonoBehaviour301>();
        if (widget == null)
        {
            return;
        }
        widget.NumberProp83 = width;
        widget.NumberProp84 = height;
    }
}
