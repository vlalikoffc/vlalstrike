using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class MapExporterRunner
{
    public const int ExpectedSceneCount = 70;
    private const string MapsFolder = "Assets/Levels/Maps";

    private sealed class ExportContext
    {
        public string ProjectRoot;
        public string OutDir;
        public List<MapModeDefinition> Catalog;
        public HashSet<string> BuildSettings;
        public HashSet<string> UsedIds = new HashSet<string>(StringComparer.Ordinal);
    }

    public static int RunFromCommandLine()
    {
        try
        {
            string projectRoot = Directory.GetParent(Application.dataPath).FullName;
            string outArg = ReadArgument("-bsmapOut", "../server/maps");
            string outDir = Path.IsPathRooted(outArg)
                ? outArg
                : Path.GetFullPath(Path.Combine(projectRoot, outArg));
            Export(projectRoot, outDir);
            return 0;
        }
        catch (Exception error)
        {
            Debug.LogError("[MAP-EXP] ошибка экспорта: " + error);
            return 1;
        }
    }

    public static void Export(string projectRoot, string outDir)
    {
        Directory.CreateDirectory(outDir);
        RemoveOldBsmap(outDir);
        List<string> scenePaths = FindScenePaths();
        if (scenePaths.Count != ExpectedSceneCount)
        {
            throw new InvalidOperationException("Ожидалось " + ExpectedSceneCount + " сцен в " + MapsFolder
                + ", найдено " + scenePaths.Count);
        }
        ExportContext ctx = new ExportContext();
        ctx.ProjectRoot = projectRoot;
        ctx.OutDir = outDir;
        ctx.Catalog = MapExporterModes.Load();
        ctx.BuildSettings = ReadBuildSettings();
        List<MapSceneSummary> summaries = new List<MapSceneSummary>();
        for (int i = 0; i < scenePaths.Count; i++)
        {
            MapSceneSummary summary = ExportScene(scenePaths[i], ctx);
            summaries.Add(summary);
            Debug.Log("[MAP-EXP] " + (i + 1) + "/" + scenePaths.Count + " " + summary.Id
                + " (" + summary.SizeBytes + " bytes, flags=" + summary.Flags.Count + ")");
        }
        string manifest = MapExporterJson.BuildManifest(summaries);
        string variants = MapExporterVariantsJson.Build(summaries, ctx.Catalog);
        WriteText(Path.Combine(outDir, "manifest.json"), manifest);
        WriteText(Path.Combine(outDir, "map-variants.json"), variants);
        MapCountsData totals = MapExporterJson.SumCounts(summaries);
        bool totalsOk = MapExporterChecks.LogReferenceTotals(totals, summaries.Count);
        Debug.Log("[MAP-EXP] экспорт завершён: карт " + summaries.Count + ", файлы в " + outDir);
        if (!totalsOk)
        {
            throw new InvalidOperationException("Итоги не совпали с эталоном разведки net-A — подробности в логе");
        }
    }

    private static MapSceneSummary ExportScene(string scenePath, ExportContext ctx)
    {
        Scene scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
        if (!scene.IsValid() || !scene.isLoaded)
        {
            throw new InvalidOperationException("Не удалось открыть сцену " + scenePath);
        }
        string id = MakeId(scene.name);
        if (!ctx.UsedIds.Add(id))
        {
            throw new InvalidOperationException("Дублирующийся id карты: " + id + " (" + scenePath + ")");
        }
        int[] modes = MapExporterModes.ResolveModes(ctx.Catalog, scene.name);
        bool buildSettingsEnabled = ctx.BuildSettings.Contains(scenePath);
        MapSceneBuild build = MapExporterScene.Build(scene, scenePath, modes, buildSettingsEnabled);
        List<MapAnomalyData> anomalies = MapExporterChecks.Aggregate(build.Anomalies);
        List<string> flags = MapExporterChecks.BuildFlags(anomalies);
        List<string> warnings = MapExporterChecks.BuildWarnings(anomalies);
        List<string> missingRefs = DistinctSorted(build.MissingRefs);
        string metaJson = MapExporterJson.BuildMeta(build, warnings, missingRefs);
        MapEncodedFile file = MapBinaryEncoder.Encode(build, ctx.ProjectRoot, metaJson);
        string fileName = id + ".bsmap";
        File.WriteAllBytes(Path.Combine(ctx.OutDir, fileName), file.Bytes);
        return BuildSummary(scene, scenePath, id, fileName, build, file, modes, anomalies, flags, warnings, missingRefs);
    }

    private static MapSceneSummary BuildSummary(Scene scene, string scenePath, string id, string fileName,
        MapSceneBuild build, MapEncodedFile file, int[] modes, List<MapAnomalyData> anomalies,
        List<string> flags, List<string> warnings, List<string> missingRefs)
    {
        MapSceneSummary summary = new MapSceneSummary();
        summary.Id = id;
        summary.Name = scene.name;
        summary.ScenePath = scenePath;
        summary.FileName = fileName;
        summary.SizeBytes = file.Bytes.LongLength;
        summary.FileSha256 = file.FileSha256;
        summary.SceneSha256 = file.SceneSha256;
        summary.PayloadSha256 = file.PayloadSha256;
        summary.Modes = modes;
        summary.Counts = build.Counts;
        summary.ModeControllers = build.ModeControllers;
        summary.ModeObjects = build.ModeObjects;
        summary.Anomalies = anomalies;
        summary.Flags = flags;
        summary.Warnings = warnings;
        summary.MissingRefs = missingRefs;
        summary.SpawnManagers = build.SpawnManagers;
        summary.SpawnPoints = build.SpawnPoints;
        return summary;
    }

    private static List<string> FindScenePaths()
    {
        string[] guids = AssetDatabase.FindAssets("t:Scene", new[] { MapsFolder });
        HashSet<string> unique = new HashSet<string>(StringComparer.Ordinal);
        for (int i = 0; i < guids.Length; i++)
        {
            string path = AssetDatabase.GUIDToAssetPath(guids[i]);
            if (path.StartsWith(MapsFolder + "/", StringComparison.Ordinal)
                && path.EndsWith(".unity", StringComparison.OrdinalIgnoreCase))
            {
                unique.Add(path);
            }
        }
        List<string> paths = new List<string>(unique);
        paths.Sort(StringComparer.Ordinal);
        return paths;
    }

    private static HashSet<string> ReadBuildSettings()
    {
        HashSet<string> enabled = new HashSet<string>(StringComparer.Ordinal);
        EditorBuildSettingsScene[] scenes = EditorBuildSettings.scenes;
        for (int i = 0; i < scenes.Length; i++)
        {
            if (scenes[i].enabled && !string.IsNullOrEmpty(scenes[i].path))
            {
                enabled.Add(scenes[i].path);
            }
        }
        return enabled;
    }

    private static void RemoveOldBsmap(string outDir)
    {
        string[] old = Directory.GetFiles(outDir, "*.bsmap");
        for (int i = 0; i < old.Length; i++)
        {
            File.Delete(old[i]);
        }
    }

    private static List<string> DistinctSorted(List<string> values)
    {
        List<string> result = new List<string>();
        if (values == null)
        {
            return result;
        }
        HashSet<string> seen = new HashSet<string>(StringComparer.Ordinal);
        for (int i = 0; i < values.Count; i++)
        {
            if (!string.IsNullOrEmpty(values[i]) && seen.Add(values[i]))
            {
                result.Add(values[i]);
            }
        }
        result.Sort(StringComparer.Ordinal);
        return result;
    }

    private static string MakeId(string sceneName)
    {
        string id = sceneName.Trim().ToLowerInvariant().Replace(' ', '-');
        if (id.Length == 0 || id.IndexOf('/') >= 0 || id.IndexOf('\\') >= 0)
        {
            throw new InvalidOperationException("Некорректное имя сцены для id: '" + sceneName + "'");
        }
        return id;
    }

    private static void WriteText(string path, string text)
    {
        File.WriteAllText(path, text, new UTF8Encoding(false));
    }

    private static string ReadArgument(string name, string fallback)
    {
        string[] args = Environment.GetCommandLineArgs();
        for (int i = 0; i < args.Length - 1; i++)
        {
            if (args[i] == name)
            {
                return args[i + 1];
            }
        }
        return fallback;
    }
}
