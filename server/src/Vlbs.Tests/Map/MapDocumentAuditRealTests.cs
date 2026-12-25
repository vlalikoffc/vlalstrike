using System;
using System.Collections.Generic;
using Vlbs.Server.Map;
using Xunit;

namespace Vlbs.Tests
{
    public class MapDocumentAuditRealTests
    {
        private static readonly HashSet<string> KnownDocumentAnomalies = new HashSet<string>(StringComparer.Ordinal)
        {
            "SpawnManagerMissingPoint",
            "SpawnManagerNoRandom",
            "SpawnPointReused",
            "SpawnPointUnreferenced",
            "SpawnRoleMismatch",
            "SpawnNonFinite",
            "SpawnZeroPosition",
            "SpawnBlueRedCoincide",
            "MeshMissing",
            "MeshMissingFlagMismatch",
            "ModeObjectMaskUnexpected",
            "ModeObjectModeNotInMapModes",
            "ModeObjectMissingForMode"
        };

        [Fact]
        public void Loader_RealKnownMaps_ExposeDocumentedAnomalies()
        {
            MapManifest manifest = MapRealSupport.LoadManifest();
            AssertFactoryBombAnomaly(manifest, "Factory");
            AssertFactoryBombAnomaly(manifest, "Dust 2x2");
            AssertOfficeMurderAnomaly(manifest);
            Assert3000OnlyAnomaly(manifest);
            Assert50TrapsMissingMeshes(manifest);
            AssertZeroTeamSpawns(manifest, "MainTutorial");
            AssertZeroTeamSpawns(manifest, "Shooting Range");
            AssertCoincidingTeamSpawns(manifest, "Battleforce");
            AssertCoincidingTeamSpawns(manifest, "Escape");
        }

        [Fact]
        public void Loader_RealAllMaps_AnomaliesMatchMeshesAndModeObjects()
        {
            MapManifest manifest = MapRealSupport.LoadManifest();
            int totalModeObjects = 0;
            int totalMissingMeshes = 0;
            for (int i = 0; i < manifest.Maps.Count; i++)
            {
                MapDocument document = MapRealSupport.LoadMap(manifest, manifest.Maps[i]);
                AssertDocumentAnomalyCodesAreKnown(document);
                AssertMissingMeshesMatchValidator(document, ref totalMissingMeshes);
                AssertModeObjectAnomaliesMatchValidator(document, ref totalModeObjects);
            }
            Assert.Equal(MapRealSupport.BaselineModeObjects, totalModeObjects);
            Assert.Equal(MapRealSupport.BaselineMeshMissing, totalMissingMeshes);
        }

        private static void AssertFactoryBombAnomaly(MapManifest manifest, string sceneName)
        {
            MapDocument document = LoadNamed(manifest, sceneName);
            Assert.DoesNotContain(16, document.Meta.Modes);
            Assert.DoesNotContain(19, document.Meta.Modes);
            Assert.True(CountKind(document, 233) > 0);
            Assert.True(document.HasAnomaly("ModeObjectModeNotInMapModes"));
        }

        private static void AssertOfficeMurderAnomaly(MapManifest manifest)
        {
            MapDocument document = LoadNamed(manifest, "Office");
            Assert.Contains(21, document.Meta.Modes);
            for (int i = 0; i < document.ModeObjects.Length; i++)
            {
                if (document.ModeObjects[i].Kind == 355)
                {
                    Assert.False(document.ModeObjects[i].RequiresMode(21));
                }
            }
            Assert.True(document.HasAnomaly("ModeObjectMissingForMode"));
        }

        private static void Assert3000OnlyAnomaly(MapManifest manifest)
        {
            MapDocument document = LoadNamed(manifest, "3000");
            Assert.Contains(2, document.Meta.Modes);
            Assert.DoesNotContain(12, document.Meta.Modes);
            MapModeObject only = null;
            for (int i = 0; i < document.ModeObjects.Length; i++)
            {
                if (document.ModeObjects[i].Kind == 177)
                {
                    only = document.ModeObjects[i];
                }
            }
            Assert.NotNull(only);
            Assert.Equal(1u << 12, only.RequiredModeMask);
            Assert.True(document.HasAnomaly("ModeObjectModeNotInMapModes"));
        }

        private static void Assert50TrapsMissingMeshes(MapManifest manifest)
        {
            MapDocument document = LoadNamed(manifest, "50Traps");
            int missing = 0;
            for (int i = 0; i < document.MeshColliders.Length; i++)
            {
                MapMeshCollider collider = document.MeshColliders[i];
                if (collider.MeshIndex == 0)
                {
                    missing++;
                    Assert.True(collider.MissingMesh);
                }
            }
            Assert.Equal(2, missing);
            Assert.Equal(2, document.Statistics.MeshMissing);
            Assert.True(document.HasAnomaly("MeshMissing"));
            Assert.False(document.HasAnomaly("MeshMissingFlagMismatch"));
        }

        private static void AssertZeroTeamSpawns(MapManifest manifest, string sceneName)
        {
            MapDocument document = LoadNamed(manifest, sceneName);
            MapSpawnPoint blue = TeamSpawn(document, true);
            MapSpawnPoint red = TeamSpawn(document, false);
            Assert.True(blue.WorldPosition.IsZero);
            Assert.True(red.WorldPosition.IsZero);
            Assert.True((blue.Problems & MapSpawnProblem.ZeroPosition) != 0);
            Assert.True((red.Problems & MapSpawnProblem.ZeroPosition) != 0);
            Assert.True((blue.Problems & MapSpawnProblem.CoincidesWithOppositeTeam) != 0);
            Assert.True((red.Problems & MapSpawnProblem.CoincidesWithOppositeTeam) != 0);
            Assert.True(CountAnomalies(document, "SpawnZeroPosition") >= 2);
            Assert.True(document.HasAnomaly("SpawnBlueRedCoincide"));
        }

        private static void AssertCoincidingTeamSpawns(MapManifest manifest, string sceneName)
        {
            MapDocument document = LoadNamed(manifest, sceneName);
            MapSpawnPoint blue = TeamSpawn(document, true);
            MapSpawnPoint red = TeamSpawn(document, false);
            Assert.False(blue.WorldPosition.IsZero);
            Assert.False(red.WorldPosition.IsZero);
            Assert.True(blue.WorldPosition.DistanceTo(red.WorldPosition) <= 0.01f);
            Assert.False((blue.Problems & MapSpawnProblem.ZeroPosition) != 0);
            Assert.False((red.Problems & MapSpawnProblem.ZeroPosition) != 0);
            Assert.True((blue.Problems & MapSpawnProblem.CoincidesWithOppositeTeam) != 0);
            Assert.True((red.Problems & MapSpawnProblem.CoincidesWithOppositeTeam) != 0);
            Assert.True(document.HasAnomaly("SpawnBlueRedCoincide"));
        }

        private static MapDocument LoadNamed(MapManifest manifest, string sceneName)
        {
            MapManifestEntry entry = MapRealSupport.RequireMap(manifest, sceneName);
            return MapRealSupport.LoadMap(manifest, entry);
        }

        private static MapSpawnPoint TeamSpawn(MapDocument document, bool blue)
        {
            MapSpawnManager manager = Assert.Single(document.SpawnManagers);
            MapSpawnPoint point = document.FindSpawnPoint(blue ? manager.BluePointId : manager.RedPointId);
            Assert.NotNull(point);
            return point;
        }

        private static void AssertDocumentAnomalyCodesAreKnown(MapDocument document)
        {
            for (int i = 0; i < document.Anomalies.Count; i++)
            {
                Assert.True(KnownDocumentAnomalies.Contains(document.Anomalies[i].Code),
                    "Неизвестный код аномалии " + document.Anomalies[i].Code + " в " + document.SceneName);
                Assert.False(string.IsNullOrWhiteSpace(document.Anomalies[i].Message));
            }
        }

        private static void AssertMissingMeshesMatchValidator(MapDocument document, ref int totalMissingMeshes)
        {
            int missingCount = 0;
            int mismatchCount = 0;
            for (int i = 0; i < document.MeshColliders.Length; i++)
            {
                MapMeshCollider collider = document.MeshColliders[i];
                bool flagMissing = (collider.Flags & MapMeshColliderFlags.MissingMesh) != 0;
                bool indexMissing = collider.MeshIndex == 0;
                if (flagMissing || indexMissing)
                {
                    missingCount++;
                }
                if (flagMissing != indexMissing)
                {
                    mismatchCount++;
                }
            }
            Assert.Equal(missingCount, document.Statistics.MeshMissing);
            Assert.Equal(missingCount > 0, document.HasAnomaly("MeshMissing"));
            Assert.Equal(mismatchCount, CountAnomalies(document, "MeshMissingFlagMismatch"));
            totalMissingMeshes += missingCount;
        }

        private static void AssertModeObjectAnomaliesMatchValidator(MapDocument document, ref int totalModeObjects)
        {
            int[] modes = document.Meta.Modes ?? Array.Empty<int>();
            uint mapMask = 0;
            for (int i = 0; i < modes.Length; i++)
            {
                if (modes[i] >= 0 && modes[i] < 32)
                {
                    mapMask |= 1u << modes[i];
                }
            }
            int unexpectedMasks = 0;
            int notInMapModes = 0;
            for (int i = 0; i < document.ModeObjects.Length; i++)
            {
                MapModeObject item = document.ModeObjects[i];
                Assert.True(item.Kind == 177 || item.Kind == 233 || item.Kind == 56 || item.Kind == 355);
                Assert.True(item.RequiredModeMask != 0);
                if (!IsExpectedModeMask(item.Kind, item.RequiredModeMask))
                {
                    unexpectedMasks++;
                }
                if (modes.Length > 0 && (item.RequiredModeMask & mapMask) == 0)
                {
                    notInMapModes++;
                }
            }
            Assert.Equal(unexpectedMasks, CountAnomalies(document, "ModeObjectMaskUnexpected"));
            Assert.Equal(notInMapModes, CountAnomalies(document, "ModeObjectModeNotInMapModes"));

            int missingForMode = 0;
            bool[] seen = new bool[32];
            for (int i = 0; i < modes.Length; i++)
            {
                int mode = modes[i];
                if (mode < 0 || mode >= 32 || seen[mode])
                {
                    continue;
                }
                seen[mode] = true;
                if (MapRealSupport.RequiredWrapperForMode(mode) == null)
                {
                    continue;
                }
                bool found = false;
                for (int m = 0; m < document.ModeObjects.Length; m++)
                {
                    if (document.ModeObjects[m].RequiresMode(mode))
                    {
                        found = true;
                        break;
                    }
                }
                if (!found)
                {
                    missingForMode++;
                }
            }
            Assert.Equal(missingForMode, CountAnomalies(document, "ModeObjectMissingForMode"));
            totalModeObjects += document.ModeObjects.Length;
        }

        private static bool IsExpectedModeMask(int kind, uint mask)
        {
            if (kind == 177)
            {
                return mask == (1u << 7) || mask == (1u << 12);
            }
            if (kind == 233)
            {
                return mask == ((1u << 16) | (1u << 19));
            }
            if (kind == 56)
            {
                return mask == (1u << 22);
            }
            if (kind == 355)
            {
                return mask == (1u << 21);
            }
            return false;
        }

        private static int CountKind(MapDocument document, int kind)
        {
            int count = 0;
            for (int i = 0; i < document.ModeObjects.Length; i++)
            {
                if (document.ModeObjects[i].Kind == kind)
                {
                    count++;
                }
            }
            return count;
        }

        private static int CountAnomalies(MapDocument document, string code)
        {
            int count = 0;
            for (int i = 0; i < document.Anomalies.Count; i++)
            {
                if (document.Anomalies[i].Code == code)
                {
                    count++;
                }
            }
            return count;
        }
    }
}
