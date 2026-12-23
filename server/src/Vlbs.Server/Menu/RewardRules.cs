using Vlbs.Protocol;
using Vlbs.Server.Catalog;

namespace Vlbs.Server.Menu
{
    public static class RewardRules
    {
        public const int SilverItemId = 0;
        public const int GoldItemId = 1;
        public const byte SilverPrizeKind = 4;
        public const byte GoldPrizeKind = 3;

        public static bool IsCooldownActive(long lastAtSeconds, long nowSeconds, long cooldownSeconds)
        {
            return lastAtSeconds > 0 && nowSeconds - lastAtSeconds < cooldownSeconds;
        }

        public static MenuOutcome RewardAd(MenuState state, CatalogData catalog, int itemId, long nowSeconds)
        {
            if (itemId != SilverItemId && itemId != GoldItemId)
            {
                return new MenuOutcome { Ok = false, ErrorCode = VlbsErrorCode.ItemNotFound };
            }
            RewardSettings rewards = catalog.Rewards;
            if (IsCooldownActive(state.LastAdAt, nowSeconds, rewards.AdCooldownSeconds))
            {
                return new MenuOutcome { Ok = false, ErrorCode = VlbsErrorCode.Cooldown };
            }
            MenuOutcome outcome = new MenuOutcome { Ok = true };
            if (itemId == SilverItemId)
            {
                state.Money += rewards.AdSilver;
                outcome.PrizeKind = SilverPrizeKind;
                outcome.MoneyDelta = (int)rewards.AdSilver;
            }
            else
            {
                state.Gold += rewards.AdGold;
                outcome.PrizeKind = GoldPrizeKind;
                outcome.GoldDelta = (int)rewards.AdGold;
            }
            state.LastAdAt = nowSeconds;
            return outcome;
        }
    }
}
