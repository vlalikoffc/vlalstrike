using System;
using Vlbs.Protocol;
using Xunit;

namespace Vlbs.Tests
{
    internal sealed class SnapshotChunks
    {
        public VlbsMatchSnapshot First;
        public byte[] Data;
    }

    internal static class SnapshotTestSupport
    {
        public static SnapshotChunks Collect(TestClient client)
        {
            VlbsMatchSnapshot first = ReadChunk(client);
            Assert.True(first.ChunkCount >= 1);
            VlbsMatchSnapshot[] chunks = new VlbsMatchSnapshot[first.ChunkCount];
            chunks[first.ChunkIndex] = first;
            for (int i = 1; i < first.ChunkCount; i++)
            {
                VlbsMatchSnapshot chunk = ReadChunk(client);
                Assert.Equal(first.RoomId, chunk.RoomId);
                Assert.Equal(first.SnapshotId, chunk.SnapshotId);
                Assert.Equal(first.Seq, chunk.Seq);
                Assert.Equal(first.TotalBytes, chunk.TotalBytes);
                Assert.Equal(first.ChunkCount, chunk.ChunkCount);
                Assert.True(chunk.ChunkIndex < chunk.ChunkCount);
                chunks[chunk.ChunkIndex] = chunk;
            }
            byte[] data = new byte[first.TotalBytes];
            int offset = 0;
            for (int i = 0; i < chunks.Length; i++)
            {
                Assert.NotNull(chunks[i]);
                Buffer.BlockCopy(chunks[i].Data, 0, data, offset, chunks[i].Data.Length);
                offset += chunks[i].Data.Length;
            }
            Assert.Equal(first.TotalBytes, (uint)offset);
            return new SnapshotChunks { First = first, Data = data };
        }

        public static int[] ReadIntArray(VlbsReader reader)
        {
            int count = reader.ReadUInt16();
            int[] values = new int[count];
            for (int i = 0; i < count; i++)
            {
                values[i] = reader.ReadInt32();
            }
            return values;
        }

        public static void SkipProperties(VlbsReader reader)
        {
            reader.ReadString();
            reader.ReadString();
            reader.ReadString();
            reader.ReadBool();
            reader.ReadByte();
            ReadIntArray(reader);
            reader.ReadInt32();
            reader.ReadString();
            reader.ReadInt32();
            reader.ReadUInt32();
            reader.ReadByte();
            reader.ReadInt32();
            reader.ReadByte();
            reader.ReadByte();
            reader.ReadBool();
        }

        public static int ActorFromAccount(long accountId)
        {
            return 1 + (int)(accountId & 0xFFFFF);
        }

        private static VlbsMatchSnapshot ReadChunk(TestClient client)
        {
            ReceivedPacket received = client.Next();
            Assert.Equal(VlbsPacketType.MatchSnapshot, received.Packet.Type);
            Assert.Equal((byte)0, received.Channel);
            return received.As<VlbsMatchSnapshot>();
        }
    }
}
