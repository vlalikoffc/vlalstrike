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

        Error = 0x7F
    }
}
