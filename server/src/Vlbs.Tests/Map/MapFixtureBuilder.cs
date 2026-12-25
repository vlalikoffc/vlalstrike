using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using Vlbs.Server.Map;

namespace Vlbs.Tests
{
    public sealed class MapFixtureBuilder
    {
        private static readonly byte[] DefaultSceneHash =
            SHA256.HashData(Encoding.UTF8.GetBytes("vlbs-synthetic-scene"));

        public string SceneName = "TestScene";
        public string ScenePath = "Assets/Levels/Maps/TestScene.unity";
        public int[] Modes = { 2 };
        public bool BuildSettingsEnabled = true;
        public string[] ModeControllers = Array.Empty<string>();
        public string[] Warnings = Array.Empty<string>();
        public string[] MissingRefs = Array.Empty<string>();

        public List<MapGameObject> GameObjects = new List<MapGameObject>();
        public List<MapBoxCollider> BoxColliders = new List<MapBoxCollider>();
        public List<MapMesh> Meshes = new List<MapMesh>();
        public List<MapMeshCollider> MeshColliders = new List<MapMeshCollider>();
        public List<MapRigidbody> Rigidbodies = new List<MapRigidbody>();
        public List<MapComponent> Components = new List<MapComponent>();
        public List<MapModeObject> ModeObjects = new List<MapModeObject>();
        public List<MapSpawnManager> SpawnManagers = new List<MapSpawnManager>();
        public List<MapSpawnPoint> SpawnPoints = new List<MapSpawnPoint>();
        public List<MapEventCall> EventCalls = new List<MapEventCall>();

        public Dictionary<string, byte[]> SectionOverrides = new Dictionary<string, byte[]>(StringComparer.Ordinal);
        public HashSet<string> OmitSections = new HashSet<string>(StringComparer.Ordinal);
        public List<string> DuplicateSections = new List<string>();
        public List<KeyValuePair<string, byte[]>> ExtraSections = new List<KeyValuePair<string, byte[]>>();

        public static MapFixtureBuilder CreateValid()
        {
            MapFixtureBuilder builder = new MapFixtureBuilder();
            builder.Modes = new[] { 2 };
            int root = builder.AddGameObject(0, "Root");
            int map = builder.AddGameObject(root, "Map");
            int boxGo = builder.AddGameObject(map, "Box");
            int meshGo = builder.AddGameObject(map, "Mesh");
            int managerGo = builder.AddGameObject(root, "SpawnManager");
            int blueGo = builder.AddGameObject(managerGo, "Blue");
            int redGo = builder.AddGameObject(managerGo, "Red");
            int staticGo = builder.AddGameObject(managerGo, "Static");
            int randomGo = builder.AddGameObject(managerGo, "Random");

            builder.AddBox(boxGo, new MapVector3(0f, 0f, 0f), new MapVector3(2f, 2f, 2f));
            builder.AddMesh(
                new[]
                {
                    new MapVector3(0f, 0f, 0f),
                    new MapVector3(1f, 0f, 0f),
                    new MapVector3(0f, 1f, 0f)
                },
                new[] { 0, 1, 2 });
            builder.AddMeshCollider(meshGo, 1);

            int managerScript = builder.AddComponent(managerGo, "MonoBehaviour044");
            int blueScript = builder.AddComponent(blueGo, "MonoBehaviour251");
            int redScript = builder.AddComponent(redGo, "MonoBehaviour251");
            int staticScript = builder.AddComponent(staticGo, "MonoBehaviour251");
            int randomScript = builder.AddComponent(randomGo, "MonoBehaviour251");
            builder.SpawnManagers.Add(new MapSpawnManager
            {
                ScriptId = managerScript,
                GameObjectId = managerGo,
                BluePointId = 1,
                RedPointId = 2,
                StaticPointId = 3,
                RandomPointIds = new[] { 4 }
            });
            builder.AddSpawnPoint(blueScript, blueGo, 1, 0, new MapVector3(10f, 0f, 0f));
            builder.AddSpawnPoint(redScript, redGo, 2, 0, new MapVector3(-10f, 0f, 0f));
            builder.AddSpawnPoint(staticScript, staticGo, 3, 0, new MapVector3(0f, 0f, 20f));
            builder.AddSpawnPoint(randomScript, randomGo, 4, 1, new MapVector3(0f, 0f, 10f));
            return builder;
        }

        public int AddGameObject(int parentId, string name, int layer = 0)
        {
            MapGameObject item = new MapGameObject();
            item.Id = GameObjects.Count + 1;
            item.ParentId = parentId;
            item.FileId = (uint)(1000 + item.Id);
            item.Layer = layer;
            item.Name = name;
            item.Path = name;
            item.Tag = "Untagged";
            item.Flags = MapHierarchyFlags.ActiveSelf | MapHierarchyFlags.ActiveInHierarchy;
            item.LocalPosition = new MapVector3(1f, 2f, 3f);
            item.LocalRotation = MapQuaternion.Identity;
            item.LocalScale = new MapVector3(1f, 1f, 1f);
            item.WorldPosition = new MapVector3(1f, 2f, 3f);
            item.WorldRotation = MapQuaternion.Identity;
            item.WorldScale = new MapVector3(1f, 1f, 1f);
            GameObjects.Add(item);
            return item.Id;
        }

        public int AddBox(int gameObjectId, MapVector3 center, MapVector3 size)
        {
            MapBoxCollider box = new MapBoxCollider();
            box.Id = BoxColliders.Count + 1;
            box.GameObjectId = gameObjectId;
            box.Layer = 0;
            box.Tag = "Untagged";
            box.Flags = MapBoxFlags.Enabled | MapBoxFlags.ActiveInHierarchy;
            box.RigidbodyId = 0;
            box.PhysicMaterial = string.Empty;
            box.FileId = (uint)(2000 + box.Id);
            box.CenterLocal = center;
            box.SizeLocal = size;
            box.WorldMatrix = MapMatrix4x4.Identity;
            box.WorldCenter = center;
            box.WorldHalfExtents = new MapVector3(size.X * 0.5f, size.Y * 0.5f, size.Z * 0.5f);
            box.WorldRotation = MapQuaternion.Identity;
            box.WorldSize = size;
            BoxColliders.Add(box);
            return box.Id;
        }

        public int AddMesh(MapVector3[] vertices, int[] indices)
        {
            MapMesh mesh = new MapMesh();
            mesh.MeshIndex = Meshes.Count + 1;
            mesh.Guid = "mesh-guid-" + mesh.MeshIndex;
            mesh.Name = "SyntheticMesh" + mesh.MeshIndex;
            mesh.VertexCount = vertices.Length;
            mesh.IndexCount = indices.Length;
            mesh.SubMeshCount = 1;
            mesh.Vertices = new float[vertices.Length * 3];
            MapVector3 min = new MapVector3(float.PositiveInfinity, float.PositiveInfinity, float.PositiveInfinity);
            MapVector3 max = new MapVector3(float.NegativeInfinity, float.NegativeInfinity, float.NegativeInfinity);
            for (int i = 0; i < vertices.Length; i++)
            {
                mesh.Vertices[i * 3] = vertices[i].X;
                mesh.Vertices[i * 3 + 1] = vertices[i].Y;
                mesh.Vertices[i * 3 + 2] = vertices[i].Z;
                min.X = MathF.Min(min.X, vertices[i].X);
                min.Y = MathF.Min(min.Y, vertices[i].Y);
                min.Z = MathF.Min(min.Z, vertices[i].Z);
                max.X = MathF.Max(max.X, vertices[i].X);
                max.Y = MathF.Max(max.Y, vertices[i].Y);
                max.Z = MathF.Max(max.Z, vertices[i].Z);
            }
            mesh.BoundsMin = vertices.Length == 0 ? MapVector3.Zero : min;
            mesh.BoundsMax = vertices.Length == 0 ? MapVector3.Zero : max;
            mesh.Indices = (int[])indices.Clone();
            Meshes.Add(mesh);
            return mesh.MeshIndex;
        }

        public int AddMeshCollider(int gameObjectId, int meshIndex)
        {
            return AddMeshCollider(gameObjectId, meshIndex, MapMatrix4x4.Identity,
                MapMeshColliderFlags.Enabled | MapMeshColliderFlags.ActiveInHierarchy);
        }

        public int AddMeshCollider(int gameObjectId, int meshIndex, MapMatrix4x4 matrix, MapMeshColliderFlags flags)
        {
            MapMeshCollider collider = new MapMeshCollider();
            collider.Id = MeshColliders.Count + 1;
            collider.GameObjectId = gameObjectId;
            collider.MeshIndex = meshIndex;
            collider.Layer = 0;
            collider.Tag = "Untagged";
            collider.Flags = flags;
            collider.RigidbodyId = 0;
            collider.PhysicMaterial = string.Empty;
            collider.FileId = (uint)(3000 + collider.Id);
            collider.WorldMatrix = matrix;
            MeshColliders.Add(collider);
            return collider.Id;
        }

        public int AddRigidbody(int gameObjectId)
        {
            MapRigidbody body = new MapRigidbody();
            body.Id = Rigidbodies.Count + 1;
            body.GameObjectId = gameObjectId;
            body.Layer = 0;
            body.Flags = MapRigidbodyFlags.Enabled | MapRigidbodyFlags.ActiveInHierarchy;
            body.FileId = (uint)(4000 + body.Id);
            body.Mass = 5f;
            body.Drag = 0.1f;
            body.AngularDrag = 0.2f;
            body.UseGravity = true;
            Rigidbodies.Add(body);
            return body.Id;
        }

        public int AddComponent(int gameObjectId, string className, MapField[] fields = null)
        {
            MapComponent component = new MapComponent();
            component.Id = Components.Count + 1;
            component.GameObjectId = gameObjectId;
            component.ClassName = className;
            component.ScriptGuid = "script-guid-" + className;
            component.FileId = (uint)(5000 + component.Id);
            component.Flags = MapComponentFlags.Enabled | MapComponentFlags.ActiveInHierarchy;
            component.Fields = fields ?? Array.Empty<MapField>();
            Components.Add(component);
            return component.Id;
        }

        public int AddModeObject(int scriptId, int gameObjectId, int kind, uint requiredModeMask)
        {
            MapModeObject item = new MapModeObject();
            item.Id = ModeObjects.Count + 1;
            item.ScriptId = scriptId;
            item.GameObjectId = gameObjectId;
            item.Kind = kind;
            item.RequiredModeMask = requiredModeMask;
            item.Flags = MapModeObjectFlags.Enabled | MapModeObjectFlags.ActiveInHierarchy;
            ModeObjects.Add(item);
            return item.Id;
        }

        public int AddSpawnPoint(int scriptId, int gameObjectId, int role, int randomIndex, MapVector3 position)
        {
            MapSpawnPoint point = new MapSpawnPoint();
            point.Id = SpawnPoints.Count + 1;
            point.ScriptId = scriptId;
            point.GameObjectId = gameObjectId;
            point.Role = role;
            point.RandomIndex = randomIndex;
            point.Flags = FlagsForPosition(position);
            point.WorldPosition = position;
            point.WorldRotation = MapQuaternion.Identity;
            point.EulerAngles = MapVector3.Zero;
            point.LocalScale = new MapVector3(1f, 1f, 1f);
            SpawnPoints.Add(point);
            return point.Id;
        }

        public static MapSpawnPointFlags FlagsForPosition(MapVector3 position)
        {
            MapSpawnPointFlags flags = MapSpawnPointFlags.ActiveInHierarchy;
            if (position.IsFinite)
            {
                flags |= MapSpawnPointFlags.PositionFinite;
                if (position.IsZero)
                {
                    flags |= MapSpawnPointFlags.PositionZero;
                }
            }
            return flags;
        }

        public byte[] BuildPayload()
        {
            return MapFixtureWriter.BuildPayload(this);
        }

        public byte[] BuildFile()
        {
            return WrapPayload(BuildPayload());
        }

        public static byte[] WrapPayload(byte[] payload, byte[] sceneSha = null)
        {
            if (payload == null)
            {
                throw new ArgumentNullException(nameof(payload));
            }
            byte[] compressed = Compress(payload);
            byte[] hash = SHA256.HashData(payload);
            byte[] sceneHash = sceneSha ?? DefaultSceneHash;
            byte[] file = new byte[128 + compressed.Length];
            Encoding.ASCII.GetBytes("BSMAP001", 0, 8, file, 0);
            BinaryPrimitives.WriteUInt32LittleEndian(file.AsSpan(8, 4), 1u);
            Encoding.ASCII.GetBytes("6.1.4", 0, 5, file, 12);
            BinaryPrimitives.WriteUInt32LittleEndian(file.AsSpan(20, 4), 1u);
            BinaryPrimitives.WriteUInt32LittleEndian(file.AsSpan(24, 4), (uint)payload.Length);
            BinaryPrimitives.WriteUInt32LittleEndian(file.AsSpan(28, 4), (uint)compressed.Length);
            BinaryPrimitives.WriteUInt64LittleEndian(file.AsSpan(32, 8), (ulong)file.Length);
            Buffer.BlockCopy(sceneHash, 0, file, 40, 32);
            Buffer.BlockCopy(hash, 0, file, 72, 32);
            Buffer.BlockCopy(compressed, 0, file, 128, compressed.Length);
            return file;
        }

        public static byte[] Compress(byte[] payload)
        {
            using (MemoryStream output = new MemoryStream())
            {
                using (DeflateStream deflate = new DeflateStream(output, CompressionLevel.Optimal, true))
                {
                    deflate.Write(payload, 0, payload.Length);
                }
                return output.ToArray();
            }
        }
    }
}
