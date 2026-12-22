namespace Vlbs.Protocol
{
    public static class VlbsConstants
    {
        public const int DefaultPort = 14883;
        public const byte ProtocolVersion = 1;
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
        public const int DefaultMaxPlayers = 64;
        public const string DefaultServerName = "VLBS Server";
    }
}
