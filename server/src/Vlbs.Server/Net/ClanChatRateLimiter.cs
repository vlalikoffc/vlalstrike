using System;
using System.Collections.Generic;

namespace Vlbs.Server.Net
{
    public sealed class ClanChatRateLimiter
    {
        private sealed class Entry
        {
            public double Tokens;
            public DateTimeOffset LastRefill;
            public DateTimeOffset MinuteStart;
            public int MinuteCount;
        }

        private readonly object _gate = new object();
        private readonly Dictionary<string, Entry> _entries = new Dictionary<string, Entry>();
        private readonly double _refillPerSecond;
        private readonly double _burst;
        private readonly int _perMinute;
        private readonly TimeSpan _minuteWindow = TimeSpan.FromMinutes(1);

        public ClanChatRateLimiter(double refillPerSecond = 1.0, double burst = 3.0, int perMinute = 20)
        {
            if (refillPerSecond <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(refillPerSecond));
            }
            if (burst < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(burst));
            }
            if (perMinute < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(perMinute));
            }
            _refillPerSecond = refillPerSecond;
            _burst = burst;
            _perMinute = perMinute;
        }

        public bool Allow(string key, DateTimeOffset now)
        {
            if (key == null)
            {
                key = string.Empty;
            }
            lock (_gate)
            {
                Entry entry;
                if (!_entries.TryGetValue(key, out entry))
                {
                    entry = new Entry
                    {
                        Tokens = _burst,
                        LastRefill = now,
                        MinuteStart = now,
                        MinuteCount = 0
                    };
                    _entries[key] = entry;
                }
                else
                {
                    double elapsed = (now - entry.LastRefill).TotalSeconds;
                    if (elapsed > 0)
                    {
                        entry.Tokens = Math.Min(_burst, entry.Tokens + elapsed * _refillPerSecond);
                        entry.LastRefill = now;
                    }
                    if (now - entry.MinuteStart >= _minuteWindow)
                    {
                        entry.MinuteStart = now;
                        entry.MinuteCount = 0;
                    }
                }
                if (entry.MinuteCount >= _perMinute || entry.Tokens < 1.0)
                {
                    return false;
                }
                entry.MinuteCount++;
                entry.Tokens -= 1.0;
                return true;
            }
        }
    }
}
