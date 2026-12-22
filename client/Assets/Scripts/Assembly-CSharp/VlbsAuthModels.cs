using System;
using Vlbs.Protocol;

public enum VlbsClientError
{
    None = 0,
    BadProtocol = 1,
    BadVersion = 2,
    InvalidLogin = 3,
    WeakPassword = 4,
    LoginTaken = 5,
    BadCredentials = 6,
    SessionExpired = 7,
    RateLimited = 8,
    Internal = 9,
    ServerNotFound = 100,
    Timeout = 101,
    Disconnected = 102,
    Busy = 103,
    BadResponse = 104
}

public sealed class VlbsAuthOutcome
{
    public bool Ok { get; private set; }
    public VlbsClientError Error { get; private set; }
    public VlbsAuthResult Result { get; private set; }

    public static VlbsAuthOutcome Success(VlbsAuthResult result)
    {
        return new VlbsAuthOutcome
        {
            Ok = true,
            Error = VlbsClientError.None,
            Result = result
        };
    }

    public static VlbsAuthOutcome Fail(VlbsClientError error)
    {
        return new VlbsAuthOutcome
        {
            Ok = false,
            Error = error,
            Result = null
        };
    }

    public static VlbsClientError FromServerCode(VlbsErrorCode code)
    {
        switch (code)
        {
            case VlbsErrorCode.None: return VlbsClientError.None;
            case VlbsErrorCode.BadProtocol: return VlbsClientError.BadProtocol;
            case VlbsErrorCode.BadVersion: return VlbsClientError.BadVersion;
            case VlbsErrorCode.InvalidLogin: return VlbsClientError.InvalidLogin;
            case VlbsErrorCode.WeakPassword: return VlbsClientError.WeakPassword;
            case VlbsErrorCode.LoginTaken: return VlbsClientError.LoginTaken;
            case VlbsErrorCode.BadCredentials: return VlbsClientError.BadCredentials;
            case VlbsErrorCode.SessionExpired: return VlbsClientError.SessionExpired;
            case VlbsErrorCode.RateLimited: return VlbsClientError.RateLimited;
            default: return VlbsClientError.Internal;
        }
    }
}

public static class VlbsLocalization
{
    public static string Get(string key)
    {
        string text = Class214.Method00607(key);
        return string.IsNullOrEmpty(text) ? key : text;
    }
}
