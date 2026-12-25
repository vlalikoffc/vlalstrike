using System;
using System.Diagnostics;
using System.Threading;

namespace Vlbs.Server.Match
{
    // Владеет активными матч-комнатами и тикает их по абсолютным дедлайнам Stopwatch.
    // Снаружи в комнату пишут только кольца входа и очередь команд; состояние трогает воркер.
    public sealed class SimWorker : IDisposable
    {
        public const int MaxCatchUpTicks = 5;

        private readonly MatchRoom[] _rooms;
        private readonly long[] _periods;
        private readonly object _gate = new object();
        private int _roomCount;
        private int _running;
        private Thread _thread;
        private long _ticksExecuted;
        private long _lagResyncs;

        public SimWorker(int maxRooms = 128)
        {
            if (maxRooms < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(maxRooms), "Число комнат воркера должно быть ≥ 1");
            }
            _rooms = new MatchRoom[maxRooms];
            _periods = new long[maxRooms];
        }

        public int RoomCount => Volatile.Read(ref _roomCount);

        public long TicksExecuted => Interlocked.Read(ref _ticksExecuted);

        public long LagResyncs => Interlocked.Read(ref _lagResyncs);

        public bool IsRunning => Volatile.Read(ref _running) != 0;

        public void AddRoom(MatchRoom room)
        {
            if (room == null)
            {
                throw new ArgumentNullException(nameof(room));
            }
            lock (_gate)
            {
                if (IsRunning)
                {
                    throw new InvalidOperationException("Нельзя добавлять комнату в уже запущенный SimWorker");
                }
                if (_roomCount >= _rooms.Length)
                {
                    throw new InvalidOperationException("SimWorker заполнен: лимит " + _rooms.Length + " комнат");
                }
                _rooms[_roomCount] = room;
                _periods[_roomCount] = Stopwatch.Frequency / room.State.TickRate;
                _roomCount++;
            }
        }

        public void Start()
        {
            lock (_gate)
            {
                if (IsRunning)
                {
                    return;
                }
                long now = Stopwatch.GetTimestamp();
                for (int i = 0; i < _roomCount; i++)
                {
                    _rooms[i].NextDeadlineStopwatch = now;
                }
                Volatile.Write(ref _running, 1);
                _thread = new Thread(Run);
                _thread.IsBackground = true;
                _thread.Name = "VlbsSim-0";
                _thread.Start();
            }
        }

        public void Stop()
        {
            Volatile.Write(ref _running, 0);
            Thread thread = _thread;
            if (thread == null || thread == Thread.CurrentThread)
            {
                return;
            }
            if (!thread.Join(2000))
            {
                throw new InvalidOperationException("SimWorker не остановился за 2 с");
            }
            _thread = null;
        }

        public void Dispose()
        {
            Stop();
        }

        private void Run()
        {
            long executed = 0;
            while (Volatile.Read(ref _running) != 0)
            {
                long now = Stopwatch.GetTimestamp();
                long nearest = long.MaxValue;
                int index = 0;
                while (index < _roomCount)
                {
                    MatchRoom room = _rooms[index];
                    if (room.IsClosed)
                    {
                        RemoveRoomAt(index);
                        continue;
                    }
                    long period = _periods[index];
                    if (now >= room.NextDeadlineStopwatch)
                    {
                        executed += RunReadyRoom(room, ref period, now);
                        if (room.IsClosed)
                        {
                            RemoveRoomAt(index);
                            continue;
                        }
                        now = Stopwatch.GetTimestamp();
                    }
                    if (room.NextDeadlineStopwatch < nearest)
                    {
                        nearest = room.NextDeadlineStopwatch;
                    }
                    index++;
                }
                if (executed > 0)
                {
                    Interlocked.Add(ref _ticksExecuted, executed);
                    executed = 0;
                }
                SleepUntil(nearest, now);
            }
            if (executed > 0)
            {
                Interlocked.Add(ref _ticksExecuted, executed);
            }
        }

        private long RunReadyRoom(MatchRoom room, ref long period, long now)
        {
            long steps = 0;
            while (steps < MaxCatchUpTicks && now >= room.NextDeadlineStopwatch && !room.IsClosed)
            {
                MatchTick.Step(room);
                room.NextDeadlineStopwatch += period;
                steps++;
            }
            if (now - room.NextDeadlineStopwatch >= period)
            {
                room.NextDeadlineStopwatch = now + period;
                Interlocked.Increment(ref _lagResyncs);
            }
            return steps;
        }

        private void RemoveRoomAt(int index)
        {
            int last = _roomCount - 1;
            if (index != last)
            {
                _rooms[index] = _rooms[last];
                _periods[index] = _periods[last];
            }
            _rooms[last] = null;
            _periods[last] = 0;
            _roomCount = last;
        }

        private static void SleepUntil(long deadline, long now)
        {
            if (deadline == long.MaxValue)
            {
                Thread.Sleep(1);
                return;
            }
            long remaining = deadline - now;
            if (remaining <= 0)
            {
                Thread.Yield();
                return;
            }
            double remainingMs = remaining * 1000.0 / Stopwatch.Frequency;
            if (remainingMs > 1.5)
            {
                Thread.Sleep((int)(remainingMs - 0.5));
                return;
            }
            long spinThreshold = Stopwatch.Frequency / 2000;
            while (deadline - Stopwatch.GetTimestamp() > spinThreshold)
            {
                Thread.SpinWait(50);
            }
            Thread.Yield();
        }
    }
}
