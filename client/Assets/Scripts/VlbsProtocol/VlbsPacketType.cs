namespace Vlbs.Protocol
{
    public enum VlbsPacketType : byte
    {
        Discover = 0x01,
        ServerInfo = 0x02,

        Hello = 0x10,
        Welcome = 0x11,

        AuthRegister = 0x20,
        AuthLogin = 0x21,
        AuthResume = 0x22,
        AuthResult = 0x23,

        Ping = 0x30,
        Pong = 0x31,

        MenuRequest = 0x40,
        MenuResponse = 0x41,
        ProfileSync = 0x42,

        SocialRequest = 0x50,
        SocialResponse = 0x51,
        SocialSync = 0x52,

        ChatSend = 0x60,
        ChatResult = 0x61,
        ChatHistory = 0x62,
        ChatHistoryResult = 0x63,
        ChatPush = 0x64,

        IconRequest = 0x70,
        IconChunk = 0x71,

        RoomRequest = 0x80,
        RoomResponse = 0x81,
        RoomSync = 0x82,
        RoomListPush = 0x83,
        MatchSnapshot = 0x84,
        RelayRequest = 0x85,
        RelayEvent = 0x86,

        MatchInput = 0x90,
        MatchCommand = 0x91,
        MatchState = 0x92,
        MatchEvent = 0x93,
        MatchReady = 0x94,

        Error = 0x7F
    }
}
