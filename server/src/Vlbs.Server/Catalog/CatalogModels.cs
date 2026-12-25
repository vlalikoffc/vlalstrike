using System.Collections.Generic;

namespace Vlbs.Server.Catalog
{
    public sealed class CatalogData
    {
        public List<WeaponDefinition> Weapons { get; set; }
        public List<WeaponSkinDefinition> WeaponSkins { get; set; }
        public List<PlayerSkinDefinition> PlayerSkins { get; set; }
        public List<StickerDefinition> Stickers { get; set; }
        public List<CaseDefinition> Cases { get; set; }
        public StarterLoadout Starter { get; set; }
        public RewardSettings Rewards { get; set; }
        public List<CasePoolEntry> Pools { get; set; }
    }

    public sealed class WeaponDefinition
    {
        public int Id { get; set; }
        public string Type { get; set; }
        public bool Lock { get; set; }
        public bool Secret { get; set; }
        public int StickerSlots { get; set; }
        public long Price { get; set; }
        public int Currency { get; set; }
    }

    public sealed class WeaponSkinDefinition
    {
        public int WeaponId { get; set; }
        public int SkinId { get; set; }
        public int Quality { get; set; }
        public string Name { get; set; }
        public string TemporaryUntil { get; set; }
    }

    public sealed class PlayerSkinDefinition
    {
        public int Part { get; set; }
        public int SkinId { get; set; }
        public long Price { get; set; }
        public int Currency { get; set; }
    }

    public sealed class StickerDefinition
    {
        public int StickerId { get; set; }
        public int Quality { get; set; }
        public string Name { get; set; }
    }

    public sealed class CaseDefinition
    {
        public int Kind { get; set; }
        public int Index { get; set; }
        public string Name { get; set; }
        public int Currency { get; set; }
        public long Price { get; set; }
        public CaseWeights Weights { get; set; }
        public int FireStat { get; set; }
        public int SecretWeapon { get; set; }
        public int MoneyChance { get; set; }
        public bool AdOnly { get; set; }
    }

    public sealed class CaseWeights
    {
        public int Normal { get; set; }
        public int Base { get; set; }
        public int Professional { get; set; }
        public int Legendary { get; set; }

        public int Total => Normal + Base + Professional + Legendary;
    }

    public sealed class StarterLoadout
    {
        public List<int> Weapons { get; set; }
        public List<int> Head { get; set; }
        public List<int> Body { get; set; }
        public List<int> Legs { get; set; }
        public long Money { get; set; }
        public long Gold { get; set; }
    }

    public sealed class RewardSettings
    {
        public long NameChangePriceGold { get; set; }
        public long NameChangeCooldownSeconds { get; set; }
        public long AdSilver { get; set; }
        public long AdGold { get; set; }
        public long AdCooldownSeconds { get; set; }
        public long FreeCaseGoldReward { get; set; }
    }

    public sealed class CasePoolEntry
    {
        public string Id { get; set; }
        public int Kind { get; set; }
        public int Quality { get; set; }
        public List<CasePoolItem> Items { get; set; }
    }

    public sealed class CasePoolItem
    {
        // У оружейного пула заполнены WeaponId и SkinId, у стикерного — только StickerId.
        public int? WeaponId { get; set; }
        public int? SkinId { get; set; }
        public int? StickerId { get; set; }
    }
}
