using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

// JSON-поля, внутреннее устройство modeObjects/spawns/audit описано в tools/unity-map-exporter/FORMAT.md §14.
namespace Vlbs.Server.Map
{
    public sealed class MapCounts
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
        public Dictionary<string, int> ModeObjectsByKind;
        public int MonoBehaviours;
        public int UnityEventCalls;

        public string FindMismatch(MapStatistics statistics)
        {
            if (statistics == null)
            {
                return "нет статистики";
            }
            if (GameObjects != statistics.GameObjects) return Difference("gameObjects", GameObjects, statistics.GameObjects);
            if (BoxColliders != statistics.BoxColliders) return Difference("boxColliders", BoxColliders, statistics.BoxColliders);
            if (BoxSolid != statistics.BoxSolid) return Difference("boxSolid", BoxSolid, statistics.BoxSolid);
            if (BoxTrigger != statistics.BoxTrigger) return Difference("boxTrigger", BoxTrigger, statistics.BoxTrigger);
            if (MeshColliders != statistics.MeshColliders) return Difference("meshColliders", MeshColliders, statistics.MeshColliders);
            if (MeshSolid != statistics.MeshSolid) return Difference("meshSolid", MeshSolid, statistics.MeshSolid);
            if (MeshTrigger != statistics.MeshTrigger) return Difference("meshTrigger", MeshTrigger, statistics.MeshTrigger);
            if (MeshConvex != statistics.MeshConvex) return Difference("meshConvex", MeshConvex, statistics.MeshConvex);
            if (MeshMissing != statistics.MeshMissing) return Difference("meshMissing", MeshMissing, statistics.MeshMissing);
            if (Triangles != statistics.Triangles) return Difference("triangles", Triangles, statistics.Triangles);
            if (Vertices != statistics.Vertices) return Difference("vertices", Vertices, statistics.Vertices);
            if (UniqueMeshes != statistics.UniqueMeshes) return Difference("uniqueMeshes", UniqueMeshes, statistics.UniqueMeshes);
            if (Rigidbodies != statistics.Rigidbodies) return Difference("rigidbodies", Rigidbodies, statistics.Rigidbodies);
            if (SpawnManagers != statistics.SpawnManagers) return Difference("spawnManagers", SpawnManagers, statistics.SpawnManagers);
            if (SpawnPoints != statistics.SpawnPoints) return Difference("spawnPoints", SpawnPoints, statistics.SpawnPoints);
            if (ModeObjects != statistics.ModeObjects) return Difference("modeObjects", ModeObjects, statistics.ModeObjects);
            if (MonoBehaviours != statistics.MonoBehaviours) return Difference("monoBehaviours", MonoBehaviours, statistics.MonoBehaviours);
            if (UnityEventCalls != statistics.UnityEventCalls) return Difference("unityEventCalls", UnityEventCalls, statistics.UnityEventCalls);
            return FindKindMismatch(statistics);
        }

        private string FindKindMismatch(MapStatistics statistics)
        {
            if (ModeObjectsByKind == null || ModeObjectsByKind.Count == 0)
            {
                return null;
            }
            string mismatch = KindMismatch("177", statistics.ModeObjects177);
            if (mismatch != null) return mismatch;
            mismatch = KindMismatch("233", statistics.ModeObjects233);
            if (mismatch != null) return mismatch;
            mismatch = KindMismatch("056", statistics.ModeObjects056);
            if (mismatch != null) return mismatch;
            return KindMismatch("355", statistics.ModeObjects355);
        }

        private string KindMismatch(string key, int actual)
        {
            int expected;
            if (ModeObjectsByKind.TryGetValue(key, out expected) && expected != actual)
            {
                return "modeObjectsByKind[" + key + "]: в манифесте " + expected + ", в файле " + actual;
            }
            return null;
        }

        private static string Difference(string field, int expected, int actual)
        {
            return field + ": в манифесте " + expected + ", в файле " + actual;
        }
    }

    public sealed class MapManifestEntry
    {
        public string Id;
        public string Name;
        public string Scene;
        public string File;
        public long SizeBytes;
        public string FileSha256;
        public string SceneSha256;
        public string PayloadSha256;
        public int[] Modes = Array.Empty<int>();
        public MapCounts Counts;
        public string[] ModeControllers = Array.Empty<string>();
        public JsonElement[] ModeObjects = Array.Empty<JsonElement>();
        public string[] Flags = Array.Empty<string>();
        public string[] Warnings = Array.Empty<string>();
    }

    public sealed class MapManifest
    {
        public int FormatVersion;
        public string GameVersion;
        public string BsmapMagic;
        public int MapCount;
        public MapCounts Totals;
        public List<MapManifestEntry> Maps = new List<MapManifestEntry>();

        public MapManifestEntry FindById(string id)
        {
            for (int i = 0; i < Maps.Count; i++)
            {
                if (Maps[i].Id == id)
                {
                    return Maps[i];
                }
            }
            return null;
        }

        public MapManifestEntry FindByName(string sceneName)
        {
            for (int i = 0; i < Maps.Count; i++)
            {
                if (Maps[i].Name == sceneName)
                {
                    return Maps[i];
                }
            }
            return null;
        }
    }

    public static class MapManifestLoader
    {
        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            IncludeFields = true
        };

        public static MapManifest LoadFromDirectory(string mapsDirectory)
        {
            if (string.IsNullOrWhiteSpace(mapsDirectory))
            {
                throw new ArgumentException("Не указана папка карт", nameof(mapsDirectory));
            }
            return Load(Path.Combine(mapsDirectory, "manifest.json"));
        }

        public static MapManifest Load(string manifestPath)
        {
            string json;
            try
            {
                json = File.ReadAllText(manifestPath);
            }
            catch (IOException error)
            {
                throw new MapFormatException("не удалось прочитать manifest.json: " + error.Message, manifestPath);
            }
            MapManifest manifest;
            try
            {
                manifest = JsonSerializer.Deserialize<MapManifest>(json, JsonOptions);
            }
            catch (JsonException error)
            {
                throw new MapFormatException("битый JSON manifest.json: " + error.Message, manifestPath);
            }
            Validate(manifest, manifestPath);
            return manifest;
        }

        private static void Validate(MapManifest manifest, string path)
        {
            if (manifest == null)
            {
                throw new MapFormatException("manifest.json пуст", path);
            }
            if (manifest.FormatVersion != 1)
            {
                throw new MapFormatException("неподдерживаемая версия manifest.json: " + manifest.FormatVersion, path);
            }
            if (manifest.GameVersion != "6.1.4")
            {
                throw new MapFormatException("manifest.json для другой версии игры: " + manifest.GameVersion, path);
            }
            if (manifest.BsmapMagic != "BSMAP001")
            {
                throw new MapFormatException("manifest.json для другого формата: " + manifest.BsmapMagic, path);
            }
            if (manifest.Maps == null || manifest.Maps.Count == 0)
            {
                throw new MapFormatException("manifest.json не содержит списка карт", path);
            }
            if (manifest.MapCount != manifest.Maps.Count)
            {
                throw new MapFormatException(
                    "mapCount=" + manifest.MapCount + " не совпадает с числом записей " + manifest.Maps.Count, path);
            }
            HashSet<string> ids = new HashSet<string>(StringComparer.Ordinal);
            HashSet<string> names = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < manifest.Maps.Count; i++)
            {
                MapManifestEntry entry = manifest.Maps[i];
                if (entry == null || string.IsNullOrWhiteSpace(entry.Id) || string.IsNullOrWhiteSpace(entry.Name)
                    || string.IsNullOrWhiteSpace(entry.File))
                {
                    throw new MapFormatException("неполная запись карты #" + i + " в manifest.json", path);
                }
                if (!ids.Add(entry.Id) || !names.Add(entry.Name))
                {
                    throw new MapFormatException("дубликат карты в manifest.json: " + entry.Id + " / " + entry.Name, path);
                }
                if (entry.Counts == null)
                {
                    throw new MapFormatException("у карты " + entry.Id + " нет counts в manifest.json", path);
                }
                if (string.IsNullOrWhiteSpace(entry.FileSha256) || string.IsNullOrWhiteSpace(entry.SceneSha256)
                    || string.IsNullOrWhiteSpace(entry.PayloadSha256))
                {
                    throw new MapFormatException("у карты " + entry.Id + " не хватает sha256 в manifest.json", path);
                }
            }
            if (manifest.Totals == null)
            {
                throw new MapFormatException("в manifest.json нет totals", path);
            }
        }
    }
}
