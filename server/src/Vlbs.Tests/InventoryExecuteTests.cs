using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vlbs.Protocol;
using Vlbs.Server.Menu;
using Vlbs.Server.Security;
using Vlbs.Server.Storage;
using Xunit;

namespace Vlbs.Tests
{
    public class InventoryExecuteTests
    {
        [Fact]
        public void Execute_PersistsStateIncrementsRevisionAndWritesReceipt()
        {
            using TempDatabase database = new TempDatabase();
            long accountId = CreateAccount(database);
            InventoryStore inventory = new InventoryStore(database.Path);
            MenuState before = inventory.LoadState(accountId);

            MenuOutcome result = inventory.Execute(accountId, 42UL, 3, state =>
            {
                state.Money -= 5200;
                state.Gold += 2;
                state.DisplayName = "Новый";
                state.LastAdAt = 12345;
                state.LastNameChangeAt = 777;
                state.Weapons.Add(new MenuWeapon { Id = 5, Owned = true, SelectedSkin = 2, LastSkin = 1 });
                state.OwnedSkins.Add(new MenuWeaponSkin { WeaponId = 5, SkinId = 7, Firestat = 1 });
                state.WeaponStickers.Add(new MenuWeaponSticker { WeaponId = 5, SkinId = 7, Slot = 3, StickerId = 9 });
                state.Stickers.Add(new MenuSticker { Id = 4, Count = 2 });
                state.PlayerSkins[0].Add(1);
                state.Selections.Rifle = 5;
                return new MenuOutcome
                {
                    Ok = true, PrizeKind = 1, WeaponId = 5, SkinId = 7, StickerId = 9,
                    Firestat = true, GoldDelta = 2, MoneyDelta = -5200
                };
            });

            Assert.True(result.Ok);
            Assert.Equal(1, result.PrizeKind);
            Assert.Equal(5, result.WeaponId);
            Assert.Equal(7, result.SkinId);
            Assert.Equal(9, result.StickerId);
            Assert.True(result.Firestat);
            Assert.Equal(2, result.GoldDelta);
            Assert.Equal(-5200, result.MoneyDelta);

            MenuState after = inventory.LoadState(accountId);
            Assert.Equal(before.Money - 5200, after.Money);
            Assert.Equal(before.Gold + 2, after.Gold);
            Assert.Equal(before.Revision + 1, after.Revision);
            Assert.Equal("Новый", after.DisplayName);
            Assert.Equal(12345, after.LastAdAt);
            Assert.Equal(777, after.LastNameChangeAt);
            Assert.Contains(after.Weapons, weapon => weapon.Id == 5 && weapon.Owned
                && weapon.SelectedSkin == 2 && weapon.LastSkin == 1);
            Assert.Contains(after.OwnedSkins, skin => skin.WeaponId == 5 && skin.SkinId == 7
                && skin.Firestat == 1 && skin.AcquiredAt > 0);
            Assert.Contains(after.WeaponStickers, sticker => sticker.WeaponId == 5 && sticker.SkinId == 7
                && sticker.Slot == 3 && sticker.StickerId == 9);
            Assert.Contains(after.Stickers, sticker => sticker.Id == 4 && sticker.Count == 2);
            Assert.Contains(1, after.PlayerSkins[0]);
            Assert.Equal(5, after.Selections.Rifle);
            Assert.Equal(3, after.Selections.Pistol);
            Assert.Equal(1, StorageTestSupport.Scalar(database.Path,
                "SELECT COUNT(*) FROM menu_receipts WHERE account_id = $id AND request_id = 42 AND action = 3",
                command => command.Parameters.AddWithValue("$id", accountId)));
        }

        [Fact]
        public void Execute_SameRequestId_ReturnsStoredOutcomeWithoutApplyingAgain()
        {
            using TempDatabase database = new TempDatabase();
            long accountId = CreateAccount(database);
            InventoryStore inventory = new InventoryStore(database.Path);
            MenuState before = inventory.LoadState(accountId);
            const ulong requestId = 0xF000000000000001UL;

            MenuOutcome first = inventory.Execute(accountId, requestId, 1, state =>
            {
                state.Money -= 300;
                state.Gold += 5;
                return new MenuOutcome
                {
                    Ok = true, PrizeKind = 1, WeaponId = 5, SkinId = 7, StickerId = 9,
                    Firestat = true, GoldDelta = 5, MoneyDelta = -300
                };
            });
            int applyCalls = 0;
            MenuOutcome second = inventory.Execute(accountId, requestId, 1, state =>
            {
                applyCalls++;
                state.Money -= 999;
                return new MenuOutcome { Ok = true, MoneyDelta = -999 };
            });

            Assert.Equal(0, applyCalls);
            Assert.Equal(first.ToBytes(), second.ToBytes());
            Assert.Equal(first.Ok, second.Ok);
            Assert.Equal(first.ErrorCode, second.ErrorCode);
            Assert.Equal(first.PrizeKind, second.PrizeKind);
            Assert.Equal(first.WeaponId, second.WeaponId);
            Assert.Equal(first.SkinId, second.SkinId);
            Assert.Equal(first.StickerId, second.StickerId);
            Assert.Equal(first.Firestat, second.Firestat);
            Assert.Equal(first.GoldDelta, second.GoldDelta);
            Assert.Equal(first.MoneyDelta, second.MoneyDelta);
            MenuState after = inventory.LoadState(accountId);
            Assert.Equal(before.Money - 300, after.Money);
            Assert.Equal(before.Gold + 5, after.Gold);
            Assert.Equal(before.Revision + 1, after.Revision);
            Assert.Equal(1, StorageTestSupport.Scalar(database.Path,
                "SELECT COUNT(*) FROM menu_receipts WHERE account_id = $id", command => command.Parameters.AddWithValue("$id", accountId)));
        }

        [Fact]
        public void Execute_FailedOutcome_DoesNotMutateStateButStoresReceipt()
        {
            using TempDatabase database = new TempDatabase();
            long accountId = CreateAccount(database);
            InventoryStore inventory = new InventoryStore(database.Path);
            MenuState before = inventory.LoadState(accountId);

            MenuOutcome failed = inventory.Execute(accountId, 77UL, 1, state =>
            {
                state.Money = 1;
                return new MenuOutcome { Ok = false, ErrorCode = VlbsErrorCode.InsufficientFunds };
            });
            int applyCalls = 0;
            MenuOutcome repeated = inventory.Execute(accountId, 77UL, 1, state =>
            {
                applyCalls++;
                return new MenuOutcome { Ok = true };
            });

            Assert.False(failed.Ok);
            Assert.Equal(VlbsErrorCode.InsufficientFunds, failed.ErrorCode);
            Assert.Equal(0, applyCalls);
            Assert.False(repeated.Ok);
            Assert.Equal(VlbsErrorCode.InsufficientFunds, repeated.ErrorCode);
            MenuState after = inventory.LoadState(accountId);
            Assert.Equal(before.Money, after.Money);
            Assert.Equal(before.Revision, after.Revision);
            Assert.Equal(1, StorageTestSupport.Scalar(database.Path,
                "SELECT COUNT(*) FROM menu_receipts WHERE account_id = $id AND request_id = 77",
                command => command.Parameters.AddWithValue("$id", accountId)));
        }

        [Fact]
        public void Execute_ExceptionInApply_RollsBackAndLeavesNoReceipt()
        {
            using TempDatabase database = new TempDatabase();
            long accountId = CreateAccount(database);
            InventoryStore inventory = new InventoryStore(database.Path);
            MenuState before = inventory.LoadState(accountId);

            MenuOutcome failed = inventory.Execute(accountId, 88UL, 1, state =>
            {
                state.Money = 1;
                state.Weapons.Clear();
                throw new InvalidOperationException("boom");
            });

            Assert.False(failed.Ok);
            Assert.Equal(VlbsErrorCode.Internal, failed.ErrorCode);
            MenuState afterFailure = inventory.LoadState(accountId);
            Assert.Equal(before.Money, afterFailure.Money);
            Assert.Equal(before.Revision, afterFailure.Revision);
            Assert.Equal(3, afterFailure.Weapons.Count);
            Assert.Equal(0, StorageTestSupport.Scalar(database.Path,
                "SELECT COUNT(*) FROM menu_receipts WHERE account_id = $id AND request_id = 88",
                command => command.Parameters.AddWithValue("$id", accountId)));

            MenuOutcome retry = inventory.Execute(accountId, 88UL, 1, state =>
            {
                state.Money -= 10;
                return new MenuOutcome { Ok = true, MoneyDelta = -10 };
            });
            Assert.True(retry.Ok);
            MenuState afterRetry = inventory.LoadState(accountId);
            Assert.Equal(before.Money - 10, afterRetry.Money);
            Assert.Equal(before.Revision + 1, afterRetry.Revision);
        }

        [Fact]
        public async Task Execute_ConcurrentSameRequestId_AppliesOnce()
        {
            using TempDatabase database = new TempDatabase();
            long accountId = CreateAccount(database);
            InventoryStore inventory = new InventoryStore(database.Path);
            long beforeRevision = inventory.LoadState(accountId).Revision;
            int applyCalls = 0;
            using ManualResetEventSlim start = new ManualResetEventSlim(false);

            Task<MenuOutcome> Run()
            {
                return Task.Run(() =>
                {
                    start.Wait();
                    return inventory.Execute(accountId, 900UL, 1, state =>
                    {
                        Interlocked.Increment(ref applyCalls);
                        Thread.Sleep(100);
                        state.Money -= 100;
                        return new MenuOutcome { Ok = true, MoneyDelta = -100 };
                    });
                });
            }

            Task<MenuOutcome> first = Run();
            Task<MenuOutcome> second = Run();
            start.Set();
            MenuOutcome[] results = await Task.WhenAll(first, second);

            Assert.All(results, outcome => Assert.True(outcome.Ok));
            Assert.All(results, outcome => Assert.Equal(-100, outcome.MoneyDelta));
            Assert.Equal(1, applyCalls);
            MenuState state = inventory.LoadState(accountId);
            Assert.Equal(999999 - 100, state.Money);
            Assert.Equal(beforeRevision + 1, state.Revision);
            Assert.Equal(1, StorageTestSupport.Scalar(database.Path,
                "SELECT COUNT(*) FROM menu_receipts WHERE account_id = $id",
                command => command.Parameters.AddWithValue("$id", accountId)));
        }

        [Fact]
        public async Task Execute_ConcurrentDifferentRequestIds_SerializesBalance()
        {
            using TempDatabase database = new TempDatabase();
            long accountId = CreateAccount(database);
            StorageTestSupport.Execute(database.Path, "UPDATE accounts SET money = 100 WHERE id = $id",
                command => command.Parameters.AddWithValue("$id", accountId));
            InventoryStore inventory = new InventoryStore(database.Path);
            long beforeRevision = inventory.LoadState(accountId).Revision;
            using ManualResetEventSlim start = new ManualResetEventSlim(false);

            Task<MenuOutcome> Run(ulong requestId)
            {
                return Task.Run(() =>
                {
                    start.Wait();
                    return inventory.Execute(accountId, requestId, 1, state =>
                    {
                        Thread.Sleep(50);
                        if (state.Money < 100)
                        {
                            return new MenuOutcome { Ok = false, ErrorCode = VlbsErrorCode.InsufficientFunds };
                        }
                        state.Money -= 100;
                        return new MenuOutcome { Ok = true, MoneyDelta = -100 };
                    });
                });
            }

            Task<MenuOutcome> first = Run(901UL);
            Task<MenuOutcome> second = Run(902UL);
            start.Set();
            MenuOutcome[] results = await Task.WhenAll(first, second);

            Assert.Equal(1, results.Count(outcome => outcome.Ok));
            Assert.Equal(1, results.Count(outcome => !outcome.Ok && outcome.ErrorCode == VlbsErrorCode.InsufficientFunds));
            MenuState state = inventory.LoadState(accountId);
            Assert.Equal(0, state.Money);
            Assert.Equal(beforeRevision + 1, state.Revision);
            Assert.Equal(2, StorageTestSupport.Scalar(database.Path,
                "SELECT COUNT(*) FROM menu_receipts WHERE account_id = $id",
                command => command.Parameters.AddWithValue("$id", accountId)));
        }

        [Fact]
        public void Execute_NullApply_Throws()
        {
            using TempDatabase database = new TempDatabase();
            long accountId = CreateAccount(database);
            InventoryStore inventory = new InventoryStore(database.Path);
            Assert.Throws<ArgumentNullException>(() => inventory.Execute(accountId, 1UL, 1, null));
        }

        private static long CreateAccount(TempDatabase database)
        {
            AccountStore store = new AccountStore(database.Path);
            store.Initialize();
            Account account = store.CreateAccount("player", "player", "Player",
                new PasswordHasher(1000).Hash("secret1"), new ManualClock().Now());
            return account.Id;
        }
    }
}
