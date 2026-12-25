using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class MapSceneContext
{
    public readonly MapSceneBuild Build = new MapSceneBuild();
    public readonly MapLocalId LocalIds = new MapLocalId();
    public readonly Dictionary<int, int> GoIds = new Dictionary<int, int>();
    public readonly Dictionary<int, int> BoxIds = new Dictionary<int, int>();
    public readonly Dictionary<int, int> MeshColliderIds = new Dictionary<int, int>();
    public readonly Dictionary<int, int> RigidbodyIds = new Dictionary<int, int>();
    public readonly Dictionary<int, int> ScriptIds = new Dictionary<int, int>();
    public readonly List<GameObject> IncludedGameObjects = new List<GameObject>();
    public readonly List<MonoBehaviour> ComponentBehaviours = new List<MonoBehaviour>();
    public MapRefResolver Refs;
}

public static class MapExporterScene
{
    public static MapSceneBuild Build(Scene scene, string scenePath, int[] modes, bool buildSettingsEnabled)
    {
        MapSceneContext ctx = new MapSceneContext();
        ctx.Build.SceneName = scene.name;
        ctx.Build.ScenePath = scenePath;
        ctx.Build.Modes = modes ?? new int[0];
        ctx.Build.BuildSettingsEnabled = buildSettingsEnabled;
        MapExporterColliders.CollectHierarchy(ctx, scene);
        MapExporterColliders.CollectRigidbodies(ctx);
        MapExporterColliders.CollectBoxes(ctx);
        MapExporterMeshes.CollectMeshes(ctx);
        MapExporterComponents.CollectComponents(ctx);
        ctx.Refs = new MapRefResolver(ctx.GoIds, ctx.BoxIds, ctx.MeshColliderIds, ctx.RigidbodyIds,
            ctx.ScriptIds, ctx.LocalIds, ctx.Build.MissingRefs);
        ReadComponentFields(ctx);
        MapExporterModeObjects.Collect(ctx);
        MapExporterSpawns.Collect(ctx);
        MapExporterComponents.CollectModeControllers(ctx);
        MapExporterChecks.Run(ctx.Build);
        return ctx.Build;
    }

    private static void ReadComponentFields(MapSceneContext ctx)
    {
        for (int i = 0; i < ctx.Build.Components.Count; i++)
        {
            MapComponentData component = ctx.Build.Components[i];
            MonoBehaviour behaviour = ctx.ComponentBehaviours[i];
            string context = "SCRP#" + component.Id + "(" + component.ClassName + ")";
            component.Fields = MapExporterFields.ReadFields(behaviour, ctx.Refs, context);
            CollectEvents(component, ctx.Build.EventCalls);
        }
    }

    private static void CollectEvents(MapComponentData component, List<MapEventCallData> output)
    {
        for (int f = 0; f < component.Fields.Count; f++)
        {
            MapFieldData field = component.Fields[f];
            if (field.Value.Type == 9)
            {
                AddEventCalls(component.Id, field.Name, 0, field.Value.Calls, output);
            }
            else if (field.Value.Type == 7)
            {
                CollectEventArray(component.Id, field.Name, field.Value.Items, output);
            }
        }
    }

    private static void CollectEventArray(int scriptId, string fieldName, List<MapValueData> items,
        List<MapEventCallData> output)
    {
        for (int i = 0; i < items.Count; i++)
        {
            if (items[i].Type == 9)
            {
                AddEventCalls(scriptId, fieldName, (uint)i, items[i].Calls, output);
            }
        }
    }

    private static void AddEventCalls(int scriptId, string fieldName, uint arrayIndex,
        List<MapCallData> calls, List<MapEventCallData> output)
    {
        for (int c = 0; c < calls.Count; c++)
        {
            MapEventCallData call = new MapEventCallData();
            call.OwnerScriptId = scriptId;
            call.FieldName = fieldName;
            call.EventArrayIndex = arrayIndex;
            call.CallIndex = (uint)c;
            call.Call = calls[c];
            output.Add(call);
        }
    }
}
