using System;
using Vlbs.Server.Map;
using Xunit;

namespace Vlbs.Tests
{
    public class MapAuditTests
    {
        [Fact]
        public void ValidSpawnPoints_HaveNoAnomaliesOrProblems()
        {
            MapDocument document = MapTestSupport.LoadSynthetic(MapFixtureBuilder.CreateValid());

            Assert.Empty(document.Anomalies);
            for (int i = 0; i < document.SpawnPoints.Length; i++)
            {
                Assert.Equal(MapSpawnProblem.None, document.SpawnPoints[i].Problems);
                Assert.True(document.SpawnPoints[i].IsPositionValid);
                Assert.True(document.SpawnPoints[i].PositionFinite);
            }
            Assert.Equal(MapSpawnPointFlags.ActiveInHierarchy | MapSpawnPointFlags.PositionFinite,
                document.SpawnPoints[0].Flags);
        }

        [Fact]
        public void SpawnPointAtZero_IsReportedAndInvalid()
        {
            MapDocument document = MapTestSupport.LoadConfigured(builder =>
            {
                MapSpawnPoint point = builder.SpawnPoints[2];
                point.WorldPosition = MapVector3.Zero;
                point.Flags = MapFixtureBuilder.FlagsForPosition(MapVector3.Zero);
            });

            MapSpawnPoint zeroPoint = document.SpawnPoints[2];
            Assert.Equal(MapSpawnPointFlags.PositionZero | MapSpawnPointFlags.PositionFinite
                | MapSpawnPointFlags.ActiveInHierarchy, zeroPoint.Flags);
            Assert.Equal(MapSpawnProblem.ZeroPosition, zeroPoint.Problems);
            Assert.False(zeroPoint.IsPositionValid);
            Assert.True(zeroPoint.PositionFinite);
            Assert.True(document.HasAnomaly("SpawnZeroPosition"));
            Assert.DoesNotContain(document.Anomalies, a => a.Code == "SpawnBlueRedCoincide");
        }

        [Fact]
        public void CoincidingBlueAndRedSpawns_AreReportedButStillValidPositions()
        {
            MapDocument document = MapTestSupport.LoadConfigured(builder =>
            {
                MapVector3 same = new MapVector3(5f, 5f, 5f);
                builder.SpawnPoints[0].WorldPosition = same;
                builder.SpawnPoints[0].Flags = MapFixtureBuilder.FlagsForPosition(same);
                builder.SpawnPoints[1].WorldPosition = same;
                builder.SpawnPoints[1].Flags = MapFixtureBuilder.FlagsForPosition(same);
            });

            Assert.Equal(MapSpawnProblem.CoincidesWithOppositeTeam, document.SpawnPoints[0].Problems);
            Assert.Equal(MapSpawnProblem.CoincidesWithOppositeTeam, document.SpawnPoints[1].Problems);
            Assert.True(document.SpawnPoints[0].IsPositionValid);
            Assert.True(document.SpawnPoints[1].IsPositionValid);
            Assert.True(document.HasAnomaly("SpawnBlueRedCoincide"));
            Assert.False(document.HasAnomaly("SpawnZeroPosition"));
        }

        [Fact]
        public void NonFiniteSpawnPoint_IsReportedAndInvalid()
        {
            MapDocument document = MapTestSupport.LoadConfigured(builder =>
            {
                builder.SpawnPoints[0].WorldPosition = new MapVector3(float.NaN, 0f, 0f);
                builder.SpawnPoints[0].Flags = MapSpawnPointFlags.ActiveInHierarchy;
            });

            MapSpawnPoint point = document.SpawnPoints[0];
            Assert.False(point.PositionFinite);
            Assert.False(point.IsPositionValid);
            Assert.Equal(MapSpawnProblem.NonFinite, point.Problems);
            Assert.True(document.HasAnomaly("SpawnNonFinite"));
            Assert.False(document.HasAnomaly("SpawnBlueRedCoincide"));
        }

        [Fact]
        public void SpawnManagerReferenceProblems_AreReported()
        {
            MapDocument unreferenced = MapTestSupport.LoadConfigured(builder =>
            {
                int extraGo = builder.AddGameObject(0, "Extra");
                int extraScript = builder.AddComponent(extraGo, "MonoBehaviour251");
                builder.AddSpawnPoint(extraScript, extraGo, 0, 0, new MapVector3(3f, 0f, 0f));
            });
            Assert.Equal(MapSpawnProblem.UnreferencedByManager, unreferenced.SpawnPoints[4].Problems);
            Assert.True(unreferenced.HasAnomaly("SpawnPointUnreferenced"));

            MapDocument roleMismatch = MapTestSupport.LoadConfigured(builder =>
            {
                builder.SpawnPoints[0].Role = 2;
            });
            Assert.Equal(MapSpawnProblem.RoleIndexMismatch, roleMismatch.SpawnPoints[0].Problems);
            Assert.True(roleMismatch.HasAnomaly("SpawnRoleMismatch"));

            MapDocument noRandom = MapTestSupport.LoadConfigured(builder =>
            {
                builder.SpawnManagers[0].RandomPointIds = Array.Empty<int>();
                builder.SpawnPoints.RemoveAt(3);
            });
            Assert.True(noRandom.HasAnomaly("SpawnManagerNoRandom"));
            Assert.False(noRandom.HasAnomaly("SpawnPointUnreferenced"));
            Assert.Equal(3, noRandom.Statistics.SpawnPoints);

            MapDocument missingStatic = MapTestSupport.LoadConfigured(builder =>
            {
                builder.SpawnManagers[0].StaticPointId = 0;
            });
            Assert.True(missingStatic.HasAnomaly("SpawnManagerMissingPoint"));
            Assert.Equal(MapSpawnProblem.UnreferencedByManager, missingStatic.SpawnPoints[2].Problems);
            Assert.True(missingStatic.HasAnomaly("SpawnPointUnreferenced"));
        }

        [Fact]
        public void MissingMeshFlags_AreAuditedAndCountedWithoutTriangles()
        {
            MapDocument both = MapTestSupport.LoadConfigured(builder =>
            {
                builder.MeshColliders[0].MeshIndex = 0;
                builder.MeshColliders[0].Flags = MapMeshColliderFlags.MissingMesh
                    | MapMeshColliderFlags.Enabled | MapMeshColliderFlags.ActiveInHierarchy;
            });
            Assert.True(both.MeshColliders[0].MissingMesh);
            Assert.True(both.HasAnomaly("MeshMissing"));
            Assert.False(both.HasAnomaly("MeshMissingFlagMismatch"));
            Assert.Equal(1, both.Statistics.MeshMissing);
            Assert.Equal(0, both.Statistics.Triangles);
            Assert.Equal(0, both.Statistics.Vertices);

            MapDocument indexOnly = MapTestSupport.LoadConfigured(builder =>
            {
                builder.MeshColliders[0].MeshIndex = 0;
                builder.MeshColliders[0].Flags = MapMeshColliderFlags.Enabled
                    | MapMeshColliderFlags.ActiveInHierarchy;
            });
            Assert.True(indexOnly.MeshColliders[0].MissingMesh);
            Assert.True(indexOnly.HasAnomaly("MeshMissing"));
            Assert.True(indexOnly.HasAnomaly("MeshMissingFlagMismatch"));
            Assert.Equal(1, indexOnly.Statistics.MeshMissing);
            Assert.Equal(0, indexOnly.Statistics.Triangles);
        }

        [Fact]
        public void ValidModeObject_RequiresItsMapModeWithNoAnomalies()
        {
            MapFixtureBuilder builder = MapFixtureBuilder.CreateValid();
            builder.Modes = new[] { 2, 7 };
            int boxGo = builder.GameObjects[2].Id;
            int scriptId = builder.AddComponent(boxGo, "MonoBehaviour177");
            builder.AddModeObject(scriptId, boxGo, 177, 1u << 7);

            MapDocument document = MapTestSupport.LoadSynthetic(builder);

            Assert.Empty(document.Anomalies);
            Assert.Equal(1, document.Statistics.ModeObjects);
            Assert.Equal(1, document.Statistics.ModeObjects177);
            MapModeObject modeObject = document.ModeObjects[0];
            Assert.True(modeObject.RequiresMode(7));
            Assert.False(modeObject.RequiresMode(2));
            Assert.Equal(177, modeObject.Kind);
            Assert.Equal(1u << 7, modeObject.RequiredModeMask);
        }

        [Fact]
        public void UnexpectedModeMaskAndUnusedMapMode_AreAudited()
        {
            MapFixtureBuilder builder = MapFixtureBuilder.CreateValid();
            int boxGo = builder.GameObjects[2].Id;
            int scriptId = builder.AddComponent(boxGo, "MonoBehaviour177");
            builder.AddModeObject(scriptId, boxGo, 177, 1u << 3);

            MapDocument document = MapTestSupport.LoadSynthetic(builder);

            Assert.True(document.HasAnomaly("ModeObjectMaskUnexpected"));
            Assert.True(document.HasAnomaly("ModeObjectModeNotInMapModes"));
            Assert.Equal(2, document.Anomalies.Count);
        }

        [Fact]
        public void ExpectedModeMaskForUnknownMapMode_ReportsOnlyModeNotInMapModes()
        {
            MapFixtureBuilder builder = MapFixtureBuilder.CreateValid();
            int boxGo = builder.GameObjects[2].Id;
            int scriptId = builder.AddComponent(boxGo, "MonoBehaviour177");
            builder.AddModeObject(scriptId, boxGo, 177, 1u << 7);

            MapDocument document = MapTestSupport.LoadSynthetic(builder);

            Assert.Single(document.Anomalies);
            Assert.Equal("ModeObjectModeNotInMapModes", document.Anomalies[0].Code);
        }

        [Theory]
        [InlineData(7)]
        [InlineData(12)]
        [InlineData(16)]
        [InlineData(19)]
        [InlineData(21)]
        [InlineData(22)]
        public void MapModeWithoutRequiredWrapper_ReportsModeObjectMissingForMode(int mode)
        {
            MapDocument document = MapTestSupport.LoadConfigured(builder =>
            {
                builder.Modes = new[] { mode };
            });

            Assert.True(document.HasAnomaly("ModeObjectMissingForMode"),
                "Ожидалась аномалия ModeObjectMissingForMode для режима " + mode);
            Assert.False(document.HasAnomaly("ModeObjectModeNotInMapModes"));
        }
    }
}
