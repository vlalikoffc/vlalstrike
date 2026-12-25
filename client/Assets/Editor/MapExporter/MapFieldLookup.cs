using System.Collections.Generic;

public static class MapFieldLookup
{
    public static MapFieldData Find(List<MapFieldData> fields, string name)
    {
        if (fields == null)
        {
            return null;
        }
        for (int i = 0; i < fields.Count; i++)
        {
            if (fields[i].Name == name)
            {
                return fields[i];
            }
        }
        return null;
    }

    public static bool TryInt(List<MapFieldData> fields, string name, out int value)
    {
        value = 0;
        MapFieldData field = Find(fields, name);
        if (field == null || field.Value == null || field.Value.Type != 1)
        {
            return false;
        }
        long raw = field.Value.Int64;
        if (raw < int.MinValue || raw > int.MaxValue)
        {
            return false;
        }
        value = (int)raw;
        return true;
    }
}
