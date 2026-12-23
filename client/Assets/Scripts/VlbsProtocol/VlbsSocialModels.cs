namespace Vlbs.Protocol
{
    public enum VlbsSocialEvent : byte
    {
        FriendsChanged = 1,
        FriendRequestNew = 2,
        FriendPresence = 3,
        PlayerNameChanged = 4,
        ClanChanged = 5,
        ClanInviteNew = 6,
        ClanChatMessage = 7
    }

    public sealed class VlbsSocialRequest
    {
        public ulong RequestId { get; set; }
        public byte Action { get; set; }
        public int TargetId { get; set; }
        public int Value { get; set; }
        public ulong ClientMessageId { get; set; }
        public long Cursor { get; set; }
        public string Text { get; set; } = string.Empty;
        public string Extra { get; set; } = string.Empty;
    }

    public sealed class VlbsFriendEntry
    {
        public int AccountId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Level { get; set; }
        public bool Online { get; set; }
        public bool Playing { get; set; }
        public long LastSeenAt { get; set; }
    }

    public sealed class VlbsFriendRequestEntry
    {
        public int AccountId { get; set; }
        public string Name { get; set; } = string.Empty;
        public long CreatedAt { get; set; }
    }

    public sealed class VlbsFriendsSnapshot
    {
        public VlbsFriendEntry[] Friends { get; set; } = new VlbsFriendEntry[0];
        public VlbsFriendRequestEntry[] Incoming { get; set; } = new VlbsFriendRequestEntry[0];
        public VlbsFriendRequestEntry[] Outgoing { get; set; } = new VlbsFriendRequestEntry[0];
        public ulong Revision { get; set; }
    }

    public sealed class VlbsPlayerInfo
    {
        public int AccountId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Level { get; set; }
        public int Xp { get; set; }
        public int Kills { get; set; }
        public int Deaths { get; set; }
        public int Headshots { get; set; }
        public long PlaySeconds { get; set; }
        public long LastSeenAt { get; set; }
        public bool Online { get; set; }
    }

    public sealed class VlbsClanMember
    {
        public int AccountId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Level { get; set; }
        public bool Online { get; set; }
        public long LastSeenAt { get; set; }
    }

    public sealed class VlbsClanInvite
    {
        public int ClanId { get; set; }
        public string Tag { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public int InvitedBy { get; set; }
        public string InviterName { get; set; } = string.Empty;
        public long ExpiresAt { get; set; }
    }

    public sealed class VlbsClanSnapshot
    {
        public bool InClan { get; set; }
        public int ClanId { get; set; }
        public string Tag { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public int LeaderId { get; set; }
        public VlbsClanMember[] Members { get; set; } = new VlbsClanMember[0];
        public VlbsClanInvite[] Invites { get; set; } = new VlbsClanInvite[0];
        public ulong Revision { get; set; }
    }

    public sealed class VlbsSocialResponse
    {
        public ulong RequestId { get; set; }
        public byte Action { get; set; }
        public bool Ok { get; set; }
        public VlbsErrorCode Error { get; set; }
        public VlbsFriendsSnapshot Friends { get; set; }
        public VlbsClanSnapshot Clan { get; set; }
        public VlbsPlayerInfo PlayerInfo { get; set; }
        public VlbsChatMessage Message { get; set; }
        public VlbsChatMessage[] ChatHistory { get; set; }
    }

    public sealed class VlbsSocialSync
    {
        public ulong SyncId { get; set; }
        public byte Event { get; set; }
        public int AccountId { get; set; }
        public bool Online { get; set; }
        public bool Playing { get; set; }
        public long LastSeenAt { get; set; }
        public string Name { get; set; } = string.Empty;
        public VlbsFriendsSnapshot Friends { get; set; }
        public VlbsClanSnapshot Clan { get; set; }
        public VlbsClanInvite Invite { get; set; }
        public VlbsChatMessage Chat { get; set; }
    }
}
