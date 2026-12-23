using System;
using System.IO;
using System.Threading;
using Vlbs.Protocol;
using Vlbs.Server.Auth;
using Vlbs.Server.Catalog;
using Vlbs.Server.Menu;
using Vlbs.Server.Net;
using Vlbs.Server.Security;
using Vlbs.Server.Storage;

namespace Vlbs.Server
{
    public static class Program
    {
        public static int Main(string[] args)
        {
            ServerOptions options;
            try
            {
                options = ServerOptions.Parse(args);
            }
            catch (HelpRequestedException)
            {
                Console.WriteLine(ServerOptions.Usage);
                return 0;
            }
            catch (ArgumentException exception)
            {
                Console.Error.WriteLine(exception.Message);
                Console.Error.WriteLine(ServerOptions.Usage);
                return 2;
            }

            CatalogData catalog;
            try
            {
                catalog = LoadCatalog();
            }
            catch (CatalogException exception)
            {
                Console.Error.WriteLine(exception.Message);
                return 2;
            }

            Action<string> log = message => Console.WriteLine("[vlbs] " + message);
            Func<DateTimeOffset> clock = () => DateTimeOffset.UtcNow;

            AccountStore store = new AccountStore(options.DatabasePath, null, options.StartMoney, options.StartGold);
            store.Initialize();
            store.DeleteExpiredSessions(clock());

            InventoryStore inventory = new InventoryStore(options.DatabasePath, log: log);
            int backfilled = inventory.BackfillExisting(options.StartMoney, options.StartGold);
            int purgedReceipts = inventory.PurgeReceipts(clock().AddHours(-24).ToUnixTimeSeconds());
            Console.WriteLine("[vlbs] backfilled accounts: " + backfilled + ", purged receipts: " + purgedReceipts);

            AuthService auth = new AuthService(store, new PasswordHasher(), clock, inventory);
            MenuService menu = new MenuService(inventory, store, catalog, clock);
            SessionRegistry registry = new SessionRegistry();
            RateLimiter menuLimiter = new RateLimiter(MenuRequestHandler.DefaultLimit, MenuRequestHandler.DefaultWindow);
            MenuRequestHandler menuHandler = new MenuRequestHandler(menu, registry, menuLimiter, clock, log);
            IconStore iconStore = IconStore.LoadFromFile(options.IconPath, log);
            using VlbsServer server = new VlbsServer(
                options,
                auth,
                clock,
                log: log,
                sessionRegistry: registry,
                menuHandler: menuHandler,
                iconStore: iconStore);

            using ManualResetEventSlim shutdown = new ManualResetEventSlim(false);
            Console.CancelKeyPress += (sender, eventArgs) =>
            {
                eventArgs.Cancel = true;
                shutdown.Set();
            };
            AppDomain.CurrentDomain.ProcessExit += (sender, eventArgs) => shutdown.Set();

            try
            {
                server.Start();
            }
            catch (Exception exception)
            {
                Console.Error.WriteLine("start failed: " + exception.Message);
                return 1;
            }

            Console.WriteLine("[vlbs] press Ctrl+C to stop");
            shutdown.Wait();
            return 0;
        }

        private static CatalogData LoadCatalog()
        {
            string directory = FindCatalogDirectory();
            LoadedCatalog loaded = CatalogLoader.Load(
                Path.Combine(directory, "catalog.json"),
                Path.Combine(directory, "badwords.txt"));
            return loaded.Catalog;
        }

        private static string FindCatalogDirectory()
        {
            string direct = Path.Combine(Directory.GetCurrentDirectory(), "catalog");
            if (File.Exists(Path.Combine(direct, "catalog.json")))
            {
                return direct;
            }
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
            throw new CatalogException("Не найден server/catalog/catalog.json");
        }
    }
}
