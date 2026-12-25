using System.Collections.Generic;

public sealed class MapSceneSummary
{
    public string Id;
    public string Name;
    public string ScenePath;
    public string FileName;
    public long SizeBytes;
    public string FileSha256;
    public string SceneSha256;
    public string PayloadSha256;
    public int[] Modes = new int[0];
    public MapCountsData Counts;
    public List<string> ModeControllers = new List<string>();
    public List<MapModeObjectData> ModeObjects = new List<MapModeObjectData>();
    public List<MapAnomalyData> Anomalies = new List<MapAnomalyData>();
    public List<string> Flags = new List<string>();
    public List<string> Warnings = new List<string>();
    public List<string> MissingRefs = new List<string>();
    public List<MapSpawnManagerData> SpawnManagers = new List<MapSpawnManagerData>();
    public List<MapSpawnPointData> SpawnPoints = new List<MapSpawnPointData>();
}
