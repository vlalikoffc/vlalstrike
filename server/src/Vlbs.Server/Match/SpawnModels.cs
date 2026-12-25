using System;
using Vlbs.Server.Map;

namespace Vlbs.Server.Match
{
    public enum SpawnSource : byte
    {
        None = 0,
        Blue = 1,
        Red = 2,
        StaticPoint = 3,
        Random = 4,
        FallbackStatic = 5
    }

    public enum SpawnRequestKind : byte
    {
        TeamBlue = 1,
        TeamRed = 2,
        StaticPoint = 3,
        RandomAny = 4,
        ValidRandom = 5
    }

    [Flags]
    public enum SpawnIssue : uint
    {
        None = 0,
        MissingManager = 1,
        MissingPoint = 2,
        ZeroPosition = 4,
        NonFinite = 8,
        CoincidesWithOppositeTeam = 16,
        NoValidRandomPoints = 32,
        UnreferencedPoint = 64,
        RoleIndexMismatch = 128,
        ManagerMissingReference = 256,
        FallbackApplied = 512,
        NoExplicitFallback = 1024,
        FallbackUnavailable = 2048
    }

    public struct SpawnPlacement
    {
        public bool Success;
        public SpawnSource Source;
        public int PointId;
        public int RandomIndex;
        public MapVector3 Position;
        public MapQuaternion Rotation;
        public MapVector3 EulerAngles;
        public MapVector3 Scale;
        public SpawnIssue Issues;

        public bool UsedFallback => Source == SpawnSource.FallbackStatic || (Issues & SpawnIssue.FallbackApplied) != 0;

        public bool HasIssues => Issues != SpawnIssue.None;
    }

    public static class SpawnPointChecks
    {
        public const float TeamCoincidenceDistance = 0.01f;

        public static SpawnIssue GetPointIssues(MapSpawnPoint point)
        {
            if (point == null)
            {
                return SpawnIssue.MissingPoint;
            }
            SpawnIssue issues = SpawnIssue.None;
            bool finite = point.WorldPosition.IsFinite && point.WorldRotation.IsFinite
                && point.EulerAngles.IsFinite && point.LocalScale.IsFinite;
            if (!finite)
            {
                issues |= SpawnIssue.NonFinite;
            }
            if ((point.Problems & MapSpawnProblem.NonFinite) != 0)
            {
                issues |= SpawnIssue.NonFinite;
            }
            if ((point.Problems & MapSpawnProblem.ZeroPosition) != 0
                || (finite && point.WorldPosition.IsZero))
            {
                issues |= SpawnIssue.ZeroPosition;
            }
            if ((point.Problems & MapSpawnProblem.CoincidesWithOppositeTeam) != 0)
            {
                issues |= SpawnIssue.CoincidesWithOppositeTeam;
            }
            if ((point.Problems & MapSpawnProblem.UnreferencedByManager) != 0)
            {
                issues |= SpawnIssue.UnreferencedPoint;
            }
            if ((point.Problems & MapSpawnProblem.RoleIndexMismatch) != 0)
            {
                issues |= SpawnIssue.RoleIndexMismatch;
            }
            if ((point.Problems & MapSpawnProblem.ManagerReferenceMissing) != 0)
            {
                issues |= SpawnIssue.ManagerMissingReference;
            }
            return issues;
        }

        public static bool IsBlocking(SpawnIssue issues)
        {
            const SpawnIssue blocking = SpawnIssue.MissingManager | SpawnIssue.MissingPoint | SpawnIssue.ZeroPosition
                | SpawnIssue.NonFinite | SpawnIssue.RoleIndexMismatch | SpawnIssue.ManagerMissingReference;
            return (issues & blocking) != 0;
        }
    }
}
