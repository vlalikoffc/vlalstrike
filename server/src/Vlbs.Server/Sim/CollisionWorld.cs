using System;
using System.Collections.Generic;
using System.Numerics;
using Vlbs.Server.Map;

namespace Vlbs.Server.Sim
{
    /// <summary>Плоские массивы статических OBB/треугольников из Map + кинематические коробки (слой 28).</summary>
    public sealed partial class CollisionWorld
    {
        private const int CandidateCapacity = 1024;

        private readonly List<BoxEntry> _boxes = new List<BoxEntry>();
        private readonly List<TriangleEntry> _triangles = new List<TriangleEntry>();

        private int _boxCount;
        private int _triCount;
        private Vector3[] _boxCenter;
        private Vector3[] _boxHalf;
        private Vector3[] _boxAxisX;
        private Vector3[] _boxAxisY;
        private Vector3[] _boxAxisZ;
        private int[] _boxLayer;

        private Vector3[] _triA;
        private Vector3[] _triB;
        private Vector3[] _triC;
        private int[] _triLayer;

        private Vector3[] _shapeMin;
        private Vector3[] _shapeMax;
        private SpatialGrid _grid;

        private Vector3[] _dynCenter = new Vector3[8];
        private Vector3[] _dynHalf = new Vector3[8];
        private Vector3[] _dynAxisX = new Vector3[8];
        private Vector3[] _dynAxisY = new Vector3[8];
        private Vector3[] _dynAxisZ = new Vector3[8];
        private Quaternion[] _dynRotation = new Quaternion[8];
        private float[] _dynYaw = new float[8];
        private int[] _dynLayer = new int[8];
        private int _dynCount;

        private readonly int[] _candidates = new int[CandidateCapacity];

        private struct BoxEntry
        {
            public Vector3 Center;
            public Vector3 Half;
            public Vector3 AxisX;
            public Vector3 AxisY;
            public Vector3 AxisZ;
            public int Layer;
        }

        private struct TriangleEntry
        {
            public Vector3 A;
            public Vector3 B;
            public Vector3 C;
            public int Layer;
        }

        public CollisionWorld()
        {
        }

        public int StaticBoxCount
        {
            get { return _boxCount; }
        }

        public int StaticTriangleCount
        {
            get { return _triCount; }
        }

        public int KinematicBoxCount
        {
            get { return _dynCount; }
        }

        public static CollisionWorld FromMap(string mapIdOrSceneName)
        {
            return FromGeometry(MapRegistry.Shared.GetGeometry(mapIdOrSceneName));
        }

        public static CollisionWorld FromGeometry(MapCollisionGeometry geometry)
        {
            if (geometry == null)
            {
                throw new ArgumentNullException(nameof(geometry));
            }
            CollisionWorld world = new CollisionWorld();
            world.LoadGeometry(geometry);
            world.Build();
            return world;
        }

        private void LoadGeometry(MapCollisionGeometry geometry)
        {
            LoadBoxes(geometry);
            LoadMeshTriangles(geometry);
        }

        private void LoadBoxes(MapCollisionGeometry geometry)
        {
            for (int i = 0; i < geometry.BoxCount; i++)
            {
                int flags = geometry.BoxFlags[i];
                bool enabled = (flags & 2) != 0 && (flags & 4) != 0 && (flags & 1) == 0;
                if (!enabled)
                {
                    continue;
                }
                Vector3 center = ReadVector3(geometry.BoxCenters, i);
                Vector3 half = ReadVector3(geometry.BoxHalfExtents, i);
                Quaternion rotation = ReadQuaternion(geometry.BoxRotations, i);
                if (!IsFinite(center) || !IsFinite(half) || !IsFinite(rotation))
                {
                    continue;
                }
                AddStaticBox(center, half, rotation, geometry.BoxLayers[i]);
            }
        }

        private void LoadMeshTriangles(MapCollisionGeometry geometry)
        {
            for (int i = 0; i < geometry.MeshColliderCount; i++)
            {
                int flags = geometry.MeshColliderFlags[i];
                bool enabled = (flags & 4) != 0 && (flags & 8) != 0 && (flags & 2) == 0 && (flags & 32) == 0;
                if (!enabled)
                {
                    continue;
                }
                int start = geometry.MeshColliderTriangleStart[i];
                int count = geometry.MeshColliderTriangleCount[i];
                int layer = geometry.MeshColliderLayers[i];
                AddMeshTriangles(geometry, start, count, layer);
            }
        }

        private void AddMeshTriangles(MapCollisionGeometry geometry, int start, int count, int layer)
        {
            for (int t = 0; t < count; t++)
            {
                int triangle = start + t;
                if (triangle < 0 || triangle >= geometry.TriangleCount)
                {
                    continue;
                }
                int offset = triangle * 9;
                Vector3 a = ReadTriangleVertex(geometry.TriangleVertices, offset);
                Vector3 b = ReadTriangleVertex(geometry.TriangleVertices, offset + 3);
                Vector3 c = ReadTriangleVertex(geometry.TriangleVertices, offset + 6);
                if (!IsFinite(a) || !IsFinite(b) || !IsFinite(c))
                {
                    continue;
                }
                AddStaticTriangle(a, b, c, layer);
            }
        }

        public void AddStaticBox(Vector3 center, Vector3 halfExtents, Quaternion rotation, int layer)
        {
            if (!IsFinite(rotation) || rotation.LengthSquared() < 1e-8f)
            {
                rotation = Quaternion.Identity;
            }
            rotation = Quaternion.Normalize(rotation);
            BoxEntry entry = default;
            entry.Center = center;
            entry.Half = halfExtents;
            entry.AxisX = Vector3.Transform(Vector3.UnitX, rotation);
            entry.AxisY = Vector3.Transform(Vector3.UnitY, rotation);
            entry.AxisZ = Vector3.Transform(Vector3.UnitZ, rotation);
            entry.Layer = layer;
            _boxes.Add(entry);
        }

        public void AddStaticTriangle(Vector3 a, Vector3 b, Vector3 c, int layer)
        {
            TriangleEntry entry = default;
            entry.A = a;
            entry.B = b;
            entry.C = c;
            entry.Layer = layer;
            _triangles.Add(entry);
        }

        public int AddKinematicBox(Vector3 center, Vector3 halfExtents, Quaternion rotation, int layer = SimConstants.PlatformLayer)
        {
            EnsureDynamicCapacity();
            int index = _dynCount;
            _dynCount++;
            WriteKinematicBox(index, center, halfExtents, rotation, layer);
            return index;
        }

        public void UpdateKinematicBox(int index, Vector3 center, Quaternion rotation)
        {
            if (index < 0 || index >= _dynCount)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }
            WriteKinematicBox(index, center, _dynHalf[index], rotation, _dynLayer[index]);
        }

        public bool TryGetPlatformPose(int index, out PlatformPose pose)
        {
            if (index < 0 || index >= _dynCount)
            {
                pose = default;
                return false;
            }
            pose.Center = _dynCenter[index];
            pose.Rotation = _dynRotation[index];
            pose.YawDegrees = _dynYaw[index];
            return true;
        }

        private void EnsureDynamicCapacity()
        {
            if (_dynCount < _dynCenter.Length)
            {
                return;
            }
            int capacity = _dynCenter.Length * 2;
            Array.Resize(ref _dynCenter, capacity);
            Array.Resize(ref _dynHalf, capacity);
            Array.Resize(ref _dynAxisX, capacity);
            Array.Resize(ref _dynAxisY, capacity);
            Array.Resize(ref _dynAxisZ, capacity);
            Array.Resize(ref _dynRotation, capacity);
            Array.Resize(ref _dynYaw, capacity);
            Array.Resize(ref _dynLayer, capacity);
        }

        private void WriteKinematicBox(int index, Vector3 center, Vector3 halfExtents, Quaternion rotation, int layer)
        {
            if (!IsFinite(rotation) || rotation.LengthSquared() < 1e-8f)
            {
                rotation = Quaternion.Identity;
            }
            rotation = Quaternion.Normalize(rotation);
            _dynCenter[index] = center;
            _dynHalf[index] = halfExtents;
            _dynRotation[index] = rotation;
            _dynAxisX[index] = Vector3.Transform(Vector3.UnitX, rotation);
            _dynAxisY[index] = Vector3.Transform(Vector3.UnitY, rotation);
            _dynAxisZ[index] = Vector3.Transform(Vector3.UnitZ, rotation);
            Vector3 forward = Vector3.Transform(Vector3.UnitZ, rotation);
            _dynYaw[index] = MathF.Atan2(forward.X, forward.Z) * (180f / MathF.PI);
            _dynLayer[index] = layer;
        }

        public void Build()
        {
            BuildBoxes();
            BuildTriangles();
            BuildShapeBounds();
        }

        private void BuildBoxes()
        {
            _boxCount = _boxes.Count;
            _boxCenter = new Vector3[_boxCount];
            _boxHalf = new Vector3[_boxCount];
            _boxAxisX = new Vector3[_boxCount];
            _boxAxisY = new Vector3[_boxCount];
            _boxAxisZ = new Vector3[_boxCount];
            _boxLayer = new int[_boxCount];
            for (int i = 0; i < _boxCount; i++)
            {
                BoxEntry entry = _boxes[i];
                _boxCenter[i] = entry.Center;
                _boxHalf[i] = entry.Half;
                _boxAxisX[i] = entry.AxisX;
                _boxAxisY[i] = entry.AxisY;
                _boxAxisZ[i] = entry.AxisZ;
                _boxLayer[i] = entry.Layer;
            }
        }

        private void BuildTriangles()
        {
            _triCount = _triangles.Count;
            _triA = new Vector3[_triCount];
            _triB = new Vector3[_triCount];
            _triC = new Vector3[_triCount];
            _triLayer = new int[_triCount];
            for (int i = 0; i < _triCount; i++)
            {
                TriangleEntry entry = _triangles[i];
                _triA[i] = entry.A;
                _triB[i] = entry.B;
                _triC[i] = entry.C;
                _triLayer[i] = entry.Layer;
            }
        }

        private void BuildShapeBounds()
        {
            int staticCount = _boxCount + _triCount;
            _shapeMin = new Vector3[staticCount];
            _shapeMax = new Vector3[staticCount];
            for (int i = 0; i < _boxCount; i++)
            {
                ComputeBoxBounds(i, out _shapeMin[i], out _shapeMax[i]);
            }
            for (int i = 0; i < _triCount; i++)
            {
                Vector3 a = _triA[i];
                Vector3 b = _triB[i];
                Vector3 c = _triC[i];
                _shapeMin[_boxCount + i] = Vector3.Min(a, Vector3.Min(b, c));
                _shapeMax[_boxCount + i] = Vector3.Max(a, Vector3.Max(b, c));
            }
            _grid = new SpatialGrid(_shapeMin, _shapeMax, staticCount);
        }

        private void ComputeBoxBounds(int index, out Vector3 min, out Vector3 max)
        {
            Vector3 extent =
                Abs(_boxAxisX[index]) * _boxHalf[index].X +
                Abs(_boxAxisY[index]) * _boxHalf[index].Y +
                Abs(_boxAxisZ[index]) * _boxHalf[index].Z;
            min = _boxCenter[index] - extent;
            max = _boxCenter[index] + extent;
        }

        private int StaticShapeCount()
        {
            return _boxCount + _triCount;
        }

        internal static bool IsLayerAllowed(int mask, int layer)
        {
            if (layer < 0 || layer > 31)
            {
                return false;
            }
            return ((uint)mask & (1u << layer)) != 0;
        }

        private static Vector3 ReadVector3(float[] data, int index)
        {
            int offset = index * 3;
            if (offset + 2 >= data.Length)
            {
                return new Vector3(float.NaN);
            }
            return new Vector3(data[offset], data[offset + 1], data[offset + 2]);
        }

        private static Vector3 ReadTriangleVertex(float[] data, int offset)
        {
            if (offset + 2 >= data.Length)
            {
                return new Vector3(float.NaN);
            }
            return new Vector3(data[offset], data[offset + 1], data[offset + 2]);
        }

        private static Quaternion ReadQuaternion(float[] data, int index)
        {
            int offset = index * 4;
            if (offset + 3 >= data.Length)
            {
                return Quaternion.Identity;
            }
            return new Quaternion(data[offset], data[offset + 1], data[offset + 2], data[offset + 3]);
        }

        private static bool IsFinite(Vector3 value)
        {
            return float.IsFinite(value.X) && float.IsFinite(value.Y) && float.IsFinite(value.Z);
        }

        private static bool IsFinite(Quaternion value)
        {
            return float.IsFinite(value.X) && float.IsFinite(value.Y)
                && float.IsFinite(value.Z) && float.IsFinite(value.W);
        }

        private static Vector3 Abs(Vector3 value)
        {
            return new Vector3(MathF.Abs(value.X), MathF.Abs(value.Y), MathF.Abs(value.Z));
        }
    }
}
