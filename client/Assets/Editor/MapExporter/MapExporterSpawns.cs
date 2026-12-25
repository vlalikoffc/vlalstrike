using System;
using System.Collections.Generic;
using UnityEngine;

public static class MapExporterSpawns
{
    public static void Collect(MapSceneContext ctx)
    {
        Dictionary<int, int> pointIdByScript = new Dictionary<int, int>();
        CollectPoints(ctx, pointIdByScript);
        List<MapComponentData> managers = FindManagers(ctx.Build.Components);
        if (managers.Count != 1)
        {
            throw new InvalidOperationException(ctx.Build.SceneName + ": SpawnManager (MonoBehaviour044) должен быть один, найдено "
                + managers.Count);
        }
        for (int i = 0; i < managers.Count; i++)
        {
            MapSpawnManagerData manager = BuildManager(managers[i], pointIdByScript);
            ctx.Build.SpawnManagers.Add(manager);
            AssignRoles(ctx.Build.SpawnPoints, manager);
        }
    }

    private static List<MapComponentData> FindManagers(List<MapComponentData> components)
    {
        List<MapComponentData> managers = new List<MapComponentData>();
        for (int i = 0; i < components.Count; i++)
        {
            if (components[i].ClassName == "MonoBehaviour044")
            {
                managers.Add(components[i]);
            }
        }
        return managers;
    }

    private static void CollectPoints(MapSceneContext ctx, Dictionary<int, int> pointIdByScript)
    {
        List<MapComponentData> components = ctx.Build.Components;
        for (int i = 0; i < components.Count; i++)
        {
            MapComponentData component = components[i];
            if (component.ClassName != "MonoBehaviour251")
            {
                continue;
            }
            MapSpawnPointData point = new MapSpawnPointData();
            point.Id = ctx.Build.SpawnPoints.Count + 1;
            point.ScriptId = component.Id;
            point.GameObjectId = component.GameObjectId;
            GameObject owner = ctx.IncludedGameObjects[component.GameObjectId - 1];
            Transform transform = owner.transform;
            point.WorldPos = transform.position;
            point.WorldRot = transform.rotation;
            point.EulerAngles = transform.eulerAngles;
            point.LocalScale = transform.localScale;
            bool finite = IsFinite(point.WorldPos);
            bool zero = finite && point.WorldPos.x == 0f && point.WorldPos.y == 0f && point.WorldPos.z == 0f;
            uint flags = 0;
            if (zero) flags |= MapFlags.SpawnZero;
            if (owner.activeInHierarchy) flags |= MapFlags.SpawnActive;
            if (finite) flags |= MapFlags.SpawnFinite;
            point.Flags = flags;
            ctx.Build.SpawnPoints.Add(point);
            pointIdByScript[component.Id] = point.Id;
        }
    }

    private static MapSpawnManagerData BuildManager(MapComponentData component, Dictionary<int, int> pointIdByScript)
    {
        MapSpawnManagerData manager = new MapSpawnManagerData();
        manager.ScriptId = component.Id;
        manager.GameObjectId = component.GameObjectId;
        bool missing = false;
        manager.BluePointId = ReadPointField(component.Fields, "monoBehaviour251_1", pointIdByScript, ref missing);
        manager.RedPointId = ReadPointField(component.Fields, "monoBehaviour251_2", pointIdByScript, ref missing);
        manager.StaticPointId = ReadPointField(component.Fields, "monoBehaviour251_3", pointIdByScript, ref missing);
        ReadRandomField(component.Fields, "arrayOfMonoBehaviour251_1", pointIdByScript, manager.RandomPointIds, ref missing);
        manager.MissingReference = missing;
        return manager;
    }

    private static int ReadPointField(List<MapFieldData> fields, string name,
        Dictionary<int, int> pointIdByScript, ref bool missing)
    {
        MapFieldData field = MapFieldLookup.Find(fields, name);
        if (field == null || field.Value == null || field.Value.Type != 6)
        {
            missing = true;
            return 0;
        }
        int pointId;
        if (TryPointId(field.Value.Ref, pointIdByScript, out pointId))
        {
            return pointId;
        }
        missing = true;
        return 0;
    }

    private static void ReadRandomField(List<MapFieldData> fields, string name,
        Dictionary<int, int> pointIdByScript, List<int> pointIds, ref bool missing)
    {
        MapFieldData field = MapFieldLookup.Find(fields, name);
        if (field == null || field.Value == null || field.Value.Type != 7 || field.Value.Items == null)
        {
            missing = true;
            return;
        }
        for (int i = 0; i < field.Value.Items.Count; i++)
        {
            MapValueData item = field.Value.Items[i];
            int pointId;
            if (item.Type == 6 && TryPointId(item.Ref, pointIdByScript, out pointId))
            {
                pointIds.Add(pointId);
            }
            else
            {
                missing = true;
            }
        }
    }

    private static bool TryPointId(MapRefData reference, Dictionary<int, int> pointIdByScript, out int pointId)
    {
        pointId = 0;
        if (reference == null || reference.Kind != 2 || reference.TypeName != "MonoBehaviour251")
        {
            return false;
        }
        return pointIdByScript.TryGetValue((int)reference.Id, out pointId);
    }

    private static void AssignRoles(List<MapSpawnPointData> points, MapSpawnManagerData manager)
    {
        AssignRole(points, manager.BluePointId, 1, 0);
        AssignRole(points, manager.RedPointId, 2, 0);
        AssignRole(points, manager.StaticPointId, 3, 0);
        for (int i = 0; i < manager.RandomPointIds.Count; i++)
        {
            AssignRole(points, manager.RandomPointIds[i], 4, i + 1);
        }
    }

    private static void AssignRole(List<MapSpawnPointData> points, int pointId, int role, int randomIndex)
    {
        if (pointId < 1 || pointId > points.Count)
        {
            return;
        }
        MapSpawnPointData point = points[pointId - 1];
        if (point.Role != 0)
        {
            return;
        }
        point.Role = role;
        point.RandomIndex = randomIndex;
    }

    private static bool IsFinite(Vector3 value)
    {
        return !float.IsNaN(value.x) && !float.IsInfinity(value.x)
            && !float.IsNaN(value.y) && !float.IsInfinity(value.y)
            && !float.IsNaN(value.z) && !float.IsInfinity(value.z);
    }
}
