using System.Collections.Generic;
using UnityEngine;

public static class MapFlags
{
    public const uint HierarchyActiveSelf = 1u;
    public const uint HierarchyActiveInHierarchy = 2u;
    public const uint HierarchyIsStatic = 4u;

    public const uint BoxTrigger = 1u;
    public const uint BoxEnabled = 2u;
    public const uint BoxActive = 4u;
    public const uint BoxHasRigidbody = 8u;
    public const uint BoxHasShear = 16u;

    public const uint MeshConvex = 1u;
    public const uint MeshTrigger = 2u;
    public const uint MeshEnabled = 4u;
    public const uint MeshActive = 8u;
    public const uint MeshHasRigidbody = 16u;
    public const uint MeshMissing = 32u;

    public const uint RigidbodyEnabled = 1u;
    public const uint RigidbodyActive = 2u;

    public const uint ComponentEnabled = 1u;
    public const uint ComponentActive = 2u;

    public const uint ModeEnabled = 1u;
    public const uint ModeActive = 2u;

    public const uint SpawnZero = 1u;
    public const uint SpawnActive = 2u;
    public const uint SpawnFinite = 4u;
}

public sealed class MapRefData
{
    public byte Kind;
    public uint Id;
    public ulong FileId;
    public string TypeName = string.Empty;
    public string Guid = string.Empty;

    public static MapRefData Null()
    {
        return new MapRefData();
    }
}

public sealed class MapValueData
{
    public byte Type;
    public long Int64;
    public float Float32;
    public double Float64;
    public bool Bool;
    public string StringValue = string.Empty;
    public MapRefData Ref;
    public List<MapValueData> Items;
    public List<MapFieldData> Fields;
    public List<MapCallData> Calls;
}

public sealed class MapFieldData
{
    public string Name;
    public MapValueData Value;
}

public sealed class MapCallData
{
    public MapRefData Target;
    public string TargetAssemblyTypeName = string.Empty;
    public string MethodName = string.Empty;
    public uint Mode;
    public MapRefData ObjectArgument;
    public string ObjectArgumentAssemblyTypeName = string.Empty;
    public int IntArgument;
    public float FloatArgument;
    public string StringArgument = string.Empty;
    public bool BoolArgument;
    public uint CallState;
}

public sealed class MapHierarchyData
{
    public int Id;
    public int ParentId;
    public uint FileId;
    public int Layer;
    public string Name;
    public string Path;
    public string Tag;
    public uint Flags;
    public Vector3 LocalPos;
    public Quaternion LocalRot;
    public Vector3 LocalScale;
    public Vector3 WorldPos;
    public Quaternion WorldRot;
    public Vector3 WorldScale;
}

public sealed class MapBoxData
{
    public int Id;
    public int GameObjectId;
    public int Layer;
    public string Tag;
    public uint Flags;
    public int RigidbodyId;
    public string PhysicMaterial;
    public uint FileId;
    public Vector3 CenterLocal;
    public Vector3 SizeLocal;
    public Matrix4x4 WorldMatrix;
    public Vector3 WorldCenter;
    public Vector3 WorldHalfExtents;
    public Quaternion WorldRotation;
    public Vector3 WorldSize;
}

public sealed class MapMeshData
{
    public int MeshIndex;
    public string Guid;
    public string Name;
    public uint Flags;
    public int VertexCount;
    public int IndexCount;
    public int SubMeshCount;
    public Vector3 BoundsMin;
    public Vector3 BoundsMax;
    public float[] Vertices;
    public int[] Indices;
}

public sealed class MapMeshColliderData
{
    public int Id;
    public int GameObjectId;
    public int MeshIndex;
    public int Layer;
    public string Tag;
    public uint Flags;
    public int RigidbodyId;
    public string PhysicMaterial;
    public uint FileId;
    public Matrix4x4 WorldMatrix;
}

public sealed class MapRigidbodyData
{
    public int Id;
    public int GameObjectId;
    public int Layer;
    public uint Flags;
    public uint FileId;
    public float Mass;
    public float Drag;
    public float AngularDrag;
    public bool UseGravity;
    public bool IsKinematic;
    public uint Constraints;
    public uint Interpolation;
    public uint CollisionDetection;
}

public sealed class MapComponentData
{
    public int Id;
    public int GameObjectId;
    public string ClassName;
    public string ScriptGuid;
    public uint FileId;
    public uint Flags;
    public List<MapFieldData> Fields;
    public byte[] FieldBlob;
}

public sealed class MapNamedRefData
{
    public string FieldName;
    public MapRefData Ref;
}

public sealed class MapModeObjectData
{
    public int Id;
    public int ScriptId;
    public int GameObjectId;
    public int Kind;
    public uint RequiredModeMask;
    public uint Flags;
    public List<int> ChildGoIds = new List<int>();
    public List<MapNamedRefData> References = new List<MapNamedRefData>();
}

public sealed class MapSpawnManagerData
{
    public int ScriptId;
    public int GameObjectId;
    public int BluePointId;
    public int RedPointId;
    public int StaticPointId;
    public List<int> RandomPointIds = new List<int>();
    public bool MissingReference;
}

public sealed class MapSpawnPointData
{
    public int Id;
    public int ScriptId;
    public int GameObjectId;
    public int Role;
    public int RandomIndex;
    public uint Flags;
    public Vector3 WorldPos;
    public Quaternion WorldRot;
    public Vector3 EulerAngles;
    public Vector3 LocalScale;
}

public sealed class MapEventCallData
{
    public int OwnerScriptId;
    public string FieldName;
    public uint EventArrayIndex;
    public uint CallIndex;
    public MapCallData Call;
}

public sealed class MapAnomalyData
{
    public string Code;
    public string Detail;
}

public sealed class MapCountsData
{
    public int GameObjects;
    public int BoxColliders;
    public int BoxSolid;
    public int BoxTrigger;
    public int MeshColliders;
    public int MeshSolid;
    public int MeshTrigger;
    public int MeshConvex;
    public int MeshMissing;
    public int Triangles;
    public int Vertices;
    public int UniqueMeshes;
    public int Rigidbodies;
    public int SpawnManagers;
    public int SpawnPoints;
    public int ModeObjects;
    public int ModeObjects177;
    public int ModeObjects233;
    public int ModeObjects056;
    public int ModeObjects355;
    public int MonoBehaviours;
    public int UnityEventCalls;
}

public sealed class MapSceneBuild
{
    public string SceneName;
    public string ScenePath;
    public int[] Modes = new int[0];
    public bool BuildSettingsEnabled;
    public List<MapHierarchyData> Hierarchy = new List<MapHierarchyData>();
    public List<MapBoxData> Boxes = new List<MapBoxData>();
    public List<MapMeshData> Meshes = new List<MapMeshData>();
    public List<MapMeshColliderData> MeshColliders = new List<MapMeshColliderData>();
    public List<MapRigidbodyData> Rigidbodies = new List<MapRigidbodyData>();
    public List<MapComponentData> Components = new List<MapComponentData>();
    public List<MapModeObjectData> ModeObjects = new List<MapModeObjectData>();
    public List<MapSpawnManagerData> SpawnManagers = new List<MapSpawnManagerData>();
    public List<MapSpawnPointData> SpawnPoints = new List<MapSpawnPointData>();
    public List<MapEventCallData> EventCalls = new List<MapEventCallData>();
    public List<string> ModeControllers = new List<string>();
    public List<string> MissingRefs = new List<string>();
    public List<MapAnomalyData> Anomalies = new List<MapAnomalyData>();
    public MapCountsData Counts;
}
