using System;
using System.Buffers.Binary;
using System.Text;

namespace Vlbs.Server.Map
{
    internal sealed class MapBinaryReader
    {
        private static readonly UTF8Encoding StrictUtf8 = new UTF8Encoding(false, true);

        private readonly byte[] _data;
        private readonly string _path;
        private readonly int _start;
        private readonly int _length;
        private int _position;

        public MapBinaryReader(byte[] data, int start, int length, string path)
        {
            if (data == null)
            {
                throw new ArgumentNullException(nameof(data));
            }
            if (start < 0 || length < 0 || start > data.Length || length > data.Length - start)
            {
                throw new ArgumentOutOfRangeException(nameof(length));
            }
            _data = data;
            _path = path;
            _start = start;
            _length = length;
        }

        public int Position => _position;

        public int Remaining => _length - _position;

        public long AbsoluteOffset => _start + _position;

        public void RequireFinished(string sectionName)
        {
            if (_position != _length)
            {
                throw Error("секция " + sectionName + " содержит " + (_length - _position) + " лишних байт");
            }
        }

        public byte ReadByte()
        {
            Require(1);
            return _data[_start + _position++];
        }

        public bool ReadBool()
        {
            byte value = ReadByte();
            if (value > 1)
            {
                throw Error("ожидалось логическое значение 0/1, получено " + value);
            }
            return value == 1;
        }

        public int ReadInt32()
        {
            return unchecked((int)ReadUInt32());
        }

        public uint ReadUInt32()
        {
            Require(4);
            uint value = BinaryPrimitives.ReadUInt32LittleEndian(Slice(_start + _position, 4));
            _position += 4;
            return value;
        }

        public long ReadInt64()
        {
            return unchecked((long)ReadUInt64());
        }

        public ulong ReadUInt64()
        {
            Require(8);
            ulong value = BinaryPrimitives.ReadUInt64LittleEndian(Slice(_start + _position, 8));
            _position += 8;
            return value;
        }

        public float ReadSingle()
        {
            Require(4);
            float value = BinaryPrimitives.ReadSingleLittleEndian(Slice(_start + _position, 4));
            _position += 4;
            return value;
        }

        public double ReadDouble()
        {
            Require(8);
            double value = BinaryPrimitives.ReadDoubleLittleEndian(Slice(_start + _position, 8));
            _position += 8;
            return value;
        }

        public byte[] ReadBytes(int count)
        {
            if (count < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(count));
            }
            Require(count);
            byte[] result = new byte[count];
            Buffer.BlockCopy(_data, _start + _position, result, 0, count);
            _position += count;
            return result;
        }

        public string ReadStringBytes(int count, int maxBytes)
        {
            if (count > maxBytes)
            {
                throw Error("строка длиной " + count + " байт превышает лимит " + maxBytes);
            }
            Require(count);
            string value;
            try
            {
                value = StrictUtf8.GetString(_data, _start + _position, count);
            }
            catch (DecoderFallbackException)
            {
                throw Error("строка не является корректным UTF-8");
            }
            _position += count;
            return value;
        }

        public void Skip(int count)
        {
            Require(count);
            _position += count;
        }

        public void RequireZeroBytes(int count, string what)
        {
            Require(count);
            for (int i = 0; i < count; i++)
            {
                if (_data[_start + _position + i] != 0)
                {
                    _position += i;
                    throw Error("резервные байты " + what + " должны быть нулевыми");
                }
            }
            _position += count;
        }

        public MapFormatException Error(string message)
        {
            return new MapFormatException(message, _path, _start + _position);
        }

        private ReadOnlySpan<byte> Slice(int offset, int count)
        {
            return new ReadOnlySpan<byte>(_data, offset, count);
        }

        private void Require(int count)
        {
            if (count > _length - _position)
            {
                throw Error("неожиданный конец данных: нужно " + count + " байт, осталось " + (_length - _position));
            }
        }
    }
}
