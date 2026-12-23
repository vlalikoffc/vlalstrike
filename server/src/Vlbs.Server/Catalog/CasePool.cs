using System;
using System.Collections.Generic;

namespace Vlbs.Server.Catalog
{
    public sealed class CasePool
    {
        public const int WeaponKind = 0;
        public const int StickerKind = 1;
        public const int SecretQuality = 5;

        private readonly IReadOnlyList<CasePoolEntry> _pools;

        public CasePool(CatalogData catalog)
        {
            if (catalog == null || catalog.Pools == null)
            {
                throw new ArgumentNullException(nameof(catalog));
            }
            _pools = catalog.Pools;
        }

        /// Берёт пул нужного вида и качества, а если он пуст или не заведён — ближайший младший.
        public CasePoolEntry Resolve(int kind, int quality)
        {
            int minimumQuality = MinimumQuality(kind);
            int current = Math.Max(minimumQuality, Math.Min(quality, SecretQuality - 1));
            while (current >= minimumQuality)
            {
                CasePoolEntry pool = Find(kind, current);
                if (pool != null && pool.Items != null && pool.Items.Count > 0)
                {
                    return pool;
                }
                current--;
            }
            throw new InvalidOperationException("В каталоге нет пула кейса kind=" + kind + " quality<=" + quality);
        }

        public CasePoolEntry ResolveSecret()
        {
            CasePoolEntry pool = Find(WeaponKind, SecretQuality);
            if (pool == null || pool.Items == null || pool.Items.Count == 0)
            {
                throw new InvalidOperationException("В каталоге нет пула weapon:secret");
            }
            return pool;
        }

        public CasePoolItem Pick(CasePoolEntry pool, int index)
        {
            if (pool == null)
            {
                throw new ArgumentNullException(nameof(pool));
            }
            if (index < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(index), "Индекс выбора не может быть отрицательным");
            }
            if (pool.Items == null || pool.Items.Count == 0)
            {
                throw new InvalidOperationException("Пул " + pool.Id + " пуст");
            }
            return pool.Items[index % pool.Items.Count];
        }

        private static int MinimumQuality(int kind)
        {
            if (kind == WeaponKind)
            {
                return 1;
            }
            if (kind == StickerKind)
            {
                return 0;
            }
            throw new ArgumentOutOfRangeException(nameof(kind), "Неизвестный вид кейса: " + kind);
        }

        private CasePoolEntry Find(int kind, int quality)
        {
            foreach (CasePoolEntry pool in _pools)
            {
                if (pool != null && pool.Kind == kind && pool.Quality == quality)
                {
                    return pool;
                }
            }
            return null;
        }
    }
}
