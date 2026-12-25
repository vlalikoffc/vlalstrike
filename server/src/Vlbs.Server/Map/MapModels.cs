using System;
using System.Collections.Generic;

namespace Vlbs.Server.Map
{
    [Flags]
    public enum MapHierarchyFlags : uint
    {
        None = 0,
        ActiveSelf = 1,
        ActiveInHierarchy = 2,
        IsStatic = 4
    }

    [Flags]
    public enum MapBoxFlags : uint
    {
        None = 0,
        Trigger = 1,
        Enabled = 2,
        ActiveInHierarchy = 4,
        HasAttachedRigidbody = 8,
        WorldHasShear = 16
    }

    [Flags]
    public enum MapMeshColliderFlags : uint
    {
        None = 0,
        Convex = 1,
        Trigger = 2,
        Enabled = 4,
        ActiveInHierarchy = 8,
        HasAttachedRigidbody = 16,
        MissingMesh = 32
    }

    [Flags]
    public enum MapRigidbodyFlags : uint
    {
        None = 0,
        Enabled = 1,
        ActiveInHierarchy = 2
    }

    [Flags]
    public enum MapComponentFlags : uint
    {
        None = 0,
        Enabled = 1,
        ActiveInHierarchy = 2
    }

    [Flags]
    public enum MapModeObjectFlags : uint
    {
        None = 0,
        Enabled = 1,
        ActiveInHierarchy = 2
    }

    [Flags]
    public enum MapSpawnPointFlags : uint
    {
        None = 0,
        PositionZero = 1,
        ActiveInHierarchy = 2,
        PositionFinite = 4
    }

    [Flags]
    public enum MapSpawnProblem : uint
    {
        None = 0,
        ZeroPosition = 1,
        NonFinite = 2,
        CoincidesWithOppositeTeam = 4,
        UnreferencedByManager = 8,
        ManagerReferenceMissing = 16,
        RoleIndexMismatch = 32
    }

    public sealed class MapAnomaly
    {
        public string Code;
        public string Message;

        public MapAnomaly(string code, string message)
        {
            Code = code;
            Message = message;
        }

        public override string ToString()
        {
            return Code + ": " + Message;
        }
    }

    public sealed class MapStatistics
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

    public sealed class MapMeta
    {
        public string SceneName;
        public string ScenePath;
        public int[] Modes = Array.Empty<int>();
        public bool BuildSettingsEnabled;
        public string[] ModeControllers = Array.Empty<string>();
        public string[] Warnings = Array.Empty<string>();
        public string[] MissingRefs = Array.Empty<string>();
    }

    public sealed class MapDocument
    {
        public string SourcePath;
        public uint FormatVersion;
        public string GameVersion;
        public uint Flags;
        public byte[] SceneSha256;
        public byte[] PayloadSha256;
        public MapGameObject[] GameObjects = Array.Empty<MapGameObject>();
        public MapBoxCollider[] BoxColliders = Array.Empty<MapBoxCollider>();
        public MapMesh[] Meshes = Array.Empty<MapMesh>();
        public MapMeshCollider[] MeshColliders = Array.Empty<MapMeshCollider>();
        public MapRigidbody[] Rigidbodies = Array.Empty<MapRigidbody>();
        public MapComponent[] Components = Array.Empty<MapComponent>();
        public MapModeObject[] ModeObjects = Array.Empty<MapModeObject>();
        public MapSpawnManager[] SpawnManagers = Array.Empty<MapSpawnManager>();
        public MapSpawnPoint[] SpawnPoints = Array.Empty<MapSpawnPoint>();
        public MapEventCall[] EventCalls = Array.Empty<MapEventCall>();
        public MapMeta Meta;
        public MapStatistics Statistics = new MapStatistics();
        public readonly List<MapAnomaly> Anomalies = new List<MapAnomaly>();

        public string SceneName => Meta == null ? string.Empty : Meta.SceneName;

        public MapGameObject FindGameObject(int id)
        {
            if (id < 1 || id > GameObjects.Length)
            {
                return null;
            }
            return GameObjects[id - 1];
        }

        public MapComponent FindComponent(int id)
        {
            if (id < 1 || id > Components.Length)
            {
                return null;
            }
            return Components[id - 1];
        }

        public MapMesh FindMesh(int meshIndex)
        {
            if (meshIndex < 1 || meshIndex > Meshes.Length)
            {
                return null;
            }
            return Meshes[meshIndex - 1];
        }

        public MapRigidbody FindRigidbody(int id)
        {
            if (id < 1 || id > Rigidbodies.Length)
            {
                return null;
            }
            return Rigidbodies[id - 1];
        }

        public MapSpawnPoint FindSpawnPoint(int id)
        {
            if (id < 1 || id > SpawnPoints.Length)
            {
                return null;
            }
            return SpawnPoints[id - 1];
        }

        public bool HasAnomaly(string code)
        {
            for (int i = 0; i < Anomalies.Count; i++)
            {
                if (Anomalies[i].Code == code)
                {
                    return true;
                }
            }
            return false;
        }
    }

    public sealed class MapGameObject
    {
        public int Id;
        public int ParentId;
        public uint FileId;
        public int Layer;
        public string Name;
        public string Path;
        public string Tag;
        public MapHierarchyFlags Flags;
        public MapVector3 LocalPosition;
        public MapQuaternion LocalRotation;
        public MapVector3 LocalScale;
        public MapVector3 WorldPosition;
        public MapQuaternion WorldRotation;
        public MapVector3 WorldScale;

        public bool ActiveSelf => (Flags & MapHierarchyFlags.ActiveSelf) != 0;
        public bool ActiveInHierarchy => (Flags & MapHierarchyFlags.ActiveInHierarchy) != 0;
        public bool IsStatic => (Flags & MapHierarchyFlags.IsStatic) != 0;
    }

    public sealed class MapBoxCollider
    {
        public int Id;
        public int GameObjectId;
        public int Layer;
        public string Tag;
        public MapBoxFlags Flags;
        public int RigidbodyId;
        public string PhysicMaterial;
        public uint FileId;
        public MapVector3 CenterLocal;
        public MapVector3 SizeLocal;
        public MapMatrix4x4 WorldMatrix;
        public MapVector3 WorldCenter;
        public MapVector3 WorldHalfExtents;
        public MapQuaternion WorldRotation;
        public MapVector3 WorldSize;

        public bool IsTrigger => (Flags & MapBoxFlags.Trigger) != 0;
        public bool Enabled => (Flags & MapBoxFlags.Enabled) != 0;
        public bool ActiveInHierarchy => (Flags & MapBoxFlags.ActiveInHierarchy) != 0;
        public bool HasAttachedRigidbody => (Flags & MapBoxFlags.HasAttachedRigidbody) != 0;
        public bool WorldHasShear => (Flags & MapBoxFlags.WorldHasShear) != 0;
    }

    public sealed class MapMesh
    {
        public int MeshIndex;
        public string Guid;
        public string Name;
        public uint Flags;
        public int VertexCount;
        public int IndexCount;
        public int SubMeshCount;
        public MapVector3 BoundsMin;
        public MapVector3 BoundsMax;
        public float[] Vertices = Array.Empty<float>();
        public int[] Indices = Array.Empty<int>();

        public int TriangleCount => IndexCount / 3;
    }

    public sealed class MapMeshCollider
    {
        public int Id;
        public int GameObjectId;
        public int MeshIndex;
        public int Layer;
        public string Tag;
        public MapMeshColliderFlags Flags;
        public int RigidbodyId;
        public string PhysicMaterial;
        public uint FileId;
        public MapMatrix4x4 WorldMatrix;

        public bool Convex => (Flags & MapMeshColliderFlags.Convex) != 0;
        public bool IsTrigger => (Flags & MapMeshColliderFlags.Trigger) != 0;
        public bool Enabled => (Flags & MapMeshColliderFlags.Enabled) != 0;
        public bool ActiveInHierarchy => (Flags & MapMeshColliderFlags.ActiveInHierarchy) != 0;
        public bool HasAttachedRigidbody => (Flags & MapMeshColliderFlags.HasAttachedRigidbody) != 0;
        public bool MissingMesh => (Flags & MapMeshColliderFlags.MissingMesh) != 0 || MeshIndex == 0;
    }

    public sealed class MapRigidbody
    {
        public int Id;
        public int GameObjectId;
        public int Layer;
        public MapRigidbodyFlags Flags;
        public uint FileId;
        public float Mass;
        public float Drag;
        public float AngularDrag;
        public bool UseGravity;
        public bool IsKinematic;
        public uint Constraints;
        public uint Interpolation;
        public uint CollisionDetection;

        public bool Enabled => (Flags & MapRigidbodyFlags.Enabled) != 0;
        public bool ActiveInHierarchy => (Flags & MapRigidbodyFlags.ActiveInHierarchy) != 0;
    }

    public sealed class MapSpawnManager
    {
        public int ScriptId;
        public int GameObjectId;
        public int BluePointId;
        public int RedPointId;
        public int StaticPointId;
        public int[] RandomPointIds = Array.Empty<int>();
    }

    public sealed class MapSpawnPoint
    {
        public int Id;
        public int ScriptId;
        public int GameObjectId;
        public int Role;
        public int RandomIndex;
        public MapSpawnPointFlags Flags;
        public MapVector3 WorldPosition;
        public MapQuaternion WorldRotation;
        public MapVector3 EulerAngles;
        public MapVector3 LocalScale;
        public MapSpawnProblem Problems;

        public bool PositionFinite => (Flags & MapSpawnPointFlags.PositionFinite) != 0;
        public bool IsPositionValid => (Problems & (MapSpawnProblem.ZeroPosition | MapSpawnProblem.NonFinite)) == 0;
        public bool IsTeamSpawn => Role == 1 || Role == 2;
        public bool IsRandom => Role == 4;
    }

    public sealed class MapEventCall
    {
        public int OwnerScriptId;
        public string FieldName;
        public uint EventArrayIndex;
        public uint CallIndex;
        public MapUnityEventCall Call;
    }
}
