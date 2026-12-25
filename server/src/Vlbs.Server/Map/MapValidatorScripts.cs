using System;

namespace Vlbs.Server.Map
{
    internal static class MapValidatorScripts
    {
        public static void ValidateComponents(MapDocument document)
        {
            for (int i = 0; i < document.Components.Length; i++)
            {
                MapComponent component = document.Components[i];
                MapValidator.RequireId(document, component.Id, i, "SCRP");
                MapValidator.RequireGameObject(document, component.GameObjectId,
                    "MonoBehaviour #" + component.Id);
                if (string.IsNullOrEmpty(component.ClassName))
                {
                    throw MapValidator.Error(document, "MonoBehaviour #" + component.Id + ": пустое имя класса");
                }
                ValidateFields(document, component.Fields,
                    "SCRP#" + component.Id + "(" + component.ClassName + ")");
            }
        }

        public static void ValidateModeObjects(MapDocument document)
        {
            for (int i = 0; i < document.ModeObjects.Length; i++)
            {
                MapModeObject modeObject = document.ModeObjects[i];
                MapValidator.RequireId(document, modeObject.Id, i, "MODE");
                MapComponent component = MapValidator.RequireComponent(document, modeObject.ScriptId,
                    "Mode Object #" + modeObject.Id);
                if (modeObject.Kind != 177 && modeObject.Kind != 233 && modeObject.Kind != 56
                    && modeObject.Kind != 355)
                {
                    throw MapValidator.Error(document,
                        "Mode Object #" + modeObject.Id + ": неизвестный kind " + modeObject.Kind);
                }
                string expectedClass = "MonoBehaviour" + modeObject.Kind.ToString("000");
                if (component.ClassName != expectedClass)
                {
                    throw MapValidator.Error(document, "Mode Object #" + modeObject.Id + ": скрипт "
                        + component.ClassName + " не соответствует kind " + modeObject.Kind);
                }
                MapValidator.RequireGameObject(document, modeObject.GameObjectId,
                    "Mode Object #" + modeObject.Id);
                if (component.GameObjectId != modeObject.GameObjectId)
                {
                    throw MapValidator.Error(document, "Mode Object #" + modeObject.Id
                        + ": gameObjectId не совпадает с компонентом ScriptId");
                }
                if (modeObject.RequiredModeMask == 0)
                {
                    throw MapValidator.Error(document,
                        "Mode Object #" + modeObject.Id + ": пустая маска режимов");
                }
                for (int child = 0; child < modeObject.ChildGameObjectIds.Length; child++)
                {
                    MapValidator.RequireGameObject(document, modeObject.ChildGameObjectIds[child],
                        "Mode Object #" + modeObject.Id + " childGo[" + child + "]");
                }
                for (int r = 0; r < modeObject.References.Length; r++)
                {
                    MapNamedRef reference = modeObject.References[r];
                    ValidateRef(document, reference.Reference,
                        "Mode Object #" + modeObject.Id + "." + reference.FieldName);
                }
            }
        }

        public static void ValidateEventCalls(MapDocument document)
        {
            for (int i = 0; i < document.EventCalls.Length; i++)
            {
                MapEventCall item = document.EventCalls[i];
                MapValidator.RequireComponent(document, item.OwnerScriptId, "EVNT[" + i + "]");
                ValidateCall(document, item.Call, "EVNT[" + i + "]." + item.FieldName);
            }
        }

        private static void ValidateFields(MapDocument document, MapField[] fields, string context)
        {
            for (int i = 0; i < fields.Length; i++)
            {
                ValidateValue(document, fields[i].Value, context + "." + fields[i].Name);
            }
        }

        private static void ValidateValue(MapDocument document, MapValue value, string context)
        {
            switch (value.Kind)
            {
                case MapValueKind.Ref:
                    ValidateRef(document, value.Reference, context);
                    break;
                case MapValueKind.Array:
                    for (int i = 0; i < value.Items.Length; i++)
                    {
                        ValidateValue(document, value.Items[i], context + "[" + i + "]");
                    }
                    break;
                case MapValueKind.Struct:
                    ValidateFields(document, value.Fields, context);
                    break;
                case MapValueKind.UnityEvent:
                    for (int i = 0; i < value.Calls.Length; i++)
                    {
                        ValidateCall(document, value.Calls[i], context + "[" + i + "]");
                    }
                    break;
            }
        }

        private static void ValidateCall(MapDocument document, MapUnityEventCall call, string context)
        {
            ValidateRef(document, call.Target, context + ".target");
            ValidateRef(document, call.ObjectArgument, context + ".objectArgument");
        }

        private static void ValidateRef(MapDocument document, MapRef reference, string context)
        {
            if (reference.Kind == 0)
            {
                return;
            }
            if (reference.Kind == 1)
            {
                MapValidator.RequireGameObject(document, (int)reference.Id, context);
                return;
            }
            if (reference.Kind != 2)
            {
                return;
            }
            uint id = reference.Id;
            if (id == 0)
            {
                return;
            }
            string typeName = reference.TypeName ?? string.Empty;
            if (typeName == "GameObject" || typeName == "Transform")
            {
                MapValidator.RequireGameObject(document, (int)id, context);
                return;
            }
            if (typeName == "BoxCollider")
            {
                MapValidator.RequireRange(id, document.BoxColliders.Length, context + " (BoxCollider)");
                return;
            }
            if (typeName == "MeshCollider")
            {
                MapValidator.RequireRange(id, document.MeshColliders.Length, context + " (MeshCollider)");
                return;
            }
            if (typeName == "Rigidbody")
            {
                MapValidator.RequireRange(id, document.Rigidbodies.Length, context + " (Rigidbody)");
                return;
            }
            if (typeName.StartsWith("MonoBehaviour", StringComparison.Ordinal))
            {
                MapValidator.RequireRange(id, document.Components.Length, context + " (" + typeName + ")");
                return;
            }
            throw MapValidator.Error(document,
                context + ": ссылка на неизвестный компонент '" + typeName + "' с id " + id);
        }
    }
}
