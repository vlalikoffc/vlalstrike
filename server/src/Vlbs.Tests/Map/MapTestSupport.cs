using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;
using Vlbs.Server.Map;
using Xunit;

namespace Vlbs.Tests
{
    public sealed class TempDirectory : IDisposable
    {
        public string Path { get; }

        public TempDirectory()
        {
            Path = System.IO.Path.Combine(
                System.IO.Path.GetTempPath(), "vlbs-map-tests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(Path);
        }

        public string Combine(string fileName)
        {
            return System.IO.Path.Combine(Path, fileName);
        }

        public string WriteFile(string fileName, byte[] bytes)
        {
            string path = Combine(fileName);
            File.WriteAllBytes(path, bytes);
            return path;
        }

        public string WriteText(string fileName, string text)
        {
            string path = Combine(fileName);
            File.WriteAllText(path, text);
            return path;
        }

        public void Dispose()
        {
            try
            {
                Directory.Delete(Path, true);
            }
            catch (IOException)
            {
            }
            catch (UnauthorizedAccessException)
            {
            }
        }
    }

    public sealed class SyntheticMapFile
    {
        public string Id;
        public string FileName;
        public byte[] Bytes;
        public MapDocument Document;
    }

    public static class MapTestSupport
    {
        public static MapDocument LoadSynthetic(MapFixtureBuilder builder, string sourcePath = "synthetic.bsmap")
        {
            return MapLoader.Parse(builder.BuildFile(), sourcePath);
        }

        public static MapDocument LoadConfigured(Action<MapFixtureBuilder> configure)
        {
            MapFixtureBuilder builder = MapFixtureBuilder.CreateValid();
            configure(builder);
            return LoadSynthetic(builder);
        }

        public static MapFormatException ExpectFormatError(Action action, string fragment = null, long? offset = null)
        {
            MapFormatException error = Assert.Throws<MapFormatException>(action);
            if (fragment != null)
            {
                Assert.Contains(fragment, error.Message);
            }
            if (offset.HasValue)
            {
                Assert.Equal(offset.Value, error.Offset);
            }
            return error;
        }

        public static byte[] ReadPayload(byte[] file)
        {
            if (file.Length < 128)
            {
                throw new InvalidOperationException("Файл короче заголовка");
            }
            int compressedSize = (int)BinaryPrimitives.ReadUInt32LittleEndian(file.AsSpan(28, 4));
            using (MemoryStream source = new MemoryStream(file, 128, compressedSize, false))
            using (DeflateStream inflater = new DeflateStream(source, CompressionMode.Decompress))
            using (MemoryStream output = new MemoryStream())
            {
                inflater.CopyTo(output);
                return output.ToArray();
            }
        }

        public static byte[] Rewrap(byte[] original, byte[] payload)
        {
            return MapFixtureBuilder.WrapPayload(payload, Slice(original, 40, 32));
        }

        public static byte[] Slice(byte[] source, int offset, int length)
        {
            byte[] result = new byte[length];
            Buffer.BlockCopy(source, offset, result, 0, length);
            return result;
        }

        public static void PatchUInt32(byte[] data, int offset, uint value)
        {
            BinaryPrimitives.WriteUInt32LittleEndian(data.AsSpan(offset, 4), value);
        }

        public static void PatchUInt64(byte[] data, int offset, ulong value)
        {
            BinaryPrimitives.WriteUInt64LittleEndian(data.AsSpan(offset, 8), value);
        }

        public static string Hex(byte[] bytes)
        {
            return Convert.ToHexString(bytes).ToLowerInvariant();
        }

        public static string FindMapsDirectory()
        {
            string directory = AppContext.BaseDirectory;
            for (int depth = 0; depth < 12 && !string.IsNullOrEmpty(directory); depth++)
            {
                string candidate = System.IO.Path.Combine(directory, "server", "maps");
                if (File.Exists(System.IO.Path.Combine(candidate, "manifest.json")))
                {
                    return candidate;
                }
                DirectoryInfo parent = Directory.GetParent(directory);
                directory = parent == null ? null : parent.FullName;
            }
            throw new DirectoryNotFoundException(
                "Не найдена папка server/maps с manifest.json от " + AppContext.BaseDirectory);
        }

        public static SyntheticMapFile WriteMap(
            TempDirectory directory, string id, string fileName, MapFixtureBuilder builder)
        {
            byte[] bytes = builder.BuildFile();
            directory.WriteFile(fileName, bytes);
            SyntheticMapFile map = new SyntheticMapFile();
            map.Id = id;
            map.FileName = fileName;
            map.Bytes = bytes;
            map.Document = MapLoader.Parse(bytes, fileName);
            return map;
        }

        public static string WriteManifest(TempDirectory directory, IReadOnlyList<SyntheticMapFile> maps)
        {
            List<object> entries = new List<object>();
            for (int i = 0; i < maps.Count; i++)
            {
                SyntheticMapFile map = maps[i];
                MapDocument document = map.Document;
                entries.Add(new
                {
                    id = map.Id,
                    name = document.SceneName,
                    scene = document.Meta.ScenePath,
                    file = map.FileName,
                    sizeBytes = map.Bytes.Length,
                    fileSha256 = Hex(SHA256.HashData(map.Bytes)),
                    sceneSha256 = Hex(document.SceneSha256),
                    payloadSha256 = Hex(document.PayloadSha256),
                    modes = document.Meta.Modes,
                    counts = BuildCounts(document.Statistics),
                    modeControllers = Array.Empty<string>(),
                    modeObjects = Array.Empty<object>(),
                    flags = Array.Empty<string>(),
                    warnings = Array.Empty<string>()
                });
            }
            var manifest = new
            {
                formatVersion = 1,
                gameVersion = "6.1.4",
                bsmapMagic = "BSMAP001",
                mapCount = maps.Count,
                totals = BuildCounts(SumStatistics(maps)),
                maps = entries
            };
            string json = JsonSerializer.Serialize(manifest);
            directory.WriteText("manifest.json", json);
            return json;
        }

        private static object BuildCounts(MapStatistics stats)
        {
            return new
            {
                gameObjects = stats.GameObjects,
                boxColliders = stats.BoxColliders,
                boxSolid = stats.BoxSolid,
                boxTrigger = stats.BoxTrigger,
                meshColliders = stats.MeshColliders,
                meshSolid = stats.MeshSolid,
                meshTrigger = stats.MeshTrigger,
                meshConvex = stats.MeshConvex,
                meshMissing = stats.MeshMissing,
                triangles = stats.Triangles,
                vertices = stats.Vertices,
                uniqueMeshes = stats.UniqueMeshes,
                rigidbodies = stats.Rigidbodies,
                spawnManagers = stats.SpawnManagers,
                spawnPoints = stats.SpawnPoints,
                modeObjects = stats.ModeObjects,
                modeObjectsByKind = new Dictionary<string, int>
                {
                    { "177", stats.ModeObjects177 },
                    { "233", stats.ModeObjects233 },
                    { "056", stats.ModeObjects056 },
                    { "355", stats.ModeObjects355 }
                },
                monoBehaviours = stats.MonoBehaviours,
                unityEventCalls = stats.UnityEventCalls
            };
        }

        private static MapStatistics SumStatistics(IReadOnlyList<SyntheticMapFile> maps)
        {
            MapStatistics total = new MapStatistics();
            for (int i = 0; i < maps.Count; i++)
            {
                AddStatistics(total, maps[i].Document.Statistics);
            }
            return total;
        }

        public static void AddStatistics(MapStatistics total, MapStatistics part)
        {
            total.GameObjects += part.GameObjects;
            total.BoxColliders += part.BoxColliders;
            total.BoxSolid += part.BoxSolid;
            total.BoxTrigger += part.BoxTrigger;
            total.MeshColliders += part.MeshColliders;
            total.MeshSolid += part.MeshSolid;
            total.MeshTrigger += part.MeshTrigger;
            total.MeshConvex += part.MeshConvex;
            total.MeshMissing += part.MeshMissing;
            total.Triangles += part.Triangles;
            total.Vertices += part.Vertices;
            total.UniqueMeshes += part.UniqueMeshes;
            total.Rigidbodies += part.Rigidbodies;
            total.SpawnManagers += part.SpawnManagers;
            total.SpawnPoints += part.SpawnPoints;
            total.ModeObjects += part.ModeObjects;
            total.ModeObjects177 += part.ModeObjects177;
            total.ModeObjects233 += part.ModeObjects233;
            total.ModeObjects056 += part.ModeObjects056;
            total.ModeObjects355 += part.ModeObjects355;
            total.MonoBehaviours += part.MonoBehaviours;
            total.UnityEventCalls += part.UnityEventCalls;
        }
    }
}
