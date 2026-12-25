using System;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class MapExporterMenu
{
    [MenuItem("Tools/Map Exporter/Export All Maps")]
    public static void ExportMenu()
    {
        try
        {
            string projectRoot = Directory.GetParent(Application.dataPath).FullName;
            string outDir = Path.GetFullPath(Path.Combine(projectRoot, "../server/maps"));
            MapExporterRunner.Export(projectRoot, outDir);
        }
        catch (Exception error)
        {
            Debug.LogError("[MAP-EXP] ошибка экспорта: " + error);
        }
    }

    public static void ExportBatch()
    {
        int exitCode = MapExporterRunner.RunFromCommandLine();
        EditorApplication.Exit(exitCode);
    }
}
