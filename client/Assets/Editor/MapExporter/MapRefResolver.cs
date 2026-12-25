using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public sealed class MapRefResolver
{
    private readonly Dictionary<int, int> _goIds;
    private readonly Dictionary<int, int> _boxIds;
    private readonly Dictionary<int, int> _meshIds;
    private readonly Dictionary<int, int> _rbIds;
    private readonly Dictionary<int, int> _scriptIds;
    private readonly MapLocalId _localId;
    private readonly List<string> _missingRefs;

    public MapRefResolver(
        Dictionary<int, int> goIds,
        Dictionary<int, int> boxIds,
        Dictionary<int, int> meshIds,
        Dictionary<int, int> rbIds,
        Dictionary<int, int> scriptIds,
        MapLocalId localId,
        List<string> missingRefs)
    {
        _goIds = goIds;
        _boxIds = boxIds;
        _meshIds = meshIds;
        _rbIds = rbIds;
        _scriptIds = scriptIds;
        _localId = localId;
        _missingRefs = missingRefs;
    }

    public MapRefData Resolve(UnityEngine.Object obj, string context)
    {
        if (obj == null)
        {
            return MapRefData.Null();
        }
        GameObject gameObject = obj as GameObject;
        if (gameObject != null)
        {
            return ResolveGameObject(gameObject);
        }
        Component component = obj as Component;
        if (component != null)
        {
            return ResolveComponent(component, context);
        }
        return ResolveAsset(obj, context);
    }

    private MapRefData ResolveGameObject(GameObject gameObject)
    {
        int id;
        if (_goIds.TryGetValue(gameObject.GetInstanceID(), out id))
        {
            return MakeRef(1, (uint)id, _localId.GetU64(gameObject), "GameObject", string.Empty);
        }
        return MakeRef(4, 0, _localId.GetU64(gameObject), "GameObject", string.Empty);
    }

    private MapRefData ResolveComponent(Component component, string context)
    {
        GameObject gameObject = component.gameObject;
        string typeName = component is MonoBehaviour
            ? component.GetType().Name
            : component.GetType().Name;
        int goId = 0;
        bool goIncluded = gameObject != null && _goIds.TryGetValue(gameObject.GetInstanceID(), out goId);
        if (!goIncluded || IsExcludedComponent(component))
        {
            return MakeRef(4, 0, _localId.GetU64(component), typeName, string.Empty);
        }
        if (component is Transform)
        {
            return MakeRef(2, (uint)goId, _localId.GetU64(component), "Transform", string.Empty);
        }
        if (component is BoxCollider)
        {
            int id;
            if (_boxIds.TryGetValue(component.GetInstanceID(), out id))
            {
                return MakeRef(2, (uint)id, _localId.GetU64(component), "BoxCollider", string.Empty);
            }
        }
        if (component is MeshCollider)
        {
            int id;
            if (_meshIds.TryGetValue(component.GetInstanceID(), out id))
            {
                return MakeRef(2, (uint)id, _localId.GetU64(component), "MeshCollider", string.Empty);
            }
        }
        if (component is Rigidbody)
        {
            int id;
            if (_rbIds.TryGetValue(component.GetInstanceID(), out id))
            {
                return MakeRef(2, (uint)id, _localId.GetU64(component), "Rigidbody", string.Empty);
            }
        }
        if (component is MonoBehaviour)
        {
            int id;
            if (_scriptIds.TryGetValue(component.GetInstanceID(), out id))
            {
                return MakeRef(2, (uint)id, _localId.GetU64(component), typeName, string.Empty);
            }
        }
        else
        {
            return MakeRef(2, 0, _localId.GetU64(component), typeName, string.Empty);
        }
        AddMissing(context, typeName);
        return MakeRef(5, 0, 0, typeName, string.Empty);
    }

    private static bool IsExcludedComponent(Component component)
    {
        MonoBehaviour behaviour = component as MonoBehaviour;
        return behaviour != null && MapScripts.IsProBuilder(behaviour);
    }

    private MapRefData ResolveAsset(UnityEngine.Object obj, string context)
    {
        string typeName = obj.GetType().Name;
        if (!EditorUtility.IsPersistent(obj))
        {
            AddMissing(context, typeName);
            return MakeRef(5, 0, 0, typeName, string.Empty);
        }
        string guid;
        long localId;
        if (!AssetDatabase.TryGetGUIDAndLocalFileIdentifier(obj, out guid, out localId) || string.IsNullOrEmpty(guid))
        {
            guid = MapScripts.AssetGuid(obj);
        }
        if (string.IsNullOrEmpty(guid))
        {
            AddMissing(context, typeName);
            return MakeRef(5, 0, 0, typeName, string.Empty);
        }
        return MakeRef(3, 0, unchecked((ulong)localId), typeName, guid);
    }

    private void AddMissing(string context, string typeName)
    {
        if (_missingRefs.Count < 2048)
        {
            _missingRefs.Add(context + " -> " + typeName);
        }
    }

    private static MapRefData MakeRef(byte kind, uint id, ulong fileId, string typeName, string guid)
    {
        MapRefData reference = new MapRefData();
        reference.Kind = kind;
        reference.Id = id;
        reference.FileId = fileId;
        reference.TypeName = typeName ?? string.Empty;
        reference.Guid = guid ?? string.Empty;
        return reference;
    }
}
