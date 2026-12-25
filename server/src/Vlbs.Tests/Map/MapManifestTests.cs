using System;
using System.IO;
using System.Text.Json.Nodes;
using Vlbs.Server.Map;
using Xunit;

namespace Vlbs.Tests
{
    public class MapManifestTests
    {
        [Fact]
        public void LoadFromDirectory_ValidManifest_ExposesEntriesTotalsAndLookups()
        {
            using TempDirectory directory = new TempDirectory();
            MapFixtureBuilder builder = MapFixtureBuilder.CreateValid();
            SyntheticMapFile map = MapTestSupport.WriteMap(directory, "alpha", "alpha.bsmap", builder);
            MapTestSupport.WriteManifest(directory, new[] { map });

            MapManifest manifest = MapManifestLoader.LoadFromDirectory(directory.Path);

            Assert.Equal(1, manifest.FormatVersion);
            Assert.Equal("6.1.4", manifest.GameVersion);
            Assert.Equal("BSMAP001", manifest.BsmapMagic);
            Assert.Equal(1, manifest.MapCount);
            Assert.Single(manifest.Maps);
            MapManifestEntry entry = manifest.Maps[0];
            Assert.Equal("alpha", entry.Id);
            Assert.Equal("TestScene", entry.Name);
            Assert.Equal(builder.ScenePath, entry.Scene);
            Assert.Equal("alpha.bsmap", entry.File);
            Assert.Equal(map.Bytes.Length, entry.SizeBytes);
            Assert.Equal(MapTestSupport.Hex(map.Document.SceneSha256), entry.SceneSha256);
            Assert.Equal(MapTestSupport.Hex(map.Document.PayloadSha256), entry.PayloadSha256);
            Assert.Matches("^[0-9a-f]{64}$", entry.FileSha256);
            Assert.Equal(new[] { 2 }, entry.Modes);
            Assert.NotNull(entry.Counts);
            Assert.Equal(9, entry.Counts.GameObjects);
            Assert.Equal(0, entry.Counts.ModeObjectsByKind["177"]);
            Assert.Equal(0, entry.Counts.ModeObjectsByKind["233"]);
            Assert.Equal(0, entry.Counts.ModeObjectsByKind["056"]);
            Assert.Equal(0, entry.Counts.ModeObjectsByKind["355"]);
            Assert.NotNull(manifest.Totals);
            Assert.Equal(9, manifest.Totals.GameObjects);
            Assert.Equal(1, manifest.Totals.SpawnManagers);
            Assert.Equal(4, manifest.Totals.SpawnPoints);
            Assert.Same(entry, manifest.FindById("alpha"));
            Assert.Same(entry, manifest.FindByName("TestScene"));
            Assert.Null(manifest.FindById("missing"));
            Assert.Null(manifest.FindByName("MissingScene"));
        }

        [Fact]
        public void LoadFromDirectory_MissingBrokenOrEmptyFile_IsRejected()
        {
            using TempDirectory directory = new TempDirectory();
            Assert.Throws<ArgumentException>(() => MapManifestLoader.LoadFromDirectory(null));
            Assert.Throws<ArgumentException>(() => MapManifestLoader.LoadFromDirectory("   "));
            MapTestSupport.ExpectFormatError(
                () => MapManifestLoader.LoadFromDirectory(directory.Combine("absent")),
                "не удалось прочитать manifest.json");

            directory.WriteText("manifest.json", "{oops");
            MapTestSupport.ExpectFormatError(
                () => MapManifestLoader.LoadFromDirectory(directory.Path), "битый JSON manifest.json");

            directory.WriteText("manifest.json", "null");
            MapTestSupport.ExpectFormatError(
                () => MapManifestLoader.LoadFromDirectory(directory.Path), "manifest.json пуст");
        }

        [Fact]
        public void Load_SchemaViolations_AreRejected()
        {
            using TempDirectory directory = new TempDirectory();
            SyntheticMapFile map = MapTestSupport.WriteMap(directory, "alpha", "alpha.bsmap", MapFixtureBuilder.CreateValid());
            string baseJson = MapTestSupport.WriteManifest(directory, new[] { map });

            ExpectSchemaError(directory, baseJson, root => root["formatVersion"] = 2,
                "неподдерживаемая версия manifest.json: 2");
            ExpectSchemaError(directory, baseJson, root => root["gameVersion"] = "5.0.0",
                "manifest.json для другой версии игры: 5.0.0");
            ExpectSchemaError(directory, baseJson, root => root["bsmapMagic"] = "BSMAP000",
                "manifest.json для другого формата: BSMAP000");
            ExpectSchemaError(directory, baseJson, root =>
            {
                root["maps"] = new JsonArray();
                root["mapCount"] = 0;
            }, "manifest.json не содержит списка карт");
            ExpectSchemaError(directory, baseJson, root => root["mapCount"] = 2,
                "mapCount=2 не совпадает с числом записей 1");
            ExpectSchemaError(directory, baseJson, root =>
            {
                JsonNode clone = root["maps"][0].DeepClone();
                clone["name"] = "OtherScene";
                root["maps"].AsArray().Add(clone);
                root["mapCount"] = 2;
            }, "дубликат карты в manifest.json: alpha");
            ExpectSchemaError(directory, baseJson, root => root["maps"][0]["id"] = "",
                "неполная запись карты #0");
            ExpectSchemaError(directory, baseJson, root => root["maps"][0].AsObject().Remove("counts"),
                "у карты alpha нет counts");
            ExpectSchemaError(directory, baseJson, root => root["maps"][0]["fileSha256"] = "   ",
                "у карты alpha не хватает sha256");
            ExpectSchemaError(directory, baseJson, root => root.AsObject().Remove("totals"),
                "в manifest.json нет totals");
        }

        [Fact]
        public void Load_ManifestCountsMismatch_IsRejectedWithFieldDetails()
        {
            using TempDirectory directory = new TempDirectory();
            SyntheticMapFile map = MapTestSupport.WriteMap(directory, "alpha", "alpha.bsmap", MapFixtureBuilder.CreateValid());
            string baseJson = MapTestSupport.WriteManifest(directory, new[] { map });

            WriteMutatedManifest(directory, baseJson, root => root["maps"][0]["counts"]["gameObjects"] = 999);
            MapManifest manifest = MapManifestLoader.LoadFromDirectory(directory.Path);
            MapTestSupport.ExpectFormatError(
                () => MapLoader.Load(directory.Combine("alpha.bsmap"), manifest.Maps[0]),
                "gameObjects: в манифесте 999, в файле 9", 0);

            WriteMutatedManifest(directory, baseJson,
                root => root["maps"][0]["counts"]["modeObjectsByKind"]["177"] = 5);
            manifest = MapManifestLoader.LoadFromDirectory(directory.Path);
            MapTestSupport.ExpectFormatError(
                () => MapLoader.Load(directory.Combine("alpha.bsmap"), manifest.Maps[0]),
                "modeObjectsByKind[177]: в манифесте 5, в файле 0", 0);
        }

        private static void ExpectSchemaError(
            TempDirectory directory, string baseJson, Action<JsonNode> mutate, string fragment)
        {
            WriteMutatedManifest(directory, baseJson, mutate);
            MapTestSupport.ExpectFormatError(
                () => MapManifestLoader.LoadFromDirectory(directory.Path), fragment);
        }

        private static void WriteMutatedManifest(TempDirectory directory, string baseJson, Action<JsonNode> mutate)
        {
            JsonNode root = JsonNode.Parse(baseJson);
            mutate(root);
            directory.WriteText("manifest.json", root.ToJsonString());
        }
    }
}
