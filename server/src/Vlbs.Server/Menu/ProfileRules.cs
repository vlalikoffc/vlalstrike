using Vlbs.Protocol;
using Vlbs.Server.Catalog;
using Vlbs.Server.Security;

namespace Vlbs.Server.Menu
{
    public static class ProfileRules
    {
        public static MenuOutcome ChangeName(MenuState state, CatalogData catalog, string newName, long nowSeconds)
        {
            string trimmed = newName == null ? null : newName.Trim();
            if (!CredentialsValidator.IsValidDisplayName(trimmed))
            {
                return new MenuOutcome { Ok = false, ErrorCode = VlbsErrorCode.InvalidName };
            }
            RewardSettings rewards = catalog.Rewards;
            if (RewardRules.IsCooldownActive(state.LastNameChangeAt, nowSeconds, rewards.NameChangeCooldownSeconds))
            {
                return new MenuOutcome { Ok = false, ErrorCode = VlbsErrorCode.Cooldown };
            }
            // Смена ника бесплатна: золото не проверяем и не списываем.
            state.DisplayName = trimmed;
            state.LastNameChangeAt = nowSeconds;
            return new MenuOutcome { Ok = true };
        }
    }
}
