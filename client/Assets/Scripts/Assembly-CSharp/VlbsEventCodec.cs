using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Vlbs.Protocol;

public static class VlbsEventCodec
{
    private const byte TagNull = 0;
    private const byte TagBool = 1;
    private const byte TagByte = 2;
    private const byte TagSByte = 3;
    private const byte TagShort = 4;
    private const byte TagUShort = 5;
    private const byte TagInt = 6;
    private const byte TagUInt = 7;
    private const byte TagLong = 8;
    private const byte TagFloat = 9;
    private const byte TagDouble = 10;
    private const byte TagString = 11;
    private const byte TagBytes = 12;
    private const byte TagInts = 13;
    private const byte TagStrings = 14;
    private const byte TagObjects = 15;
    private const byte TagProps = 16;
    private const byte TagVector2 = 17;
    private const byte TagVector3 = 18;
    private const byte TagQuaternion = 19;
    private const byte TagActor = 20;
    private const byte TagEnum = 21;

    public static byte[] Encode(object value)
    {
        VlbsWriter writer = new VlbsWriter(64);
        WriteValue(writer, value, 0);
        if (writer.Length > VlbsConstants.MaxEventBytes)
        {
            throw new VlbsProtocolException("Event payload is too large");
        }
        return writer.ToArray();
    }

    public static VlbsProps DecodeProps(byte[] payload)
    {
        object value = Decode(payload);
        VlbsProps props = value as VlbsProps;
        if (props == null)
        {
            throw new VlbsProtocolException("Event root is not VlbsProps");
        }
        return props;
    }

    public static object Decode(byte[] payload)
    {
        if (payload == null || payload.Length == 0)
        {
            throw new VlbsProtocolException("Empty event payload");
        }
        if (payload.Length > VlbsConstants.MaxEventBytes)
        {
            throw new VlbsProtocolException("Event payload is too large");
        }
        VlbsReader reader = new VlbsReader(payload);
        object value = ReadValue(reader, 0);
        reader.EnsureEnded();
        return value;
    }

    private static void WriteValue(VlbsWriter writer, object value, int depth)
    {
        if (depth > 16)
        {
            throw new VlbsProtocolException("Event nesting is too deep");
        }
        if (value == null)
        {
            writer.WriteByte(TagNull);
            return;
        }
        if (value is bool)
        {
            writer.WriteByte(TagBool);
            writer.WriteBool((bool)value);
            return;
        }
        if (value is byte)
        {
            writer.WriteByte(TagByte);
            writer.WriteByte((byte)value);
            return;
        }
        if (value is sbyte)
        {
            writer.WriteByte(TagSByte);
            writer.WriteByte(unchecked((byte)(sbyte)value));
            return;
        }
        if (value is short)
        {
            writer.WriteByte(TagShort);
            writer.WriteUInt16(unchecked((ushort)(short)value));
            return;
        }
        if (value is ushort)
        {
            writer.WriteByte(TagUShort);
            writer.WriteUInt16((ushort)value);
            return;
        }
        if (value is int)
        {
            writer.WriteByte(TagInt);
            writer.WriteInt32((int)value);
            return;
        }
        if (value is uint)
        {
            writer.WriteByte(TagUInt);
            writer.WriteUInt32((uint)value);
            return;
        }
        if (value is long)
        {
            writer.WriteByte(TagLong);
            writer.WriteInt64((long)value);
            return;
        }
        if (value is float)
        {
            writer.WriteByte(TagFloat);
            writer.WriteUInt32(unchecked((uint)BitConverter.ToInt32(BitConverter.GetBytes((float)value), 0)));
            return;
        }
        if (value is double)
        {
            writer.WriteByte(TagDouble);
            writer.WriteInt64(BitConverter.DoubleToInt64Bits((double)value));
            return;
        }
        if (value is string)
        {
            writer.WriteByte(TagString);
            writer.WriteString((string)value);
            return;
        }
        if (value is byte[])
        {
            writer.WriteByte(TagBytes);
            writer.WriteBytes((byte[])value);
            return;
        }
        if (value is int[])
        {
            WriteInts(writer, (int[])value);
            return;
        }
        if (value is string[])
        {
            WriteStrings(writer, (string[])value);
            return;
        }
        if (value is VlbsProps)
        {
            WriteProps(writer, (VlbsProps)value, depth);
            return;
        }
        if (value is IDictionary)
        {
            VlbsProps props = new VlbsProps();
            IDictionary dictionary = (IDictionary)value;
            foreach (DictionaryEntry entry in dictionary)
            {
                props[entry.Key] = entry.Value;
            }
            WriteProps(writer, props, depth);
            return;
        }
        if (value is Vector2)
        {
            writer.WriteByte(TagVector2);
            WriteFloat(writer, ((Vector2)value).x);
            WriteFloat(writer, ((Vector2)value).y);
            return;
        }
        if (value is Vector3)
        {
            writer.WriteByte(TagVector3);
            WriteFloat(writer, ((Vector3)value).x);
            WriteFloat(writer, ((Vector3)value).y);
            WriteFloat(writer, ((Vector3)value).z);
            return;
        }
        if (value is Quaternion)
        {
            writer.WriteByte(TagQuaternion);
            Quaternion rotation = (Quaternion)value;
            WriteFloat(writer, rotation.x);
            WriteFloat(writer, rotation.y);
            WriteFloat(writer, rotation.z);
            WriteFloat(writer, rotation.w);
            return;
        }
        if (value is Class012)
        {
            writer.WriteByte(TagActor);
            writer.WriteInt32(((Class012)value).Method00620());
            return;
        }
        if (value is object[])
        {
            WriteObjects(writer, (object[])value, depth);
            return;
        }
        if (value is Enum)
        {
            writer.WriteByte(TagEnum);
            writer.WriteInt32(Convert.ToInt32(value));
            return;
        }
        if (value is Array)
        {
            Array array = (Array)value;
            object[] items = new object[array.Length];
            Array.Copy(array, items, array.Length);
            WriteObjects(writer, items, depth);
            return;
        }
        throw new VlbsProtocolException("Unsupported event value type: " + value.GetType().Name);
    }

    private static void WriteInts(VlbsWriter writer, int[] values)
    {
        writer.WriteByte(TagInts);
        writer.WriteUInt16((ushort)values.Length);
        for (int i = 0; i < values.Length; i++)
        {
            writer.WriteInt32(values[i]);
        }
    }

    private static void WriteStrings(VlbsWriter writer, string[] values)
    {
        writer.WriteByte(TagStrings);
        writer.WriteUInt16((ushort)values.Length);
        for (int i = 0; i < values.Length; i++)
        {
            writer.WriteString(values[i]);
        }
    }

    private static void WriteObjects(VlbsWriter writer, object[] values, int depth)
    {
        writer.WriteByte(TagObjects);
        writer.WriteUInt16((ushort)values.Length);
        for (int i = 0; i < values.Length; i++)
        {
            WriteValue(writer, values[i], depth + 1);
        }
    }

    private static void WriteProps(VlbsWriter writer, VlbsProps props, int depth)
    {
        writer.WriteByte(TagProps);
        writer.WriteUInt16((ushort)props.Count);
        foreach (KeyValuePair<object, object> pair in props)
        {
            WriteKey(writer, pair.Key);
            WriteValue(writer, pair.Value, depth + 1);
        }
    }

    private static void WriteKey(VlbsWriter writer, object key)
    {
        if (key is byte)
        {
            writer.WriteByte(0);
            writer.WriteByte((byte)key);
            return;
        }
        if (key is int)
        {
            writer.WriteByte(1);
            writer.WriteInt32((int)key);
            return;
        }
        if (key is string)
        {
            writer.WriteByte(2);
            writer.WriteString((string)key);
            return;
        }
        if (key is Enum)
        {
            writer.WriteByte(1);
            writer.WriteInt32(Convert.ToInt32(key));
            return;
        }
        throw new VlbsProtocolException("Unsupported dictionary key type");
    }

    private static void WriteFloat(VlbsWriter writer, float value)
    {
        writer.WriteUInt32(unchecked((uint)BitConverter.ToInt32(BitConverter.GetBytes(value), 0)));
    }

    private static object ReadValue(VlbsReader reader, int depth)
    {
        if (depth > 16)
        {
            throw new VlbsProtocolException("Event nesting is too deep");
        }
        byte tag = reader.ReadByte();
        switch (tag)
        {
            case TagNull: return null;
            case TagBool: return reader.ReadBool();
            case TagByte: return reader.ReadByte();
            case TagSByte: return unchecked((sbyte)reader.ReadByte());
            case TagShort: return unchecked((short)reader.ReadUInt16());
            case TagUShort: return reader.ReadUInt16();
            case TagInt: return reader.ReadInt32();
            case TagUInt: return reader.ReadUInt32();
            case TagLong: return reader.ReadInt64();
            case TagFloat: return BitConverter.ToSingle(BitConverter.GetBytes(ReadFloatBits(reader)), 0);
            case TagDouble: return BitConverter.Int64BitsToDouble(reader.ReadInt64());
            case TagString: return reader.ReadString();
            case TagBytes: return reader.ReadBytes(VlbsConstants.MaxEventBytes);
            case TagInts: return ReadInts(reader);
            case TagStrings: return ReadStrings(reader);
            case TagObjects: return ReadObjects(reader, depth);
            case TagProps: return ReadProps(reader, depth);
            case TagVector2:
                return new Vector2(ReadFloat(reader), ReadFloat(reader));
            case TagVector3:
                return new Vector3(ReadFloat(reader), ReadFloat(reader), ReadFloat(reader));
            case TagQuaternion:
            {
                float x = ReadFloat(reader);
                float y = ReadFloat(reader);
                float z = ReadFloat(reader);
                float w = ReadFloat(reader);
                return new Quaternion(x, y, z, w);
            }
            case TagActor: return Class012.Method00589(reader.ReadInt32());
            case TagEnum: return reader.ReadInt32();
            default:
                throw new VlbsProtocolException("Unknown event tag: " + tag);
        }
    }

    private static int ReadIntsCount(VlbsReader reader, int itemBytes)
    {
        int count = reader.ReadUInt16();
        if (count * itemBytes > VlbsConstants.MaxEventBytes)
        {
            throw new VlbsProtocolException("Array is too large");
        }
        return count;
    }

    private static int[] ReadInts(VlbsReader reader)
    {
        int count = ReadIntsCount(reader, 4);
        int[] values = new int[count];
        for (int i = 0; i < count; i++)
        {
            values[i] = reader.ReadInt32();
        }
        return values;
    }

    private static string[] ReadStrings(VlbsReader reader)
    {
        int count = ReadIntsCount(reader, 2);
        string[] values = new string[count];
        for (int i = 0; i < count; i++)
        {
            values[i] = reader.ReadString();
        }
        return values;
    }

    private static object[] ReadObjects(VlbsReader reader, int depth)
    {
        int count = ReadIntsCount(reader, 1);
        object[] values = new object[count];
        for (int i = 0; i < count; i++)
        {
            values[i] = ReadValue(reader, depth + 1);
        }
        return values;
    }

    private static VlbsProps ReadProps(VlbsReader reader, int depth)
    {
        int count = reader.ReadUInt16();
        if (count > 256)
        {
            throw new VlbsProtocolException("Too many properties");
        }
        VlbsProps props = new VlbsProps();
        for (int i = 0; i < count; i++)
        {
            object key = ReadKey(reader);
            props[key] = ReadValue(reader, depth + 1);
        }
        return props;
    }

    private static object ReadKey(VlbsReader reader)
    {
        byte kind = reader.ReadByte();
        if (kind == 0)
        {
            return reader.ReadByte();
        }
        if (kind == 1)
        {
            return reader.ReadInt32();
        }
        if (kind == 2)
        {
            return reader.ReadString();
        }
        throw new VlbsProtocolException("Unknown dictionary key kind");
    }

    private static uint ReadFloatBits(VlbsReader reader)
    {
        return reader.ReadUInt32();
    }

    private static float ReadFloat(VlbsReader reader)
    {
        return BitConverter.ToSingle(BitConverter.GetBytes(reader.ReadUInt32()), 0);
    }
}
