namespace Vlbs.Protocol
{
    public enum VlbsErrorCode : byte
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
        Internal = 9
    }
}
