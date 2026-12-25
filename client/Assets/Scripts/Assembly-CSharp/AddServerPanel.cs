using UnityEngine;

public sealed class AddServerPanel : MonoBehaviour
{
    private static AddServerPanel _instance;

    private AddServerPanelView _view;
    private VlbsServerEntry _editing;

    public static void Show()
    {
        ShowInternal(null);
    }

    public static void ShowEdit(VlbsServerEntry entry)
    {
        if (entry == null)
        {
            return;
        }
        ShowInternal(entry);
    }

    private static void ShowInternal(VlbsServerEntry entry)
    {
        AddServerPanel panel = _instance;
        if (panel == null)
        {
            GameObject host = new GameObject("AddServerPanelController");
            panel = host.AddComponent<AddServerPanel>();
            _instance = panel;
        }
        panel.Open(entry);
    }

    public static void Hide()
    {
        if (_instance != null)
        {
            _instance.HideInternal();
        }
    }

    private void OnDestroy()
    {
        if (_view != null && _view.Root != null)
        {
            Destroy(_view.Root);
        }
        if (_instance == this)
        {
            _instance = null;
        }
    }

    private void Open(VlbsServerEntry entry)
    {
        _editing = entry;
        if (_view == null || _view.Root == null)
        {
            _view = AddServerPanelLayout.Build();
            if (_view == null)
            {
                _editing = null;
                MonoBehaviour067.Method00549(VlbsLocalization.Get("auth_error_server"), 3f);
                return;
            }
            _view.ConfirmClick.value37.AddListener(OnConfirmClicked);
            _view.CancelClick.value37.AddListener(OnCancelClicked);
        }
        _view.Root.SetActive(true);
        RefreshTexts();
        if (_editing != null)
        {
            _view.NameInput.TextProp34 = _editing.Name ?? string.Empty;
            _view.AddressInput.TextProp34 = _editing.Host + ":" + _editing.Port;
        }
        else
        {
            _view.NameInput.TextProp34 = VlbsServerStore.NextDefaultName();
            _view.AddressInput.TextProp34 = string.Empty;
        }
        _view.NameInput.Method03797(false);
        _view.AddressInput.Method03797(false);
    }

    private void RefreshTexts()
    {
        bool editing = _editing != null;
        _view.TitleLabel.TextProp75 = editing
            ? VlbsServerListTexts.EditTitle
            : VlbsLocalization.Get("server_add_title");
        _view.ConfirmLabel.TextProp75 = editing
            ? VlbsServerListTexts.EditConfirm
            : VlbsLocalization.Get("server_add_confirm");
        _view.CancelLabel.TextProp75 = VlbsLocalization.Get("server_add_cancel");
        _view.NameInput.TextProp32 = VlbsLocalization.Get("server_add_name_placeholder");
        _view.AddressInput.TextProp32 = VlbsLocalization.Get("server_add_address_placeholder");
    }

    private void HideInternal()
    {
        _editing = null;
        if (_view != null && _view.Root != null)
        {
            _view.Root.SetActive(false);
        }
    }

    private void OnCancelClicked()
    {
        HideInternal();
    }

    private void OnConfirmClicked()
    {
        if (_view == null)
        {
            return;
        }
        string name = (_view.NameInput.TextProp34 ?? string.Empty).Trim();
        string address = (_view.AddressInput.TextProp34 ?? string.Empty).Trim();
        if (address.Length == 0)
        {
            ShowError("server_add_error_empty");
            return;
        }
        string host;
        int port;
        if (!VlbsServerStore.TryParseAddress(address, out host, out port))
        {
            ShowError("server_add_error_address");
            return;
        }
        if (_editing != null)
        {
            SaveEdit(host, port, name);
            return;
        }
        if (VlbsServerStore.Contains(host, port))
        {
            ShowError("server_add_error_duplicate");
            return;
        }
        if (name.Length == 0)
        {
            name = VlbsServerStore.NextDefaultName();
        }
        VlbsServerEntry entry = new VlbsServerEntry { Host = host, Port = port, Name = name };
        if (!VlbsServerStore.Add(entry))
        {
            ShowError("server_add_error_duplicate");
            return;
        }
        HideInternal();
        VlbsServerFlow.OnServerAdded();
    }

    private void SaveEdit(string host, int port, string name)
    {
        bool sameAddress = host == _editing.Host && port == _editing.Port;
        if (!sameAddress && VlbsServerStore.Contains(host, port))
        {
            ShowError("server_add_error_duplicate");
            return;
        }
        if (name.Length == 0)
        {
            name = host + ":" + port;
        }
        VlbsServerEntry updated = new VlbsServerEntry { Host = host, Port = port, Name = name };
        if (!VlbsServerStore.Update(_editing, updated))
        {
            ShowError("server_add_error_duplicate");
            return;
        }
        HideInternal();
        VlbsServerFlow.OnServerAdded();
    }

    private static void ShowError(string key)
    {
        MonoBehaviour067.Method00549(VlbsLocalization.Get(key), 3f);
    }
}
