using Vlbs.Protocol;

public static class VlbsErrorText
{
    public static string For(VlbsErrorCode code)
    {
        switch (code)
        {
            case VlbsErrorCode.NotAuthenticated: return VlbsLocalization.Get("menu_error_not_authenticated");
            case VlbsErrorCode.SessionExpired: return VlbsLocalization.Get("menu_error_not_authenticated");
            case VlbsErrorCode.ItemNotFound: return VlbsLocalization.Get("menu_error_item_not_found");
            case VlbsErrorCode.AlreadyOwned: return VlbsLocalization.Get("menu_error_already_owned");
            case VlbsErrorCode.InsufficientFunds: return VlbsLocalization.Get("menu_error_insufficient_funds");
            case VlbsErrorCode.NotOwned: return VlbsLocalization.Get("menu_error_not_owned");
            case VlbsErrorCode.Locked: return VlbsLocalization.Get("menu_error_locked");
            case VlbsErrorCode.Cooldown: return VlbsLocalization.Get("menu_error_cooldown");
            case VlbsErrorCode.BadState: return VlbsLocalization.Get("menu_error_bad_state");
            case VlbsErrorCode.NotAvailable: return VlbsLocalization.Get("menu_error_not_available");
            case VlbsErrorCode.RateLimited: return VlbsLocalization.Get("menu_error_rate_limit");
            case VlbsErrorCode.InvalidName: return VlbsLocalization.Get("menu_error_invalid_name");
            default: return VlbsLocalization.Get("menu_error_internal");
        }
    }

    public static string For(VlbsClientError error)
    {
        switch (error)
        {
            case VlbsClientError.Timeout: return VlbsLocalization.Get("menu_error_timeout");
            case VlbsClientError.Disconnected: return VlbsLocalization.Get("menu_error_disconnected");
            case VlbsClientError.Busy: return VlbsLocalization.Get("menu_error_busy");
            case VlbsClientError.BadResponse: return VlbsLocalization.Get("menu_error_bad_response");
            case VlbsClientError.ServerNotFound: return VlbsLocalization.Get("menu_error_not_connected");
            default: return VlbsLocalization.Get("menu_error_internal");
        }
    }

    public static string NotConnected()
    {
        return VlbsLocalization.Get("menu_error_not_connected");
    }
}
