using System;
using System.IO;
using System.Threading;
using Vlbs.Protocol;
using Vlbs.Server.Auth;
using Vlbs.Server.Catalog;
using Vlbs.Server.Chat;
using Vlbs.Server.Menu;
using Vlbs.Server.Net;
using Vlbs.Server.Realtime;
using Vlbs.Server.Relay;
using Vlbs.Server.Rooms;
using Vlbs.Server.Security;
using Vlbs.Server.Social;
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

            LoadedCatalog loaded;
            try
            {
                loaded = LoadCatalog();
            }
            catch (CatalogException exception)
            {
                Console.Error.WriteLine(exception.Message);
                return 2;
            }
            CatalogData catalog = loaded.Catalog;

            Action<string> log = message => Console.WriteLine("[vlbs] " + message);
            Func<DateTimeOffset> clock = () => DateTimeOffset.UtcNow;

            AccountStore store = new AccountStore(options.DatabasePath, null, options.StartMoney, options.StartGold);
            store.Initialize();
            store.DeleteExpiredSessions(clock());

            InventoryStore inventory = new InventoryStore(options.DatabasePath, log: log);
            int backfilled = inventory.BackfillExisting(options.StartMoney, options.StartGold);
            int purgedReceipts = inventory.PurgeReceipts(clock().AddHours(-24).ToUnixTimeSeconds());
            Console.WriteLine("[vlbs] backfilled accounts: " + backfilled + ", purged receipts: " + purgedReceipts);

            long nowSeconds = clock().ToUnixTimeSeconds();
            SocialStore socialStore = new SocialStore(options.DatabasePath, log);
            ClanStore clanStore = new ClanStore(options.DatabasePath, log);
            ChatStore chatStore = new ChatStore(options.DatabasePath, log);
            int purgedInvites = clanStore.PurgeExpiredInvites(nowSeconds);
            int purgedMessages = chatStore.PurgeOlderThan(nowSeconds - 7 * 24 * 60 * 60);
            Console.WriteLine("[vlbs] purged invites: " + purgedInvites + ", purged chat messages: " + purgedMessages);

            AuthService auth = new AuthService(store, new PasswordHasher(), clock, inventory);
            MenuService menu = new MenuService(inventory, store, catalog, clock);
            SessionRegistry registry = new SessionRegistry();
            RateLimiter menuLimiter = new RateLimiter(MenuRequestHandler.DefaultLimit, MenuRequestHandler.DefaultWindow);
            MenuRequestHandler menuHandler = new MenuRequestHandler(menu, registry, menuLimiter, clock, log);

            SocialSnapshots snapshots = new SocialSnapshots(socialStore, clanStore, registry);
            SocialNotifications notifications = new SocialNotifications(socialStore, clanStore, store);
            FriendsService friendsService = new FriendsService(socialStore, store, snapshots, clock);
            ClanService clanService = new ClanService(clanStore, snapshots, loaded.BadWords, clock);
            RateLimiter socialLimiter = new RateLimiter(
                SocialRequestHandler.DefaultLimit, SocialRequestHandler.DefaultWindow);
            ClanChatRateLimiter clanChatLimiter = new ClanChatRateLimiter();
            SocialRequestHandler socialHandler = new SocialRequestHandler(
                friendsService, clanService, notifications, socialLimiter, clanChatLimiter, clock, log);

            RateLimiter chatLimiter = new RateLimiter(5, TimeSpan.FromSeconds(10));
            ChatService chatService = new ChatService(
                chatStore, store, chatLimiter, loaded.BadWords, clock, log);
            ChatHandler chatHandler = new ChatHandler(chatService);

            RealtimeSyncPolicy realtimePolicy = new RealtimeSyncPolicy();
            RoomRegistry roomRegistry = new RoomRegistry(options.MaxRooms);
            RoomRules roomRules = new RoomRules(options.Admins);
            RoomRateLimiter roomLimiter = new RoomRateLimiter();
            RelayService relayService = new RelayService(roomRegistry, new RelayRateLimiter());
            RoomService roomService = new RoomService(
                roomRegistry,
                roomRules,
                roomLimiter,
                TimeSpan.FromSeconds(options.RoomGraceSeconds),
                realtimePolicy,
                relayService.HasCachedEvents);
            RoomRequestHandler roomHandler = new RoomRequestHandler(roomService, clock, log);
            RelayRequestHandler relayHandler = new RelayRequestHandler(relayService, registry, clock);

            IconStore iconStore = IconStore.LoadFromFile(options.IconPath, log);
            using VlbsServer server = new VlbsServer(
                options,
                auth,
                clock,
                log: log,
                sessionRegistry: registry,
                menuHandler: menuHandler,
                iconStore: iconStore,
                socialHandler: socialHandler,
                chatHandler: chatHandler,
                roomHandler: roomHandler,
                realtimePolicy: realtimePolicy,
                relayHandler: relayHandler);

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

        private static LoadedCatalog LoadCatalog()
        {
            string directory = FindCatalogDirectory();
            return CatalogLoader.Load(
                Path.Combine(directory, "catalog.json"),
                Path.Combine(directory, "badwords.txt"));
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
