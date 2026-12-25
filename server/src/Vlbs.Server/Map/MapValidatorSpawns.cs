using System;
using System.Collections.Generic;

namespace Vlbs.Server.Map
{
    internal static class MapValidatorSpawns
    {
        private const float TeamSpawnCoincidenceDistance = 0.01f;
        private const uint MaskZombie = 1u << 7;
        private const uint MaskOnly = 1u << 12;
        private const uint MaskBomb = (1u << 16) | (1u << 19);
        private const uint MaskMurder = 1u << 21;
        private const uint MaskEscort = 1u << 22;

        public static void ValidateSpawnManagers(MapDocument document)
        {
            if (document.SpawnManagers.Length != 1)
            {
                throw MapValidator.Error(document,
                    "в карте должен быть ровно один SpawnManager (MonoBehaviour044), найдено "
                    + document.SpawnManagers.Length);
            }
            MapSpawnManager manager = document.SpawnManagers[0];
            MapComponent component = MapValidator.RequireComponent(document, manager.ScriptId, "SpawnManager");
            if (component.ClassName != "MonoBehaviour044")
            {
                throw MapValidator.Error(document,
                    "SpawnManager: скрипт " + component.ClassName + " вместо MonoBehaviour044");
            }
            MapValidator.RequireGameObject(document, manager.GameObjectId, "SpawnManager");
            if (component.GameObjectId != manager.GameObjectId)
            {
                throw MapValidator.Error(document,
                    "SpawnManager: gameObjectId не совпадает с компонентом ScriptId");
            }
            MapValidator.RequireOptionalId(document, manager.BluePointId, document.SpawnPoints.Length,
                "SpawnManager bluePointId");
            MapValidator.RequireOptionalId(document, manager.RedPointId, document.SpawnPoints.Length,
                "SpawnManager redPointId");
            MapValidator.RequireOptionalId(document, manager.StaticPointId, document.SpawnPoints.Length,
                "SpawnManager staticPointId");
            for (int i = 0; i < manager.RandomPointIds.Length; i++)
            {
                MapValidator.RequireRange((uint)manager.RandomPointIds[i], document.SpawnPoints.Length,
                    "SpawnManager randomPointIds[" + i + "]");
            }
            for (int i = 0; i < document.SpawnPoints.Length; i++)
            {
                MapSpawnPoint point = document.SpawnPoints[i];
                MapValidator.RequireId(document, point.Id, i, "SPWN point");
                MapComponent pointComponent = MapValidator.RequireComponent(document, point.ScriptId,
                    "SpawnPoint #" + point.Id);
                if (pointComponent.ClassName != "MonoBehaviour251")
                {
                    throw MapValidator.Error(document, "SpawnPoint #" + point.Id + ": скрипт "
                        + pointComponent.ClassName + " вместо MonoBehaviour251");
                }
                MapValidator.RequireGameObject(document, point.GameObjectId, "SpawnPoint #" + point.Id);
                if (pointComponent.GameObjectId != point.GameObjectId)
                {
                    throw MapValidator.Error(document, "SpawnPoint #" + point.Id
                        + ": gameObjectId не совпадает с ScriptId");
                }
                if (point.Role < 0 || point.Role > 4)
                {
                    throw MapValidator.Error(document,
                        "SpawnPoint #" + point.Id + ": недопустимая роль " + point.Role);
                }
            }
        }

        public static void ValidateSpawnPoints(MapDocument document)
        {
            MapSpawnManager manager = document.SpawnManagers[0];
            int pointCount = document.SpawnPoints.Length;
            int[] expectedRole = new int[pointCount + 1];
            int[] expectedRandomIndex = new int[pointCount + 1];
            bool referenceMissing = AssignSpawnReference(document, expectedRole, expectedRandomIndex,
                manager.BluePointId, 1, 0, "Blue");
            referenceMissing |= AssignSpawnReference(document, expectedRole, expectedRandomIndex,
                manager.RedPointId, 2, 0, "Red");
            referenceMissing |= AssignSpawnReference(document, expectedRole, expectedRandomIndex,
                manager.StaticPointId, 3, 0, "StaticPoint");
            for (int i = 0; i < manager.RandomPointIds.Length; i++)
            {
                referenceMissing |= AssignSpawnReference(document, expectedRole, expectedRandomIndex,
                    manager.RandomPointIds[i], 4, i + 1, "Random[" + (i + 1) + "]");
            }
            if (referenceMissing)
            {
                document.Anomalies.Add(new MapAnomaly("SpawnManagerMissingPoint",
                    "SpawnManager содержит пустую ссылку на точку спавна"));
            }
            bool anyRandom = false;
            for (int i = 0; i < expectedRole.Length; i++)
            {
                if (expectedRole[i] == 4)
                {
                    anyRandom = true;
                    break;
                }
            }
            if (!anyRandom)
            {
                document.Anomalies.Add(new MapAnomaly("SpawnManagerNoRandom",
                    "SpawnManager не ссылается на Random-точки"));
            }
            for (int i = 0; i < pointCount; i++)
            {
                MapSpawnPoint point = document.SpawnPoints[i];
                ValidateSpawnPoint(document, point, expectedRole[point.Id], expectedRandomIndex[point.Id]);
            }
            ValidateTeamSpawnCoincidence(document, manager);
        }

        private static bool AssignSpawnReference(
            MapDocument document, int[] expectedRole, int[] expectedRandomIndex,
            int pointId, int role, int randomIndex, string label)
        {
            if (pointId == 0)
            {
                return true;
            }
            if (expectedRole[pointId] != 0)
            {
                document.Anomalies.Add(new MapAnomaly("SpawnPointReused",
                    "точка спавна #" + pointId + " повторно используется для " + label));
                return false;
            }
            expectedRole[pointId] = role;
            expectedRandomIndex[pointId] = randomIndex;
            return false;
        }

        private static void ValidateSpawnPoint(
            MapDocument document, MapSpawnPoint point, int expectedRole, int expectedRandomIndex)
        {
            ValidateSpawnFlags(document, point);
            MapSpawnProblem problems = MapSpawnProblem.None;
            bool finite = point.WorldPosition.IsFinite && point.WorldRotation.IsFinite
                && point.EulerAngles.IsFinite && point.LocalScale.IsFinite;
            if (!finite)
            {
                problems |= MapSpawnProblem.NonFinite;
                document.Anomalies.Add(new MapAnomaly("SpawnNonFinite",
                    "точка спавна #" + point.Id + " содержит NaN/Inf"));
            }
            else if (point.WorldPosition.IsZero)
            {
                problems |= MapSpawnProblem.ZeroPosition;
                document.Anomalies.Add(new MapAnomaly("SpawnZeroPosition",
                    "точка спавна #" + point.Id + " (роль " + point.Role + ") в (0,0,0)"));
            }
            if (expectedRole == 0)
            {
                problems |= MapSpawnProblem.UnreferencedByManager;
                document.Anomalies.Add(new MapAnomaly("SpawnPointUnreferenced",
                    "точка спавна #" + point.Id + " не используется SpawnManager"));
            }
            else if (point.Role != expectedRole || point.RandomIndex != expectedRandomIndex)
            {
                problems |= MapSpawnProblem.RoleIndexMismatch;
                document.Anomalies.Add(new MapAnomaly("SpawnRoleMismatch",
                    "точка спавна #" + point.Id + ": роль " + point.Role + "/индекс " + point.RandomIndex
                    + " не совпадает со ссылкой SpawnManager (" + expectedRole + "/" + expectedRandomIndex + ")"));
            }
            point.Problems = problems;
        }

        private static void ValidateSpawnFlags(MapDocument document, MapSpawnPoint point)
        {
            bool finite = point.WorldPosition.IsFinite;
            bool zero = finite && point.WorldPosition.IsZero;
            bool flagFinite = point.PositionFinite;
            bool flagZero = (point.Flags & MapSpawnPointFlags.PositionZero) != 0;
            if (flagFinite != finite || flagZero != zero)
            {
                throw MapValidator.Error(document, "SpawnPoint #" + point.Id + ": флаги positionZero/positionFinite "
                    + "не совпадают с координатами " + point.WorldPosition);
            }
        }

        private static void ValidateTeamSpawnCoincidence(MapDocument document, MapSpawnManager manager)
        {
            MapSpawnPoint blue = document.FindSpawnPoint(manager.BluePointId);
            MapSpawnPoint red = document.FindSpawnPoint(manager.RedPointId);
            if (blue == null || red == null || !blue.WorldPosition.IsFinite || !red.WorldPosition.IsFinite)
            {
                return;
            }
            if (blue.WorldPosition.DistanceTo(red.WorldPosition) > TeamSpawnCoincidenceDistance)
            {
                return;
            }
            blue.Problems |= MapSpawnProblem.CoincidesWithOppositeTeam;
            red.Problems |= MapSpawnProblem.CoincidesWithOppositeTeam;
            document.Anomalies.Add(new MapAnomaly("SpawnBlueRedCoincide",
                "точки Blue #" + blue.Id + " и Red #" + red.Id + " совпадают в " + blue.WorldPosition));
        }

        public static void ValidateMissingMeshes(MapDocument document)
        {
            List<string> missingIds = new List<string>();
            for (int i = 0; i < document.MeshColliders.Length; i++)
            {
                MapMeshCollider collider = document.MeshColliders[i];
                bool flagMissing = (collider.Flags & MapMeshColliderFlags.MissingMesh) != 0;
                bool indexMissing = collider.MeshIndex == 0;
                if (!flagMissing && !indexMissing)
                {
                    continue;
                }
                missingIds.Add("#" + collider.Id);
                if (flagMissing != indexMissing)
                {
                    document.Anomalies.Add(new MapAnomaly("MeshMissingFlagMismatch",
                        "MeshCollider #" + collider.Id + ": meshIndex=" + collider.MeshIndex
                        + ", флаг missingMesh=" + flagMissing));
                }
            }
            if (missingIds.Count > 0)
            {
                document.Anomalies.Add(new MapAnomaly("MeshMissing",
                    "MeshCollider без меша (" + missingIds.Count + "): " + string.Join(", ", missingIds)));
            }
        }

        public static void ValidateModeObjectModes(MapDocument document)
        {
            int[] mapModes = document.Meta.Modes ?? Array.Empty<int>();
            uint mapModeMask = 0;
            for (int i = 0; i < mapModes.Length; i++)
            {
                int mode = mapModes[i];
                if (mode >= 0 && mode < 32)
                {
                    mapModeMask |= 1u << mode;
                }
            }
            for (int i = 0; i < document.ModeObjects.Length; i++)
            {
                MapModeObject modeObject = document.ModeObjects[i];
                if (!IsExpectedModeMask(modeObject.Kind, modeObject.RequiredModeMask))
                {
                    document.Anomalies.Add(new MapAnomaly("ModeObjectMaskUnexpected",
                        "Mode Object #" + modeObject.Id + " (" + modeObject.Kind + "): маска 0x"
                        + modeObject.RequiredModeMask.ToString("X") + " вместо "
                        + DescribeExpectedMask(modeObject.Kind)));
                }
                if (mapModes.Length > 0 && (modeObject.RequiredModeMask & mapModeMask) == 0)
                {
                    document.Anomalies.Add(new MapAnomaly("ModeObjectModeNotInMapModes",
                        "Mode Object #" + modeObject.Id + " (" + modeObject.Kind + ") требует режим(ы) 0x"
                        + modeObject.RequiredModeMask.ToString("X") + ", а карта по SceneManager играется в 0x"
                        + mapModeMask.ToString("X")));
                }
            }
            if (mapModes.Length == 0)
            {
                return;
            }
            bool[] seen = new bool[32];
            for (int i = 0; i < mapModes.Length; i++)
            {
                int mode = mapModes[i];
                if (mode < 0 || mode >= 32 || seen[mode])
                {
                    continue;
                }
                seen[mode] = true;
                string requiredKind = RequiredWrapperForMode(mode);
                if (requiredKind == null)
                {
                    continue;
                }
                if (!HasModeObjectForMode(document.ModeObjects, mode))
                {
                    document.Anomalies.Add(new MapAnomaly("ModeObjectMissingForMode",
                        "у карты в режимах есть " + mode + " (" + requiredKind
                        + "), но соответствующей Mode Object-обёртки нет"));
                }
            }
        }

        private static bool IsExpectedModeMask(int kind, uint mask)
        {
            switch (kind)
            {
                case 177:
                    return mask == MaskZombie || mask == MaskOnly;
                case 233:
                    return mask == MaskBomb;
                case 56:
                    return mask == MaskEscort;
                case 355:
                    return mask == MaskMurder;
                default:
                    return false;
            }
        }

        private static string DescribeExpectedMask(int kind)
        {
            if (kind == 177)
            {
                return "0x80 (Zombie) или 0x1000 (Only)";
            }
            return "0x" + ExpectedModeMask(kind).ToString("X");
        }

        private static uint ExpectedModeMask(int kind)
        {
            switch (kind)
            {
                case 233:
                    return MaskBomb;
                case 56:
                    return MaskEscort;
                case 355:
                    return MaskMurder;
                default:
                    return 0;
            }
        }

        private static string RequiredWrapperForMode(int mode)
        {
            switch (mode)
            {
                case 7:
                    return "MonoBehaviour177 (Zombie)";
                case 12:
                    return "MonoBehaviour177 (Only)";
                case 16:
                case 19:
                    return "MonoBehaviour233 (Bomb/Bomb2)";
                case 21:
                    return "MonoBehaviour355 (Murder)";
                case 22:
                    return "MonoBehaviour056 (Escort)";
                default:
                    return null;
            }
        }

        private static bool HasModeObjectForMode(MapModeObject[] modeObjects, int mode)
        {
            for (int i = 0; i < modeObjects.Length; i++)
            {
                if (modeObjects[i].RequiresMode(mode))
                {
                    return true;
                }
            }
            return false;
        }
    }
}
