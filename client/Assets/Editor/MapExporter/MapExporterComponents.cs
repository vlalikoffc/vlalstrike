using System;
using System.Collections.Generic;
using UnityEngine;

public static class MapExporterComponents
{
    private sealed class Candidate
    {
        public MonoBehaviour Behaviour;
        public int GameObjectId;
        public string ClassName;
        public string ScriptGuid;
        public uint FileId;
        public uint Flags;
        public int InstanceId;
    }

    public static void CollectComponents(MapSceneContext ctx)
    {
        List<Candidate> candidates = new List<Candidate>();
        for (int g = 0; g < ctx.IncludedGameObjects.Count; g++)
        {
            GameObject gameObject = ctx.IncludedGameObjects[g];
            MonoBehaviour[] behaviours = gameObject.GetComponents<MonoBehaviour>();
            for (int i = 0; i < behaviours.Length; i++)
            {
                MonoBehaviour behaviour = behaviours[i];
                if (behaviour == null)
                {
                    continue;
                }
                string guid = MapScripts.GuidOf(behaviour);
                if (guid == MapScripts.ProBuilderGuid)
                {
                    continue;
                }
                Candidate candidate = new Candidate();
                candidate.Behaviour = behaviour;
                candidate.GameObjectId = g + 1;
                candidate.ClassName = behaviour.GetType().Name;
                candidate.ScriptGuid = guid;
                candidate.FileId = ctx.LocalIds.Get(behaviour);
                candidate.Flags = (behaviour.enabled ? MapFlags.ComponentEnabled : 0u)
                    | (gameObject.activeInHierarchy ? MapFlags.ComponentActive : 0u);
                candidate.InstanceId = behaviour.GetInstanceID();
                candidates.Add(candidate);
            }
        }
        candidates.Sort(CompareCandidates);
        for (int i = 0; i < candidates.Count; i++)
        {
            Candidate candidate = candidates[i];
            MapComponentData record = new MapComponentData();
            record.Id = i + 1;
            record.GameObjectId = candidate.GameObjectId;
            record.ClassName = candidate.ClassName;
            record.ScriptGuid = candidate.ScriptGuid;
            record.FileId = candidate.FileId;
            record.Flags = candidate.Flags;
            ctx.Build.Components.Add(record);
            ctx.ComponentBehaviours.Add(candidate.Behaviour);
            ctx.ScriptIds[candidate.InstanceId] = record.Id;
        }
    }

    private static int CompareCandidates(Candidate a, Candidate b)
    {
        int result = a.GameObjectId.CompareTo(b.GameObjectId);
        if (result != 0)
        {
            return result;
        }
        result = string.CompareOrdinal(a.ClassName, b.ClassName);
        if (result != 0)
        {
            return result;
        }
        result = a.FileId.CompareTo(b.FileId);
        if (result != 0)
        {
            return result;
        }
        return a.InstanceId.CompareTo(b.InstanceId);
    }

    public static void CollectModeControllers(MapSceneContext ctx)
    {
        HashSet<string> names = new HashSet<string>(StringComparer.Ordinal);
        List<MapComponentData> components = ctx.Build.Components;
        for (int i = 0; i < components.Count; i++)
        {
            MapComponentData component = components[i];
            GameObject owner = ctx.IncludedGameObjects[component.GameObjectId - 1];
            if (owner.name != "RoundManager")
            {
                continue;
            }
            if (component.ClassName == "MonoBehaviour309" || component.ClassName == "MonoBehaviour346")
            {
                continue;
            }
            names.Add(component.ClassName);
        }
        List<string> result = new List<string>(names);
        result.Sort(StringComparer.Ordinal);
        ctx.Build.ModeControllers = result;
    }
}
