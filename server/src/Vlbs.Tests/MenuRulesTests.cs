using System.Linq;
using Vlbs.Protocol;
using Vlbs.Server.Catalog;
using Vlbs.Server.Menu;
using Xunit;

namespace Vlbs.Tests
{
    public class MenuRulesTests
    {
        [Fact]
        public void BuyWeapon_WithSilver_ChargesCatalogPriceAndMarksOwned()
        {
            using MenuTestContext context = new MenuTestContext();
            long beforeRevision = context.Inventory.LoadState(context.AccountId).Revision;

            VlbsMenuResponse response = context.Send(VlbsMenuAction.BuyWeapon, 1, itemId: 5);

            Assert.True(response.Ok);
            Assert.Equal(-5200, response.Outcome.MoneyDelta);
            MenuState state = context.Inventory.LoadState(context.AccountId);
            Assert.Equal(999999 - 5200, state.Money);
            Assert.True(state.Weapons.Single(weapon => weapon.Id == 5).Owned);
            Assert.Equal(beforeRevision + 1, state.Revision);
            Assert.Equal(1, StorageTestSupport.Scalar(context.Database.Path,
                "SELECT owned FROM account_weapons WHERE account_id = $id AND weapon_id = 5",
                command => command.Parameters.AddWithValue("$id", context.AccountId)));
        }

        [Fact]
        public void BuyWeapon_WithGold_UsesGoldAndKeepsSilver()
        {
            using MenuTestContext context = new MenuTestContext();

            VlbsMenuResponse response = context.Send(VlbsMenuAction.BuyWeapon, 1, itemId: 10);

            Assert.True(response.Ok);
            Assert.Equal(-75, response.Outcome.GoldDelta);
            MenuState state = context.Inventory.LoadState(context.AccountId);
            Assert.Equal(999999, state.Money);
            Assert.Equal(999999 - 75, state.Gold);
        }

        [Fact]
        public void BuyWeapon_InsufficientFunds_LeavesStateUntouched()
        {
            using MenuTestContext context = new MenuTestContext();
            StorageTestSupport.Execute(context.Database.Path, "UPDATE accounts SET money = 100 WHERE id = $id",
                command => command.Parameters.AddWithValue("$id", context.AccountId));
            long beforeRevision = context.Inventory.LoadState(context.AccountId).Revision;

            VlbsMenuResponse response = context.Send(VlbsMenuAction.BuyWeapon, 1, itemId: 5);

            Assert.False(response.Ok);
            Assert.Equal(VlbsErrorCode.InsufficientFunds, response.ErrorCode);
            MenuState state = context.Inventory.LoadState(context.AccountId);
            Assert.Equal(100, state.Money);
            Assert.DoesNotContain(state.Weapons, weapon => weapon.Id == 5);
            Assert.Equal(beforeRevision, state.Revision);
        }

        [Fact]
        public void BuyWeapon_RepeatRequestIdAndAlreadyOwned_DoNotChargeTwice()
        {
            using MenuTestContext context = new MenuTestContext();

            VlbsMenuResponse first = context.Send(VlbsMenuAction.BuyWeapon, 50, itemId: 5);
            VlbsMenuResponse repeated = context.Send(VlbsMenuAction.BuyWeapon, 50, itemId: 5);
            VlbsMenuResponse again = context.Send(VlbsMenuAction.BuyWeapon, 51, itemId: 5);

            Assert.True(first.Ok);
            Assert.Equal(first.Outcome.MoneyDelta, repeated.Outcome.MoneyDelta);
            Assert.True(repeated.Ok);
            Assert.False(again.Ok);
            Assert.Equal(VlbsErrorCode.AlreadyOwned, again.ErrorCode);
            Assert.Equal(999999 - 5200, context.Inventory.LoadState(context.AccountId).Money);
        }

        [Fact]
        public void BuyWeapon_LockedSecretAndUnknown_AreRejected()
        {
            using MenuTestContext context = new MenuTestContext();

            Assert.Equal(VlbsErrorCode.Locked, context.Send(VlbsMenuAction.BuyWeapon, 1, itemId: 17).ErrorCode);
            Assert.Equal(VlbsErrorCode.Locked, context.Send(VlbsMenuAction.BuyWeapon, 2, itemId: 31).ErrorCode);
            Assert.Equal(VlbsErrorCode.ItemNotFound, context.Send(VlbsMenuAction.BuyWeapon, 3, itemId: -1).ErrorCode);
            Assert.Equal(VlbsErrorCode.ItemNotFound, context.Send(VlbsMenuAction.BuyWeapon, 4, itemId: 9999).ErrorCode);
            Assert.Equal(999999, context.Inventory.LoadState(context.AccountId).Money);
        }

        [Fact]
        public void BuyPlayerSkin_ChargesGrantsAndValidates()
        {
            using MenuTestContext context = new MenuTestContext();
            long beforeRevision = context.Inventory.LoadState(context.AccountId).Revision;

            VlbsMenuResponse first = context.Send(VlbsMenuAction.BuyPlayerSkin, 1, itemId: 0, subItemId: 1);

            Assert.True(first.Ok);
            Assert.Equal(-6000, first.Outcome.MoneyDelta);
            MenuState state = context.Inventory.LoadState(context.AccountId);
            Assert.Equal(999999 - 6000, state.Money);
            Assert.Contains(1, state.PlayerSkins[0]);
            Assert.Equal(beforeRevision + 1, state.Revision);
            Assert.Equal(1, StorageTestSupport.Scalar(context.Database.Path,
                "SELECT COUNT(*) FROM account_player_skins WHERE account_id = $id AND part = 0 AND skin_id = 1",
                command => command.Parameters.AddWithValue("$id", context.AccountId)));

            Assert.Equal(VlbsErrorCode.AlreadyOwned,
                context.Send(VlbsMenuAction.BuyPlayerSkin, 2, itemId: 0, subItemId: 1).ErrorCode);
            Assert.Equal(VlbsErrorCode.BadState,
                context.Send(VlbsMenuAction.BuyPlayerSkin, 3, itemId: 3, subItemId: 0).ErrorCode);
            Assert.Equal(VlbsErrorCode.ItemNotFound,
                context.Send(VlbsMenuAction.BuyPlayerSkin, 4, itemId: 0, subItemId: 999).ErrorCode);

            StorageTestSupport.Execute(context.Database.Path, "UPDATE accounts SET money = 100 WHERE id = $id",
                command => command.Parameters.AddWithValue("$id", context.AccountId));
            Assert.Equal(VlbsErrorCode.InsufficientFunds,
                context.Send(VlbsMenuAction.BuyPlayerSkin, 5, itemId: 2, subItemId: 1).ErrorCode);
        }

        [Fact]
        public void OpenCase_BaseCase_ChargesAndAwardsDeterministicPrize()
        {
            using MenuTestContext context = new MenuTestContext(random: new SequenceRandom(99, 0));
            long beforeRevision = context.Inventory.LoadState(context.AccountId).Revision;
            CasePoolItem expected = MenuTestSupport.PoolItem(context.Catalog, "weapon:4", 0);

            VlbsMenuResponse response = context.Send(VlbsMenuAction.OpenCase, 1, itemId: 2, kind: 0);

            Assert.True(response.Ok);
            Assert.Equal(1, response.Outcome.PrizeKind);
            Assert.Equal(expected.WeaponId, response.Outcome.WeaponId);
            Assert.Equal(expected.SkinId, response.Outcome.SkinId);
            Assert.Equal(-3000, response.Outcome.MoneyDelta);
            MenuState state = context.Inventory.LoadState(context.AccountId);
            Assert.Equal(999999 - 3000, state.Money);
            Assert.Equal(beforeRevision + 1, state.Revision);
            Assert.Contains(state.OwnedSkins, skin => skin.WeaponId == expected.WeaponId
                && skin.SkinId == expected.SkinId && skin.Firestat == 0);
            Assert.Equal(0, StorageTestSupport.Scalar(context.Database.Path,
                "SELECT COUNT(*) FROM account_rewards WHERE account_id = $id",
                command => command.Parameters.AddWithValue("$id", context.AccountId)));
        }

        [Fact]
        public void OpenCase_SkinForUnownedWeapon_StaysInProfileAndSurvivesPurchase()
        {
            using MenuTestContext context = new MenuTestContext(random: new SequenceRandom(99, 0));
            CasePoolItem expected = MenuTestSupport.PoolItem(context.Catalog, "weapon:4", 0);
            int weaponId = expected.WeaponId.Value;
            int skinId = expected.SkinId.Value;
            Assert.DoesNotContain(context.Inventory.LoadState(context.AccountId).Weapons,
                weapon => weapon.Id == weaponId);

            VlbsMenuResponse response = context.Send(VlbsMenuAction.OpenCase, 1, itemId: 2, kind: 0);

            Assert.True(response.Ok);
            VlbsWeaponState unowned = response.Profile.Weapons.Single(weapon => weapon.Id == weaponId);
            Assert.False(unowned.Owned);
            Assert.Equal(new[] { skinId }, unowned.OwnedSkins);

            VlbsMenuResponse bought = context.Send(VlbsMenuAction.BuyWeapon, 2, itemId: weaponId);

            Assert.True(bought.Ok);
            VlbsWeaponState owned = bought.Profile.Weapons.Single(weapon => weapon.Id == weaponId);
            Assert.True(owned.Owned);
            Assert.Equal(new[] { skinId }, owned.OwnedSkins);
            Assert.Equal(1, StorageTestSupport.Scalar(context.Database.Path,
                "SELECT COUNT(*) FROM account_weapon_skins WHERE account_id = $id AND weapon_id = $w AND skin_id = $s",
                command =>
                {
                    command.Parameters.AddWithValue("$id", context.AccountId);
                    command.Parameters.AddWithValue("$w", weaponId);
                    command.Parameters.AddWithValue("$s", skinId);
                }));
            context.Restart();
            VlbsProfile reloaded = context.Send(VlbsMenuAction.RefreshProfile, 3).Profile;
            VlbsWeaponState again = reloaded.Weapons.Single(weapon => weapon.Id == weaponId);
            Assert.True(again.Owned);
            Assert.Equal(new[] { skinId }, again.OwnedSkins);
        }

        [Fact]
        public void OpenCase_QualityWeights_HitEveryBoundary()
        {
            int[] rolls = { 24, 25, 84, 85, 94, 95, 99 };
            int[] qualities = { 1, 2, 2, 3, 3, 4, 4 };
            int[] script = new int[rolls.Length * 2];
            for (int i = 0; i < rolls.Length; i++)
            {
                script[i * 2] = rolls[i];
                script[i * 2 + 1] = 0;
            }
            using MenuTestContext context = new MenuTestContext(random: new SequenceRandom(script));

            for (int i = 0; i < rolls.Length; i++)
            {
                CasePoolItem expected = MenuTestSupport.PoolItem(context.Catalog, "weapon:" + qualities[i], 0);
                VlbsMenuResponse response = context.Send(VlbsMenuAction.OpenCase, (ulong)(10 + i), itemId: 2, kind: 0);
                Assert.True(response.Ok);
                Assert.Equal(expected.WeaponId, response.Outcome.WeaponId);
                Assert.Equal(expected.SkinId, response.Outcome.SkinId);
            }
        }

        [Fact]
        public void OpenCase_SecretCase_SecretSkinUnlocksWeapon()
        {
            using MenuTestContext context = new MenuTestContext(random: new SequenceRandom(0, 99, 0, 0));
            CasePoolItem expected = MenuTestSupport.PoolItem(context.Catalog, "weapon:secret", 0);
            WeaponDefinition weapon = context.Catalog.Weapons.Single(entry => entry.Id == expected.WeaponId);

            VlbsMenuResponse response = context.Send(VlbsMenuAction.OpenCase, 1, itemId: 5, kind: 0);

            Assert.True(response.Ok);
            Assert.True(weapon.Secret);
            Assert.Equal(expected.WeaponId, response.Outcome.WeaponId);
            Assert.Equal(expected.SkinId, response.Outcome.SkinId);
            Assert.Equal(-100, response.Outcome.GoldDelta);
            MenuState state = context.Inventory.LoadState(context.AccountId);
            Assert.Equal(999999 - 100, state.Gold);
            Assert.Contains(state.Weapons, entry => entry.Id == expected.WeaponId && entry.Owned);
            Assert.Equal(1, StorageTestSupport.Scalar(context.Database.Path,
                "SELECT owned FROM account_weapons WHERE account_id = $id AND weapon_id = $weaponId",
                command =>
                {
                    command.Parameters.AddWithValue("$id", context.AccountId);
                    command.Parameters.AddWithValue("$weaponId", expected.WeaponId);
                }));
        }

        [Fact]
        public void OpenCase_FireStatRoll_WritesFirestat()
        {
            using MenuTestContext context = new MenuTestContext(random: new SequenceRandom(50, 0, 0));
            CasePoolItem expected = MenuTestSupport.PoolItem(context.Catalog, "weapon:3", 0);

            VlbsMenuResponse response = context.Send(VlbsMenuAction.OpenCase, 1, itemId: 3, kind: 0);

            Assert.True(response.Ok);
            Assert.True(response.Outcome.Firestat);
            Assert.Equal(expected.WeaponId, response.Outcome.WeaponId);
            Assert.Equal(expected.SkinId, response.Outcome.SkinId);
            Assert.Equal(1, StorageTestSupport.Scalar(context.Database.Path,
                "SELECT firestat FROM account_weapon_skins WHERE account_id = $id AND weapon_id = $w AND skin_id = $s",
                command =>
                {
                    command.Parameters.AddWithValue("$id", context.AccountId);
                    command.Parameters.AddWithValue("$w", expected.WeaponId);
                    command.Parameters.AddWithValue("$s", expected.SkinId);
                }));
        }

        [Fact]
        public void OpenCase_EmptyQualityPool_FallsBackToLowerQuality()
        {
            CatalogData catalog = MenuTestSupport.LoadCatalog();
            catalog.Pools.RemoveAll(pool => pool.Id == "weapon:4");
            CaseDefinition free = catalog.Cases.Single(entry => entry.Kind == 0 && entry.Index == 1);
            free.Weights.Legendary = 5;
            using MenuTestContext context = new MenuTestContext(catalog, new SequenceRandom(50, 54, 0));
            CasePoolItem expected = MenuTestSupport.PoolItem(catalog, "weapon:3", 0);

            VlbsMenuResponse response = context.Send(VlbsMenuAction.OpenCase, 1, itemId: 1, kind: 0);

            Assert.True(response.Ok);
            Assert.Equal(expected.WeaponId, response.Outcome.WeaponId);
            Assert.Equal(expected.SkinId, response.Outcome.SkinId);
            Assert.Equal(0, response.Outcome.MoneyDelta);
            Assert.Equal(0, response.Outcome.GoldDelta);
        }

        [Fact]
        public void OpenCase_FreeCase_GoldBranchAndCooldown()
        {
            SequenceRandom random = new SequenceRandom(0, 0);
            using MenuTestContext context = new MenuTestContext(random: random);
            long now = context.Clock.Now().ToUnixTimeSeconds();

            VlbsMenuResponse first = context.Send(VlbsMenuAction.OpenCase, 1, itemId: 1, kind: 0);
            VlbsMenuResponse blocked = context.Send(VlbsMenuAction.OpenCase, 2, itemId: 1, kind: 0);
            context.Clock.Advance(System.TimeSpan.FromSeconds(10));
            VlbsMenuResponse second = context.Send(VlbsMenuAction.OpenCase, 3, itemId: 1, kind: 0);

            Assert.True(first.Ok);
            Assert.Equal(3, first.Outcome.PrizeKind);
            Assert.Equal(2, first.Outcome.GoldDelta);
            Assert.Equal(0, first.Outcome.MoneyDelta);
            Assert.False(blocked.Ok);
            Assert.Equal(VlbsErrorCode.Cooldown, blocked.ErrorCode);
            // Один ролл на каждый успешный gold-исход; заблокированный КД кейс ролл не тратит.
            Assert.Equal(2, random.Calls);
            Assert.True(second.Ok);
            MenuState state = context.Inventory.LoadState(context.AccountId);
            Assert.Equal(999999 + 4, state.Gold);
            Assert.Equal(now + 10, state.LastAdAt);
            Assert.Equal(now + 10, StorageTestSupport.Scalar(context.Database.Path,
                "SELECT last_ad_at FROM account_rewards WHERE account_id = $id",
                command => command.Parameters.AddWithValue("$id", context.AccountId)));
        }

        [Fact]
        public void OpenCase_StickerCase_AwardsStickerAndRespectsReceipt()
        {
            using MenuTestContext context = new MenuTestContext(random: new SequenceRandom(0, 0, 0, 0));
            CasePoolItem expected = MenuTestSupport.PoolItem(context.Catalog, "sticker:0", 0);
            long beforeRevision = context.Inventory.LoadState(context.AccountId).Revision;

            VlbsMenuResponse first = context.Send(VlbsMenuAction.OpenCase, 1, itemId: 1, kind: 1);
            VlbsMenuResponse repeated = context.Send(VlbsMenuAction.OpenCase, 1, itemId: 1, kind: 1);
            VlbsMenuResponse second = context.Send(VlbsMenuAction.OpenCase, 2, itemId: 1, kind: 1);

            Assert.True(first.Ok);
            Assert.Equal(2, first.Outcome.PrizeKind);
            Assert.Equal(expected.StickerId.Value, first.Outcome.StickerId);
            Assert.Equal(-1500, first.Outcome.MoneyDelta);
            Assert.Equal(first.Outcome.StickerId, repeated.Outcome.StickerId);
            Assert.True(second.Ok);
            MenuState state = context.Inventory.LoadState(context.AccountId);
            Assert.Equal(999999 - 3000, state.Money);
            Assert.Equal(2, state.Stickers.Single(sticker => sticker.Id == expected.StickerId.Value).Count);
            Assert.Equal(beforeRevision + 2, state.Revision);
            Assert.Equal(2, StorageTestSupport.Scalar(context.Database.Path,
                "SELECT count FROM account_stickers WHERE account_id = $id AND sticker_id = $sticker",
                command =>
                {
                    command.Parameters.AddWithValue("$id", context.AccountId);
                    command.Parameters.AddWithValue("$sticker", expected.StickerId.Value);
                }));
        }

        [Fact]
        public void OpenCase_Errors_DoNotGrantOrCharge()
        {
            using MenuTestContext context = new MenuTestContext();
            StorageTestSupport.Execute(context.Database.Path, "UPDATE accounts SET money = 100 WHERE id = $id",
                command => command.Parameters.AddWithValue("$id", context.AccountId));

            Assert.Equal(VlbsErrorCode.InsufficientFunds,
                context.Send(VlbsMenuAction.OpenCase, 1, itemId: 2, kind: 0).ErrorCode);
            Assert.Equal(VlbsErrorCode.BadState,
                context.Send(VlbsMenuAction.OpenCase, 2, itemId: 2, kind: 2).ErrorCode);
            Assert.Equal(VlbsErrorCode.ItemNotFound,
                context.Send(VlbsMenuAction.OpenCase, 3, itemId: 99, kind: 0).ErrorCode);
            MenuState state = context.Inventory.LoadState(context.AccountId);
            Assert.Equal(100, state.Money);
            Assert.Empty(state.OwnedSkins);
            Assert.Equal(0, StorageTestSupport.Scalar(context.Database.Path,
                "SELECT COUNT(*) FROM account_rewards WHERE account_id = $id",
                command => command.Parameters.AddWithValue("$id", context.AccountId)));
        }
    }
}
