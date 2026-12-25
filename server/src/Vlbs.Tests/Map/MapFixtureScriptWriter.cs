using System.IO;
using System.Text;
using System.Text.Json;
using Vlbs.Server.Map;

namespace Vlbs.Tests
{
    internal static class MapFixtureScriptWriter
    {
        public static byte[] WriteComponents(MapFixtureBuilder builder, MapFixtureStringPool pool)
        {
            return MapFixtureBinary.WriteSection(writer =>
            {
                writer.Write((uint)builder.Components.Count);
                for (int i = 0; i < builder.Components.Count; i++)
                {
                    MapComponent item = builder.Components[i];
                    writer.Write((uint)item.Id);
                    writer.Write((uint)item.GameObjectId);
                    pool.Write(writer, item.ClassName);
                    pool.Write(writer, item.ScriptGuid);
                    writer.Write(item.FileId);
                    writer.Write((uint)item.Flags);
                    byte[] blob = MapFixtureBinary.WriteFieldBlob(item.Fields, pool);
                    writer.Write((uint)blob.Length);
                    writer.Write(blob);
                }
            });
        }

        public static byte[] WriteModeObjects(MapFixtureBuilder builder, MapFixtureStringPool pool)
        {
            return MapFixtureBinary.WriteSection(writer =>
            {
                writer.Write((uint)builder.ModeObjects.Count);
                for (int i = 0; i < builder.ModeObjects.Count; i++)
                {
                    MapModeObject item = builder.ModeObjects[i];
                    writer.Write((uint)item.Id);
                    writer.Write((uint)item.ScriptId);
                    writer.Write((uint)item.GameObjectId);
                    writer.Write((uint)item.Kind);
                    writer.Write(item.RequiredModeMask);
                    writer.Write((uint)item.Flags);
                    writer.Write((uint)item.ChildGameObjectIds.Length);
                    for (int c = 0; c < item.ChildGameObjectIds.Length; c++)
                    {
                        writer.Write((uint)item.ChildGameObjectIds[c]);
                    }
                    writer.Write((uint)item.References.Length);
                    for (int r = 0; r < item.References.Length; r++)
                    {
                        pool.Write(writer, item.References[r].FieldName);
                        WriteRef(writer, item.References[r].Reference, pool);
                    }
                }
            });
        }

        public static byte[] WriteSpawns(MapFixtureBuilder builder)
        {
            return MapFixtureBinary.WriteSection(writer =>
            {
                writer.Write((uint)builder.SpawnManagers.Count);
                for (int i = 0; i < builder.SpawnManagers.Count; i++)
                {
                    MapSpawnManager item = builder.SpawnManagers[i];
                    writer.Write((uint)item.ScriptId);
                    writer.Write((uint)item.GameObjectId);
                    writer.Write((uint)item.BluePointId);
                    writer.Write((uint)item.RedPointId);
                    writer.Write((uint)item.StaticPointId);
                    writer.Write((uint)item.RandomPointIds.Length);
                    for (int r = 0; r < item.RandomPointIds.Length; r++)
                    {
                        writer.Write((uint)item.RandomPointIds[r]);
                    }
                }
                writer.Write((uint)builder.SpawnPoints.Count);
                for (int i = 0; i < builder.SpawnPoints.Count; i++)
                {
                    MapSpawnPoint item = builder.SpawnPoints[i];
                    writer.Write((uint)item.Id);
                    writer.Write((uint)item.ScriptId);
                    writer.Write((uint)item.GameObjectId);
                    writer.Write((uint)item.Role);
                    writer.Write((uint)item.RandomIndex);
                    writer.Write((uint)item.Flags);
                    MapFixtureBinary.WriteVector(writer, item.WorldPosition);
                    MapFixtureBinary.WriteQuaternion(writer, item.WorldRotation);
                    MapFixtureBinary.WriteVector(writer, item.EulerAngles);
                    MapFixtureBinary.WriteVector(writer, item.LocalScale);
                }
            });
        }

        public static byte[] WriteEvents(MapFixtureBuilder builder, MapFixtureStringPool pool)
        {
            return MapFixtureBinary.WriteSection(writer =>
            {
                writer.Write((uint)builder.EventCalls.Count);
                for (int i = 0; i < builder.EventCalls.Count; i++)
                {
                    MapEventCall item = builder.EventCalls[i];
                    writer.Write((uint)item.OwnerScriptId);
                    pool.Write(writer, item.FieldName);
                    writer.Write(item.EventArrayIndex);
                    writer.Write(item.CallIndex);
                    MapFixtureBinary.WriteCall(writer, item.Call, pool);
                }
            });
        }

        public static byte[] WriteMeta(MapFixtureBuilder builder)
        {
            string json = JsonSerializer.Serialize(new
            {
                sceneName = builder.SceneName,
                scenePath = builder.ScenePath,
                modes = builder.Modes,
                buildSettingsEnabled = builder.BuildSettingsEnabled,
                modeControllers = builder.ModeControllers,
                warnings = builder.Warnings,
                missingRefs = builder.MissingRefs
            });
            return Encoding.UTF8.GetBytes(json);
        }

        private static void WriteRef(BinaryWriter writer, MapRef reference, MapFixtureStringPool pool)
        {
            writer.Write(reference.Kind);
            writer.Write(reference.Id);
            writer.Write(reference.FileId);
            pool.Write(writer, reference.TypeName);
            pool.Write(writer, reference.Guid);
        }
    }
}
