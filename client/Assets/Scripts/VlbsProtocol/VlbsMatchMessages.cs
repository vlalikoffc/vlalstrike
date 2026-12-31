using System;

namespace Vlbs.Protocol
{
    public sealed class VlbsRelayRequest
    {
        public int RoomId { get; set; }
        public byte EventCode { get; set; }
        public byte Flags { get; set; }
        public int TargetActor { get; set; }
        public byte[] Payload { get; set; } = new byte[0];
    }

    public sealed class VlbsRelayEvent
    {
        public int RoomId { get; set; }
        public uint Seq { get; set; }
        public int SenderActor { get; set; }
        public byte EventCode { get; set; }
        public byte Flags { get; set; }
        public int TargetActor { get; set; }
        public byte[] Payload { get; set; } = new byte[0];
    }

    public sealed class VlbsMatchSnapshot
    {
        public int RoomId { get; set; }
        public ulong SnapshotId { get; set; }
        public uint Seq { get; set; }
        public ushort ChunkIndex { get; set; }
        public ushort ChunkCount { get; set; }
        public uint TotalBytes { get; set; }
        public byte[] Data { get; set; } = new byte[0];
    }

    public static class VlbsMatchMessages
    {
        public static byte[] EncodeRelayRequest(VlbsRelayRequest message)
        {
            VlbsWriter writer = new VlbsWriter();
            writer.WriteInt32(message.RoomId);
            writer.WriteByte(message.EventCode);
            writer.WriteByte(message.Flags);
            writer.WriteInt32(message.TargetActor);
            WritePayload(writer, message.Payload);
            return writer.ToArray();
        }

        public static VlbsRelayRequest ParseRelayRequest(byte[] payload)
        {
            VlbsReader reader = new VlbsReader(payload);
            VlbsRelayRequest message = new VlbsRelayRequest
            {
                RoomId = reader.ReadInt32(),
                EventCode = reader.ReadByte(),
                Flags = reader.ReadByte(),
                TargetActor = reader.ReadInt32(),
                Payload = reader.ReadBytes(VlbsConstants.MaxEventBytes)
            };
            reader.EnsureEnded();
            return message;
        }

        public static byte[] EncodeRelayEvent(VlbsRelayEvent message)
        {
            VlbsWriter writer = new VlbsWriter();
            writer.WriteInt32(message.RoomId);
            writer.WriteUInt32(message.Seq);
            writer.WriteInt32(message.SenderActor);
            writer.WriteByte(message.EventCode);
            writer.WriteByte(message.Flags);
            writer.WriteInt32(message.TargetActor);
            WritePayload(writer, message.Payload);
            return writer.ToArray();
        }

        public static VlbsRelayEvent ParseRelayEvent(byte[] payload)
        {
            VlbsReader reader = new VlbsReader(payload);
            VlbsRelayEvent message = new VlbsRelayEvent
            {
                RoomId = reader.ReadInt32(),
                Seq = reader.ReadUInt32(),
                SenderActor = reader.ReadInt32(),
                EventCode = reader.ReadByte(),
                Flags = reader.ReadByte(),
                TargetActor = reader.ReadInt32(),
                Payload = reader.ReadBytes(VlbsConstants.MaxEventBytes)
            };
            reader.EnsureEnded();
            return message;
        }

        public static byte[] EncodeSnapshot(VlbsMatchSnapshot message)
        {
            ValidateChunkRange(message.ChunkIndex, message.ChunkCount);
            byte[] data = message.Data ?? new byte[0];
            if (data.Length > VlbsConstants.MaxSnapshotChunkBytes)
            {
                throw new VlbsProtocolException(
                    "Snapshot chunk is too large", VlbsErrorCode.SnapshotTooLarge);
            }
            if (message.TotalBytes > VlbsConstants.MaxSnapshotBytes)
            {
                throw new VlbsProtocolException(
                    "Snapshot is too large", VlbsErrorCode.SnapshotTooLarge);
            }
            VlbsWriter writer = new VlbsWriter();
            writer.WriteInt32(message.RoomId);
            writer.WriteUInt64(message.SnapshotId);
            writer.WriteUInt32(message.Seq);
            writer.WriteUInt16(message.ChunkIndex);
            writer.WriteUInt16(message.ChunkCount);
            writer.WriteUInt32(message.TotalBytes);
            writer.WriteBytes(data);
            return writer.ToArray();
        }

        public static VlbsMatchSnapshot ParseSnapshot(byte[] payload)
        {
            VlbsReader reader = new VlbsReader(payload);
            VlbsMatchSnapshot message = new VlbsMatchSnapshot
            {
                RoomId = reader.ReadInt32(),
                SnapshotId = reader.ReadUInt64(),
                Seq = reader.ReadUInt32(),
                ChunkIndex = reader.ReadUInt16(),
                ChunkCount = reader.ReadUInt16(),
                TotalBytes = reader.ReadUInt32()
            };
            if (message.TotalBytes > VlbsConstants.MaxSnapshotBytes)
            {
                throw new VlbsProtocolException(
                    "Snapshot is too large", VlbsErrorCode.SnapshotTooLarge);
            }
            ValidateChunkRange(message.ChunkIndex, message.ChunkCount);
            message.Data = reader.ReadBytes(ushort.MaxValue);
            if (message.Data.Length > VlbsConstants.MaxSnapshotChunkBytes)
            {
                throw new VlbsProtocolException(
                    "Snapshot chunk is too large", VlbsErrorCode.SnapshotTooLarge);
            }
            reader.EnsureEnded();
            return message;
        }

        private static void WritePayload(VlbsWriter writer, byte[] payload)
        {
            byte[] data = payload ?? new byte[0];
            if (data.Length > VlbsConstants.MaxEventBytes)
            {
                throw new VlbsProtocolException("Event payload is too large");
            }
            writer.WriteBytes(data);
        }

        private static void ValidateChunkRange(ushort chunkIndex, ushort chunkCount)
        {
            if (chunkCount == 0 || chunkIndex >= chunkCount)
            {
                throw new VlbsProtocolException("Invalid snapshot chunk range");
            }
        }
    }
}
