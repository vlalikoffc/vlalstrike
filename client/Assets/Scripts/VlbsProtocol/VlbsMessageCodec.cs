using System;

namespace Vlbs.Protocol
{
    public static class VlbsMessageCodec
    {
        public static byte[] EncodePayload(VlbsPacketType type, object message)
        {
            switch (type)
            {
                case VlbsPacketType.Discover: return VlbsMessages.EncodeDiscover((VlbsDiscover)message);
                case VlbsPacketType.ServerInfo: return VlbsMessages.EncodeServerInfo((VlbsServerInfo)message);
                case VlbsPacketType.Hello: return VlbsMessages.EncodeHello((VlbsHello)message);
                case VlbsPacketType.Welcome: return VlbsMessages.EncodeWelcome((VlbsWelcome)message);
                case VlbsPacketType.AuthRegister: return VlbsMessages.EncodeAuthRegister((VlbsAuthRegister)message);
                case VlbsPacketType.AuthLogin: return VlbsMessages.EncodeAuthLogin((VlbsAuthLogin)message);
                case VlbsPacketType.AuthResume: return VlbsMessages.EncodeAuthResume((VlbsAuthResume)message);
                case VlbsPacketType.AuthResult: return VlbsMessages.EncodeAuthResult((VlbsAuthResult)message);
                case VlbsPacketType.Ping: return VlbsMessages.EncodePing((VlbsPing)message);
                case VlbsPacketType.Pong: return VlbsMessages.EncodePong((VlbsPong)message);
                case VlbsPacketType.Error: return VlbsMessages.EncodeError((VlbsError)message);
                default: throw new VlbsProtocolException("Unsupported packet type " + type);
            }
        }

        public static object DecodePayload(VlbsPacketType type, byte[] payload)
        {
            switch (type)
            {
                case VlbsPacketType.Discover: return VlbsMessages.ParseDiscover(payload);
                case VlbsPacketType.ServerInfo: return VlbsMessages.ParseServerInfo(payload);
                case VlbsPacketType.Hello: return VlbsMessages.ParseHello(payload);
                case VlbsPacketType.Welcome: return VlbsMessages.ParseWelcome(payload);
                case VlbsPacketType.AuthRegister: return VlbsMessages.ParseAuthRegister(payload);
                case VlbsPacketType.AuthLogin: return VlbsMessages.ParseAuthLogin(payload);
                case VlbsPacketType.AuthResume: return VlbsMessages.ParseAuthResume(payload);
                case VlbsPacketType.AuthResult: return VlbsMessages.ParseAuthResult(payload);
                case VlbsPacketType.Ping: return VlbsMessages.ParsePing(payload);
                case VlbsPacketType.Pong: return VlbsMessages.ParsePong(payload);
                case VlbsPacketType.Error: return VlbsMessages.ParseError(payload);
                default: throw new VlbsProtocolException("Unsupported packet type " + type);
            }
        }

        public static byte[] EncodeDatagram(VlbsPacketType type, object message, ulong sessionId = 0, uint sequence = 0)
        {
            return VlbsPacketCodec.Encode(new VlbsPacket
            {
                Type = type,
                SessionId = sessionId,
                Sequence = sequence,
                Payload = EncodePayload(type, message)
            });
        }
    }
}
