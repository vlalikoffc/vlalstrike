using System;
using System.Collections.Generic;

namespace Vlbs.Server.Security
{
    public sealed class RateLimiter
    {
        private sealed class Entry
        {
            public DateTimeOffset WindowStart;
            public int Count;
        }

        private readonly object _gate = new object();
        private readonly Dictionary<string, Entry> _entries = new Dictionary<string, Entry>();
        private readonly int _limit;
        private readonly TimeSpan _window;
        private int _operations;

        public RateLimiter(int limit = 10, TimeSpan? window = null)
        {
            if (limit < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(limit));
            }
            _limit = limit;
            _window = window ?? TimeSpan.FromSeconds(60);
            if (_window <= TimeSpan.Zero)
            {
                throw new ArgumentOutOfRangeException(nameof(window));
            }
        }

        public bool Allow(string key, DateTimeOffset now)
        {
            if (key == null)
            {
                key = string.Empty;
            }
            lock (_gate)
            {
                _operations++;
                if (_operations >= 256)
                {
                    _operations = 0;
                    RemoveExpired(now);
                }
                Entry entry;
                if (!_entries.TryGetValue(key, out entry))
                {
                    entry = new Entry { WindowStart = now, Count = 0 };
                    _entries[key] = entry;
                }
                else if (now - entry.WindowStart >= _window)
                {
                    entry.WindowStart = now;
                    entry.Count = 0;
                }
                if (entry.Count >= _limit)
                {
                    return false;
                }
                entry.Count++;
                return true;
            }
        }

        private void RemoveExpired(DateTimeOffset now)
        {
            List<string> expired = new List<string>();
            foreach (KeyValuePair<string, Entry> pair in _entries)
            {
                if (now - pair.Value.WindowStart >= _window * 2)
                {
                    expired.Add(pair.Key);
                }
            }
            for (int i = 0; i < expired.Count; i++)
            {
                _entries.Remove(expired[i]);
            }
        }
    }
}
