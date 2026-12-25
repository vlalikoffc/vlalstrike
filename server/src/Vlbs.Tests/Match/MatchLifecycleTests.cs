using System;
using System.Collections.Generic;
using System.Numerics;
using Vlbs.Server.Match;
using Xunit;

namespace Vlbs.Tests
{
    public class MatchLifecycleTests
    {
        [Fact]
        public void InputHold_StopsMovementAfterHoldWindow()
        {
            MatchRoom moving = MatchTestRooms.CreateStarted(555u, 1, 30);
            MatchRoom idle = MatchTestRooms.CreateStarted(555u, 1, 30);
            int hold = moving.Config.InputHoldTicks;
            Assert.InRange(hold, 5, 8);
            Vector3 start = moving.State.Actors[0].Position;
            moving.InputRings[0].TryWrite(MatchTestRooms.Input(1, 0f, 1f, moving.State.Actors[0].Yaw, 0f, 0u));
            MatchTick.Step(moving);
            MatchTick.Step(idle);
            for (int i = 0; i < hold; i++)
            {
                MatchTick.Step(moving);
                MatchTick.Step(idle);
            }
            Assert.NotEqual(start, moving.State.Actors[0].Position);
            Assert.True(moving.State.Actors[0].Velocity.LengthSquared() > 4f, "Игрок должен разогнаться до удержания ввода");
            for (int i = 0; i < 3; i++)
            {
                MatchTick.Step(moving);
                MatchTick.Step(idle);
            }
            Assert.True(moving.State.Inputs[0].TicksSinceInput > hold);
            float speedAtHoldEnd = moving.State.Actors[0].Velocity.Length();
            for (int i = 0; i < 80; i++)
            {
                MatchTick.Step(moving);
                MatchTick.Step(idle);
            }
            Assert.True(speedAtHoldEnd < 4f, "После окна удержания ввод должен обнулиться");
            Assert.Equal(idle.State.Actors[0].Velocity, moving.State.Actors[0].Velocity);
            Vector3 stoppedAt = moving.State.Actors[0].Position;
            for (int i = 0; i < 20; i++)
            {
                MatchTick.Step(moving);
                MatchTick.Step(idle);
            }
            Assert.Equal(stoppedAt, moving.State.Actors[0].Position);
        }

        [Fact]
        public void RespawnAndSelectSlotCommands_AppliedInTick()
        {
            MatchRoom room = MatchTestRooms.CreateStarted(808u, 2, 30);
            Vector3 spawn = room.State.Actors[0].Position;
            for (int i = 0; i < 20; i++)
            {
                room.InputRings[0].TryWrite(MatchTestRooms.Input((uint)(i + 1), 0f, 1f, room.State.Actors[0].Yaw, 0f, 0u));
                MatchTick.Step(room);
            }
            Assert.NotEqual(spawn, room.State.Actors[0].Position);
            MatchCommand select = new MatchCommand
            {
                Kind = MatchCommandKind.SelectSlot,
                ActorId = 1,
                CommandSeq = 1,
                Param = 3
            };
            MatchCommand respawn = new MatchCommand
            {
                Kind = MatchCommandKind.Respawn,
                ActorId = 1,
                CommandSeq = 2
            };
            Assert.True(room.Commands.TryEnqueue(select));
            Assert.True(room.Commands.TryEnqueue(respawn));
            MatchTick.Step(room);
            ActorState actor = room.State.Actors[0];
            Assert.Equal(3, actor.EquipmentSlot);
            Assert.Equal(100, actor.Health);
            Assert.NotEqual(spawn, actor.Position);
            List<OutboxItem> events = MatchTestRooms.DrainEvents(room);
            Assert.Contains(events, item => item.Type == (byte)MatchEventType.WeaponSwitch && item.Param == 3);
            Assert.Contains(events, item => item.Type == (byte)MatchEventType.Respawn && item.ActorId == 1);
        }


        [Fact]
        public void RoundTimer_EndsPhaseAndStopsSimulation()
        {
            MatchRoom room = MatchTestRooms.CreateStarted(909u, 1, 1);
            int ticks = room.Config.TickRate;
            for (int i = 0; i < ticks; i++)
            {
                room.InputRings[0].TryWrite(MatchTestRooms.Input((uint)(i + 1), 0f, 1f, room.State.Actors[0].Yaw, 0f, 0u));
                MatchTick.Step(room);
            }
            Assert.Equal(MatchPhase.Ended, room.State.Phase);
            Assert.Equal(0, room.State.PhaseTicksLeft);
            Vector3 endedAt = room.State.Actors[0].Position;
            for (int i = 0; i < 10; i++)
            {
                room.InputRings[0].TryWrite(MatchTestRooms.Input((uint)(ticks + i + 1), 0f, 1f, room.State.Actors[0].Yaw, 0f, 0u));
                MatchTick.Step(room);
            }
            Assert.Equal(endedAt, room.State.Actors[0].Position);
            Assert.Contains(MatchTestRooms.DrainEvents(room), item => item.Type == (byte)MatchEventType.MatchEnd);
        }

        [Fact]
        public void SlowWalkButton_SetsSlowWalkFlagAndSlowsMovement()
        {
            MatchRoom normal = MatchTestRooms.CreateStarted(707u, 1, 30);
            MatchRoom slow = MatchTestRooms.CreateStarted(707u, 1, 30);
            float yaw = normal.State.Actors[0].Yaw;
            for (int i = 0; i < 30; i++)
            {
                normal.InputRings[0].TryWrite(MatchTestRooms.Input((uint)(i + 1), 0f, 1f, yaw, 0f, 0u));
                slow.InputRings[0].TryWrite(MatchTestRooms.Input((uint)(i + 1), 0f, 1f, yaw, 0f, (uint)MatchButtons.SlowWalk));
                MatchTick.Step(normal);
                MatchTick.Step(slow);
            }
            Assert.True((normal.State.Actors[0].Flags & ActorFlags.SlowWalk) == 0);
            Assert.True((slow.State.Actors[0].Flags & ActorFlags.SlowWalk) != 0);
            float normalSpeed = normal.State.Actors[0].Velocity.Length();
            float slowSpeed = slow.State.Actors[0].Velocity.Length();
            Assert.InRange(slowSpeed, normalSpeed * 0.3f, normalSpeed * 0.5f);
        }
    }
}
