using System;
using System.Collections.Generic;
using System.Text.Json;
using Vlbs.Server.Map;
using Xunit;

namespace Vlbs.Tests
{
    public class MapVariantsAuditRealTests
    {
        [Fact]
        public void Variants_RealModes_MatchSceneManagerAndRequiredWrappers()
        {
            MapManifest manifest = MapRealSupport.LoadManifest();
            MapVariantsManifest variants = MapRealSupport.LoadVariants();
            Assert.Equal(22, variants.Modes.Count);
            AssertRealUnusedModes(variants);
            AssertRealMissingScenes(variants);
            AssertOfficeMissingMurderWrapper(manifest, variants);

            int unusedCount = 0;
            for (int i = 0; i < variants.Modes.Count; i++)
            {
                MapVariantMode mode = variants.Modes[i];
                AssertModeAuditMatchesRequirements(variants, mode);
                if (mode.Unused)
                {
                    unusedCount++;
                    Assert.Empty(mode.Maps);
                    Assert.False(string.IsNullOrWhiteSpace(mode.Reason));
                }
                else
                {
                    Assert.NotEmpty(mode.Maps);
                    Assert.Null(mode.Reason);
                }
            }
            Assert.Equal(variants.UnusedModes.Count, unusedCount);
        }

        [Fact]
        public void Variants_RealAnomalies_AndMapFlagsAreConsistent()
        {
            MapManifest manifest = MapRealSupport.LoadManifest();
            MapVariantsManifest variants = MapRealSupport.LoadVariants();
            Dictionary<string, SortedSet<string>> codesByMap = CollectVariantAnomalyCodes(manifest, variants);

            for (int i = 0; i < variants.MapVariants.Count; i++)
            {
                MapVariantMapEntry map = variants.MapVariants[i];
                SortedSet<string> expectedCodes = codesByMap.ContainsKey(map.Id)
                    ? codesByMap[map.Id]
                    : new SortedSet<string>(StringComparer.Ordinal);
                Assert.Equal(expectedCodes.Count, map.Flags.Length);
                Assert.Equal(expectedCodes.Count, map.Warnings.Length);
                for (int f = 0; f < map.Flags.Length; f++)
                {
                    Assert.Contains(map.Flags[f], expectedCodes);
                    Assert.StartsWith(map.Flags[f] + ": ", map.Warnings[f]);
                }
                AssertMapAuditMatchesMap(map, expectedCodes);
            }

            AssertKnownVariantAnomaly(variants, manifest, "Factory", "ModeObjectModeNotInMapModes");
            AssertKnownVariantAnomaly(variants, manifest, "Dust 2x2", "ModeObjectModeNotInMapModes");
            AssertKnownVariantAnomaly(variants, manifest, "Office", "ModeObjectMissingForMode");
            AssertKnownVariantAnomaly(variants, manifest, "3000", "ModeObjectModeNotInMapModes");
            AssertKnownVariantAnomaly(variants, manifest, "50Traps", "MeshMissing");
            AssertNoVariantAnomaly(variants, manifest, "50Traps", "MeshMissingFlagMismatch");
            AssertKnownVariantAnomaly(variants, manifest, "MainTutorial", "SpawnZeroPosition");
            AssertKnownVariantAnomaly(variants, manifest, "MainTutorial", "SpawnBlueRedCoincide");
            AssertKnownVariantAnomaly(variants, manifest, "Shooting Range", "SpawnZeroPosition");
            AssertKnownVariantAnomaly(variants, manifest, "Shooting Range", "SpawnBlueRedCoincide");
            AssertKnownVariantAnomaly(variants, manifest, "Battleforce", "SpawnBlueRedCoincide");
            AssertKnownVariantAnomaly(variants, manifest, "Escape", "SpawnBlueRedCoincide");
        }

        private static void AssertRealUnusedModes(MapVariantsManifest variants)
        {
            List<MapVariantMode> unused = new List<MapVariantMode>();
            for (int i = 0; i < variants.Modes.Count; i++)
            {
                if (variants.Modes[i].Unused)
                {
                    unused.Add(variants.Modes[i]);
                }
            }
            Assert.Single(unused);
            Assert.Equal(17, unused[0].GameMode);
            Assert.Equal("BuildBattle", unused[0].Name);
            Assert.Single(variants.UnusedModes);
            Assert.Equal(17, variants.UnusedModes[0].GameMode);
            Assert.Equal("BuildBattle", variants.UnusedModes[0].Name);
            Assert.False(string.IsNullOrWhiteSpace(variants.UnusedModes[0].Reason));
        }

        private static void AssertRealMissingScenes(MapVariantsManifest variants)
        {
            Assert.Equal(3, variants.MissingScenes.Count);
            Dictionary<string, int[]> expected = new Dictionary<string, int[]>(StringComparer.Ordinal)
            {
                { "Build Battle", new[] { 17 } },
                { "Creative", new[] { 20 } },
                { "Dropper", new[] { 20 } }
            };
            for (int i = 0; i < variants.MissingScenes.Count; i++)
            {
                MapMissingScene missing = variants.MissingScenes[i];
                Assert.True(missing.Unused);
                Assert.True(expected.ContainsKey(missing.Scene), "Лишняя missingScene " + missing.Scene);
                Assert.Equal(expected[missing.Scene], missing.Modes);
                expected.Remove(missing.Scene);
            }
            Assert.Empty(expected);
        }

        private static void AssertOfficeMissingMurderWrapper(MapManifest manifest, MapVariantsManifest variants)
        {
            MapManifestEntry office = MapRealSupport.RequireMap(manifest, "Office");
            MapVariantMode murder = variants.FindMode(21);
            Assert.NotNull(murder);
            HashSet<string> missing = ReadStringSet(murder.Audit, "mapsMissingRequiredWrapper");
            HashSet<string> present = ReadStringSet(murder.Audit, "mapsWithRequiredWrapper");
            Assert.Contains(office.Id, missing);
            Assert.DoesNotContain(office.Id, present);
        }

        private static void AssertModeAuditMatchesRequirements(MapVariantsManifest variants, MapVariantMode mode)
        {
            Assert.Equal(JsonValueKind.Object, mode.Audit.ValueKind);
            string requiredWrapper = MapRealSupport.RequiredWrapperForMode(mode.GameMode);
            HashSet<string> withWrapper = ReadStringSet(mode.Audit, "mapsWithRequiredWrapper");
            HashSet<string> missingWrapper = ReadStringSet(mode.Audit, "mapsMissingRequiredWrapper");
            HashSet<string> withAnomalies = ReadStringSet(mode.Audit, "mapsWithAnomalies");
            HashSet<string> modeMaps = new HashSet<string>(mode.Maps, StringComparer.Ordinal);
            Assert.True(withAnomalies.IsSubsetOf(modeMaps), "mapsWithAnomalies режима " + mode.GameMode);
            if (requiredWrapper == null)
            {
                Assert.Empty(mode.RequiredModeObjects);
                Assert.Empty(withWrapper);
                Assert.Empty(missingWrapper);
                return;
            }
            Assert.Contains(requiredWrapper, mode.RequiredModeObjects);
            HashSet<string> expectedWith = new HashSet<string>(StringComparer.Ordinal);
            HashSet<string> expectedMissing = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < mode.Maps.Length; i++)
            {
                MapVariantMapEntry map = variants.FindMap(mode.Maps[i]);
                Assert.NotNull(map);
                if (MapHasWrapper(map, mode.GameMode, requiredWrapper))
                {
                    expectedWith.Add(map.Id);
                }
                else
                {
                    expectedMissing.Add(map.Id);
                }
            }
            Assert.True(withWrapper.SetEquals(expectedWith), "mapsWithRequiredWrapper режима " + mode.GameMode);
            Assert.True(missingWrapper.SetEquals(expectedMissing),
                "mapsMissingRequiredWrapper режима " + mode.GameMode);
        }

        private static bool MapHasWrapper(MapVariantMapEntry map, int gameMode, string requiredWrapper)
        {
            for (int i = 0; i < map.ModeObjects.Length; i++)
            {
                JsonElement item = map.ModeObjects[i];
                string kindName = "MonoBehaviour" + ReadInt(item, "kind").ToString("000");
                if (kindName != requiredWrapper)
                {
                    continue;
                }
                long mask = ReadLong(item, "requiredModeMask");
                if ((mask & (1L << gameMode)) != 0)
                {
                    return true;
                }
            }
            return false;
        }

        private static Dictionary<string, SortedSet<string>> CollectVariantAnomalyCodes(
            MapManifest manifest, MapVariantsManifest variants)
        {
            HashSet<string> knownIds = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < manifest.Maps.Count; i++)
            {
                knownIds.Add(manifest.Maps[i].Id);
            }
            Dictionary<string, SortedSet<string>> byMap = new Dictionary<string, SortedSet<string>>(StringComparer.Ordinal);
            for (int i = 0; i < variants.Anomalies.Count; i++)
            {
                MapVariantAnomaly anomaly = variants.Anomalies[i];
                Assert.True(knownIds.Contains(anomaly.Map), "Аномалия ссылается на неизвестную карту " + anomaly.Map);
                Assert.False(string.IsNullOrWhiteSpace(anomaly.Code));
                Assert.False(string.IsNullOrWhiteSpace(anomaly.Detail));
                if (!byMap.ContainsKey(anomaly.Map))
                {
                    byMap[anomaly.Map] = new SortedSet<string>(StringComparer.Ordinal);
                }
                Assert.True(byMap[anomaly.Map].Add(anomaly.Code),
                    "Повтор кода аномалии " + anomaly.Code + " у карты " + anomaly.Map);
            }
            return byMap;
        }

        private static void AssertMapAuditMatchesMap(MapVariantMapEntry map, SortedSet<string> expectedCodes)
        {
            Assert.Equal(JsonValueKind.Object, map.Audit.ValueKind);
            HashSet<string> auditCodes = ReadStringSet(map.Audit, "anomalyCodes");
            Assert.True(auditCodes.SetEquals(expectedCodes));
            HashSet<int> mapModes = new HashSet<int>(map.Modes);
            HashSet<int> withWrapper = new HashSet<int>();
            HashSet<int> missingWrapper = new HashSet<int>();
            for (int i = 0; i < map.Modes.Length; i++)
            {
                int mode = map.Modes[i];
                string requiredWrapper = MapRealSupport.RequiredWrapperForMode(mode);
                if (requiredWrapper == null)
                {
                    continue;
                }
                if (MapHasWrapper(map, mode, requiredWrapper))
                {
                    withWrapper.Add(mode);
                }
                else
                {
                    missingWrapper.Add(mode);
                }
            }
            HashSet<int> auditWith = ReadIntSet(map.Audit, "modesWithRequiredWrapper");
            HashSet<int> auditMissing = ReadIntSet(map.Audit, "modesMissingRequiredWrapper");
            Assert.True(auditWith.SetEquals(withWrapper), "modesWithRequiredWrapper карты " + map.Id);
            Assert.True(auditMissing.SetEquals(missingWrapper), "modesMissingRequiredWrapper карты " + map.Id);
            Assert.True(auditWith.IsSubsetOf(mapModes));
            Assert.True(auditMissing.IsSubsetOf(mapModes));
        }

        private static void AssertKnownVariantAnomaly(MapVariantsManifest variants,
            MapManifest manifest, string sceneName, string code)
        {
            MapManifestEntry entry = MapRealSupport.RequireMap(manifest, sceneName);
            Assert.True(variants.HasAnomaly(entry.Id, code),
                "В map-variants.json нет аномалии " + code + " для " + sceneName);
        }

        private static void AssertNoVariantAnomaly(MapVariantsManifest variants,
            MapManifest manifest, string sceneName, string code)
        {
            MapManifestEntry entry = MapRealSupport.RequireMap(manifest, sceneName);
            Assert.False(variants.HasAnomaly(entry.Id, code),
                "Лишняя аномалия " + code + " для " + sceneName);
        }

        private static HashSet<string> ReadStringSet(JsonElement element, string property)
        {
            JsonElement array = RequireArray(element, property);
            HashSet<string> values = new HashSet<string>(StringComparer.Ordinal);
            foreach (JsonElement item in array.EnumerateArray())
            {
                Assert.Equal(JsonValueKind.String, item.ValueKind);
                values.Add(item.GetString());
            }
            return values;
        }

        private static HashSet<int> ReadIntSet(JsonElement element, string property)
        {
            JsonElement array = RequireArray(element, property);
            HashSet<int> values = new HashSet<int>();
            foreach (JsonElement item in array.EnumerateArray())
            {
                Assert.Equal(JsonValueKind.Number, item.ValueKind);
                values.Add(item.GetInt32());
            }
            return values;
        }

        private static JsonElement RequireArray(JsonElement element, string property)
        {
            JsonElement array;
            Assert.True(element.TryGetProperty(property, out array), "Нет поля " + property);
            Assert.Equal(JsonValueKind.Array, array.ValueKind);
            return array;
        }

        private static int ReadInt(JsonElement element, string property)
        {
            JsonElement value;
            Assert.True(element.TryGetProperty(property, out value), "Нет поля " + property);
            Assert.Equal(JsonValueKind.Number, value.ValueKind);
            return value.GetInt32();
        }

        private static long ReadLong(JsonElement element, string property)
        {
            JsonElement value;
            Assert.True(element.TryGetProperty(property, out value), "Нет поля " + property);
            Assert.Equal(JsonValueKind.Number, value.ValueKind);
            return value.GetInt64();
        }
    }
}
