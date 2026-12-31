using System;
using System.Collections.Generic;

namespace Vlbs.Server.Relay
{
    public sealed class RelayRateLimiter
    {
        private sealed class Bucket
        {
            public DateTimeOffset WindowStart;
            public int Count;
        }

        // Релей пропускает view-state 201 (~20 Гц), поэтому лимит выше комнатного.
        public const int DefaultLimit = 600;
        public static readonly TimeSpan DefaultWindow = TimeSpan.FromSeconds(10);

        private readonly object _gate = new object();
        private readonly Dictionary<long, Bucket> _buckets = new Dictionary<long, Bucket>();
        private readonly int _limit;
        private readonly TimeSpan _window;
        private int _operations;

        public RelayRateLimiter(int limit = DefaultLimit, TimeSpan? window = null)
        {
            if (limit < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(limit));
            }
            _limit = limit;
            _window = window ?? DefaultWindow;
            if (_window <= TimeSpan.Zero)
            {
                throw new ArgumentOutOfRangeException(nameof(window));
            }
        }

        public bool Allow(long accountId, DateTimeOffset now)
        {
            lock (_gate)
            {
                _operations++;
                if (_operations >= 256)
                {
                    _operations = 0;
                    RemoveExpired(now);
                }
                Bucket bucket;
                if (!_buckets.TryGetValue(accountId, out bucket))
                {
                    bucket = new Bucket { WindowStart = now, Count = 0 };
                    _buckets[accountId] = bucket;
                }
                else if (now - bucket.WindowStart >= _window)
                {
                    bucket.WindowStart = now;
                    bucket.Count = 0;
                }
                if (bucket.Count >= _limit)
                {
                    return false;
                }
                bucket.Count++;
                return true;
            }
        }

        private void RemoveExpired(DateTimeOffset now)
        {
            List<long> expired = new List<long>();
            foreach (KeyValuePair<long, Bucket> pair in _buckets)
            {
                if (now - pair.Value.WindowStart >= _window * 2)
                {
                    expired.Add(pair.Key);
                }
            }
            for (int i = 0; i < expired.Count; i++)
            {
                _buckets.Remove(expired[i]);
            }
        }
    }
}
