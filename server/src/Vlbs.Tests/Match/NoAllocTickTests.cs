using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using Vlbs.Server.Match;
using Xunit;

namespace Vlbs.Tests
{
    public class NoAllocTickTests
    {
        [Fact]
        public void SteadyTick_ZeroManagedAllocations()
        {
            MatchRoom room = MatchTestRooms.CreateStarted(1337u, 2, 60);
            for (int i = 0; i < 20; i++)
            {
                WriteInput(room, i, 2);
                MatchTick.Step(room);
                DrainOutbox(room);
            }
            long before = GC.GetAllocatedBytesForCurrentThread();
            uint tickBefore = room.State.Tick;
            for (int i = 0; i < 400; i++)
            {
                WriteInput(room, 20 + i, 2);
                if (i % 4 == 0)
                {
                    MatchCommand command = new MatchCommand
                    {
                        Kind = i % 8 == 0 ? MatchCommandKind.RequestSnapshot : MatchCommandKind.SelectSlot,
                        ActorId = i % 2 + 1,
                        CommandSeq = (uint)(i + 1),
                        Param = (uint)((i / 4) % 4)
                    };
                    room.Commands.TryEnqueue(command);
                }
                MatchTick.Step(room);
                DrainOutbox(room);
            }
            long after = GC.GetAllocatedBytesForCurrentThread();
            Assert.Equal(before, after);
            Assert.Equal(tickBefore + 400, room.State.Tick);
            Assert.Equal(MatchPhase.Running, room.State.Phase);
            Assert.Equal(MatchStage.Match, room.State.Stage);
        }

        [Fact]
        public void InputRing_Overrun_DropsOldAndFlagsActor()
        {
            MatchRoom room = MatchTestRooms.CreateStarted(10u, 1, 60);
            for (int seq = 1; seq <= 40; seq++)
            {
                MatchInput input = MatchTestRooms.Input((uint)seq, 0.25f, 1f, room.State.Actors[0].Yaw, 0f, 0u);
                bool written = room.InputRings[0].TryWrite(input);
                Assert.Equal(seq <= room.InputRings[0].Capacity, written);
            }
            Assert.Equal(8, room.InputRings[0].OverrunCount);
            MatchTick.Step(room);
            ActorState actor = room.State.Actors[0];
            Assert.Equal(32u, actor.LastInputSeq);
            Assert.True((actor.Flags & ActorFlags.InputOverrun) != 0);
            Assert.Equal(1u, room.State.InputOverrunMask);
            Assert.Equal(1, room.State.TotalInputOverruns);
            Assert.True(room.Outbox.IsSnapshotRequested(1));
            Assert.Equal(0, room.State.Inputs[0].TicksSinceInput);
            MatchTick.Step(room);
            Assert.Equal(1, room.State.Inputs[0].TicksSinceInput);
        }

        [Fact]
        public void InputRing_KeepsLatestAndReadsInOrder()
        {
            MatchInputRing ring = new MatchInputRing(4);
            for (uint seq = 1; seq <= 4; seq++)
            {
                Assert.True(ring.TryWrite(MatchTestRooms.Input(seq, 0f, 1f, 0f, 0f, 0u)));
            }
            Assert.False(ring.TryWrite(MatchTestRooms.Input(5u, 0f, 1f, 0f, 0f, 0u)));
            Assert.Equal(1, ring.OverrunCount);
            Assert.Equal(4, ring.Count);
            MatchInput latest;
            int consumed;
            Assert.True(ring.ReadLatest(out latest, out consumed));
            Assert.Equal(4, consumed);
            Assert.Equal(4u, latest.InputSeq);
            Assert.Equal(0, ring.Count);
            Assert.False(ring.TryRead(out latest));
        }

        [Fact]
        public void Outbox_Overflow_DropsSequencedAndMarksSnapshot_ReliableCounted()
        {
            MatchOutbox outbox = new MatchOutbox(4, 4);
            for (uint seq = 1; seq <= 4; seq++)
            {
                Assert.True(outbox.TryWriteSequenced(BuildState(1, 2, seq)));
            }
            Assert.False(outbox.TryWriteSequenced(BuildState(1, 2, 5)));
            Assert.Equal(1, outbox.SequencedDroppedCount);
            Assert.True(outbox.IsSnapshotRequested(2));
            Assert.False(outbox.IsSnapshotRequested(1));
            Assert.Equal(4, outbox.PendingSequenced);
            OutboxItem item;
            for (uint seq = 1; seq <= 4; seq++)
            {
                Assert.True(outbox.TryReadSequenced(out item));
                Assert.Equal(seq, item.Sequence);
            }
            Assert.False(outbox.TryReadSequenced(out item));

            for (uint seq = 1; seq <= 4; seq++)
            {
                Assert.True(outbox.TryWriteReliable(BuildEvent(1, 3, seq)));
            }
            Assert.False(outbox.TryWriteReliable(BuildEvent(1, 3, 5)));
            Assert.Equal(1, outbox.ReliableOverflowCount);
            Assert.True(outbox.IsSnapshotRequested(3));
            Assert.Equal(4, outbox.PendingReliable);
            Assert.Equal(0x2 | 0x4, outbox.TakeSnapshotRequests());
            Assert.Equal(0, outbox.SnapshotRequestMask);
            for (uint seq = 1; seq <= 4; seq++)
            {
                Assert.True(outbox.TryReadReliable(out item));
                Assert.Equal(seq, item.Sequence);
            }
        }

        [Fact]
        public void Outbox_TickOverflow_MarksSnapshotInsteadOfSilentLoss()
        {
            MatchRoom room = MatchTestRooms.CreateStarted(44u, 1, 60);
            for (int i = 0; i < 400; i++)
            {
                WriteInput(room, i, 1);
                MatchTick.Step(room);
            }
            Assert.True(room.Outbox.SequencedDroppedCount > 0);
            Assert.True(room.Outbox.IsSnapshotRequested(1));
            Assert.True(room.State.Tick == 400u);
        }

        [Fact]
        public void CommandQueue_MultipleProducersSingleConsumer_NoLoss()
        {
            MatchCommandQueue queue = new MatchCommandQueue(4096);
            const int producers = 4;
            const int perProducer = 600;
            Thread[] threads = new Thread[producers];
            for (int p = 0; p < producers; p++)
            {
                int producer = p;
                threads[p] = new Thread(() =>
                {
                    for (int i = 0; i < perProducer; i++)
                    {
                        MatchCommand command = new MatchCommand
                        {
                            Kind = MatchCommandKind.SelectSlot,
                            ActorId = producer + 1,
                            CommandSeq = (uint)(producer * perProducer + i)
                        };
                        while (!queue.TryEnqueue(command))
                        {
                            Thread.Yield();
                        }
                    }
                });
                threads[p].Start();
            }
            for (int p = 0; p < producers; p++)
            {
                threads[p].Join();
            }
            Assert.Equal(0, queue.DroppedCount);
            HashSet<uint> seen = new HashSet<uint>();
            MatchCommand dequeued;
            int count = 0;
            while (queue.TryDequeue(out dequeued))
            {
                Assert.True(seen.Add(dequeued.CommandSeq), "Дубль команды " + dequeued.CommandSeq);
                count++;
            }
            Assert.Equal(producers * perProducer, count);

            MatchCommandQueue small = new MatchCommandQueue(4);
            for (int i = 0; i < 10; i++)
            {
                MatchCommand command = new MatchCommand { Kind = MatchCommandKind.Ready, CommandSeq = (uint)i };
                bool accepted = small.TryEnqueue(command);
                Assert.Equal(i < 4, accepted);
            }
            Assert.Equal(6, small.DroppedCount);
            for (int i = 0; i < 4; i++)
            {
                Assert.True(small.TryDequeue(out dequeued));
                Assert.Equal((uint)i, dequeued.CommandSeq);
            }
            Assert.False(small.TryDequeue(out dequeued));
            Assert.True(small.TryEnqueue(new MatchCommand { Kind = MatchCommandKind.Ready, CommandSeq = 99u }));
            Assert.True(small.TryDequeue(out dequeued));
            Assert.Equal(99u, dequeued.CommandSeq);
        }

        [Fact]
        public void SimWorker_RunsRoomAndRemovesClosed()
        {
            MatchRoom room = MatchTestRooms.CreateStarted(21u, 1, 60);
            using (SimWorker worker = new SimWorker(4))
            {
                worker.AddRoom(room);
                worker.Start();
                Assert.True(worker.IsRunning);
                Stopwatch watch = Stopwatch.StartNew();
                while (room.State.Tick < 15 && watch.ElapsedMilliseconds < 3000)
                {
                    Thread.Sleep(5);
                }
                Assert.True(room.State.Tick >= 15, "Воркер не тикает: Tick=" + room.State.Tick);
                Assert.True(worker.TicksExecuted >= 15);
                MatchCommand close = new MatchCommand { Kind = MatchCommandKind.Close };
                Assert.True(room.Commands.TryEnqueue(close));
                while (worker.RoomCount > 0 && watch.ElapsedMilliseconds < 3000)
                {
                    Thread.Sleep(5);
                }
                Assert.Equal(0, worker.RoomCount);
                worker.Stop();
                Assert.False(worker.IsRunning);
                uint stoppedAt = room.State.Tick;
                Thread.Sleep(60);
                Assert.Equal(stoppedAt, room.State.Tick);
            }
        }

        private static void WriteInput(MatchRoom room, int tick, int actors)
        {
            for (int slot = 0; slot < actors; slot++)
            {
                MatchInput input = MatchTestRooms.Input((uint)(tick / 2 + 1), slot == 0 ? 0.5f : -0.5f,
                    1f, 15f + tick * 0.1f, 0f, tick % 11 == 0 ? (uint)MatchButtons.Jump : 0u);
                room.InputRings[slot].TryWrite(input);
            }
        }

        private static void DrainOutbox(MatchRoom room)
        {
            OutboxItem item;
            while (room.Outbox.TryReadReliable(out item))
            {
            }
            while (room.Outbox.TryReadSequenced(out item))
            {
            }
        }

        private static OutboxItem BuildState(int roomId, int actorId, uint seq)
        {
            OutboxItem item = new OutboxItem();
            item.Kind = OutboxKind.State;
            item.Channel = OutboxChannel.Sequenced;
            item.Delivery = OutboxDelivery.Sequenced;
            item.RoomId = roomId;
            item.ActorId = actorId;
            item.Sequence = seq;
            return item;
        }

        private static OutboxItem BuildEvent(int roomId, int actorId, uint seq)
        {
            OutboxItem item = new OutboxItem();
            item.Kind = OutboxKind.Event;
            item.Channel = OutboxChannel.Reliable;
            item.Delivery = OutboxDelivery.ReliableOrdered;
            item.RoomId = roomId;
            item.ActorId = actorId;
            item.Sequence = seq;
            item.Type = (byte)MatchEventType.Spawn;
            return item;
        }
    }
}
