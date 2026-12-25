using System.Numerics;

namespace Vlbs.Server.Sim
{
    public sealed partial class CollisionWorld
    {
        internal bool FindDeepestCapsulePenetration(
            Vector3 feetPosition, in CapsuleShape shape, int mask,
            out Vector3 normal, out float depth, out Vector3 point,
            out int shapeKey, out int layer, out int platformIndex)
        {
            normal = Vector3.Zero;
            depth = 0f;
            point = Vector3.Zero;
            shapeKey = -1;
            layer = -1;
            platformIndex = -1;
            Vector3 min = new Vector3(feetPosition.X - shape.Radius, feetPosition.Y, feetPosition.Z - shape.Radius);
            Vector3 max = new Vector3(feetPosition.X + shape.Radius, feetPosition.Y + shape.Height, feetPosition.Z + shape.Radius);
            int candidateCount = GatherCandidates(min, max, mask, out bool allShapes);
            for (int sample = 0; sample < CapsuleShape.SphereSamples; sample++)
            {
                Vector3 center = shape.SphereCenter(feetPosition, sample);
                ScanStaticShapes(center, shape.Radius, mask, candidateCount, allShapes,
                    ref normal, ref depth, ref point, ref shapeKey, ref layer);
                for (int d = 0; d < _dynCount; d++)
                {
                    TestDynamicBox(d, center, shape.Radius, mask,
                        ref normal, ref depth, ref point, ref shapeKey, ref layer, ref platformIndex);
                }
            }
            return depth > 0f;
        }

        public bool OverlapsCapsule(Vector3 feetPosition, in CapsuleShape shape, int mask, out SimGroundHit hit)
        {
            bool overlap = FindDeepestCapsulePenetration(
                feetPosition, shape, mask,
                out Vector3 normal, out float depth, out Vector3 point,
                out int shapeKey, out int layer, out int platformIndex);
            hit = default;
            if (!overlap)
            {
                return false;
            }
            hit.Hit = true;
            hit.Normal = normal;
            hit.Point = point;
            hit.Layer = layer;
            hit.ShapeKey = shapeKey;
            hit.PlatformIndex = platformIndex;
            return true;
        }

        public bool HasGround(Vector3 feetPosition, in CapsuleShape shape, int mask, out SimGroundHit hit)
        {
            float distance = shape.SkinWidth + 0.001f;
            Vector3 center = new Vector3(
                feetPosition.X,
                feetPosition.Y + shape.Radius - distance,
                feetPosition.Z);
            const float touchTolerance = 0.0005f;
            bool found = SphereContact(center, shape.Radius + touchTolerance, mask,
                out Vector3 normal, out float depth, out Vector3 point,
                out int shapeKey, out int layer, out int platformIndex);
            hit = default;
            if (!found)
            {
                return false;
            }
            hit.Hit = true;
            hit.Normal = normal;
            hit.Point = point;
            hit.Layer = layer;
            hit.ShapeKey = shapeKey;
            hit.PlatformIndex = platformIndex;
            return true;
        }

        internal bool SphereContact(
            Vector3 center, float radius, int mask,
            out Vector3 normal, out float depth, out Vector3 point,
            out int shapeKey, out int layer, out int platformIndex)
        {
            normal = Vector3.Zero;
            depth = 0f;
            point = Vector3.Zero;
            shapeKey = -1;
            layer = -1;
            platformIndex = -1;
            Vector3 extent = new Vector3(radius);
            int candidateCount = GatherCandidates(center - extent, center + extent, mask, out bool allShapes);
            ScanStaticShapes(center, radius, mask, candidateCount, allShapes,
                ref normal, ref depth, ref point, ref shapeKey, ref layer);
            for (int d = 0; d < _dynCount; d++)
            {
                TestDynamicBox(d, center, radius, mask,
                    ref normal, ref depth, ref point, ref shapeKey, ref layer, ref platformIndex);
            }
            return depth > 0f;
        }

        private int GatherCandidates(Vector3 min, Vector3 max, int mask, out bool allShapes)
        {
            allShapes = false;
            if (_grid == null)
            {
                return 0;
            }
            int count = _grid.Query(min, max, _candidates, CandidateCapacity, out allShapes);
            return allShapes ? 0 : count;
        }

        private void ScanStaticShapes(
            Vector3 center, float radius, int mask, int candidateCount, bool allShapes,
            ref Vector3 bestNormal, ref float bestDepth, ref Vector3 bestPoint, ref int bestKey, ref int bestLayer)
        {
            if (allShapes)
            {
                ScanAllStatic(center, radius, mask, ref bestNormal, ref bestDepth, ref bestPoint, ref bestKey, ref bestLayer);
                return;
            }
            for (int i = 0; i < candidateCount; i++)
            {
                TestStaticCandidate(_candidates[i], center, radius, mask,
                    ref bestNormal, ref bestDepth, ref bestPoint, ref bestKey, ref bestLayer);
            }
        }

        private void ScanAllStatic(
            Vector3 center, float radius, int mask,
            ref Vector3 bestNormal, ref float bestDepth, ref Vector3 bestPoint, ref int bestKey, ref int bestLayer)
        {
            int total = StaticShapeCount();
            for (int key = 0; key < total; key++)
            {
                TestStaticCandidate(key, center, radius, mask, ref bestNormal, ref bestDepth, ref bestPoint, ref bestKey, ref bestLayer);
            }
        }

        private void TestStaticCandidate(
            int key, Vector3 center, float radius, int mask,
            ref Vector3 bestNormal, ref float bestDepth, ref Vector3 bestPoint, ref int bestKey, ref int bestLayer)
        {
            bool hit;
            Vector3 normal;
            float depth;
            Vector3 point;
            int layer;
            if (key < _boxCount)
            {
                layer = _boxLayer[key];
                if (!IsLayerAllowed(mask, layer))
                {
                    return;
                }
                hit = CapsuleMath.SphereVsBox(center, radius,
                    _boxCenter[key], _boxHalf[key], _boxAxisX[key], _boxAxisY[key], _boxAxisZ[key],
                    out normal, out depth, out point);
            }
            else
            {
                int triangle = key - _boxCount;
                layer = _triLayer[triangle];
                if (!IsLayerAllowed(mask, layer))
                {
                    return;
                }
                hit = CapsuleMath.SphereVsTriangle(center, radius,
                    _triA[triangle], _triB[triangle], _triC[triangle],
                    out normal, out depth, out point);
            }
            if (hit)
            {
                KeepDeepestHit(normal, depth, point, key, layer,
                    ref bestNormal, ref bestDepth, ref bestPoint, ref bestKey, ref bestLayer);
            }
        }

        private static void KeepDeepestHit(
            Vector3 normal, float depth, Vector3 point, int key, int layer,
            ref Vector3 bestNormal, ref float bestDepth, ref Vector3 bestPoint, ref int bestKey, ref int bestLayer)
        {
            if (depth <= bestDepth)
            {
                return;
            }
            bestDepth = depth;
            bestNormal = normal;
            bestPoint = point;
            bestKey = key;
            bestLayer = layer;
        }

        private void TestDynamicBox(
            int index, Vector3 center, float radius, int mask,
            ref Vector3 bestNormal, ref float bestDepth, ref Vector3 bestPoint,
            ref int bestKey, ref int bestLayer, ref int bestPlatform)
        {
            int layer = _dynLayer[index];
            if (!IsLayerAllowed(mask, layer))
            {
                return;
            }
            if (!CapsuleMath.SphereVsBox(center, radius,
                _dynCenter[index], _dynHalf[index], _dynAxisX[index], _dynAxisY[index], _dynAxisZ[index],
                out Vector3 normal, out float depth, out Vector3 point))
            {
                return;
            }
            if (depth > bestDepth)
            {
                bestDepth = depth;
                bestNormal = normal;
                bestPoint = point;
                bestKey = unchecked((int)0x40000000) | index;
                bestLayer = layer;
                bestPlatform = layer == SimConstants.PlatformLayer ? index : -1;
            }
        }
    }
}
