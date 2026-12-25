using System;
using System.Collections.Generic;
using UnityEngine;

public static class MapExporterVariantsJson
{
    private sealed class ModeSummary
    {
        public MapModeDefinition Mode;
        public List<MapSceneSummary> Maps = new List<MapSceneSummary>();
        public List<string> MissingScenes = new List<string>();
        public int RequiredKind;
        public bool Unused;
        public string Reason;
    }

    public static string Build(List<MapSceneSummary> maps, List<MapModeDefinition> catalog)
    {
        Dictionary<string, MapSceneSummary> byName = IndexByName(maps);
        List<string> names = new List<string>(byName.Keys);
        names.Sort(StringComparer.Ordinal);
        List<ModeSummary> modes = new List<ModeSummary>();
        for (int i = 0; i < catalog.Count; i++)
        {
            modes.Add(ResolveMode(catalog[i], names, byName));
        }
        MapJsonWriter w = new MapJsonWriter();
        w.StartObject();
        w.Name("formatVersion").Number(1);
        w.Name("gameVersion").String("6.1.4");
        w.Name("modeSource").String("decoded Assets/Resources/others/SceneManager.txt (key not stored)");
        w.Name("modes");
        WriteModes(w, modes);
        w.Name("unusedModes");
        WriteUnusedModes(w, modes);
        w.Name("missingScenes");
        WriteMissingScenes(w, modes);
        w.Name("mapVariants");
        WriteMapVariants(w, maps);
        w.Name("anomalies");
        WriteAnomalies(w, maps);
        w.EndObject();
        return w.ToString();
    }

    private static Dictionary<string, MapSceneSummary> IndexByName(List<MapSceneSummary> maps)
    {
        Dictionary<string, MapSceneSummary> byName = new Dictionary<string, MapSceneSummary>(StringComparer.Ordinal);
        for (int i = 0; i < maps.Count; i++)
        {
            if (byName.ContainsKey(maps[i].Name))
            {
                throw new InvalidOperationException("Две сцены с именем " + maps[i].Name);
            }
            byName[maps[i].Name] = maps[i];
        }
        return byName;
    }

    private static ModeSummary ResolveMode(MapModeDefinition mode, List<string> names,
        Dictionary<string, MapSceneSummary> byName)
    {
        ModeSummary summary = new ModeSummary();
        summary.Mode = mode;
        summary.RequiredKind = RequiredKind(mode.Id);
        for (int i = 0; i < mode.Scenes.Count; i++)
        {
            string raw = mode.Scenes[i] ?? string.Empty;
            string resolved = MapExporterModes.ResolveSceneName(raw, names);
            if (resolved == null)
            {
                string missing = raw.Trim();
                if (!summary.MissingScenes.Contains(missing))
                {
                    summary.MissingScenes.Add(missing);
                }
                continue;
            }
            MapSceneSummary map = byName[resolved];
            if (!summary.Maps.Contains(map))
            {
                summary.Maps.Add(map);
            }
        }
        summary.Unused = summary.Maps.Count == 0;
        if (summary.Unused)
        {
            summary.Reason = summary.MissingScenes.Count > 0
                ? "в SceneManager только отсутствующие в 6.1.4 сцены: " + string.Join(", ", summary.MissingScenes)
                : "в SceneManager нет сцен для режима";
        }
        return summary;
    }

    private static void WriteModes(MapJsonWriter w, List<ModeSummary> modes)
    {
        w.StartArray();
        for (int i = 0; i < modes.Count; i++)
        {
            ModeSummary summary = modes[i];
            w.StartObject();
            w.Name("gameMode").Number(summary.Mode.Id);
            w.Name("name").String(summary.Mode.Name);
            w.Name("maps");
            w.StartArray();
            for (int m = 0; m < summary.Maps.Count; m++)
            {
                w.String(summary.Maps[m].Id);
            }
            w.EndArray();
            w.Name("scenes");
            w.StartArray();
            for (int m = 0; m < summary.Maps.Count; m++)
            {
                w.String(summary.Maps[m].Name);
            }
            w.EndArray();
            w.Name("missingScenes");
            MapExporterJson.WriteStringArray(w, summary.MissingScenes);
            w.Name("unused").Bool(summary.Unused);
            w.Name("reason");
            if (summary.Reason == null)
            {
                w.Null();
            }
            else
            {
                w.String(summary.Reason);
            }
            w.Name("requiredModeObjects");
            w.StartArray();
            string wrapper = RequiredWrapperName(summary.RequiredKind);
            if (wrapper != null)
            {
                w.String(wrapper);
            }
            w.EndArray();
            w.Name("audit");
            WriteModeAudit(w, summary);
            w.EndObject();
        }
        w.EndArray();
    }

    private static void WriteModeAudit(MapJsonWriter w, ModeSummary summary)
    {
        List<string> withWrapper = new List<string>();
        List<string> missingWrapper = new List<string>();
        List<string> withAnomalies = new List<string>();
        for (int i = 0; i < summary.Maps.Count; i++)
        {
            MapSceneSummary map = summary.Maps[i];
            if (summary.RequiredKind != 0)
            {
                if (HasWrapper(map, summary.Mode.Id, summary.RequiredKind))
                {
                    withWrapper.Add(map.Id);
                }
                else
                {
                    missingWrapper.Add(map.Id);
                }
            }
            if (map.Anomalies.Count > 0)
            {
                withAnomalies.Add(map.Id);
            }
        }
        w.StartObject();
        w.Name("mapsWithRequiredWrapper");
        MapExporterJson.WriteStringArray(w, withWrapper);
        w.Name("mapsMissingRequiredWrapper");
        MapExporterJson.WriteStringArray(w, missingWrapper);
        w.Name("mapsWithAnomalies");
        MapExporterJson.WriteStringArray(w, withAnomalies);
        w.EndObject();
    }

    private static void WriteUnusedModes(MapJsonWriter w, List<ModeSummary> modes)
    {
        w.StartArray();
        for (int i = 0; i < modes.Count; i++)
        {
            if (!modes[i].Unused)
            {
                continue;
            }
            w.StartObject();
            w.Name("gameMode").Number(modes[i].Mode.Id);
            w.Name("name").String(modes[i].Mode.Name);
            w.Name("reason").String(modes[i].Reason);
            w.EndObject();
        }
        w.EndArray();
    }

    private static void WriteMissingScenes(MapJsonWriter w, List<ModeSummary> modes)
    {
        List<string> order = new List<string>();
        Dictionary<string, List<int>> modesByScene = new Dictionary<string, List<int>>(StringComparer.Ordinal);
        for (int i = 0; i < modes.Count; i++)
        {
            ModeSummary summary = modes[i];
            for (int s = 0; s < summary.MissingScenes.Count; s++)
            {
                string scene = summary.MissingScenes[s];
                List<int> owners;
                if (!modesByScene.TryGetValue(scene, out owners))
                {
                    owners = new List<int>();
                    modesByScene[scene] = owners;
                    order.Add(scene);
                }
                if (!owners.Contains(summary.Mode.Id))
                {
                    owners.Add(summary.Mode.Id);
                }
            }
        }
        w.StartArray();
        for (int i = 0; i < order.Count; i++)
        {
            w.StartObject();
            w.Name("scene").String(order[i]);
            w.Name("modes");
            w.StartArray();
            List<int> owners = modesByScene[order[i]];
            for (int m = 0; m < owners.Count; m++)
            {
                w.Number(owners[m]);
            }
            w.EndArray();
            w.Name("unused").Bool(true);
            w.EndObject();
        }
        w.EndArray();
    }

    private static void WriteMapVariants(MapJsonWriter w, List<MapSceneSummary> maps)
    {
        w.StartArray();
        for (int i = 0; i < maps.Count; i++)
        {
            MapSceneSummary map = maps[i];
            w.StartObject();
            w.Name("id").String(map.Id);
            w.Name("name").String(map.Name);
            w.Name("scene").String(map.ScenePath);
            w.Name("modes");
            MapExporterJson.WriteIntArray(w, map.Modes);
            w.Name("modeControllers");
            MapExporterJson.WriteStringArray(w, map.ModeControllers);
            w.Name("modeObjects").StartArray();
            for (int m = 0; m < map.ModeObjects.Count; m++)
            {
                MapExporterJson.WriteModeObject(w, map.ModeObjects[m]);
            }
            w.EndArray();
            w.Name("hasSpawns").Bool(map.SpawnManagers.Count > 0);
            w.Name("spawns");
            WriteSpawns(w, map);
            w.Name("missingRefs");
            MapExporterJson.WriteStringArray(w, map.MissingRefs);
            w.Name("warnings");
            MapExporterJson.WriteStringArray(w, map.Warnings);
            w.Name("flags");
            MapExporterJson.WriteStringArray(w, map.Flags);
            w.Name("audit");
            WriteMapAudit(w, map);
            w.EndObject();
        }
        w.EndArray();
    }

    private static void WriteSpawns(MapJsonWriter w, MapSceneSummary map)
    {
        w.StartObject();
        w.Name("managerCount").Number(map.SpawnManagers.Count);
        w.Name("managers").StartArray();
        for (int i = 0; i < map.SpawnManagers.Count; i++)
        {
            MapSpawnManagerData manager = map.SpawnManagers[i];
            w.StartObject();
            w.Name("scriptId").Number(manager.ScriptId);
            w.Name("gameObjectId").Number(manager.GameObjectId);
            w.Name("bluePointId").Number(manager.BluePointId);
            w.Name("redPointId").Number(manager.RedPointId);
            w.Name("staticPointId").Number(manager.StaticPointId);
            w.Name("randomPointIds");
            MapExporterJson.WriteIntList(w, manager.RandomPointIds);
            w.EndObject();
        }
        w.EndArray();
        w.Name("pointCount").Number(map.SpawnPoints.Count);
        w.Name("points").StartArray();
        for (int i = 0; i < map.SpawnPoints.Count; i++)
        {
            WriteSpawnPoint(w, map.SpawnPoints[i]);
        }
        w.EndArray();
        w.EndObject();
    }

    private static void WriteSpawnPoint(MapJsonWriter w, MapSpawnPointData point)
    {
        w.StartObject();
        w.Name("id").Number(point.Id);
        w.Name("scriptId").Number(point.ScriptId);
        w.Name("gameObjectId").Number(point.GameObjectId);
        w.Name("role").Number(point.Role);
        w.Name("randomIndex").Number(point.RandomIndex);
        w.Name("flags").Number((long)point.Flags);
        WriteVec3(w, "position", point.WorldPos);
        WriteQuat(w, "rotation", point.WorldRot);
        WriteVec3(w, "eulerAngles", point.EulerAngles);
        WriteVec3(w, "localScale", point.LocalScale);
        w.EndObject();
    }

    private static void WriteMapAudit(MapJsonWriter w, MapSceneSummary map)
    {
        List<int> withWrapper = new List<int>();
        List<int> missingWrapper = new List<int>();
        for (int i = 0; i < map.Modes.Length; i++)
        {
            int modeId = map.Modes[i];
            int kind = RequiredKind(modeId);
            if (kind == 0)
            {
                continue;
            }
            if (HasWrapper(map, modeId, kind))
            {
                withWrapper.Add(modeId);
            }
            else
            {
                missingWrapper.Add(modeId);
            }
        }
        List<string> codes = new List<string>();
        for (int i = 0; i < map.Anomalies.Count; i++)
        {
            codes.Add(map.Anomalies[i].Code);
        }
        w.StartObject();
        w.Name("modesWithRequiredWrapper");
        MapExporterJson.WriteIntList(w, withWrapper);
        w.Name("modesMissingRequiredWrapper");
        MapExporterJson.WriteIntList(w, missingWrapper);
        w.Name("anomalyCodes");
        MapExporterJson.WriteStringArray(w, codes);
        w.EndObject();
    }

    private static void WriteAnomalies(MapJsonWriter w, List<MapSceneSummary> maps)
    {
        w.StartArray();
        for (int i = 0; i < maps.Count; i++)
        {
            MapSceneSummary map = maps[i];
            for (int a = 0; a < map.Anomalies.Count; a++)
            {
                w.StartObject();
                w.Name("map").String(map.Id);
                w.Name("code").String(map.Anomalies[a].Code);
                w.Name("detail").String(map.Anomalies[a].Detail);
                w.EndObject();
            }
        }
        w.EndArray();
    }

    private static bool HasWrapper(MapSceneSummary map, int modeId, int kind)
    {
        if (modeId < 0 || modeId >= 32)
        {
            return false;
        }
        uint bit = 1u << modeId;
        for (int i = 0; i < map.ModeObjects.Count; i++)
        {
            MapModeObjectData item = map.ModeObjects[i];
            if (item.Kind == kind && (item.RequiredModeMask & bit) != 0)
            {
                return true;
            }
        }
        return false;
    }

    private static int RequiredKind(int modeId)
    {
        switch (modeId)
        {
            case 7:
            case 12: return 177;
            case 16:
            case 19: return 233;
            case 21: return 355;
            case 22: return 56;
            default: return 0;
        }
    }

    private static string RequiredWrapperName(int kind)
    {
        switch (kind)
        {
            case 177: return "MonoBehaviour177";
            case 233: return "MonoBehaviour233";
            case 56: return "MonoBehaviour056";
            case 355: return "MonoBehaviour355";
            default: return null;
        }
    }

    private static void WriteVec3(MapJsonWriter w, string name, Vector3 value)
    {
        w.Name(name).StartArray();
        w.Float(value.x);
        w.Float(value.y);
        w.Float(value.z);
        w.EndArray();
    }

    private static void WriteQuat(MapJsonWriter w, string name, Quaternion value)
    {
        w.Name(name).StartArray();
        w.Float(value.x);
        w.Float(value.y);
        w.Float(value.z);
        w.Float(value.w);
        w.EndArray();
    }
}
