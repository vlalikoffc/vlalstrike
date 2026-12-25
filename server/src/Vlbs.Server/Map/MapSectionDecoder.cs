using System;
using System.Collections.Generic;

namespace Vlbs.Server.Map
{
    internal sealed class MapSection
    {
        public string Tag;
        public uint Version;
        public int Offset;
        public int Length;
    }

    internal static class MapSectionDecoder
    {
        public static void Decode(
            MapDocument document,
            byte[] payload,
            string[] strings,
            Dictionary<string, MapSection> sections,
            string path)
        {
            MapWorldDecoder.Decode(document, payload, strings, sections, path);
            MapScriptDecoder.Decode(document, payload, strings, sections, path);
            MapSpawnDecoder.Decode(document, payload, strings, sections, path);
            document.Meta = MapMetaDecoder.Decode(payload, sections["META"], path);
        }

        public static string[] ReadStrings(byte[] payload, MapSection section, string path)
        {
            MapBinaryReader reader = Open(payload, section, path);
            int count = ReadCount(reader, MapLimits.MaxStringCount, "строк");
            string[] strings = new string[count + 1];
            strings[0] = string.Empty;
            for (int i = 1; i <= count; i++)
            {
                int byteLength = ReadCount(reader, MapLimits.MaxStringBytes, "длина строки");
                strings[i] = reader.ReadStringBytes(byteLength, MapLimits.MaxStringBytes);
            }
            reader.RequireFinished("STR ");
            return strings;
        }

        public static MapBinaryReader Open(byte[] payload, MapSection section, string path)
        {
            return new MapBinaryReader(payload, section.Offset, section.Length, path);
        }

        public static int ReadCount(MapBinaryReader reader, int limit, string what)
        {
            uint value = reader.ReadUInt32();
            if (value > (uint)limit)
            {
                throw reader.Error("слишком много (" + what + "): " + value + ", лимит " + limit);
            }
            return (int)value;
        }

        public static void RequireMinimumBytes(
            MapBinaryReader reader, int count, int bytesPerItem, string what)
        {
            long needed = (long)count * bytesPerItem;
            if (needed > reader.Remaining)
            {
                throw reader.Error("записей " + what + " слишком много для секции: нужно минимум "
                    + needed + " байт, осталось " + reader.Remaining);
            }
        }

        public static int[] ReadIdArray(MapBinaryReader reader, int limit, string what)
        {
            int count = ReadCount(reader, limit, what);
            if ((long)count * 4 > reader.Remaining)
            {
                throw reader.Error("массив " + what + " объявляет " + count + " элементов, данных не хватает");
            }
            int[] result = new int[count];
            for (int i = 0; i < count; i++)
            {
                result[i] = (int)reader.ReadUInt32();
            }
            return result;
        }

        public static MapVector3 ReadVector3(MapBinaryReader reader)
        {
            MapVector3 value = new MapVector3();
            value.X = reader.ReadSingle();
            value.Y = reader.ReadSingle();
            value.Z = reader.ReadSingle();
            return value;
        }

        public static MapQuaternion ReadQuaternion(MapBinaryReader reader)
        {
            MapQuaternion value = new MapQuaternion();
            value.X = reader.ReadSingle();
            value.Y = reader.ReadSingle();
            value.Z = reader.ReadSingle();
            value.W = reader.ReadSingle();
            return value;
        }

        public static MapMatrix4x4 ReadMatrix4x4(MapBinaryReader reader)
        {
            MapMatrix4x4 matrix = new MapMatrix4x4();
            matrix.M00 = reader.ReadSingle();
            matrix.M01 = reader.ReadSingle();
            matrix.M02 = reader.ReadSingle();
            matrix.M03 = reader.ReadSingle();
            matrix.M10 = reader.ReadSingle();
            matrix.M11 = reader.ReadSingle();
            matrix.M12 = reader.ReadSingle();
            matrix.M13 = reader.ReadSingle();
            matrix.M20 = reader.ReadSingle();
            matrix.M21 = reader.ReadSingle();
            matrix.M22 = reader.ReadSingle();
            matrix.M23 = reader.ReadSingle();
            matrix.M30 = reader.ReadSingle();
            matrix.M31 = reader.ReadSingle();
            matrix.M32 = reader.ReadSingle();
            matrix.M33 = reader.ReadSingle();
            return matrix;
        }
    }
}
