using System;
using System.Numerics;

namespace Vlbs.Server.Sim
{
    /// <summary>Детерминированный аналог CharacterController.Move: свип-подшаги, депенетрация, ступени, склоны.</summary>
    internal static class CapsuleSolver
    {
        private const int MaxSubSteps = 64;
        private const int MaxResolveIterations = 4;
        private const int StepProbes = 6;
        private const float ContactEpsilon = 0.001f;

        public static SimMoveResult Move(
            CollisionWorld world, ref Vector3 position, Vector3 displacement,
            in CapsuleShape shape, int mask)
        {
            SimMoveResult result = default;
            result.LastNormal = Vector3.Zero;
            float length = displacement.Length();
            if (length < 1e-7f)
            {
                return result;
            }
            int steps = ComputeSubStepCount(length, shape.Radius);
            Vector3 subStep = displacement / steps;
            float horizontalRequested = CapsuleMath.HorizontalLength(subStep);
            for (int step = 0; step < steps; step++)
            {
                StepOnce(world, ref position, subStep, horizontalRequested, shape, mask, ref result);
            }
            return result;
        }

        private static int ComputeSubStepCount(float length, float radius)
        {
            float maxSubStep = MathF.Max(radius * 0.5f, 0.05f);
            int steps = (int)MathF.Ceiling(length / maxSubStep);
            if (steps < 1)
            {
                return 1;
            }
            return Math.Min(steps, MaxSubSteps);
        }

        private static void StepOnce(
            CollisionWorld world, ref Vector3 position, Vector3 subStep,
            float horizontalRequested, in CapsuleShape shape, int mask, ref SimMoveResult result)
        {
            Vector3 start = position;
            position += subStep;
            ResolvePenetration(world, ref position, shape, mask,
                out Vector3 normal, out bool blockedWall);
            if (!blockedWall)
            {
                return;
            }
            result.HitWall = true;
            result.LastNormal = normal;
            if (horizontalRequested < 1e-5f || shape.StepOffset <= 0f)
            {
                return;
            }
            float progress = CapsuleMath.HorizontalLength(position - start);
            if (progress >= horizontalRequested * 0.98f)
            {
                return;
            }
            if (!TryStepUp(world, start, subStep, shape, mask, out Vector3 stepped))
            {
                return;
            }
            position = stepped;
            result.SteppedUp = true;
            result.HitWall = false;
            result.LastNormal = Vector3.Zero;
        }

        private static void ResolvePenetration(
            CollisionWorld world, ref Vector3 position, in CapsuleShape shape, int mask,
            out Vector3 lastNormal, out bool blockedWall)
        {
            lastNormal = Vector3.Zero;
            blockedWall = false;
            float cosSlope = shape.CosSlopeLimit;
            for (int iteration = 0; iteration < MaxResolveIterations; iteration++)
            {
                if (!world.FindDeepestCapsulePenetration(
                    position, shape, mask,
                    out Vector3 normal, out float depth, out _,
                    out _, out _, out _))
                {
                    break;
                }
                if (normal.Y >= cosSlope && normal.Y > 0f)
                {
                    position.Y += depth / MathF.Max(normal.Y, 0.1f);
                    continue;
                }
                lastNormal = normal;
                if (normal.Y < 0f)
                {
                    position += normal * depth;
                    blockedWall = true;
                    continue;
                }
                PushHorizontal(ref position, normal, depth);
                blockedWall = true;
            }
        }

        private static void PushHorizontal(ref Vector3 position, Vector3 normal, float depth)
        {
            float horizontal = MathF.Sqrt(normal.X * normal.X + normal.Z * normal.Z);
            if (horizontal < 1e-5f)
            {
                position += normal * depth;
                return;
            }
            float push = depth / horizontal;
            position.X += normal.X * push;
            position.Z += normal.Z * push;
        }

        private static bool TryStepUp(
            CollisionWorld world, Vector3 start, Vector3 subStep, in CapsuleShape shape, int mask,
            out Vector3 steppedPosition)
        {
            steppedPosition = start;
            Vector3 flat = new Vector3(subStep.X, 0f, subStep.Z);
            float requested = flat.Length();
            if (requested < 1e-5f)
            {
                return false;
            }
            Vector3 direction = flat / requested;
            float lift = shape.StepOffset + ContactEpsilon;
            Vector3 lifted = start + Vector3.UnitY * lift;
            if (world.FindDeepestCapsulePenetration(lifted, shape, mask,
                out _, out _, out _, out _, out _, out _))
            {
                return false;
            }
            // Медленный шаг упирается в ребро: сфера не достаёт до верхней грани,
            // поэтому пробуем сдвиг вперёд дальше запрошенного — до радиуса капсулы.
            float maxForward = MathF.Max(requested, shape.Radius);
            float stride = (maxForward - requested) / StepProbes;
            for (int probe = 0; probe <= StepProbes; probe++)
            {
                float distance = requested + stride * probe;
                if (TryStepUpAt(world, lifted, direction, distance, shape, mask, start.Y, out Vector3 landed))
                {
                    steppedPosition = landed;
                    return true;
                }
            }
            return false;
        }

        private static bool TryStepUpAt(
            CollisionWorld world, Vector3 lifted, Vector3 direction, float distance,
            in CapsuleShape shape, int mask, float startY, out Vector3 landed)
        {
            landed = lifted;
            Vector3 air = lifted + direction * distance;
            if (!ResolveAtHeight(world, ref air, shape, mask))
            {
                return false;
            }
            float maxDrop = shape.StepOffset + ContactEpsilon + 0.05f;
            if (!CastDown(world, air, shape, mask, maxDrop, out Vector3 feet, out Vector3 normal))
            {
                return false;
            }
            if (normal.Y < shape.CosSlopeLimit)
            {
                return false;
            }
            // На ребре сфера может дать проходимую нормаль, а штатный ground-check
            // (он выше пятки на SkinWidth) — крутую; принимаем только устойчивую площадку.
            if (!world.HasGround(feet, shape, mask, out SimGroundHit ground)
                || ground.Normal.Y < shape.CosSlopeLimit)
            {
                return false;
            }
            float rise = feet.Y - startY;
            if (rise <= 0.005f || rise > shape.StepOffset + 0.01f)
            {
                return false;
            }
            landed = feet;
            return true;
        }

        private static bool ResolveAtHeight(
            CollisionWorld world, ref Vector3 position, in CapsuleShape shape, int mask)
        {
            for (int iteration = 0; iteration < MaxResolveIterations; iteration++)
            {
                if (!world.FindDeepestCapsulePenetration(
                    position, shape, mask,
                    out Vector3 normal, out float depth, out _,
                    out _, out _, out _))
                {
                    return true;
                }
                if (normal.Y < 0f)
                {
                    return false;
                }
                PushHorizontal(ref position, normal, depth);
            }
            return !world.FindDeepestCapsulePenetration(
                position, shape, mask, out _, out _, out _, out _, out _, out _);
        }

        private static bool CastDown(
            CollisionWorld world, Vector3 feetPosition, in CapsuleShape shape, int mask,
            float maxDrop, out Vector3 landedFeet, out Vector3 normal)
        {
            landedFeet = feetPosition;
            normal = Vector3.Zero;
            float queryRadius = shape.Radius + ContactEpsilon;
            Vector3 bottom = shape.BottomSphereCenter(feetPosition);
            if (TestDown(world, bottom, queryRadius, mask, out normal))
            {
                landedFeet = new Vector3(feetPosition.X, feetPosition.Y - ContactEpsilon, feetPosition.Z);
                return true;
            }
            Vector3 lowest = bottom - Vector3.UnitY * maxDrop;
            if (!TestDown(world, lowest, queryRadius, mask, out normal))
            {
                return false;
            }
            float low = 0f;
            float high = maxDrop;
            for (int i = 0; i < 8; i++)
            {
                float mid = (low + high) * 0.5f;
                if (TestDown(world, bottom - Vector3.UnitY * mid, queryRadius, mask, out normal))
                {
                    high = mid;
                }
                else
                {
                    low = mid;
                }
            }
            TestDown(world, bottom - Vector3.UnitY * high, queryRadius, mask, out normal);
            landedFeet = new Vector3(feetPosition.X, feetPosition.Y - high - ContactEpsilon, feetPosition.Z);
            return true;
        }

        private static bool TestDown(
            CollisionWorld world, Vector3 sphereCenter, float radius, int mask, out Vector3 normal)
        {
            return world.SphereContact(sphereCenter, radius, mask,
                out normal, out _, out _, out _, out _, out _);
        }
    }
}
