using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Vlbs.Server.Catalog;
using Xunit;

namespace Vlbs.Tests
{
    public class CatalogTests
    {
        [Fact]
        public void Load_RealCatalog_LoadsExpectedCounts()
        {
            LoadedCatalog loaded = LoadReal();
            CatalogData catalog = loaded.Catalog;
            Assert.Equal(53, catalog.Weapons.Count);
            Assert.Equal(769, catalog.WeaponSkins.Count);
            Assert.Equal(52, catalog.PlayerSkins.Count);
            Assert.Equal(64, catalog.Stickers.Count);
            Assert.Equal(8, catalog.Cases.Count);
            Assert.Equal(8, catalog.Pools.Count);
            Assert.Equal(1102, loaded.BadWords.Count);
            Assert.All(loaded.BadWords, word => Assert.False(string.IsNullOrWhiteSpace(word)));
            Assert.Equal(new[] { 51, 29, 138, 331, 220 },
                Enumerable.Range(0, 5).Select(q => catalog.WeaponSkins.Count(s => s.Quality == q)).ToArray());
            Assert.Equal(new[] { 20, 20, 12 },
                new[] { 0, 1, 2 }.Select(part => catalog.PlayerSkins.Count(s => s.Part == part)).ToArray());
        }

        [Fact]
        public void Load_RealCatalog_WeaponsAndSkinsMatchSource()
        {
            CatalogData catalog = LoadReal().Catalog;
            Dictionary<int, WeaponDefinition> weapons = catalog.Weapons.ToDictionary(w => w.Id);
            Assert.Equal((4800L, 0), (weapons[1].Price, weapons[1].Currency));
            Assert.Equal((5200L, 0), (weapons[5].Price, weapons[5].Currency));
            Assert.Equal((8100L, 0), (weapons[8].Price, weapons[8].Currency));
            Assert.Equal((75L, 1), (weapons[10].Price, weapons[10].Currency));
            Assert.Equal((200L, 1), (weapons[36].Price, weapons[36].Currency));
            Assert.Equal(new[] { "Rifle", "Pistol", "Knife" }, new[] { weapons[1].Type, weapons[2].Type, weapons[4].Type });
            Assert.Equal(8, weapons[1].StickerSlots);
            Assert.Equal(6, weapons[2].StickerSlots);
            Assert.Equal(0, weapons[4].StickerSlots);
            Assert.Equal(0, weapons[31].StickerSlots);
            Assert.Equal(0, weapons[48].StickerSlots);
            Assert.Equal(new[] { 17, 20, 46, 47, 52 },
                weapons.Values.Where(w => w.Lock).Select(w => w.Id).OrderBy(id => id).ToArray());
            Assert.Equal(new[] { 31, 32, 33, 34, 35, 40, 44, 45, 48, 53 },
                weapons.Values.Where(w => w.Secret).Select(w => w.Id).OrderBy(id => id).ToArray());

            Dictionary<(int, int), PlayerSkinDefinition> playerSkins =
                catalog.PlayerSkins.ToDictionary(s => (s.Part, s.SkinId));
            Assert.Equal((6000L, 0), (playerSkins[(0, 1)].Price, playerSkins[(0, 1)].Currency));
            Assert.Equal((80L, 1), (playerSkins[(1, 5)].Price, playerSkins[(1, 5)].Currency));
            Assert.Equal((4000L, 0), (playerSkins[(2, 1)].Price, playerSkins[(2, 1)].Currency));

            Assert.Equal(7, catalog.WeaponSkins.Count(s => s.TemporaryUntil != null));
            Assert.All(catalog.WeaponSkins.Where(s => s.TemporaryUntil != null),
                s => Assert.Matches(@"^\d\d\.\d\d\.\d\d$", s.TemporaryUntil));
            Assert.Equal("Standard", catalog.WeaponSkins.Single(s => s.WeaponId == 1 && s.SkinId == 0).Name);
        }

        [Fact]
        public void Load_RealCatalog_CasesMatchMenuScene()
        {
            CatalogData catalog = LoadReal().Catalog;
            CaseDefinition free = SingleCase(catalog, 0, 1);
            Assert.Equal("Free", free.Name);
            Assert.Equal(0, free.Price);
            Assert.Equal(0, free.Currency);
            Assert.Equal((30, 15, 5, 0),
                (free.Weights.Normal, free.Weights.Base, free.Weights.Professional, free.Weights.Legendary));
            Assert.Equal(0, free.FireStat);
            Assert.Equal(0, free.SecretWeapon);
            Assert.Equal(50, free.MoneyChance);
            Assert.True(free.AdOnly);

            CaseDefinition baseWeapon = SingleCase(catalog, 0, 2);
            Assert.Equal("Base", baseWeapon.Name);
            Assert.Equal((3000L, 0), (baseWeapon.Price, baseWeapon.Currency));
            Assert.Equal((25, 60, 10, 5),
                (baseWeapon.Weights.Normal, baseWeapon.Weights.Base, baseWeapon.Weights.Professional, baseWeapon.Weights.Legendary));
            Assert.Equal(0, baseWeapon.MoneyChance);
            Assert.False(baseWeapon.AdOnly);

            CaseDefinition professional = SingleCase(catalog, 0, 3);
            Assert.Equal((25L, 1), (professional.Price, professional.Currency));
            Assert.Equal((5, 15, 60, 20),
                (professional.Weights.Normal, professional.Weights.Base, professional.Weights.Professional, professional.Weights.Legendary));
            Assert.Equal(5, professional.FireStat);

            CaseDefinition legendary = SingleCase(catalog, 0, 4);
            Assert.Equal((75L, 1), (legendary.Price, legendary.Currency));
            Assert.Equal((2, 13, 25, 60),
                (legendary.Weights.Normal, legendary.Weights.Base, legendary.Weights.Professional, legendary.Weights.Legendary));
            Assert.Equal(10, legendary.FireStat);

            CaseDefinition secret = SingleCase(catalog, 0, 5);
            Assert.Equal("Secret", secret.Name);
            Assert.Equal((100L, 1), (secret.Price, secret.Currency));
            Assert.Equal((0, 8, 15, 75),
                (secret.Weights.Normal, secret.Weights.Base, secret.Weights.Professional, secret.Weights.Legendary));
            Assert.Equal(20, secret.FireStat);
            Assert.Equal(2, secret.SecretWeapon);

            CaseDefinition[] stickerCases = catalog.Cases.Where(c => c.Kind == 1).OrderBy(c => c.Index).ToArray();
            Assert.Equal(new[] { "Base", "Professional", "Legendary" }, stickerCases.Select(c => c.Name).ToArray());
            Assert.Equal(new[] { 1500L, 10L, 25L }, stickerCases.Select(c => c.Price).ToArray());
            Assert.Equal(new[] { 0, 1, 1 }, stickerCases.Select(c => c.Currency).ToArray());
            Assert.Equal((0, 70, 20, 10),
                (stickerCases[0].Weights.Normal, stickerCases[0].Weights.Base, stickerCases[0].Weights.Professional, stickerCases[0].Weights.Legendary));

            Assert.Equal(1, catalog.Cases.Count(c => c.AdOnly));
            Assert.Equal(1, catalog.Cases.Count(c => c.MoneyChance > 0));
        }

        [Fact]
        public void Load_RealCatalog_StarterAndRewards()
        {
            CatalogData catalog = LoadReal().Catalog;
            Assert.Equal(new[] { 3, 4, 12 }, catalog.Starter.Weapons.ToArray());
            Assert.Equal(new[] { 0, 8 }, catalog.Starter.Head.ToArray());
            Assert.Equal(new[] { 0 }, catalog.Starter.Body.ToArray());
            Assert.Equal(new[] { 0 }, catalog.Starter.Legs.ToArray());
            Assert.Equal((999999L, 999999L), (catalog.Starter.Money, catalog.Starter.Gold));
            RewardSettings rewards = catalog.Rewards;
            Assert.Equal(0, rewards.NameChangePriceGold);
            Assert.Equal(3600, rewards.NameChangeCooldownSeconds);
            Assert.Equal(50, rewards.AdSilver);
            Assert.Equal(1, rewards.AdGold);
            Assert.Equal(10, rewards.AdCooldownSeconds);
            Assert.Equal(2, rewards.FreeCaseGoldReward);
        }

        [Fact]
        public void Load_RealCatalog_PoolsMatchSkinsAndStickers()
        {
            CatalogData catalog = LoadReal().Catalog;
            Dictionary<string, CasePoolEntry> pools = catalog.Pools.ToDictionary(p => p.Id);
            string[] poolIds = { "weapon:1", "weapon:2", "weapon:3", "weapon:4", "weapon:secret", "sticker:0", "sticker:1", "sticker:2" };
            Assert.Equal(new[] { 29, 122, 285, 156, 119, 13, 18, 33 },
                poolIds.Select(id => pools[id].Items.Count).ToArray());

            HashSet<(int, int)> skins = new HashSet<(int, int)>(catalog.WeaponSkins.Select(s => (s.WeaponId, s.SkinId)));
            Dictionary<(int, int), int> skinQuality = catalog.WeaponSkins.ToDictionary(s => (s.WeaponId, s.SkinId), s => s.Quality);
            foreach (int quality in new[] { 1, 2, 3, 4 })
            {
                CasePoolEntry pool = pools["weapon:" + quality];
                Assert.Equal(0, pool.Kind);
                Assert.Equal(quality, pool.Quality);
                Assert.All(pool.Items, item =>
                {
                    Assert.NotNull(item.WeaponId);
                    Assert.NotNull(item.SkinId);
                    Assert.Null(item.StickerId);
                    Assert.Contains((item.WeaponId.Value, item.SkinId.Value), skins);
                    Assert.Equal(quality, skinQuality[(item.WeaponId.Value, item.SkinId.Value)]);
                });
            }

            Dictionary<int, WeaponDefinition> weapons = catalog.Weapons.ToDictionary(w => w.Id);
            CasePoolEntry secretPool = pools["weapon:secret"];
            Assert.Equal(0, secretPool.Kind);
            Assert.Equal(5, secretPool.Quality);
            Assert.All(secretPool.Items, item =>
            {
                WeaponDefinition weapon = weapons[item.WeaponId.Value];
                Assert.True(weapon.Secret);
                Assert.False(weapon.Lock);
                Assert.NotEqual(0, skinQuality[(item.WeaponId.Value, item.SkinId.Value)]);
            });

            HashSet<int> stickers = new HashSet<int>(catalog.Stickers.Select(s => s.StickerId));
            foreach (int quality in new[] { 0, 1, 2 })
            {
                CasePoolEntry pool = pools["sticker:" + quality];
                Assert.Equal(1, pool.Kind);
                Assert.Equal(quality, pool.Quality);
                Assert.All(pool.Items, item =>
                {
                    Assert.NotNull(item.StickerId);
                    Assert.Null(item.WeaponId);
                    Assert.Null(item.SkinId);
                    Assert.Contains(item.StickerId.Value, stickers);
                });
            }
        }

        [Fact]
        public void Validate_RealCatalog_Passes()
        {
            CatalogData catalog = LoadFreshCatalog();
            CatalogLoader.Validate(catalog);
        }

        [Fact]
        public void Validate_RejectsBrokenWeaponReferenceInSkin()
        {
            AssertRejected(c => c.WeaponSkins[0].WeaponId = 9999);
        }

        [Fact]
        public void Validate_RejectsNegativeWeaponPrice()
        {
            AssertRejected(c => c.Weapons[0].Price = -1);
            AssertRejected(c => c.Weapons[0].StickerSlots = -1);
        }

        [Fact]
        public void Validate_RejectsBadCurrency()
        {
            AssertRejected(c => c.Cases[1].Currency = 2);
            AssertRejected(c => c.PlayerSkins[0].Currency = 5);
        }

        [Fact]
        public void Validate_RejectsWeightsWithoutPositiveSum()
        {
            AssertRejected(c => c.Cases[0].Weights = new CaseWeights());
            AssertRejected(c => c.Cases[1].Weights.Normal = -1);
        }

        [Fact]
        public void Validate_RejectsBrokenCaseAdRules()
        {
            AssertRejected(c => SingleCase(c, 0, 1).AdOnly = false);
            AssertRejected(c => SingleCase(c, 0, 2).AdOnly = true);
            AssertRejected(c => SingleCase(c, 0, 1).Name = "NotFree");
            AssertRejected(c => SingleCase(c, 0, 1).Price = 10);
        }

        [Fact]
        public void Validate_RejectsDuplicateCases()
        {
            AssertRejected(c => c.Cases.Add(SingleCase(c, 0, 1)));
        }

        [Fact]
        public void Validate_RejectsPaidOrUnknownStarterItems()
        {
            AssertRejected(c => c.Starter.Weapons = new List<int> { 1 });
            AssertRejected(c => c.Starter.Weapons = new List<int> { 999 });
            AssertRejected(c => c.Starter.Head = new List<int> { 1 });
            AssertRejected(c => c.Starter.Legs = new List<int> { 5 });
        }

        [Fact]
        public void Validate_RejectsBrokenPools()
        {
            AssertRejected(c => c.Pools.Single(p => p.Id == "weapon:1").Items.Clear());
            AssertRejected(c => c.Pools.Single(p => p.Id == "weapon:1").Items[0].SkinId = 9999);
            AssertRejected(c => c.Pools.Single(p => p.Id == "sticker:0").Items.Add(new CasePoolItem { StickerId = 999 }));
            AssertRejected(c =>
            {
                CasePoolEntry pool = c.Pools.Single(p => p.Id == "weapon:2");
                pool.Items.Add(pool.Items[0]);
            });
            AssertRejected(c => c.Pools.Single(p => p.Id == "sticker:1").Items[0].WeaponId = 1);
        }

        [Fact]
        public void Validate_RejectsNonPositiveRewards()
        {
            AssertRejected(c => c.Rewards.AdSilver = 0);
            AssertRejected(c => c.Rewards.AdGold = -1);
            AssertRejected(c => c.Rewards.FreeCaseGoldReward = 0);
            AssertRejected(c => c.Rewards.NameChangeCooldownSeconds = 0);
        }

        [Fact]
        public void Validate_RejectsMissingCollections()
        {
            AssertRejected(c => c.Starter = null);
            AssertRejected(c => c.Rewards = null);
            AssertRejected(c => c.Pools = null);
            AssertRejected(c => c.Stickers.Clear());
        }

        [Fact]
        public void Parse_RejectsBrokenJson()
        {
            Assert.Throws<CatalogException>(() => CatalogLoader.Parse(""));
            Assert.Throws<CatalogException>(() => CatalogLoader.Parse("{"));
            Assert.Throws<CatalogException>(() => CatalogLoader.Parse("[]"));
            Assert.Throws<CatalogException>(() => CatalogLoader.Parse("null"));
        }

        [Fact]
        public void Load_RejectsMissingAndEmptyFiles()
        {
            string directory = FindCatalogDirectory();
            Assert.Throws<CatalogException>(() =>
                CatalogLoader.Load(Path.Combine(directory, "nope.json"), Path.Combine(directory, "badwords.txt")));
            Assert.Throws<CatalogException>(() =>
                CatalogLoader.Load(Path.Combine(directory, "catalog.json"), Path.Combine(directory, "nope.txt")));
            string emptyWords = Path.Combine(Path.GetTempPath(), "vlbs-badwords-" + Guid.NewGuid().ToString("N") + ".txt");
            try
            {
                File.WriteAllText(emptyWords, "\n \n");
                Assert.Throws<CatalogException>(() => CatalogLoader.LoadBadWords(emptyWords));
            }
            finally
            {
                File.Delete(emptyWords);
            }
        }

        [Fact]
        public void CasePool_ResolvesPoolsAndFallsBackToLowerQuality()
        {
            CatalogData catalog = LoadFreshCatalog();
            CasePool pools = new CasePool(catalog);
            Assert.Equal("weapon:4", pools.Resolve(0, 4).Id);
            Assert.Equal("weapon:1", pools.Resolve(0, 0).Id);
            Assert.Equal("weapon:4", pools.Resolve(0, 99).Id);
            Assert.Equal("sticker:0", pools.Resolve(1, 0).Id);
            Assert.Equal("sticker:2", pools.Resolve(1, 99).Id);

            catalog.Pools.Single(p => p.Id == "weapon:3").Items.Clear();
            Assert.Equal("weapon:2", pools.Resolve(0, 3).Id);
            catalog.Pools.RemoveAll(p => p.Id == "weapon:2");
            Assert.Equal("weapon:1", pools.Resolve(0, 2).Id);
            Assert.Equal("weapon:1", pools.Resolve(0, 1).Id);
        }

        [Fact]
        public void CasePool_RejectsUnknownKindAndEmptyCatalog()
        {
            CasePool pools = new CasePool(LoadFreshCatalog());
            Assert.Throws<ArgumentOutOfRangeException>(() => pools.Resolve(2, 1));
            CasePool empty = new CasePool(new CatalogData { Pools = new List<CasePoolEntry>() });
            Assert.Throws<InvalidOperationException>(() => empty.Resolve(0, 1));
            Assert.Throws<ArgumentNullException>(() => new CasePool(null));
        }

        [Fact]
        public void CasePool_ResolveSecret_ReturnsSecretPool()
        {
            CatalogData catalog = LoadFreshCatalog();
            CasePool pools = new CasePool(catalog);
            CasePoolEntry secret = pools.ResolveSecret();
            Assert.Equal("weapon:secret", secret.Id);
            Assert.Equal(0, secret.Kind);
            Assert.Equal(5, secret.Quality);
            Assert.Equal(119, secret.Items.Count);

            catalog.Pools.RemoveAll(p => p.Kind == 0 && p.Quality == CasePool.SecretQuality);
            Assert.Throws<InvalidOperationException>(() => pools.ResolveSecret());
        }

        [Fact]
        public void CasePool_Pick_WrapsIndexAndValidatesArguments()
        {
            CasePool pools = new CasePool(LoadFreshCatalog());
            CasePoolEntry pool = pools.Resolve(1, 1);
            for (int index = 0; index < pool.Items.Count * 2; index++)
            {
                Assert.Same(pool.Items[index % pool.Items.Count], pools.Pick(pool, index));
            }
            Assert.Same(pool.Items[2], pools.Pick(pool, pool.Items.Count + 2));
            Assert.Throws<ArgumentOutOfRangeException>(() => pools.Pick(pool, -1));
            Assert.Throws<ArgumentNullException>(() => pools.Pick(null, 0));
            CasePoolEntry emptyPool = new CasePoolEntry { Id = "empty", Kind = 1, Quality = 0, Items = new List<CasePoolItem>() };
            Assert.Throws<InvalidOperationException>(() => pools.Pick(emptyPool, 0));
        }

        private static LoadedCatalog LoadReal()
        {
            string directory = FindCatalogDirectory();
            return CatalogLoader.Load(Path.Combine(directory, "catalog.json"), Path.Combine(directory, "badwords.txt"));
        }

        private static CatalogData LoadFreshCatalog()
        {
            return CatalogLoader.Parse(File.ReadAllText(Path.Combine(FindCatalogDirectory(), "catalog.json")));
        }

        private static void AssertRejected(Action<CatalogData> mutate)
        {
            CatalogData catalog = LoadFreshCatalog();
            mutate(catalog);
            Assert.Throws<CatalogException>(() => CatalogLoader.Validate(catalog));
        }

        private static CaseDefinition SingleCase(CatalogData catalog, int kind, int index)
        {
            return catalog.Cases.Single(c => c.Kind == kind && c.Index == index);
        }

        private static string FindCatalogDirectory()
        {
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
            throw new DirectoryNotFoundException("Не найден server/catalog/catalog.json от " + AppContext.BaseDirectory);
        }
    }
}
