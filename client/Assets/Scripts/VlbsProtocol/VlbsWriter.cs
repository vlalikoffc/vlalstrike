using System;
using System.Text;

namespace Vlbs.Protocol
{
    public sealed class VlbsWriter
    {
        private static readonly UTF8Encoding Utf8 = new UTF8Encoding(false, true);

        private byte[] _buffer;
        private int _length;

        public VlbsWriter(int capacity = 64)
        {
            if (capacity < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(capacity));
            }
            _buffer = new byte[Math.Max(capacity, 16)];
        }

        public int Length => _length;

        public void WriteByte(byte value)
        {
            EnsureCapacity(1);
            _buffer[_length++] = value;
        }

        public void WriteBool(bool value)
        {
            WriteByte(value ? (byte)1 : (byte)0);
        }

        public void WriteUInt16(ushort value)
        {
            EnsureCapacity(2);
            _buffer[_length++] = (byte)(value & 0xFF);
            _buffer[_length++] = (byte)((value >> 8) & 0xFF);
        }

        public void WriteUInt32(uint value)
        {
            EnsureCapacity(4);
            for (int shift = 0; shift < 32; shift += 8)
            {
                _buffer[_length++] = (byte)((value >> shift) & 0xFF);
            }
        }

        public void WriteUInt64(ulong value)
        {
            EnsureCapacity(8);
            for (int shift = 0; shift < 64; shift += 8)
            {
                _buffer[_length++] = (byte)((value >> shift) & 0xFF);
            }
        }

        public void WriteInt32(int value)
        {
            WriteUInt32(unchecked((uint)value));
        }

        public void WriteInt64(long value)
        {
            WriteUInt64(unchecked((ulong)value));
        }

        public void WriteString(string value)
        {
            if (value == null)
            {
                value = string.Empty;
            }
            byte[] bytes = Utf8.GetBytes(value);
            if (bytes.Length > VlbsConstants.MaxStringBytes)
            {
                throw new VlbsProtocolException("String is too long");
            }
            WriteUInt16((ushort)bytes.Length);
            WriteRaw(bytes);
        }

        public void WriteBytes(byte[] bytes)
        {
            if (bytes == null)
            {
                throw new ArgumentNullException(nameof(bytes));
            }
            WriteBytes(bytes, 0, bytes.Length);
        }

        public void WriteBytes(byte[] bytes, int offset, int count)
        {
            if (bytes == null)
            {
                throw new ArgumentNullException(nameof(bytes));
            }
            if (offset < 0 || count < 0 || offset + count > bytes.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(offset));
            }
            if (count > ushort.MaxValue)
            {
                throw new VlbsProtocolException("Byte array is too long");
            }
            WriteUInt16((ushort)count);
            EnsureCapacity(count);
            Buffer.BlockCopy(bytes, offset, _buffer, _length, count);
            _length += count;
        }

        public void WriteRaw(byte[] bytes)
        {
            if (bytes == null)
            {
                throw new ArgumentNullException(nameof(bytes));
            }
            EnsureCapacity(bytes.Length);
            Buffer.BlockCopy(bytes, 0, _buffer, _length, bytes.Length);
            _length += bytes.Length;
        }

        public byte[] ToArray()
        {
            byte[] result = new byte[_length];
            Buffer.BlockCopy(_buffer, 0, result, 0, _length);
            return result;
        }

        private void EnsureCapacity(int additional)
        {
            int required = _length + additional;
            if (required <= _buffer.Length)
            {
                return;
            }
            int newSize = _buffer.Length;
            while (newSize < required)
            {
                newSize *= 2;
            }
            byte[] grown = new byte[newSize];
            Buffer.BlockCopy(_buffer, 0, grown, 0, _length);
            _buffer = grown;
        }
    }
}
