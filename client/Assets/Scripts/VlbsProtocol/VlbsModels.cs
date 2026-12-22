namespace Vlbs.Protocol
{
    public sealed class VlbsDiscover
    {
        public ulong Nonce { get; set; }
    }

    public sealed class VlbsServerInfo
    {
        public ulong Nonce { get; set; }
        public ulong ServerId { get; set; }
        public string ServerName { get; set; } = string.Empty;
        public ushort ProtocolVersion { get; set; }
        public string AppVersion { get; set; } = string.Empty;
        public ushort Players { get; set; }
        public ushort MaxPlayers { get; set; }
        public ushort Rooms { get; set; }
        public uint Features { get; set; }
        public long Timestamp { get; set; }
    }

    public sealed class VlbsHello
    {
        public ushort ClientVersion { get; set; }
        public string ClientId { get; set; } = string.Empty;
        public ulong Nonce { get; set; }
    }

    public sealed class VlbsWelcome
    {
        public ulong SessionId { get; set; }
        public string ServerName { get; set; } = string.Empty;
        public long ServerTime { get; set; }
        public ushort MaxPlayers { get; set; }
        public ushort HeartbeatMs { get; set; }
    }

    public sealed class VlbsAuthRegister
    {
        public string Login { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
    }

    public sealed class VlbsAuthLogin
    {
        public string Login { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public sealed class VlbsAuthResume
    {
        public string Token { get; set; } = string.Empty;
    }

    public sealed class VlbsProfile
    {
        public long AccountId { get; set; }
        public string Login { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public long Money { get; set; }
        public long Gold { get; set; }
        public long Xp { get; set; }
        public int Level { get; set; }
        public int Kills { get; set; }
        public int Deaths { get; set; }
        public int Headshots { get; set; }
        public long PlayTime { get; set; }
    }

    public sealed class VlbsAuthResult
    {
        public bool Ok { get; set; }
        public VlbsErrorCode ErrorCode { get; set; }
        public string Token { get; set; } = string.Empty;
        public VlbsProfile Profile { get; set; } = new VlbsProfile();
    }

    public sealed class VlbsPing
    {
        public ulong Nonce { get; set; }
    }

    public sealed class VlbsPong
    {
        public ulong Nonce { get; set; }
        public long ServerTime { get; set; }
    }

    public sealed class VlbsError
    {
        public VlbsErrorCode Code { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
