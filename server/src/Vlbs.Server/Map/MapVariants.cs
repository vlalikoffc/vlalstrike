using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

// JSON-поля, внутреннее устройство modeObjects/spawns/audit описано в tools/unity-map-exporter/FORMAT.md §14.
namespace Vlbs.Server.Map
{
    public sealed class MapVariantMode
    {
        public int GameMode;
        public string Name;
        public string[] Maps = Array.Empty<string>();
        public string[] Scenes = Array.Empty<string>();
        public string[] MissingScenes = Array.Empty<string>();
        public bool Unused;
        public string Reason;
        public string[] RequiredModeObjects = Array.Empty<string>();
        public JsonElement Audit;
    }

    public sealed class MapUnusedMode
    {
        public int GameMode;
        public string Name;
        public string Reason;
    }

    public sealed class MapMissingScene
    {
        public string Scene;
        public int[] Modes = Array.Empty<int>();
        public bool Unused;
    }

    public sealed class MapVariantMapEntry
    {
        public string Id;
        public string Name;
        public string Scene;
        public int[] Modes = Array.Empty<int>();
        public string[] ModeControllers = Array.Empty<string>();
        public JsonElement[] ModeObjects = Array.Empty<JsonElement>();
        public bool HasSpawns;
        public JsonElement Spawns;
        public JsonElement Audit;
        public string[] MissingRefs = Array.Empty<string>();
        public string[] Warnings = Array.Empty<string>();
        public string[] Flags = Array.Empty<string>();
    }

    public sealed class MapVariantAnomaly
    {
        public string Map;
        public string Code;
        public string Detail;
    }

    public sealed class MapVariantsManifest
    {
        public int FormatVersion;
        public string GameVersion;
        public string ModeSource;
        public List<MapVariantMode> Modes = new List<MapVariantMode>();
        public List<MapUnusedMode> UnusedModes = new List<MapUnusedMode>();
        public List<MapMissingScene> MissingScenes = new List<MapMissingScene>();
        public List<MapVariantMapEntry> MapVariants = new List<MapVariantMapEntry>();
        public List<MapVariantAnomaly> Anomalies = new List<MapVariantAnomaly>();

        public MapVariantMode FindMode(int gameMode)
        {
            for (int i = 0; i < Modes.Count; i++)
            {
                if (Modes[i].GameMode == gameMode)
                {
                    return Modes[i];
                }
            }
            return null;
        }

        public MapVariantMapEntry FindMap(string idOrName)
        {
            for (int i = 0; i < MapVariants.Count; i++)
            {
                MapVariantMapEntry entry = MapVariants[i];
                if (entry.Id == idOrName || entry.Name == idOrName)
                {
                    return entry;
                }
            }
            return null;
        }

        public bool HasAnomaly(string mapId, string code)
        {
            for (int i = 0; i < Anomalies.Count; i++)
            {
                if (Anomalies[i].Map == mapId && Anomalies[i].Code == code)
                {
                    return true;
                }
            }
            return false;
        }
    }

    public static class MapVariantsLoader
    {
        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            IncludeFields = true
        };

        public static MapVariantsManifest LoadFromDirectory(string mapsDirectory)
        {
            if (string.IsNullOrWhiteSpace(mapsDirectory))
            {
                throw new ArgumentException("Не указана папка карт", nameof(mapsDirectory));
            }
            return Load(Path.Combine(mapsDirectory, "map-variants.json"));
        }

        public static MapVariantsManifest Load(string variantsPath)
        {
            string json;
            try
            {
                json = File.ReadAllText(variantsPath);
            }
            catch (IOException error)
            {
                throw new MapFormatException("не удалось прочитать map-variants.json: " + error.Message, variantsPath);
            }
            MapVariantsManifest manifest;
            try
            {
                manifest = JsonSerializer.Deserialize<MapVariantsManifest>(json, JsonOptions);
            }
            catch (JsonException error)
            {
                throw new MapFormatException("битый JSON map-variants.json: " + error.Message, variantsPath);
            }
            Validate(manifest, variantsPath);
            return manifest;
        }

        private static void Validate(MapVariantsManifest manifest, string path)
        {
            if (manifest == null)
            {
                throw new MapFormatException("map-variants.json пуст", path);
            }
            if (manifest.FormatVersion != 1)
            {
                throw new MapFormatException("неподдерживаемая версия map-variants.json: " + manifest.FormatVersion, path);
            }
            if (manifest.GameVersion != "6.1.4")
            {
                throw new MapFormatException("map-variants.json для другой версии игры: " + manifest.GameVersion, path);
            }
            if (manifest.Modes == null || manifest.Modes.Count == 0)
            {
                throw new MapFormatException("map-variants.json не содержит режимов", path);
            }
            for (int i = 0; i < manifest.Modes.Count; i++)
            {
                MapVariantMode mode = manifest.Modes[i];
                if (mode == null || string.IsNullOrWhiteSpace(mode.Name))
                {
                    throw new MapFormatException("неполная запись режима #" + i + " в map-variants.json", path);
                }
            }
            if (manifest.MapVariants == null || manifest.Anomalies == null
                || manifest.UnusedModes == null || manifest.MissingScenes == null)
            {
                throw new MapFormatException("в map-variants.json не хватает обязательных массивов", path);
            }
            for (int i = 0; i < manifest.MapVariants.Count; i++)
            {
                MapVariantMapEntry entry = manifest.MapVariants[i];
                if (entry == null || string.IsNullOrWhiteSpace(entry.Id) || string.IsNullOrWhiteSpace(entry.Name))
                {
                    throw new MapFormatException("неполная запись карты #" + i + " в map-variants.json", path);
                }
            }
            for (int i = 0; i < manifest.Anomalies.Count; i++)
            {
                MapVariantAnomaly anomaly = manifest.Anomalies[i];
                if (anomaly == null || string.IsNullOrWhiteSpace(anomaly.Map)
                    || string.IsNullOrWhiteSpace(anomaly.Code))
                {
                    throw new MapFormatException("неполная аномалия #" + i + " в map-variants.json", path);
                }
            }
        }
    }
}
