using System;
using System.Numerics;

namespace Vlbs.Server.Sim
{
    /// <summary>Плоская хэш-сетка AABB статических коллайдеров (без аллокаций в запросе).</summary>
    internal sealed class SpatialGrid
    {
        private const float CellSize = 3f;
        private const int MaxCellsPerShape = 64;
        private const int MaxQueryCells = 64;

        private readonly Vector3 _origin;
        private readonly int _bucketMask;
        private readonly int[] _bucketHead;
        private readonly int[] _entryNext;
        private readonly int[] _entryShape;
        private readonly int[] _largeShapes;
        private readonly int _shapeCount;
        private readonly int[] _shapeStamp;
        private int _stamp;

        public SpatialGrid(Vector3[] shapeMin, Vector3[] shapeMax, int shapeCount)
        {
            _shapeCount = shapeCount;
            _shapeStamp = new int[shapeCount];
            _origin = ComputeOrigin(shapeMin, shapeMax, shapeCount);
            int bucketCount = 64;
            int target = shapeCount * 2;
            while (bucketCount < target && bucketCount < 16384)
            {
                bucketCount <<= 1;
            }
            _bucketMask = bucketCount - 1;
            _bucketHead = new int[bucketCount];
            for (int i = 0; i < bucketCount; i++)
            {
                _bucketHead[i] = -1;
            }
            int totalEntries = CountEntries(shapeMin, shapeMax, shapeCount, out int largeCount);
            _entryNext = new int[totalEntries];
            _entryShape = new int[totalEntries];
            _largeShapes = new int[largeCount];
            FillEntries(shapeMin, shapeMax, shapeCount);
        }

        private static Vector3 ComputeOrigin(Vector3[] min, Vector3[] max, int count)
        {
            if (count <= 0)
            {
                return Vector3.Zero;
            }
            Vector3 origin = min[0];
            for (int i = 1; i < count; i++)
            {
                origin = Vector3.Min(origin, min[i]);
            }
            return origin;
        }

        private int CountEntries(Vector3[] min, Vector3[] max, int count, out int largeCount)
        {
            int total = 0;
            largeCount = 0;
            for (int i = 0; i < count; i++)
            {
                int cells = CellSpan(min[i], max[i], out _, out _, out _, out _, out _, out _);
                if (cells > MaxCellsPerShape)
                {
                    largeCount++;
                }
                else
                {
                    total += cells;
                }
            }
            return total;
        }

        private int CellSpan(
            Vector3 min, Vector3 max,
            out int ix0, out int iy0, out int iz0, out int ix1, out int iy1, out int iz1)
        {
            ix0 = (int)MathF.Floor((min.X - _origin.X) / CellSize);
            iy0 = (int)MathF.Floor((min.Y - _origin.Y) / CellSize);
            iz0 = (int)MathF.Floor((min.Z - _origin.Z) / CellSize);
            ix1 = (int)MathF.Floor((max.X - _origin.X) / CellSize);
            iy1 = (int)MathF.Floor((max.Y - _origin.Y) / CellSize);
            iz1 = (int)MathF.Floor((max.Z - _origin.Z) / CellSize);
            return (ix1 - ix0 + 1) * (iy1 - iy0 + 1) * (iz1 - iz0 + 1);
        }

        private void FillEntries(Vector3[] min, Vector3[] max, int count)
        {
            int entryIndex = 0;
            int largeIndex = 0;
            for (int shape = 0; shape < count; shape++)
            {
                int cells = CellSpan(min[shape], max[shape],
                    out int ix0, out int iy0, out int iz0, out int ix1, out int iy1, out int iz1);
                if (cells > MaxCellsPerShape)
                {
                    _largeShapes[largeIndex++] = shape;
                    continue;
                }
                for (int ix = ix0; ix <= ix1; ix++)
                {
                    for (int iy = iy0; iy <= iy1; iy++)
                    {
                        for (int iz = iz0; iz <= iz1; iz++)
                        {
                            int bucket = Hash(ix, iy, iz) & _bucketMask;
                            _entryShape[entryIndex] = shape;
                            _entryNext[entryIndex] = _bucketHead[bucket];
                            _bucketHead[bucket] = entryIndex;
                            entryIndex++;
                        }
                    }
                }
            }
        }

        private static int Hash(int x, int y, int z)
        {
            unchecked
            {
                return (x * 73856093) ^ (y * 19349663) ^ (z * 83492791);
            }
        }

        public int Query(Vector3 min, Vector3 max, int[] output, int capacity, out bool fallbackAll)
        {
            fallbackAll = false;
            if (_shapeCount == 0)
            {
                return 0;
            }
            int cells = CellSpan(min, max, out int ix0, out int iy0, out int iz0, out int ix1, out int iy1, out int iz1);
            if (cells > MaxQueryCells)
            {
                fallbackAll = true;
                return 0;
            }
            BeginQueryStamp();
            int count = QueryCells(ix0, iy0, iz0, ix1, iy1, iz1, output, capacity, ref fallbackAll);
            if (fallbackAll)
            {
                return count;
            }
            for (int i = 0; i < _largeShapes.Length; i++)
            {
                count = AppendShape(_largeShapes[i], output, capacity, count, ref fallbackAll);
                if (fallbackAll)
                {
                    break;
                }
            }
            return count;
        }

        private void BeginQueryStamp()
        {
            _stamp++;
            if (_stamp == int.MaxValue)
            {
                Array.Clear(_shapeStamp, 0, _shapeStamp.Length);
                _stamp = 1;
            }
        }

        private int QueryCells(
            int ix0, int iy0, int iz0, int ix1, int iy1, int iz1,
            int[] output, int capacity, ref bool fallbackAll)
        {
            int count = 0;
            for (int ix = ix0; ix <= ix1; ix++)
            {
                for (int iy = iy0; iy <= iy1; iy++)
                {
                    for (int iz = iz0; iz <= iz1; iz++)
                    {
                        int entry = _bucketHead[Hash(ix, iy, iz) & _bucketMask];
                        while (entry >= 0)
                        {
                            count = AppendShape(_entryShape[entry], output, capacity, count, ref fallbackAll);
                            if (fallbackAll)
                            {
                                return count;
                            }
                            entry = _entryNext[entry];
                        }
                    }
                }
            }
            return count;
        }

        private int AppendShape(int shape, int[] output, int capacity, int count, ref bool fallbackAll)
        {
            if (_shapeStamp[shape] == _stamp)
            {
                return count;
            }
            _shapeStamp[shape] = _stamp;
            if (count >= capacity)
            {
                fallbackAll = true;
                return count;
            }
            output[count] = shape;
            return count + 1;
        }
    }
}
