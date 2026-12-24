namespace Vlbs.Protocol
{
    public static class VlbsConstants
    {
        public const int DefaultPort = 14883;
        public const byte ProtocolVersion = 3;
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
        // Живые данные: любое актуальное состояние сервера (комнаты, список, профиль, соц,
        // лобби, матч...) обязано пересылаться/проверяться не реже этого интервала, даже
        // без изменений; после RealtimeStaleTimeoutMs клиент считает данные устаревшими.
        public const int RealtimeSyncIntervalMs = 2000;
        public const int RealtimeStaleTimeoutMs = 6000;
        public const int DefaultMaxPlayers = 1536;
        public const int MaxServerPlayers = 4096;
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

        public const int MaxRooms = 128;
        public const int MinRoomPlayers = 4;
        public const int StandardRoomPlayers = 12;
        public const int MaxRoomPlayers = 32;
        public const int MaxRoomNameLength = 32;
        public const int MaxMapNameLength = 64;
        public const int MaxRoomPasswordLength = 32;
        public const int MaxRoomList = 128;
        public const int MaxRoomPlayersInDetail = 32;
        public const uint FeatureRooms = 1u;
        public const uint FeatureMatch = 2u;

        public const int MaxMatchInputsPerPacket = 4;
        public const int MaxInputBytes = 96;
        public const int MaxCommandBytes = 64;
        public const int MaxStateBytes = 1200;
        public const int MaxEventBytes = 1200;
        public const int MaxSnapshotChunkBytes = 24 * 1024;
        public const int MaxSnapshotBytes = 64 * 1024;
        public const int MaxEntities = 512;
        public const int MaxBufferedEvents = 256;
    }
}
