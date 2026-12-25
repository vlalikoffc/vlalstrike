using System;
using System.Collections.Generic;

namespace Vlbs.Server.Map
{
    internal static class MapSpawnDecoder
    {
        public static void Decode(
            MapDocument document,
            byte[] payload,
            string[] strings,
            Dictionary<string, MapSection> sections,
            string path)
        {
            MapBinaryReader reader = MapSectionDecoder.Open(payload, sections["SPWN"], path);
            int managerCount = MapSectionDecoder.ReadCount(reader, MapLimits.MaxSpawnManagers, "SpawnManager");
            MapSectionDecoder.RequireMinimumBytes(reader, managerCount, 24, "SpawnManager");
            MapSpawnManager[] managers = new MapSpawnManager[managerCount];
            for (int i = 0; i < managerCount; i++)
            {
                MapSpawnManager manager = new MapSpawnManager();
                manager.ScriptId = (int)reader.ReadUInt32();
                manager.GameObjectId = (int)reader.ReadUInt32();
                manager.BluePointId = (int)reader.ReadUInt32();
                manager.RedPointId = (int)reader.ReadUInt32();
                manager.StaticPointId = (int)reader.ReadUInt32();
                manager.RandomPointIds = MapSectionDecoder.ReadIdArray(
                    reader, MapLimits.MaxSpawnPoints, "случайных точек");
                managers[i] = manager;
            }
            int pointCount = MapSectionDecoder.ReadCount(reader, MapLimits.MaxSpawnPoints, "точек спавна");
            MapSectionDecoder.RequireMinimumBytes(reader, pointCount, 76, "точек спавна");
            MapSpawnPoint[] points = new MapSpawnPoint[pointCount];
            for (int i = 0; i < pointCount; i++)
            {
                MapSpawnPoint point = new MapSpawnPoint();
                point.Id = (int)reader.ReadUInt32();
                point.ScriptId = (int)reader.ReadUInt32();
                point.GameObjectId = (int)reader.ReadUInt32();
                point.Role = (int)reader.ReadUInt32();
                point.RandomIndex = (int)reader.ReadUInt32();
                point.Flags = (MapSpawnPointFlags)reader.ReadUInt32();
                point.WorldPosition = MapSectionDecoder.ReadVector3(reader);
                point.WorldRotation = MapSectionDecoder.ReadQuaternion(reader);
                point.EulerAngles = MapSectionDecoder.ReadVector3(reader);
                point.LocalScale = MapSectionDecoder.ReadVector3(reader);
                points[i] = point;
            }
            reader.RequireFinished("SPWN");
            document.SpawnManagers = managers;
            document.SpawnPoints = points;
        }
    }
}
