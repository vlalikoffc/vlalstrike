namespace Vlbs.Protocol
{
    public static class VlbsChatMessages
    {
        public static byte[] EncodeSend(VlbsChatSend message)
        {
            VlbsWriter writer = new VlbsWriter();
            writer.WriteUInt64(message.RequestId);
            writer.WriteString(message.Text ?? string.Empty);
            return writer.ToArray();
        }

        public static VlbsChatSend ParseSend(byte[] payload)
        {
            VlbsReader reader = new VlbsReader(payload);
            VlbsChatSend message = new VlbsChatSend();
            message.RequestId = reader.ReadUInt64();
            message.Text = reader.ReadString();
            reader.EnsureEnded();
            return message;
        }

        public static byte[] EncodeResult(VlbsChatResult message)
        {
            VlbsWriter writer = new VlbsWriter();
            writer.WriteUInt64(message.RequestId);
            writer.WriteBool(message.Ok);
            writer.WriteByte((byte)message.ErrorCode);
            WriteMessage(writer, message.Message);
            return writer.ToArray();
        }

        public static VlbsChatResult ParseResult(byte[] payload)
        {
            VlbsReader reader = new VlbsReader(payload);
            VlbsChatResult message = new VlbsChatResult();
            message.RequestId = reader.ReadUInt64();
            message.Ok = reader.ReadBool();
            message.ErrorCode = (VlbsErrorCode)reader.ReadByte();
            message.Message = ReadMessage(reader);
            reader.EnsureEnded();
            return message;
        }

        public static byte[] EncodeHistory(VlbsChatHistory message)
        {
            VlbsWriter writer = new VlbsWriter();
            writer.WriteInt32(message.Limit);
            return writer.ToArray();
        }

        public static VlbsChatHistory ParseHistory(byte[] payload)
        {
            VlbsReader reader = new VlbsReader(payload);
            VlbsChatHistory message = new VlbsChatHistory();
            message.Limit = reader.ReadInt32();
            reader.EnsureEnded();
            return message;
        }

        public static byte[] EncodeHistoryResult(VlbsChatHistoryResult message)
        {
            VlbsWriter writer = new VlbsWriter();
            VlbsChatMessage[] messages = message.Messages ?? new VlbsChatMessage[0];
            VlbsCodecIO.WriteCount(writer, messages.Length, VlbsConstants.MaxChatHistory, "chat history");
            for (int i = 0; i < messages.Length; i++)
            {
                WriteMessage(writer, messages[i]);
            }
            return writer.ToArray();
        }

        public static VlbsChatHistoryResult ParseHistoryResult(byte[] payload)
        {
            VlbsReader reader = new VlbsReader(payload);
            VlbsChatHistoryResult message = new VlbsChatHistoryResult();
            int count = VlbsCodecIO.ReadCount(reader, VlbsConstants.MaxChatHistory, "chat history");
            VlbsChatMessage[] messages = new VlbsChatMessage[count];
            for (int i = 0; i < count; i++)
            {
                messages[i] = ReadMessage(reader);
            }
            message.Messages = messages;
            reader.EnsureEnded();
            return message;
        }

        public static byte[] EncodePush(VlbsChatPush message)
        {
            VlbsWriter writer = new VlbsWriter();
            WriteMessage(writer, message.Message);
            return writer.ToArray();
        }

        public static VlbsChatPush ParsePush(byte[] payload)
        {
            VlbsReader reader = new VlbsReader(payload);
            VlbsChatPush message = new VlbsChatPush();
            message.Message = ReadMessage(reader);
            reader.EnsureEnded();
            return message;
        }

        public static void WriteMessage(VlbsWriter writer, VlbsChatMessage message)
        {
            if (message == null)
            {
                message = new VlbsChatMessage();
            }
            writer.WriteInt64(message.Id);
            writer.WriteInt32(message.AccountId);
            writer.WriteString(message.Name ?? string.Empty);
            writer.WriteString(message.Text ?? string.Empty);
            writer.WriteInt64(message.SentAt);
        }

        public static VlbsChatMessage ReadMessage(VlbsReader reader)
        {
            VlbsChatMessage message = new VlbsChatMessage();
            message.Id = reader.ReadInt64();
            message.AccountId = reader.ReadInt32();
            message.Name = reader.ReadString();
            message.Text = reader.ReadString();
            message.SentAt = reader.ReadInt64();
            return message;
        }
    }
}
