using Vlbs.Protocol;
using Vlbs.Server.Catalog;

namespace Vlbs.Server.Menu
{
    public static class CaseRules
    {
        public const byte WeaponSkinPrizeKind = 1;
        public const byte StickerPrizeKind = 2;
        public const byte GoldPrizeKind = 3;

        public static MenuOutcome OpenCase(
            MenuState state,
            CatalogData catalog,
            CasePool pools,
            IRandomSource random,
            int kind,
            int index,
            long nowSeconds)
        {
            if (kind != CasePool.WeaponKind && kind != CasePool.StickerKind)
            {
                return Fail(VlbsErrorCode.BadState);
            }
            CaseDefinition definition = CatalogLookup.FindCase(catalog, kind, index);
            if (definition == null)
            {
                return Fail(VlbsErrorCode.ItemNotFound);
            }
            if (definition.AdOnly
                && RewardRules.IsCooldownActive(state.LastAdAt, nowSeconds, catalog.Rewards.AdCooldownSeconds))
            {
                return Fail(VlbsErrorCode.Cooldown);
            }
            if (!TrySpend(state, definition.Currency, definition.Price))
            {
                return Fail(VlbsErrorCode.InsufficientFunds);
            }
            int moneyDelta = definition.Currency == 0 ? -(int)definition.Price : 0;
            int goldDelta = definition.Currency == 1 ? -(int)definition.Price : 0;

            if (definition.MoneyChance > 0 && random.Next(100) < definition.MoneyChance)
            {
                return AwardGold(state, catalog, definition, nowSeconds, moneyDelta, goldDelta);
            }

            int quality = RollQuality(definition, kind, random);
            bool firestat = kind == CasePool.WeaponKind
                && definition.FireStat > 0
                && random.Next(100) < definition.FireStat;
            CasePoolEntry entry = pools.Resolve(kind, quality);
            if (kind == CasePool.WeaponKind
                && definition.SecretWeapon > 0
                && random.Next(100) < definition.SecretWeapon)
            {
                entry = pools.ResolveSecret();
            }
            CasePoolItem item = pools.Pick(entry, random.Next(entry.Items.Count));
            if (definition.AdOnly)
            {
                state.LastAdAt = nowSeconds;
            }
            if (kind == CasePool.WeaponKind)
            {
                return AwardWeaponSkin(state, catalog, item, firestat, nowSeconds, moneyDelta, goldDelta);
            }
            return AwardSticker(state, item, moneyDelta, goldDelta);
        }

        private static int RollQuality(CaseDefinition definition, int kind, IRandomSource random)
        {
            CaseWeights weights = definition.Weights;
            int roll = random.Next(weights.Total);
            int tier;
            if (roll < weights.Normal)
            {
                tier = 0;
            }
            else if (roll < weights.Normal + weights.Base)
            {
                tier = 1;
            }
            else if (roll < weights.Normal + weights.Base + weights.Professional)
            {
                tier = 2;
            }
            else
            {
                tier = 3;
            }
            if (kind == CasePool.WeaponKind)
            {
                // У оружия Normal..Legendary — это качества 1..4 (0 — стандартный скин).
                return tier + 1;
            }
            // У стикеров качеств три (0..2), сдвигаем лестницу на один уровень.
            return tier > 0 ? tier - 1 : 0;
        }

        private static MenuOutcome AwardGold(
            MenuState state,
            CatalogData catalog,
            CaseDefinition definition,
            long nowSeconds,
            int moneyDelta,
            int goldDelta)
        {
            long reward = catalog.Rewards.FreeCaseGoldReward;
            state.Gold += reward;
            if (definition.AdOnly)
            {
                state.LastAdAt = nowSeconds;
            }
            return new MenuOutcome
            {
                Ok = true,
                PrizeKind = GoldPrizeKind,
                GoldDelta = goldDelta + (int)reward,
                MoneyDelta = moneyDelta
            };
        }

        private static MenuOutcome AwardWeaponSkin(
            MenuState state,
            CatalogData catalog,
            CasePoolItem item,
            bool firestat,
            long nowSeconds,
            int moneyDelta,
            int goldDelta)
        {
            int weaponId = item.WeaponId.Value;
            int skinId = item.SkinId.Value;
            EnsureSecretWeaponOwned(state, catalog, weaponId);
            MenuWeaponSkin existing = FindSkin(state, weaponId, skinId);
            if (existing == null)
            {
                state.OwnedSkins.Add(new MenuWeaponSkin
                {
                    WeaponId = weaponId,
                    SkinId = skinId,
                    Firestat = firestat ? 1 : 0,
                    AcquiredAt = nowSeconds
                });
            }
            else if (firestat && existing.Firestat == 0)
            {
                existing.Firestat = 1;
            }
            return new MenuOutcome
            {
                Ok = true,
                PrizeKind = WeaponSkinPrizeKind,
                WeaponId = weaponId,
                SkinId = skinId,
                Firestat = firestat,
                GoldDelta = goldDelta,
                MoneyDelta = moneyDelta
            };
        }

        private static void EnsureSecretWeaponOwned(MenuState state, CatalogData catalog, int weaponId)
        {
            WeaponDefinition definition = CatalogLookup.FindWeapon(catalog, weaponId);
            if (definition == null || !definition.Secret)
            {
                return;
            }
            foreach (MenuWeapon weapon in state.Weapons)
            {
                if (weapon.Id == weaponId)
                {
                    weapon.Owned = true;
                    return;
                }
            }
            state.Weapons.Add(new MenuWeapon { Id = weaponId, Owned = true });
        }

        private static MenuWeaponSkin FindSkin(MenuState state, int weaponId, int skinId)
        {
            foreach (MenuWeaponSkin skin in state.OwnedSkins)
            {
                if (skin.WeaponId == weaponId && skin.SkinId == skinId)
                {
                    return skin;
                }
            }
            return null;
        }

        private static MenuOutcome AwardSticker(MenuState state, CasePoolItem item, int moneyDelta, int goldDelta)
        {
            int stickerId = item.StickerId.Value;
            MenuSticker existing = null;
            foreach (MenuSticker sticker in state.Stickers)
            {
                if (sticker.Id == stickerId)
                {
                    existing = sticker;
                    break;
                }
            }
            if (existing != null)
            {
                existing.Count++;
            }
            else
            {
                existing = new MenuSticker { Id = stickerId, Count = 1 };
                state.Stickers.Add(existing);
            }
            return new MenuOutcome
            {
                Ok = true,
                PrizeKind = StickerPrizeKind,
                StickerId = existing.Id,
                GoldDelta = goldDelta,
                MoneyDelta = moneyDelta
            };
        }

        private static bool TrySpend(MenuState state, int currency, long price)
        {
            if (currency == 0)
            {
                if (state.Money < price)
                {
                    return false;
                }
                state.Money -= price;
                return true;
            }
            if (state.Gold < price)
            {
                return false;
            }
            state.Gold -= price;
            return true;
        }

        private static MenuOutcome Fail(VlbsErrorCode code)
        {
            return new MenuOutcome { Ok = false, ErrorCode = code };
        }
    }
}
