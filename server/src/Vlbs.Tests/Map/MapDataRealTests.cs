using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Vlbs.Server.Map;
using Xunit;

namespace Vlbs.Tests
{
    public class MapDataRealTests
    {
        [Fact]
        public void Manifest_RealFile_MatchesMapsAndBaseline()
        {
            MapManifest manifest = MapRealSupport.LoadManifest();

            Assert.Equal(1, manifest.FormatVersion);
            Assert.Equal("6.1.4", manifest.GameVersion);
            Assert.Equal("BSMAP001", manifest.BsmapMagic);
            Assert.Equal(MapRealSupport.BaselineMaps, manifest.MapCount);
            Assert.Equal(MapRealSupport.BaselineMaps, manifest.Maps.Count);
            MapRealSupport.AssertBaselineCounts(manifest.Totals);

            HashSet<string> ids = new HashSet<string>(StringComparer.Ordinal);
            HashSet<string> names = new HashSet<string>(StringComparer.Ordinal);
            HashSet<string> mapsWithoutModes = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < manifest.Maps.Count; i++)
            {
                MapManifestEntry entry = manifest.Maps[i];
                Assert.False(string.IsNullOrWhiteSpace(entry.Id));
                Assert.False(string.IsNullOrWhiteSpace(entry.Name));
                Assert.Equal(entry.Id.ToLowerInvariant(), entry.Id);
                Assert.Matches("^[a-z0-9][a-z0-9_-]*$", entry.Id);
                Assert.Equal(entry.Id + ".bsmap", entry.File);
                Assert.False(Path.IsPathRooted(entry.File));
                Assert.Equal(entry.File, Path.GetFileName(entry.File));
                Assert.False(string.IsNullOrWhiteSpace(entry.Scene));
                Assert.StartsWith("Assets/", entry.Scene);
                Assert.True(entry.SizeBytes > 0);
                Assert.Matches("^[0-9a-fA-F]{64}$", entry.FileSha256);
                Assert.Matches("^[0-9a-fA-F]{64}$", entry.SceneSha256);
                Assert.Matches("^[0-9a-fA-F]{64}$", entry.PayloadSha256);
                Assert.NotNull(entry.Modes);
                if (entry.Modes.Length == 0)
                {
                    mapsWithoutModes.Add(entry.Name);
                }
                Assert.True(ids.Add(entry.Id), "Повторяется id карты " + entry.Id);
                Assert.True(names.Add(entry.Name), "Повторяется имя сцены " + entry.Name);

                MapCounts counts = entry.Counts;
                Assert.NotNull(counts);
                Assert.True(counts.GameObjects > 0);
                Assert.Equal(1, counts.SpawnManagers);
                Assert.True(counts.SpawnPoints >= 4);
                Assert.NotNull(counts.ModeObjectsByKind);
                Assert.True(counts.ModeObjectsByKind.ContainsKey("177"));
                Assert.True(counts.ModeObjectsByKind.ContainsKey("233"));
                Assert.True(counts.ModeObjectsByKind.ContainsKey("056"));
                Assert.True(counts.ModeObjectsByKind.ContainsKey("355"));
                int sumKinds = counts.ModeObjectsByKind["177"] + counts.ModeObjectsByKind["233"]
                    + counts.ModeObjectsByKind["056"] + counts.ModeObjectsByKind["355"];
                Assert.Equal(counts.ModeObjects, sumKinds);
                Assert.True(counts.BoxColliders == counts.BoxSolid + counts.BoxTrigger);
                Assert.True(counts.MeshColliders == counts.MeshSolid + counts.MeshTrigger);
            }
            Assert.Equal(MapRealSupport.BaselineMaps, ids.Count);
            Assert.Equal(MapRealSupport.BaselineMaps, names.Count);
            Assert.Equal(2, mapsWithoutModes.Count);
            Assert.Contains("MainTutorial", mapsWithoutModes);
            Assert.Contains("Shooting Range", mapsWithoutModes);
        }

        [Fact]
        public void Variants_RealFile_MatchesManifestModesAndMapEntries()
        {
            MapManifest manifest = MapRealSupport.LoadManifest();
            MapVariantsManifest variants = MapRealSupport.LoadVariants();

            Assert.Equal(1, variants.FormatVersion);
            Assert.Equal("6.1.4", variants.GameVersion);
            Assert.False(string.IsNullOrWhiteSpace(variants.ModeSource));
            Assert.NotNull(variants.Modes);
            Assert.Equal(22, variants.Modes.Count);
            Assert.NotNull(variants.UnusedModes);
            Assert.NotNull(variants.MissingScenes);
            Assert.NotNull(variants.MapVariants);
            Assert.NotNull(variants.Anomalies);

            HashSet<string> manifestIds = new HashSet<string>(StringComparer.Ordinal);
            HashSet<string> manifestNames = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < manifest.Maps.Count; i++)
            {
                manifestIds.Add(manifest.Maps[i].Id);
                manifestNames.Add(manifest.Maps[i].Name);
            }
            HashSet<string> mapsWithoutModes = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < manifest.Maps.Count; i++)
            {
                if (manifest.Maps[i].Modes.Length == 0)
                {
                    mapsWithoutModes.Add(manifest.Maps[i].Id);
                }
            }
            HashSet<string> declaredMissingScenes = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < variants.MissingScenes.Count; i++)
            {
                Assert.False(string.IsNullOrWhiteSpace(variants.MissingScenes[i].Scene));
                Assert.NotNull(variants.MissingScenes[i].Modes);
                declaredMissingScenes.Add(variants.MissingScenes[i].Scene);
            }

            HashSet<int> modeIds = new HashSet<int>();
            HashSet<string> modeNames = new HashSet<string>(StringComparer.Ordinal);
            HashSet<string> coveredMaps = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < variants.Modes.Count; i++)
            {
                MapVariantMode mode = variants.Modes[i];
                Assert.True(modeIds.Add(mode.GameMode), "Повторяется gameMode " + mode.GameMode);
                Assert.False(string.IsNullOrWhiteSpace(mode.Name));
                Assert.True(modeNames.Add(mode.Name), "Повторяется имя режима " + mode.Name);
                Assert.NotNull(mode.Maps);
                Assert.NotNull(mode.Scenes);
                Assert.NotNull(mode.MissingScenes);
                Assert.NotNull(mode.RequiredModeObjects);
                for (int m = 0; m < mode.Maps.Length; m++)
                {
                    Assert.True(manifestIds.Contains(mode.Maps[m]), "Неизвестный id карты в режиме: " + mode.Maps[m]);
                    coveredMaps.Add(mode.Maps[m]);
                }
                for (int s = 0; s < mode.Scenes.Length; s++)
                {
                    Assert.True(manifestNames.Contains(mode.Scenes[s]), "Неизвестная сцена в режиме: " + mode.Scenes[s]);
                }
                for (int s = 0; s < mode.MissingScenes.Length; s++)
                {
                    Assert.True(declaredMissingScenes.Contains(mode.MissingScenes[s]),
                        "Режим ссылается на необъявленную missingScene " + mode.MissingScenes[s]);
                }
            }
            int[] expectedModes = { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 14, 15, 16, 17, 18, 19, 20, 21, 22 };
            Assert.Equal(expectedModes.Length, modeIds.Count);
            for (int i = 0; i < expectedModes.Length; i++)
            {
                Assert.Contains(expectedModes[i], modeIds);
            }
            manifestIds.ExceptWith(mapsWithoutModes);
            Assert.Equal(manifestIds.Count, coveredMaps.Count);
            Assert.True(coveredMaps.SetEquals(manifestIds));

            Assert.Equal(manifest.Maps.Count, variants.MapVariants.Count);
            for (int i = 0; i < variants.MapVariants.Count; i++)
            {
                MapVariantMapEntry map = variants.MapVariants[i];
                MapManifestEntry manifestEntry = manifest.FindById(map.Id);
                Assert.NotNull(manifestEntry);
                Assert.Equal(manifestEntry.Name, map.Name);
                Assert.Equal(manifestEntry.Scene, map.Scene);
                Assert.Equal(manifestEntry.Modes, map.Modes);
                Assert.NotNull(map.ModeControllers);
                Assert.NotNull(map.ModeObjects);
                Assert.NotNull(map.MissingRefs);
                Assert.NotNull(map.Warnings);
                Assert.NotNull(map.Flags);
                Assert.True(map.HasSpawns);
                Assert.Equal(JsonValueKind.Object, map.Spawns.ValueKind);
                Assert.Equal(JsonValueKind.Object, map.Audit.ValueKind);
            }
        }
    }
}
