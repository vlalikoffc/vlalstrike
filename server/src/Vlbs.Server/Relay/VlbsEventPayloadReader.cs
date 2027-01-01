using System;
using System.Text;
using Vlbs.Protocol;

namespace Vlbs.Server.Relay
{
    // Копия правил и лимитов чтения VlbsEventCodec: принимаем только то, что
    // клиент сам способен декодировать, и отсекаем мусор до сохранения.
    internal static class VlbsEventPayloadReader
    {
        public static bool TryReadRoot(byte[] payload, out VlbsPropsData props)
        {
            props = null;
            if (payload == null || payload.Length == 0 || payload.Length > VlbsConstants.MaxEventBytes)
            {
                return false;
            }
            int position = 0;
            VlbsPropsData parsed = new VlbsPropsData();
            if (!TryReadProps(payload, ref position, payload.Length, 0, parsed)
                || position != payload.Length)
            {
                return false;
            }
            props = parsed;
            return true;
        }

        private static bool TryReadProps(
            byte[] data, ref int position, int end, int depth, VlbsPropsData target)
        {
            if (depth > VlbsEventPayload.MaxDepth
                || !TryReadByte(data, ref position, end, out byte tag)
                || tag != VlbsEventPayload.TagProps)
            {
                return false;
            }
            if (!TryReadUInt16(data, ref position, end, out ushort count)
                || count > VlbsEventPayload.MaxProps)
            {
                return false;
            }
            for (int i = 0; i < count; i++)
            {
                VlbsPropKey key;
                if (!TryReadKey(data, ref position, end, out key))
                {
                    return false;
                }
                int valueStart = position;
                if (!TrySkipValue(data, ref position, end, depth + 1))
                {
                    return false;
                }
                byte[] raw = new byte[position - valueStart];
                Buffer.BlockCopy(data, valueStart, raw, 0, raw.Length);
                target.Set(key, raw);
            }
            return true;
        }

        private static bool TryReadKey(
            byte[] data, ref int position, int end, out VlbsPropKey key)
        {
            key = default(VlbsPropKey);
            if (!TryReadByte(data, ref position, end, out byte kind))
            {
                return false;
            }
            if (kind == VlbsPropKey.KindByte)
            {
                byte value;
                if (!TryReadByte(data, ref position, end, out value))
                {
                    return false;
                }
                key = VlbsPropKey.Byte(value);
                return true;
            }
            if (kind == VlbsPropKey.KindInt)
            {
                int value;
                if (!TryReadInt32(data, ref position, end, out value))
                {
                    return false;
                }
                key = VlbsPropKey.Int(value);
                return true;
            }
            if (kind == VlbsPropKey.KindString)
            {
                string value;
                if (!TryReadString(data, ref position, end, out value))
                {
                    return false;
                }
                key = VlbsPropKey.String(value);
                return true;
            }
            return false;
        }

        private static bool TrySkipValue(byte[] data, ref int position, int end, int depth)
        {
            if (depth > VlbsEventPayload.MaxDepth
                || !TryReadByte(data, ref position, end, out byte tag))
            {
                return false;
            }
            switch (tag)
            {
                case VlbsEventPayload.TagNull:
                    return true;
                case VlbsEventPayload.TagBool:
                    byte flag;
                    return TryReadByte(data, ref position, end, out flag) && flag <= 1;
                case VlbsEventPayload.TagByte:
                case VlbsEventPayload.TagSByte:
                    return TrySkip(data, ref position, end, 1);
                case VlbsEventPayload.TagShort:
                case VlbsEventPayload.TagUShort:
                    return TrySkip(data, ref position, end, 2);
                case VlbsEventPayload.TagInt:
                case VlbsEventPayload.TagUInt:
                case VlbsEventPayload.TagFloat:
                    return TrySkip(data, ref position, end, 4);
                case VlbsEventPayload.TagLong:
                case VlbsEventPayload.TagDouble:
                    return TrySkip(data, ref position, end, 8);
                case VlbsEventPayload.TagString:
                    string text;
                    return TryReadString(data, ref position, end, out text);
                case VlbsEventPayload.TagBytes:
                    return TryReadBytes(data, ref position, end);
                case VlbsEventPayload.TagInts:
                    int intCount;
                    return TryReadCount(data, ref position, end, 4, out intCount)
                        && TrySkip(data, ref position, end, intCount * 4);
                case VlbsEventPayload.TagStrings:
                    return TrySkipStrings(data, ref position, end);
                case VlbsEventPayload.TagObjects:
                    return TrySkipObjects(data, ref position, end, depth);
                case VlbsEventPayload.TagProps:
                    return TrySkipProps(data, ref position, end, depth);
                case VlbsEventPayload.TagVector2:
                    return TrySkip(data, ref position, end, 8);
                case VlbsEventPayload.TagVector3:
                    return TrySkip(data, ref position, end, 12);
                case VlbsEventPayload.TagQuaternion:
                    return TrySkip(data, ref position, end, 16);
                case VlbsEventPayload.TagActor:
                case VlbsEventPayload.TagEnum:
                    return TrySkip(data, ref position, end, 4);
                default:
                    return false;
            }
        }

        private static bool TrySkipObjects(byte[] data, ref int position, int end, int depth)
        {
            int count;
            if (!TryReadCount(data, ref position, end, 1, out count))
            {
                return false;
            }
            for (int i = 0; i < count; i++)
            {
                if (!TrySkipValue(data, ref position, end, depth + 1))
                {
                    return false;
                }
            }
            return true;
        }

        private static bool TrySkipProps(byte[] data, ref int position, int end, int depth)
        {
            ushort count;
            if (!TryReadUInt16(data, ref position, end, out count)
                || count > VlbsEventPayload.MaxProps)
            {
                return false;
            }
            for (int i = 0; i < count; i++)
            {
                VlbsPropKey key;
                if (!TryReadKey(data, ref position, end, out key)
                    || !TrySkipValue(data, ref position, end, depth + 1))
                {
                    return false;
                }
            }
            return true;
        }

        private static bool TrySkipStrings(byte[] data, ref int position, int end)
        {
            int count;
            if (!TryReadCount(data, ref position, end, 2, out count))
            {
                return false;
            }
            for (int i = 0; i < count; i++)
            {
                string text;
                if (!TryReadString(data, ref position, end, out text))
                {
                    return false;
                }
            }
            return true;
        }

        private static bool TryReadBytes(byte[] data, ref int position, int end)
        {
            ushort length;
            if (!TryReadUInt16(data, ref position, end, out length)
                || length > VlbsConstants.MaxEventBytes)
            {
                return false;
            }
            return TrySkip(data, ref position, end, length);
        }

        private static bool TryReadCount(
            byte[] data, ref int position, int end, int itemBytes, out int count)
        {
            count = 0;
            ushort raw;
            if (!TryReadUInt16(data, ref position, end, out raw)
                || raw * itemBytes > VlbsConstants.MaxEventBytes)
            {
                return false;
            }
            count = raw;
            return true;
        }

        private static bool TryReadString(byte[] data, ref int position, int end, out string value)
        {
            value = null;
            ushort length;
            if (!TryReadUInt16(data, ref position, end, out length)
                || length > VlbsConstants.MaxStringBytes
                || position + length > end)
            {
                return false;
            }
            try
            {
                value = VlbsEventPayload.StrictUtf8.GetString(data, position, length);
            }
            catch (DecoderFallbackException)
            {
                return false;
            }
            position += length;
            return true;
        }

        private static bool TryReadByte(byte[] data, ref int position, int end, out byte value)
        {
            if (position >= end)
            {
                value = 0;
                return false;
            }
            value = data[position++];
            return true;
        }

        private static bool TryReadUInt16(byte[] data, ref int position, int end, out ushort value)
        {
            value = 0;
            if (position < 0 || position + 2 > end)
            {
                return false;
            }
            value = (ushort)(data[position] | (data[position + 1] << 8));
            position += 2;
            return true;
        }

        private static bool TryReadInt32(byte[] data, ref int position, int end, out int value)
        {
            value = 0;
            if (position < 0 || position + 4 > end)
            {
                return false;
            }
            value = data[position]
                | (data[position + 1] << 8)
                | (data[position + 2] << 16)
                | (data[position + 3] << 24);
            position += 4;
            return true;
        }

        private static bool TrySkip(byte[] data, ref int position, int end, int count)
        {
            if (count < 0 || position < 0 || position + count > end)
            {
                return false;
            }
            position += count;
            return true;
        }
    }
}
