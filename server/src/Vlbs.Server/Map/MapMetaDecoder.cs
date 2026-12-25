using System;
using System.Text;
using System.Text.Json;

namespace Vlbs.Server.Map
{
    internal static class MapMetaDecoder
    {
        private static readonly UTF8Encoding StrictUtf8 = new UTF8Encoding(false, true);

        public static MapMeta Decode(byte[] payload, MapSection section, string path)
        {
            string json;
            try
            {
                json = StrictUtf8.GetString(payload, section.Offset, section.Length);
            }
            catch (ArgumentException)
            {
                throw new MapFormatException("META не является корректным UTF-8", path, section.Offset);
            }
            JsonDocument parsed;
            try
            {
                parsed = JsonDocument.Parse(json);
            }
            catch (JsonException error)
            {
                throw new MapFormatException("битый JSON в META: " + error.Message, path, section.Offset);
            }
            using (parsed)
            {
                JsonElement root = parsed.RootElement;
                if (root.ValueKind != JsonValueKind.Object)
                {
                    throw new MapFormatException("META должен быть JSON-объектом", path, section.Offset);
                }
                MapMeta meta = new MapMeta();
                meta.SceneName = RequiredString(root, "sceneName", path, section.Offset);
                meta.ScenePath = OptionalString(root, "scenePath", path, section.Offset);
                meta.Modes = ReadIntArray(root, "modes", path, section.Offset);
                meta.BuildSettingsEnabled = OptionalBool(root, "buildSettingsEnabled", path, section.Offset);
                meta.ModeControllers = ReadStringArray(root, "modeControllers", path, section.Offset);
                meta.Warnings = ReadStringArray(root, "warnings", path, section.Offset);
                meta.MissingRefs = ReadStringArray(root, "missingRefs", path, section.Offset);
                return meta;
            }
        }

        private static string RequiredString(JsonElement root, string name, string path, long offset)
        {
            JsonElement value;
            if (!root.TryGetProperty(name, out value) || value.ValueKind != JsonValueKind.String
                || string.IsNullOrWhiteSpace(value.GetString()))
            {
                throw new MapFormatException("META: нет строкового поля " + name, path, offset);
            }
            return value.GetString();
        }

        private static string OptionalString(JsonElement root, string name, string path, long offset)
        {
            JsonElement value;
            if (!root.TryGetProperty(name, out value) || value.ValueKind == JsonValueKind.Null)
            {
                return string.Empty;
            }
            if (value.ValueKind != JsonValueKind.String)
            {
                throw new MapFormatException("META: поле " + name + " должно быть строкой", path, offset);
            }
            return value.GetString();
        }

        private static bool OptionalBool(JsonElement root, string name, string path, long offset)
        {
            JsonElement value;
            if (!root.TryGetProperty(name, out value) || value.ValueKind == JsonValueKind.Null)
            {
                return false;
            }
            if (value.ValueKind == JsonValueKind.True)
            {
                return true;
            }
            if (value.ValueKind == JsonValueKind.False)
            {
                return false;
            }
            throw new MapFormatException("META: поле " + name + " должно быть логическим", path, offset);
        }

        private static int[] ReadIntArray(JsonElement root, string name, string path, long offset)
        {
            JsonElement value;
            if (!root.TryGetProperty(name, out value) || value.ValueKind == JsonValueKind.Null)
            {
                return Array.Empty<int>();
            }
            if (value.ValueKind != JsonValueKind.Array)
            {
                throw new MapFormatException("META: поле " + name + " должно быть массивом", path, offset);
            }
            int[] result = new int[value.GetArrayLength()];
            int index = 0;
            foreach (JsonElement item in value.EnumerateArray())
            {
                int number;
                if (item.ValueKind != JsonValueKind.Number || !item.TryGetInt32(out number))
                {
                    throw new MapFormatException("META: в " + name + " не целое число", path, offset);
                }
                result[index++] = number;
            }
            return result;
        }

        private static string[] ReadStringArray(JsonElement root, string name, string path, long offset)
        {
            JsonElement value;
            if (!root.TryGetProperty(name, out value) || value.ValueKind == JsonValueKind.Null)
            {
                return Array.Empty<string>();
            }
            if (value.ValueKind != JsonValueKind.Array)
            {
                throw new MapFormatException("META: поле " + name + " должно быть массивом", path, offset);
            }
            string[] result = new string[value.GetArrayLength()];
            int index = 0;
            foreach (JsonElement item in value.EnumerateArray())
            {
                if (item.ValueKind != JsonValueKind.String)
                {
                    throw new MapFormatException("META: в " + name + " не строка", path, offset);
                }
                result[index++] = item.GetString();
            }
            return result;
        }
    }
}
