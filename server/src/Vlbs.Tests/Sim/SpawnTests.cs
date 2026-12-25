using System;
using System.Collections.Generic;
using Vlbs.Server.Match;
using Vlbs.Server.Map;
using Xunit;

namespace Vlbs.Tests
{
    public class SpawnTests
    {
        private const int ExpectedMaps = 70;
        private const int ExpectedSpawnPoints = 1055;

        private static readonly string[] ZeroRedMaps =
        {
            "eazy", "fall", "harder", "jumpout", "speed", "stronger", "trainer"
        };

        private static readonly string[] ZeroBothMaps = { "maintutorial", "shooting-range" };

        [Fact]
        public void AllMaps_ManagerReferencesRolesAndResolverWork()
        {
            MapManifest manifest = MapRealSupport.LoadManifest();
            MapVariantsManifest variants = MapRealSupport.LoadVariants();
            Assert.Equal(ExpectedMaps, manifest.Maps.Count);
            int totalPoints = 0;
            int totalRandom = 0;
            for (int i = 0; i < manifest.Maps.Count; i++)
            {
                MapManifestEntry entry = manifest.Maps[i];
                MapDocument document = MapRealSupport.LoadMap(manifest, entry);
                totalPoints += document.SpawnPoints.Length;
                totalRandom += AssertMapSpawns(document, variants, entry);
            }
            Assert.Equal(ExpectedSpawnPoints, totalPoints);
            Assert.Equal(ExpectedMaps, totalRandom);
        }

        private static int AssertMapSpawns(MapDocument document, MapVariantsManifest variants, MapManifestEntry entry)
        {
            SpawnMapAudit audit = SpawnMapAudit.Build(document, variants, entry.Id);
            Assert.True(audit.HasManager, "Нет SpawnManager на карте " + entry.Id);
            MapSpawnManager manager = document.SpawnManagers[0];
            Assert.Equal(1, document.FindSpawnPoint(manager.BluePointId).Role);
            Assert.Equal(2, document.FindSpawnPoint(manager.RedPointId).Role);
            Assert.Equal(3, document.FindSpawnPoint(manager.StaticPointId).Role);
            Assert.Equal(0, audit.RoleIndexMismatchCount);
            Assert.True(audit.RandomCount >= 1, "Нет Random-точек на карте " + entry.Id);

            SpawnResolver resolver = new SpawnResolver(document, entry.Id);
            MatchRng rng = MatchRng.Create(12345u + (uint)entry.Id.Length);
            AssertTeamPlacement(resolver, ref rng, Team.Blue, SpawnRequestKind.TeamBlue, manager.BluePointId, audit.BlueIssues);
            AssertTeamPlacement(resolver, ref rng, Team.Red, SpawnRequestKind.TeamRed, manager.RedPointId, audit.RedIssues);

            SpawnPlacement staticPlacement = resolver.Resolve(SpawnRequestKind.StaticPoint, ref rng, true);
            if (SpawnPointChecks.IsBlocking(audit.StaticIssues))
            {
                Assert.False(staticPlacement.Success);
            }
            else
            {
                Assert.True(staticPlacement.Success);
                Assert.Equal(manager.StaticPointId, staticPlacement.PointId);
                Assert.Equal(SpawnSource.StaticPoint, staticPlacement.Source);
            }
            AssertRandomReferences(document, manager, audit);
            AssertFallbackFlags(entry.Id, audit);
            return 1;
        }

        private static void AssertTeamPlacement(
            SpawnResolver resolver, ref MatchRng rng, Team team, SpawnRequestKind kind, int expectedPointId, SpawnIssue pointIssues)
        {
            SpawnPlacement placement = resolver.Resolve(kind, ref rng, true);
            if (SpawnPointChecks.IsBlocking(pointIssues))
            {
                if (SpawnFallbacks.IsListed(resolver.MapId, team))
                {
                    Assert.True(placement.Success);
                    Assert.Equal(SpawnSource.FallbackStatic, placement.Source);
                    Assert.True(placement.UsedFallback);
                    Assert.True((placement.Issues & SpawnIssue.FallbackApplied) != 0);
                }
                else
                {
                    Assert.False(placement.Success);
                    Assert.True((placement.Issues & SpawnIssue.NoExplicitFallback) != 0);
                }
                return;
            }
            Assert.True(placement.Success);
            Assert.Equal(expectedPointId, placement.PointId);
            Assert.False(placement.UsedFallback);
            if (team == Team.Blue)
            {
                Assert.Equal(SpawnSource.Blue, placement.Source);
            }
            else
            {
                Assert.Equal(SpawnSource.Red, placement.Source);
            }
        }

        private static void AssertRandomReferences(MapDocument document, MapSpawnManager manager, SpawnMapAudit audit)
        {
            Assert.Equal(manager.RandomPointIds.Length, audit.RandomCount);
            for (int i = 0; i < manager.RandomPointIds.Length; i++)
            {
                MapSpawnPoint point = document.FindSpawnPoint(manager.RandomPointIds[i]);
                Assert.NotNull(point);
                Assert.Equal(4, point.Role);
                Assert.Equal(i + 1, point.RandomIndex);
                bool valid = !SpawnPointChecks.IsBlocking(SpawnPointChecks.GetPointIssues(point));
                if (!valid)
                {
                    Assert.True((audit.RandomIssues & (SpawnIssue.ZeroPosition | SpawnIssue.NonFinite)) != 0);
                }
            }
            if (audit.ValidRandomCount == 0)
            {
                Assert.True((audit.RandomIssues & SpawnIssue.ZeroPosition) != 0);
            }
        }

        private static void AssertFallbackFlags(string mapId, SpawnMapAudit audit)
        {
            bool expectBlue = Array.IndexOf(ZeroBothMaps, mapId) >= 0;
            bool expectRed = expectBlue || Array.IndexOf(ZeroRedMaps, mapId) >= 0;
            Assert.Equal(expectBlue, audit.BlueFallbackListed);
            Assert.Equal(expectRed, audit.RedFallbackListed);
            if (mapId == "eazy" || mapId == "maintutorial" || mapId == "shooting-range")
            {
                Assert.True((audit.RedIssues & SpawnIssue.ZeroPosition) != 0 || expectBlue);
            }
        }

        [Fact]
        public void ZeroTeamSpawns_ExplicitFallbackToStaticOnlyForListedMaps()
        {
            MapManifest manifest = MapRealSupport.LoadManifest();
            MapVariantsManifest variants = MapRealSupport.LoadVariants();
            for (int i = 0; i < ZeroRedMaps.Length; i++)
            {
                MapDocument document = MapRealSupport.LoadMap(manifest, SpawnTestSupport.RequireMapById(manifest, ZeroRedMaps[i]));
                SpawnMapAudit audit = SpawnMapAudit.Build(document, variants, ZeroRedMaps[i]);
                Assert.True((audit.RedIssues & SpawnIssue.ZeroPosition) != 0, "Red должен быть нулевым: " + ZeroRedMaps[i]);
                Assert.Equal(SpawnIssue.None, audit.BlueIssues & SpawnIssue.ZeroPosition);
                SpawnResolver resolver = new SpawnResolver(document, ZeroRedMaps[i]);
                MatchRng rng = MatchRng.Create(7u);
                SpawnPlacement blue = resolver.Resolve(SpawnRequestKind.TeamBlue, ref rng, true);
                Assert.True(blue.Success);
                Assert.False(blue.UsedFallback);
                SpawnPlacement red = resolver.Resolve(SpawnRequestKind.TeamRed, ref rng, true);
                Assert.True(red.Success);
                Assert.Equal(SpawnSource.FallbackStatic, red.Source);
                Assert.Equal(document.SpawnManagers[0].StaticPointId, red.PointId);
                Assert.True((red.Issues & SpawnIssue.ZeroPosition) != 0);
                Assert.True((red.Issues & SpawnIssue.FallbackApplied) != 0);
            }
            for (int i = 0; i < ZeroBothMaps.Length; i++)
            {
                MapDocument document = MapRealSupport.LoadMap(manifest, SpawnTestSupport.RequireMapById(manifest, ZeroBothMaps[i]));
                SpawnMapAudit audit = SpawnMapAudit.Build(document, variants, ZeroBothMaps[i]);
                Assert.True((audit.BlueIssues & SpawnIssue.ZeroPosition) != 0);
                Assert.True((audit.RedIssues & SpawnIssue.ZeroPosition) != 0);
                Assert.True((audit.BlueIssues & SpawnIssue.CoincidesWithOppositeTeam) != 0);
                Assert.Equal(1, audit.ValidRandomCount);
                Assert.True((audit.RandomIssues & SpawnIssue.ZeroPosition) != 0);
                SpawnResolver resolver = new SpawnResolver(document, ZeroBothMaps[i]);
                MatchRng rng = MatchRng.Create(9u);
                Assert.Equal(SpawnSource.FallbackStatic, resolver.ResolveTeam(Team.Blue, ref rng, true).Source);
                Assert.Equal(SpawnSource.FallbackStatic, resolver.ResolveTeam(Team.Red, ref rng, true).Source);
                SpawnPlacement random = resolver.Resolve(SpawnRequestKind.ValidRandom, ref rng, true);
                Assert.True(random.Success);
                Assert.False(random.Position.IsZero);
                Assert.True((random.Issues & SpawnIssue.ZeroPosition) == 0);
            }
        }

        [Fact]
        public void CoincidingTeamSpawns_FlaggedButNotRewrittenOrFallback()
        {
            MapManifest manifest = MapRealSupport.LoadManifest();
            MapVariantsManifest variants = MapRealSupport.LoadVariants();
            string[] maps = { "battleforce", "escape" };
            for (int i = 0; i < maps.Length; i++)
            {
                MapDocument document = MapRealSupport.LoadMap(manifest, SpawnTestSupport.RequireMapById(manifest, maps[i]));
                SpawnMapAudit audit = SpawnMapAudit.Build(document, variants, maps[i]);
                Assert.True((audit.BlueIssues & SpawnIssue.CoincidesWithOppositeTeam) != 0);
                Assert.True((audit.RedIssues & SpawnIssue.CoincidesWithOppositeTeam) != 0);
                Assert.False(audit.BlueFallbackListed);
                Assert.False(audit.RedFallbackListed);
                SpawnResolver resolver = new SpawnResolver(document, maps[i]);
                MatchRng rng = MatchRng.Create(31u);
                SpawnPlacement blue = resolver.Resolve(SpawnRequestKind.TeamBlue, ref rng, false);
                SpawnPlacement red = resolver.Resolve(SpawnRequestKind.TeamRed, ref rng, false);
                Assert.True(blue.Success && red.Success);
                Assert.False(blue.UsedFallback);
                Assert.False(red.UsedFallback);
                MapSpawnManager manager = document.SpawnManagers[0];
                MapSpawnPoint bluePoint = document.FindSpawnPoint(manager.BluePointId);
                MapSpawnPoint redPoint = document.FindSpawnPoint(manager.RedPointId);
                Assert.Equal(bluePoint.WorldPosition.X, blue.Position.X);
                Assert.Equal(redPoint.WorldPosition.X, red.Position.X);
                Assert.Equal(bluePoint.WorldPosition.X, redPoint.WorldPosition.X);
                Assert.Equal(bluePoint.WorldPosition.Z, redPoint.WorldPosition.Z);
                Assert.True((blue.Issues & SpawnIssue.CoincidesWithOppositeTeam) != 0);
                Assert.True((red.Issues & SpawnIssue.CoincidesWithOppositeTeam) != 0);
            }
        }

        [Fact]
        public void ZeroRandomPoints_BlockedMaps_NotSilentlyValid()
        {
            MapManifest manifest = MapRealSupport.LoadManifest();
            MapVariantsManifest variants = MapRealSupport.LoadVariants();
            string[] blocked = { "blockparty", "push" };
            for (int i = 0; i < blocked.Length; i++)
            {
                MapDocument document = MapRealSupport.LoadMap(manifest, SpawnTestSupport.RequireMapById(manifest, blocked[i]));
                SpawnMapAudit audit = SpawnMapAudit.Build(document, variants, blocked[i]);
                Assert.Equal(0, audit.ValidRandomCount);
                Assert.True((audit.RandomIssues & SpawnIssue.ZeroPosition) != 0);
                SpawnResolver resolver = new SpawnResolver(document, blocked[i]);
                MatchRng rng = MatchRng.Create(55u);
                SpawnPlacement placement = resolver.Resolve(SpawnRequestKind.ValidRandom, ref rng, true);
                Assert.False(placement.Success);
                Assert.Equal(SpawnSource.None, placement.Source);
                Assert.True((placement.Issues & SpawnIssue.NoValidRandomPoints) != 0);
            }
            MapDocument spleef = MapRealSupport.LoadMap(manifest, SpawnTestSupport.RequireMapById(manifest, "spleef"));
            SpawnMapAudit spleefAudit = SpawnMapAudit.Build(spleef, variants, "spleef");
            Assert.Equal(12, spleefAudit.RandomCount);
            Assert.Equal(8, spleefAudit.ValidRandomCount);
            SpawnResolver spleefResolver = new SpawnResolver(spleef, "spleef");
            MatchRng spleefRng = MatchRng.Create(55u);
            for (int i = 0; i < 50; i++)
            {
                SpawnPlacement placement = spleefResolver.Resolve(SpawnRequestKind.ValidRandom, ref spleefRng, true);
                Assert.True(placement.Success);
                Assert.False(placement.Position.IsZero);
                Assert.True((placement.Issues & SpawnIssue.ZeroPosition) == 0);
            }
        }

        [Fact]
        public void UnreferencedPoints_CountedButNeverSelected()
        {
            MapManifest manifest = MapRealSupport.LoadManifest();
            MapVariantsManifest variants = MapRealSupport.LoadVariants();
            MapDocument tennis = MapRealSupport.LoadMap(manifest, SpawnTestSupport.RequireMapById(manifest, "tennis"));
            SpawnMapAudit tennisAudit = SpawnMapAudit.Build(tennis, variants, "tennis");
            Assert.Equal(4, tennisAudit.UnreferencedCount);
            MapDocument escape = MapRealSupport.LoadMap(manifest, SpawnTestSupport.RequireMapById(manifest, "escape"));
            SpawnMapAudit escapeAudit = SpawnMapAudit.Build(escape, variants, "escape");
            Assert.Equal(1, escapeAudit.UnreferencedCount);
            AssertUnreferencedNeverSelectable(tennis, "tennis");
            AssertUnreferencedNeverSelectable(escape, "escape");
        }

        private static void AssertUnreferencedNeverSelectable(MapDocument document, string mapId)
        {
            SpawnResolver resolver = new SpawnResolver(document, mapId);
            MatchRng rng = MatchRng.Create(77u);
            for (int i = 0; i < 100; i++)
            {
                SpawnPlacement placement = resolver.Resolve(SpawnRequestKind.ValidRandom, ref rng, true);
                Assert.True(placement.Success);
                MapSpawnPoint point = document.FindSpawnPoint(placement.PointId);
                Assert.True((point.Problems & MapSpawnProblem.UnreferencedByManager) == 0);
            }
        }

        [Fact]
        public void MapVariantAnomalies_ExplicitFlagsPreserved()
        {
            MapManifest manifest = MapRealSupport.LoadManifest();
            MapVariantsManifest variants = MapRealSupport.LoadVariants();
            AssertVariantFlags(manifest, variants, "factory", "ModeObjectMissingForMode", "ModeObjectModeNotInMapModes");
            AssertVariantFlags(manifest, variants, "dust-2x2", "ModeObjectMissingForMode", "ModeObjectModeNotInMapModes");
            AssertVariantFlags(manifest, variants, "office", "ModeObjectMissingForMode");
            AssertVariantFlags(manifest, variants, "3000", "ModeObjectModeNotInMapModes");
            AssertVariantFlags(manifest, variants, "50traps", "MeshMissing");
            AssertVariantFlags(manifest, variants, "battleforce", "SpawnBlueRedCoincide");
            AssertVariantFlags(manifest, variants, "escape", "SpawnBlueRedCoincide", "SpawnPointUnreferenced");
            AssertVariantFlags(manifest, variants, "maintutorial", "SpawnZeroPosition", "SpawnBlueRedCoincide");
            AssertVariantFlags(manifest, variants, "shooting-range", "SpawnZeroPosition", "SpawnBlueRedCoincide");
            AssertVariantFlags(manifest, variants, "tennis", "SpawnPointUnreferenced");
            MapDocument office = MapRealSupport.LoadMap(manifest, SpawnTestSupport.RequireMapById(manifest, "office"));
            Assert.True(office.HasAnomaly("ModeObjectMissingForMode"));
            MapDocument traps = MapRealSupport.LoadMap(manifest, SpawnTestSupport.RequireMapById(manifest, "50traps"));
            Assert.True(traps.HasAnomaly("MeshMissing"));
            Assert.Equal(45, variants.Anomalies.Count);
        }

        private static void AssertVariantFlags(MapManifest manifest, MapVariantsManifest variants, string mapName, params string[] expected)
        {
            MapManifestEntry entry = SpawnTestSupport.RequireMapById(manifest, mapName);
            MapDocument document = MapRealSupport.LoadMap(manifest, entry);
            SpawnMapAudit audit = SpawnMapAudit.Build(document, variants, entry.Id);
            for (int i = 0; i < expected.Length; i++)
            {
                Assert.True(audit.HasVariantFlag(expected[i]), "Нет флага " + expected[i] + " у карты " + entry.Id);
            }
        }

        [Fact]
        public void ZeroSpawnWithoutListedFallback_FailsAndKeepsMapData()
        {
            MapDocument document = SpawnTestSupport.BuildSyntheticMap("mystery", 0f, 0f, 0f, false);
            SpawnResolver resolver = new SpawnResolver(document, "mystery");
            MatchRng rng = MatchRng.Create(1u);
            SpawnPlacement blue = resolver.Resolve(SpawnRequestKind.TeamBlue, ref rng, true);
            Assert.False(blue.Success);
            Assert.True((blue.Issues & SpawnIssue.ZeroPosition) != 0);
            Assert.True((blue.Issues & SpawnIssue.NoExplicitFallback) != 0);
            Assert.Equal(0f, document.FindSpawnPoint(1).WorldPosition.X);
            Assert.Equal(0f, document.FindSpawnPoint(1).WorldPosition.Y);
            Assert.Equal(0f, document.FindSpawnPoint(1).WorldPosition.Z);

            SpawnPlacement red = resolver.Resolve(SpawnRequestKind.TeamRed, ref rng, true);
            Assert.True(red.Success);
            Assert.False(red.UsedFallback);
            Assert.Equal(2, red.PointId);
            Assert.False(resolver.Resolve(SpawnRequestKind.ValidRandom, ref rng, true).Success);
        }

        [Fact]
        public void RandomOffset_BoundedByScaleAndDeterministicPerSeed()
        {
            MapDocument document = SpawnTestSupport.BuildSyntheticMap("offset-map", 10f, 2f, -4f, true);
            SpawnResolver resolver = new SpawnResolver(document, "offset-map");
            MatchRng first = MatchRng.Create(4242u);
            MatchRng second = MatchRng.Create(4242u);
            for (int i = 0; i < 20; i++)
            {
                SpawnPlacement a = resolver.Resolve(SpawnRequestKind.StaticPoint, ref first, true);
                SpawnPlacement b = resolver.Resolve(SpawnRequestKind.StaticPoint, ref second, true);
                Assert.True(a.Success && b.Success);
                Assert.Equal(a.Position.X, b.Position.X);
                Assert.Equal(a.Position.Y, b.Position.Y);
                Assert.Equal(a.Position.Z, b.Position.Z);
                Assert.Equal(2f, a.Position.Y);
                Assert.True(MathF.Abs(a.Position.X - 10f) <= 1.5f);
                Assert.True(MathF.Abs(a.Position.Z - (-4f)) <= 0.5f);
                Assert.Equal(document.SpawnManagers[0].StaticPointId, a.PointId);
                Assert.Equal(3f, a.Scale.X);
                Assert.Equal(1f, a.Scale.Z);
            }
            MatchRng untouched = MatchRng.Create(4242u);
            MatchRng advanced = MatchRng.Create(4242u);
            for (int i = 0; i < 50; i++)
            {
                advanced.NextUInt(RngStreamId.Damage);
                advanced.NextFloat(RngStreamId.Spread, -1f, 1f);
                advanced.NextInt(RngStreamId.Loot, 0, 100);
            }
            SpawnPlacement expected = resolver.Resolve(SpawnRequestKind.TeamBlue, ref untouched, true);
            SpawnPlacement actual = resolver.Resolve(SpawnRequestKind.TeamBlue, ref advanced, true);
            Assert.Equal(expected.Position.X, actual.Position.X);
            Assert.Equal(expected.Position.Z, actual.Position.Z);
        }

        [Fact]
        public void FallbackList_IsExplicitAndClosed()
        {
            SpawnFallbacks.FallbackRule[] rules = SpawnFallbacks.Listed;
            Assert.Equal(11, rules.Length);
            HashSet<string> keys = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < rules.Length; i++)
            {
                Assert.Equal(SpawnRequestKind.StaticPoint, rules[i].Target);
                Assert.True(keys.Add(rules[i].MapId + ":" + rules[i].Team));
            }
            Assert.False(SpawnFallbacks.IsListed("factory", Team.Red));
            Assert.False(SpawnFallbacks.IsListed("battleforce", Team.Blue));
            Assert.False(SpawnFallbacks.IsListed("battleforce", Team.Red));
            Assert.True(SpawnFallbacks.IsListed("eazy", Team.Red));
            Assert.True(SpawnFallbacks.IsListed("eazy", Team.Blue) == false);
            Assert.True(SpawnFallbacks.IsListed("maintutorial", Team.Blue));
            Assert.True(SpawnFallbacks.IsListed("Shooting-Range", Team.Red));
        }
    }
}
