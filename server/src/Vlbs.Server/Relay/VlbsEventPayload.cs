using System;
using System.Text;
using Vlbs.Protocol;

namespace Vlbs.Server.Relay
{
    // Разбор и сборка payload событий в формате клиентского VlbsEventCodec.
    internal static class VlbsEventPayload
    {
        public const byte KeyCache = 247;
        public const byte KeyInternalActor = 253;
        public const byte KeyInternalProps = 251;

        internal const byte TagNull = 0;
        internal const byte TagBool = 1;
        internal const byte TagByte = 2;
        internal const byte TagSByte = 3;
        internal const byte TagShort = 4;
        internal const byte TagUShort = 5;
        internal const byte TagInt = 6;
        internal const byte TagUInt = 7;
        internal const byte TagLong = 8;
        internal const byte TagFloat = 9;
        internal const byte TagDouble = 10;
        internal const byte TagString = 11;
        internal const byte TagBytes = 12;
        internal const byte TagInts = 13;
        internal const byte TagStrings = 14;
        internal const byte TagObjects = 15;
        internal const byte TagProps = 16;
        internal const byte TagVector2 = 17;
        internal const byte TagVector3 = 18;
        internal const byte TagQuaternion = 19;
        internal const byte TagActor = 20;
        internal const byte TagEnum = 21;

        internal const int MaxProps = 256;
        internal const int MaxDepth = 16;
        internal static readonly UTF8Encoding StrictUtf8 = new UTF8Encoding(false, true);

        public static bool TryParseRootProps(byte[] payload, out VlbsPropsData props)
        {
            return VlbsEventPayloadReader.TryReadRoot(payload, out props);
        }

        public static byte[] EncodeProps(VlbsPropsData props)
        {
            if (props == null || props.Count == 0)
            {
                return Array.Empty<byte>();
            }
            int length = props.EncodedLength();
            if (length > ushort.MaxValue)
            {
                throw new VlbsProtocolException("Event props are too large");
            }
            VlbsWriter writer = new VlbsWriter(length);
            writer.WriteByte(TagProps);
            writer.WriteUInt16((ushort)props.Count);
            for (int i = 0; i < props.Entries.Count; i++)
            {
                WriteKey(writer, props.Entries[i].Key);
                writer.WriteRaw(props.Entries[i].ValueRaw);
            }
            return writer.ToArray();
        }

        // Кэшируется только событие с byte-ключом 247 (EventCaching) и ненулевым значением.
        public static bool IsCacheable(VlbsPropsData root)
        {
            byte[] raw;
            if (root == null || !root.TryGet(VlbsPropKey.Byte(KeyCache), out raw))
            {
                return false;
            }
            return raw.Length == 2 && raw[0] == TagByte && raw[1] != 0;
        }

        // Конверт 249: {253: int actorId, 251: VlbsProps}. false — это не конверт 249.
        public static bool TryReadInternalProps(
            VlbsPropsData root, out int actorId, out VlbsPropsData props)
        {
            actorId = 0;
            props = null;
            byte[] rawActor;
            byte[] rawProps;
            if (root == null
                || !root.TryGet(VlbsPropKey.Byte(KeyInternalActor), out rawActor)
                || !root.TryGet(VlbsPropKey.Byte(KeyInternalProps), out rawProps))
            {
                return false;
            }
            if (!TryReadIntStrict(rawActor, out actorId))
            {
                return false;
            }
            VlbsPropsData nested;
            if (!TryParseRootProps(rawProps, out nested))
            {
                return false;
            }
            props = nested;
            return true;
        }

        public static bool TryReadByteOrInt(byte[] raw, out int value)
        {
            value = 0;
            if (raw == null)
            {
                return false;
            }
            if (raw.Length == 2 && raw[0] == TagByte)
            {
                value = raw[1];
                return true;
            }
            return TryReadIntStrict(raw, out value);
        }

        private static bool TryReadIntStrict(byte[] raw, out int value)
        {
            value = 0;
            if (raw == null || raw.Length != 5 || raw[0] != TagInt)
            {
                return false;
            }
            value = raw[1] | (raw[2] << 8) | (raw[3] << 16) | (raw[4] << 24);
            return true;
        }

        private static void WriteKey(VlbsWriter writer, VlbsPropKey key)
        {
            writer.WriteByte(key.Kind);
            if (key.Kind == VlbsPropKey.KindByte)
            {
                writer.WriteByte(key.ByteKey);
                return;
            }
            if (key.Kind == VlbsPropKey.KindInt)
            {
                writer.WriteInt32(key.IntKey);
                return;
            }
            writer.WriteString(key.StringKey ?? string.Empty);
        }
    }
}
