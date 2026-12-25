using System;
using System.Threading;

namespace Vlbs.Server.Match
{
    public enum MatchCommandKind : byte
    {
        SelectSlot = 1,
        Reload = 2,
        Use = 3,
        Drop = 4,
        Ready = 5,
        RequestSnapshot = 6,
        Respawn = 7,
        Spectate = 8,
        ActorJoin = 32,
        ActorLeave = 33,
        ActorReconnect = 34,
        ActorOffline = 35,
        Freeze = 36,
        Unfreeze = 37,
        Close = 38
    }

    public struct MatchCommand
    {
        public MatchCommandKind Kind;
        public byte TeamByte;
        public int ActorId;
        public long AccountId;
        public uint CommandSeq;
        public uint Param;

        public Team Team => (Team)TeamByte;
    }

    // MPSC-кольцо на фиксированном массиве: пишут несколько потоков (poll/боты),
    // читает только тик комнаты; локов нет, в тике нет аллокаций.
    public sealed class MatchCommandQueue
    {
        public const int DefaultCapacity = 256;

        private readonly MatchCommand[] _items;
        private readonly long[] _sequence;
        private readonly int _mask;
        private long _head;
        private long _tail;
        private long _droppedCount;

        public MatchCommandQueue()
            : this(DefaultCapacity)
        {
        }

        public MatchCommandQueue(int capacity)
        {
            if (capacity < 2 || (capacity & (capacity - 1)) != 0)
            {
                throw new ArgumentOutOfRangeException(nameof(capacity), "Ёмкость очереди команд должна быть степенью двойки ≥ 2");
            }
            _items = new MatchCommand[capacity];
            _sequence = new long[capacity];
            _mask = capacity - 1;
            for (int i = 0; i < capacity; i++)
            {
                _sequence[i] = i;
            }
        }

        public int Capacity => _items.Length;

        public long DroppedCount => Interlocked.Read(ref _droppedCount);

        public bool TryEnqueue(in MatchCommand command)
        {
            long position = Volatile.Read(ref _tail);
            while (true)
            {
                long sequence = Volatile.Read(ref _sequence[position & _mask]);
                long difference = sequence - position;
                if (difference == 0)
                {
                    long previous = Interlocked.CompareExchange(ref _tail, position + 1, position);
                    if (previous == position)
                    {
                        break;
                    }
                    position = previous;
                    continue;
                }
                if (difference < 0)
                {
                    Interlocked.Increment(ref _droppedCount);
                    return false;
                }
                position = Volatile.Read(ref _tail);
            }
            _items[position & _mask] = command;
            Volatile.Write(ref _sequence[position & _mask], position + 1);
            return true;
        }

        public bool TryDequeue(out MatchCommand command)
        {
            long position = Volatile.Read(ref _head);
            long sequence = Volatile.Read(ref _sequence[position & _mask]);
            if (sequence - (position + 1) < 0)
            {
                command = default;
                return false;
            }
            command = _items[position & _mask];
            Volatile.Write(ref _sequence[position & _mask], position + _items.Length);
            Volatile.Write(ref _head, position + 1);
            return true;
        }
    }
}
