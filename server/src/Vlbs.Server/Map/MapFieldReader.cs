using System;

namespace Vlbs.Server.Map
{
    internal static class MapFieldReader
    {
        public static MapField[] ReadFields(byte[] blob, string path, string[] stringPool)
        {
            MapBinaryReader reader = new MapBinaryReader(blob, 0, blob.Length, path);
            uint fieldCount = reader.ReadUInt32();
            if (fieldCount > (uint)MapLimits.MaxFieldsPerComponent)
            {
                throw reader.Error("слишком много полей компонента: " + fieldCount);
            }
            Budget budget = new Budget();
            MapField[] fields = new MapField[fieldCount];
            for (int i = 0; i < fieldCount; i++)
            {
                string name = ReadString(reader, stringPool);
                MapValue value = ReadValue(reader, stringPool, 0, budget);
                fields[i] = new MapField(name, value);
            }
            reader.RequireFinished("SCRP.fieldBlob");
            return fields;
        }

        public static MapRef ReadRef(MapBinaryReader reader, string[] stringPool)
        {
            MapRef reference = new MapRef();
            reference.Kind = reader.ReadByte();
            if (reference.Kind > 5)
            {
                throw reader.Error("неизвестный тип ссылки: " + reference.Kind);
            }
            reference.Id = reader.ReadUInt32();
            reference.FileId = reader.ReadUInt64();
            reference.TypeName = ReadString(reader, stringPool);
            reference.Guid = ReadString(reader, stringPool);
            return reference;
        }

        public static MapUnityEventCall ReadCall(MapBinaryReader reader, string[] stringPool)
        {
            MapUnityEventCall call = new MapUnityEventCall();
            call.Target = ReadRef(reader, stringPool);
            call.TargetAssemblyTypeName = ReadString(reader, stringPool);
            call.MethodName = ReadString(reader, stringPool);
            call.Mode = reader.ReadUInt32();
            call.ObjectArgument = ReadRef(reader, stringPool);
            call.ObjectArgumentAssemblyTypeName = ReadString(reader, stringPool);
            call.IntArgument = reader.ReadInt32();
            call.FloatArgument = reader.ReadSingle();
            call.StringArgument = ReadString(reader, stringPool);
            call.BoolArgument = reader.ReadBool();
            call.CallState = reader.ReadUInt32();
            return call;
        }

        public static string ReadString(MapBinaryReader reader, string[] stringPool)
        {
            uint index = reader.ReadUInt32();
            if (index >= (uint)stringPool.Length)
            {
                throw reader.Error("индекс строки " + index + " вне пула (" + stringPool.Length + ")");
            }
            return stringPool[index];
        }

        private static MapValue ReadValue(MapBinaryReader reader, string[] stringPool, int depth, Budget budget)
        {
            if (depth > MapLimits.MaxTlvDepth)
            {
                throw reader.Error("слишком глубокая вложенность TLV (" + depth + ")");
            }
            budget.Use(reader);
            byte type = reader.ReadByte();
            MapValue value = new MapValue();
            switch (type)
            {
                case 0:
                    value.Kind = MapValueKind.Null;
                    break;
                case 1:
                    value.Kind = MapValueKind.Int64;
                    value.Int64 = reader.ReadInt64();
                    break;
                case 2:
                    value.Kind = MapValueKind.Float32;
                    value.Float32 = reader.ReadSingle();
                    break;
                case 3:
                    value.Kind = MapValueKind.Float64;
                    value.Float64 = reader.ReadDouble();
                    break;
                case 4:
                    value.Kind = MapValueKind.Bool;
                    value.Bool = reader.ReadBool();
                    break;
                case 5:
                    value.Kind = MapValueKind.String;
                    value.StringValue = ReadString(reader, stringPool);
                    break;
                case 6:
                    value.Kind = MapValueKind.Ref;
                    value.Reference = ReadRef(reader, stringPool);
                    break;
                case 7:
                    ReadArray(reader, stringPool, depth, budget, value);
                    break;
                case 8:
                    ReadStruct(reader, stringPool, depth, budget, value);
                    break;
                case 9:
                    ReadEvent(reader, stringPool, value);
                    break;
                default:
                    throw reader.Error("неизвестный тип значения TLV: " + type);
            }
            return value;
        }

        private static void ReadArray(
            MapBinaryReader reader, string[] stringPool, int depth, Budget budget, MapValue value)
        {
            value.Kind = MapValueKind.Array;
            uint count = reader.ReadUInt32();
            if (count > MapLimits.MaxArrayItems || count > reader.Remaining)
            {
                throw reader.Error("некорректная длина массива TLV: " + count);
            }
            MapValue[] items = new MapValue[count];
            for (int i = 0; i < count; i++)
            {
                items[i] = ReadValue(reader, stringPool, depth + 1, budget);
            }
            value.Items = items;
        }

        private static void ReadStruct(
            MapBinaryReader reader, string[] stringPool, int depth, Budget budget, MapValue value)
        {
            value.Kind = MapValueKind.Struct;
            uint count = reader.ReadUInt32();
            if (count > MapLimits.MaxStructFields || count > reader.Remaining)
            {
                throw reader.Error("некорректное число полей структуры TLV: " + count);
            }
            MapField[] fields = new MapField[count];
            for (int i = 0; i < count; i++)
            {
                string name = ReadString(reader, stringPool);
                fields[i] = new MapField(name, ReadValue(reader, stringPool, depth + 1, budget));
            }
            value.Fields = fields;
        }

        private static void ReadEvent(MapBinaryReader reader, string[] stringPool, MapValue value)
        {
            value.Kind = MapValueKind.UnityEvent;
            uint count = reader.ReadUInt32();
            if (count > MapLimits.MaxUnityEventCalls || count > reader.Remaining)
            {
                throw reader.Error("некорректное число вызовов UnityEvent: " + count);
            }
            MapUnityEventCall[] calls = new MapUnityEventCall[count];
            for (int i = 0; i < count; i++)
            {
                calls[i] = ReadCall(reader, stringPool);
            }
            value.Calls = calls;
        }

        private sealed class Budget
        {
            private int _used;

            public void Use(MapBinaryReader reader)
            {
                _used++;
                if (_used > MapLimits.MaxValuesPerBlob)
                {
                    throw reader.Error("слишком много значений TLV в одном компоненте (" + _used + ")");
                }
            }
        }
    }
}
