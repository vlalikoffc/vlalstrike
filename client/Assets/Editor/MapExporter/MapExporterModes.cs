using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

public sealed class MapModeDefinition
{
    public int Id;
    public string Name;
    public List<string> Scenes = new List<string>();
}

public static class MapExporterModes
{
    public static List<MapModeDefinition> Load()
    {
        TextAsset asset = AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/Resources/others/SceneManager.txt");
        if (asset == null)
        {
            asset = Resources.Load<TextAsset>("Others/SceneManager");
        }
        if (asset == null)
        {
            throw new InvalidOperationException("Не найден SceneManager.txt");
        }
        EnsureGameSettings();
        string json;
        try
        {
            json = Class243.Method04914(asset.text);
        }
        catch (Exception)
        {
            throw new InvalidOperationException("Не удалось расшифровать SceneManager.txt (ключ не выводится в лог)");
        }
        return ParseCatalog(json);
    }

    private static void EnsureGameSettings()
    {
        FieldInfo field = typeof(GameSettings).GetField("Instance",
            BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public);
        if (field == null)
        {
            throw new InvalidOperationException("В GameSettings нет статического поля Instance");
        }
        if (field.GetValue(null) != null)
        {
            return;
        }
        GameSettings asset = AssetDatabase.LoadAssetAtPath<GameSettings>("Assets/Resources/others/GameSettings.asset");
        if (asset == null)
        {
            throw new InvalidOperationException("Не найден GameSettings.asset для расшифровки SceneManager");
        }
        field.SetValue(null, asset);
    }

    private static List<MapModeDefinition> ParseCatalog(string json)
    {
        List<object> root = MapMiniJson.Parse(json) as List<object>;
        if (root == null)
        {
            throw new FormatException("SceneManager: ожидался JSON-массив");
        }
        List<MapModeDefinition> modes = new List<MapModeDefinition>();
        for (int i = 0; i < root.Count; i++)
        {
            Dictionary<string, object> entry = root[i] as Dictionary<string, object>;
            if (entry == null)
            {
                throw new FormatException("SceneManager: элемент #" + i + " не объект");
            }
            MapModeDefinition mode = new MapModeDefinition();
            mode.Id = ParseGameMode(entry);
            mode.Name = ModeName(mode.Id);
            mode.Scenes = ReadScenes(entry, mode.Name);
            modes.Add(mode);
        }
        modes.Sort((a, b) => a.Id.CompareTo(b.Id));
        return modes;
    }

    private static int ParseGameMode(Dictionary<string, object> entry)
    {
        object raw;
        if (!entry.TryGetValue("GameMode", out raw) || raw == null)
        {
            throw new FormatException("SceneManager: у режима нет GameMode");
        }
        if (raw is string)
        {
            int id;
            if (TryModeId((string)raw, out id))
            {
                return id;
            }
            throw new FormatException("SceneManager: неизвестный GameMode '" + raw + "'");
        }
        if (raw is long)
        {
            return (int)(long)raw;
        }
        throw new FormatException("SceneManager: GameMode не строка и не число");
    }

    private static List<string> ReadScenes(Dictionary<string, object> entry, string modeName)
    {
        object raw;
        if (!entry.TryGetValue("Scenes", out raw) || raw == null)
        {
            return new List<string>();
        }
        List<object> items = raw as List<object>;
        if (items == null)
        {
            throw new FormatException("SceneManager: у режима " + modeName + " Scenes не массив");
        }
        List<string> scenes = new List<string>();
        for (int i = 0; i < items.Count; i++)
        {
            string scene = items[i] as string;
            if (scene == null)
            {
                throw new FormatException("SceneManager: у режима " + modeName + " имя сцены не строка");
            }
            scenes.Add(scene);
        }
        return scenes;
    }

    private static bool TryModeId(string name, out int id)
    {
        switch (name)
        {
            case "TeamDeathmatch": id = 0; return true;
            case "Classic": id = 1; return true;
            case "KnifeMode": id = 2; return true;
            case "AWPMode": id = 3; return true;
            case "GunGame": id = 4; return true;
            case "DeathRun": id = 5; return true;
            case "Hunter": id = 6; return true;
            case "ZombieSurvival": id = 7; return true;
            case "RandomMode": id = 8; return true;
            case "Deathmatch": id = 9; return true;
            case "BunnyHop": id = 10; return true;
            case "HungerGames": id = 11; return true;
            case "Only": id = 12; return true;
            case "Juggernaut": id = 14; return true;
            case "Surf": id = 15; return true;
            case "Bomb": id = 16; return true;
            case "BuildBattle": id = 17; return true;
            case "MiniGames": id = 18; return true;
            case "Bomb2": id = 19; return true;
            case "Meeting": id = 20; return true;
            case "Murder": id = 21; return true;
            case "Escort": id = 22; return true;
            default: id = -1; return false;
        }
    }

    public static string ModeName(int id)
    {
        switch (id)
        {
            case 0: return "TeamDeathmatch";
            case 1: return "Classic";
            case 2: return "KnifeMode";
            case 3: return "AWPMode";
            case 4: return "GunGame";
            case 5: return "DeathRun";
            case 6: return "Hunter";
            case 7: return "ZombieSurvival";
            case 8: return "RandomMode";
            case 9: return "Deathmatch";
            case 10: return "BunnyHop";
            case 11: return "HungerGames";
            case 12: return "Only";
            case 14: return "Juggernaut";
            case 15: return "Surf";
            case 16: return "Bomb";
            case 17: return "BuildBattle";
            case 18: return "MiniGames";
            case 19: return "Bomb2";
            case 20: return "Meeting";
            case 22: return "Escort";
            case 21: return "Murder";
            default: return "Mode" + id;
        }
    }

    public static int[] ResolveModes(List<MapModeDefinition> catalog, string sceneName)
    {
        List<string> available = new List<string>();
        available.Add(sceneName);
        List<int> modes = new List<int>();
        for (int i = 0; i < catalog.Count; i++)
        {
            MapModeDefinition mode = catalog[i];
            for (int s = 0; s < mode.Scenes.Count; s++)
            {
                if (ResolveSceneName(mode.Scenes[s], available) != null)
                {
                    modes.Add(mode.Id);
                    break;
                }
            }
        }
        modes.Sort();
        return modes.ToArray();
    }

    public static string ResolveSceneName(string rawName, List<string> availableNames)
    {
        if (string.IsNullOrEmpty(rawName))
        {
            return null;
        }
        string match = MatchByName(availableNames, rawName, false);
        if (match != null)
        {
            return match;
        }
        match = MatchByName(availableNames, rawName.Trim(), false);
        if (match != null)
        {
            return match;
        }
        match = MatchByName(availableNames, rawName.Trim(), true);
        if (match != null)
        {
            return match;
        }
        string tail = rawName.Trim();
        int slash = tail.LastIndexOf('/');
        if (slash >= 0 && slash < tail.Length - 1)
        {
            tail = tail.Substring(slash + 1).Trim();
            match = MatchByName(availableNames, tail, false);
            if (match == null)
            {
                match = MatchByName(availableNames, tail, true);
            }
        }
        return match;
    }

    private static string MatchByName(List<string> availableNames, string candidate, bool ignoreCase)
    {
        for (int i = 0; i < availableNames.Count; i++)
        {
            if (string.Equals(availableNames[i], candidate,
                ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal))
            {
                return availableNames[i];
            }
        }
        return null;
    }
}
