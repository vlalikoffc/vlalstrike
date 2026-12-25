using System;
using System.Numerics;

namespace Vlbs.Server.Sim
{
    /// <summary>Детерминированный аналог MB226 FixedUpdate + MB025.Update с фиксированным тиком.</summary>
    public sealed partial class MovementSim
    {
        private readonly CollisionWorld _world;
        private readonly int _maxSlots;
        private readonly CapsuleShape _shape;
        private readonly Vector3[] _impulseQueue;

        public MovementSim(CollisionWorld world, int maxActorSlots = SimConstants.DefaultActorSlots)
        {
            if (world == null)
            {
                throw new ArgumentNullException(nameof(world));
            }
            if (maxActorSlots < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(maxActorSlots), "Число слотов должно быть ≥ 1");
            }
            _world = world;
            _maxSlots = maxActorSlots;
            _shape = CapsuleShape.Default;
            _impulseQueue = new Vector3[maxActorSlots * SimConstants.MaxTimedImpulseSteps];
        }

        public CollisionWorld World
        {
            get { return _world; }
        }

        public int MaxActorSlots
        {
            get { return _maxSlots; }
        }

        public void Step(ref SimActor actor, in SimInput input, float deltaTime = SimConstants.FixedDeltaTime)
        {
            if (!float.IsFinite(deltaTime) || deltaTime <= 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(deltaTime), "dt должен быть конечным и > 0");
            }
            int slot = ValidateSlot(actor.Slot);
            actor.TimeSeconds += deltaTime;
            actor.Tick++;
            ApplyModeTransitions(ref actor, slot);
            Vector3 tickStart = actor.Position;
            UpdateGroundMovement(ref actor);
            actor.Velocity.Y /= actor.VerticalDamping;
            UpdateGravityAndQueue(ref actor, slot);
            UpdateSlopeSlide(ref actor);
            SimMoveResult move = MoveActor(
                ref actor, deltaTime, out Vector3 target, out float stepDown,
                out bool hasGround, out SimGroundHit groundHit);
            ResolveGroundContact(ref actor, in move, target, stepDown, hasGround, in groundHit, tickStart, deltaTime);
            UpdatePlatformCarry(ref actor);
            actor.ActualVelocity = (actor.Position - tickStart) / deltaTime;
            actor.PrevPosition = tickStart;
            if (PlayerController.Update(ref actor, in input, deltaTime))
            {
                ResetMotionCore(ref actor, slot);
            }
        }

        public void ApplyImpulse(ref SimActor actor, Vector3 impulse)
        {
            ValidateSlot(actor.Slot);
            actor.Impulse += impulse;
        }

        public void ApplyTimedImpulse(ref SimActor actor, Vector3 impulse, float steps)
        {
            int slot = ValidateSlot(actor.Slot);
            if (!float.IsFinite(steps))
            {
                throw new ArgumentOutOfRangeException(nameof(steps));
            }
            float count = CapsuleMath.Clamp(steps, 1f, SimConstants.MaxTimedImpulseSteps);
            Vector3 perStep = impulse / count;
            actor.Impulse += perStep;
            int iterations = (int)MathF.Round(count) - 1;
            int baseIndex = slot * SimConstants.MaxTimedImpulseSteps;
            for (int i = 0; i < iterations && i < SimConstants.MaxTimedImpulseSteps - 1; i++)
            {
                _impulseQueue[baseIndex + i] += perStep;
            }
        }

        public void ResetMotion(ref SimActor actor)
        {
            int slot = ValidateSlot(actor.Slot);
            ResetMotionCore(ref actor, slot);
        }

        public void SetPosition(ref SimActor actor, Vector3 feetPosition)
        {
            ValidateSlot(actor.Slot);
            actor.Position = feetPosition;
            actor.PrevPosition = feetPosition;
            actor.GroundPositionY = feetPosition.Y;
            actor.PlatformIndex = -1;
            actor.PlatformLocalPos = Vector3.Zero;
            actor.PlatformLastPos = Vector3.Zero;
            actor.PlatformYaw = 0f;
            actor.CurrentGroundKey = -1;
            actor.PrevGroundKey = -1;
            actor.Grounded = false;
            actor.GroundNormal = Vector3.UnitY;
            actor.GroundAngleDeg = 0f;
        }

        private void ApplyModeTransitions(ref SimActor actor, int slot)
        {
            bool ladder = Has(actor.Flags, SimActorFlags.Flag62);
            bool fixedMode = Has(actor.Flags, SimActorFlags.Flag63);
            if (ladder == actor.LadderActive && fixedMode == actor.FixedActive)
            {
                return;
            }
            ResetMotionCore(ref actor, slot);
            actor.LadderActive = ladder;
            actor.FixedActive = fixedMode;
            bool special = ladder || fixedMode;
            actor.GravityScale = special ? 0f : SimConstants.Fast10;
            actor.CryptoBool3 = special;
        }

        private void ResetMotionCore(ref SimActor actor, int slot)
        {
            Array.Clear(_impulseQueue, slot * SimConstants.MaxTimedImpulseSteps, SimConstants.MaxTimedImpulseSteps);
            actor.Velocity = Vector3.Zero;
            actor.Impulse = Vector3.Zero;
            actor.InputX = 0f;
            actor.InputY = 0f;
            actor.GravityVelocity = 0f;
            actor.GravityVelocityPrev = 0f;
            actor.LandingGravity = 0f;
            actor.GroundPositionY = actor.Position.Y;
            actor.ActualVelocity = Vector3.Zero;
        }

        private int ValidateSlot(int slot)
        {
            if (slot < 0 || slot >= _maxSlots)
            {
                throw new ArgumentOutOfRangeException(nameof(slot), "Слот актёра вне MovementSim");
            }
            return slot;
        }

        private static bool Has(SimActorFlags flags, SimActorFlags flag)
        {
            return (flags & flag) != 0;
        }
    }
}
