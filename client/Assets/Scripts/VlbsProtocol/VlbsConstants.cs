namespace Vlbs.Protocol
{
    public static class VlbsConstants
    {
        public const int DefaultPort = 14883;
        public const byte ProtocolVersion = 2;
        public const string AppVersion = "6.1.4";
        public const string ConnectionKey = "VLBS";

        public const int HeaderSize = 22;
        public const int MaxPayloadLength = 65535;
        public const int MaxStringBytes = 4096;

        public const int MinLoginLength = 3;
        public const int MaxLoginLength = 16;
        public const int MinPasswordLength = 6;
        public const int MaxPasswordLength = 64;
        public const int MaxDisplayNameLength = 32;

        public const int SessionLifetimeDays = 30;
        public const int HeartbeatIntervalMs = 5000;
        public const int DefaultMaxPlayers = 100;
        public const string DefaultServerName = "VLBS Server";

        public const int MaxIconBytes = 8 * 1024 * 1024;
        public const int IconChunkSize = 24 * 1024;

        public const int MaxProfileWeapons = 128;
        public const int MaxOwnedSkins = 1024;
        public const int MaxFireStats = 1024;
        public const int MaxWeaponStickers = 1024;
        public const int MaxStickerSlots = 16;
        public const int MaxStickerCounts = 64;
        public const int MaxPlayerSkins = 64;
        public const int MaxProfileFriends = 64;
        public const int MaxSocialEntries = 64;
        public const int MaxChatHistory = 100;
    }
}
