using System;
using System.Runtime.InteropServices;
using UnityEngine;

public sealed class MapBuf
{
    private byte[] _data;
    private int _length;

    public MapBuf(int capacity = 256)
    {
        _data = new byte[Math.Max(16, capacity)];
    }

    public int Length => _length;

    public void WriteByte(byte value)
    {
        Ensure(1);
        _data[_length++] = value;
    }

    public void WriteBool(bool value)
    {
        WriteByte(value ? (byte)1 : (byte)0);
    }

    public void WriteU32(uint value)
    {
        Ensure(4);
        _data[_length++] = (byte)value;
        _data[_length++] = (byte)(value >> 8);
        _data[_length++] = (byte)(value >> 16);
        _data[_length++] = (byte)(value >> 24);
    }

    public void WriteI32(int value)
    {
        WriteU32(unchecked((uint)value));
    }

    public void WriteU64(ulong value)
    {
        WriteU32((uint)value);
        WriteU32((uint)(value >> 32));
    }

    public void WriteI64(long value)
    {
        WriteU64(unchecked((ulong)value));
    }

    public void WriteF32(float value)
    {
        FloatBits bits = default(FloatBits);
        bits.Float = value;
        WriteU32(bits.UInt);
    }

    public void WriteF64(double value)
    {
        DoubleBits bits = default(DoubleBits);
        bits.Double = value;
        WriteU64(bits.ULong);
    }

    public void WriteBytes(byte[] bytes)
    {
        RequireCapacity(bytes.Length);
        Buffer.BlockCopy(bytes, 0, _data, _length, bytes.Length);
        _length += bytes.Length;
    }

    public void WriteAscii4(string tag)
    {
        if (tag == null || tag.Length != 4)
        {
            throw new InvalidOperationException("Тег секции должен быть из 4 символов: " + tag);
        }
        for (int i = 0; i < 4; i++)
        {
            WriteByte((byte)tag[i]);
        }
    }

    public void WriteVector3(Vector3 value)
    {
        WriteF32(value.x);
        WriteF32(value.y);
        WriteF32(value.z);
    }

    public void WriteQuaternion(Quaternion value)
    {
        WriteF32(value.x);
        WriteF32(value.y);
        WriteF32(value.z);
        WriteF32(value.w);
    }

    public void WriteMatrix(Matrix4x4 m)
    {
        WriteF32(m.m00); WriteF32(m.m01); WriteF32(m.m02); WriteF32(m.m03);
        WriteF32(m.m10); WriteF32(m.m11); WriteF32(m.m12); WriteF32(m.m13);
        WriteF32(m.m20); WriteF32(m.m21); WriteF32(m.m22); WriteF32(m.m23);
        WriteF32(m.m30); WriteF32(m.m31); WriteF32(m.m32); WriteF32(m.m33);
    }

    public void Align8()
    {
        while ((_length & 7) != 0)
        {
            WriteByte(0);
        }
    }

    public byte[] ToArray()
    {
        byte[] result = new byte[_length];
        Buffer.BlockCopy(_data, 0, result, 0, _length);
        return result;
    }

    private void Ensure(int count)
    {
        if (_length + count <= _data.Length)
        {
            return;
        }
        int size = _data.Length;
        while (size < _length + count)
        {
            size *= 2;
        }
        Array.Resize(ref _data, size);
    }

    private void RequireCapacity(int count)
    {
        if (_length + count > _data.Length)
        {
            Ensure(count);
        }
    }

    [StructLayout(LayoutKind.Explicit)]
    private struct FloatBits
    {
        [FieldOffset(0)] public float Float;
        [FieldOffset(0)] public uint UInt;
    }

    [StructLayout(LayoutKind.Explicit)]
    private struct DoubleBits
    {
        [FieldOffset(0)] public double Double;
        [FieldOffset(0)] public ulong ULong;
    }
}
