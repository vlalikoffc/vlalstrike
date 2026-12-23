using System;

namespace Vlbs.Protocol
{
    public static class VlbsIconMessages
    {
        public static byte[] EncodeRequest(VlbsIconRequest message)
        {
            VlbsWriter writer = new VlbsWriter();
            writer.WriteUInt64(message.RequestId);
            writer.WriteInt32(message.Offset);
            return writer.ToArray();
        }

        public static VlbsIconRequest ParseRequest(byte[] payload)
        {
            VlbsReader reader = new VlbsReader(payload);
            VlbsIconRequest message = new VlbsIconRequest
            {
                RequestId = reader.ReadUInt64(),
                Offset = reader.ReadInt32()
            };
            reader.EnsureEnded();
            return message;
        }

        public static byte[] EncodeChunk(VlbsIconChunk message)
        {
            VlbsWriter writer = new VlbsWriter();
            writer.WriteUInt64(message.RequestId);
            writer.WriteInt32(message.Offset);
            writer.WriteInt32(message.TotalSize);
            writer.WriteBool(message.Last);
            writer.WriteBytes(message.Data ?? Array.Empty<byte>());
            return writer.ToArray();
        }

        public static VlbsIconChunk ParseChunk(byte[] payload)
        {
            VlbsReader reader = new VlbsReader(payload);
            VlbsIconChunk message = new VlbsIconChunk
            {
                RequestId = reader.ReadUInt64(),
                Offset = reader.ReadInt32(),
                TotalSize = reader.ReadInt32(),
                Last = reader.ReadBool(),
                Data = reader.ReadBytes(VlbsConstants.IconChunkSize)
            };
            reader.EnsureEnded();
            return message;
        }
    }
}
