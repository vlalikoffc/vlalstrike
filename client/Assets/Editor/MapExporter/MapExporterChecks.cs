using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public static class MapExporterChecks
{
    private const float TeamSpawnCoincidenceDistance = 0.01f;

    public static void Run(MapSceneBuild build)
    {
        build.Anomalies.Clear();
        CheckModeObjects(build);
        CheckMeshes(build);
        CheckSpawns(build);
        ComputeCounts(build);
    }

    private static void CheckModeObjects(MapSceneBuild build)
    {
        uint mapMask = 0;
        for (int i = 0; i < build.Modes.Length; i++)
        {
            int mode = build.Modes[i];
            if (mode >= 0 && mode < 32)
            {
                mapMask |= 1u << mode;
            }
        }
        for (int i = 0; i < build.ModeObjects.Count; i++)
        {
            MapModeObjectData modeObject = build.ModeObjects[i];
            if (!IsExpectedMask(modeObject.Kind, modeObject.RequiredModeMask))
            {
                Add(build, "ModeObjectMaskUnexpected", "Mode Object #" + modeObject.Id + " (" + modeObject.Kind
                    + "): маска 0x" + modeObject.RequiredModeMask.ToString("X") + " вместо "
                    + DescribeExpectedMask(modeObject.Kind));
            }
            if (mapMask != 0 && (modeObject.RequiredModeMask & mapMask) == 0)
            {
                Add(build, "ModeObjectModeNotInMapModes", "Mode Object #" + modeObject.Id + " (" + modeObject.Kind
                    + ") требует режим(ы) 0x" + modeObject.RequiredModeMask.ToString("X")
                    + ", а карта по SceneManager играется в 0x" + mapMask.ToString("X"));
            }
            if ((modeObject.Flags & MapFlags.ModeActive) == 0 || (modeObject.Flags & MapFlags.ModeEnabled) == 0)
            {
                MapHierarchyData go = build.Hierarchy[modeObject.GameObjectId - 1];
                Add(build, "InactiveModeObject", "Mode Object #" + modeObject.Id + " (" + modeObject.Kind + ") на '"
                    + go.Path + "' неактивен (enabled=" + ((modeObject.Flags & MapFlags.ModeEnabled) != 0)
                    + ", activeInHierarchy=" + ((modeObject.Flags & MapFlags.ModeActive) != 0) + ")");
            }
        }
        CheckMissingModeObjects(build);
    }

    private static void CheckMissingModeObjects(MapSceneBuild build)
    {
        HashSet<int> seenModes = new HashSet<int>();
        for (int i = 0; i < build.Modes.Length; i++)
        {
            int mode = build.Modes[i];
            if (!seenModes.Add(mode))
            {
                continue;
            }
            string required = RequiredWrapper(mode);
            if (required == null)
            {
                continue;
            }
            bool found = false;
            for (int m = 0; m < build.ModeObjects.Count; m++)
            {
                MapModeObjectData item = build.ModeObjects[m];
                if (mode >= 0 && mode < 32 && (item.RequiredModeMask & (1u << mode)) != 0)
                {
                    found = true;
                    break;
                }
            }
            if (!found)
            {
                Add(build, "ModeObjectMissingForMode", "у карты в режимах есть " + mode + " (" + required
                    + "), но соответствующей Mode Object-обёртки нет");
            }
        }
    }

    private static bool IsExpectedMask(int kind, uint mask)
    {
        switch (kind)
        {
            case 177:
                return mask == (1u << 7) || mask == (1u << 12);
            case 233:
                return mask == ((1u << 16) | (1u << 19));
            case 56:
                return mask == (1u << 22);
            case 355:
                return mask == (1u << 21);
            default:
                return false;
        }
    }

    private static string DescribeExpectedMask(int kind)
    {
        switch (kind)
        {
            case 177: return "0x80 (Zombie) или 0x1000 (Only)";
            case 233: return "0x90000 (Bomb/Bomb2)";
            case 56: return "0x400000 (Escort)";
            case 355: return "0x200000 (Murder)";
            default: return "неизвестной маске";
        }
    }

    private static string RequiredWrapper(int mode)
    {
        switch (mode)
        {
            case 7: return "MonoBehaviour177 (Zombie)";
            case 12: return "MonoBehaviour177 (Only)";
            case 16:
            case 19: return "MonoBehaviour233 (Bomb/Bomb2)";
            case 21: return "MonoBehaviour355 (Murder)";
            case 22: return "MonoBehaviour056 (Escort)";
            default: return null;
        }
    }

    private static void CheckMeshes(MapSceneBuild build)
    {
        List<string> missing = new List<string>();
        for (int i = 0; i < build.MeshColliders.Count; i++)
        {
            MapMeshColliderData collider = build.MeshColliders[i];
            if ((collider.Flags & MapFlags.MeshMissing) != 0 || collider.MeshIndex == 0)
            {
                missing.Add("#" + collider.Id + " (fileId " + collider.FileId + ")");
            }
        }
        if (missing.Count > 0)
        {
            Add(build, "MeshMissing", "MeshCollider без меша (" + missing.Count + "): " + string.Join(", ", missing));
        }
    }

    private static void CheckSpawns(MapSceneBuild build)
    {
        Dictionary<int, string> references = new Dictionary<int, string>();
        for (int i = 0; i < build.SpawnManagers.Count; i++)
        {
            MapSpawnManagerData manager = build.SpawnManagers[i];
            if (manager.MissingReference)
            {
                Add(build, "SpawnManagerMissingPoint", "SpawnManager содержит пустую ссылку на точку спавна");
            }
            TrackReference(build, references, manager.BluePointId, "Blue");
            TrackReference(build, references, manager.RedPointId, "Red");
            TrackReference(build, references, manager.StaticPointId, "StaticPoint");
            for (int r = 0; r < manager.RandomPointIds.Count; r++)
            {
                TrackReference(build, references, manager.RandomPointIds[r], "Random[" + (r + 1) + "]");
            }
            CheckTeamCoincidence(build, manager);
        }
        bool hasRandom = false;
        for (int i = 0; i < build.SpawnPoints.Count; i++)
        {
            MapSpawnPointData point = build.SpawnPoints[i];
            if (point.Role == 4)
            {
                hasRandom = true;
            }
            CheckPoint(build, point);
        }
        if (!hasRandom)
        {
            Add(build, "SpawnManagerNoRandom", "SpawnManager не ссылается на Random-точки");
        }
    }

    private static void TrackReference(MapSceneBuild build, Dictionary<int, string> references, int pointId, string label)
    {
        if (pointId == 0)
        {
            return;
        }
        if (references.ContainsKey(pointId))
        {
            Add(build, "SpawnPointReused", "точка спавна #" + pointId + " повторно используется для " + label);
            return;
        }
        references[pointId] = label;
    }

    private static void CheckTeamCoincidence(MapSceneBuild build, MapSpawnManagerData manager)
    {
        if (manager.BluePointId < 1 || manager.BluePointId > build.SpawnPoints.Count
            || manager.RedPointId < 1 || manager.RedPointId > build.SpawnPoints.Count)
        {
            return;
        }
        MapSpawnPointData blue = build.SpawnPoints[manager.BluePointId - 1];
        MapSpawnPointData red = build.SpawnPoints[manager.RedPointId - 1];
        if (!IsFinite(blue.WorldPos) || !IsFinite(red.WorldPos))
        {
            return;
        }
        float dx = blue.WorldPos.x - red.WorldPos.x;
        float dy = blue.WorldPos.y - red.WorldPos.y;
        float dz = blue.WorldPos.z - red.WorldPos.z;
        if (Math.Sqrt(dx * dx + dy * dy + dz * dz) > TeamSpawnCoincidenceDistance)
        {
            return;
        }
        Add(build, "SpawnBlueRedCoincide", "точки Blue #" + blue.Id + " и Red #" + red.Id + " совпадают в ("
            + blue.WorldPos.x.ToString("R") + "; " + blue.WorldPos.y.ToString("R") + "; "
            + blue.WorldPos.z.ToString("R") + ")");
    }

    private static void CheckPoint(MapSceneBuild build, MapSpawnPointData point)
    {
        bool allFinite = IsFinite(point.WorldPos) && IsFinite(point.WorldRot)
            && IsFinite(point.EulerAngles) && IsFinite(point.LocalScale);
        if (!allFinite)
        {
            Add(build, "SpawnNonFinite", "точка спавна #" + point.Id + " содержит NaN/Inf");
        }
        else if (point.WorldPos.x == 0f && point.WorldPos.y == 0f && point.WorldPos.z == 0f)
        {
            Add(build, "SpawnZeroPosition", "точка спавна #" + point.Id + " (роль " + point.Role + ") в (0,0,0)");
        }
        if (point.Role == 0)
        {
            Add(build, "SpawnPointUnreferenced", "точка спавна #" + point.Id + " не используется SpawnManager");
        }
    }

    public static void ComputeCounts(MapSceneBuild build)
    {
        MapCountsData counts = new MapCountsData();
        counts.GameObjects = build.Hierarchy.Count;
        counts.BoxColliders = build.Boxes.Count;
        for (int i = 0; i < build.Boxes.Count; i++)
        {
            if ((build.Boxes[i].Flags & MapFlags.BoxTrigger) != 0) counts.BoxTrigger++;
            else counts.BoxSolid++;
        }
        counts.MeshColliders = build.MeshColliders.Count;
        for (int i = 0; i < build.MeshColliders.Count; i++)
        {
            MapMeshColliderData collider = build.MeshColliders[i];
            if ((collider.Flags & MapFlags.MeshTrigger) != 0) counts.MeshTrigger++;
            else counts.MeshSolid++;
            if ((collider.Flags & MapFlags.MeshConvex) != 0) counts.MeshConvex++;
            if ((collider.Flags & MapFlags.MeshMissing) != 0 || collider.MeshIndex == 0)
            {
                counts.MeshMissing++;
                continue;
            }
            MapMeshData mesh = build.Meshes[collider.MeshIndex - 1];
            counts.Vertices += mesh.VertexCount;
            counts.Triangles += mesh.IndexCount / 3;
        }
        counts.UniqueMeshes = build.Meshes.Count;
        counts.Rigidbodies = build.Rigidbodies.Count;
        counts.SpawnManagers = build.SpawnManagers.Count;
        counts.SpawnPoints = build.SpawnPoints.Count;
        counts.ModeObjects = build.ModeObjects.Count;
        for (int i = 0; i < build.ModeObjects.Count; i++)
        {
            switch (build.ModeObjects[i].Kind)
            {
                case 177: counts.ModeObjects177++; break;
                case 233: counts.ModeObjects233++; break;
                case 56: counts.ModeObjects056++; break;
                case 355: counts.ModeObjects355++; break;
            }
        }
        counts.MonoBehaviours = build.Components.Count;
        counts.UnityEventCalls = build.EventCalls.Count;
        build.Counts = counts;
    }

    public static List<MapAnomalyData> Aggregate(List<MapAnomalyData> anomalies)
    {
        Dictionary<string, List<string>> byCode = new Dictionary<string, List<string>>(StringComparer.Ordinal);
        for (int i = 0; i < anomalies.Count; i++)
        {
            List<string> details;
            if (!byCode.TryGetValue(anomalies[i].Code, out details))
            {
                details = new List<string>();
                byCode[anomalies[i].Code] = details;
            }
            if (!details.Contains(anomalies[i].Detail))
            {
                details.Add(anomalies[i].Detail);
            }
        }
        List<string> codes = new List<string>(byCode.Keys);
        codes.Sort(StringComparer.Ordinal);
        List<MapAnomalyData> result = new List<MapAnomalyData>();
        for (int i = 0; i < codes.Count; i++)
        {
            MapAnomalyData item = new MapAnomalyData();
            item.Code = codes[i];
            item.Detail = string.Join("; ", byCode[codes[i]]);
            result.Add(item);
        }
        return result;
    }

    public static List<string> BuildFlags(List<MapAnomalyData> aggregated)
    {
        List<string> flags = new List<string>();
        for (int i = 0; i < aggregated.Count; i++)
        {
            flags.Add(aggregated[i].Code);
        }
        return flags;
    }

    public static List<string> BuildWarnings(List<MapAnomalyData> aggregated)
    {
        List<string> warnings = new List<string>();
        for (int i = 0; i < aggregated.Count; i++)
        {
            warnings.Add(aggregated[i].Code + ": " + aggregated[i].Detail);
        }
        return warnings;
    }

    private static void Add(MapSceneBuild build, string code, string detail)
    {
        MapAnomalyData anomaly = new MapAnomalyData();
        anomaly.Code = code;
        anomaly.Detail = detail;
        build.Anomalies.Add(anomaly);
    }

    private static bool IsFinite(Vector3 value)
    {
        return IsFinite(value.x) && IsFinite(value.y) && IsFinite(value.z);
    }

    private static bool IsFinite(Quaternion value)
    {
        return IsFinite(value.x) && IsFinite(value.y) && IsFinite(value.z) && IsFinite(value.w);
    }

    private static bool IsFinite(float value)
    {
        return !float.IsNaN(value) && !float.IsInfinity(value);
    }

    public static bool LogReferenceTotals(MapCountsData t, int sceneCount)
    {
        StringBuilder report = new StringBuilder();
        bool allOk = true;
        allOk &= Check(report, "scenes", sceneCount, 70);
        allOk &= Check(report, "gameObjects", t.GameObjects, 16890);
        allOk &= Check(report, "boxColliders", t.BoxColliders, 8674);
        allOk &= Check(report, "boxSolid", t.BoxSolid, 6456);
        allOk &= Check(report, "boxTrigger", t.BoxTrigger, 2218);
        allOk &= Check(report, "meshColliders", t.MeshColliders, 1426);
        allOk &= Check(report, "meshSolid", t.MeshSolid, 1372);
        allOk &= Check(report, "meshTrigger", t.MeshTrigger, 54);
        allOk &= Check(report, "meshConvex", t.MeshConvex, 16);
        allOk &= Check(report, "meshMissing", t.MeshMissing, 2);
        allOk &= Check(report, "triangles", t.Triangles, 107424);
        allOk &= Check(report, "vertices", t.Vertices, 201149);
        allOk &= Check(report, "uniqueMeshes", t.UniqueMeshes, 1424);
        allOk &= Check(report, "rigidbodies", t.Rigidbodies, 96);
        allOk &= Check(report, "spawnManagers", t.SpawnManagers, 70);
        allOk &= Check(report, "spawnPoints", t.SpawnPoints, 1055);
        allOk &= Check(report, "modeObjects", t.ModeObjects, 26);
        allOk &= Check(report, "modeObjects177", t.ModeObjects177, 4);
        allOk &= Check(report, "modeObjects233", t.ModeObjects233, 10);
        allOk &= Check(report, "modeObjects056", t.ModeObjects056, 6);
        allOk &= Check(report, "modeObjects355", t.ModeObjects355, 6);
        allOk &= Check(report, "monoBehaviours", t.MonoBehaviours, 8337);
        // Разведка A указала 229/237, но сырые YAML всех 70 сцен дают ровно 186 вызовов вне UI-слоя.
        allOk &= Check(report, "unityEventCalls", t.UnityEventCalls, 186);
        Debug.Log("[MAP-EXP] Reference totals:\n" + report + (allOk ? "REFERENCE: OK" : "REFERENCE: MISMATCH"));
        return allOk;
    }

    private static bool Check(StringBuilder report, string name, int actual, int expected)
    {
        bool ok = actual == expected;
        report.Append(ok ? "OK " : "MISMATCH ").Append(name).Append(": actual=").Append(actual)
            .Append(" expected=").Append(expected).Append('\n');
        return ok;
    }
}
