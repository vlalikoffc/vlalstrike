using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class MapExporterColliders
{
    public static void CollectHierarchy(MapSceneContext ctx, Scene scene)
    {
        GameObject[] roots = scene.GetRootGameObjects();
        for (int i = 0; i < roots.Length; i++)
        {
            VisitTransform(ctx, roots[i].transform, 0, string.Empty);
        }
    }

    private static void VisitTransform(MapSceneContext ctx, Transform transform, int parentId, string parentPath)
    {
        GameObject gameObject = transform.gameObject;
        string path = string.IsNullOrEmpty(parentPath) ? gameObject.name : parentPath + "/" + gameObject.name;
        int id = 0;
        if (gameObject.layer != 21)
        {
            id = ctx.Build.Hierarchy.Count + 1;
            MapHierarchyData record = BuildHierarchy(ctx, gameObject, transform, id, parentId, path);
            ctx.Build.Hierarchy.Add(record);
            ctx.GoIds[gameObject.GetInstanceID()] = id;
            ctx.IncludedGameObjects.Add(gameObject);
        }
        for (int i = 0; i < transform.childCount; i++)
        {
            VisitTransform(ctx, transform.GetChild(i), id, path);
        }
    }

    private static MapHierarchyData BuildHierarchy(MapSceneContext ctx, GameObject gameObject, Transform transform,
        int id, int parentId, string path)
    {
        MapHierarchyData record = new MapHierarchyData();
        record.Id = id;
        record.ParentId = parentId;
        record.FileId = ctx.LocalIds.Get(gameObject);
        record.Layer = gameObject.layer;
        record.Name = gameObject.name;
        record.Path = path;
        record.Tag = SafeTag(gameObject);
        uint flags = 0;
        if (gameObject.activeSelf) flags |= MapFlags.HierarchyActiveSelf;
        if (gameObject.activeInHierarchy) flags |= MapFlags.HierarchyActiveInHierarchy;
        if (gameObject.isStatic) flags |= MapFlags.HierarchyIsStatic;
        record.Flags = flags;
        record.LocalPos = transform.localPosition;
        record.LocalRot = transform.localRotation;
        record.LocalScale = transform.localScale;
        record.WorldPos = transform.position;
        record.WorldRot = transform.rotation;
        record.WorldScale = transform.lossyScale;
        return record;
    }

    public static string SafeTag(GameObject gameObject)
    {
        try
        {
            return gameObject.tag;
        }
        catch (UnityException)
        {
            return "Untagged";
        }
    }

    public static void CollectRigidbodies(MapSceneContext ctx)
    {
        for (int g = 0; g < ctx.IncludedGameObjects.Count; g++)
        {
            GameObject gameObject = ctx.IncludedGameObjects[g];
            Rigidbody[] bodies = gameObject.GetComponents<Rigidbody>();
            for (int i = 0; i < bodies.Length; i++)
            {
                Rigidbody body = bodies[i];
                if (gameObject.GetComponent<Camera>() != null)
                {
                    // Служебная камера сцены (в т.ч. неактивная) несёт kinematic Rigidbody, в игровую модель не входит.
                    continue;
                }
                MapRigidbodyData record = new MapRigidbodyData();
                record.Id = ctx.Build.Rigidbodies.Count + 1;
                record.GameObjectId = g + 1;
                record.Layer = gameObject.layer;
                record.Flags = (ReadEnabled(body) ? MapFlags.RigidbodyEnabled : 0u)
                    | (gameObject.activeInHierarchy ? MapFlags.RigidbodyActive : 0u);
                record.FileId = ctx.LocalIds.Get(body);
                record.Mass = body.mass;
                record.Drag = body.drag;
                record.AngularDrag = body.angularDrag;
                record.UseGravity = body.useGravity;
                record.IsKinematic = body.isKinematic;
                record.Constraints = (uint)body.constraints;
                record.Interpolation = (uint)body.interpolation;
                record.CollisionDetection = (uint)body.collisionDetectionMode;
                ctx.Build.Rigidbodies.Add(record);
                ctx.RigidbodyIds[body.GetInstanceID()] = record.Id;
            }
        }
    }

    public static bool ReadEnabled(Component component)
    {
        SerializedObject serialized = new SerializedObject(component);
        SerializedProperty property = serialized.FindProperty("m_Enabled");
        return property != null && property.boolValue;
    }

    public static void CollectBoxes(MapSceneContext ctx)
    {
        for (int g = 0; g < ctx.IncludedGameObjects.Count; g++)
        {
            GameObject gameObject = ctx.IncludedGameObjects[g];
            BoxCollider[] boxes = gameObject.GetComponents<BoxCollider>();
            for (int i = 0; i < boxes.Length; i++)
            {
                BoxCollider box = boxes[i];
                MapBoxData record = BuildBox(ctx, gameObject, box, g + 1);
                ctx.Build.Boxes.Add(record);
                ctx.BoxIds[box.GetInstanceID()] = record.Id;
            }
        }
    }

    private static MapBoxData BuildBox(MapSceneContext ctx, GameObject gameObject, BoxCollider box, int gameObjectId)
    {
        Transform transform = box.transform;
        Matrix4x4 matrix = transform.localToWorldMatrix;
        Vector3 scale = transform.lossyScale;
        MapBoxData record = new MapBoxData();
        record.Id = ctx.Build.Boxes.Count + 1;
        record.GameObjectId = gameObjectId;
        record.Layer = gameObject.layer;
        record.Tag = SafeTag(gameObject);
        uint flags = 0;
        if (box.isTrigger) flags |= MapFlags.BoxTrigger;
        if (box.enabled) flags |= MapFlags.BoxEnabled;
        if (gameObject.activeInHierarchy) flags |= MapFlags.BoxActive;
        if (box.attachedRigidbody != null) flags |= MapFlags.BoxHasRigidbody;
        if (HasShear(matrix)) flags |= MapFlags.BoxHasShear;
        record.Flags = flags;
        record.RigidbodyId = ResolveRigidbodyId(ctx, box.attachedRigidbody);
        record.PhysicMaterial = MapScripts.AssetGuid(box.sharedMaterial);
        record.FileId = ctx.LocalIds.Get(box);
        record.CenterLocal = box.center;
        record.SizeLocal = box.size;
        record.WorldMatrix = matrix;
        record.WorldCenter = transform.TransformPoint(box.center);
        record.WorldRotation = transform.rotation;
        record.WorldSize = new Vector3(Math.Abs(scale.x) * Math.Abs(box.size.x),
            Math.Abs(scale.y) * Math.Abs(box.size.y), Math.Abs(scale.z) * Math.Abs(box.size.z));
        record.WorldHalfExtents = record.WorldSize * 0.5f;
        return record;
    }

    private static int ResolveRigidbodyId(MapSceneContext ctx, Rigidbody body)
    {
        if (body == null)
        {
            return 0;
        }
        int id;
        return ctx.RigidbodyIds.TryGetValue(body.GetInstanceID(), out id) ? id : 0;
    }

    private static bool HasShear(Matrix4x4 matrix)
    {
        Vector3 axisX = new Vector3(matrix.m00, matrix.m10, matrix.m20);
        Vector3 axisY = new Vector3(matrix.m01, matrix.m11, matrix.m21);
        Vector3 axisZ = new Vector3(matrix.m02, matrix.m12, matrix.m22);
        return HasAngle(axisX, axisY) || HasAngle(axisX, axisZ) || HasAngle(axisY, axisZ);
    }

    private static bool HasAngle(Vector3 a, Vector3 b)
    {
        if (a.sqrMagnitude < 1e-12f || b.sqrMagnitude < 1e-12f)
        {
            return false;
        }
        return Math.Abs(Vector3.Dot(a.normalized, b.normalized)) > 1e-4f;
    }
}
