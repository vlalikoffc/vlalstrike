using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Vlbs.Server.Map;
using Xunit;

namespace Vlbs.Tests
{
    internal static class MapRealSupport
    {
        public const int BaselineMaps = 70;
        public const int BaselineGameObjects = 16890;
        public const int BaselineBoxColliders = 8674;
        public const int BaselineBoxSolid = 6456;
        public const int BaselineBoxTrigger = 2218;
        public const int BaselineMeshColliders = 1426;
        public const int BaselineMeshSolid = 1372;
        public const int BaselineMeshTrigger = 54;
        public const int BaselineMeshConvex = 16;
        public const int BaselineMeshMissing = 2;
        public const int BaselineTriangles = 107424;
        public const int BaselineVertices = 201149;
        public const int BaselineUniqueMeshes = 1424;
        public const int BaselineRigidbodies = 96;
        public const int BaselineSpawnManagers = 70;
        public const int BaselineSpawnPoints = 1055;
        public const int BaselineModeObjects = 26;
        public const int BaselineModeObjects177 = 4;
        public const int BaselineModeObjects233 = 10;
        public const int BaselineModeObjects056 = 6;
        public const int BaselineModeObjects355 = 6;
        public const int BaselineMonoBehaviours = 8337;
        // Первый прогон разведки насчитал 229 по сырому YAML (ошибка разведки); фактический экспорт и Unity дают 186.
        public const int BaselineUnityEventCalls = 186;

        public static string MapsDirectory
        {
            get { return MapTestSupport.FindMapsDirectory(); }
        }

        public static MapManifest LoadManifest()
        {
            return MapManifestLoader.LoadFromDirectory(MapsDirectory);
        }

        public static MapVariantsManifest LoadVariants()
        {
            return MapVariantsLoader.LoadFromDirectory(MapsDirectory);
        }

        public static MapManifestEntry RequireMap(MapManifest manifest, string sceneName)
        {
            MapManifestEntry entry = manifest.FindByName(sceneName);
            Assert.True(entry != null, "В manifest.json нет карты со сценой " + sceneName);
            return entry;
        }

        public static MapDocument LoadMap(MapManifest manifest, MapManifestEntry entry)
        {
            string path = Path.Combine(MapsDirectory, entry.File);
            return MapLoader.Load(path, entry);
        }

        public static void AssertBaselineStatistics(MapStatistics stats)
        {
            Assert.Equal(BaselineGameObjects, stats.GameObjects);
            Assert.Equal(BaselineBoxColliders, stats.BoxColliders);
            Assert.Equal(BaselineBoxSolid, stats.BoxSolid);
            Assert.Equal(BaselineBoxTrigger, stats.BoxTrigger);
            Assert.Equal(BaselineMeshColliders, stats.MeshColliders);
            Assert.Equal(BaselineMeshSolid, stats.MeshSolid);
            Assert.Equal(BaselineMeshTrigger, stats.MeshTrigger);
            Assert.Equal(BaselineMeshConvex, stats.MeshConvex);
            Assert.Equal(BaselineMeshMissing, stats.MeshMissing);
            Assert.Equal(BaselineTriangles, stats.Triangles);
            Assert.Equal(BaselineVertices, stats.Vertices);
            Assert.Equal(BaselineUniqueMeshes, stats.UniqueMeshes);
            Assert.Equal(BaselineRigidbodies, stats.Rigidbodies);
            Assert.Equal(BaselineSpawnManagers, stats.SpawnManagers);
            Assert.Equal(BaselineSpawnPoints, stats.SpawnPoints);
            Assert.Equal(BaselineModeObjects, stats.ModeObjects);
            Assert.Equal(BaselineModeObjects177, stats.ModeObjects177);
            Assert.Equal(BaselineModeObjects233, stats.ModeObjects233);
            Assert.Equal(BaselineModeObjects056, stats.ModeObjects056);
            Assert.Equal(BaselineModeObjects355, stats.ModeObjects355);
            Assert.Equal(BaselineMonoBehaviours, stats.MonoBehaviours);
            Assert.Equal(BaselineUnityEventCalls, stats.UnityEventCalls);
        }

        public static void AssertBaselineCounts(MapCounts counts)
        {
            Assert.NotNull(counts);
            Assert.Equal(BaselineGameObjects, counts.GameObjects);
            Assert.Equal(BaselineBoxColliders, counts.BoxColliders);
            Assert.Equal(BaselineBoxSolid, counts.BoxSolid);
            Assert.Equal(BaselineBoxTrigger, counts.BoxTrigger);
            Assert.Equal(BaselineMeshColliders, counts.MeshColliders);
            Assert.Equal(BaselineMeshSolid, counts.MeshSolid);
            Assert.Equal(BaselineMeshTrigger, counts.MeshTrigger);
            Assert.Equal(BaselineMeshConvex, counts.MeshConvex);
            Assert.Equal(BaselineMeshMissing, counts.MeshMissing);
            Assert.Equal(BaselineTriangles, counts.Triangles);
            Assert.Equal(BaselineVertices, counts.Vertices);
            Assert.Equal(BaselineUniqueMeshes, counts.UniqueMeshes);
            Assert.Equal(BaselineRigidbodies, counts.Rigidbodies);
            Assert.Equal(BaselineSpawnManagers, counts.SpawnManagers);
            Assert.Equal(BaselineSpawnPoints, counts.SpawnPoints);
            Assert.Equal(BaselineModeObjects, counts.ModeObjects);
            Assert.Equal(BaselineMonoBehaviours, counts.MonoBehaviours);
            Assert.Equal(BaselineUnityEventCalls, counts.UnityEventCalls);
            Assert.NotNull(counts.ModeObjectsByKind);
            Assert.Equal(BaselineModeObjects177, counts.ModeObjectsByKind["177"]);
            Assert.Equal(BaselineModeObjects233, counts.ModeObjectsByKind["233"]);
            Assert.Equal(BaselineModeObjects056, counts.ModeObjectsByKind["056"]);
            Assert.Equal(BaselineModeObjects355, counts.ModeObjectsByKind["355"]);
        }

        public static MapManifestEntry CloneEntry(MapManifestEntry source)
        {
            return new MapManifestEntry
            {
                Id = source.Id,
                Name = source.Name,
                Scene = source.Scene,
                File = source.File,
                SizeBytes = source.SizeBytes,
                FileSha256 = source.FileSha256,
                SceneSha256 = source.SceneSha256,
                PayloadSha256 = source.PayloadSha256,
                Modes = source.Modes,
                Counts = CloneCounts(source.Counts),
                ModeControllers = source.ModeControllers,
                ModeObjects = source.ModeObjects,
                Flags = source.Flags,
                Warnings = source.Warnings
            };
        }

        public static MapCounts CloneCounts(MapCounts source)
        {
            Assert.NotNull(source);
            MapCounts copy = new MapCounts
            {
                GameObjects = source.GameObjects,
                BoxColliders = source.BoxColliders,
                BoxSolid = source.BoxSolid,
                BoxTrigger = source.BoxTrigger,
                MeshColliders = source.MeshColliders,
                MeshSolid = source.MeshSolid,
                MeshTrigger = source.MeshTrigger,
                MeshConvex = source.MeshConvex,
                MeshMissing = source.MeshMissing,
                Triangles = source.Triangles,
                Vertices = source.Vertices,
                UniqueMeshes = source.UniqueMeshes,
                Rigidbodies = source.Rigidbodies,
                SpawnManagers = source.SpawnManagers,
                SpawnPoints = source.SpawnPoints,
                ModeObjects = source.ModeObjects,
                MonoBehaviours = source.MonoBehaviours,
                UnityEventCalls = source.UnityEventCalls,
                ModeObjectsByKind = new Dictionary<string, int>(source.ModeObjectsByKind)
            };
            return copy;
        }

        public static string RequiredWrapperForMode(int mode)
        {
            switch (mode)
            {
                case 7:
                case 12:
                    return "MonoBehaviour177";
                case 16:
                case 19:
                    return "MonoBehaviour233";
                case 21:
                    return "MonoBehaviour355";
                case 22:
                    return "MonoBehaviour056";
                default:
                    return null;
            }
        }

        public static void AssertFinite(float[] values)
        {
            for (int i = 0; i < values.Length; i++)
            {
                Assert.True(float.IsFinite(values[i]), "NaN/Inf в массиве по индексу " + i);
            }
        }

        public static string Snapshot(MapDocument document)
        {
            StringBuilder text = new StringBuilder();
            text.Append(document.SceneName).Append('|').Append(document.Meta.ScenePath).Append('|');
            text.Append(document.FormatVersion).Append('|').Append(document.Flags).Append('|');
            text.Append(MapTestSupport.Hex(document.SceneSha256)).Append('|');
            text.Append(MapTestSupport.Hex(document.PayloadSha256)).Append('|');
            AppendStatistics(text, document.Statistics);
            for (int i = 0; i < document.Anomalies.Count; i++)
            {
                text.Append("A:").Append(document.Anomalies[i].Code).Append('=').Append(document.Anomalies[i].Message).Append(';');
            }
            for (int i = 0; i < document.GameObjects.Length; i++)
            {
                MapGameObject item = document.GameObjects[i];
                text.Append("G:").Append(item.Id).Append(',').Append(item.ParentId).Append(',')
                    .Append(item.Name).Append(',').Append(item.Layer).Append(',').Append(item.Flags).Append(',')
                    .Append(item.WorldPosition).Append(',').Append(item.WorldRotation).Append(';');
            }
            for (int i = 0; i < document.BoxColliders.Length; i++)
            {
                MapBoxCollider box = document.BoxColliders[i];
                text.Append("B:").Append(box.Id).Append(',').Append(box.Flags).Append(',')
                    .Append(box.WorldCenter).Append(',').Append(box.WorldHalfExtents).Append(';');
            }
            for (int i = 0; i < document.Meshes.Length; i++)
            {
                MapMesh mesh = document.Meshes[i];
                text.Append("M:").Append(mesh.MeshIndex).Append(',').Append(mesh.VertexCount).Append(',')
                    .Append(mesh.IndexCount).Append(',').Append(mesh.BoundsMin).Append(',').Append(mesh.BoundsMax).Append(';');
            }
            for (int i = 0; i < document.MeshColliders.Length; i++)
            {
                MapMeshCollider collider = document.MeshColliders[i];
                text.Append("C:").Append(collider.Id).Append(',').Append(collider.MeshIndex).Append(',')
                    .Append(collider.Flags).Append(',').Append(MatrixText(collider.WorldMatrix)).Append(';');
            }
            for (int i = 0; i < document.Components.Length; i++)
            {
                MapComponent component = document.Components[i];
                text.Append("S:").Append(component.Id).Append(',').Append(component.GameObjectId).Append(',')
                    .Append(component.ClassName).Append(',').Append(component.ScriptGuid).Append(',')
                    .Append(component.Flags).Append(',').Append(component.Fields.Length).Append(';');
            }
            for (int i = 0; i < document.ModeObjects.Length; i++)
            {
                MapModeObject item = document.ModeObjects[i];
                text.Append("O:").Append(item.Id).Append(',').Append(item.ScriptId).Append(',')
                    .Append(item.GameObjectId).Append(',').Append(item.Kind).Append(',')
                    .Append(item.RequiredModeMask).Append(',').Append(item.Flags).Append(';');
            }
            for (int i = 0; i < document.SpawnPoints.Length; i++)
            {
                MapSpawnPoint point = document.SpawnPoints[i];
                text.Append("P:").Append(point.Id).Append(',').Append(point.ScriptId).Append(',')
                    .Append(point.GameObjectId).Append(',').Append(point.Role).Append(',')
                    .Append(point.RandomIndex).Append(',').Append(point.Flags).Append(',')
                    .Append(point.WorldPosition).Append(',').Append(point.Problems).Append(';');
            }
            for (int i = 0; i < document.EventCalls.Length; i++)
            {
                MapEventCall call = document.EventCalls[i];
                text.Append("E:").Append(call.OwnerScriptId).Append(',').Append(call.FieldName).Append(',')
                    .Append(call.Call.MethodName).Append(';');
            }
            for (int i = 0; i < document.Rigidbodies.Length; i++)
            {
                MapRigidbody body = document.Rigidbodies[i];
                text.Append("R:").Append(body.Id).Append(',').Append(body.GameObjectId).Append(',')
                    .Append(body.Flags).Append(',').Append(body.Mass.ToString("R", CultureInfo.InvariantCulture)).Append(';');
            }
            return text.ToString();
        }

        private static string MatrixText(MapMatrix4x4 m)
        {
            CultureInfo culture = CultureInfo.InvariantCulture;
            return string.Join(",",
                m.M00.ToString("R", culture), m.M01.ToString("R", culture), m.M02.ToString("R", culture), m.M03.ToString("R", culture),
                m.M10.ToString("R", culture), m.M11.ToString("R", culture), m.M12.ToString("R", culture), m.M13.ToString("R", culture),
                m.M20.ToString("R", culture), m.M21.ToString("R", culture), m.M22.ToString("R", culture), m.M23.ToString("R", culture),
                m.M30.ToString("R", culture), m.M31.ToString("R", culture), m.M32.ToString("R", culture), m.M33.ToString("R", culture));
        }

        private static void AppendStatistics(StringBuilder text, MapStatistics stats)
        {
            text.Append(stats.GameObjects).Append(',').Append(stats.BoxColliders).Append(',')
                .Append(stats.BoxSolid).Append(',').Append(stats.BoxTrigger).Append(',')
                .Append(stats.MeshColliders).Append(',').Append(stats.MeshSolid).Append(',')
                .Append(stats.MeshTrigger).Append(',').Append(stats.MeshConvex).Append(',')
                .Append(stats.MeshMissing).Append(',').Append(stats.Triangles).Append(',')
                .Append(stats.Vertices).Append(',').Append(stats.UniqueMeshes).Append(',')
                .Append(stats.Rigidbodies).Append(',').Append(stats.SpawnManagers).Append(',')
                .Append(stats.SpawnPoints).Append(',').Append(stats.ModeObjects).Append(',')
                .Append(stats.ModeObjects177).Append(',').Append(stats.ModeObjects233).Append(',')
                .Append(stats.ModeObjects056).Append(',').Append(stats.ModeObjects355).Append(',')
                .Append(stats.MonoBehaviours).Append(',').Append(stats.UnityEventCalls).Append('|');
        }
    }
}
