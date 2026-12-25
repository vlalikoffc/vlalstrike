using System;
using Vlbs.Server.Map;
using Xunit;

namespace Vlbs.Tests
{
    public class MapSpawnAuditRealTests
    {
        [Fact]
        public void Loader_RealAllSpawns_MatchManagerReferencesAndProblems()
        {
            MapManifest manifest = MapRealSupport.LoadManifest();
            int totalPoints = 0;
            for (int i = 0; i < manifest.Maps.Count; i++)
            {
                MapDocument document = MapRealSupport.LoadMap(manifest, manifest.Maps[i]);
                AssertSpawnsMatchValidator(document, ref totalPoints);
            }
            Assert.Equal(MapRealSupport.BaselineSpawnPoints, totalPoints);
        }

        private static void AssertSpawnsMatchValidator(MapDocument document, ref int totalPoints)
        {
            MapSpawnManager manager = Assert.Single(document.SpawnManagers);
            int count = document.SpawnPoints.Length;
            Assert.True(count >= 15);
            Assert.True(manager.BluePointId >= 0 && manager.BluePointId <= count);
            Assert.True(manager.RedPointId >= 0 && manager.RedPointId <= count);
            Assert.True(manager.StaticPointId >= 0 && manager.StaticPointId <= count);

            AssertTeamAndStaticSpawns(document, manager);
            AssertRandomSpawns(document, manager);

            int[] expectedRole = new int[count + 1];
            int[] expectedRandom = new int[count + 1];
            bool missingPoint = false;
            bool reusedPoint = false;
            AssignSpawnReference(expectedRole, expectedRandom, manager.BluePointId, 1, 0,
                ref missingPoint, ref reusedPoint);
            AssignSpawnReference(expectedRole, expectedRandom, manager.RedPointId, 2, 0,
                ref missingPoint, ref reusedPoint);
            AssignSpawnReference(expectedRole, expectedRandom, manager.StaticPointId, 3, 0,
                ref missingPoint, ref reusedPoint);
            for (int i = 0; i < manager.RandomPointIds.Length; i++)
            {
                int pointId = manager.RandomPointIds[i];
                Assert.True(pointId >= 1 && pointId <= count);
                AssignSpawnReference(expectedRole, expectedRandom, pointId, 4, i + 1,
                    ref missingPoint, ref reusedPoint);
            }
            Assert.Equal(missingPoint, document.HasAnomaly("SpawnManagerMissingPoint"));
            Assert.Equal(reusedPoint, document.HasAnomaly("SpawnPointReused"));

            int zeroCount = 0;
            int nonFiniteCount = 0;
            int unreferencedCount = 0;
            int mismatchCount = 0;
            for (int i = 0; i < count; i++)
            {
                MapSpawnPoint point = document.SpawnPoints[i];
                bool finite = point.WorldPosition.IsFinite && point.WorldRotation.IsFinite
                    && point.EulerAngles.IsFinite && point.LocalScale.IsFinite;
                bool zero = finite && point.WorldPosition.IsZero;
                Assert.Equal(finite, point.PositionFinite);
                Assert.Equal(zero, (point.Flags & MapSpawnPointFlags.PositionZero) != 0);
                bool expectZero = zero;
                bool expectNonFinite = !finite;
                bool expectUnreferenced = expectedRole[point.Id] == 0;
                bool expectMismatch = !expectUnreferenced
                    && (point.Role != expectedRole[point.Id] || point.RandomIndex != expectedRandom[point.Id]);
                Assert.Equal(expectZero, (point.Problems & MapSpawnProblem.ZeroPosition) != 0);
                Assert.Equal(expectNonFinite, (point.Problems & MapSpawnProblem.NonFinite) != 0);
                Assert.Equal(expectUnreferenced, (point.Problems & MapSpawnProblem.UnreferencedByManager) != 0);
                Assert.Equal(expectMismatch, (point.Problems & MapSpawnProblem.RoleIndexMismatch) != 0);
                Assert.Equal(!expectZero && !expectNonFinite, point.IsPositionValid);
                Assert.Equal(point.Role == 1 || point.Role == 2, point.IsTeamSpawn);
                Assert.Equal(point.Role == 4, point.IsRandom);
                if (expectZero) zeroCount++;
                if (expectNonFinite) nonFiniteCount++;
                if (expectUnreferenced) unreferencedCount++;
                if (expectMismatch) mismatchCount++;
            }
            Assert.Equal(zeroCount, CountAnomalies(document, "SpawnZeroPosition"));
            Assert.Equal(nonFiniteCount, CountAnomalies(document, "SpawnNonFinite"));
            Assert.Equal(unreferencedCount, CountAnomalies(document, "SpawnPointUnreferenced"));
            Assert.Equal(mismatchCount, CountAnomalies(document, "SpawnRoleMismatch"));

            bool anyRandom = false;
            for (int i = 0; i < count; i++)
            {
                if (expectedRole[document.SpawnPoints[i].Id] == 4)
                {
                    anyRandom = true;
                }
            }
            Assert.Equal(!anyRandom, document.HasAnomaly("SpawnManagerNoRandom"));
            AssertTeamCoincidenceMatches(document, manager);
            totalPoints += count;
        }

        private static void AssertTeamAndStaticSpawns(MapDocument document, MapSpawnManager manager)
        {
            MapSpawnPoint blue = document.FindSpawnPoint(manager.BluePointId);
            MapSpawnPoint red = document.FindSpawnPoint(manager.RedPointId);
            MapSpawnPoint staticPoint = document.FindSpawnPoint(manager.StaticPointId);
            Assert.NotNull(blue);
            Assert.NotNull(red);
            Assert.NotNull(staticPoint);
            Assert.Equal(1, blue.Role);
            Assert.Equal(2, red.Role);
            Assert.Equal(3, staticPoint.Role);
            Assert.Equal(0, blue.RandomIndex);
            Assert.Equal(0, red.RandomIndex);
            Assert.Equal(0, staticPoint.RandomIndex);
        }

        private static void AssertRandomSpawns(MapDocument document, MapSpawnManager manager)
        {
            Assert.True(manager.RandomPointIds.Length >= 1);
            for (int i = 0; i < manager.RandomPointIds.Length; i++)
            {
                MapSpawnPoint point = document.FindSpawnPoint(manager.RandomPointIds[i]);
                Assert.NotNull(point);
                Assert.Equal(4, point.Role);
                Assert.Equal(i + 1, point.RandomIndex);
                Assert.True(point.IsRandom);
            }
        }

        private static void AssignSpawnReference(int[] expectedRole, int[] expectedRandom,
            int pointId, int role, int randomIndex, ref bool missingPoint, ref bool reusedPoint)
        {
            if (pointId == 0)
            {
                missingPoint = true;
                return;
            }
            if (expectedRole[pointId] != 0)
            {
                reusedPoint = true;
                return;
            }
            expectedRole[pointId] = role;
            expectedRandom[pointId] = randomIndex;
        }

        private static void AssertTeamCoincidenceMatches(MapDocument document, MapSpawnManager manager)
        {
            MapSpawnPoint blue = document.FindSpawnPoint(manager.BluePointId);
            MapSpawnPoint red = document.FindSpawnPoint(manager.RedPointId);
            bool coincide = blue != null && red != null
                && blue.WorldPosition.IsFinite && red.WorldPosition.IsFinite
                && blue.WorldPosition.DistanceTo(red.WorldPosition) <= 0.01f;
            Assert.Equal(coincide, document.HasAnomaly("SpawnBlueRedCoincide"));
            if (blue != null)
            {
                Assert.Equal(coincide, (blue.Problems & MapSpawnProblem.CoincidesWithOppositeTeam) != 0);
            }
            if (red != null)
            {
                Assert.Equal(coincide, (red.Problems & MapSpawnProblem.CoincidesWithOppositeTeam) != 0);
            }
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
