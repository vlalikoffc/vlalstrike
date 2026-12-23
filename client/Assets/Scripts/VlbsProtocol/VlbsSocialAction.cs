namespace Vlbs.Protocol
{
    public enum VlbsSocialAction : byte
    {
        GetFriends = 1,
        FriendRequestSend = 2,
        FriendRequestRespond = 3,
        FriendRemove = 4,
        PlayerInfo = 5,
        GetSocial = 6,

        GetClan = 11,
        ClanCreate = 12,
        ClanInvite = 13,
        ClanInviteRespond = 14,
        ClanKick = 15,
        ClanLeave = 16,
        ClanDelete = 17,
        ClanChatSend = 18,
        ClanChatHistory = 19,
        ClanTransferLeadership = 20
    }
}
