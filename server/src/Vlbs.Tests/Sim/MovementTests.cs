using System;
using System.Numerics;
using Vlbs.Server.Sim;
using Xunit;

namespace Vlbs.Tests
{
    public class MovementTests
    {
        [Fact]
        public void Walk_SpeedsMatchAccelDragAndModifiers()
        {
            float forward = MeasureSpeed(SimInput.Move(0f, 1f), SimActorFlags.None);
            float backward = MeasureSpeed(SimInput.Move(0f, -1f), SimActorFlags.None);
            float crouched = MeasureSpeed(SimInput.Move(0f, 1f), SimActorFlags.Flag61);
            float diagonal = MeasureSpeed(SimInput.Move(1f, 1f), SimActorFlags.None);
            float expected = 0.18f * 0.1f / 0.17f * 60f;
            Assert.InRange(forward, expected - 0.12f, expected + 0.12f);
            Assert.InRange(backward, expected * 0.9f - 0.12f, expected * 0.9f + 0.12f);
            Assert.InRange(crouched, expected * 0.4f - 0.08f, expected * 0.4f + 0.08f);
            Assert.InRange(diagonal, expected - 0.12f, expected + 0.12f);
        }

        private static float MeasureSpeed(SimInput input, SimActorFlags flags)
        {
            CollisionWorld world = CreateFloorWorld();
            MovementSim sim = new MovementSim(world);
            SimActor actor = SimActor.Create(Vector3.Zero);
            actor.Flags = SimActorFlags.Default | flags;
            for (int i = 0; i < 150; i++)
            {
                sim.Step(ref actor, in input);
            }
            Vector2 velocity = new Vector2(actor.ActualVelocity.X, actor.ActualVelocity.Z);
            return velocity.Length();
        }

        [Fact]
        public void Jump_StartsAtPrefabSpeed_HoldDoesNotAutoJump_LandsBack()
        {
            CollisionWorld world = CreateFloorWorld();
            MovementSim sim = new MovementSim(world);
            SimActor actor = SimActor.Create(Vector3.Zero);
            SimInput idle = default;
            for (int i = 0; i < 4; i++)
            {
                sim.Step(ref actor, in idle);
            }
            Assert.True(actor.Grounded);
            SimInput jump = default;
            jump.JumpHeld = true;
            sim.Step(ref actor, in jump);
            Assert.InRange(actor.Velocity.Y, 0.149f, 0.151f);
            float maxY = actor.Position.Y;
            for (int i = 0; i < 120; i++)
            {
                sim.Step(ref actor, in jump);
                if (actor.Position.Y > maxY)
                {
                    maxY = actor.Position.Y;
                }
            }
            Assert.True(maxY > 0.6f && maxY < 1.3f, $"maxY={maxY} y={actor.Position.Y} grounded={actor.Grounded} vel={actor.Velocity} grav={actor.GravityVelocity}");
            Assert.True(actor.Grounded);
            Assert.InRange(actor.Position.Y, -0.02f, 0.02f);
            Assert.True(MathF.Abs(actor.Velocity.Y) < 0.001f);

            sim.Step(ref actor, in idle);
            sim.Step(ref actor, in jump);
            Assert.InRange(actor.Velocity.Y, 0.149f, 0.151f);
        }

        [Fact]
        public void Jump_InAir_RequiresGroundAndBuffer()
        {
            CollisionWorld world = CreateFloorWorld();
            MovementSim sim = new MovementSim(world);
            SimActor actor = SimActor.Create(Vector3.Zero);
            SimInput idle = default;
            for (int i = 0; i < 4; i++)
            {
                sim.Step(ref actor, in idle);
            }
            SimInput jump = default;
            jump.JumpHeld = true;
            sim.Step(ref actor, in jump);
            Assert.InRange(actor.Velocity.Y, 0.149f, 0.151f);
            sim.Step(ref actor, in idle);
            sim.Step(ref actor, in jump);
            Assert.False(actor.Grounded);
            Assert.True(actor.Velocity.Y < 0.14f);
        }

        [Fact]
        public void Gravity_EffectiveAccelerationMatchesOriginal()
        {
            CollisionWorld world = new CollisionWorld();
            MovementSim sim = new MovementSim(world);
            SimActor actor = SimActor.Create(new Vector3(0f, 100f, 0f));
            SimInput input = default;
            for (int i = 0; i < 10; i++)
            {
                sim.Step(ref actor, in input);
            }
            float perTick = 9.81f * 0.2f * 0.002f;
            Assert.InRange(actor.GravityVelocity, -perTick * 10f - 0.0001f, -perTick * 10f + 0.0001f);
            Assert.True(actor.Position.Y < 100f);
        }

        [Fact]
        public void Ladder_Flag62_ResetsMotionAndClimbsAlongCamera()
        {
            CollisionWorld world = new CollisionWorld();
            MovementSim sim = new MovementSim(world);
            SimActor actor = SimActor.Create(new Vector3(0f, 10f, 0f));
            actor.Velocity = new Vector3(1f, 0f, 0f);
            actor.Flags |= SimActorFlags.Flag62;
            SimInput input = SimInput.Move(0f, 1f);
            input.HasView = true;
            input.Yaw = 0f;
            input.Pitch = 45f;
            sim.Step(ref actor, in input);
            Assert.True(actor.CryptoBool3);
            Assert.Equal(0f, actor.Velocity.X);
            Assert.Equal(0f, actor.GravityScale);
            for (int i = 0; i < 30; i++)
            {
                sim.Step(ref actor, in input);
            }
            Assert.True(actor.Position.Y > 12f);
            Assert.True(actor.Position.Z > 0.5f);
            Assert.Equal(0f, actor.GravityVelocity);
            Assert.False(actor.Grounded);
            actor.Flags &= ~SimActorFlags.Flag62;
            sim.Step(ref actor, in input);
            Assert.False(actor.CryptoBool3);
            Assert.Equal(0.2f, actor.GravityScale);
            Assert.False(actor.LadderActive);
        }

        [Fact]
        public void Surf_Flag71_BuildsOnSlope_JumpResetsMotion()
        {
            CollisionWorld world = CreateRampWorld(40f, out Vector3 feet);
            MovementSim sim = new MovementSim(world);
            SimActor actor = SimActor.Create(feet);
            actor.Flags |= SimActorFlags.Flag71;
            SimInput input = default;
            for (int i = 0; i < 12; i++)
            {
                sim.Step(ref actor, in input);
            }
            Assert.True(actor.Grounded);
            Assert.True((actor.Flags & SimActorFlags.Flag72) != 0);
            Assert.True(actor.SurfSpeed > 10f);
            Assert.True(actor.Velocity.Z > 0f || actor.Impulse.Z > 0f);
            input.SurfJump = true;
            sim.Step(ref actor, in input);
            Assert.False((actor.Flags & SimActorFlags.Flag72) != 0);
            Assert.False((actor.Flags & SimActorFlags.Flag73) != 0);
            Assert.Equal(0f, actor.SurfSpeed);
            Assert.Equal(Vector3.Zero, actor.Velocity);
            Assert.Equal(Vector3.Zero, actor.Impulse);
        }

        [Fact]
        public void Bhop_Flag68_AcceleratesInAir_ReturnsOnGround()
        {
            CollisionWorld world = CreateFloorWorld();
            MovementSim sim = new MovementSim(world);
            SimActor actor = SimActor.Create(new Vector3(0f, 100f, 0f));
            actor.Flags |= SimActorFlags.Flag68;
            SimInput input = SimInput.Move(0f, 1f);
            for (int i = 0; i < 100; i++)
            {
                sim.Step(ref actor, in input);
            }
            Assert.False(actor.Grounded);
            Assert.True(actor.MoveAccel > 0.27f, $"accel={actor.MoveAccel} actual={actor.ActualVelocity} grounded={actor.Grounded} active={actor.BhopTweenActive} vel={actor.Velocity}");
            float peak = actor.MoveAccel;
            sim.SetPosition(ref actor, new Vector3(actor.Position.X, 0f, actor.Position.Z));
            sim.Step(ref actor, in input);
            Assert.True(actor.Grounded);
            Assert.True(actor.MoveAccel < peak);
            for (int i = 0; i < 45; i++)
            {
                sim.Step(ref actor, in input);
            }
            Assert.InRange(actor.MoveAccel, 0.176f, 0.19f);
        }

        [Fact]
        public void Jump_GroundedPropFlags_SuppressJumpForFlag63AndFlag72()
        {
            CollisionWorld world = CreateFloorWorld();
            SimInput jump = default;
            jump.JumpHeld = true;

            SimActor fixedActor = SettleOnFloor(world, SimActorFlags.Flag63);
            MovementSim fixedSim = new MovementSim(world);
            fixedSim.Step(ref fixedActor, in jump);
            Assert.True(fixedActor.Velocity.Y < 0.01f, $"flag63 velY={fixedActor.Velocity.Y} y={fixedActor.Position.Y}");

            SimActor autoActor = SettleOnFloor(world, SimActorFlags.Flag70 | SimActorFlags.Flag72);
            MovementSim autoSim = new MovementSim(world);
            autoSim.Step(ref autoActor, in jump);
            Assert.True(autoActor.Velocity.Y < 0.01f, $"flag72 velY={autoActor.Velocity.Y} y={autoActor.Position.Y}");

            SimActor plainActor = SettleOnFloor(world, 0);
            MovementSim plainSim = new MovementSim(world);
            plainSim.Step(ref plainActor, in jump);
            Assert.InRange(plainActor.Velocity.Y, 0.149f, 0.151f);
        }

        private static SimActor SettleOnFloor(CollisionWorld world, SimActorFlags flags)
        {
            MovementSim sim = new MovementSim(world);
            SimActor actor = SimActor.Create(Vector3.Zero);
            SimInput idle = default;
            for (int i = 0; i < 4; i++)
            {
                sim.Step(ref actor, in idle);
            }
            Assert.True(actor.Grounded, $"not grounded after settle: y={actor.Position.Y} vel={actor.Velocity}");
            actor.Flags |= flags;
            return actor;
        }

        [Fact]
        public void Determinism_SameInputs_ProduceSameBits()
        {
            SimActor first = RunScripted(CreateFloorWorld());
            SimActor second = RunScripted(CreateFloorWorld());
            Assert.Equal(first.Position.X, second.Position.X);
            Assert.Equal(first.Position.Y, second.Position.Y);
            Assert.Equal(first.Position.Z, second.Position.Z);
            Assert.Equal(first.Velocity.X, second.Velocity.X);
            Assert.Equal(first.Velocity.Y, second.Velocity.Y);
            Assert.Equal(first.Velocity.Z, second.Velocity.Z);
            Assert.Equal(first.Impulse.X, second.Impulse.X);
            Assert.Equal(first.Yaw, second.Yaw);
            Assert.Equal(first.Tick, second.Tick);
            Assert.Equal(first.Flags, second.Flags);
        }

        private static SimActor RunScripted(CollisionWorld world)
        {
            MovementSim sim = new MovementSim(world);
            SimActor actor = SimActor.Create(Vector3.Zero);
            for (int tick = 0; tick < 150; tick++)
            {
                SimInput input = default;
                input.MoveX = tick < 50 ? 0f : (tick < 100 ? 0.6f : -0.4f);
                input.MoveY = 1f;
                input.HasView = true;
                input.Yaw = (tick % 60) * 4f;
                input.Pitch = 10f;
                input.JumpHeld = tick == 20 || tick == 80;
                sim.Step(ref actor, in input);
            }
            return actor;
        }

        [Fact]
        public void Step_SteadyState_AllocatesZeroBytes()
        {
            CollisionWorld world = CreateFloorWorld();
            MovementSim sim = new MovementSim(world);
            SimActor actor = SimActor.Create(Vector3.Zero);
            SimInput input = SimInput.Move(0.3f, 1f);
            input.HasView = true;
            input.Yaw = 15f;
            for (int i = 0; i < 120; i++)
            {
                sim.Step(ref actor, in input);
            }
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int i = 0; i < 120; i++)
            {
                sim.Step(ref actor, in input);
            }
            long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
            Assert.Equal(0L, allocated);
        }

        private static CollisionWorld CreateFloorWorld()
        {
            CollisionWorld world = new CollisionWorld();
            world.AddStaticBox(new Vector3(0f, -1f, 0f), new Vector3(500f, 1f, 500f), Quaternion.Identity, 0);
            world.Build();
            return world;
        }

        private static CollisionWorld CreateRampWorld(float degrees, out Vector3 topPoint)
        {
            float radians = degrees * (MathF.PI / 180f);
            Quaternion rotation = Quaternion.CreateFromAxisAngle(Vector3.UnitX, radians);
            Vector3 normal = Vector3.Transform(Vector3.UnitY, rotation);
            topPoint = normal * 0.5f;
            CollisionWorld world = new CollisionWorld();
            world.AddStaticBox(Vector3.Zero, new Vector3(20f, 0.5f, 20f), rotation, 0);
            world.Build();
            return world;
        }
    }
}
