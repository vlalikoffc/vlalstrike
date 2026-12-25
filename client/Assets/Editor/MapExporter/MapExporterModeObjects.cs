using System.Collections.Generic;

public static class MapExporterModeObjects
{
    private const uint MaskZombie = 1u << 7;
    private const uint MaskOnly = 1u << 12;
    private const uint MaskBomb = (1u << 16) | (1u << 19);
    private const uint MaskMurder = 1u << 21;
    private const uint MaskEscort = 1u << 22;

    public static void Collect(MapSceneContext ctx)
    {
        List<MapComponentData> components = ctx.Build.Components;
        for (int i = 0; i < components.Count; i++)
        {
            MapComponentData component = components[i];
            int kind = KindOf(component.ClassName);
            if (kind == 0 || component.Fields == null)
            {
                continue;
            }
            MapModeObjectData record = new MapModeObjectData();
            record.Id = ctx.Build.ModeObjects.Count + 1;
            record.ScriptId = component.Id;
            record.GameObjectId = component.GameObjectId;
            record.Kind = kind;
            record.RequiredModeMask = BuildMask(kind, component.Fields);
            record.Flags = component.Flags;
            CollectChildGameObjects(component.Fields, record.ChildGoIds);
            CollectReferences(component.Fields, record.References);
            ctx.Build.ModeObjects.Add(record);
        }
    }

    private static int KindOf(string className)
    {
        switch (className)
        {
            case "MonoBehaviour177": return 177;
            case "MonoBehaviour233": return 233;
            case "MonoBehaviour056": return 56;
            case "MonoBehaviour355": return 355;
            default: return 0;
        }
    }

    private static uint BuildMask(int kind, List<MapFieldData> fields)
    {
        switch (kind)
        {
            case 177:
                int gameMode;
                if (MapFieldLookup.TryInt(fields, "gameMode3", out gameMode) && gameMode >= 0 && gameMode < 32)
                {
                    return 1u << gameMode;
                }
                return 0;
            case 233:
                return MaskBomb;
            case 56:
                return MaskEscort;
            case 355:
                return MaskMurder;
            default:
                return 0;
        }
    }

    private static void CollectChildGameObjects(List<MapFieldData> fields, List<int> childIds)
    {
        HashSet<int> seen = new HashSet<int>();
        for (int i = 0; i < fields.Count; i++)
        {
            MapValueData value = fields[i].Value;
            if (value == null)
            {
                continue;
            }
            if (value.Type == 6)
            {
                AddGameObjectRef(value.Ref, childIds, seen);
            }
            else if (value.Type == 7 && value.Items != null)
            {
                for (int j = 0; j < value.Items.Count; j++)
                {
                    if (value.Items[j].Type == 6)
                    {
                        AddGameObjectRef(value.Items[j].Ref, childIds, seen);
                    }
                }
            }
        }
    }

    private static void AddGameObjectRef(MapRefData reference, List<int> childIds, HashSet<int> seen)
    {
        if (reference == null || reference.Kind != 1 || reference.TypeName != "GameObject")
        {
            return;
        }
        if (reference.Id >= 1 && seen.Add((int)reference.Id))
        {
            childIds.Add((int)reference.Id);
        }
    }

    private static void CollectReferences(List<MapFieldData> fields, List<MapNamedRefData> references)
    {
        for (int i = 0; i < fields.Count; i++)
        {
            MapValueData value = fields[i].Value;
            if (value == null || value.Type != 6)
            {
                continue;
            }
            MapNamedRefData item = new MapNamedRefData();
            item.FieldName = fields[i].Name;
            item.Ref = value.Ref;
            references.Add(item);
        }
    }
}
