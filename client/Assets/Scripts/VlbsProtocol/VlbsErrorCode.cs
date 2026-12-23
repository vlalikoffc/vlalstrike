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
        Internal = 9,

        NotAuthenticated = 10,
        UnknownAction = 11,
        ItemNotFound = 12,
        AlreadyOwned = 13,
        InsufficientFunds = 14,
        NotOwned = 15,
        Locked = 16,
        Cooldown = 17,
        BadState = 18,
        NotAvailable = 19,

        NotAllowed = 20,
        PlayerNotFound = 21,
        AlreadyFriends = 22,
        FriendListFull = 23,
        AlreadyRequested = 24,
        RequestNotFound = 25,
        AlreadyInClan = 26,
        NotInClan = 27,
        ClanTagTaken = 28,
        ClanFull = 29,
        NotClanLeader = 30,
        InviteNotFound = 31,
        LeaderCannotLeave = 32,
        MessageTooLong = 33,
        InvalidText = 34,
        InvalidName = 35,
        InvalidTag = 36
    }
}
