namespace Vlbs.Protocol
{
    public enum VlbsRoomAction : byte
    {
        List = 1,
        Find = 2,
        Create = 3,
        Join = 4,
        QuickJoin = 5,
        Leave = 6,
        Kick = 7,
        SetSettings = 8,
        SetOpen = 9,
        Resync = 11,
        SetMap = 12,
        TransferMaster = 13
    }

    public static class VlbsRoomActions
    {
        public static bool IsKnown(byte action)
        {
            switch (action)
            {
                case (byte)VlbsRoomAction.List:
                case (byte)VlbsRoomAction.Find:
                case (byte)VlbsRoomAction.Create:
                case (byte)VlbsRoomAction.Join:
                case (byte)VlbsRoomAction.QuickJoin:
                case (byte)VlbsRoomAction.Leave:
                case (byte)VlbsRoomAction.Kick:
                case (byte)VlbsRoomAction.SetSettings:
                case (byte)VlbsRoomAction.SetOpen:
                case (byte)VlbsRoomAction.Resync:
                case (byte)VlbsRoomAction.SetMap:
                case (byte)VlbsRoomAction.TransferMaster:
                    return true;
                default:
                    return false;
            }
        }
    }

    public enum VlbsRoomSyncEvent : byte
    {
        Updated = 1,
        Closed = 2,
        Kicked = 3
    }

    public enum VlbsRoomListChange : byte
    {
        Upsert = 1,
        Remove = 2
    }

    public sealed class VlbsRoomFilter
    {
        public uint ModeMask { get; set; }
        public string Map { get; set; } = string.Empty;
        public byte MaxPlayers { get; set; }
        public byte MinPlayers { get; set; }
        public bool OpenOnly { get; set; }
        public bool NoPassword { get; set; }
        public bool JoinableOnly { get; set; }
    }

    public sealed class VlbsRoomSettings
    {
        public string Name { get; set; } = string.Empty;
        public byte Mode { get; set; }
        public string Map { get; set; } = string.Empty;
        public byte MaxPlayers { get; set; }
        public string Password { get; set; } = string.Empty;
        public bool ClearPassword { get; set; }
        public bool Closed { get; set; }
        public int OnlyWeaponId { get; set; }
        public bool Bomb2 { get; set; }
        public string PreviousMap { get; set; } = string.Empty;
        public string NextMap { get; set; } = string.Empty;
        public bool Of { get; set; }
        public byte Ml { get; set; }
        public int[] C1 { get; set; } = new int[0];
        public int C2 { get; set; }
        public string C3 { get; set; } = string.Empty;
        public byte Round { get; set; }
    }

    public sealed class VlbsRoomRequest
    {
        public ulong RequestId { get; set; }
        public byte Action { get; set; }
        public int RoomId { get; set; }
        public string RoomName { get; set; } = string.Empty;
        public int TargetAccountId { get; set; }
        public bool Open { get; set; }
        public string Password { get; set; } = string.Empty;
        public VlbsRoomFilter Filter { get; set; }
        public VlbsRoomSettings Settings { get; set; }
    }

    public sealed class VlbsRoomSummary
    {
        public int RoomId { get; set; }
        public string Name { get; set; } = string.Empty;
        public byte Mode { get; set; }
        public string Map { get; set; } = string.Empty;
        public byte MaxPlayers { get; set; }
        public byte PlayerCount { get; set; }
        public byte OnlineCount { get; set; }
        public bool IsOpen { get; set; }
        public bool HasPassword { get; set; }
        public bool InMatch { get; set; }
        public bool Bomb2 { get; set; }
        public int OnlyWeaponId { get; set; }
        public int MasterAccountId { get; set; }
        public ulong Revision { get; set; }
        public string PreviousMap { get; set; } = string.Empty;
        public string NextMap { get; set; } = string.Empty;
        public bool Of { get; set; }
        public byte Ml { get; set; }
        public int[] C1 { get; set; } = new int[0];
        public int C2 { get; set; }
        public string C3 { get; set; } = string.Empty;
        public byte Round { get; set; }
    }

    public sealed class VlbsRoomPlayer
    {
        public int AccountId { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool IsMaster { get; set; }
        public bool Online { get; set; }
    }

    public sealed class VlbsRoomDetail
    {
        public VlbsRoomSummary Summary { get; set; } = new VlbsRoomSummary();
        public VlbsRoomPlayer[] Players { get; set; } = new VlbsRoomPlayer[0];
    }

    public sealed class VlbsRoomResponse
    {
        public ulong RequestId { get; set; }
        public byte Action { get; set; }
        public bool Ok { get; set; }
        public VlbsErrorCode ErrorCode { get; set; }
        public VlbsRoomDetail Room { get; set; }
        public VlbsRoomSummary[] Rooms { get; set; } = new VlbsRoomSummary[0];
        public bool SuggestCreate { get; set; }
        public uint AvailableModeMask { get; set; }
    }

    public sealed class VlbsRoomSync
    {
        public int RoomId { get; set; }
        public ulong Revision { get; set; }
        public byte Event { get; set; }
        public VlbsRoomDetail Room { get; set; }
    }

    public sealed class VlbsRoomListPush
    {
        public ulong Revision { get; set; }
        public byte Change { get; set; }
        public int RoomId { get; set; }
        public VlbsRoomSummary Room { get; set; }
    }
}
