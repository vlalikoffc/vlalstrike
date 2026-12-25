using System;

namespace Vlbs.Server.Map
{
    public static class MapGeometryBuilder
    {
        public const byte ColliderKindBox = 0;
        public const byte ColliderKindMesh = 1;
        public const int MaxTriangles = 2_000_000;

        public static MapCollisionGeometry Build(MapDocument document)
        {
            if (document == null)
            {
                throw new ArgumentNullException(nameof(document));
            }
            MapCollisionGeometry geometry = new MapCollisionGeometry();
            geometry.SceneName = document.SceneName;
            BuildBoxes(document, geometry, out float[] boxMin, out float[] boxMax);
            BuildMeshColliders(document, geometry, out float[] meshMin, out float[] meshMax);
            CombineColliderBounds(geometry, boxMin, boxMax, meshMin, meshMax);
            ComputeOverallBounds(geometry);
            return geometry;
        }

        private static void BuildBoxes(
            MapDocument document, MapCollisionGeometry geometry, out float[] aabbMin, out float[] aabbMax)
        {
            MapBoxCollider[] boxes = document.BoxColliders;
            int count = boxes.Length;
            geometry.BoxCount = count;
            geometry.BoxCenters = new float[count * 3];
            geometry.BoxHalfExtents = new float[count * 3];
            geometry.BoxRotations = new float[count * 4];
            geometry.BoxWorldMatrices = new float[count * 16];
            geometry.BoxLayers = new int[count];
            geometry.BoxGameObjectIds = new int[count];
            geometry.BoxRigidbodyIds = new int[count];
            geometry.BoxFlags = new byte[count];
            aabbMin = new float[count * 3];
            aabbMax = new float[count * 3];
            for (int i = 0; i < count; i++)
            {
                MapBoxCollider box = boxes[i];
                RequireBoxForGeometry(document, box);
                WriteVector3(geometry.BoxCenters, i, box.WorldCenter);
                WriteVector3(geometry.BoxHalfExtents, i, box.WorldHalfExtents);
                WriteQuaternion(geometry.BoxRotations, i, box.WorldRotation);
                WriteMatrix(geometry.BoxWorldMatrices, i, box.WorldMatrix);
                geometry.BoxLayers[i] = box.Layer;
                geometry.BoxGameObjectIds[i] = box.GameObjectId;
                geometry.BoxRigidbodyIds[i] = box.RigidbodyId;
                geometry.BoxFlags[i] = (byte)box.Flags;
                ComputeBoxAabb(box, aabbMin, aabbMax, i);
            }
        }

        private static void RequireBoxForGeometry(MapDocument document, MapBoxCollider box)
        {
            if (!box.CenterLocal.IsFinite || !box.SizeLocal.IsFinite || !box.WorldMatrix.IsFinite)
            {
                throw Error(document, "BoxCollider #" + box.Id + ": NaN/Inf в геометрии");
            }
            if (!box.WorldCenter.IsFinite || !box.WorldHalfExtents.IsFinite
                || !box.WorldRotation.IsFinite || !box.WorldSize.IsFinite)
            {
                throw Error(document, "BoxCollider #" + box.Id + ": NaN/Inf в мировых полях");
            }
        }

        private static void ComputeBoxAabb(MapBoxCollider box, float[] aabbMin, float[] aabbMax, int index)
        {
            float halfX = box.SizeLocal.X * 0.5f;
            float halfY = box.SizeLocal.Y * 0.5f;
            float halfZ = box.SizeLocal.Z * 0.5f;
            float minX = float.PositiveInfinity;
            float minY = float.PositiveInfinity;
            float minZ = float.PositiveInfinity;
            float maxX = float.NegativeInfinity;
            float maxY = float.NegativeInfinity;
            float maxZ = float.NegativeInfinity;
            for (int corner = 0; corner < 8; corner++)
            {
                float localX = box.CenterLocal.X + ((corner & 1) == 0 ? -halfX : halfX);
                float localY = box.CenterLocal.Y + ((corner & 2) == 0 ? -halfY : halfY);
                float localZ = box.CenterLocal.Z + ((corner & 4) == 0 ? -halfZ : halfZ);
                MapVector3 world = box.WorldMatrix.TransformPoint(new MapVector3(localX, localY, localZ));
                minX = MathF.Min(minX, world.X);
                minY = MathF.Min(minY, world.Y);
                minZ = MathF.Min(minZ, world.Z);
                maxX = MathF.Max(maxX, world.X);
                maxY = MathF.Max(maxY, world.Y);
                maxZ = MathF.Max(maxZ, world.Z);
            }
            aabbMin[index * 3] = minX;
            aabbMin[index * 3 + 1] = minY;
            aabbMin[index * 3 + 2] = minZ;
            aabbMax[index * 3] = maxX;
            aabbMax[index * 3 + 1] = maxY;
            aabbMax[index * 3 + 2] = maxZ;
        }

        private static void BuildMeshColliders(
            MapDocument document, MapCollisionGeometry geometry, out float[] aabbMin, out float[] aabbMax)
        {
            MapMeshCollider[] colliders = document.MeshColliders;
            int count = colliders.Length;
            geometry.MeshColliderCount = count;
            geometry.MeshColliderLayers = new int[count];
            geometry.MeshColliderGameObjectIds = new int[count];
            geometry.MeshColliderRigidbodyIds = new int[count];
            geometry.MeshColliderMeshIndices = new int[count];
            geometry.MeshColliderFlags = new byte[count];
            geometry.MeshColliderTriangleStart = new int[count];
            geometry.MeshColliderTriangleCount = new int[count];
            aabbMin = new float[count * 3];
            aabbMax = new float[count * 3];
            int totalTriangles = CountMeshTriangles(document);
            geometry.TriangleVertices = totalTriangles == 0 ? Array.Empty<float>() : new float[totalTriangles * 9];
            geometry.TriangleColliderIndices = totalTriangles == 0 ? Array.Empty<int>() : new int[totalTriangles];
            geometry.TriangleCount = totalTriangles;
            int triangleOffset = 0;
            for (int i = 0; i < count; i++)
            {
                MapMeshCollider collider = colliders[i];
                if (!collider.WorldMatrix.IsFinite)
                {
                    throw Error(document, "MeshCollider #" + collider.Id + ": NaN/Inf в worldMatrix");
                }
                geometry.MeshColliderLayers[i] = collider.Layer;
                geometry.MeshColliderGameObjectIds[i] = collider.GameObjectId;
                geometry.MeshColliderRigidbodyIds[i] = collider.RigidbodyId;
                geometry.MeshColliderMeshIndices[i] = collider.MeshIndex;
                geometry.MeshColliderFlags[i] = (byte)collider.Flags;
                geometry.MeshColliderTriangleStart[i] = triangleOffset;
                MapMesh mesh = collider.MissingMesh ? null : RequireMeshForGeometry(document, collider);
                if (mesh == null)
                {
                    geometry.MeshColliderTriangleCount[i] = 0;
                    ComputeMeshAabb(null, collider.WorldMatrix, aabbMin, aabbMax, i);
                    continue;
                }
                int triangles = mesh.TriangleCount;
                geometry.MeshColliderTriangleCount[i] = triangles;
                WriteMeshTriangles(document, mesh, collider.WorldMatrix, i, geometry, ref triangleOffset);
                ComputeMeshAabb(mesh, collider.WorldMatrix, aabbMin, aabbMax, i);
            }
        }

        private static int CountMeshTriangles(MapDocument document)
        {
            long totalTriangles = 0;
            for (int i = 0; i < document.MeshColliders.Length; i++)
            {
                MapMeshCollider collider = document.MeshColliders[i];
                if (collider.MissingMesh)
                {
                    continue;
                }
                MapMesh mesh = RequireMeshForGeometry(document, collider);
                ValidateMeshForGeometry(document, mesh);
                totalTriangles += mesh.TriangleCount;
                if (totalTriangles > MaxTriangles)
                {
                    throw Error(document, "суммарно слишком много треугольников MeshCollider: "
                        + totalTriangles + ", лимит " + MaxTriangles);
                }
            }
            return (int)totalTriangles;
        }

        private static MapMesh RequireMeshForGeometry(MapDocument document, MapMeshCollider collider)
        {
            if (collider.MeshIndex < 1 || collider.MeshIndex > document.Meshes.Length)
            {
                throw Error(document, "MeshCollider #" + collider.Id + ": meshIndex " + collider.MeshIndex
                    + " вне пула мешей");
            }
            return document.Meshes[collider.MeshIndex - 1];
        }

        private static void ValidateMeshForGeometry(MapDocument document, MapMesh mesh)
        {
            if (mesh.VertexCount <= 0 || mesh.Vertices.Length != mesh.VertexCount * 3)
            {
                throw Error(document, "меш #" + mesh.MeshIndex + ": некорректное число вершин");
            }
            if (mesh.IndexCount % 3 != 0 || mesh.Indices.Length != mesh.IndexCount)
            {
                throw Error(document, "меш #" + mesh.MeshIndex + ": некорректное число индексов");
            }
            for (int i = 0; i < mesh.Vertices.Length; i++)
            {
                if (!float.IsFinite(mesh.Vertices[i]))
                {
                    throw Error(document, "меш #" + mesh.MeshIndex + ": вершина содержит NaN/Inf");
                }
            }
            for (int i = 0; i < mesh.Indices.Length; i++)
            {
                int vertexIndex = mesh.Indices[i];
                if (vertexIndex < 0 || vertexIndex >= mesh.VertexCount)
                {
                    throw Error(document, "меш #" + mesh.MeshIndex + ": индекс вершины " + vertexIndex
                        + " вне 0.." + (mesh.VertexCount - 1));
                }
            }
        }

        private static void WriteMeshTriangles(
            MapDocument document, MapMesh mesh, MapMatrix4x4 matrix, int colliderIndex,
            MapCollisionGeometry geometry, ref int triangleIndex)
        {
            for (int t = 0; t + 2 < mesh.Indices.Length; t += 3)
            {
                int outOffset = triangleIndex * 9;
                TransformVertex(document, mesh, mesh.Indices[t], matrix, geometry.TriangleVertices, outOffset);
                TransformVertex(document, mesh, mesh.Indices[t + 1], matrix,
                    geometry.TriangleVertices, outOffset + 3);
                TransformVertex(document, mesh, mesh.Indices[t + 2], matrix,
                    geometry.TriangleVertices, outOffset + 6);
                geometry.TriangleColliderIndices[triangleIndex] = colliderIndex;
                triangleIndex++;
            }
        }

        private static void TransformVertex(
            MapDocument document, MapMesh mesh, int vertexIndex, MapMatrix4x4 matrix, float[] output, int outputOffset)
        {
            int source = vertexIndex * 3;
            MapVector3 world = matrix.TransformPoint(new MapVector3(
                mesh.Vertices[source], mesh.Vertices[source + 1], mesh.Vertices[source + 2]));
            if (!world.IsFinite)
            {
                throw Error(document, "меш #" + mesh.MeshIndex + ": после трансформации получился NaN/Inf");
            }
            output[outputOffset] = world.X;
            output[outputOffset + 1] = world.Y;
            output[outputOffset + 2] = world.Z;
        }

        private static void ComputeMeshAabb(
            MapMesh mesh, MapMatrix4x4 matrix, float[] aabbMin, float[] aabbMax, int index)
        {
            int baseIndex = index * 3;
            if (mesh == null || mesh.VertexCount == 0)
            {
                aabbMin[baseIndex] = matrix.M03;
                aabbMin[baseIndex + 1] = matrix.M13;
                aabbMin[baseIndex + 2] = matrix.M23;
                aabbMax[baseIndex] = matrix.M03;
                aabbMax[baseIndex + 1] = matrix.M13;
                aabbMax[baseIndex + 2] = matrix.M23;
                return;
            }
            float minX = float.PositiveInfinity;
            float minY = float.PositiveInfinity;
            float minZ = float.PositiveInfinity;
            float maxX = float.NegativeInfinity;
            float maxY = float.NegativeInfinity;
            float maxZ = float.NegativeInfinity;
            for (int v = 0; v < mesh.VertexCount; v++)
            {
                int source = v * 3;
                MapVector3 world = matrix.TransformPoint(new MapVector3(
                    mesh.Vertices[source], mesh.Vertices[source + 1], mesh.Vertices[source + 2]));
                minX = MathF.Min(minX, world.X);
                minY = MathF.Min(minY, world.Y);
                minZ = MathF.Min(minZ, world.Z);
                maxX = MathF.Max(maxX, world.X);
                maxY = MathF.Max(maxY, world.Y);
                maxZ = MathF.Max(maxZ, world.Z);
            }
            aabbMin[baseIndex] = minX;
            aabbMin[baseIndex + 1] = minY;
            aabbMin[baseIndex + 2] = minZ;
            aabbMax[baseIndex] = maxX;
            aabbMax[baseIndex + 1] = maxY;
            aabbMax[baseIndex + 2] = maxZ;
        }

        private static void CombineColliderBounds(
            MapCollisionGeometry geometry, float[] boxMin, float[] boxMax, float[] meshMin, float[] meshMax)
        {
            int boxCount = geometry.BoxCount;
            int meshCount = geometry.MeshColliderCount;
            int total = boxCount + meshCount;
            geometry.ColliderAabbMin = new float[total * 3];
            geometry.ColliderAabbMax = new float[total * 3];
            geometry.ColliderKinds = new byte[total];
            Array.Copy(boxMin, 0, geometry.ColliderAabbMin, 0, boxMin.Length);
            Array.Copy(boxMax, 0, geometry.ColliderAabbMax, 0, boxMax.Length);
            Array.Copy(meshMin, 0, geometry.ColliderAabbMin, boxMin.Length, meshMin.Length);
            Array.Copy(meshMax, 0, geometry.ColliderAabbMax, boxMax.Length, meshMax.Length);
            for (int i = 0; i < boxCount; i++)
            {
                geometry.ColliderKinds[i] = ColliderKindBox;
            }
            for (int i = 0; i < meshCount; i++)
            {
                geometry.ColliderKinds[boxCount + i] = ColliderKindMesh;
            }
        }

        private static void ComputeOverallBounds(MapCollisionGeometry geometry)
        {
            int total = geometry.ColliderCount;
            if (total == 0)
            {
                geometry.BoundsMin = MapVector3.Zero;
                geometry.BoundsMax = MapVector3.Zero;
                return;
            }
            float minX = float.PositiveInfinity;
            float minY = float.PositiveInfinity;
            float minZ = float.PositiveInfinity;
            float maxX = float.NegativeInfinity;
            float maxY = float.NegativeInfinity;
            float maxZ = float.NegativeInfinity;
            for (int i = 0; i < total; i++)
            {
                int offset = i * 3;
                minX = MathF.Min(minX, geometry.ColliderAabbMin[offset]);
                minY = MathF.Min(minY, geometry.ColliderAabbMin[offset + 1]);
                minZ = MathF.Min(minZ, geometry.ColliderAabbMin[offset + 2]);
                maxX = MathF.Max(maxX, geometry.ColliderAabbMax[offset]);
                maxY = MathF.Max(maxY, geometry.ColliderAabbMax[offset + 1]);
                maxZ = MathF.Max(maxZ, geometry.ColliderAabbMax[offset + 2]);
            }
            geometry.BoundsMin = new MapVector3(minX, minY, minZ);
            geometry.BoundsMax = new MapVector3(maxX, maxY, maxZ);
        }

        private static void WriteVector3(float[] target, int vectorIndex, MapVector3 value)
        {
            int offset = vectorIndex * 3;
            target[offset] = value.X;
            target[offset + 1] = value.Y;
            target[offset + 2] = value.Z;
        }

        private static void WriteQuaternion(float[] target, int vectorIndex, MapQuaternion value)
        {
            int offset = vectorIndex * 4;
            target[offset] = value.X;
            target[offset + 1] = value.Y;
            target[offset + 2] = value.Z;
            target[offset + 3] = value.W;
        }

        private static void WriteMatrix(float[] target, int matrixIndex, MapMatrix4x4 m)
        {
            int offset = matrixIndex * 16;
            target[offset] = m.M00;
            target[offset + 1] = m.M01;
            target[offset + 2] = m.M02;
            target[offset + 3] = m.M03;
            target[offset + 4] = m.M10;
            target[offset + 5] = m.M11;
            target[offset + 6] = m.M12;
            target[offset + 7] = m.M13;
            target[offset + 8] = m.M20;
            target[offset + 9] = m.M21;
            target[offset + 10] = m.M22;
            target[offset + 11] = m.M23;
            target[offset + 12] = m.M30;
            target[offset + 13] = m.M31;
            target[offset + 14] = m.M32;
            target[offset + 15] = m.M33;
        }

        private static MapFormatException Error(MapDocument document, string message)
        {
            return new MapFormatException(message, document.SourcePath);
        }
    }
}
