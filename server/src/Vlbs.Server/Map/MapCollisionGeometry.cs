using System;

namespace Vlbs.Server.Map
{
    public sealed class MapCollisionGeometry
    {
        public string SceneName;
        public int BoxCount;
        public float[] BoxCenters = Array.Empty<float>();
        public float[] BoxHalfExtents = Array.Empty<float>();
        public float[] BoxRotations = Array.Empty<float>();
        public float[] BoxWorldMatrices = Array.Empty<float>();
        public int[] BoxLayers = Array.Empty<int>();
        public int[] BoxGameObjectIds = Array.Empty<int>();
        public int[] BoxRigidbodyIds = Array.Empty<int>();
        public byte[] BoxFlags = Array.Empty<byte>();

        public int MeshColliderCount;
        public int[] MeshColliderLayers = Array.Empty<int>();
        public int[] MeshColliderGameObjectIds = Array.Empty<int>();
        public int[] MeshColliderRigidbodyIds = Array.Empty<int>();
        public int[] MeshColliderMeshIndices = Array.Empty<int>();
        public byte[] MeshColliderFlags = Array.Empty<byte>();
        public int[] MeshColliderTriangleStart = Array.Empty<int>();
        public int[] MeshColliderTriangleCount = Array.Empty<int>();

        public int TriangleCount;
        public float[] TriangleVertices = Array.Empty<float>();
        public int[] TriangleColliderIndices = Array.Empty<int>();

        // AABB всех коллайдеров подряд: сначала BoxCollider[0..BoxCount), затем MeshCollider[0..MeshColliderCount).
        public int ColliderCount => BoxCount + MeshColliderCount;
        public float[] ColliderAabbMin = Array.Empty<float>();
        public float[] ColliderAabbMax = Array.Empty<float>();
        public byte[] ColliderKinds = Array.Empty<byte>();
        public MapVector3 BoundsMin = MapVector3.Zero;
        public MapVector3 BoundsMax = MapVector3.Zero;
    }
}
