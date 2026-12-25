using System;
using System.Collections.Generic;
using Vlbs.Server.Map;

namespace Vlbs.Server.Match
{
    // Повторяет выбор спавнов MB044/MB251: Blue/Red/Static/Random + смещение
    // Random.Range(-scale/2, scale/2) по X и Z. Невалидные точки не правит и не маскирует.
    public sealed class SpawnResolver
    {
        private readonly MapDocument _document;
        private readonly MapSpawnManager _manager;
        private readonly string _mapId;
        private readonly int _blueId;
        private readonly int _redId;
        private readonly int _staticId;
        private readonly int[] _randomIds;
        private readonly int[] _validRandomIds;

        public SpawnResolver(MapDocument document, string mapId)
        {
            if (document == null)
            {
                throw new ArgumentNullException(nameof(document));
            }
            _document = document;
            _mapId = string.IsNullOrWhiteSpace(mapId) ? document.SceneName : mapId;
            if (document.SpawnManagers == null || document.SpawnManagers.Length == 0)
            {
                _manager = null;
                _randomIds = Array.Empty<int>();
                _validRandomIds = Array.Empty<int>();
                return;
            }
            _manager = document.SpawnManagers[0];
            _blueId = _manager.BluePointId;
            _redId = _manager.RedPointId;
            _staticId = _manager.StaticPointId;
            _randomIds = _manager.RandomPointIds ?? Array.Empty<int>();
            _validRandomIds = CollectValidRandomIds();
        }

        public string MapId => _mapId;

        public bool HasManager => _manager != null;

        public SpawnPlacement ResolveTeam(Team team, ref MatchRng rng, bool applyOffset)
        {
            if (team == Team.Red)
            {
                return Resolve(SpawnRequestKind.TeamRed, ref rng, applyOffset);
            }
            if (team == Team.Blue)
            {
                return Resolve(SpawnRequestKind.TeamBlue, ref rng, applyOffset);
            }
            return Resolve(SpawnRequestKind.StaticPoint, ref rng, applyOffset);
        }

        public SpawnPlacement Resolve(SpawnRequestKind kind, ref MatchRng rng, bool applyOffset)
        {
            if (_manager == null)
            {
                return Failure(SpawnIssue.MissingManager);
            }
            switch (kind)
            {
                case SpawnRequestKind.TeamBlue:
                    return ResolveTeamPoint(Team.Blue, _blueId, 1, ref rng, applyOffset);
                case SpawnRequestKind.TeamRed:
                    return ResolveTeamPoint(Team.Red, _redId, 2, ref rng, applyOffset);
                case SpawnRequestKind.StaticPoint:
                    return ResolveStatic(ref rng, applyOffset);
                case SpawnRequestKind.RandomAny:
                    return ResolveRandomAny(ref rng, applyOffset);
                case SpawnRequestKind.ValidRandom:
                    return ResolveValidRandom(ref rng, applyOffset);
                default:
                    return Failure(SpawnIssue.MissingPoint);
            }
        }

        public SpawnPlacement ResolveStatic(ref MatchRng rng, bool applyOffset)
        {
            if (_manager == null)
            {
                return Failure(SpawnIssue.MissingManager);
            }
            MapSpawnPoint point = _document.FindSpawnPoint(_staticId);
            SpawnIssue issues = ValidatePoint(point, 3, 0, _staticId);
            if (SpawnPointChecks.IsBlocking(issues))
            {
                return Failure(issues);
            }
            return BuildPlacement(point, SpawnSource.StaticPoint, issues, ref rng, applyOffset);
        }

        private SpawnPlacement ResolveTeamPoint(Team team, int pointId, int expectedRole, ref MatchRng rng, bool applyOffset)
        {
            MapSpawnPoint point = _document.FindSpawnPoint(pointId);
            SpawnIssue issues = ValidatePoint(point, expectedRole, 0, pointId);
            if (!SpawnPointChecks.IsBlocking(issues))
            {
                SpawnSource source = team == Team.Red ? SpawnSource.Red : SpawnSource.Blue;
                return BuildPlacement(point, source, issues, ref rng, applyOffset);
            }
            return ResolveFallback(team, issues, ref rng, applyOffset);
        }

        private SpawnPlacement ResolveFallback(Team team, SpawnIssue originalIssues, ref MatchRng rng, bool applyOffset)
        {
            SpawnRequestKind target;
            if (!SpawnFallbacks.TryResolve(_mapId, team, out target) || target != SpawnRequestKind.StaticPoint)
            {
                return Failure(originalIssues | SpawnIssue.NoExplicitFallback);
            }
            MapSpawnPoint fallbackPoint = _document.FindSpawnPoint(_staticId);
            SpawnIssue fallbackIssues = ValidatePoint(fallbackPoint, 3, 0, _staticId);
            if (SpawnPointChecks.IsBlocking(fallbackIssues))
            {
                return Failure(originalIssues | fallbackIssues | SpawnIssue.FallbackApplied
                    | SpawnIssue.FallbackUnavailable);
            }
            SpawnIssue combined = originalIssues | fallbackIssues | SpawnIssue.FallbackApplied;
            return BuildPlacement(fallbackPoint, SpawnSource.FallbackStatic, combined, ref rng, applyOffset);
        }

        private SpawnPlacement ResolveRandomAny(ref MatchRng rng, bool applyOffset)
        {
            if (_manager == null)
            {
                return Failure(SpawnIssue.MissingManager);
            }
            if (_randomIds.Length == 0)
            {
                return Failure(SpawnIssue.MissingPoint | SpawnIssue.NoValidRandomPoints);
            }
            int index = rng.NextInt(RngStreamId.Spawn, 0, _randomIds.Length);
            int pointId = _randomIds[index];
            MapSpawnPoint point = _document.FindSpawnPoint(pointId);
            SpawnIssue issues = ValidatePoint(point, 4, index + 1, pointId);
            if (SpawnPointChecks.IsBlocking(issues))
            {
                return Failure(issues);
            }
            return BuildPlacement(point, SpawnSource.Random, issues, ref rng, applyOffset);
        }

        private SpawnPlacement ResolveValidRandom(ref MatchRng rng, bool applyOffset)
        {
            if (_manager == null)
            {
                return Failure(SpawnIssue.MissingManager);
            }
            if (_validRandomIds.Length == 0)
            {
                return Failure(SpawnIssue.NoValidRandomPoints);
            }
            int chosen = rng.NextInt(RngStreamId.Spawn, 0, _validRandomIds.Length);
            int pointId = _validRandomIds[chosen];
            MapSpawnPoint point = _document.FindSpawnPoint(pointId);
            SpawnIssue issues = ValidatePoint(point, 4, point.RandomIndex, pointId);
            if (SpawnPointChecks.IsBlocking(issues))
            {
                return Failure(issues);
            }
            return BuildPlacement(point, SpawnSource.Random, issues, ref rng, applyOffset);
        }

        private SpawnIssue ValidatePoint(MapSpawnPoint point, int expectedRole, int expectedIndex, int pointId)
        {
            SpawnIssue issues = SpawnPointChecks.GetPointIssues(point);
            if (pointId == 0)
            {
                return issues | SpawnIssue.MissingPoint | SpawnIssue.ManagerMissingReference;
            }
            if (point == null)
            {
                return issues | SpawnIssue.MissingPoint;
            }
            if (point.Role != expectedRole || point.RandomIndex != expectedIndex)
            {
                issues |= SpawnIssue.RoleIndexMismatch;
            }
            return issues;
        }

        private SpawnPlacement BuildPlacement(
            MapSpawnPoint point, SpawnSource source, SpawnIssue issues, ref MatchRng rng, bool applyOffset)
        {
            SpawnPlacement placement = new SpawnPlacement();
            placement.Success = true;
            placement.Source = source;
            placement.PointId = point.Id;
            placement.RandomIndex = point.RandomIndex;
            placement.Position = point.WorldPosition;
            placement.Rotation = point.WorldRotation;
            placement.EulerAngles = point.EulerAngles;
            placement.Scale = point.LocalScale;
            placement.Issues = issues;
            if (applyOffset)
            {
                placement.Position = ApplyRandomOffset(placement.Position, point.LocalScale, ref rng);
            }
            return placement;
        }

        // MB251.Method04809: два вызова Random.Range по X и Z в пределах localScale/2.
        public static MapVector3 ApplyRandomOffset(MapVector3 position, MapVector3 scale, ref MatchRng rng)
        {
            float halfX = scale.X * 0.5f;
            float halfZ = scale.Z * 0.5f;
            float offsetX = rng.NextFloat(RngStreamId.Spawn, MathF.Min(-halfX, halfX), MathF.Max(-halfX, halfX));
            float offsetZ = rng.NextFloat(RngStreamId.Spawn, MathF.Min(-halfZ, halfZ), MathF.Max(-halfZ, halfZ));
            return new MapVector3(position.X + offsetX, position.Y, position.Z + offsetZ);
        }

        private int[] CollectValidRandomIds()
        {
            List<int> valid = new List<int>(_randomIds.Length);
            for (int i = 0; i < _randomIds.Length; i++)
            {
                MapSpawnPoint point = _document.FindSpawnPoint(_randomIds[i]);
                SpawnIssue issues = ValidatePoint(point, 4, i + 1, _randomIds[i]);
                if (!SpawnPointChecks.IsBlocking(issues))
                {
                    valid.Add(_randomIds[i]);
                }
            }
            return valid.ToArray();
        }

        private static SpawnPlacement Failure(SpawnIssue issues)
        {
            SpawnPlacement placement = new SpawnPlacement();
            placement.Success = false;
            placement.Source = SpawnSource.None;
            placement.Issues = issues;
            return placement;
        }
    }
}
