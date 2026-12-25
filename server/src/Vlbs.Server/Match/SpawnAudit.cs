using System;
using Vlbs.Server.Map;

namespace Vlbs.Server.Match
{
    // Сводка спавнов карты для валидации на старте/в тестах: ничего не переписывает,
    // фиксирует аномалии и наличие явного фолбэка.
    public sealed class SpawnMapAudit
    {
        public string MapId;
        public string SceneName;
        public bool HasManager;
        public int BluePointId;
        public int RedPointId;
        public int StaticPointId;
        public SpawnIssue BlueIssues;
        public SpawnIssue RedIssues;
        public SpawnIssue StaticIssues;
        public SpawnIssue RandomIssues;
        public int RandomCount;
        public int ValidRandomCount;
        public int UnreferencedCount;
        public int RoleIndexMismatchCount;
        public bool BlueFallbackListed;
        public bool RedFallbackListed;
        public string[] VariantFlags = Array.Empty<string>();

        public bool HasVariantFlag(string code)
        {
            for (int i = 0; i < VariantFlags.Length; i++)
            {
                if (VariantFlags[i] == code)
                {
                    return true;
                }
            }
            return false;
        }

        public static SpawnMapAudit Build(MapDocument document, MapVariantsManifest variants, string mapId)
        {
            if (document == null)
            {
                throw new ArgumentNullException(nameof(document));
            }
            string id = string.IsNullOrWhiteSpace(mapId) ? document.SceneName : mapId;
            SpawnMapAudit audit = new SpawnMapAudit();
            audit.MapId = id;
            audit.SceneName = document.SceneName;
            audit.HasManager = document.SpawnManagers != null && document.SpawnManagers.Length > 0;
            audit.BlueFallbackListed = SpawnFallbacks.IsListed(id, Team.Blue);
            audit.RedFallbackListed = SpawnFallbacks.IsListed(id, Team.Red);
            MapVariantMapEntry entry = variants == null ? null : variants.FindMap(id);
            if (entry != null && entry.Flags != null)
            {
                audit.VariantFlags = entry.Flags;
            }
            if (!audit.HasManager)
            {
                audit.BlueIssues = SpawnIssue.MissingManager;
                audit.RedIssues = SpawnIssue.MissingManager;
                audit.StaticIssues = SpawnIssue.MissingManager;
                audit.RandomIssues = SpawnIssue.MissingManager;
                return audit;
            }
            MapSpawnManager manager = document.SpawnManagers[0];
            audit.BluePointId = manager.BluePointId;
            audit.RedPointId = manager.RedPointId;
            audit.StaticPointId = manager.StaticPointId;
            audit.BlueIssues = PointIssues(document, manager.BluePointId, 1, 0);
            audit.RedIssues = PointIssues(document, manager.RedPointId, 2, 0);
            audit.StaticIssues = PointIssues(document, manager.StaticPointId, 3, 0);
            int[] randomIds = manager.RandomPointIds ?? Array.Empty<int>();
            audit.RandomCount = randomIds.Length;
            for (int i = 0; i < randomIds.Length; i++)
            {
                SpawnIssue issues = PointIssues(document, randomIds[i], 4, i + 1);
                audit.RandomIssues |= issues;
                if (!SpawnPointChecks.IsBlocking(issues))
                {
                    audit.ValidRandomCount++;
                }
            }
            for (int i = 0; i < document.SpawnPoints.Length; i++)
            {
                MapSpawnProblem problems = document.SpawnPoints[i].Problems;
                if ((problems & MapSpawnProblem.UnreferencedByManager) != 0)
                {
                    audit.UnreferencedCount++;
                }
                if ((problems & MapSpawnProblem.RoleIndexMismatch) != 0)
                {
                    audit.RoleIndexMismatchCount++;
                }
            }
            return audit;
        }

        private static SpawnIssue PointIssues(MapDocument document, int pointId, int expectedRole, int expectedIndex)
        {
            if (pointId == 0)
            {
                return SpawnIssue.MissingPoint | SpawnIssue.ManagerMissingReference;
            }
            MapSpawnPoint point = document.FindSpawnPoint(pointId);
            SpawnIssue issues = SpawnPointChecks.GetPointIssues(point);
            if (point != null && (point.Role != expectedRole || point.RandomIndex != expectedIndex))
            {
                issues |= SpawnIssue.RoleIndexMismatch;
            }
            return issues;
        }
    }
}
