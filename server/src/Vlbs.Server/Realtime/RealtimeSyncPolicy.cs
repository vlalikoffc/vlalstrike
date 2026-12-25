using System;
using System.Collections.Generic;
using Vlbs.Protocol;

namespace Vlbs.Server.Realtime
{
    // Живые данные: любое актуальное состояние сервера (комнаты, список комнат, профиль,
    // соц, лобби, матч...) обязано пересылаться/проверяться не реже RealtimeSyncIntervalMs,
    // даже если оно не менялось. Будущие источники регистрируются через Register и
    // вызываются из poll-потока; клиент считает данные устаревшими после StaleTimeout.
    public sealed class RealtimeSyncPolicy
    {
        private sealed class PeriodicStateSource
        {
            public string Name;
            public Action<DateTimeOffset> Broadcast;
            public DateTimeOffset LastSentAt;
        }

        public static readonly TimeSpan DefaultInterval =
            TimeSpan.FromMilliseconds(VlbsConstants.RealtimeSyncIntervalMs);

        public static readonly TimeSpan DefaultStaleTimeout =
            TimeSpan.FromMilliseconds(VlbsConstants.RealtimeStaleTimeoutMs);

        private readonly TimeSpan _interval;
        private readonly List<PeriodicStateSource> _sources = new List<PeriodicStateSource>();

        public RealtimeSyncPolicy(TimeSpan? interval = null)
        {
            TimeSpan value = interval ?? DefaultInterval;
            if (value <= TimeSpan.Zero)
            {
                throw new ArgumentOutOfRangeException(nameof(interval));
            }
            _interval = value;
        }

        public TimeSpan Interval
        {
            get { return _interval; }
        }

        public TimeSpan StaleTimeout
        {
            get { return DefaultStaleTimeout; }
        }

        public bool IsDue(DateTimeOffset lastSentAt, DateTimeOffset now)
        {
            return now < lastSentAt || now - lastSentAt >= _interval;
        }

        public void Register(string name, DateTimeOffset now, Action<DateTimeOffset> broadcast)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Realtime source name is empty", nameof(name));
            }
            if (broadcast == null)
            {
                throw new ArgumentNullException(nameof(broadcast));
            }
            if (Find(name) != null)
            {
                throw new InvalidOperationException("Realtime source already registered: " + name);
            }
            _sources.Add(new PeriodicStateSource
            {
                Name = name,
                Broadcast = broadcast,
                LastSentAt = now
            });
        }

        public bool Unregister(string name)
        {
            PeriodicStateSource source = Find(name);
            if (source == null)
            {
                return false;
            }
            _sources.Remove(source);
            return true;
        }

        public bool HasSource(string name)
        {
            return Find(name) != null;
        }

        public void MarkSent(string name, DateTimeOffset now)
        {
            PeriodicStateSource source = Find(name);
            if (source == null)
            {
                throw new InvalidOperationException("Unknown realtime source: " + name);
            }
            source.LastSentAt = now;
        }

        public void RunDue(DateTimeOffset now)
        {
            for (int i = 0; i < _sources.Count; i++)
            {
                PeriodicStateSource source = _sources[i];
                if (!IsDue(source.LastSentAt, now))
                {
                    continue;
                }
                source.LastSentAt = now;
                source.Broadcast(now);
            }
        }

        private PeriodicStateSource Find(string name)
        {
            for (int i = 0; i < _sources.Count; i++)
            {
                if (string.Equals(_sources[i].Name, name, StringComparison.Ordinal))
                {
                    return _sources[i];
                }
            }
            return null;
        }
    }
}
