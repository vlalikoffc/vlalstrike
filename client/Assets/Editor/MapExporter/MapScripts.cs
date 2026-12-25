using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static class MapScripts
{
    public const string ProBuilderGuid = "0a6658bbeae4e9f8c59fa164f42fbe47";
    private static readonly Dictionary<int, string> GuidCache = new Dictionary<int, string>();

    public static string GuidOf(MonoBehaviour behaviour)
    {
        if (behaviour == null)
        {
            return string.Empty;
        }
        MonoScript script = MonoScript.FromMonoBehaviour(behaviour);
        if (script == null)
        {
            return string.Empty;
        }
        int scriptId = script.GetInstanceID();
        string cached;
        if (GuidCache.TryGetValue(scriptId, out cached))
        {
            return cached;
        }
        string guid;
        long localId;
        if (!AssetDatabase.TryGetGUIDAndLocalFileIdentifier(script, out guid, out localId) || string.IsNullOrEmpty(guid))
        {
            string path = AssetDatabase.GetAssetPath(script);
            guid = string.IsNullOrEmpty(path) ? string.Empty : AssetDatabase.AssetPathToGUID(path);
        }
        GuidCache[scriptId] = guid;
        return guid;
    }

    public static bool IsProBuilder(MonoBehaviour behaviour)
    {
        return GuidOf(behaviour) == ProBuilderGuid;
    }

    public static string AssetGuid(Object obj)
    {
        if (obj == null)
        {
            return string.Empty;
        }
        string guid;
        long localId;
        if (AssetDatabase.TryGetGUIDAndLocalFileIdentifier(obj, out guid, out localId) && !string.IsNullOrEmpty(guid))
        {
            return guid;
        }
        string path = AssetDatabase.GetAssetPath(obj);
        return string.IsNullOrEmpty(path) ? string.Empty : AssetDatabase.AssetPathToGUID(path);
    }
}
