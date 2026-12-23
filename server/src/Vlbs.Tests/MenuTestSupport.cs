using System;
using System.Collections.Generic;
using System.IO;
using Vlbs.Protocol;
using Vlbs.Server.Auth;
using Vlbs.Server.Catalog;
using Vlbs.Server.Menu;
using Vlbs.Server.Security;
using Vlbs.Server.Storage;

namespace Vlbs.Tests
{
    internal sealed class SequenceRandom : IRandomSource
    {
        private readonly Queue<int> _values;

        public int Calls { get; private set; }

        public SequenceRandom(params int[] values)
        {
            _values = new Queue<int>(values);
        }

        public int Next(int maxExclusive)
        {
            Calls++;
            if (_values.Count == 0)
            {
                throw new InvalidOperationException("SequenceRandom: значения закончились");
            }
            int value = _values.Dequeue();
            if (value < 0 || value >= maxExclusive)
            {
                throw new InvalidOperationException("SequenceRandom: " + value + " вне 0.." + (maxExclusive - 1));
            }
            return value;
        }
    }

    internal static class MenuTestSupport
    {
        public static CatalogData LoadCatalog()
        {
            return CatalogLoader.Parse(File.ReadAllText(Path.Combine(CatalogDirectory(), "catalog.json")));
        }

        public static System.Collections.Generic.IReadOnlyList<string> LoadBadWords()
        {
            return CatalogLoader.LoadBadWords(Path.Combine(CatalogDirectory(), "badwords.txt"));
        }

        public static VlbsMenuRequest Request(
            VlbsMenuAction action,
            ulong requestId,
            int itemId = 0,
            int subItemId = 0,
            int slot = 0,
            int extra = 0,
            byte kind = 0,
            string text = "")
        {
            return new VlbsMenuRequest
            {
                RequestId = requestId,
                Action = (byte)action,
                ItemId = itemId,
                SubItemId = subItemId,
                Slot = slot,
                Extra = extra,
                Kind = kind,
                Text = text
            };
        }

        public static CasePoolItem PoolItem(CatalogData catalog, string poolId, int index)
        {
            foreach (CasePoolEntry pool in catalog.Pools)
            {
                if (pool.Id == poolId)
                {
                    return pool.Items[index % pool.Items.Count];
                }
            }
            throw new InvalidOperationException("Нет пула " + poolId);
        }

        private static string FindCatalogDirectory()
        {
            return CatalogDirectory();
        }

        public static string CatalogDirectory()
        {
            DirectoryInfo directory = new DirectoryInfo(AppContext.BaseDirectory);
            for (int depth = 0; depth < 10 && directory != null; depth++)
            {
                string candidate = Path.Combine(directory.FullName, "server", "catalog");
                if (File.Exists(Path.Combine(candidate, "catalog.json")))
                {
                    return candidate;
                }
                directory = directory.Parent;
            }
            throw new DirectoryNotFoundException("Не найден server/catalog/catalog.json от " + AppContext.BaseDirectory);
        }
    }

    internal sealed class MenuTestContext : IDisposable
    {
        private readonly IRandomSource _random;

        public TempDatabase Database { get; } = new TempDatabase();
        public ManualClock Clock { get; } = new ManualClock();
        public PasswordHasher Hasher { get; } = new PasswordHasher(1000);
        public CatalogData Catalog { get; }
        public AccountStore Accounts { get; private set; }
        public InventoryStore Inventory { get; private set; }
        public MenuService Service { get; private set; }
        public long AccountId { get; private set; }

        public MenuTestContext(
            CatalogData catalog = null,
            IRandomSource random = null,
            int startMoney = 999999,
            int startGold = 999999)
        {
            Catalog = catalog ?? MenuTestSupport.LoadCatalog();
            _random = random;
            Accounts = new AccountStore(Database.Path, null, startMoney, startGold);
            Accounts.Initialize();
            Inventory = new InventoryStore(Database.Path);
            Service = new MenuService(Inventory, Accounts, Catalog, Clock.Now, random);
            AccountId = RegisterAccount("player", "Player");
        }

        public long RegisterAccount(string login, string displayName)
        {
            AuthService auth = new AuthService(Accounts, Hasher, Clock.Now, Inventory);
            AuthOutcome outcome = auth.Register(login, "secret1", displayName);
            if (!outcome.Ok)
            {
                throw new InvalidOperationException("Регистрация не удалась: " + outcome.Error);
            }
            return outcome.Profile.AccountId;
        }

        public void Restart(IRandomSource random = null)
        {
            Accounts = new AccountStore(Database.Path);
            Accounts.Initialize();
            Inventory = new InventoryStore(Database.Path);
            Service = new MenuService(Inventory, Accounts, Catalog, Clock.Now, random ?? _random);
        }

        public VlbsMenuResponse Send(
            VlbsMenuAction action,
            ulong requestId,
            int itemId = 0,
            int subItemId = 0,
            int slot = 0,
            int extra = 0,
            byte kind = 0,
            string text = "")
        {
            return Service.Handle(AccountId, MenuTestSupport.Request(
                action, requestId, itemId, subItemId, slot, extra, kind, text));
        }

        public void Dispose()
        {
            Database.Dispose();
        }
    }
}
