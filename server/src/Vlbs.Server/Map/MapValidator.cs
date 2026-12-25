using System;

namespace Vlbs.Server.Map
{
    public static class MapValidator
    {
        public static void Validate(MapDocument document)
        {
            if (document == null)
            {
                throw new ArgumentNullException(nameof(document));
            }
            ValidateHierarchy(document);
            ValidateMeshes(document);
            ValidateColliders(document);
            ValidateRigidbodies(document);
            MapValidatorScripts.ValidateComponents(document);
            MapValidatorScripts.ValidateModeObjects(document);
            MapValidatorSpawns.ValidateSpawnManagers(document);
            MapValidatorScripts.ValidateEventCalls(document);
            document.Anomalies.Clear();
            MapValidatorSpawns.ValidateSpawnPoints(document);
            MapValidatorSpawns.ValidateMissingMeshes(document);
            MapValidatorSpawns.ValidateModeObjectModes(document);
            document.Statistics = BuildStatistics(document);
        }

        private static void ValidateHierarchy(MapDocument document)
        {
            MapGameObject[] objects = document.GameObjects;
            for (int i = 0; i < objects.Length; i++)
            {
                MapGameObject item = objects[i];
                RequireId(document, item.Id, i, "HIER");
                if (item.ParentId != 0 && (item.ParentId < 1 || item.ParentId >= item.Id))
                {
                    throw Error(document, "GameObject #" + item.Id + ": некорректный parentId " + item.ParentId);
                }
                RequireLayer(document, item.Layer, "GameObject #" + item.Id);
                RequireFinite(document, item.LocalPosition, "GameObject #" + item.Id + " localPos");
                RequireFinite(document, item.LocalRotation, "GameObject #" + item.Id + " localRot");
                RequireFinite(document, item.LocalScale, "GameObject #" + item.Id + " localScale");
                RequireFinite(document, item.WorldPosition, "GameObject #" + item.Id + " worldPos");
                RequireFinite(document, item.WorldRotation, "GameObject #" + item.Id + " worldRot");
                RequireFinite(document, item.WorldScale, "GameObject #" + item.Id + " worldScale");
            }
        }

        private static void ValidateMeshes(MapDocument document)
        {
            MapMesh[] meshes = document.Meshes;
            for (int i = 0; i < meshes.Length; i++)
            {
                MapMesh mesh = meshes[i];
                RequireId(document, mesh.MeshIndex, i, "MPOO");
                if (mesh.VertexCount <= 0 || mesh.Vertices.Length != mesh.VertexCount * 3)
                {
                    throw Error(document, "меш #" + mesh.MeshIndex + ": некорректное число вершин");
                }
                if (mesh.IndexCount % 3 != 0 || mesh.Indices.Length != mesh.IndexCount)
                {
                    throw Error(document, "меш #" + mesh.MeshIndex + ": число индексов не кратно трём");
                }
                RequireFinite(document, mesh.BoundsMin, "меш #" + mesh.MeshIndex + " boundsMin");
                RequireFinite(document, mesh.BoundsMax, "меш #" + mesh.MeshIndex + " boundsMax");
                for (int v = 0; v < mesh.Vertices.Length; v++)
                {
                    if (!float.IsFinite(mesh.Vertices[v]))
                    {
                        throw Error(document, "меш #" + mesh.MeshIndex + ": вершина содержит NaN/Inf");
                    }
                }
                for (int index = 0; index < mesh.Indices.Length; index++)
                {
                    int vertexIndex = mesh.Indices[index];
                    if (vertexIndex < 0 || vertexIndex >= mesh.VertexCount)
                    {
                        throw Error(document, "меш #" + mesh.MeshIndex + ": индекс вершины " + vertexIndex
                            + " вне 0.." + (mesh.VertexCount - 1));
                    }
                }
            }
        }

        private static void ValidateColliders(MapDocument document)
        {
            int rigidbodyCount = document.Rigidbodies.Length;
            for (int i = 0; i < document.BoxColliders.Length; i++)
            {
                MapBoxCollider box = document.BoxColliders[i];
                RequireId(document, box.Id, i, "BOX");
                RequireGameObject(document, box.GameObjectId, "BoxCollider #" + box.Id);
                RequireOptionalId(document, box.RigidbodyId, rigidbodyCount, "BoxCollider #" + box.Id + " rigidbodyId");
                RequireLayer(document, box.Layer, "BoxCollider #" + box.Id);
                RequireFinite(document, box.CenterLocal, "BoxCollider #" + box.Id + " centerLocal");
                RequireFinite(document, box.SizeLocal, "BoxCollider #" + box.Id + " sizeLocal");
                RequireFinite(document, box.WorldMatrix, "BoxCollider #" + box.Id + " worldMatrix");
                RequireFinite(document, box.WorldCenter, "BoxCollider #" + box.Id + " worldCenter");
                RequireFinite(document, box.WorldHalfExtents, "BoxCollider #" + box.Id + " worldHalfExtents");
                RequireFinite(document, box.WorldRotation, "BoxCollider #" + box.Id + " worldRotation");
                RequireFinite(document, box.WorldSize, "BoxCollider #" + box.Id + " worldSize");
                if (box.WorldHalfExtents.X < 0f || box.WorldHalfExtents.Y < 0f || box.WorldHalfExtents.Z < 0f)
                {
                    throw Error(document, "BoxCollider #" + box.Id + ": отрицательные полуразмеры");
                }
            }
            for (int i = 0; i < document.MeshColliders.Length; i++)
            {
                MapMeshCollider collider = document.MeshColliders[i];
                RequireId(document, collider.Id, i, "MESH");
                RequireGameObject(document, collider.GameObjectId, "MeshCollider #" + collider.Id);
                RequireOptionalId(document, collider.RigidbodyId, rigidbodyCount,
                    "MeshCollider #" + collider.Id + " rigidbodyId");
                RequireLayer(document, collider.Layer, "MeshCollider #" + collider.Id);
                if (collider.MeshIndex < 0 || collider.MeshIndex > document.Meshes.Length)
                {
                    throw Error(document, "MeshCollider #" + collider.Id + ": meshIndex " + collider.MeshIndex
                        + " вне пула мешей");
                }
                RequireFinite(document, collider.WorldMatrix, "MeshCollider #" + collider.Id + " worldMatrix");
            }
        }

        private static void ValidateRigidbodies(MapDocument document)
        {
            for (int i = 0; i < document.Rigidbodies.Length; i++)
            {
                MapRigidbody body = document.Rigidbodies[i];
                RequireId(document, body.Id, i, "RB");
                RequireGameObject(document, body.GameObjectId, "Rigidbody #" + body.Id);
                RequireLayer(document, body.Layer, "Rigidbody #" + body.Id);
                if (!float.IsFinite(body.Mass) || !float.IsFinite(body.Drag) || !float.IsFinite(body.AngularDrag))
                {
                    throw Error(document, "Rigidbody #" + body.Id + ": NaN/Inf в параметрах");
                }
            }
        }

        public static void RequireId(MapDocument document, int id, int index, string kind)
        {
            if (id != index + 1)
            {
                throw Error(document, kind + ": id записи " + id + " вместо " + (index + 1)
                    + " (id должны идти подряд с 1)");
            }
        }

        public static void RequireGameObject(MapDocument document, int gameObjectId, string context)
        {
            if (gameObjectId < 1 || gameObjectId > document.GameObjects.Length)
            {
                throw Error(document, context + ": ссылка на GameObject #" + gameObjectId + " вне иерархии");
            }
        }

        public static void RequireOptionalId(MapDocument document, int id, int max, string context)
        {
            if (id < 0 || id > max)
            {
                throw Error(document, context + ": id " + id + " вне 0.." + max);
            }
        }

        public static void RequireRange(uint id, int max, string context)
        {
            if (id < 1 || id > (uint)max)
            {
                throw new MapFormatException(context + ": id " + id + " вне 1.." + max, string.Empty);
            }
        }

        public static MapComponent RequireComponent(MapDocument document, int componentId, string context)
        {
            MapComponent component = document.FindComponent(componentId);
            if (component == null)
            {
                throw Error(document, context + ": ссылка на компонент #" + componentId + " вне SCRP");
            }
            return component;
        }

        public static void RequireFinite(MapDocument document, MapVector3 value, string what)
        {
            if (!value.IsFinite)
            {
                throw Error(document, what + ": NaN/Inf (" + value + ")");
            }
        }

        public static void RequireFinite(MapDocument document, MapQuaternion value, string what)
        {
            if (!value.IsFinite)
            {
                throw Error(document, what + ": NaN/Inf (" + value + ")");
            }
        }

        public static void RequireFinite(MapDocument document, MapMatrix4x4 value, string what)
        {
            if (!value.IsFinite)
            {
                throw Error(document, what + ": NaN/Inf в матрице");
            }
        }

        public static MapFormatException Error(MapDocument document, string message)
        {
            return new MapFormatException(message, document.SourcePath);
        }

        private static void RequireLayer(MapDocument document, int layer, string context)
        {
            if (layer < 0 || layer > 31)
            {
                throw Error(document, context + ": слой " + layer + " вне 0..31");
            }
        }

        private static MapStatistics BuildStatistics(MapDocument document)
        {
            MapStatistics stats = new MapStatistics();
            stats.GameObjects = document.GameObjects.Length;
            stats.BoxColliders = document.BoxColliders.Length;
            for (int i = 0; i < document.BoxColliders.Length; i++)
            {
                if (document.BoxColliders[i].IsTrigger)
                {
                    stats.BoxTrigger++;
                }
                else
                {
                    stats.BoxSolid++;
                }
            }
            stats.MeshColliders = document.MeshColliders.Length;
            stats.UniqueMeshes = document.Meshes.Length;
            for (int i = 0; i < document.MeshColliders.Length; i++)
            {
                MapMeshCollider collider = document.MeshColliders[i];
                if (collider.IsTrigger)
                {
                    stats.MeshTrigger++;
                }
                else
                {
                    stats.MeshSolid++;
                }
                if (collider.Convex)
                {
                    stats.MeshConvex++;
                }
                if (collider.MissingMesh)
                {
                    stats.MeshMissing++;
                    continue;
                }
                MapMesh mesh = document.FindMesh(collider.MeshIndex);
                stats.Vertices += mesh.VertexCount;
                stats.Triangles += mesh.TriangleCount;
            }
            stats.Rigidbodies = document.Rigidbodies.Length;
            stats.SpawnManagers = document.SpawnManagers.Length;
            stats.SpawnPoints = document.SpawnPoints.Length;
            stats.ModeObjects = document.ModeObjects.Length;
            for (int i = 0; i < document.ModeObjects.Length; i++)
            {
                switch (document.ModeObjects[i].Kind)
                {
                    case 177:
                        stats.ModeObjects177++;
                        break;
                    case 233:
                        stats.ModeObjects233++;
                        break;
                    case 56:
                        stats.ModeObjects056++;
                        break;
                    case 355:
                        stats.ModeObjects355++;
                        break;
                }
            }
            stats.MonoBehaviours = document.Components.Length;
            stats.UnityEventCalls = document.EventCalls.Length;
            return stats;
        }
    }
}
