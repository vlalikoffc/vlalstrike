using System;
using System.Collections.Generic;
using System.Text;

public sealed class MapStringPool
{
    private readonly Dictionary<string, int> _index = new Dictionary<string, int>(StringComparer.Ordinal);
    private readonly List<string> _strings = new List<string>();

    public MapStringPool()
    {
        _index[string.Empty] = 0;
    }

    public int Count => _strings.Count;

    public int Intern(string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return 0;
        }
        int id;
        if (_index.TryGetValue(value, out id))
        {
            return id;
        }
        id = _strings.Count + 1;
        _strings.Add(value);
        _index[value] = id;
        return id;
    }

    public void Write(MapBuf buf)
    {
        buf.WriteU32((uint)_strings.Count);
        for (int i = 0; i < _strings.Count; i++)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(_strings[i]);
            buf.WriteU32((uint)bytes.Length);
            buf.WriteBytes(bytes);
        }
    }
}
