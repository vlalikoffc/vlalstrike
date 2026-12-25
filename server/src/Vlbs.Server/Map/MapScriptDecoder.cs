using System;
using System.Collections.Generic;

namespace Vlbs.Server.Map
{
    internal static class MapScriptDecoder
    {
        public static void Decode(
            MapDocument document,
            byte[] payload,
            string[] strings,
            Dictionary<string, MapSection> sections,
            string path)
        {
            document.Components = ReadComponents(payload, sections["SCRP"], strings, path);
            document.ModeObjects = ReadModeObjects(payload, sections["MODE"], strings, path);
            document.EventCalls = ReadEventCalls(payload, sections["EVNT"], strings, path);
        }

        private static MapComponent[] ReadComponents(
            byte[] payload, MapSection section, string[] strings, string path)
        {
            MapBinaryReader reader = MapSectionDecoder.Open(payload, section, path);
            int count = MapSectionDecoder.ReadCount(reader, MapLimits.MaxComponents, "MonoBehaviour");
            MapSectionDecoder.RequireMinimumBytes(reader, count, 28, "MonoBehaviour");
            MapComponent[] result = new MapComponent[count];
            for (int i = 0; i < count; i++)
            {
                MapComponent item = new MapComponent();
                item.Id = (int)reader.ReadUInt32();
                item.GameObjectId = (int)reader.ReadUInt32();
                item.ClassName = MapFieldReader.ReadString(reader, strings);
                item.ScriptGuid = MapFieldReader.ReadString(reader, strings);
                item.FileId = reader.ReadUInt32();
                item.Flags = (MapComponentFlags)reader.ReadUInt32();
                uint blobLength = reader.ReadUInt32();
                if (blobLength > MapLimits.MaxFieldBlobBytes)
                {
                    throw reader.Error("fieldBlob компонента " + item.ClassName
                        + " слишком большой: " + blobLength + " байт");
                }
                byte[] blob = reader.ReadBytes((int)blobLength);
                item.Fields = MapFieldReader.ReadFields(
                    blob, path + ":SCRP#" + item.Id + "(" + item.ClassName + ")", strings);
                result[i] = item;
            }
            reader.RequireFinished("SCRP");
            return result;
        }

        private static MapModeObject[] ReadModeObjects(
            byte[] payload, MapSection section, string[] strings, string path)
        {
            MapBinaryReader reader = MapSectionDecoder.Open(payload, section, path);
            int count = MapSectionDecoder.ReadCount(reader, MapLimits.MaxModeObjects, "Mode Object");
            MapSectionDecoder.RequireMinimumBytes(reader, count, 32, "Mode Object");
            MapModeObject[] result = new MapModeObject[count];
            for (int i = 0; i < count; i++)
            {
                MapModeObject item = new MapModeObject();
                item.Id = (int)reader.ReadUInt32();
                item.ScriptId = (int)reader.ReadUInt32();
                item.GameObjectId = (int)reader.ReadUInt32();
                item.Kind = (int)reader.ReadUInt32();
                item.RequiredModeMask = reader.ReadUInt32();
                item.Flags = (MapModeObjectFlags)reader.ReadUInt32();
                item.ChildGameObjectIds = MapSectionDecoder.ReadIdArray(
                    reader, MapLimits.MaxModeChildObjects, "дочерних GO");
                item.References = ReadNamedRefs(reader, strings);
                result[i] = item;
            }
            reader.RequireFinished("MODE");
            return result;
        }

        private static MapEventCall[] ReadEventCalls(
            byte[] payload, MapSection section, string[] strings, string path)
        {
            MapBinaryReader reader = MapSectionDecoder.Open(payload, section, path);
            int count = MapSectionDecoder.ReadCount(reader, MapLimits.MaxEventCalls, "вызовов UnityEvent");
            MapSectionDecoder.RequireMinimumBytes(reader, count, 20, "вызовов UnityEvent");
            MapEventCall[] result = new MapEventCall[count];
            for (int i = 0; i < count; i++)
            {
                MapEventCall item = new MapEventCall();
                item.OwnerScriptId = (int)reader.ReadUInt32();
                item.FieldName = MapFieldReader.ReadString(reader, strings);
                item.EventArrayIndex = reader.ReadUInt32();
                item.CallIndex = reader.ReadUInt32();
                item.Call = MapFieldReader.ReadCall(reader, strings);
                result[i] = item;
            }
            reader.RequireFinished("EVNT");
            return result;
        }

        private static MapNamedRef[] ReadNamedRefs(MapBinaryReader reader, string[] strings)
        {
            int count = MapSectionDecoder.ReadCount(reader, MapLimits.MaxModeReferences, "ссылок Mode Object");
            MapSectionDecoder.RequireMinimumBytes(reader, count, 25, "ссылок Mode Object");
            MapNamedRef[] result = new MapNamedRef[count];
            for (int i = 0; i < count; i++)
            {
                MapNamedRef item = new MapNamedRef();
                item.FieldName = MapFieldReader.ReadString(reader, strings);
                item.Reference = MapFieldReader.ReadRef(reader, strings);
                result[i] = item;
            }
            return result;
        }
    }
}
