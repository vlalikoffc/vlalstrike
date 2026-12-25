using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static class MapExporterFields
{
    private static readonly HashSet<string> ServiceFields = new HashSet<string>(StringComparer.Ordinal)
    {
        "m_ObjectHideFlags", "m_CorrespondingSourceObject", "m_PrefabInstance", "m_PrefabAsset",
        "m_GameObject", "m_Enabled", "m_EditorHideFlags", "m_Script", "m_Name", "m_EditorClassIdentifier"
    };

    public static List<MapFieldData> ReadFields(MonoBehaviour behaviour, MapRefResolver refs, string context)
    {
        SerializedObject serialized = new SerializedObject(behaviour);
        List<MapFieldData> fields = new List<MapFieldData>();
        SerializedProperty property = serialized.GetIterator();
        bool hasProperty = property.NextVisible(true);
        while (hasProperty)
        {
            if (property.depth == 0 && !ServiceFields.Contains(property.name))
            {
                MapFieldData field = new MapFieldData();
                field.Name = property.name;
                field.Value = ReadProperty(property, refs, context + "." + property.name);
                fields.Add(field);
                if (fields.Count > 4096)
                {
                    throw new InvalidOperationException(context + ": слишком много полей компонента");
                }
            }
            hasProperty = property.NextVisible(false);
            if (hasProperty && property.depth != 0)
            {
                break;
            }
        }
        return fields;
    }

    private static MapValueData ReadProperty(SerializedProperty property, MapRefResolver refs, string path)
    {
        if (property.isArray)
        {
            return ReadArray(property, refs, path);
        }
        switch (property.propertyType)
        {
            case SerializedPropertyType.Integer:
            case SerializedPropertyType.LayerMask:
            case SerializedPropertyType.Enum:
                return IntValue(property.longValue);
            case SerializedPropertyType.Boolean:
                return BoolValue(property.boolValue);
            case SerializedPropertyType.Float:
                return FloatValue(property.floatValue);
            case SerializedPropertyType.String:
                return StringValue(property.stringValue);
            case SerializedPropertyType.Character:
                return StringValue(((char)property.intValue).ToString());
            case SerializedPropertyType.ObjectReference:
                return RefValue(refs.Resolve(property.objectReferenceValue, path));
            case SerializedPropertyType.Color:
                return ColorValue(property.colorValue);
            case SerializedPropertyType.Vector2:
                return Vector2Value(property.vector2Value);
            case SerializedPropertyType.Vector3:
                return Vector3Value(property.vector3Value);
            case SerializedPropertyType.Vector4:
                return Vector4Value(property.vector4Value);
            case SerializedPropertyType.Quaternion:
                return QuaternionValue(property.quaternionValue);
            case SerializedPropertyType.Rect:
                return RectValue(property.rectValue);
            case SerializedPropertyType.Bounds:
                return BoundsValue(property.boundsValue);
            case SerializedPropertyType.Generic:
                if (property.FindPropertyRelative("m_PersistentCalls") != null)
                {
                    return ReadUnityEvent(property, refs, path);
                }
                return ReadStruct(property, refs, path);
            default:
                throw new NotSupportedException("Поле " + path + ": тип " + property.propertyType + " не поддерживается");
        }
    }

    private static MapValueData ReadArray(SerializedProperty property, MapRefResolver refs, string path)
    {
        List<MapValueData> items = new List<MapValueData>();
        int count = property.arraySize;
        for (int i = 0; i < count; i++)
        {
            SerializedProperty element = property.GetArrayElementAtIndex(i);
            items.Add(ReadProperty(element, refs, path + "[" + i + "]"));
        }
        MapValueData value = new MapValueData();
        value.Type = 7;
        value.Items = items;
        return value;
    }

    private static MapValueData ReadStruct(SerializedProperty property, MapRefResolver refs, string path)
    {
        List<MapFieldData> fields = new List<MapFieldData>();
        int childDepth = property.depth + 1;
        SerializedProperty child = property.Copy();
        bool hasChild = child.NextVisible(true) && child.depth == childDepth;
        while (hasChild)
        {
            MapFieldData field = new MapFieldData();
            field.Name = child.name;
            field.Value = ReadProperty(child, refs, path + "." + child.name);
            fields.Add(field);
            if (fields.Count > 4096)
            {
                throw new InvalidOperationException(path + ": слишком много полей структуры");
            }
            hasChild = child.NextVisible(false) && child.depth == childDepth;
        }
        MapValueData value = new MapValueData();
        value.Type = 8;
        value.Fields = fields;
        return value;
    }

    private static MapValueData ReadUnityEvent(SerializedProperty property, MapRefResolver refs, string path)
    {
        List<MapCallData> calls = new List<MapCallData>();
        SerializedProperty persistent = property.FindPropertyRelative("m_PersistentCalls");
        SerializedProperty callArray = persistent == null ? null : persistent.FindPropertyRelative("m_Calls");
        if (callArray != null && callArray.isArray)
        {
            int count = callArray.arraySize;
            for (int i = 0; i < count; i++)
            {
                SerializedProperty call = callArray.GetArrayElementAtIndex(i);
                calls.Add(ReadCall(call, refs, path + "[" + i + "]"));
            }
        }
        MapValueData value = new MapValueData();
        value.Type = 9;
        value.Calls = calls;
        return value;
    }

    private static MapCallData ReadCall(SerializedProperty call, MapRefResolver refs, string path)
    {
        MapCallData data = new MapCallData();
        data.Target = ReadRefField(call, "m_Target", refs, path + ".target");
        data.TargetAssemblyTypeName = ReadStringField(call, "m_TargetAssemblyTypeName");
        data.MethodName = ReadStringField(call, "m_MethodName");
        data.Mode = ReadUIntField(call, "m_Mode");
        SerializedProperty arguments = call.FindPropertyRelative("m_Arguments");
        if (arguments != null)
        {
            data.ObjectArgument = ReadRefField(arguments, "m_ObjectArgument", refs, path + ".objectArgument");
            data.ObjectArgumentAssemblyTypeName = ReadStringField(arguments, "m_ObjectArgumentAssemblyTypeName");
            data.IntArgument = ReadIntField(arguments, "m_IntArgument");
            data.FloatArgument = ReadFloatField(arguments, "m_FloatArgument");
            data.StringArgument = ReadStringField(arguments, "m_StringArgument");
            data.BoolArgument = ReadBoolField(arguments, "m_BoolArgument");
        }
        else
        {
            data.ObjectArgument = MapRefData.Null();
        }
        data.CallState = ReadUIntField(call, "m_CallState");
        return data;
    }

    private static MapRefData ReadRefField(SerializedProperty parent, string name, MapRefResolver refs, string path)
    {
        SerializedProperty property = parent.FindPropertyRelative(name);
        UnityEngine.Object target = property == null ? null : property.objectReferenceValue;
        return refs.Resolve(target, path);
    }

    private static string ReadStringField(SerializedProperty parent, string name)
    {
        SerializedProperty property = parent.FindPropertyRelative(name);
        return property == null ? string.Empty : property.stringValue ?? string.Empty;
    }

    private static int ReadIntField(SerializedProperty parent, string name)
    {
        SerializedProperty property = parent.FindPropertyRelative(name);
        return property == null ? 0 : property.intValue;
    }

    private static uint ReadUIntField(SerializedProperty parent, string name)
    {
        SerializedProperty property = parent.FindPropertyRelative(name);
        return property == null ? 0u : unchecked((uint)property.longValue);
    }

    private static float ReadFloatField(SerializedProperty parent, string name)
    {
        SerializedProperty property = parent.FindPropertyRelative(name);
        return property == null ? 0f : property.floatValue;
    }

    private static bool ReadBoolField(SerializedProperty parent, string name)
    {
        SerializedProperty property = parent.FindPropertyRelative(name);
        return property != null && property.boolValue;
    }

    private static MapValueData IntValue(long value)
    {
        MapValueData result = new MapValueData();
        result.Type = 1;
        result.Int64 = value;
        return result;
    }

    private static MapValueData FloatValue(float value)
    {
        MapValueData result = new MapValueData();
        result.Type = 2;
        result.Float32 = value;
        return result;
    }

    private static MapValueData BoolValue(bool value)
    {
        MapValueData result = new MapValueData();
        result.Type = 4;
        result.Bool = value;
        return result;
    }

    private static MapValueData StringValue(string value)
    {
        MapValueData result = new MapValueData();
        result.Type = 5;
        result.StringValue = value ?? string.Empty;
        return result;
    }

    private static MapValueData RefValue(MapRefData reference)
    {
        MapValueData result = new MapValueData();
        result.Type = 6;
        result.Ref = reference;
        return result;
    }

    private static MapValueData Vector2Value(Vector2 v)
    {
        return StructValue(new List<MapFieldData> { NamedFloat("x", v.x), NamedFloat("y", v.y) });
    }

    private static MapValueData Vector3Value(Vector3 v)
    {
        return StructValue(new List<MapFieldData>
        {
            NamedFloat("x", v.x), NamedFloat("y", v.y), NamedFloat("z", v.z)
        });
    }

    private static MapValueData Vector4Value(Vector4 v)
    {
        return StructValue(new List<MapFieldData>
        {
            NamedFloat("x", v.x), NamedFloat("y", v.y), NamedFloat("z", v.z), NamedFloat("w", v.w)
        });
    }

    private static MapValueData QuaternionValue(Quaternion q)
    {
        return StructValue(new List<MapFieldData>
        {
            NamedFloat("x", q.x), NamedFloat("y", q.y), NamedFloat("z", q.z), NamedFloat("w", q.w)
        });
    }

    private static MapValueData ColorValue(Color c)
    {
        return StructValue(new List<MapFieldData>
        {
            NamedFloat("r", c.r), NamedFloat("g", c.g), NamedFloat("b", c.b), NamedFloat("a", c.a)
        });
    }

    private static MapValueData RectValue(Rect r)
    {
        return StructValue(new List<MapFieldData>
        {
            NamedFloat("x", r.x), NamedFloat("y", r.y), NamedFloat("width", r.width), NamedFloat("height", r.height)
        });
    }

    private static MapValueData BoundsValue(Bounds b)
    {
        List<MapFieldData> center = new List<MapFieldData>
        {
            NamedFloat("x", b.center.x), NamedFloat("y", b.center.y), NamedFloat("z", b.center.z)
        };
        List<MapFieldData> extents = new List<MapFieldData>
        {
            NamedFloat("x", b.extents.x), NamedFloat("y", b.extents.y), NamedFloat("z", b.extents.z)
        };
        MapFieldData centerField = new MapFieldData();
        centerField.Name = "center";
        centerField.Value = StructValue(center);
        MapFieldData extentsField = new MapFieldData();
        extentsField.Name = "extents";
        extentsField.Value = StructValue(extents);
        return StructValue(new List<MapFieldData> { centerField, extentsField });
    }

    private static MapFieldData NamedFloat(string name, float value)
    {
        MapFieldData field = new MapFieldData();
        field.Name = name;
        field.Value = FloatValue(value);
        return field;
    }

    private static MapValueData StructValue(List<MapFieldData> fields)
    {
        MapValueData value = new MapValueData();
        value.Type = 8;
        value.Fields = fields;
        return value;
    }
}
