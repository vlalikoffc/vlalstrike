using System;
using System.Text.Json;
using Vlbs.Protocol;
using Xunit;

namespace Vlbs.Tests
{
    public class ChatProtocolTests
    {
        [Fact]
        public void ChatMessages_RoundtripThroughCodec()
        {
            Roundtrip(VlbsPacketType.ChatSend, new VlbsChatSend { RequestId = 901, Text = "Привет всем!" });
            Roundtrip(VlbsPacketType.ChatResult, new VlbsChatResult
            {
                RequestId = 901, Ok = true, ErrorCode = VlbsErrorCode.None, Message = BuildMessage(1)
            });
            Roundtrip(VlbsPacketType.ChatResult, new VlbsChatResult
            {
                RequestId = 902, Ok = false, ErrorCode = VlbsErrorCode.MessageTooLong
            });
            Roundtrip(VlbsPacketType.ChatHistory, new VlbsChatHistory { Limit = 50 });
            Roundtrip(VlbsPacketType.ChatHistoryResult, new VlbsChatHistoryResult
            {
                Messages = new[] { BuildMessage(1), BuildMessage(2) }
            });
            Roundtrip(VlbsPacketType.ChatPush, new VlbsChatPush { Message = BuildMessage(3) });
        }

        [Fact]
        public void ChatHistoryResult_With100LongMessages_FitsIntoPayloadLimit()
        {
            VlbsChatMessage[] messages = new VlbsChatMessage[VlbsConstants.MaxChatHistory];
            string longText = new string('я', 100);
            for (int i = 0; i < messages.Length; i++)
            {
                messages[i] = new VlbsChatMessage
                {
                    Id = i + 1, AccountId = i + 1, Name = new string('И', 32),
                    Text = longText, SentAt = 1700000000000L + i
                };
            }
            VlbsChatHistoryResult result = new VlbsChatHistoryResult { Messages = messages };
            byte[] datagram = VlbsMessageCodec.EncodeDatagram(VlbsPacketType.ChatHistoryResult, result);
            VlbsPacket packet = VlbsPacketCodec.Decode(datagram);
            Assert.True(packet.Payload.Length < VlbsConstants.MaxPayloadLength);
            VlbsChatHistoryResult decoded = (VlbsChatHistoryResult)VlbsMessageCodec.DecodePayload(packet.Type, packet.Payload);
            Assert.Equal(JsonSerializer.Serialize(result), JsonSerializer.Serialize(decoded));
            Assert.Equal(VlbsConstants.MaxChatHistory, decoded.Messages.Length);
        }

        [Fact]
        public void ChatHistoryResult_RejectsMoreThan100Messages()
        {
            VlbsChatHistoryResult tooMany = new VlbsChatHistoryResult
            {
                Messages = new VlbsChatMessage[VlbsConstants.MaxChatHistory + 1]
            };
            Assert.Throws<VlbsProtocolException>(() => VlbsChatMessages.EncodeHistoryResult(tooMany));

            VlbsWriter writer = new VlbsWriter();
            writer.WriteUInt16(VlbsConstants.MaxChatHistory + 1);
            byte[] payload = writer.ToArray();
            Assert.Throws<VlbsProtocolException>(() => VlbsChatMessages.ParseHistoryResult(payload));
        }

        [Fact]
        public void ChatHistory_AcceptsBoundaryLimitsWithoutCrashing()
        {
            Roundtrip(VlbsPacketType.ChatHistory, new VlbsChatHistory { Limit = 0 });
            Roundtrip(VlbsPacketType.ChatHistory, new VlbsChatHistory { Limit = 101 });
            Roundtrip(VlbsPacketType.ChatHistoryResult, new VlbsChatHistoryResult());
        }

        [Fact]
        public void ChatMessages_RejectTrailingBytesAndTruncation()
        {
            AssertRejectsTrailingAndTruncated(VlbsPacketType.ChatSend, new VlbsChatSend { RequestId = 1, Text = "привет" });
            AssertRejectsTrailingAndTruncated(VlbsPacketType.ChatResult, new VlbsChatResult
            {
                RequestId = 2, Ok = true, Message = BuildMessage(4)
            });
            AssertRejectsTrailingAndTruncated(VlbsPacketType.ChatHistory, new VlbsChatHistory { Limit = 10 });
            AssertRejectsTrailingAndTruncated(VlbsPacketType.ChatHistoryResult, new VlbsChatHistoryResult
            {
                Messages = new[] { BuildMessage(5) }
            });
            AssertRejectsTrailingAndTruncated(VlbsPacketType.ChatPush, new VlbsChatPush { Message = BuildMessage(6) });
        }

        private static void Roundtrip(VlbsPacketType type, object message)
        {
            byte[] datagram = VlbsMessageCodec.EncodeDatagram(type, message, 66, 4);
            VlbsPacket packet = VlbsPacketCodec.Decode(datagram);
            Assert.Equal(type, packet.Type);
            object decoded = VlbsMessageCodec.DecodePayload(packet.Type, packet.Payload);
            Assert.Equal(JsonSerializer.Serialize(message), JsonSerializer.Serialize(decoded));
        }

        private static void AssertRejectsTrailingAndTruncated(VlbsPacketType type, object message)
        {
            byte[] payload = VlbsMessageCodec.EncodePayload(type, message);
            byte[] trailing = new byte[payload.Length + 1];
            Array.Copy(payload, trailing, payload.Length);
            Assert.Throws<VlbsProtocolException>(() => VlbsMessageCodec.DecodePayload(type, trailing));
            byte[] truncated = new byte[payload.Length - 1];
            Array.Copy(payload, truncated, truncated.Length);
            Assert.Throws<VlbsProtocolException>(() => VlbsMessageCodec.DecodePayload(type, truncated));
        }

        private static VlbsChatMessage BuildMessage(long id)
        {
            return new VlbsChatMessage
            {
                Id = id, AccountId = 2, Name = "Игрок", Text = "Привет из чата 😀",
                SentAt = 1700000000000L + id
            };
        }
    }
}
