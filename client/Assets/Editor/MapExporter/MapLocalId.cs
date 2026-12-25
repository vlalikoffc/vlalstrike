using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

public sealed class MapLocalId
{
    private readonly Dictionary<int, uint> _cache = new Dictionary<int, uint>();

    public uint Get(UnityEngine.Object obj)
    {
        if (obj == null)
        {
            return 0;
        }
        int instanceId = obj.GetInstanceID();
        uint cached;
        if (_cache.TryGetValue(instanceId, out cached))
        {
            return cached;
        }
        ulong value = Read(obj);
        uint result = unchecked((uint)value);
        _cache[instanceId] = result;
        return result;
    }

    public ulong GetU64(UnityEngine.Object obj)
    {
        if (obj == null)
        {
            return 0;
        }
        return Read(obj);
    }

    private static ulong Read(UnityEngine.Object obj)
    {
        string guid;
        long localId;
        if (AssetDatabase.TryGetGUIDAndLocalFileIdentifier(obj, out guid, out localId) && localId != 0)
        {
            return unchecked((ulong)localId);
        }
        SerializedObject serialized = new SerializedObject(obj);
        PropertyInfo mode = typeof(SerializedObject).GetProperty("inspectorMode",
            BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
        if (mode == null)
        {
            throw new InvalidOperationException("Редактор не отдаёт inspectorMode для локальных file ID");
        }
        mode.SetValue(serialized, Enum.ToObject(mode.PropertyType, 1), null);
        SerializedProperty property = serialized.FindProperty("m_LocalIdentfierInFile");
        if (property == null)
        {
            property = serialized.FindProperty("m_LocalIdentifierInFile");
        }
        if (property == null)
        {
            throw new InvalidOperationException("Не найден m_LocalIdentfierInFile у " + obj.GetType().Name);
        }
        return unchecked((ulong)property.longValue);
    }
}
