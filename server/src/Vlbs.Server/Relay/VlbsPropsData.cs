using System;
using System.Collections.Generic;
using System.Text;

namespace Vlbs.Server.Relay
{
    // Ключ свойства из VlbsProps: kind 0 = byte, 1 = int, 2 = string (как в VlbsEventCodec).
    internal readonly struct VlbsPropKey : IEquatable<VlbsPropKey>
    {
        public const byte KindByte = 0;
        public const byte KindInt = 1;
        public const byte KindString = 2;

        private VlbsPropKey(byte kind, byte byteKey, int intKey, string stringKey)
        {
            Kind = kind;
            ByteKey = byteKey;
            IntKey = intKey;
            StringKey = stringKey;
        }

        public byte Kind { get; }
        public byte ByteKey { get; }
        public int IntKey { get; }
        public string StringKey { get; }

        public static VlbsPropKey Byte(byte value)
        {
            return new VlbsPropKey(KindByte, value, 0, null);
        }

        public static VlbsPropKey Int(int value)
        {
            return new VlbsPropKey(KindInt, 0, value, null);
        }

        public static VlbsPropKey String(string value)
        {
            return new VlbsPropKey(KindString, 0, 0, value ?? string.Empty);
        }

        public int EncodedSize()
        {
            if (Kind == KindByte)
            {
                return 2;
            }
            if (Kind == KindInt)
            {
                return 5;
            }
            return 3 + Encoding.UTF8.GetByteCount(StringKey ?? string.Empty);
        }

        public bool Equals(VlbsPropKey other)
        {
            if (Kind != other.Kind)
            {
                return false;
            }
            if (Kind == KindByte)
            {
                return ByteKey == other.ByteKey;
            }
            if (Kind == KindInt)
            {
                return IntKey == other.IntKey;
            }
            return string.Equals(StringKey, other.StringKey, StringComparison.Ordinal);
        }

        public override bool Equals(object obj)
        {
            return obj is VlbsPropKey && Equals((VlbsPropKey)obj);
        }

        public override int GetHashCode()
        {
            if (Kind == KindByte)
            {
                return ByteKey;
            }
            if (Kind == KindInt)
            {
                return IntKey;
            }
            return StringComparer.Ordinal.GetHashCode(StringKey ?? string.Empty);
        }
    }

    internal sealed class VlbsPropEntry
    {
        public VlbsPropKey Key;
        public byte[] ValueRaw;
    }

    // Значения хранятся готовыми байтами VlbsEventCodec (тег + данные), чтобы
    // пересылать их обратно без привязки к Unity-типам.
    internal sealed class VlbsPropsData
    {
        private readonly List<VlbsPropEntry> _entries = new List<VlbsPropEntry>();
        private readonly Dictionary<VlbsPropKey, int> _index = new Dictionary<VlbsPropKey, int>();

        public int Count => _entries.Count;

        public IReadOnlyList<VlbsPropEntry> Entries => _entries;

        public void Set(VlbsPropKey key, byte[] valueRaw)
        {
            int index;
            if (_index.TryGetValue(key, out index))
            {
                _entries[index].ValueRaw = valueRaw;
                return;
            }
            _index[key] = _entries.Count;
            _entries.Add(new VlbsPropEntry { Key = key, ValueRaw = valueRaw });
        }

        public void MergeFrom(VlbsPropsData other)
        {
            if (other == null)
            {
                return;
            }
            for (int i = 0; i < other._entries.Count; i++)
            {
                VlbsPropEntry entry = other._entries[i];
                Set(entry.Key, (byte[])entry.ValueRaw.Clone());
            }
        }

        public VlbsPropsData Clone()
        {
            VlbsPropsData copy = new VlbsPropsData();
            copy.MergeFrom(this);
            return copy;
        }

        public bool TryGet(VlbsPropKey key, out byte[] valueRaw)
        {
            int index;
            if (_index.TryGetValue(key, out index))
            {
                valueRaw = _entries[index].ValueRaw;
                return true;
            }
            valueRaw = null;
            return false;
        }

        public int EncodedLength()
        {
            int length = 3;
            for (int i = 0; i < _entries.Count; i++)
            {
                length += _entries[i].Key.EncodedSize() + _entries[i].ValueRaw.Length;
            }
            return length;
        }
    }
}
