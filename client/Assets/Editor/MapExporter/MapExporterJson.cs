using System.Collections.Generic;

public static class MapExporterJson
{
    public static string BuildMeta(MapSceneBuild build, List<string> warnings, List<string> missingRefs)
    {
        MapJsonWriter w = new MapJsonWriter();
        w.StartObject();
        w.Name("sceneName").String(build.SceneName);
        w.Name("scenePath").String(build.ScenePath);
        w.Name("modes");
        WriteIntArray(w, build.Modes);
        w.Name("buildSettingsEnabled").Bool(build.BuildSettingsEnabled);
        w.Name("counts").StartObject();
        WriteCounts(w, build.Counts);
        w.EndObject();
        w.Name("modeControllers");
        WriteStringArray(w, build.ModeControllers);
        w.Name("warnings");
        WriteStringArray(w, warnings);
        w.Name("missingRefs");
        WriteStringArray(w, missingRefs);
        w.EndObject();
        return w.ToString();
    }

    public static void WriteCounts(MapJsonWriter w, MapCountsData c)
    {
        w.Name("gameObjects").Number(c.GameObjects);
        w.Name("boxColliders").Number(c.BoxColliders);
        w.Name("boxSolid").Number(c.BoxSolid);
        w.Name("boxTrigger").Number(c.BoxTrigger);
        w.Name("meshColliders").Number(c.MeshColliders);
        w.Name("meshSolid").Number(c.MeshSolid);
        w.Name("meshTrigger").Number(c.MeshTrigger);
        w.Name("meshConvex").Number(c.MeshConvex);
        w.Name("meshMissing").Number(c.MeshMissing);
        w.Name("triangles").Number(c.Triangles);
        w.Name("vertices").Number(c.Vertices);
        w.Name("uniqueMeshes").Number(c.UniqueMeshes);
        w.Name("rigidbodies").Number(c.Rigidbodies);
        w.Name("spawnManagers").Number(c.SpawnManagers);
        w.Name("spawnPoints").Number(c.SpawnPoints);
        w.Name("modeObjects").Number(c.ModeObjects);
        w.Name("modeObjectsByKind").StartObject();
        w.Name("177").Number(c.ModeObjects177);
        w.Name("233").Number(c.ModeObjects233);
        w.Name("056").Number(c.ModeObjects056);
        w.Name("355").Number(c.ModeObjects355);
        w.EndObject();
        w.Name("monoBehaviours").Number(c.MonoBehaviours);
        w.Name("unityEventCalls").Number(c.UnityEventCalls);
    }

    public static string BuildManifest(List<MapSceneSummary> maps)
    {
        MapCountsData totals = SumCounts(maps);
        MapJsonWriter w = new MapJsonWriter();
        w.StartObject();
        w.Name("formatVersion").Number(1);
        w.Name("gameVersion").String("6.1.4");
        w.Name("bsmapMagic").String("BSMAP001");
        w.Name("mapCount").Number(maps.Count);
        w.Name("totals").StartObject();
        WriteCounts(w, totals);
        w.EndObject();
        w.Name("maps").StartArray();
        for (int i = 0; i < maps.Count; i++)
        {
            WriteManifestMap(w, maps[i]);
        }
        w.EndArray();
        w.EndObject();
        return w.ToString();
    }

    private static void WriteManifestMap(MapJsonWriter w, MapSceneSummary map)
    {
        w.StartObject();
        w.Name("id").String(map.Id);
        w.Name("name").String(map.Name);
        w.Name("scene").String(map.ScenePath);
        w.Name("file").String(map.FileName);
        w.Name("sizeBytes").Number(map.SizeBytes);
        w.Name("fileSha256").String(map.FileSha256);
        w.Name("sceneSha256").String(map.SceneSha256);
        w.Name("payloadSha256").String(map.PayloadSha256);
        w.Name("modes");
        WriteIntArray(w, map.Modes);
        w.Name("counts").StartObject();
        WriteCounts(w, map.Counts);
        w.EndObject();
        w.Name("modeControllers");
        WriteStringArray(w, map.ModeControllers);
        w.Name("modeObjects").StartArray();
        for (int i = 0; i < map.ModeObjects.Count; i++)
        {
            WriteModeObject(w, map.ModeObjects[i]);
        }
        w.EndArray();
        w.Name("flags");
        WriteStringArray(w, map.Flags);
        w.Name("warnings");
        WriteStringArray(w, map.Warnings);
        w.EndObject();
    }

    public static void WriteModeObject(MapJsonWriter w, MapModeObjectData item)
    {
        w.StartObject();
        w.Name("id").Number(item.Id);
        w.Name("scriptId").Number(item.ScriptId);
        w.Name("gameObjectId").Number(item.GameObjectId);
        w.Name("kind").Number(item.Kind);
        w.Name("requiredModeMask").Number((long)item.RequiredModeMask);
        w.Name("requiredModes").StartArray();
        for (int bit = 0; bit < 32; bit++)
        {
            if ((item.RequiredModeMask & (1u << bit)) != 0)
            {
                w.Number(bit);
            }
        }
        w.EndArray();
        w.Name("enabled").Bool((item.Flags & MapFlags.ModeEnabled) != 0);
        w.Name("activeInHierarchy").Bool((item.Flags & MapFlags.ModeActive) != 0);
        w.Name("childGoIds");
        WriteIntList(w, item.ChildGoIds);
        w.Name("references").StartArray();
        for (int i = 0; i < item.References.Count; i++)
        {
            MapNamedRefData reference = item.References[i];
            w.StartObject();
            w.Name("field").String(reference.FieldName);
            w.Name("kind").Number(reference.Ref.Kind);
            w.Name("id").Number((long)reference.Ref.Id);
            w.Name("fileId").Number((long)reference.Ref.FileId);
            w.Name("type").String(reference.Ref.TypeName);
            w.Name("guid").String(reference.Ref.Guid);
            w.EndObject();
        }
        w.EndArray();
        w.EndObject();
    }

    public static void WriteIntArray(MapJsonWriter w, int[] values)
    {
        w.StartArray();
        if (values != null)
        {
            for (int i = 0; i < values.Length; i++)
            {
                w.Number(values[i]);
            }
        }
        w.EndArray();
    }

    public static void WriteIntList(MapJsonWriter w, List<int> values)
    {
        w.StartArray();
        if (values != null)
        {
            for (int i = 0; i < values.Count; i++)
            {
                w.Number(values[i]);
            }
        }
        w.EndArray();
    }

    public static void WriteStringArray(MapJsonWriter w, List<string> values)
    {
        w.StartArray();
        if (values != null)
        {
            for (int i = 0; i < values.Count; i++)
            {
                w.String(values[i]);
            }
        }
        w.EndArray();
    }

    public static MapCountsData SumCounts(List<MapSceneSummary> maps)
    {
        MapCountsData totals = new MapCountsData();
        for (int i = 0; i < maps.Count; i++)
        {
            AddCounts(totals, maps[i].Counts);
        }
        return totals;
    }

    private static void AddCounts(MapCountsData t, MapCountsData c)
    {
        t.GameObjects += c.GameObjects;
        t.BoxColliders += c.BoxColliders;
        t.BoxSolid += c.BoxSolid;
        t.BoxTrigger += c.BoxTrigger;
        t.MeshColliders += c.MeshColliders;
        t.MeshSolid += c.MeshSolid;
        t.MeshTrigger += c.MeshTrigger;
        t.MeshConvex += c.MeshConvex;
        t.MeshMissing += c.MeshMissing;
        t.Triangles += c.Triangles;
        t.Vertices += c.Vertices;
        t.UniqueMeshes += c.UniqueMeshes;
        t.Rigidbodies += c.Rigidbodies;
        t.SpawnManagers += c.SpawnManagers;
        t.SpawnPoints += c.SpawnPoints;
        t.ModeObjects += c.ModeObjects;
        t.ModeObjects177 += c.ModeObjects177;
        t.ModeObjects233 += c.ModeObjects233;
        t.ModeObjects056 += c.ModeObjects056;
        t.ModeObjects355 += c.ModeObjects355;
        t.MonoBehaviours += c.MonoBehaviours;
        t.UnityEventCalls += c.UnityEventCalls;
    }
}
