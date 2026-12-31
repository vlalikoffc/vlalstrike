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
                case VlbsPacketType.MenuRequest: return VlbsMenuMessages.EncodeRequest((VlbsMenuRequest)message);
                case VlbsPacketType.MenuResponse: return VlbsMenuMessages.EncodeResponse((VlbsMenuResponse)message);
                case VlbsPacketType.ProfileSync: return VlbsMenuMessages.EncodeProfileSync((VlbsProfileSync)message);
                case VlbsPacketType.SocialRequest: return VlbsSocialMessages.EncodeRequest((VlbsSocialRequest)message);
                case VlbsPacketType.SocialResponse: return VlbsSocialMessages.EncodeResponse((VlbsSocialResponse)message);
                case VlbsPacketType.SocialSync: return VlbsSocialMessages.EncodeSync((VlbsSocialSync)message);
                case VlbsPacketType.ChatSend: return VlbsChatMessages.EncodeSend((VlbsChatSend)message);
                case VlbsPacketType.ChatResult: return VlbsChatMessages.EncodeResult((VlbsChatResult)message);
                case VlbsPacketType.ChatHistory: return VlbsChatMessages.EncodeHistory((VlbsChatHistory)message);
                case VlbsPacketType.ChatHistoryResult: return VlbsChatMessages.EncodeHistoryResult((VlbsChatHistoryResult)message);
                case VlbsPacketType.ChatPush: return VlbsChatMessages.EncodePush((VlbsChatPush)message);
                case VlbsPacketType.IconRequest: return VlbsIconMessages.EncodeRequest((VlbsIconRequest)message);
                case VlbsPacketType.IconChunk: return VlbsIconMessages.EncodeChunk((VlbsIconChunk)message);
                case VlbsPacketType.RoomRequest: return VlbsRoomMessages.EncodeRequest((VlbsRoomRequest)message);
                case VlbsPacketType.RoomResponse: return VlbsRoomMessages.EncodeResponse((VlbsRoomResponse)message);
                case VlbsPacketType.RoomSync: return VlbsRoomMessages.EncodeSync((VlbsRoomSync)message);
                case VlbsPacketType.RoomListPush: return VlbsRoomMessages.EncodeListPush((VlbsRoomListPush)message);
                case VlbsPacketType.MatchSnapshot: return VlbsMatchMessages.EncodeSnapshot((VlbsMatchSnapshot)message);
                case VlbsPacketType.RelayRequest: return VlbsMatchMessages.EncodeRelayRequest((VlbsRelayRequest)message);
                case VlbsPacketType.RelayEvent: return VlbsMatchMessages.EncodeRelayEvent((VlbsRelayEvent)message);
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
                case VlbsPacketType.MenuRequest: return VlbsMenuMessages.ParseRequest(payload);
                case VlbsPacketType.MenuResponse: return VlbsMenuMessages.ParseResponse(payload);
                case VlbsPacketType.ProfileSync: return VlbsMenuMessages.ParseProfileSync(payload);
                case VlbsPacketType.SocialRequest: return VlbsSocialMessages.ParseRequest(payload);
                case VlbsPacketType.SocialResponse: return VlbsSocialMessages.ParseResponse(payload);
                case VlbsPacketType.SocialSync: return VlbsSocialMessages.ParseSync(payload);
                case VlbsPacketType.ChatSend: return VlbsChatMessages.ParseSend(payload);
                case VlbsPacketType.ChatResult: return VlbsChatMessages.ParseResult(payload);
                case VlbsPacketType.ChatHistory: return VlbsChatMessages.ParseHistory(payload);
                case VlbsPacketType.ChatHistoryResult: return VlbsChatMessages.ParseHistoryResult(payload);
                case VlbsPacketType.ChatPush: return VlbsChatMessages.ParsePush(payload);
                case VlbsPacketType.IconRequest: return VlbsIconMessages.ParseRequest(payload);
                case VlbsPacketType.IconChunk: return VlbsIconMessages.ParseChunk(payload);
                case VlbsPacketType.RoomRequest: return VlbsRoomMessages.ParseRequest(payload);
                case VlbsPacketType.RoomResponse: return VlbsRoomMessages.ParseResponse(payload);
                case VlbsPacketType.RoomSync: return VlbsRoomMessages.ParseSync(payload);
                case VlbsPacketType.RoomListPush: return VlbsRoomMessages.ParseListPush(payload);
                case VlbsPacketType.MatchSnapshot: return VlbsMatchMessages.ParseSnapshot(payload);
                case VlbsPacketType.RelayRequest: return VlbsMatchMessages.ParseRelayRequest(payload);
                case VlbsPacketType.RelayEvent: return VlbsMatchMessages.ParseRelayEvent(payload);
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
