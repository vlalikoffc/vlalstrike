using System;
using System.Linq;
using Vlbs.Protocol;
using Vlbs.Server;
using Vlbs.Server.Auth;
using Vlbs.Server.Menu;
using Vlbs.Server.Security;
using Vlbs.Server.Storage;
using Xunit;

namespace Vlbs.Tests
{
    public class InventoryStoreTests
    {
        private const string Password = "secret1";

        [Fact]
        public void Register_GrantsStartBalancesAndStarterSet()
        {
            using TempDatabase database = new TempDatabase();
            AccountStore store = CreateStore(database.Path);
            AuthService auth = new AuthService(store, new PasswordHasher(1000), new ManualClock().Now);

            AuthOutcome outcome = auth.Register("vlal", Password, "vlal");

            Assert.True(outcome.Ok);
            Assert.Equal(999999, outcome.Profile.Money);
            Assert.Equal(999999, outcome.Profile.Gold);
            Account account = store.FindById(outcome.Profile.AccountId);
            Assert.True(account.StarterGranted);
            Assert.True(account.Revision >= 1);

            InventoryStore inventory = new InventoryStore(database.Path);
            MenuState state = inventory.LoadState(account.Id);
            Assert.Equal(999999, state.Money);
            Assert.Equal(999999, state.Gold);
            Assert.True(state.Revision >= 1);
            Assert.Equal(new[] { 3, 4, 12 }, OwnedWeaponIds(state));
            Assert.Equal(new[] { 0, 8 }, state.PlayerSkins[0].OrderBy(id => id).ToArray());
            Assert.Equal(new[] { 0 }, state.PlayerSkins[1].ToArray());
            Assert.Equal(new[] { 0 }, state.PlayerSkins[2].ToArray());
            Assert.Equal(12, state.Selections.Rifle);
            Assert.Equal(3, state.Selections.Pistol);
            Assert.Equal(4, state.Selections.Knife);
            Assert.Equal(0, state.Selections.Head);
            Assert.Equal(0, state.Selections.Body);
            Assert.Equal(0, state.Selections.Legs);
            Assert.Empty(state.OwnedSkins);
            Assert.Empty(state.WeaponStickers);
            Assert.Empty(state.Stickers);
        }

        [Fact]
        public void Register_WithZeroStartMoney_SkipsBalancesButGrantsStarterSet()
        {
            using TempDatabase database = new TempDatabase();
            AccountStore store = new AccountStore(database.Path, null, 0, 0);
            store.Initialize();
            AuthService auth = new AuthService(store, new PasswordHasher(1000), new ManualClock().Now);

            AuthOutcome outcome = auth.Register("poor", Password, "poor");

            Assert.True(outcome.Ok);
            Assert.Equal(0, outcome.Profile.Money);
            Assert.Equal(0, outcome.Profile.Gold);
            MenuState state = new InventoryStore(database.Path).LoadState(outcome.Profile.AccountId);
            Assert.Equal(new[] { 3, 4, 12 }, OwnedWeaponIds(state));
            Assert.True(store.FindById(outcome.Profile.AccountId).StarterGranted);
        }

        [Fact]
        public void GrantStarterSet_IsIdempotent()
        {
            using TempDatabase database = new TempDatabase();
            CreateStore(database.Path);
            long accountId = StorageTestSupport.InsertAccount(database.Path, "old", 0, 0, false);
            InventoryStore inventory = new InventoryStore(database.Path);

            inventory.GrantStarterSet(accountId);
            MenuState first = inventory.LoadState(accountId);
            inventory.GrantStarterSet(accountId);
            MenuState second = inventory.LoadState(accountId);

            Assert.Equal(new[] { 3, 4, 12 }, OwnedWeaponIds(first));
            Assert.Equal(new[] { 0, 8 }, first.PlayerSkins[0].OrderBy(id => id).ToArray());
            Assert.Equal(12, first.Selections.Rifle);
            Assert.Equal(1, first.Revision);
            Assert.Equal(first.Revision, second.Revision);
            Assert.Equal(3, StorageTestSupport.Scalar(database.Path,
                "SELECT COUNT(*) FROM account_weapons WHERE account_id = $id", command => command.Parameters.AddWithValue("$id", accountId)));
            Assert.True(StorageTestSupport.Scalar(database.Path,
                "SELECT starter_granted FROM accounts WHERE id = $id", command => command.Parameters.AddWithValue("$id", accountId)) == 1);
        }

        [Fact]
        public void BackfillExisting_FillsOnceAndKeepsHigherBalances()
        {
            using TempDatabase database = new TempDatabase();
            CreateStore(database.Path);
            long bigId = StorageTestSupport.InsertAccount(database.Path, "big", 5000000, 5000000, false);
            long smallId = StorageTestSupport.InsertAccount(database.Path, "small", 10, 5, false);
            long zeroId = StorageTestSupport.InsertAccount(database.Path, "zero", 0, 0, false);
            long doneId = StorageTestSupport.InsertAccount(database.Path, "done", 123, 456, true);
            InventoryStore inventory = new InventoryStore(database.Path);

            int firstRun = inventory.BackfillExisting(999999, 999999);
            int secondRun = inventory.BackfillExisting(999999, 999999);

            Assert.Equal(3, firstRun);
            Assert.Equal(0, secondRun);
            AccountStore store = new AccountStore(database.Path);
            AssertBalances(store, bigId, 5000000, 5000000);
            AssertBalances(store, smallId, 999999, 999999);
            AssertBalances(store, zeroId, 999999, 999999);
            AssertBalances(store, doneId, 123, 456);
            foreach (long accountId in new[] { bigId, smallId, zeroId })
            {
                MenuState state = inventory.LoadState(accountId);
                Assert.True(store.FindById(accountId).StarterGranted);
                Assert.Equal(1, state.Revision);
                Assert.Equal(new[] { 3, 4, 12 }, OwnedWeaponIds(state));
                Assert.Equal(new[] { 0, 8 }, state.PlayerSkins[0].OrderBy(id => id).ToArray());
                Assert.Equal(new[] { 0 }, state.PlayerSkins[1].ToArray());
                Assert.Equal(new[] { 0 }, state.PlayerSkins[2].ToArray());
                Assert.Equal(12, state.Selections.Rifle);
                Assert.Equal(3, state.Selections.Pistol);
                Assert.Equal(4, state.Selections.Knife);
            }
            Assert.Empty(inventory.LoadState(doneId).Weapons);
        }

        [Fact]
        public void BackfillExisting_WithZeroConfig_GrantsOnlyStarterSet()
        {
            using TempDatabase database = new TempDatabase();
            CreateStore(database.Path);
            long accountId = StorageTestSupport.InsertAccount(database.Path, "old", 10, 5, false);
            InventoryStore inventory = new InventoryStore(database.Path);

            Assert.Equal(1, inventory.BackfillExisting(0, 0));
            Assert.Equal(0, inventory.BackfillExisting(0, 0));

            Account account = new AccountStore(database.Path).FindById(accountId);
            Assert.Equal(10, account.Money);
            Assert.Equal(5, account.Gold);
            Assert.True(account.StarterGranted);
            Assert.Equal(new[] { 3, 4, 12 }, OwnedWeaponIds(inventory.LoadState(accountId)));
        }

        [Fact]
        public void ServerOptions_ParseStartMoneyAndGold()
        {
            ServerOptions defaults = ServerOptions.Parse(Array.Empty<string>());
            Assert.Equal(999999, defaults.StartMoney);
            Assert.Equal(999999, defaults.StartGold);

            ServerOptions custom = ServerOptions.Parse(new[] { "--start-money", "100", "--start-gold", "0" });
            Assert.Equal(100, custom.StartMoney);
            Assert.Equal(0, custom.StartGold);

            Assert.Throws<ArgumentException>(() => ServerOptions.Parse(new[] { "--start-money", "-1" }));
            Assert.Throws<ArgumentException>(() => ServerOptions.Parse(new[] { "--start-gold", "abc" }));
            Assert.Throws<ArgumentException>(() => ServerOptions.Parse(new[] { "--start-money" }));
        }

        [Fact]
        public void PurgeReceipts_DeletesOldMenuAndSocialReceipts()
        {
            using TempDatabase database = new TempDatabase();
            AccountStore store = CreateStore(database.Path);
            Account account = store.CreateAccount("player", "player", "Player",
                new PasswordHasher(1000).Hash(Password), new ManualClock().Now());
            InventoryStore inventory = new InventoryStore(database.Path);
            inventory.Execute(account.Id, 1UL, 1, state => new MenuOutcome { Ok = true, MoneyDelta = -1 });
            inventory.Execute(account.Id, 2UL, 1, state => new MenuOutcome { Ok = true, MoneyDelta = -1 });
            long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            long old = now - 90000;
            StorageTestSupport.Execute(database.Path,
                "UPDATE menu_receipts SET created_at = $old WHERE account_id = $id AND request_id = 1",
                command => { command.Parameters.AddWithValue("$old", old); command.Parameters.AddWithValue("$id", account.Id); });
            StorageTestSupport.Execute(database.Path, @"
INSERT INTO social_receipts (account_id, request_id, action, outcome, created_at)
VALUES ($id, 10, 1, $outcome, $old), ($id, 11, 1, $outcome, $fresh);", command =>
            {
                command.Parameters.AddWithValue("$id", account.Id);
                command.Parameters.AddWithValue("$outcome", new byte[] { 1 });
                command.Parameters.AddWithValue("$old", old);
                command.Parameters.AddWithValue("$fresh", now);
            });

            int deleted = inventory.PurgeReceipts(now - 86400);

            Assert.Equal(2, deleted);
            Assert.Equal(1, StorageTestSupport.Scalar(database.Path, "SELECT COUNT(*) FROM menu_receipts"));
            Assert.Equal(1, StorageTestSupport.Scalar(database.Path, "SELECT COUNT(*) FROM social_receipts"));
            Assert.Equal(0, inventory.PurgeReceipts(now - 86400));
        }

        [Fact]
        public void LoadState_MissingAccount_Throws()
        {
            using TempDatabase database = new TempDatabase();
            CreateStore(database.Path);
            InventoryStore inventory = new InventoryStore(database.Path);
            Assert.Throws<InvalidOperationException>(() => inventory.LoadState(9999));
        }

        [Fact]
        public void Execute_LoadState_KeepsWeaponStickersPerWeaponWithSharedSkin()
        {
            using TempDatabase database = new TempDatabase();
            CreateStore(database.Path);
            long accountId = StorageTestSupport.InsertAccount(database.Path, "stickers", 0, 0, true);
            InventoryStore inventory = new InventoryStore(database.Path);

            inventory.Execute(accountId, 7UL, 1, state =>
            {
                state.WeaponStickers.Add(new MenuWeaponSticker { WeaponId = 2, SkinId = 14, Slot = 1, StickerId = 0 });
                state.WeaponStickers.Add(new MenuWeaponSticker { WeaponId = 31, SkinId = 14, Slot = 1, StickerId = 1 });
                return new MenuOutcome { Ok = true };
            });

            MenuState loaded = inventory.LoadState(accountId);
            Assert.Equal(2, loaded.WeaponStickers.Count);
            Assert.Contains(loaded.WeaponStickers, sticker => sticker.WeaponId == 2 && sticker.SkinId == 14
                && sticker.Slot == 1 && sticker.StickerId == 0);
            Assert.Contains(loaded.WeaponStickers, sticker => sticker.WeaponId == 31 && sticker.SkinId == 14
                && sticker.Slot == 1 && sticker.StickerId == 1);
        }

        private static AccountStore CreateStore(string databasePath, int startMoney = 999999, int startGold = 999999)
        {
            AccountStore store = new AccountStore(databasePath, null, startMoney, startGold);
            store.Initialize();
            return store;
        }

        private static int[] OwnedWeaponIds(MenuState state)
        {
            return state.Weapons.Where(weapon => weapon.Owned).Select(weapon => weapon.Id).OrderBy(id => id).ToArray();
        }

        private static void AssertBalances(AccountStore store, long accountId, long money, long gold)
        {
            Account account = store.FindById(accountId);
            Assert.Equal(money, account.Money);
            Assert.Equal(gold, account.Gold);
        }
    }
}
