using System;
using System.Collections.Generic;
using Vlbs.Protocol;
using Vlbs.Server.Rooms;

namespace Vlbs.Server.Relay
{
    // Тело снимка (версия 2, little-endian): свойства комнаты, мастер, Seq, участники
    // с props акторов и буфер последних broadcast-событий.
    internal static class MatchSnapshots
    {
        private const byte FormatVersion = 2;
        private const int MaxCustomModes = 32;

        public static byte[] Build(RoomState room, RelayRoomState state)
        {
            VlbsWriter writer = new VlbsWriter();
            writer.WriteByte(FormatVersion);
            WriteProperties(writer, room, state);
            WriteMembers(writer, room);
            WriteEvents(writer, state);
            return writer.ToArray();
        }

        public static VlbsMatchSnapshot[] Split(
            int roomId, ulong snapshotId, uint seq, byte[] data)
        {
            byte[] body = data ?? new byte[0];
            if (body.Length > VlbsConstants.MaxSnapshotBytes)
            {
                throw new VlbsProtocolException(
                    "Snapshot is too large", VlbsErrorCode.SnapshotTooLarge);
            }
            int chunkSize = VlbsConstants.MaxSnapshotChunkBytes;
            int chunkCount = body.Length == 0
                ? 1
                : (body.Length + chunkSize - 1) / chunkSize;
            VlbsMatchSnapshot[] chunks = new VlbsMatchSnapshot[chunkCount];
            for (int i = 0; i < chunkCount; i++)
            {
                int offset = i * chunkSize;
                int count = Math.Min(chunkSize, body.Length - offset);
                byte[] chunk = new byte[Math.Max(count, 0)];
                if (count > 0)
                {
                    Buffer.BlockCopy(body, offset, chunk, 0, count);
                }
                chunks[i] = new VlbsMatchSnapshot
                {
                    RoomId = roomId,
                    SnapshotId = snapshotId,
                    Seq = seq,
                    ChunkIndex = (ushort)i,
                    ChunkCount = (ushort)chunkCount,
                    TotalBytes = (uint)body.Length,
                    Data = chunk
                };
            }
            return chunks;
        }

        private static void WriteProperties(
            VlbsWriter writer, RoomState room, RelayRoomState state)
        {
            writer.WriteString(room.Map ?? string.Empty);
            writer.WriteString(room.PreviousMap ?? string.Empty);
            writer.WriteString(room.NextMap ?? string.Empty);
            writer.WriteBool(room.Of);
            writer.WriteByte(room.Ml);
            VlbsCodecIO.WriteIntArray(
                writer, room.C1 ?? new int[0], MaxCustomModes, "custom modes");
            writer.WriteInt32(room.C2);
            writer.WriteString(room.C3 ?? string.Empty);
            writer.WriteInt32((int)room.MasterAccountId);
            writer.WriteUInt32(state.Seq);
            writer.WriteByte(room.Mode);
            writer.WriteInt32(room.OnlyWeaponId);
            writer.WriteByte(room.Round);
            writer.WriteByte(room.MaxPlayers);
            writer.WriteBool(room.Bomb2);
        }

        private static void WriteMembers(VlbsWriter writer, RoomState room)
        {
            writer.WriteUInt16((ushort)room.Members.Count);
            for (int i = 0; i < room.Members.Count; i++)
            {
                RoomMember member = room.Members[i];
                writer.WriteInt32((int)member.AccountId);
                writer.WriteString(member.Name ?? string.Empty);
                writer.WriteBool(member.Online);
                writer.WriteBool(member.AccountId == room.MasterAccountId);
                writer.WriteBytes(VlbsEventPayload.EncodeProps(member.Props));
            }
        }

        private static void WriteEvents(VlbsWriter writer, RelayRoomState state)
        {
            RelayEventRecord[] events = state.BufferSnapshot();
            writer.WriteUInt16((ushort)events.Length);
            for (int i = 0; i < events.Length; i++)
            {
                RelayEventRecord record = events[i];
                writer.WriteUInt32(record.Seq);
                writer.WriteInt32(record.SenderActor);
                writer.WriteByte(record.EventCode);
                writer.WriteByte(record.Flags);
                writer.WriteInt32(record.TargetActor);
                writer.WriteBytes(record.Payload ?? new byte[0]);
            }
        }
    }
}
