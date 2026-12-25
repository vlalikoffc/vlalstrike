using System;

namespace Vlbs.Server.Match
{
    // Явный список фолбэков только для карт с проверенными аномалиями спавнов (план net §7 п.12).
    // Карты с нулевыми Red/Blue, не перечисленные здесь, считаются ошибкой данных, а не молчаливым фолбэком.
    public static class SpawnFallbacks
    {
        public struct FallbackRule
        {
            public string MapId;
            public Team Team;
            public SpawnRequestKind Target;

            public FallbackRule(string mapId, Team team, SpawnRequestKind target)
            {
                MapId = mapId;
                Team = team;
                Target = target;
            }
        }

        private static readonly FallbackRule[] Rules =
        {
            new FallbackRule("eazy", Team.Red, SpawnRequestKind.StaticPoint),
            new FallbackRule("fall", Team.Red, SpawnRequestKind.StaticPoint),
            new FallbackRule("harder", Team.Red, SpawnRequestKind.StaticPoint),
            new FallbackRule("jumpout", Team.Red, SpawnRequestKind.StaticPoint),
            new FallbackRule("speed", Team.Red, SpawnRequestKind.StaticPoint),
            new FallbackRule("stronger", Team.Red, SpawnRequestKind.StaticPoint),
            new FallbackRule("trainer", Team.Red, SpawnRequestKind.StaticPoint),
            new FallbackRule("maintutorial", Team.Blue, SpawnRequestKind.StaticPoint),
            new FallbackRule("maintutorial", Team.Red, SpawnRequestKind.StaticPoint),
            new FallbackRule("shooting-range", Team.Blue, SpawnRequestKind.StaticPoint),
            new FallbackRule("shooting-range", Team.Red, SpawnRequestKind.StaticPoint)
        };

        public static FallbackRule[] Listed => Rules;

        public static bool TryResolve(string mapId, Team team, out SpawnRequestKind target)
        {
            for (int i = 0; i < Rules.Length; i++)
            {
                FallbackRule rule = Rules[i];
                if (rule.Team == team && string.Equals(rule.MapId, mapId, StringComparison.OrdinalIgnoreCase))
                {
                    target = rule.Target;
                    return true;
                }
            }
            target = SpawnRequestKind.StaticPoint;
            return false;
        }

        public static bool IsListed(string mapId, Team team)
        {
            SpawnRequestKind target;
            return TryResolve(mapId, team, out target);
        }
    }
}
