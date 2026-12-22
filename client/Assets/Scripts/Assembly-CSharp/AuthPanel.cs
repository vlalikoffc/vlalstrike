using System.Text.RegularExpressions;
using UnityEngine;
using Vlbs.Protocol;

public sealed class AuthPanel : MonoBehaviour
{
    private const string TokenKey = "vlbs_token";
    private const string LoginKey = "vlbs_login";

    private static readonly Regex LoginPattern = new Regex("^[a-zA-Z0-9_-]{3,16}$");

    private static AuthPanel _instance;

    private AuthPanelView _view;
    private bool _loginMode;
    private bool _busy;

    public static void Show()
    {
        if (_instance == null)
        {
            GameObject host = new GameObject("AuthPanelController");
            _instance = host.AddComponent<AuthPanel>();
        }
        _instance.Open();
    }

    private void OnDestroy()
    {
        if (_instance == this)
        {
            _instance = null;
        }
    }

    private void Open()
    {
        if (_view == null || _view.Root == null)
        {
            _view = AuthPanelLayout.Build();
            if (_view == null)
            {
                MonoBehaviour067.Method00549(VlbsLocalization.Get("auth_error_server"), 3f);
                return;
            }
            _view.ButtonClick.value37.AddListener(OnSubmitClicked);
            _view.ToggleClick.value37.AddListener(OnToggleClicked);
        }
        _view.Root.SetActive(true);
        _busy = false;
        ClearInputs();
        VlbsClient.EnsureExists();
        string token = PlayerPrefs.GetString(TokenKey, string.Empty);
        if (!string.IsNullOrEmpty(token))
        {
            ApplyMode(true);
            SetBusy(true, VlbsLocalization.Get("auth_connecting"));
            VlbsClient.Instance.Resume(token, OnResumeOutcome);
            return;
        }
        ApplyMode(false);
    }

    private void ApplyMode(bool loginMode)
    {
        _loginMode = loginMode;
        AuthPanelLayout.ApplyLayout(_view, loginMode);
        RefreshTexts();
        if (loginMode)
        {
            PrefillSavedLogin();
        }
    }

    private void RefreshTexts()
    {
        _view.TitleLabel.TextProp75 = VlbsLocalization.Get(_loginMode ? "auth_title_login" : "auth_title_register");
        _view.ButtonLabel.TextProp75 = VlbsLocalization.Get(_loginMode ? "auth_sign_in" : "auth_register");
        _view.ToggleLabel.TextProp75 = VlbsLocalization.Get("auth_have_account");
        _view.LoginInput.TextProp32 = VlbsLocalization.Get("auth_login_placeholder");
        _view.PasswordInput.TextProp32 = VlbsLocalization.Get("auth_password_placeholder");
        _view.RepeatInput.TextProp32 = VlbsLocalization.Get("auth_repeat_placeholder");
    }

    private void ClearInputs()
    {
        _view.LoginInput.TextProp34 = string.Empty;
        _view.PasswordInput.TextProp34 = string.Empty;
        _view.RepeatInput.TextProp34 = string.Empty;
    }

    private void PrefillSavedLogin()
    {
        string saved = PlayerPrefs.GetString(LoginKey, string.Empty);
        if (saved.Length == 0)
        {
            return;
        }
        if (string.IsNullOrEmpty(_view.LoginInput.TextProp34))
        {
            _view.LoginInput.TextProp34 = saved;
        }
    }

    private void OnToggleClicked()
    {
        if (_busy || _view == null)
        {
            return;
        }
        ApplyMode(!_loginMode);
        if (!_loginMode)
        {
            _view.RepeatInput.TextProp34 = string.Empty;
        }
    }

    private void OnSubmitClicked()
    {
        if (_busy || _view == null)
        {
            return;
        }
        string login = (_view.LoginInput.TextProp34 ?? string.Empty).Trim();
        string password = _view.PasswordInput.TextProp34 ?? string.Empty;
        if (login.Length == 0 || password.Length == 0)
        {
            ShowError("auth_error_empty_fields");
            return;
        }
        if (!LoginPattern.IsMatch(login))
        {
            ShowError("auth_error_login_format");
            return;
        }
        if (_loginMode)
        {
            SubmitLogin(login, password);
            return;
        }
        string repeat = _view.RepeatInput.TextProp34 ?? string.Empty;
        if (repeat.Length == 0)
        {
            ShowError("auth_error_empty_fields");
            return;
        }
        if (password.Length < VlbsConstants.MinPasswordLength || password.Length > VlbsConstants.MaxPasswordLength)
        {
            ShowError("auth_error_password_format");
            return;
        }
        if (password != repeat)
        {
            ShowError("auth_error_password_mismatch");
            return;
        }
        DeselectInputs();
        SetBusy(true, VlbsLocalization.Get("auth_registering"));
        VlbsClient.Instance.Register(login, password, login, OnAuthOutcome);
    }

    private void SubmitLogin(string login, string password)
    {
        DeselectInputs();
        SetBusy(true, VlbsLocalization.Get("auth_logging_in"));
        VlbsClient.Instance.Login(login, password, OnAuthOutcome);
    }

    private void DeselectInputs()
    {
        _view.LoginInput.Method03797(false);
        _view.PasswordInput.Method03797(false);
        _view.RepeatInput.Method03797(false);
    }

    private void OnAuthOutcome(VlbsAuthOutcome outcome)
    {
        if (this == null || _view == null)
        {
            return;
        }
        SetBusy(false, string.Empty);
        if (outcome.Ok)
        {
            FinishSuccess(outcome.Result);
            return;
        }
        ShowErrorFor(outcome.Error);
    }

    private void OnResumeOutcome(VlbsAuthOutcome outcome)
    {
        if (this == null || _view == null)
        {
            return;
        }
        SetBusy(false, string.Empty);
        if (outcome.Ok)
        {
            FinishSuccess(outcome.Result);
            return;
        }
        if (outcome.Error == VlbsClientError.SessionExpired || outcome.Error == VlbsClientError.BadCredentials)
        {
            PlayerPrefs.DeleteKey(TokenKey);
            PlayerPrefs.Save();
        }
        ApplyMode(true);
        ShowErrorFor(outcome.Error);
    }

    private void FinishSuccess(VlbsAuthResult result)
    {
        if (result == null || result.Profile == null)
        {
            SetBusy(false, string.Empty);
            ShowErrorFor(VlbsClientError.BadResponse);
            return;
        }
        PlayerPrefs.SetString(TokenKey, result.Token ?? string.Empty);
        PlayerPrefs.SetString(LoginKey, result.Profile.Login ?? string.Empty);
        PlayerPrefs.Save();
        VlbsAccountMapper.Apply(result.Profile);
        SetBusy(false, string.Empty);
        if (_view != null && _view.Root != null)
        {
            _view.Root.SetActive(false);
        }
        MonoBehaviour005.Method00376("AccountConnected");
        MonoBehaviour005.Method00376("AccountUpdate");
        MonoBehaviour096.Method00006();
        MonoBehaviour003.Method00331("Menu");
    }

    private void SetBusy(bool busy, string text)
    {
        _busy = busy;
        MonoBehaviour003.Method00330(busy, text ?? string.Empty);
    }

    private void ShowError(string key)
    {
        MonoBehaviour067.Method00549(VlbsLocalization.Get(key), 3f);
    }

    private void ShowErrorFor(VlbsClientError error)
    {
        ShowError(ErrorKey(error));
    }

    private static string ErrorKey(VlbsClientError error)
    {
        switch (error)
        {
            case VlbsClientError.InvalidLogin: return "auth_error_login_format";
            case VlbsClientError.WeakPassword: return "auth_error_password_format";
            case VlbsClientError.LoginTaken: return "auth_error_login_taken";
            case VlbsClientError.BadCredentials: return "auth_error_bad_credentials";
            case VlbsClientError.SessionExpired: return "auth_error_session_expired";
            case VlbsClientError.RateLimited: return "auth_error_rate_limited";
            case VlbsClientError.BadVersion: return "auth_error_bad_version";
            case VlbsClientError.ServerNotFound: return "auth_error_server_not_found";
            case VlbsClientError.Timeout: return "auth_error_timeout";
            case VlbsClientError.Disconnected: return "auth_error_disconnected";
            default: return "auth_error_server";
        }
    }
}
