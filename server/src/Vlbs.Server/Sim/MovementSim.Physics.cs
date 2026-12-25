using System;
using System.Numerics;

namespace Vlbs.Server.Sim
{
    public sealed partial class MovementSim
    {
        private static void UpdateGroundMovement(ref SimActor actor)
        {
            if (actor.CryptoBool3)
            {
                UpdateSpecialMovement(ref actor);
            }
            else
            {
                UpdateWalkMovement(ref actor);
            }
            CapsuleMath.ZeroTiny(ref actor.Velocity, SimConstants.ZeroTiny);
        }

        private static void UpdateWalkMovement(ref SimActor actor)
        {
            float slopeFactor = ComputeSlopeFactor(actor);
            float control = actor.Grounded ? 1f : actor.AirControl;
            float accel = actor.MoveAccel * SimConstants.InputAccel;
            Vector3 forward = CapsuleMath.YawForward(actor.Yaw);
            Vector3 right = CapsuleMath.YawRight(actor.Yaw);
            actor.Velocity += actor.InputY * (forward * accel * control * slopeFactor);
            actor.Velocity += actor.InputX * (right * accel * control * slopeFactor);
            float drag = 1f + actor.Drag * control;
            actor.Velocity.X /= drag;
            actor.Velocity.Z /= drag;
        }

        private static float ComputeSlopeFactor(in SimActor actor)
        {
            if (!actor.Grounded)
            {
                return 1f;
            }
            float angle = CapsuleMath.AngleDegrees(actor.GroundNormal, actor.Velocity);
            float factor = 1f + (1f - angle / 90f);
            if (MathF.Abs(1f - factor) < 0.01f)
            {
                return 1f;
            }
            if (factor > 1f)
            {
                if (actor.Fast6 == 1f)
                {
                    return (1f / factor) * actor.SlopeMultiplier;
                }
                return factor * actor.Fast6;
            }
            float result = actor.Fast5 == 1f ? factor * actor.SlopeMultiplier : factor * actor.Fast5;
            if (actor.GroundAngleDeg > SimConstants.SlopeLimit)
            {
                result = 0f;
            }
            return result;
        }

        private static void UpdateSpecialMovement(ref SimActor actor)
        {
            float accel = actor.MoveAccel * SimConstants.InputAccel;
            Vector3 forward = CapsuleMath.CameraForward(actor.Yaw, actor.Pitch);
            Vector3 right = CapsuleMath.YawRight(actor.Yaw);
            actor.Velocity += actor.InputY * (forward * accel);
            actor.Velocity += actor.InputX * (right * accel);
            float drag = 1f + actor.Drag;
            actor.Velocity.X /= drag;
            actor.Velocity.Z /= drag;
        }

        private void UpdateGravityAndQueue(ref SimActor actor, int slot)
        {
            float gravityStep = SimConstants.Gravity * (actor.GravityScale * SimConstants.GravityPerTickFactor);
            if (actor.Grounded && actor.GravityVelocity <= 0f)
            {
                actor.GravityVelocity = gravityStep;
            }
            else
            {
                actor.GravityVelocity += gravityStep;
            }
            if (actor.GravityVelocity < actor.GravityVelocityPrev)
            {
                actor.LandingGravity = actor.GravityVelocity;
            }
            actor.GravityVelocityPrev = actor.GravityVelocity;
            AdvanceImpulseQueue(ref actor, slot);
            actor.Impulse /= actor.ImpulseDamping;
        }

        private void AdvanceImpulseQueue(ref SimActor actor, int slot)
        {
            int baseIndex = slot * SimConstants.MaxTimedImpulseSteps;
            if (_impulseQueue[baseIndex] == Vector3.Zero)
            {
                return;
            }
            actor.Impulse += _impulseQueue[baseIndex];
            for (int i = 0; i < SimConstants.MaxTimedImpulseSteps - 1; i++)
            {
                _impulseQueue[baseIndex + i] = _impulseQueue[baseIndex + i + 1];
                if (_impulseQueue[baseIndex + i] == Vector3.Zero)
                {
                    break;
                }
            }
            _impulseQueue[baseIndex + SimConstants.MaxTimedImpulseSteps - 1] = Vector3.Zero;
        }

        private static void UpdateSlopeSlide(ref SimActor actor)
        {
            bool wasSliding = actor.Flag345;
            actor.Flag344 = false;
            if (!actor.Grounded)
            {
                actor.SlideStartTime = 0f;
                actor.Flag345 = false;
            }
            else if (actor.GroundAngleDeg > actor.SlopeLimitFast)
            {
                actor.Flag344 = true;
                UpdateSlidingOnSlope(ref actor);
                Vector3 down = -Vector3.UnitY;
                Vector3 slopeDown = Vector3.Cross(Vector3.Cross(actor.GroundNormal, down), actor.GroundNormal);
                actor.Impulse += slopeDown * actor.SlopeVelocity;
            }
            else
            {
                actor.SlideStartTime = 0f;
                actor.Flag345 = false;
                actor.SlopeVelocity = 0f;
            }
            if (actor.Velocity != Vector3.Zero)
            {
                actor.Flag344 = false;
            }
            if (actor.Flag345)
            {
                actor.LastSlideY = actor.Position.Y;
            }
            else if (wasSliding && !actor.Grounded)
            {
                actor.GravityVelocity = actor.Position.Y - actor.LastSlideY;
                actor.GravityVelocity = CapsuleMath.Clamp(actor.GravityVelocity, 0f, 0.001f);
            }
        }

        private static void UpdateSlidingOnSlope(ref SimActor actor)
        {
            if (actor.GroundAngleDeg <= SimConstants.SlopeLimit)
            {
                actor.SlopeVelocity = MathF.Max(actor.SlopeVelocity, actor.SlopeMultiplier * 0.001f);
                actor.SlideStartTime = 0f;
                actor.Flag345 = false;
                actor.SlopeVelocity = MathF.Abs(actor.SlopeVelocity) < SimConstants.ZeroTiny
                    ? 0f
                    : actor.SlopeVelocity / 1.05f;
                return;
            }
            if (actor.SlopeVelocity > 0.001f)
            {
                actor.Flag345 = true;
            }
            if (actor.SlideStartTime == 0f)
            {
                actor.SlideStartTime = actor.TimeSeconds;
            }
            float elapsed = actor.TimeSeconds - actor.SlideStartTime;
            actor.SlopeVelocity += actor.SlopeMultiplier * 0.001f * (elapsed * 0.125f);
            actor.SlopeVelocity = MathF.Max(actor.SlopeMultiplier * 0.001f, actor.SlopeVelocity);
        }

        private SimMoveResult MoveActor(
            ref SimActor actor, float deltaTime,
            out Vector3 target, out float stepDown, out bool hasGround, out SimGroundHit groundHit)
        {
            float scale = deltaTime * 60f;
            Vector3 move = actor.Impulse + actor.Velocity;
            move.Y += actor.GravityVelocity;
            stepDown = 0f;
            if (actor.Grounded && actor.Velocity.Y <= SimConstants.ZeroTiny)
            {
                stepDown = MathF.Max(_shape.StepOffset, CapsuleMath.HorizontalLength(move));
                move.Y -= stepDown;
            }
            target = actor.Position + move * scale;
            if (actor.PlatformIndex >= 0 && actor.PlatformLocalPos != Vector3.Zero
                && _world.TryGetPlatformPose(actor.PlatformIndex, out PlatformPose pose))
            {
                Vector3 worldPoint = pose.Center + Vector3.Transform(actor.PlatformLocalPos, pose.Rotation);
                CapsuleSolver.Move(_world, ref actor.Position, worldPoint - actor.Position, _shape, SimConstants.GroundMask);
            }
            SimMoveResult result = CapsuleSolver.Move(
                _world, ref actor.Position, move * scale, _shape, SimConstants.GroundMask);
            hasGround = _world.HasGround(actor.Position, _shape, SimConstants.GroundMask, out groundHit);
            actor.CurrentGroundKey = hasGround ? groundHit.ShapeKey : -1;
            if (hasGround)
            {
                actor.Grounded = true;
                actor.GroundNormal = groundHit.Normal;
                actor.GroundAngleDeg = CapsuleMath.AngleDegrees(groundHit.Normal, Vector3.UnitY);
            }
            else
            {
                actor.Grounded = false;
                actor.GroundNormal = Vector3.Zero;
                actor.GroundAngleDeg = 0f;
            }
            return result;
        }

        private void ResolveGroundContact(
            ref SimActor actor, in SimMoveResult move, Vector3 target, float stepDown,
            bool hasGround, in SimGroundHit groundHit, Vector3 tickStart, float deltaTime)
        {
            bool lostGround = !hasGround && actor.PrevGroundKey >= 0;
            if (lostGround)
            {
                LoseGround(ref actor, stepDown, deltaTime, ref target);
            }
            if (hasGround && actor.CurrentGroundKey != actor.PrevGroundKey)
            {
                float impact = ComputeLandingImpact(actor, tickStart, deltaTime);
                actor.DamageSpeed = impact;
                actor.GroundPositionY = actor.Position.Y;
                ApplyLandingImpact(ref actor, impact);
                actor.LandingGravity = 0f;
                actor.Velocity.Y = 0f;
                BindGroundPlatform(ref actor, in groundHit);
            }
            else
            {
                actor.DamageSpeed = 0f;
            }
            actor.PrevGroundKey = actor.CurrentGroundKey;
            if (move.HitWall && move.LastNormal.LengthSquared() > 1e-8f)
            {
                ProjectAgainstWall(ref actor.Velocity, move.LastNormal);
                ProjectAgainstWall(ref actor.Impulse, move.LastNormal);
            }
        }

        private void LoseGround(ref SimActor actor, float stepDown, float deltaTime, ref Vector3 target)
        {
            if (actor.PlatformIndex >= 0 && actor.PlatformLocalPos != Vector3.Zero
                && _world.TryGetPlatformPose(actor.PlatformIndex, out PlatformPose pose))
            {
                actor.Impulse += pose.Center - actor.PlatformLastPos;
                actor.PlatformIndex = -1;
                actor.PlatformLocalPos = Vector3.Zero;
            }
            if (stepDown != 0f)
            {
                Vector3 lift = Vector3.UnitY * (stepDown * (deltaTime * 60f));
                CapsuleSolver.Move(_world, ref actor.Position, lift, _shape, SimConstants.GroundMask);
                target += lift;
            }
        }

        private static float ComputeLandingImpact(in SimActor actor, Vector3 tickStart, float deltaTime)
        {
            if (!actor.CryptoBool3)
            {
                return -actor.LandingGravity;
            }
            float verticalSpeed = (actor.Position.Y - tickStart.Y) / deltaTime;
            return -verticalSpeed * 0.01f;
        }

        private static void ApplyLandingImpact(ref SimActor actor, float impact)
        {
            if (actor.GroundAngleDeg <= actor.SlopeLimitFast)
            {
                return;
            }
            actor.SlopeVelocity = impact * 0.25f;
            if (actor.GroundAngleDeg <= 85f)
            {
                return;
            }
            Vector3 push = actor.GroundNormal * impact;
            push.Y = 0f;
            actor.Velocity += push;
            actor.Grounded = false;
        }

        private void BindGroundPlatform(ref SimActor actor, in SimGroundHit groundHit)
        {
            if (groundHit.Layer != SimConstants.PlatformLayer || groundHit.PlatformIndex < 0)
            {
                actor.PlatformIndex = -1;
                actor.PlatformLocalPos = Vector3.Zero;
                return;
            }
            actor.PlatformIndex = groundHit.PlatformIndex;
            if (_world.TryGetPlatformPose(actor.PlatformIndex, out PlatformPose pose))
            {
                actor.PlatformYaw = pose.YawDegrees;
            }
        }

        private void UpdatePlatformCarry(ref SimActor actor)
        {
            if (actor.PlatformIndex < 0)
            {
                return;
            }
            if (!_world.TryGetPlatformPose(actor.PlatformIndex, out PlatformPose pose))
            {
                actor.PlatformIndex = -1;
                actor.PlatformLocalPos = Vector3.Zero;
                return;
            }
            Quaternion inverse = Quaternion.Conjugate(Quaternion.Normalize(pose.Rotation));
            actor.PlatformLocalPos = Vector3.Transform(actor.Position - pose.Center, inverse);
            actor.Yaw += CapsuleMath.DeltaAngle(actor.PlatformYaw, pose.YawDegrees);
            actor.PlatformYaw = pose.YawDegrees;
            actor.PlatformLastPos = pose.Center;
            actor.GroundPositionY = actor.Position.Y;
        }

        private static void ProjectAgainstWall(ref Vector3 value, Vector3 normal)
        {
            if (normal.Y > 0f)
            {
                // Крутой склон: гасим только горизонтальный заход, иначе проекция
                // подбрасывает актёра вверх и он заползает по склону.
                ProjectHorizontal(ref value, normal);
                return;
            }
            float lengthSquared = normal.LengthSquared();
            if (lengthSquared < 1e-12f)
            {
                return;
            }
            float dot = Vector3.Dot(value, normal) / lengthSquared;
            if (dot < 0f)
            {
                value -= normal * dot;
            }
        }

        private static void ProjectHorizontal(ref Vector3 value, Vector3 normal)
        {
            float length = MathF.Sqrt(normal.X * normal.X + normal.Z * normal.Z);
            if (length < 1e-5f)
            {
                return;
            }
            Vector3 horizontal = new Vector3(normal.X / length, 0f, normal.Z / length);
            float dot = Vector3.Dot(value, horizontal);
            if (dot < 0f)
            {
                value -= horizontal * dot;
            }
        }
    }
}
