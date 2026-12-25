using System;
using System.Threading;

namespace Vlbs.Server.Match
{
    [Flags]
    public enum MatchButtons : uint
    {
        None = 0,
        Jump = 1,
        SlowWalk = 2,
        Sprint = 4,
        Fire = 8,
        AltFire = 16,
        Use = 32
    }

    public struct MatchInput
    {
        public const uint AllButtons = (uint)(MatchButtons.Jump | MatchButtons.SlowWalk | MatchButtons.Sprint
            | MatchButtons.Fire | MatchButtons.AltFire | MatchButtons.Use);
        public const int MaxSlot = 15;

        public uint InputSeq;
        public uint ClientTick;
        public float MoveX;
        public float MoveZ;
        public float Yaw;
        public float Pitch;
        public uint Buttons;
        public byte Slot;

        public bool IsValid()
        {
            if (!float.IsFinite(MoveX) || !float.IsFinite(MoveZ) || !float.IsFinite(Yaw) || !float.IsFinite(Pitch))
            {
                return false;
            }
            if (MoveX < -1f || MoveX > 1f || MoveZ < -1f || MoveZ > 1f)
            {
                return false;
            }
            if (Pitch < -90f || Pitch > 90f || Slot > MaxSlot)
            {
                return false;
            }
            return (Buttons & ~AllButtons) == 0;
        }

        public static MatchInput Stop(in MatchInput previous)
        {
            MatchInput input = previous;
            input.MoveX = 0f;
            input.MoveZ = 0f;
            input.Buttons = 0;
            return input;
        }
    }

    // SPSC: пишет poll-поток, читает тик комнаты. При переполнении новые входы отбрасываются,
    // счётчик OverrunCount растёт, а тик забирает только самый свежий вход и помечает InputOverrun.
    public sealed class MatchInputRing
    {
        public const int DefaultCapacity = 32;

        private readonly MatchInput[] _items;
        private readonly int _mask;
        private long _writeCount;
        private long _readCount;
        private long _overrunCount;

        public MatchInputRing()
            : this(DefaultCapacity)
        {
        }

        public MatchInputRing(int capacity)
        {
            if (capacity < 2 || (capacity & (capacity - 1)) != 0)
            {
                throw new ArgumentOutOfRangeException(nameof(capacity), "Ёмкость кольца входа должна быть степенью двойки ≥ 2");
            }
            _items = new MatchInput[capacity];
            _mask = capacity - 1;
        }

        public int Capacity => _items.Length;

        public int Count
        {
            get { return (int)(Volatile.Read(ref _writeCount) - Volatile.Read(ref _readCount)); }
        }

        public long OverrunCount => Volatile.Read(ref _overrunCount);

        public bool TryWrite(in MatchInput input)
        {
            long write = Volatile.Read(ref _writeCount);
            long read = Volatile.Read(ref _readCount);
            if (write - read >= _items.Length)
            {
                Volatile.Write(ref _overrunCount, Volatile.Read(ref _overrunCount) + 1);
                return false;
            }
            _items[(int)(write & _mask)] = input;
            Volatile.Write(ref _writeCount, write + 1);
            return true;
        }

        public bool TryRead(out MatchInput input)
        {
            long read = Volatile.Read(ref _readCount);
            if (read == Volatile.Read(ref _writeCount))
            {
                input = default;
                return false;
            }
            input = _items[(int)(read & _mask)];
            Volatile.Write(ref _readCount, read + 1);
            return true;
        }

        // Читает всё накопленное и возвращает только последний вход (старые отбрасываются).
        public bool ReadLatest(out MatchInput latest, out int consumed)
        {
            latest = default;
            consumed = 0;
            bool hasAny = false;
            MatchInput item;
            while (TryRead(out item))
            {
                latest = item;
                consumed++;
                hasAny = true;
            }
            return hasAny;
        }

        // Вызывается только потребителем (тиком), когда производитель не пишет.
        public int Clear()
        {
            long read = Volatile.Read(ref _readCount);
            long write = Volatile.Read(ref _writeCount);
            if (write == read)
            {
                return 0;
            }
            Volatile.Write(ref _readCount, write);
            return (int)(write - read);
        }
    }
}
