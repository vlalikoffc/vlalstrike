using System;
using System.Threading;

namespace Vlbs.Server.Match
{
    public enum OutboxChannel : byte
    {
        Control = 0,
        Reliable = 1,
        Sequenced = 2
    }

    public enum OutboxDelivery : byte
    {
        ReliableOrdered = 1,
        Sequenced = 2
    }

    public enum OutboxKind : byte
    {
        State = 1,
        Event = 2,
        Snapshot = 3
    }

    public struct OutboxItem
    {
        public OutboxKind Kind;
        public byte Type;
        public OutboxChannel Channel;
        public OutboxDelivery Delivery;
        public int RoomId;
        public int ActorId;
        public uint Sequence;
        public uint Param;
        public int Offset;
        public int Length;
        public byte[] Buffer;
    }

    // SPSC: пишет тик комнаты, читает poll-поток (единственный, кто зовёт Peer.Send).
    // Надёжные и Sequenced-элементы лежат в разных кольцах: переполнение Sequenced
    // дропает состояние и ставит актёру «нужен снимок»; переполнение надёжных не молчит.
    public sealed class MatchOutbox
    {
        public const int DefaultReliableCapacity = 512;
        public const int DefaultSequencedCapacity = 128;

        private readonly OutboxRing _reliable;
        private readonly OutboxRing _sequenced;
        private int _snapshotRequestMask;
        private long _reliableOverflowCount;
        private long _sequencedDroppedCount;

        public MatchOutbox()
            : this(DefaultReliableCapacity, DefaultSequencedCapacity)
        {
        }

        public MatchOutbox(int reliableCapacity, int sequencedCapacity)
        {
            _reliable = new OutboxRing(reliableCapacity);
            _sequenced = new OutboxRing(sequencedCapacity);
        }

        public long ReliableOverflowCount => Volatile.Read(ref _reliableOverflowCount);

        public long SequencedDroppedCount => Volatile.Read(ref _sequencedDroppedCount);

        public int PendingReliable => _reliable.Count;

        public int PendingSequenced => _sequenced.Count;

        public int SnapshotRequestMask => Volatile.Read(ref _snapshotRequestMask);

        public bool TryWriteReliable(in OutboxItem item)
        {
            if (_reliable.TryWrite(item))
            {
                return true;
            }
            Volatile.Write(ref _reliableOverflowCount, Volatile.Read(ref _reliableOverflowCount) + 1);
            MarkNeedsSnapshot(item.ActorId);
            return false;
        }

        public bool TryWriteSequenced(in OutboxItem item)
        {
            if (_sequenced.TryWrite(item))
            {
                return true;
            }
            Volatile.Write(ref _sequencedDroppedCount, Volatile.Read(ref _sequencedDroppedCount) + 1);
            MarkNeedsSnapshot(item.ActorId);
            return false;
        }

        public bool TryReadReliable(out OutboxItem item)
        {
            return _reliable.TryRead(out item);
        }

        public bool TryReadSequenced(out OutboxItem item)
        {
            return _sequenced.TryRead(out item);
        }

        // Бит (actorId - 1) означает, что актёру нужен полный снимок.
        public void MarkNeedsSnapshot(int actorId)
        {
            if (actorId < 1 || actorId > MatchConfig.MaxActors)
            {
                return;
            }
            Interlocked.Or(ref _snapshotRequestMask, 1 << (actorId - 1));
        }

        public int TakeSnapshotRequests()
        {
            return Interlocked.Exchange(ref _snapshotRequestMask, 0);
        }

        public bool IsSnapshotRequested(int actorId)
        {
            if (actorId < 1 || actorId > MatchConfig.MaxActors)
            {
                return false;
            }
            return (Volatile.Read(ref _snapshotRequestMask) & (1 << (actorId - 1))) != 0;
        }

        private sealed class OutboxRing
        {
            private readonly OutboxItem[] _items;
            private readonly int _mask;
            private long _writeCount;
            private long _readCount;

            public OutboxRing(int capacity)
            {
                if (capacity < 2 || (capacity & (capacity - 1)) != 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(capacity), "Ёмкость outbox должна быть степенью двойки ≥ 2");
                }
                _items = new OutboxItem[capacity];
                _mask = capacity - 1;
            }

            public int Count
            {
                get { return (int)(Volatile.Read(ref _writeCount) - Volatile.Read(ref _readCount)); }
            }

            public bool TryWrite(in OutboxItem item)
            {
                long write = Volatile.Read(ref _writeCount);
                long read = Volatile.Read(ref _readCount);
                if (write - read >= _items.Length)
                {
                    return false;
                }
                _items[(int)(write & _mask)] = item;
                Volatile.Write(ref _writeCount, write + 1);
                return true;
            }

            public bool TryRead(out OutboxItem item)
            {
                long read = Volatile.Read(ref _readCount);
                if (read == Volatile.Read(ref _writeCount))
                {
                    item = default;
                    return false;
                }
                item = _items[(int)(read & _mask)];
                Volatile.Write(ref _readCount, read + 1);
                return true;
            }
        }
    }
}
