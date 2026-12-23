using System;
using System.Threading;
using Vlbs.Protocol;
using Vlbs.Server.Auth;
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

            AccountStore store = new AccountStore(options.DatabasePath, null, options.StartMoney, options.StartGold);
            store.Initialize();
            store.DeleteExpiredSessions(DateTimeOffset.UtcNow);

            InventoryStore inventory = new InventoryStore(
                options.DatabasePath,
                log: message => Console.WriteLine("[vlbs] " + message));
            int backfilled = inventory.BackfillExisting(options.StartMoney, options.StartGold);
            int purgedReceipts = inventory.PurgeReceipts(DateTimeOffset.UtcNow.AddHours(-24).ToUnixTimeSeconds());
            Console.WriteLine("[vlbs] backfilled accounts: " + backfilled + ", purged receipts: " + purgedReceipts);

            AuthService auth = new AuthService(store, new PasswordHasher(), () => DateTimeOffset.UtcNow);
            using VlbsServer server = new VlbsServer(options, auth, log: message => Console.WriteLine("[vlbs] " + message));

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
    }
}
