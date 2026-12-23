namespace Vlbs.Protocol
{
    internal static class VlbsCodecIO
    {
        public static int ReadCount(VlbsReader reader, int max, string field)
        {
            int count = reader.ReadUInt16();
            if (count > max)
            {
                throw new VlbsProtocolException(field + " count exceeds limit");
            }
            return count;
        }

        public static void WriteCount(VlbsWriter writer, int count, int max, string field)
        {
            if (count > max)
            {
                throw new VlbsProtocolException(field + " count exceeds limit");
            }
            writer.WriteUInt16((ushort)count);
        }

        public static int[] ReadIntArray(VlbsReader reader, int max, string field)
        {
            int count = ReadCount(reader, max, field);
            int[] values = new int[count];
            for (int i = 0; i < count; i++)
            {
                values[i] = reader.ReadInt32();
            }
            return values;
        }

        public static void WriteIntArray(VlbsWriter writer, int[] values, int max, string field)
        {
            int count = values == null ? 0 : values.Length;
            WriteCount(writer, count, max, field);
            for (int i = 0; i < count; i++)
            {
                writer.WriteInt32(values[i]);
            }
        }
    }
}
