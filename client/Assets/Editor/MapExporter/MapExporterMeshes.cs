using System;
using System.Collections.Generic;
using UnityEngine;

public static class MapExporterMeshes
{
    private sealed class MeshEntry
    {
        public string Key;
        public string Guid;
        public Mesh Mesh;
        public MapMeshData Data;
    }

    private sealed class PendingCollider
    {
        public MapMeshColliderData Data;
        public string MeshKey;
    }

    public static void CollectMeshes(MapSceneContext ctx)
    {
        Dictionary<string, MeshEntry> unique = new Dictionary<string, MeshEntry>(StringComparer.Ordinal);
        List<PendingCollider> pending = new List<PendingCollider>();
        for (int g = 0; g < ctx.IncludedGameObjects.Count; g++)
        {
            GameObject gameObject = ctx.IncludedGameObjects[g];
            MeshCollider[] colliders = gameObject.GetComponents<MeshCollider>();
            for (int i = 0; i < colliders.Length; i++)
            {
                MeshCollider collider = colliders[i];
                PendingCollider item = new PendingCollider();
                item.Data = BuildCollider(ctx, gameObject, collider, g + 1);
                Mesh mesh = collider.sharedMesh;
                if (mesh == null)
                {
                    item.MeshKey = null;
                }
                else
                {
                    string guid = MapScripts.AssetGuid(mesh);
                    string key = string.IsNullOrEmpty(guid) ? "inline:" + mesh.name : guid;
                    item.MeshKey = key;
                    if (!unique.ContainsKey(key))
                    {
                        MeshEntry entry = new MeshEntry();
                        entry.Key = key;
                        entry.Guid = guid ?? string.Empty;
                        entry.Mesh = mesh;
                        unique[key] = entry;
                    }
                }
                pending.Add(item);
                ctx.Build.MeshColliders.Add(item.Data);
                ctx.MeshColliderIds[collider.GetInstanceID()] = item.Data.Id;
            }
        }
        List<string> keys = new List<string>(unique.Keys);
        keys.Sort(StringComparer.Ordinal);
        Dictionary<string, int> indexByKey = new Dictionary<string, int>(StringComparer.Ordinal);
        for (int i = 0; i < keys.Count; i++)
        {
            MeshEntry entry = unique[keys[i]];
            entry.Data = BuildMesh(entry, i + 1);
            ctx.Build.Meshes.Add(entry.Data);
            indexByKey[keys[i]] = i + 1;
        }
        for (int i = 0; i < pending.Count; i++)
        {
            int meshIndex = 0;
            if (pending[i].MeshKey != null)
            {
                indexByKey.TryGetValue(pending[i].MeshKey, out meshIndex);
            }
            pending[i].Data.MeshIndex = meshIndex;
        }
    }

    private static MapMeshColliderData BuildCollider(MapSceneContext ctx, GameObject gameObject,
        MeshCollider collider, int gameObjectId)
    {
        MapMeshColliderData record = new MapMeshColliderData();
        record.Id = ctx.Build.MeshColliders.Count + 1;
        record.GameObjectId = gameObjectId;
        record.Layer = gameObject.layer;
        record.Tag = MapExporterColliders.SafeTag(gameObject);
        uint flags = 0;
        if (collider.convex) flags |= MapFlags.MeshConvex;
        if (collider.isTrigger) flags |= MapFlags.MeshTrigger;
        if (collider.enabled) flags |= MapFlags.MeshEnabled;
        if (gameObject.activeInHierarchy) flags |= MapFlags.MeshActive;
        Rigidbody rigidbody = collider.attachedRigidbody;
        if (rigidbody != null) flags |= MapFlags.MeshHasRigidbody;
        if (collider.sharedMesh == null) flags |= MapFlags.MeshMissing;
        record.Flags = flags;
        record.RigidbodyId = ResolveRigidbodyId(ctx, rigidbody);
        record.PhysicMaterial = MapScripts.AssetGuid(collider.sharedMaterial);
        record.FileId = ctx.LocalIds.Get(collider);
        record.WorldMatrix = collider.transform.localToWorldMatrix;
        return record;
    }

    private static int ResolveRigidbodyId(MapSceneContext ctx, Rigidbody rigidbody)
    {
        if (rigidbody == null)
        {
            return 0;
        }
        int id;
        return ctx.RigidbodyIds.TryGetValue(rigidbody.GetInstanceID(), out id) ? id : 0;
    }

    private static MapMeshData BuildMesh(MeshEntry entry, int meshIndex)
    {
        Mesh mesh = entry.Mesh;
        Vector3[] vertices = mesh.vertices;
        int[] triangles = mesh.triangles;
        MapMeshData data = new MapMeshData();
        data.MeshIndex = meshIndex;
        data.Guid = entry.Guid;
        data.Name = mesh.name;
        data.Flags = 0;
        data.VertexCount = vertices.Length;
        data.IndexCount = triangles.Length;
        data.SubMeshCount = mesh.subMeshCount;
        data.BoundsMin = mesh.bounds.min;
        data.BoundsMax = mesh.bounds.max;
        data.Vertices = new float[vertices.Length * 3];
        for (int i = 0; i < vertices.Length; i++)
        {
            data.Vertices[i * 3] = vertices[i].x;
            data.Vertices[i * 3 + 1] = vertices[i].y;
            data.Vertices[i * 3 + 2] = vertices[i].z;
        }
        data.Indices = triangles;
        return data;
    }
}
