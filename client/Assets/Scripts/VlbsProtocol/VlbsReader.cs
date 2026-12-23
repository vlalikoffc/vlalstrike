using System;
using System.Text;

namespace Vlbs.Protocol
{
    public sealed class VlbsReader
    {
        private static readonly UTF8Encoding Utf8 = new UTF8Encoding(false, true);

        private readonly byte[] _data;
        private int _position;
        private readonly int _end;

        public VlbsReader(byte[] data)
            : this(data, 0, data == null ? 0 : data.Length)
        {
        }

        public VlbsReader(byte[] data, int offset, int length)
        {
            if (data == null)
            {
                throw new ArgumentNullException(nameof(data));
            }
            if (offset < 0 || length < 0 || offset + length > data.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(offset));
            }
            _data = data;
            _position = offset;
            _end = offset + length;
        }

        public int Remaining => _end - _position;

        public byte ReadByte()
        {
            Require(1);
            return _data[_position++];
        }

        public bool ReadBool()
        {
            byte value = ReadByte();
            if (value > 1)
            {
                throw new VlbsProtocolException("Invalid boolean value");
            }
            return value == 1;
        }

        public ushort ReadUInt16()
        {
            Require(2);
            int value = _data[_position] | (_data[_position + 1] << 8);
            _position += 2;
            return (ushort)value;
        }

        public uint ReadUInt32()
        {
            Require(4);
            uint value = 0;
            for (int i = 0; i < 4; i++)
            {
                value |= (uint)_data[_position + i] << (i * 8);
            }
            _position += 4;
            return value;
        }

        public ulong ReadUInt64()
        {
            Require(8);
            ulong value = 0;
            for (int i = 0; i < 8; i++)
            {
                value |= (ulong)_data[_position + i] << (i * 8);
            }
            _position += 8;
            return value;
        }

        public int ReadInt32()
        {
            return unchecked((int)ReadUInt32());
        }

        public long ReadInt64()
        {
            return unchecked((long)ReadUInt64());
        }

        public string ReadString()
        {
            int length = ReadUInt16();
            if (length > VlbsConstants.MaxStringBytes)
            {
                throw new VlbsProtocolException("String is too long");
            }
            Require(length);
            string value;
            try
            {
                value = Utf8.GetString(_data, _position, length);
            }
            catch (DecoderFallbackException)
            {
                throw new VlbsProtocolException("Invalid UTF-8 string");
            }
            _position += length;
            return value;
        }

        public byte[] ReadBytes(int maxLength)
        {
            int length = ReadUInt16();
            if (length > maxLength)
            {
                throw new VlbsProtocolException("Byte array is too long");
            }
            Require(length);
            byte[] value = new byte[length];
            Buffer.BlockCopy(_data, _position, value, 0, length);
            _position += length;
            return value;
        }

        public void EnsureEnded()
        {
            if (Remaining != 0)
            {
                throw new VlbsProtocolException("Unexpected trailing payload bytes");
            }
        }

        private void Require(int count)
        {
            if (_position + count > _end)
            {
                throw new VlbsProtocolException("Unexpected end of payload");
            }
        }
    }
}
