using System;
using System.Numerics;
using Vlbs.Server.Map;
using Vlbs.Server.Sim;
using Xunit;

namespace Vlbs.Tests
{
    public class CollisionTests
    {
        [Fact]
        public void Floor_GroundCheck_ReturnsNormalAndHonorsMask()
        {
            CollisionWorld world = CreateBoxWorld(new Vector3(0f, -1f, 0f), new Vector3(100f, 1f, 100f), 0);
            CapsuleShape shape = CapsuleShape.Default;
            bool hit = world.HasGround(Vector3.Zero, shape, SimConstants.GroundMask, out SimGroundHit ground);
            Assert.True(hit);
            Assert.True(ground.Hit);
            Assert.Equal(0, ground.Layer);
            Assert.True(Vector3.Distance(ground.Normal, Vector3.UnitY) < 0.001f);

            CollisionWorld ignored = CreateBoxWorld(new Vector3(0f, -1f, 0f), new Vector3(100f, 1f, 100f), 2);
            Assert.False(ignored.HasGround(Vector3.Zero, shape, SimConstants.GroundMask, out _));
        }

        [Theory]
        [InlineData(-1f)]
        [InlineData(-5f)]
        public void Wall_StopsCapsule_ThinWallNotTunneled(float speedPerTick)
        {
            CollisionWorld world = new CollisionWorld();
            world.AddStaticBox(new Vector3(0f, 1f, 0f), new Vector3(5f, 2f, 0.02f), Quaternion.Identity, 0);
            world.Build();
            MovementSim sim = new MovementSim(world);
            SimActor actor = SimActor.Create(new Vector3(0f, 0f, 3f));
            actor.GravityScale = 0f;
            actor.Velocity = new Vector3(0f, 0f, speedPerTick);
            SimInput input = default;
            for (int i = 0; i < 20; i++)
            {
                sim.Step(ref actor, in input);
            }
            Assert.InRange(actor.Position.Z, 0.39f, 0.55f);
            Assert.True(MathF.Abs(actor.Velocity.Z) < 0.01f);
        }

        [Fact]
        public void StepUp_LowStepClimbs_HighStepBlocks()
        {
            SimActor low = RunStepScenario(0.25f, out float lowY, out float lowZ);
            Assert.True(low.Grounded);
            Assert.True(lowY >= 0.22f && lowY <= 0.28f, $"lowY={lowY} lowZ={lowZ} grounded={low.Grounded} vel={low.Velocity}");
            Assert.True(lowZ >= 0.15f && lowZ <= 1.25f, $"lowY={lowY} lowZ={lowZ} grounded={low.Grounded} vel={low.Velocity}");

            RunStepScenario(0.4f, out float highY, out float highZ);
            Assert.InRange(highY, -0.03f, 0.03f);
            Assert.True(highZ < -0.25f);
        }

        private static SimActor RunStepScenario(float stepTop, out float finalY, out float finalZ)
        {
            CollisionWorld world = new CollisionWorld();
            world.AddStaticBox(new Vector3(0f, -1f, 0f), new Vector3(100f, 1f, 100f), Quaternion.Identity, 0);
            world.AddStaticBox(
                new Vector3(0f, stepTop * 0.5f, 0.5f), new Vector3(2f, stepTop * 0.5f, 0.5f),
                Quaternion.Identity, 0);
            world.Build();
            MovementSim sim = new MovementSim(world);
            SimActor actor = SimActor.Create(new Vector3(0f, 0f, -1f));
            SimInput input = SimInput.Move(0f, 1f);
            for (int i = 0; i < 20; i++)
            {
                sim.Step(ref actor, in input);
            }
            finalY = actor.Position.Y;
            finalZ = actor.Position.Z;
            return actor;
        }

        [Fact]
        public void Slopes_FortyFiveWalkable_FiftyIsSteep()
        {
            CollisionWorld walkable = CreateRampWorld(45f, out Vector3 walkFeet);
            MovementSim sim = new MovementSim(walkable);
            SimActor actor = SimActor.Create(walkFeet);
            SimInput input = default;
            for (int i = 0; i < 3; i++)
            {
                sim.Step(ref actor, in input);
            }
            Assert.True(actor.Grounded);
            Assert.InRange(actor.GroundAngleDeg, 43f, 47f);
            input = SimInput.Move(0f, 1f);
            float startZ = actor.Position.Z;
            for (int i = 0; i < 30; i++)
            {
                sim.Step(ref actor, in input);
            }
            Assert.True(actor.Position.Z > startZ + 0.5f);
            Assert.True(actor.Position.Y < walkFeet.Y);

            CollisionWorld steep = CreateRampWorld(50f, out Vector3 steepFeet);
            CapsuleShape shape = CapsuleShape.Default;
            Assert.True(steep.HasGround(steepFeet, shape, SimConstants.GroundMask, out SimGroundHit hit));
            float angle = MathF.Acos(Math.Clamp(Vector3.Dot(hit.Normal, Vector3.UnitY), -1f, 1f)) * (180f / MathF.PI);
            Assert.InRange(angle, 48f, 52f);
            MovementSim steepSim = new MovementSim(steep);
            SimActor blocked = SimActor.Create(steepFeet, 180f);
            blocked.GravityScale = 0f;
            input = SimInput.Move(0f, 1f);
            input.HasView = true;
            input.Yaw = 180f;
            float startZ2 = blocked.Position.Z;
            for (int i = 0; i < 25; i++)
            {
                steepSim.Step(ref blocked, in input);
            }
            Assert.True(blocked.Position.Z >= startZ2 - 0.05f, $"startZ={startZ2} z={blocked.Position.Z} y={blocked.Position.Y} vel={blocked.Velocity} imp={blocked.Impulse} grounded={blocked.Grounded} angle={blocked.GroundAngleDeg}");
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

        [Fact]
        public void KinematicBox_MovesAndCarriesPose()
        {
            CollisionWorld world = new CollisionWorld();
            int index = world.AddKinematicBox(Vector3.Zero, new Vector3(5f, 0.5f, 5f), Quaternion.Identity);
            Assert.Equal(0, index);
            MovementSim sim = new MovementSim(world);
            SimActor actor = SimActor.Create(new Vector3(2f, 0.5f, 0f));
            SimInput input = default;
            sim.Step(ref actor, in input);
            sim.Step(ref actor, in input);
            Assert.True(actor.Grounded);
            Assert.Equal(0, actor.PlatformIndex);
            Assert.True(world.TryGetPlatformPose(index, out PlatformPose pose));
            Assert.True(pose.Center == Vector3.Zero);

            world.UpdateKinematicBox(index, new Vector3(2f, 0f, 0f), Quaternion.Identity);
            sim.Step(ref actor, in input);
            Assert.InRange(actor.Position.X, 3.95f, 4.05f);
            Assert.InRange(actor.Position.Y, 0.48f, 0.52f);

            Quaternion turn = Quaternion.CreateFromAxisAngle(Vector3.UnitY, MathF.PI * 0.5f);
            world.UpdateKinematicBox(index, new Vector3(2f, 0f, 0f), turn);
            sim.Step(ref actor, in input);
            Assert.InRange(actor.Position.X, 1.95f, 2.05f);
            Assert.InRange(actor.Position.Z, -2.05f, -1.95f);
            Assert.InRange(actor.Yaw, 89f, 91f);
            Assert.True(world.TryGetPlatformPose(index, out PlatformPose turned));
            Assert.InRange(turned.YawDegrees, 89f, 91f);
        }

        [Fact]
        public void FromGeometry_SkipsTriggersAndDisabledBoxes()
        {
            MapCollisionGeometry geometry = new MapCollisionGeometry();
            geometry.BoxCount = 2;
            geometry.BoxCenters = new[] { 0f, 0f, 0f, 5f, 0f, 0f };
            geometry.BoxHalfExtents = new[] { 10f, 0.5f, 10f, 1f, 1f, 1f };
            geometry.BoxRotations = new[] { 0f, 0f, 0f, 1f, 0f, 0f, 0f, 1f };
            geometry.BoxLayers = new[] { 0, 0 };
            geometry.BoxFlags = new byte[] { 6, 1 | 2 | 4 };
            CollisionWorld world = CollisionWorld.FromGeometry(geometry);
            Assert.Equal(1, world.StaticBoxCount);
            CapsuleShape shape = CapsuleShape.Default;
            Vector3 feet = new Vector3(0f, 0.5f, 0f);
            Assert.True(world.HasGround(feet, shape, SimConstants.GroundMask, out SimGroundHit hit));
            Assert.Equal(0, hit.Layer);
        }

        [Fact]
        public void FromMap_RealDust_BuildsSolidGeometry()
        {
            CollisionWorld world = CollisionWorld.FromMap("Dust");
            Assert.True(world.StaticBoxCount > 0);
            Assert.True(world.StaticTriangleCount > 0);
        }

        private static CollisionWorld CreateBoxWorld(Vector3 center, Vector3 half, int layer)
        {
            CollisionWorld world = new CollisionWorld();
            world.AddStaticBox(center, half, Quaternion.Identity, layer);
            world.Build();
            return world;
        }
    }
}
