using System;
using System.Numerics;

namespace Vlbs.Server.Sim
{
    /// <summary>Перенос MB025.Update: ввод, взгляд, прыжок, bhop и surf.</summary>
    internal static class PlayerController
    {
        public static bool Update(ref SimActor actor, in SimInput input, float deltaTime)
        {
            UpdateInput(ref actor, in input);
            UpdateLook(ref actor, in input);
            if (input.SurfJump && Has(actor.Flags, SimActorFlags.Flag72))
            {
                actor.Flags |= SimActorFlags.Flag73;
            }
            UpdateJump(ref actor, in input);
            UpdateBhop(ref actor, deltaTime);
            return UpdateSurf(ref actor);
        }

        private static void UpdateInput(ref SimActor actor, in SimInput input)
        {
            if (!Has(actor.Flags, SimActorFlags.Flag56))
            {
                actor.InputX = 0f;
                actor.InputY = 0f;
                actor.ControllerInputY = 0f;
                return;
            }
            float x = input.MoveX;
            float y = input.MoveY;
            float length = MathF.Sqrt(x * x + y * y);
            if (length <= 1e-5f)
            {
                x = 0f;
                y = 0f;
            }
            else
            {
                x /= length;
                y /= length;
            }
            if (Has(actor.Flags, SimActorFlags.Flag61))
            {
                x *= SimConstants.SlowWalkScale;
                y *= SimConstants.SlowWalkScale;
            }
            actor.ControllerInputY = y;
            if (y < 0f)
            {
                x *= actor.BackwardScale;
                y *= actor.BackwardScale;
            }
            actor.InputX = x;
            actor.InputY = y;
        }

        private static void UpdateLook(ref SimActor actor, in SimInput input)
        {
            if (!input.HasView || !Has(actor.Flags, SimActorFlags.Flag57))
            {
                return;
            }
            actor.Yaw = input.Yaw;
            actor.Pitch = CapsuleMath.Clamp(input.Pitch, -90f, 90f);
        }

        private static void UpdateJump(ref SimActor actor, in SimInput input)
        {
            if (input.JumpHeld)
            {
                actor.Flags |= SimActorFlags.Flag74;
            }
            else
            {
                actor.Flags &= ~SimActorFlags.Flag74;
            }
            if (Has(actor.Flags, SimActorFlags.Flag70))
            {
                if (IsGroundedProp(actor))
                {
                    if (CanJump(actor))
                    {
                        Jump(ref actor);
                    }
                }
                else
                {
                    SetJumpBuffer(ref actor);
                }
                return;
            }
            if (Has(actor.Flags, SimActorFlags.Flag74)
                && !Has(actor.Flags, SimActorFlags.Flag62)
                && !Has(actor.Flags, SimActorFlags.Flag63))
            {
                if (CanJump(actor))
                {
                    Jump(ref actor);
                }
            }
            else
            {
                SetJumpBuffer(ref actor);
            }
        }

        private static bool IsGroundedProp(in SimActor actor)
        {
            if (Has(actor.Flags, SimActorFlags.Flag63) || Has(actor.Flags, SimActorFlags.Flag72))
            {
                return false;
            }
            return actor.Grounded;
        }

        private static bool CanJump(in SimActor actor)
        {
            // cryptoBool5 в Player.prefab выключен, ветки двойного прыжка не активны.
            if (actor.CryptoBool3)
            {
                return true;
            }
            if (!actor.Grounded || !actor.CryptoBool4)
            {
                return false;
            }
            return actor.GroundAngleDeg <= SimConstants.SlopeLimit;
        }

        private static void Jump(ref SimActor actor)
        {
            actor.CryptoBool4 = false;
            if (!actor.CryptoBool3 || IsGroundedProp(actor))
            {
                actor.Velocity.Y = actor.JumpSpeed;
                actor.GroundPositionY = actor.Position.Y;
            }
        }

        private static void SetJumpBuffer(ref SimActor actor)
        {
            actor.CryptoBool4 = true;
        }

        private static void UpdateBhop(ref SimActor actor, float deltaTime)
        {
            if (!Has(actor.Flags, SimActorFlags.Flag68))
            {
                return;
            }
            bool shouldSpeedUp = !IsGroundedProp(actor)
                && actor.ActualVelocity.LengthSquared() > SimConstants.BhopAirMinSpeedSq;
            if (shouldSpeedUp)
            {
                if (!actor.BhopTweenActive)
                {
                    StartBhopTween(ref actor, SimConstants.BhopFastAccel, SimConstants.BhopFastSeconds);
                }
            }
            else if (actor.BhopTweenActive)
            {
                StartBhopTween(ref actor, SimConstants.BhopNormalAccel, SimConstants.BhopSlowSeconds);
                actor.BhopTweenActive = false;
            }
            AdvanceBhopTween(ref actor, deltaTime);
        }

        private static void StartBhopTween(ref SimActor actor, float targetAccel, float duration)
        {
            actor.BhopTweenActive = true;
            actor.BhopStartAccel = actor.MoveAccel;
            actor.BhopElapsed = 0f;
            actor.BhopDuration = duration;
            actor.BhopTarget = targetAccel;
        }

        private static void AdvanceBhopTween(ref SimActor actor, float deltaTime)
        {
            if (actor.BhopDuration <= 0f)
            {
                return;
            }
            if (actor.BhopElapsed < actor.BhopDuration)
            {
                actor.BhopElapsed += deltaTime;
                if (actor.BhopElapsed > actor.BhopDuration)
                {
                    actor.BhopElapsed = actor.BhopDuration;
                }
            }
            float t = actor.BhopElapsed / actor.BhopDuration;
            float eased = t * (2f - t);
            actor.MoveAccel = actor.BhopStartAccel + (actor.BhopTarget - actor.BhopStartAccel) * eased;
        }

        private static bool UpdateSurf(ref SimActor actor)
        {
            if (!Has(actor.Flags, SimActorFlags.Flag71))
            {
                return false;
            }
            if (Has(actor.Flags, SimActorFlags.Flag73))
            {
                actor.Flags &= ~(SimActorFlags.Flag72 | SimActorFlags.Flag73);
                actor.SurfSpeed = 0f;
                return true;
            }
            UpdateSurfCharge(ref actor);
            ApplySurfPush(ref actor);
            return false;
        }

        private static void UpdateSurfCharge(ref SimActor actor)
        {
            bool onSlope = actor.GroundAngleDeg > SimConstants.SurfSlopeDegrees && actor.Grounded;
            if (onSlope)
            {
                if (!Has(actor.Flags, SimActorFlags.Flag72))
                {
                    float speed = actor.ActualVelocity.Length();
                    actor.SurfSpeed += SimConstants.SurfBuildPerTick
                        + speed * SimConstants.SurfBuildPerTick;
                }
                else
                {
                    actor.SurfSpeed += SimConstants.SurfBuildPerTick;
                }
                actor.Flags |= SimActorFlags.Flag72;
            }
            else if (actor.GroundAngleDeg < SimConstants.SurfSlopeDegrees && actor.Grounded)
            {
                actor.Flags &= ~SimActorFlags.Flag72;
                actor.SurfSpeed = 0f;
            }
            else if (actor.SurfSpeed > 0f)
            {
                actor.Flags &= ~SimActorFlags.Flag72;
                actor.SurfSpeed -= SimConstants.SurfBuildPerTick / SimConstants.SurfDecayDivisor;
            }
            actor.SurfSpeed = CapsuleMath.Clamp(actor.SurfSpeed, 0f, SimConstants.SurfMax);
        }

        private static void ApplySurfPush(ref SimActor actor)
        {
            if (actor.SurfSpeed <= 0f)
            {
                return;
            }
            Vector3 forward = CapsuleMath.CameraForward(actor.Yaw, actor.Pitch);
            float push = actor.SurfSpeed * SimConstants.SurfImpulseScale
                + actor.ControllerInputY * SimConstants.SurfInputScale;
            actor.Impulse += forward * push;
        }

        private static bool Has(SimActorFlags flags, SimActorFlags flag)
        {
            return (flags & flag) != 0;
        }
    }
}
