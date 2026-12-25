using System;

namespace Vlbs.Server.Map
{
    public struct MapRef
    {
        public byte Kind;
        public uint Id;
        public ulong FileId;
        public string TypeName;
        public string Guid;

        public static MapRef Null => new MapRef { Kind = 0, TypeName = string.Empty, Guid = string.Empty };
    }

    public enum MapValueKind : byte
    {
        Null = 0,
        Int64 = 1,
        Float32 = 2,
        Float64 = 3,
        Bool = 4,
        String = 5,
        Ref = 6,
        Array = 7,
        Struct = 8,
        UnityEvent = 9
    }

    public sealed class MapValue
    {
        public MapValueKind Kind;
        public long Int64;
        public float Float32;
        public double Float64;
        public bool Bool;
        public string StringValue;
        public MapRef Reference;
        public MapValue[] Items = Array.Empty<MapValue>();
        public MapField[] Fields = Array.Empty<MapField>();
        public MapUnityEventCall[] Calls = Array.Empty<MapUnityEventCall>();

        public MapValue FindStructField(string name)
        {
            if (Kind != MapValueKind.Struct)
            {
                return null;
            }
            for (int i = 0; i < Fields.Length; i++)
            {
                if (Fields[i].Name == name)
                {
                    return Fields[i].Value;
                }
            }
            return null;
        }
    }

    public sealed class MapField
    {
        public string Name;
        public MapValue Value;

        public MapField(string name, MapValue value)
        {
            Name = name;
            Value = value;
        }
    }

    public sealed class MapUnityEventCall
    {
        public MapRef Target;
        public string TargetAssemblyTypeName;
        public string MethodName;
        public uint Mode;
        public MapRef ObjectArgument;
        public string ObjectArgumentAssemblyTypeName;
        public int IntArgument;
        public float FloatArgument;
        public string StringArgument;
        public bool BoolArgument;
        public uint CallState;
    }

    public sealed class MapComponent
    {
        public int Id;
        public int GameObjectId;
        public string ClassName;
        public string ScriptGuid;
        public uint FileId;
        public MapComponentFlags Flags;
        public MapField[] Fields = Array.Empty<MapField>();

        public bool Enabled => (Flags & MapComponentFlags.Enabled) != 0;
        public bool ActiveInHierarchy => (Flags & MapComponentFlags.ActiveInHierarchy) != 0;

        public MapValue FindField(string name)
        {
            for (int i = 0; i < Fields.Length; i++)
            {
                if (Fields[i].Name == name)
                {
                    return Fields[i].Value;
                }
            }
            return null;
        }
    }

    public sealed class MapNamedRef
    {
        public string FieldName;
        public MapRef Reference;
    }

    public sealed class MapModeObject
    {
        public int Id;
        public int ScriptId;
        public int GameObjectId;
        public int Kind;
        public uint RequiredModeMask;
        public MapModeObjectFlags Flags;
        public int[] ChildGameObjectIds = Array.Empty<int>();
        public MapNamedRef[] References = Array.Empty<MapNamedRef>();

        public bool Enabled => (Flags & MapModeObjectFlags.Enabled) != 0;
        public bool ActiveInHierarchy => (Flags & MapModeObjectFlags.ActiveInHierarchy) != 0;

        public bool RequiresMode(int gameMode)
        {
            if (gameMode < 0 || gameMode >= 32)
            {
                return false;
            }
            return (RequiredModeMask & (1u << gameMode)) != 0;
        }
    }
}
