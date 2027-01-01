using System.Collections.Generic;
using System.Globalization;
using Vlbs.Protocol;

namespace Vlbs.Tests
{
    // Сборка payload в формате VlbsEventCodec для тестов relay/снапшотов.
    internal static class PropsPayload
    {
        private const byte TagByte = 2;
        private const byte TagInt = 6;
        private const byte TagString = 11;
        private const byte TagBytes = 12;
        private const byte TagProps = 16;

        public static KeyValuePair<string, byte[]> ByteKey(byte key, byte[] value)
        {
            return new KeyValuePair<string, byte[]>("b:" + key, value);
        }

        public static KeyValuePair<string, byte[]> StringKey(string key, byte[] value)
        {
            return new KeyValuePair<string, byte[]>("s:" + key, value);
        }

        public static KeyValuePair<string, byte[]> IntKey(int key, byte[] value)
        {
            return new KeyValuePair<string, byte[]>("i:" + key, value);
        }

        public static byte[] ByteValue(byte value)
        {
            return new[] { TagByte, value };
        }

        public static byte[] IntValue(int value)
        {
            VlbsWriter writer = new VlbsWriter(8);
            writer.WriteByte(TagInt);
            writer.WriteInt32(value);
            return writer.ToArray();
        }

        public static byte[] StringValue(string value)
        {
            VlbsWriter writer = new VlbsWriter(32);
            writer.WriteByte(TagString);
            writer.WriteString(value);
            return writer.ToArray();
        }

        public static byte[] BytesValue(byte[] value)
        {
            VlbsWriter writer = new VlbsWriter(value.Length + 8);
            writer.WriteByte(TagBytes);
            writer.WriteBytes(value);
            return writer.ToArray();
        }

        public static byte[] Props(params KeyValuePair<string, byte[]>[] entries)
        {
            VlbsWriter writer = new VlbsWriter(128);
            writer.WriteByte(TagProps);
            writer.WriteUInt16((ushort)entries.Length);
            for (int i = 0; i < entries.Length; i++)
            {
                WriteKey(writer, entries[i].Key);
                writer.WriteRaw(entries[i].Value);
            }
            return writer.ToArray();
        }

        public static byte[] Cacheable(byte value, params KeyValuePair<string, byte[]>[] extra)
        {
            KeyValuePair<string, byte[]>[] entries =
                new KeyValuePair<string, byte[]>[extra.Length + 1];
            entries[0] = ByteKey(247, ByteValue(value));
            for (int i = 0; i < extra.Length; i++)
            {
                entries[i + 1] = extra[i];
            }
            return Props(entries);
        }

        public static byte[] InternalProps(int actorId, byte[] rootProps)
        {
            return Props(
                ByteKey(253, IntValue(actorId)),
                ByteKey(251, rootProps));
        }

        private static void WriteKey(VlbsWriter writer, string key)
        {
            if (key.StartsWith("b:"))
            {
                writer.WriteByte(0);
                writer.WriteByte(byte.Parse(key.Substring(2), CultureInfo.InvariantCulture));
                return;
            }
            if (key.StartsWith("i:"))
            {
                writer.WriteByte(1);
                writer.WriteInt32(int.Parse(key.Substring(2), CultureInfo.InvariantCulture));
                return;
            }
            writer.WriteByte(2);
            writer.WriteString(key.Substring(2));
        }
    }
}
