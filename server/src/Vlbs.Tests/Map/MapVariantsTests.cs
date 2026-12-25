using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vlbs.Server.Map;
using Xunit;

namespace Vlbs.Tests
{
    public class MapVariantsTests
    {
        [Fact]
        public void LoadFromDirectory_ValidVariants_DecodesModesMapsAndAnomalies()
        {
            using TempDirectory directory = new TempDirectory();
            directory.WriteText("map-variants.json", BuildValidJson());

            MapVariantsManifest variants = MapVariantsLoader.LoadFromDirectory(directory.Path);

            Assert.Equal(1, variants.FormatVersion);
            Assert.Equal("6.1.4", variants.GameVersion);
            Assert.Equal("SceneManager", variants.ModeSource);
            Assert.Equal(2, variants.Modes.Count);
            MapVariantMode knife = variants.FindMode(2);
            Assert.NotNull(knife);
            Assert.Equal("Knife", knife.Name);
            Assert.Equal(new[] { "alpha" }, knife.Maps);
            Assert.Equal(new[] { "AlphaScene" }, knife.Scenes);
            Assert.Empty(knife.MissingScenes);
            Assert.False(knife.Unused);
            Assert.Equal("", knife.Reason);
            Assert.Empty(knife.RequiredModeObjects);
            Assert.Equal(1, knife.Audit.GetProperty("covered").GetInt32());
            MapVariantMode buildBattle = variants.FindMode(17);
            Assert.NotNull(buildBattle);
            Assert.True(buildBattle.Unused);
            Assert.Equal("нет сцен", buildBattle.Reason);
            Assert.Null(variants.FindMode(99));

            Assert.Single(variants.UnusedModes);
            Assert.Equal(17, variants.UnusedModes[0].GameMode);
            Assert.Equal("BuildBattle", variants.UnusedModes[0].Name);
            Assert.Equal("нет сцен", variants.UnusedModes[0].Reason);
            Assert.Single(variants.MissingScenes);
            Assert.Equal("Build Battle", variants.MissingScenes[0].Scene);
            Assert.Equal(new[] { 17 }, variants.MissingScenes[0].Modes);
            Assert.True(variants.MissingScenes[0].Unused);

            Assert.Single(variants.MapVariants);
            MapVariantMapEntry map = variants.FindMap("alpha");
            Assert.Same(map, variants.FindMap("AlphaScene"));
            Assert.Null(variants.FindMap("missing"));
            Assert.Equal("AlphaScene", map.Name);
            Assert.Equal("Assets/Levels/Maps/AlphaScene.unity", map.Scene);
            Assert.Equal(new[] { 2 }, map.Modes);
            Assert.True(map.HasSpawns);
            Assert.Equal(1, map.Spawns.GetProperty("blue").GetInt32());
            Assert.Equal(1, map.Audit.GetProperty("covered").GetInt32());
            Assert.Empty(map.ModeControllers);
            Assert.Empty(map.ModeObjects);
            Assert.Empty(map.MissingRefs);
            Assert.Empty(map.Warnings);
            Assert.Empty(map.Flags);

            Assert.Single(variants.Anomalies);
            Assert.Equal("alpha", variants.Anomalies[0].Map);
            Assert.Equal("SomeCode", variants.Anomalies[0].Code);
            Assert.Equal("detail", variants.Anomalies[0].Detail);
            Assert.True(variants.HasAnomaly("alpha", "SomeCode"));
            Assert.False(variants.HasAnomaly("alpha", "OtherCode"));
            Assert.False(variants.HasAnomaly("beta", "SomeCode"));
        }

        [Fact]
        public void LoadFromDirectory_MissingBrokenOrEmptyFile_IsRejected()
        {
            using TempDirectory directory = new TempDirectory();
            Assert.Throws<ArgumentException>(() => MapVariantsLoader.LoadFromDirectory(null));
            Assert.Throws<ArgumentException>(() => MapVariantsLoader.LoadFromDirectory("  "));
            MapTestSupport.ExpectFormatError(
                () => MapVariantsLoader.LoadFromDirectory(directory.Combine("absent")),
                "не удалось прочитать map-variants.json");

            directory.WriteText("map-variants.json", "{oops");
            MapTestSupport.ExpectFormatError(
                () => MapVariantsLoader.LoadFromDirectory(directory.Path), "битый JSON map-variants.json");

            directory.WriteText("map-variants.json", "null");
            MapTestSupport.ExpectFormatError(
                () => MapVariantsLoader.LoadFromDirectory(directory.Path), "map-variants.json пуст");
        }

        [Fact]
        public void Load_SchemaViolations_AreRejected()
        {
            using TempDirectory directory = new TempDirectory();
            string baseJson = BuildValidJson();

            ExpectSchemaError(directory, baseJson, root => root["formatVersion"] = 2,
                "неподдерживаемая версия map-variants.json: 2");
            ExpectSchemaError(directory, baseJson, root => root["gameVersion"] = "5.0.0",
                "map-variants.json для другой версии игры: 5.0.0");
            ExpectSchemaError(directory, baseJson, root => root["modes"] = new JsonArray(),
                "map-variants.json не содержит режимов");
            ExpectSchemaError(directory, baseJson, root => root["modes"][0]["name"] = " ",
                "неполная запись режима #0");
            ExpectSchemaError(directory, baseJson, root => root["mapVariants"] = null,
                "в map-variants.json не хватает обязательных массивов");
            ExpectSchemaError(directory, baseJson, root => root["anomalies"] = null,
                "в map-variants.json не хватает обязательных массивов");
            ExpectSchemaError(directory, baseJson, root => root["unusedModes"] = null,
                "в map-variants.json не хватает обязательных массивов");
            ExpectSchemaError(directory, baseJson, root => root["missingScenes"] = null,
                "в map-variants.json не хватает обязательных массивов");
            ExpectSchemaError(directory, baseJson, root => root["mapVariants"][0]["id"] = "",
                "неполная запись карты #0");
            ExpectSchemaError(directory, baseJson, root => root["anomalies"][0]["code"] = "",
                "неполная аномалия #0");
        }

        private static string BuildValidJson()
        {
            var variants = new
            {
                formatVersion = 1,
                gameVersion = "6.1.4",
                modeSource = "SceneManager",
                modes = new object[]
                {
                    new
                    {
                        gameMode = 2,
                        name = "Knife",
                        maps = new[] { "alpha" },
                        scenes = new[] { "AlphaScene" },
                        missingScenes = Array.Empty<string>(),
                        unused = false,
                        reason = "",
                        requiredModeObjects = Array.Empty<string>(),
                        audit = new { covered = 1 }
                    },
                    new
                    {
                        gameMode = 17,
                        name = "BuildBattle",
                        maps = Array.Empty<string>(),
                        scenes = Array.Empty<string>(),
                        missingScenes = Array.Empty<string>(),
                        unused = true,
                        reason = "нет сцен",
                        requiredModeObjects = Array.Empty<string>(),
                        audit = new { covered = 0 }
                    }
                },
                unusedModes = new[] { new { gameMode = 17, name = "BuildBattle", reason = "нет сцен" } },
                missingScenes = new[] { new { scene = "Build Battle", modes = new[] { 17 }, unused = true } },
                mapVariants = new[]
                {
                    new
                    {
                        id = "alpha",
                        name = "AlphaScene",
                        scene = "Assets/Levels/Maps/AlphaScene.unity",
                        modes = new[] { 2 },
                        modeControllers = Array.Empty<string>(),
                        modeObjects = Array.Empty<object>(),
                        hasSpawns = true,
                        spawns = new { blue = 1, red = 2 },
                        audit = new { covered = 1 },
                        missingRefs = Array.Empty<string>(),
                        warnings = Array.Empty<string>(),
                        flags = Array.Empty<string>()
                    }
                },
                anomalies = new[] { new { map = "alpha", code = "SomeCode", detail = "detail" } }
            };
            return JsonSerializer.Serialize(variants);
        }

        private static void ExpectSchemaError(
            TempDirectory directory, string baseJson, Action<JsonNode> mutate, string fragment)
        {
            JsonNode root = JsonNode.Parse(baseJson);
            mutate(root);
            directory.WriteText("map-variants.json", root.ToJsonString());
            MapTestSupport.ExpectFormatError(
                () => MapVariantsLoader.LoadFromDirectory(directory.Path), fragment);
        }
    }
}
