using System;
using System.Text;
using Vlbs.Protocol;
using Xunit;

namespace Vlbs.Tests
{
    public class ProtocolTests
    {
        [Fact]
        public void Envelope_Has22ByteHeaderAndLittleEndianFields()
        {
            byte[] datagram = VlbsMessageCodec.EncodeDatagram(VlbsPacketType.Ping, new VlbsPing { Nonce = 0x0102030405060708UL }, 0x1122334455667788UL, 7);
            Assert.Equal(22 + 8, datagram.Length);
            Assert.Equal(new byte[] { 0x56, 0x4C, 0x42, 0x53 }, datagram[0..4]);
            Assert.Equal(VlbsConstants.ProtocolVersion, datagram[4]);
            Assert.Equal((byte)VlbsPacketType.Ping, datagram[5]);
            Assert.Equal(0, datagram[6]);
            Assert.Equal(0, datagram[7]);
            Assert.Equal(0x88, datagram[8]);
            Assert.Equal(7, datagram[16]);
            Assert.Equal(0, datagram[17]);
            Assert.Equal(8, datagram[20]);
            Assert.Equal(0, datagram[21]);

            VlbsPacket decoded = VlbsPacketCodec.Decode(datagram);
            Assert.Equal(VlbsPacketType.Ping, decoded.Type);
            Assert.Equal(0x1122334455667788UL, decoded.SessionId);
            Assert.Equal(7u, decoded.Sequence);
            VlbsPing ping = VlbsMessages.ParsePing(decoded.Payload);
            Assert.Equal(0x0102030405060708UL, ping.Nonce);
        }

        [Fact]
        public void AllMessages_RoundtripThroughCodec()
        {
            Roundtrip(VlbsPacketType.Discover, new VlbsDiscover { Nonce = 11 });
            Roundtrip(VlbsPacketType.ServerInfo, new VlbsServerInfo
            {
                Nonce = 12, ServerId = 13, ServerName = "Сервер", ProtocolVersion = 1, AppVersion = "6.1.4",
                Players = 3, MaxPlayers = 64, Rooms = 2, Features = 9, Timestamp = 1234567890123
            });
            Roundtrip(VlbsPacketType.Hello, new VlbsHello { ClientVersion = 1, ClientId = "client-1", Nonce = 14 });
            Roundtrip(VlbsPacketType.Welcome, new VlbsWelcome
            {
                SessionId = 15, ServerName = "VLBS", ServerTime = 99, MaxPlayers = 64, HeartbeatMs = 5000
            });
            Roundtrip(VlbsPacketType.AuthRegister, new VlbsAuthRegister { Login = "player_1", Password = "secret1", DisplayName = "Игрок" });
            Roundtrip(VlbsPacketType.AuthLogin, new VlbsAuthLogin { Login = "player_1", Password = "secret1" });
            Roundtrip(VlbsPacketType.AuthResume, new VlbsAuthResume { Token = "abc" });
            Roundtrip(VlbsPacketType.AuthResult, new VlbsAuthResult
            {
                Ok = true, ErrorCode = VlbsErrorCode.None, Token = "token",
                Profile = new VlbsProfile
                {
                    AccountId = 77, Login = "player_1", DisplayName = "Игрок", Money = -1, Gold = 2, Xp = 3,
                    Level = 4, Kills = 5, Deaths = 6, Headshots = 7, PlayTime = 8
                }
            });
            Roundtrip(VlbsPacketType.Ping, new VlbsPing { Nonce = 16 });
            Roundtrip(VlbsPacketType.Pong, new VlbsPong { Nonce = 17, ServerTime = 18 });
            Roundtrip(VlbsPacketType.Error, new VlbsError { Code = VlbsErrorCode.RateLimited, Message = "slow down" });
        }

        [Fact]
        public void Encode_RejectsTooLargePayload()
        {
            VlbsProtocolException error = Assert.Throws<VlbsProtocolException>(() => VlbsPacketCodec.Encode(new VlbsPacket
            {
                Type = VlbsPacketType.Error,
                Payload = new byte[VlbsConstants.MaxPayloadLength + 1]
            }));
            Assert.Equal(VlbsErrorCode.BadProtocol, error.ErrorCode);
        }

        [Fact]
        public void Decode_RejectsShortBadMagicBadVersionAndLengthMismatch()
        {
            Assert.Throws<VlbsProtocolException>(() => VlbsPacketCodec.Decode(new byte[21]));
            Assert.Throws<VlbsProtocolException>(() => VlbsPacketCodec.Decode(null));

            byte[] valid = VlbsMessageCodec.EncodeDatagram(VlbsPacketType.Ping, new VlbsPing { Nonce = 1 });

            byte[] badMagic = (byte[])valid.Clone();
            badMagic[0] = 0;
            Assert.Throws<VlbsProtocolException>(() => VlbsPacketCodec.Decode(badMagic));

            byte[] badVersion = (byte[])valid.Clone();
            badVersion[4] = 1;
            VlbsProtocolException versionError = Assert.Throws<VlbsProtocolException>(() => VlbsPacketCodec.Decode(badVersion));
            Assert.Equal(VlbsErrorCode.BadVersion, versionError.ErrorCode);

            byte[] truncated = new byte[valid.Length - 1];
            Array.Copy(valid, truncated, truncated.Length);
            Assert.Throws<VlbsProtocolException>(() => VlbsPacketCodec.Decode(truncated));

            byte[] extended = new byte[valid.Length + 1];
            Array.Copy(valid, extended, valid.Length);
            Assert.Throws<VlbsProtocolException>(() => VlbsPacketCodec.Decode(extended));
        }

        [Fact]
        public void Reader_RejectsInvalidBoolUtf8AndTrailingBytes()
        {
            VlbsReader badBool = new VlbsReader(new byte[] { 2 });
            Assert.Throws<VlbsProtocolException>(() => badBool.ReadBool());

            VlbsWriter writer = new VlbsWriter();
            writer.WriteUInt16(2);
            writer.WriteByte(0xC3);
            writer.WriteByte(0x28);
            VlbsReader badUtf8 = new VlbsReader(writer.ToArray());
            Assert.Throws<VlbsProtocolException>(() => badUtf8.ReadString());

            VlbsReader trailing = new VlbsReader(new byte[] { 1, 2 });
            trailing.ReadByte();
            Assert.Throws<VlbsProtocolException>(() => trailing.EnsureEnded());

            Assert.Throws<VlbsProtocolException>(() => VlbsMessages.ParseDiscover(new byte[] { 1, 2, 3 }));
        }

        [Fact]
        public void Writer_StringLimitIs4096Bytes()
        {
            VlbsWriter writer = new VlbsWriter();
            writer.WriteString(new string('a', VlbsConstants.MaxStringBytes));
            VlbsReader reader = new VlbsReader(writer.ToArray());
            Assert.Equal(VlbsConstants.MaxStringBytes, reader.ReadString().Length);

            VlbsWriter tooLong = new VlbsWriter();
            Assert.Throws<VlbsProtocolException>(() => tooLong.WriteString(new string('я', 2049)));
        }

        [Fact]
        public void Reader_RejectsDeclaredStringLongerThanLimitWithoutAllocating()
        {
            VlbsWriter writer = new VlbsWriter();
            writer.WriteUInt16((ushort)(VlbsConstants.MaxStringBytes + 1));
            VlbsReader reader = new VlbsReader(writer.ToArray());
            Assert.Throws<VlbsProtocolException>(() => reader.ReadString());
        }

        [Fact]
        public void UnicodeStrings_SurviveRoundtrip()
        {
            VlbsAuthRegister original = new VlbsAuthRegister { Login = "test", Password = "пароль-😀", DisplayName = "Тест 🚀" };
            byte[] payload = VlbsMessages.EncodeAuthRegister(original);
            VlbsAuthRegister decoded = VlbsMessages.ParseAuthRegister(payload);
            Assert.Equal(original.Password, decoded.Password);
            Assert.Equal(original.DisplayName, decoded.DisplayName);
        }

        [Fact]
        public void Sequence_DoesNotOverflowHeader()
        {
            byte[] datagram = VlbsMessageCodec.EncodeDatagram(VlbsPacketType.Ping, new VlbsPing(), 0, uint.MaxValue);
            Assert.Equal(uint.MaxValue, VlbsPacketCodec.Decode(datagram).Sequence);
        }

        private static void Roundtrip(VlbsPacketType type, object message)
        {
            byte[] datagram = VlbsMessageCodec.EncodeDatagram(type, message, 123, 45);
            VlbsPacket packet = VlbsPacketCodec.Decode(datagram);
            Assert.Equal(type, packet.Type);
            Assert.Equal(123UL, packet.SessionId);
            Assert.Equal(45u, packet.Sequence);
            object decoded = VlbsMessageCodec.DecodePayload(packet.Type, packet.Payload);
            Assert.Equal(
                System.Text.Json.JsonSerializer.Serialize(message),
                System.Text.Json.JsonSerializer.Serialize(decoded));
        }
    }
}
