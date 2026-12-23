using System;
using Vlbs.Protocol;
using Vlbs.Server.Auth;
using Vlbs.Server.Menu;
using Xunit;

namespace Vlbs.Tests
{
    public class RewardTests
    {
        [Fact]
        public void RewardAd_Silver_AddsSilverAndSetsAdTimestamp()
        {
            using MenuTestContext context = new MenuTestContext();
            long now = context.Clock.Now().ToUnixTimeSeconds();
            long beforeRevision = context.Inventory.LoadState(context.AccountId).Revision;

            VlbsMenuResponse response = context.Send(VlbsMenuAction.RewardAd, 1, itemId: 0);

            Assert.True(response.Ok);
            Assert.Equal(RewardRules.SilverPrizeKind, response.Outcome.PrizeKind);
            Assert.Equal(50, response.Outcome.MoneyDelta);
            Assert.Equal(0, response.Outcome.GoldDelta);
            MenuState state = context.Inventory.LoadState(context.AccountId);
            Assert.Equal(999999 + 50, state.Money);
            Assert.Equal(999999, state.Gold);
            Assert.Equal(now, state.LastAdAt);
            Assert.Equal(beforeRevision + 1, state.Revision);
            Assert.Equal(now, StorageTestSupport.Scalar(context.Database.Path,
                "SELECT last_ad_at FROM account_rewards WHERE account_id = $id",
                command => command.Parameters.AddWithValue("$id", context.AccountId)));
        }

        [Fact]
        public void RewardAd_Gold_AddsGoldAndSetsAdTimestamp()
        {
            using MenuTestContext context = new MenuTestContext();
            long now = context.Clock.Now().ToUnixTimeSeconds();

            VlbsMenuResponse response = context.Send(VlbsMenuAction.RewardAd, 1, itemId: 1);

            Assert.True(response.Ok);
            Assert.Equal(RewardRules.GoldPrizeKind, response.Outcome.PrizeKind);
            Assert.Equal(1, response.Outcome.GoldDelta);
            Assert.Equal(0, response.Outcome.MoneyDelta);
            MenuState state = context.Inventory.LoadState(context.AccountId);
            Assert.Equal(999999, state.Money);
            Assert.Equal(999999 + 1, state.Gold);
            Assert.Equal(now, state.LastAdAt);
            Assert.Equal(now, StorageTestSupport.Scalar(context.Database.Path,
                "SELECT last_ad_at FROM account_rewards WHERE account_id = $id",
                command => command.Parameters.AddWithValue("$id", context.AccountId)));
        }

        [Fact]
        public void RewardAd_CooldownBoundary_9999Blocked_10SecondsAllowed()
        {
            using MenuTestContext context = new MenuTestContext();
            long now = context.Clock.Now().ToUnixTimeSeconds();
            Assert.True(context.Send(VlbsMenuAction.RewardAd, 1, itemId: 0).Ok);
            long afterFirstRevision = context.Inventory.LoadState(context.AccountId).Revision;

            context.Clock.Advance(TimeSpan.FromMilliseconds(9999));
            VlbsMenuResponse blocked = context.Send(VlbsMenuAction.RewardAd, 2, itemId: 1);

            Assert.False(blocked.Ok);
            Assert.Equal(VlbsErrorCode.Cooldown, blocked.ErrorCode);
            MenuState blockedState = context.Inventory.LoadState(context.AccountId);
            Assert.Equal(999999 + 50, blockedState.Money);
            Assert.Equal(999999, blockedState.Gold);
            Assert.Equal(now, blockedState.LastAdAt);
            Assert.Equal(afterFirstRevision, blockedState.Revision);

            context.Clock.Advance(TimeSpan.FromMilliseconds(1));
            VlbsMenuResponse allowed = context.Send(VlbsMenuAction.RewardAd, 3, itemId: 1);

            Assert.True(allowed.Ok);
            Assert.Equal(1, allowed.Outcome.GoldDelta);
            MenuState allowedState = context.Inventory.LoadState(context.AccountId);
            Assert.Equal(999999 + 1, allowedState.Gold);
            Assert.Equal(now + 10, allowedState.LastAdAt);
        }

        [Fact]
        public void RewardAd_AndFreeCase_ShareCooldown()
        {
            SequenceRandom random = new SequenceRandom(0, 0);
            using MenuTestContext context = new MenuTestContext(random: random);
            Assert.True(context.Send(VlbsMenuAction.RewardAd, 1, itemId: 0).Ok);

            VlbsMenuResponse blockedCase = context.Send(VlbsMenuAction.OpenCase, 2, itemId: 1, kind: 0);

            Assert.False(blockedCase.Ok);
            Assert.Equal(VlbsErrorCode.Cooldown, blockedCase.ErrorCode);
            Assert.Equal(0, random.Calls);

            context.Clock.Advance(TimeSpan.FromSeconds(10));
            Assert.True(context.Send(VlbsMenuAction.OpenCase, 3, itemId: 1, kind: 0).Ok);
            VlbsMenuResponse blockedAd = context.Send(VlbsMenuAction.RewardAd, 4, itemId: 1);

            Assert.False(blockedAd.Ok);
            Assert.Equal(VlbsErrorCode.Cooldown, blockedAd.ErrorCode);
            Assert.Equal(999999 + 2, context.Inventory.LoadState(context.AccountId).Gold);
        }

        [Fact]
        public void RewardCooldown_PersistsAcrossRestart_AndIsPerAccount()
        {
            using MenuTestContext context = new MenuTestContext();
            Assert.True(context.Send(VlbsMenuAction.RewardAd, 1, itemId: 0).Ok);

            context.Restart();
            Assert.Equal(VlbsErrorCode.Cooldown, context.Send(VlbsMenuAction.RewardAd, 2, itemId: 0).ErrorCode);

            long otherId = context.RegisterAccount("second", "Second");
            VlbsMenuResponse other = context.Service.Handle(otherId,
                MenuTestSupport.Request(VlbsMenuAction.RewardAd, 3, itemId: 0));
            Assert.True(other.Ok);
            Assert.Equal(999999 + 50, other.Profile.Money);

            AuthService auth = new AuthService(context.Accounts, context.Hasher, context.Clock.Now, context.Inventory);
            Assert.True(auth.Login("player", "secret1").Ok);
            Assert.Equal(VlbsErrorCode.Cooldown, context.Send(VlbsMenuAction.RewardAd, 4, itemId: 0).ErrorCode);
        }

        [Fact]
        public void RewardAd_RepeatRequestId_ReturnsReceiptWithoutSecondReward()
        {
            using MenuTestContext context = new MenuTestContext();

            VlbsMenuResponse first = context.Send(VlbsMenuAction.RewardAd, 9, itemId: 0);
            VlbsMenuResponse repeated = context.Send(VlbsMenuAction.RewardAd, 9, itemId: 0);

            Assert.True(first.Ok);
            Assert.True(repeated.Ok);
            Assert.Equal(first.Outcome.MoneyDelta, repeated.Outcome.MoneyDelta);
            Assert.Equal(999999 + 50, context.Inventory.LoadState(context.AccountId).Money);
            Assert.Equal(VlbsErrorCode.Cooldown, context.Send(VlbsMenuAction.RewardAd, 10, itemId: 0).ErrorCode);
        }

        [Fact]
        public void RewardAd_UnknownItem_IsRejectedWithoutSideEffects()
        {
            using MenuTestContext context = new MenuTestContext();

            Assert.Equal(VlbsErrorCode.ItemNotFound, context.Send(VlbsMenuAction.RewardAd, 1, itemId: 2).ErrorCode);
            Assert.Equal(VlbsErrorCode.ItemNotFound, context.Send(VlbsMenuAction.RewardAd, 2, itemId: -1).ErrorCode);

            MenuState state = context.Inventory.LoadState(context.AccountId);
            Assert.Equal(999999, state.Money);
            Assert.Equal(999999, state.Gold);
            Assert.Equal(0, state.LastAdAt);
            Assert.Equal(0, StorageTestSupport.Scalar(context.Database.Path,
                "SELECT COUNT(*) FROM account_rewards WHERE account_id = $id",
                command => command.Parameters.AddWithValue("$id", context.AccountId)));
        }

        [Fact]
        public void OrdinaryCase_DoesNotCreateRewardRow()
        {
            using MenuTestContext context = new MenuTestContext(random: new SequenceRandom(99, 0));

            Assert.True(context.Send(VlbsMenuAction.OpenCase, 1, itemId: 2, kind: 0).Ok);

            Assert.Equal(0, StorageTestSupport.Scalar(context.Database.Path,
                "SELECT COUNT(*) FROM account_rewards WHERE account_id = $id",
                command => command.Parameters.AddWithValue("$id", context.AccountId)));
        }

        [Fact]
        public void OrdinaryCase_DoesNotOverwriteAdTimestamp()
        {
            using MenuTestContext context = new MenuTestContext(random: new SequenceRandom(0, 99, 0));
            long now = context.Clock.Now().ToUnixTimeSeconds();
            Assert.True(context.Send(VlbsMenuAction.OpenCase, 1, itemId: 1, kind: 0).Ok);

            context.Clock.Advance(TimeSpan.FromSeconds(5));
            Assert.True(context.Send(VlbsMenuAction.OpenCase, 2, itemId: 2, kind: 0).Ok);

            Assert.Equal(now, context.Inventory.LoadState(context.AccountId).LastAdAt);
            Assert.Equal(now, StorageTestSupport.Scalar(context.Database.Path,
                "SELECT last_ad_at FROM account_rewards WHERE account_id = $id",
                command => command.Parameters.AddWithValue("$id", context.AccountId)));
            Assert.Equal(VlbsErrorCode.Cooldown, context.Send(VlbsMenuAction.RewardAd, 3, itemId: 0).ErrorCode);
        }
    }
}
