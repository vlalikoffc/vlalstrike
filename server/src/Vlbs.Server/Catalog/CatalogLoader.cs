using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace Vlbs.Server.Catalog
{
    public sealed class CatalogException : Exception
    {
        public CatalogException(string message) : base(message)
        {
        }

        public CatalogException(string message, Exception inner) : base(message, inner)
        {
        }
    }

    public sealed class LoadedCatalog
    {
        public CatalogData Catalog { get; }
        public IReadOnlyList<string> BadWords { get; }

        public LoadedCatalog(CatalogData catalog, IReadOnlyList<string> badWords)
        {
            Catalog = catalog;
            BadWords = badWords;
        }
    }

    public static class CatalogLoader
    {
        private const int MaxWeaponSkinQuality = 4;
        private const int MaxStickerQuality = 2;

        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        public static LoadedCatalog Load(string catalogPath, string badWordsPath)
        {
            CatalogData catalog = Parse(ReadTextFile(catalogPath, "каталог"));
            Validate(catalog);
            IReadOnlyList<string> badWords = LoadBadWords(badWordsPath);
            return new LoadedCatalog(catalog, badWords);
        }

        public static CatalogData Parse(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                throw new CatalogException("JSON каталога пуст");
            }
            CatalogData catalog;
            try
            {
                catalog = JsonSerializer.Deserialize<CatalogData>(json, JsonOptions);
            }
            catch (JsonException error)
            {
                throw new CatalogException("Битый JSON каталога: " + error.Message, error);
            }
            if (catalog == null)
            {
                throw new CatalogException("JSON каталога не содержит объект");
            }
            return catalog;
        }

        public static IReadOnlyList<string> LoadBadWords(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                throw new CatalogException("Не указан путь к словарю мата");
            }
            string[] rawLines;
            try
            {
                rawLines = File.ReadAllLines(path);
            }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException || error is ArgumentException)
            {
                throw new CatalogException("Не удалось прочитать словарь мата: " + path, error);
            }
            List<string> words = new List<string>();
            foreach (string line in rawLines)
            {
                string trimmed = line.Trim();
                if (trimmed.Length > 0)
                {
                    words.Add(trimmed);
                }
            }
            if (words.Count == 0)
            {
                throw new CatalogException("Словарь мата пуст: " + path);
            }
            return words;
        }

        public static void Validate(CatalogData catalog)
        {
            if (catalog == null)
            {
                throw new CatalogException("Каталог не задан");
            }
            Require(catalog.Weapons != null && catalog.Weapons.Count > 0, "каталог: пустой список weapons");
            Require(catalog.WeaponSkins != null && catalog.WeaponSkins.Count > 0, "каталог: пустой список weaponSkins");
            Require(catalog.PlayerSkins != null && catalog.PlayerSkins.Count > 0, "каталог: пустой список playerSkins");
            Require(catalog.Stickers != null && catalog.Stickers.Count > 0, "каталог: пустой список stickers");
            Require(catalog.Cases != null && catalog.Cases.Count > 0, "каталог: пустой список cases");
            Require(catalog.Pools != null && catalog.Pools.Count > 0, "каталог: пустой список pools");
            Require(catalog.Starter != null, "каталог: нет starter");
            Require(catalog.Rewards != null, "каталог: нет rewards");

            Dictionary<int, WeaponDefinition> weapons = ValidateWeapons(catalog.Weapons);
            HashSet<(int, int)> weaponSkins = ValidateWeaponSkins(catalog.WeaponSkins, weapons);
            Dictionary<(int, int), long> playerSkins = ValidatePlayerSkins(catalog.PlayerSkins);
            HashSet<int> stickerIds = ValidateStickers(catalog.Stickers);
            ValidateCases(catalog.Cases);
            ValidateStarter(catalog.Starter, weapons, playerSkins);
            ValidateRewards(catalog.Rewards);
            ValidatePools(catalog.Pools, weaponSkins, stickerIds);
        }

        private static Dictionary<int, WeaponDefinition> ValidateWeapons(List<WeaponDefinition> weapons)
        {
            Dictionary<int, WeaponDefinition> byId = new Dictionary<int, WeaponDefinition>();
            foreach (WeaponDefinition weapon in weapons)
            {
                Require(weapon != null, "weapons: пустой элемент");
                Require(weapon.Id > 0, "weapons: id должен быть положительным");
                Require(!byId.ContainsKey(weapon.Id), "weapons: повтор id " + weapon.Id);
                Require(!string.IsNullOrWhiteSpace(weapon.Type), "weapons[" + weapon.Id + "]: пустой type");
                Require(weapon.StickerSlots >= 0, "weapons[" + weapon.Id + "]: отрицательное число слотов наклеек");
                Require(weapon.Price >= 0, "weapons[" + weapon.Id + "]: отрицательная цена");
                Require(weapon.Currency == 0 || weapon.Currency == 1, "weapons[" + weapon.Id + "]: валюта не 0/1");
                byId.Add(weapon.Id, weapon);
            }
            return byId;
        }

        private static HashSet<(int, int)> ValidateWeaponSkins(List<WeaponSkinDefinition> skins, Dictionary<int, WeaponDefinition> weapons)
        {
            HashSet<(int, int)> keys = new HashSet<(int, int)>();
            foreach (WeaponSkinDefinition skin in skins)
            {
                Require(skin != null, "weaponSkins: пустой элемент");
                Require(weapons.ContainsKey(skin.WeaponId), "weaponSkins: нет оружия " + skin.WeaponId);
                Require(skin.SkinId >= 0, "weaponSkins: отрицательный skinId");
                Require(skin.Quality >= 0 && skin.Quality <= MaxWeaponSkinQuality,
                    "weaponSkins[" + skin.WeaponId + "/" + skin.SkinId + "]: качество вне 0.." + MaxWeaponSkinQuality);
                Require(!string.IsNullOrWhiteSpace(skin.Name), "weaponSkins[" + skin.WeaponId + "/" + skin.SkinId + "]: пустое имя");
                Require(keys.Add((skin.WeaponId, skin.SkinId)),
                    "weaponSkins: повтор " + skin.WeaponId + "/" + skin.SkinId);
            }
            return keys;
        }

        private static Dictionary<(int, int), long> ValidatePlayerSkins(List<PlayerSkinDefinition> skins)
        {
            Dictionary<(int, int), long> prices = new Dictionary<(int, int), long>();
            foreach (PlayerSkinDefinition skin in skins)
            {
                Require(skin != null, "playerSkins: пустой элемент");
                Require(skin.Part >= 0 && skin.Part <= 2, "playerSkins: часть вне 0..2");
                Require(skin.SkinId >= 0, "playerSkins: отрицательный skinId");
                Require(skin.Price >= 0, "playerSkins[" + skin.Part + "/" + skin.SkinId + "]: отрицательная цена");
                Require(skin.Currency == 0 || skin.Currency == 1, "playerSkins[" + skin.Part + "/" + skin.SkinId + "]: валюта не 0/1");
                Require(prices.TryAdd((skin.Part, skin.SkinId), skin.Price),
                    "playerSkins: повтор " + skin.Part + "/" + skin.SkinId);
            }
            return prices;
        }

        private static HashSet<int> ValidateStickers(List<StickerDefinition> stickers)
        {
            HashSet<int> ids = new HashSet<int>();
            foreach (StickerDefinition sticker in stickers)
            {
                Require(sticker != null, "stickers: пустой элемент");
                Require(sticker.StickerId >= 0, "stickers: отрицательный stickerId");
                Require(ids.Add(sticker.StickerId), "stickers: повтор id " + sticker.StickerId);
                Require(sticker.Quality >= 0 && sticker.Quality <= MaxStickerQuality,
                    "stickers[" + sticker.StickerId + "]: качество вне 0.." + MaxStickerQuality);
                Require(!string.IsNullOrWhiteSpace(sticker.Name), "stickers[" + sticker.StickerId + "]: пустое имя");
            }
            return ids;
        }

        private static void ValidateCases(List<CaseDefinition> cases)
        {
            HashSet<(int, int)> keys = new HashSet<(int, int)>();
            int adOnlyCount = 0;
            bool hasFreeCase = false;
            foreach (CaseDefinition entry in cases)
            {
                Require(entry != null, "cases: пустой элемент");
                Require(keys.Add((entry.Kind, entry.Index)), "cases: повтор " + entry.Kind + "/" + entry.Index);
                hasFreeCase |= ValidateCase(entry);
                if (entry.AdOnly)
                {
                    adOnlyCount++;
                }
            }
            Require(hasFreeCase, "cases: нет бесплатного Free-кейса (kind=0, index=1)");
            Require(adOnlyCount == 1, "cases: adOnly-кейс должен быть ровно один");
        }

        private static bool ValidateCase(CaseDefinition entry)
        {
            string where = "cases[" + entry.Kind + "/" + entry.Index + "]";
            Require(entry.Kind == 0 || entry.Kind == 1, where + ": вид не 0/1");
            Require(entry.Index >= 1, where + ": index должен быть >= 1");
            Require(!string.IsNullOrWhiteSpace(entry.Name), where + ": пустое имя");
            Require(entry.Currency == 0 || entry.Currency == 1, where + ": валюта не 0/1");
            Require(entry.Price >= 0, where + ": отрицательная цена");
            Require(entry.Weights != null, where + ": нет весов");
            Require(entry.Weights.Normal >= 0 && entry.Weights.Base >= 0
                && entry.Weights.Professional >= 0 && entry.Weights.Legendary >= 0,
                where + ": отрицательный вес");
            Require(entry.Weights.Total > 0, where + ": сумма весов должна быть больше нуля");
            Require(entry.FireStat >= 0, where + ": отрицательный fireStat");
            Require(entry.SecretWeapon >= 0, where + ": отрицательный secretWeapon");
            Require(entry.MoneyChance >= 0 && entry.MoneyChance <= 100, where + ": moneyChance вне 0..100");

            bool isFreeCase = entry.Kind == 0 && entry.Index == 1;
            if (isFreeCase)
            {
                Require(entry.Name == "Free" && entry.Price == 0 && entry.AdOnly,
                    where + ": бесплатный кейс должен быть Free с ценой 0 и adOnly");
            }
            else
            {
                Require(entry.Price > 0, where + ": платный кейс должен иметь цену больше 0");
                Require(!entry.AdOnly, where + ": adOnly допустим только у Free-кейса");
            }
            return isFreeCase;
        }

        private static void ValidateStarter(StarterLoadout starter, Dictionary<int, WeaponDefinition> weapons,
            Dictionary<(int, int), long> playerSkins)
        {
            Require(starter.Weapons != null && starter.Head != null && starter.Body != null && starter.Legs != null,
                "starter: не заданы списки предметов");
            Require(starter.Money >= 0 && starter.Gold >= 0, "starter: отрицательный баланс");
            foreach (int weaponId in starter.Weapons)
            {
                WeaponDefinition weapon;
                Require(weapons.TryGetValue(weaponId, out weapon), "starter: нет оружия " + weaponId);
                Require(weapon.Price == 0, "starter: оружие " + weaponId + " не бесплатное");
            }
            ValidateStarterPart(starter.Head, 0, "head", playerSkins);
            ValidateStarterPart(starter.Body, 1, "body", playerSkins);
            ValidateStarterPart(starter.Legs, 2, "legs", playerSkins);
        }

        private static void ValidateStarterPart(List<int> skinIds, int part, string name,
            Dictionary<(int, int), long> playerSkins)
        {
            foreach (int skinId in skinIds)
            {
                long price;
                Require(playerSkins.TryGetValue((part, skinId), out price), "starter: нет скина " + name + "/" + skinId);
                Require(price == 0, "starter: скин " + name + "/" + skinId + " не бесплатный");
            }
        }

        private static void ValidateRewards(RewardSettings rewards)
        {
            Require(rewards.NameChangePriceGold >= 0, "rewards: отрицательная цена смены ника");
            Require(rewards.NameChangeCooldownSeconds > 0, "rewards: кулдаун смены ника должен быть больше 0");
            Require(rewards.AdSilver > 0 && rewards.AdGold > 0, "rewards: награда за рекламу должна быть больше 0");
            Require(rewards.AdCooldownSeconds > 0, "rewards: кулдаун рекламы должен быть больше 0");
            Require(rewards.FreeCaseGoldReward > 0, "rewards: награда Free-кейса должна быть больше 0");
        }

        private static void ValidatePools(List<CasePoolEntry> pools, HashSet<(int, int)> weaponSkins, HashSet<int> stickerIds)
        {
            HashSet<string> ids = new HashSet<string>();
            HashSet<(int, int)> kindsAndQualities = new HashSet<(int, int)>();
            foreach (CasePoolEntry pool in pools)
            {
                Require(pool != null, "pools: пустой элемент");
                Require(!string.IsNullOrWhiteSpace(pool.Id), "pools: пустой id");
                Require(ids.Add(pool.Id), "pools: повтор id " + pool.Id);
                string where = "pools[" + pool.Id + "]";
                Require(pool.Kind == 0 || pool.Kind == 1, where + ": вид не 0/1");
                Require(pool.Quality >= 0, where + ": отрицательное качество");
                Require(kindsAndQualities.Add((pool.Kind, pool.Quality)), where + ": повтор вида и качества");
                Require(pool.Items != null && pool.Items.Count > 0, where + ": пул не заполнен");
                ValidatePoolItems(pool, where, weaponSkins, stickerIds);
            }
        }

        private static void ValidatePoolItems(CasePoolEntry pool, string where,
            HashSet<(int, int)> weaponSkins, HashSet<int> stickerIds)
        {
            HashSet<(int, int)> weaponItems = new HashSet<(int, int)>();
            HashSet<int> stickerItems = new HashSet<int>();
            foreach (CasePoolItem item in pool.Items)
            {
                Require(item != null, where + ": пустой элемент");
                if (pool.Kind == 0)
                {
                    Require(item.WeaponId.HasValue && item.SkinId.HasValue && !item.StickerId.HasValue,
                        where + ": элемент оружия должен содержать weaponId и skinId");
                    Require(weaponSkins.Contains((item.WeaponId.Value, item.SkinId.Value)),
                        where + ": нет скина оружия " + item.WeaponId.Value + "/" + item.SkinId.Value);
                    Require(weaponItems.Add((item.WeaponId.Value, item.SkinId.Value)), where + ": повтор элемента оружия");
                }
                else
                {
                    Require(item.StickerId.HasValue && !item.WeaponId.HasValue && !item.SkinId.HasValue,
                        where + ": элемент стикера должен содержать только stickerId");
                    Require(stickerIds.Contains(item.StickerId.Value), where + ": нет стикера " + item.StickerId.Value);
                    Require(stickerItems.Add(item.StickerId.Value), where + ": повтор стикера");
                }
            }
        }

        private static string ReadTextFile(string path, string description)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                throw new CatalogException("Не указан путь к файлу: " + description);
            }
            try
            {
                return File.ReadAllText(path);
            }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException || error is ArgumentException)
            {
                throw new CatalogException("Не удалось прочитать " + description + ": " + path, error);
            }
        }

        private static void Require(bool condition, string message)
        {
            if (!condition)
            {
                throw new CatalogException("Каталог не прошёл проверку: " + message);
            }
        }
    }
}
