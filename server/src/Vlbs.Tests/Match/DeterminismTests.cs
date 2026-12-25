using System;
using System.Collections.Generic;
using System.Numerics;
using Vlbs.Server.Match;
using Vlbs.Server.Map;
using Xunit;

namespace Vlbs.Tests
{
    public class DeterminismTests
    {
        private static readonly RngStreamId[] Streams =
        {
            RngStreamId.Damage, RngStreamId.Spread, RngStreamId.Spawn,
            RngStreamId.Loot, RngStreamId.Mode, RngStreamId.Bots
        };

        [Fact]
        public void Rng_SameSeedSameOrder_SameSequence()
        {
            MatchRng first = MatchRng.Create(123456u);
            MatchRng second = MatchRng.Create(123456u);
            for (int i = 0; i < 100; i++)
            {
                for (int s = 0; s < Streams.Length; s++)
                {
                    Assert.Equal(first.NextUInt64(Streams[s]), second.NextUInt64(Streams[s]));
                }
            }
            MatchRng otherSeed = MatchRng.Create(123457u);
            MatchRng fresh = MatchRng.Create(123456u);
            Assert.NotEqual(fresh.NextUInt64(RngStreamId.Spawn), otherSeed.NextUInt64(RngStreamId.Spawn));
        }

        [Fact]
        public void Rng_StreamsAreIndependent()
        {
            for (int s = 0; s < Streams.Length; s++)
            {
                MatchRng baseline = MatchRng.Create(42u);
                MatchRng advanced = MatchRng.Create(42u);
                for (int i = 0; i < 64; i++)
                {
                    advanced.NextUInt64(Streams[s]);
                }
                for (int other = 0; other < Streams.Length; other++)
                {
                    if (other == s)
                    {
                        continue;
                    }
                    MatchRng baselineCopy = baseline;
                    MatchRng advancedCopy = advanced;
                    for (int i = 0; i < 32; i++)
                    {
                        Assert.Equal(baselineCopy.NextUInt64(Streams[other]), advancedCopy.NextUInt64(Streams[other]));
                    }
                }
            }
        }

        [Fact]
        public void Rng_RangesAndBounds()
        {
            MatchRng rng = MatchRng.Create(7u);
            HashSet<int> seen = new HashSet<int>();
            for (int i = 0; i < 2000; i++)
            {
                int value = rng.NextInt(RngStreamId.Damage, 5, 10);
                Assert.InRange(value, 5, 9);
                seen.Add(value);
                int signed = rng.NextInt(RngStreamId.Damage, -3, 3);
                Assert.InRange(signed, -3, 2);
                float single = rng.NextFloat(RngStreamId.Spread, -0.25f, 0.75f);
                Assert.True(single >= -0.25f && single < 0.75f);
                int full = rng.NextInt(RngStreamId.Loot, int.MinValue, int.MaxValue);
                Assert.InRange(full, int.MinValue, int.MaxValue - 1);
            }
            Assert.Equal(5, seen.Count);
            Assert.Throws<ArgumentOutOfRangeException>(() => rng.NextInt(RngStreamId.Mode, 5, 5));
            Assert.Throws<ArgumentOutOfRangeException>(() => rng.NextFloat(RngStreamId.Mode, 1f, 0f));
            Assert.Equal(0.5f, MatchRng.Create(1u).NextFloat(RngStreamId.Spawn, 0.5f, 0.5f));
        }

        [Fact]
        public void Spawns_SameSeedSamePlacement_OtherStreamsDoNotMatter()
        {
            MapDocument map = MatchTestRooms.LoadMap("factory");
            SpawnResolver first = new SpawnResolver(map, "factory");
            SpawnResolver second = new SpawnResolver(map, "factory");
            MatchRng firstRng = MatchRng.Create(2024u);
            MatchRng secondRng = MatchRng.Create(2024u);
            for (int i = 0; i < 30; i++)
            {
                secondRng.NextUInt64(RngStreamId.Damage);
                secondRng.NextFloat(RngStreamId.Spread, -2f, 2f);
                secondRng.NextInt(RngStreamId.Bots, 0, 10);
                SpawnPlacement a = first.Resolve((SpawnRequestKind)(1 + i % 3), ref firstRng, true);
                SpawnPlacement b = second.Resolve((SpawnRequestKind)(1 + i % 3), ref secondRng, true);
                Assert.Equal(a.Success, b.Success);
                Assert.Equal(a.PointId, b.PointId);
                Assert.Equal(a.Position.X, b.Position.X);
                Assert.Equal(a.Position.Y, b.Position.Y);
                Assert.Equal(a.Position.Z, b.Position.Z);
                Assert.Equal(a.Issues, b.Issues);
            }
        }

        [Fact]
        public void Tick_SameSeedAndInputs_IdenticalStateAndEvents()
        {
            MatchRoom first = MatchTestRooms.CreateStarted(777u, 2, 30);
            MatchRoom second = MatchTestRooms.CreateStarted(777u, 2, 30);
            Assert.True(DriveIdenticalRooms(first, second, 300));
            AssertRoomsEqual(first, second);
            AssertEventsEqual(MatchTestRooms.DrainEvents(first), MatchTestRooms.DrainEvents(second));
        }

        [Fact]
        public void Tick_IndependentOfGlobalRandomAndOtherRooms()
        {
            MatchRoom isolated = MatchTestRooms.CreateStarted(2024u, 2, 30);
            DriveRoomSequential(isolated, 200);
            MatchRoom target = MatchTestRooms.CreateStarted(2024u, 2, 30);
            MatchRoom neighbor = MatchTestRooms.CreateStarted(999u, 2, 30);
            DriveRoomSequential(target, 200);
            // повторяем тот же прогон, но между тиками шумим глобальным Random и соседней комнатой
            MatchRoom repeated = MatchTestRooms.CreateStarted(2024u, 2, 30);
            MatchRoom noisyNeighbor = MatchTestRooms.CreateStarted(999u, 2, 30);
            Random globalRandom = new Random(123);
            for (int tick = 0; tick < 200; tick++)
            {
                MatchInput inputA = MatchTestRooms.Input((uint)(tick / 2 + 1), (tick % 7) * 0.1f, 1f, tick * 0.01f, 0f, tick % 5 == 0 ? (uint)MatchButtons.Jump : 0u);
                MatchInput inputB = MatchTestRooms.Input((uint)(tick / 2 + 1), -0.5f, 0.7f, 45f, 0f, 0u);
                repeated.InputRings[0].TryWrite(inputA);
                repeated.InputRings[1].TryWrite(inputB);
                globalRandom.Next();
                noisyNeighbor.InputRings[0].TryWrite(inputB);
                MatchTick.Step(noisyNeighbor);
                MatchTick.Step(repeated);
            }
            DriveRoomSequential(neighbor, 200);
            AssertRoomsEqual(target, repeated);
            AssertEventsEqual(MatchTestRooms.DrainEvents(target), MatchTestRooms.DrainEvents(repeated));
            AssertRoomsEqual(isolated, repeated);
        }

        [Fact]
        public void Lifecycle_LobbyMatchFreezeReconnectClose_NoNetwork()
        {
            MatchRoom room = MatchTestRooms.Create(31u, 30, 1);
            Assert.Equal(MatchStage.Lobby, room.State.Stage);
            LifecycleResult noPlayers = MatchLifecycle.Start(room);
            Assert.False(noPlayers.Success);
            Assert.Equal(LifecycleError.NoPlayers, noPlayers.Error);
            LifecycleResult joinBlue = MatchLifecycle.Join(room, 501, Team.Blue);
            LifecycleResult joinRed = MatchLifecycle.Join(room, 502, Team.Red);
            Assert.True(joinBlue.Success && joinRed.Success);
            Assert.Equal(1, joinBlue.ActorId);
            Assert.Equal(2, joinRed.ActorId);
            Assert.Equal(LifecycleError.DuplicateAccount, MatchLifecycle.Join(room, 501, Team.Blue).Error);
            Assert.True(MatchLifecycle.SetReady(room, joinBlue.ActorId, true).Success);
            LifecycleResult started = MatchLifecycle.Start(room);
            Assert.True(started.Success);
            Assert.Equal(MatchStage.Match, room.State.Stage);
            Assert.Equal(MatchPhase.Running, room.State.Phase);
            Assert.Equal(30 * room.Config.TickRate, room.State.PhaseTicksLeft);
            MatchTick.Step(room);
            Assert.Equal(1u, room.State.Tick);
            Assert.True(room.State.PhaseTicksLeft == 30 * room.Config.TickRate - 1);

            Assert.True(MatchLifecycle.SetOffline(room, joinBlue.ActorId).Success);
            Assert.False(room.State.Frozen);
            Assert.Equal(ActorStatus.Offline, room.State.Actors[0].Status);
            MatchTick.Step(room);
            Assert.Equal(30 * room.Config.TickRate - 2, room.State.PhaseTicksLeft);
            Assert.True(MatchLifecycle.SetOffline(room, joinRed.ActorId).Success);
            Assert.True(room.State.Frozen);
            Vector3 frozenPosition = room.State.Actors[1].Position;
            int frozenTicksLeft = room.State.PhaseTicksLeft;
            uint eventsBefore = room.EventSeq;
            for (int i = 0; i < 5; i++)
            {
                MatchTick.Step(room);
            }
            Assert.Equal(frozenPosition, room.State.Actors[1].Position);
            Assert.Equal(frozenTicksLeft, room.State.PhaseTicksLeft);
            Assert.Equal(eventsBefore, room.EventSeq);

            LifecycleResult reconnected = MatchLifecycle.Reconnect(room, 501);
            Assert.True(reconnected.Success);
            Assert.Equal(ActorStatus.Online, room.State.Actors[0].Status);
            Assert.False(room.State.Frozen);
            Assert.True(room.Outbox.IsSnapshotRequested(joinBlue.ActorId));
            uint eventSeqBefore = room.EventSeq;
            MatchTick.Step(room);
            Assert.Equal(frozenTicksLeft - 1, room.State.PhaseTicksLeft);
            Assert.True(room.EventSeq >= eventSeqBefore);
            Assert.True(MatchTestRooms.DrainEvents(room).Exists(item => item.Type == (byte)MatchEventType.ActorReconnect));

            Assert.True(MatchLifecycle.Reconnect(room, 502).Success);
            Assert.True(MatchLifecycle.SetOffline(room, joinBlue.ActorId).Success);
            Assert.True(MatchLifecycle.SetOffline(room, joinRed.ActorId).Success);
            int grace = room.Config.OfflineGraceTicks;
            for (int i = 0; i < grace + 2 && !room.IsClosed; i++)
            {
                MatchTick.Step(room);
            }
            Assert.True(room.IsClosed);
            Assert.Equal(0, room.State.ActiveCount);
            Assert.Equal(LifecycleError.Closed, MatchLifecycle.SetOffline(room, 1).Error);
        }

        private static bool DriveIdenticalRooms(MatchRoom first, MatchRoom second, int ticks)
        {
            bool moved = false;
            for (int tick = 0; tick < ticks; tick++)
            {
                for (int slot = 0; slot < 2; slot++)
                {
                    float yaw = 30f + slot * 90f + tick * 0.25f;
                    uint buttons = tick % 17 == 0 ? (uint)MatchButtons.Jump : 0u;
                    MatchInput input = MatchTestRooms.Input((uint)(tick / 2 + 1), slot == 0 ? 0.5f : -0.25f,
                        1f, yaw, 0f, buttons);
                    first.InputRings[slot].TryWrite(input);
                    second.InputRings[slot].TryWrite(input);
                }
                if (tick == 40)
                {
                    MatchCommand command = new MatchCommand
                    {
                        Kind = MatchCommandKind.SelectSlot,
                        ActorId = 1,
                        CommandSeq = 1,
                        Param = 2
                    };
                    first.Commands.TryEnqueue(command);
                    second.Commands.TryEnqueue(command);
                }
                Vector3 before = first.State.Actors[0].Position;
                MatchTick.Step(first);
                MatchTick.Step(second);
                if (first.State.Actors[0].Position != before)
                {
                    moved = true;
                }
            }
            return moved;
        }

        private static void DriveRoomSequential(MatchRoom room, int ticks)
        {
            for (int tick = 0; tick < ticks; tick++)
            {
                MatchInput inputA = MatchTestRooms.Input((uint)(tick / 2 + 1), (tick % 7) * 0.1f, 1f, tick * 0.01f, 0f, tick % 5 == 0 ? (uint)MatchButtons.Jump : 0u);
                MatchInput inputB = MatchTestRooms.Input((uint)(tick / 2 + 1), -0.5f, 0.7f, 45f, 0f, 0u);
                room.InputRings[0].TryWrite(inputA);
                room.InputRings[1].TryWrite(inputB);
                MatchTick.Step(room);
            }
        }

        private static void AssertRoomsEqual(MatchRoom first, MatchRoom second)
        {
            Assert.Equal(first.State.Tick, second.State.Tick);
            Assert.Equal(first.State.Phase, second.State.Phase);
            Assert.Equal(first.State.PhaseTicksLeft, second.State.PhaseTicksLeft);
            Assert.Equal(first.State.ScoreBlue, second.State.ScoreRed);
            Assert.Equal(first.EventSeq, second.EventSeq);
            Assert.Equal(first.StateSeq, second.StateSeq);
            MatchRng firstRng = first.State.Rng;
            MatchRng secondRng = second.State.Rng;
            for (int s = 0; s < Streams.Length; s++)
            {
                for (int i = 0; i < 8; i++)
                {
                    Assert.Equal(firstRng.NextUInt64(Streams[s]), secondRng.NextUInt64(Streams[s]));
                }
            }
            for (int slot = 0; slot < MatchConfig.MaxActors; slot++)
            {
                ActorState a = first.State.Actors[slot];
                ActorState b = second.State.Actors[slot];
                Assert.Equal(a.ActorId, b.ActorId);
                Assert.Equal(a.AccountId, b.AccountId);
                Assert.Equal(a.Status, b.Status);
                Assert.Equal(a.Team, b.Team);
                Assert.Equal(a.Position, b.Position);
                Assert.Equal(BitConverter.SingleToInt32Bits(a.Yaw), BitConverter.SingleToInt32Bits(b.Yaw));
                Assert.Equal(BitConverter.SingleToInt32Bits(a.Pitch), BitConverter.SingleToInt32Bits(b.Pitch));
                Assert.Equal(a.Velocity, b.Velocity);
                Assert.Equal(a.Impulses, b.Impulses);
                Assert.Equal(a.Flags, b.Flags);
                Assert.Equal(a.Health, b.Health);
                Assert.Equal(a.EquipmentSlot, b.EquipmentSlot);
                Assert.Equal(a.LastInputSeq, b.LastInputSeq);
                Assert.Equal(first.State.Inputs[slot].TicksSinceInput, second.State.Inputs[slot].TicksSinceInput);
            }
        }

        private static void AssertEventsEqual(List<OutboxItem> first, List<OutboxItem> second)
        {
            Assert.Equal(first.Count, second.Count);
            for (int i = 0; i < first.Count; i++)
            {
                Assert.Equal(first[i].Kind, second[i].Kind);
                Assert.Equal(first[i].Type, second[i].Type);
                Assert.Equal(first[i].ActorId, second[i].ActorId);
                Assert.Equal(first[i].Sequence, second[i].Sequence);
                Assert.Equal(first[i].Param, second[i].Param);
            }
        }
    }
}
