using System;
using UnityEngine;

public sealed class ServerConfirmPanel : MonoBehaviour
{
    private static ServerConfirmPanel _instance;

    private ServerConfirmPanelView _view;
    private Action _onConfirm;

    public static void Show(string title, string message, string confirmLabel, Action onConfirm)
    {
        ServerConfirmPanel panel = _instance;
        if (panel == null)
        {
            GameObject host = new GameObject("ServerConfirmPanelController");
            panel = host.AddComponent<ServerConfirmPanel>();
            _instance = panel;
        }
        panel.Open(title, message, confirmLabel, onConfirm);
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

    private void Open(string title, string message, string confirmLabel, Action onConfirm)
    {
        if (_view == null || _view.Root == null)
        {
            _view = ServerConfirmPanelLayout.Build();
            if (_view == null)
            {
                _onConfirm = null;
                MonoBehaviour067.Method00549(VlbsLocalization.Get("auth_error_server"), 3f);
                return;
            }
            _view.ConfirmClick.value37.AddListener(OnConfirmClicked);
            _view.CancelClick.value37.AddListener(OnCancelClicked);
        }
        _onConfirm = onConfirm;
        _view.Root.SetActive(true);
        _view.TitleLabel.TextProp75 = title ?? string.Empty;
        _view.MessageLabel.TextProp75 = message ?? string.Empty;
        _view.ConfirmLabel.TextProp75 = confirmLabel ?? string.Empty;
        _view.CancelLabel.TextProp75 = VlbsLocalization.Get("server_add_cancel");
    }

    private void OnCancelClicked()
    {
        _onConfirm = null;
        HideInternal();
    }

    private void OnConfirmClicked()
    {
        Action callback = _onConfirm;
        _onConfirm = null;
        HideInternal();
        if (callback != null)
        {
            callback();
        }
    }

    private void HideInternal()
    {
        if (_view != null && _view.Root != null)
        {
            _view.Root.SetActive(false);
        }
    }
}
