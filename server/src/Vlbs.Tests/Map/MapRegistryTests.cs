using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using Vlbs.Server.Map;
using Xunit;

namespace Vlbs.Tests
{
    public class MapRegistryTests
    {
        [Fact]
        public void Registry_SharedLookupCacheAndLoadAll_WorkForSyntheticMaps()
        {
            using TempDirectory directory = new TempDirectory();
            MapFixtureBuilder alphaBuilder = MapFixtureBuilder.CreateValid();
            alphaBuilder.SceneName = "AlphaScene";
            alphaBuilder.ScenePath = "Assets/Levels/Maps/AlphaScene.unity";
            SyntheticMapFile alpha = MapTestSupport.WriteMap(
                directory, "alpha", "alpha.bsmap", alphaBuilder);
            MapFixtureBuilder betaBuilder = MapFixtureBuilder.CreateValid();
            betaBuilder.SceneName = "BetaScene";
            betaBuilder.ScenePath = "Assets/Levels/Maps/BetaScene.unity";
            betaBuilder.AddGameObject(0, "Extra");
            SyntheticMapFile beta = MapTestSupport.WriteMap(directory, "beta", "beta.bsmap", betaBuilder);
            MapTestSupport.WriteManifest(directory, new[] { alpha, beta });

            MapRegistry registry = new MapRegistry(directory.Path);

            Assert.Equal(Path.GetFullPath(directory.Path), registry.MapsDirectory);
            Assert.Equal(2, registry.Count);
            Assert.Equal(2, registry.Entries.Count);
            Assert.Equal("alpha", registry.Entries[0].Id);
            Assert.Equal("beta", registry.Entries[1].Id);
            Assert.True(registry.Contains("alpha"));
            Assert.True(registry.Contains("AlphaScene"));
            Assert.True(registry.Contains("beta"));
            Assert.True(registry.Contains("BetaScene"));
            Assert.False(registry.Contains("missing"));
            Assert.False(registry.Contains(null));
            Assert.False(registry.Contains(""));

            MapDocument alphaById = registry.GetById("alpha");
            Assert.Same(alphaById, registry.Get("alpha"));
            Assert.Same(alphaById, registry.Get("AlphaScene"));
            Assert.Equal("AlphaScene", alphaById.SceneName);
            Assert.Equal(9, alphaById.Statistics.GameObjects);
            MapDocument betaDoc = registry.Get("BetaScene");
            Assert.Same(betaDoc, registry.GetById("beta"));
            Assert.Equal("BetaScene", betaDoc.SceneName);
            Assert.Equal(10, betaDoc.Statistics.GameObjects);

            MapCollisionGeometry geometry = registry.GetGeometry("alpha");
            Assert.Same(geometry, registry.GetGeometry("AlphaScene"));
            Assert.Equal("AlphaScene", geometry.SceneName);
            Assert.Equal(1, geometry.BoxCount);
            Assert.Equal(1, geometry.TriangleCount);

            IReadOnlyList<MapDocument> all = registry.LoadAll();
            Assert.Equal(2, all.Count);
            Assert.Same(alphaById, all[0]);
            Assert.Same(betaDoc, all[1]);
        }

        [Fact]
        public void Registry_ConcurrentAccess_IsThreadSafeAndCached()
        {
            using TempDirectory directory = new TempDirectory();
            MapFixtureBuilder alphaBuilder = MapFixtureBuilder.CreateValid();
            alphaBuilder.SceneName = "AlphaScene";
            SyntheticMapFile alpha = MapTestSupport.WriteMap(
                directory, "alpha", "alpha.bsmap", alphaBuilder);
            MapFixtureBuilder betaBuilder = MapFixtureBuilder.CreateValid();
            betaBuilder.SceneName = "BetaScene";
            SyntheticMapFile beta = MapTestSupport.WriteMap(directory, "beta", "beta.bsmap", betaBuilder);
            MapTestSupport.WriteManifest(directory, new[] { alpha, beta });
            MapRegistry registry = new MapRegistry(directory.Path);

            MapDocument[] documents = new MapDocument[16];
            MapCollisionGeometry[] geometries = new MapCollisionGeometry[16];
            Parallel.For(0, 16, i =>
            {
                string id = i % 2 == 0 ? "alpha" : "beta";
                documents[i] = registry.GetById(id);
                geometries[i] = registry.GetGeometry(i % 2 == 0 ? "AlphaScene" : "BetaScene");
            });

            for (int i = 0; i < 16; i++)
            {
                if (i % 2 == 0)
                {
                    Assert.Same(documents[0], documents[i]);
                    Assert.Same(geometries[0], geometries[i]);
                }
                else
                {
                    Assert.Same(documents[1], documents[i]);
                    Assert.Same(geometries[1], geometries[i]);
                }
            }
        }

        [Fact]
        public void Registry_UnknownAndBlankKeys_Throw()
        {
            using TempDirectory directory = new TempDirectory();
            SyntheticMapFile alpha = MapTestSupport.WriteMap(
                directory, "alpha", "alpha.bsmap", MapFixtureBuilder.CreateValid());
            MapTestSupport.WriteManifest(directory, new[] { alpha });
            MapRegistry registry = new MapRegistry(directory.Path);

            Assert.Throws<KeyNotFoundException>(() => registry.Get("missing"));
            Assert.Throws<KeyNotFoundException>(() => registry.GetById("missing"));
            Assert.Throws<KeyNotFoundException>(() => registry.GetGeometry("missing"));
            Assert.Throws<ArgumentException>(() => registry.Get(null));
            Assert.Throws<ArgumentException>(() => registry.Get(" "));
            Assert.Throws<ArgumentException>(() => registry.GetById(null));
            Assert.Throws<ArgumentException>(() => registry.GetById(""));
            Assert.Throws<ArgumentException>(() => registry.GetGeometry(null));
            Assert.Throws<ArgumentException>(() => registry.GetGeometry("  "));
            Assert.Throws<ArgumentException>(() => new MapRegistry(null));
            Assert.Throws<ArgumentException>(() => new MapRegistry("   "));
        }

        [Fact]
        public void Registry_InvalidManifestEntries_AreRejected()
        {
            using TempDirectory directory = new TempDirectory();
            MapTestSupport.ExpectFormatError(
                () => new MapRegistry(directory.Combine("empty")), "не удалось прочитать manifest.json");

            SyntheticMapFile alpha = MapTestSupport.WriteMap(
                directory, "alpha", "alpha.bsmap", MapFixtureBuilder.CreateValid());
            string baseJson = MapTestSupport.WriteManifest(directory, new[] { alpha });

            ExpectRegistryError(directory, baseJson, root => root["maps"][0]["file"] = "../evil.bsmap",
                "недопустимый путь файла карты");
            ExpectRegistryError(directory, baseJson, root => root["maps"][0]["file"] = "/etc/passwd",
                "недопустимый путь файла карты");
            ExpectRegistryError(directory, baseJson, root => root["maps"][0]["file"] = "absent.bsmap",
                "отсутствует");
        }

        [Fact]
        public void Registry_IdCollidingWithSceneNameOfAnotherMap_IsRejected()
        {
            using TempDirectory directory = new TempDirectory();
            MapFixtureBuilder firstBuilder = MapFixtureBuilder.CreateValid();
            firstBuilder.SceneName = "FirstScene";
            SyntheticMapFile first = MapTestSupport.WriteMap(directory, "cross", "cross.bsmap", firstBuilder);
            MapFixtureBuilder secondBuilder = MapFixtureBuilder.CreateValid();
            secondBuilder.SceneName = "cross";
            SyntheticMapFile second = MapTestSupport.WriteMap(directory, "two", "two.bsmap", secondBuilder);
            MapTestSupport.WriteManifest(directory, new[] { first, second });

            MapTestSupport.ExpectFormatError(
                () => new MapRegistry(directory.Path), "совпадает с именем сцены другой карты");
        }

        [Fact]
        public void FindMapsDirectory_LocatesRepoMapsOrThrows()
        {
            using TempDirectory directory = new TempDirectory();
            string maps = directory.Combine("server/maps");
            Directory.CreateDirectory(maps);
            File.WriteAllText(Path.Combine(maps, "manifest.json"), "{}");
            string nested = directory.Combine("a/b");
            Directory.CreateDirectory(nested);

            string found = MapRegistry.FindMapsDirectory(nested);

            Assert.Equal(Path.GetFullPath(maps), Path.GetFullPath(found));
            Assert.Throws<DirectoryNotFoundException>(
                () => MapRegistry.FindMapsDirectory(Path.GetPathRoot(directory.Path)));
        }

        private static void ExpectRegistryError(
            TempDirectory directory, string baseJson, Action<JsonNode> mutate, string fragment)
        {
            JsonNode root = JsonNode.Parse(baseJson);
            mutate(root);
            directory.WriteText("manifest.json", root.ToJsonString());
            MapTestSupport.ExpectFormatError(() => new MapRegistry(directory.Path), fragment);
        }
    }
}
