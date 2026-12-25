using System;

namespace Vlbs.Server.Match
{
    // Потоки независимы: вызов в одном потоке не сдвигает последовательность другого.
    public enum RngStreamId : byte
    {
        Damage = 0,
        Spread = 1,
        Spawn = 2,
        Loot = 3,
        Mode = 4,
        Bots = 5
    }

    public struct MatchRng
    {
        public const int StreamCount = 6;
        private const float FloatUnit = 1f / 16777216f;

        private ulong _damage;
        private ulong _spread;
        private ulong _spawn;
        private ulong _loot;
        private ulong _mode;
        private ulong _bots;

        public static MatchRng Create(uint seed)
        {
            MatchRng rng = new MatchRng();
            rng._damage = InitialState(seed, (byte)RngStreamId.Damage);
            rng._spread = InitialState(seed, (byte)RngStreamId.Spread);
            rng._spawn = InitialState(seed, (byte)RngStreamId.Spawn);
            rng._loot = InitialState(seed, (byte)RngStreamId.Loot);
            rng._mode = InitialState(seed, (byte)RngStreamId.Mode);
            rng._bots = InitialState(seed, (byte)RngStreamId.Bots);
            return rng;
        }

        public ulong NextUInt64(RngStreamId stream)
        {
            switch (stream)
            {
                case RngStreamId.Damage:
                    return NextSplitMix(ref _damage);
                case RngStreamId.Spread:
                    return NextSplitMix(ref _spread);
                case RngStreamId.Spawn:
                    return NextSplitMix(ref _spawn);
                case RngStreamId.Loot:
                    return NextSplitMix(ref _loot);
                case RngStreamId.Mode:
                    return NextSplitMix(ref _mode);
                case RngStreamId.Bots:
                    return NextSplitMix(ref _bots);
                default:
                    throw new ArgumentOutOfRangeException(nameof(stream), "Неизвестный поток RNG: " + stream);
            }
        }

        public uint NextUInt(RngStreamId stream)
        {
            return (uint)(NextUInt64(stream) >> 32);
        }

        public bool NextBool(RngStreamId stream)
        {
            return (NextUInt(stream) & 1u) != 0;
        }

        // Верхняя граница не включается, как у целочисленного UnityEngine.Random.Range(int, int).
        public int NextInt(RngStreamId stream, int minInclusive, int maxExclusive)
        {
            if (maxExclusive <= minInclusive)
            {
                throw new ArgumentOutOfRangeException(nameof(maxExclusive),
                    "Пустой диапазон RNG: [" + minInclusive + ", " + maxExclusive + ")");
            }
            ulong width = (ulong)((long)maxExclusive - minInclusive);
            ulong scaled = ((ulong)NextUInt(stream) * width) >> 32;
            return (int)((long)minInclusive + (long)scaled);
        }

        public float NextFloat(RngStreamId stream)
        {
            return (NextUInt(stream) >> 8) * FloatUnit;
        }

        public float NextFloat(RngStreamId stream, float minInclusive, float maxExclusive)
        {
            if (!(maxExclusive >= minInclusive))
            {
                throw new ArgumentOutOfRangeException(nameof(maxExclusive),
                    "Пустой диапазон RNG: [" + minInclusive + ", " + maxExclusive + ")");
            }
            float unit = NextFloat(stream);
            if (minInclusive == maxExclusive)
            {
                return minInclusive;
            }
            return minInclusive + unit * (maxExclusive - minInclusive);
        }

        private static ulong InitialState(uint seed, byte stream)
        {
            ulong mixed = ((ulong)seed << 32) ^ ((ulong)stream * 0xD1B54A32D192ED03UL);
            mixed ^= 0x9E3779B97F4A7C15UL;
            return NextSplitMix(ref mixed);
        }

        private static ulong NextSplitMix(ref ulong state)
        {
            state += 0x9E3779B97F4A7C15UL;
            ulong z = state;
            z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
            z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
            return z ^ (z >> 31);
        }
    }
}
