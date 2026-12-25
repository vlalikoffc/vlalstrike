using System;
using Vlbs.Server.Map;
using Xunit;

namespace Vlbs.Tests
{
    public class MapValidatorErrorTests
    {
        [Fact]
        public void InvalidSpawnManagers_AreRejected()
        {
            ExpectError(builder => builder.SpawnManagers.Clear(), "найдено 0");
            ExpectError(builder => builder.SpawnManagers.Add(builder.SpawnManagers[0]), "найдено 2");
            ExpectError(builder => builder.SpawnManagers[0].ScriptId = builder.Components[1].Id,
                "SpawnManager: скрипт MonoBehaviour251 вместо MonoBehaviour044");
            ExpectError(builder => builder.SpawnPoints[0].Role = 5,
                "SpawnPoint #1: недопустимая роль 5");
            ExpectError(builder => builder.SpawnPoints[0].Flags = MapSpawnPointFlags.ActiveInHierarchy,
                "SpawnPoint #1: флаги positionZero/positionFinite не совпадают с координатами");
            ExpectError(builder => builder.EventCalls.Add(new MapEventCall
            {
                OwnerScriptId = 99,
                FieldName = "evt",
                Call = new MapUnityEventCall()
            }), "EVNT[0]: ссылка на компонент #99 вне SCRP");
        }

        [Fact]
        public void InvalidHierarchyCollidersAndMeshes_AreRejected()
        {
            ExpectError(builder => builder.GameObjects[0].ParentId = 2,
                "GameObject #1: некорректный parentId 2");
            ExpectError(builder => builder.GameObjects[4].Id = 6,
                "HIER: id записи 6 вместо 5");
            ExpectError(builder => builder.GameObjects[0].Layer = 32,
                "GameObject #1: слой 32 вне 0..31");
            ExpectError(builder => builder.BoxColliders[0].GameObjectId = 99,
                "BoxCollider #1: ссылка на GameObject #99 вне иерархии");
            ExpectError(builder => builder.BoxColliders[0].RigidbodyId = 3,
                "BoxCollider #1 rigidbodyId: id 3 вне 0..0");
            ExpectError(builder => builder.BoxColliders[0].WorldHalfExtents = new MapVector3(-1f, 1f, 1f),
                "BoxCollider #1: отрицательные полуразмеры");
            ExpectError(builder => builder.MeshColliders[0].MeshIndex = 7,
                "MeshCollider #1: meshIndex 7 вне пула мешей");
            ExpectError(builder => builder.Meshes[0].Vertices[0] = float.NaN,
                "меш #1: вершина содержит NaN/Inf");
        }

        [Fact]
        public void InvalidComponentsAndReferences_AreRejected()
        {
            ExpectError(builder => builder.Components[0].ClassName = "",
                "MonoBehaviour #1: пустое имя класса");
            ExpectError(builder => builder.Components[0].Fields = new[]
            {
                new MapField("r", new MapValue
                {
                    Kind = MapValueKind.Ref,
                    Reference = new MapRef { Kind = 2, Id = 1, TypeName = "Mystery", Guid = "" }
                })
            }, "неизвестный компонент 'Mystery'");
            ExpectError(builder => builder.Components[0].Fields = new[]
            {
                new MapField("r", new MapValue
                {
                    Kind = MapValueKind.Ref,
                    Reference = new MapRef { Kind = 1, Id = 99, TypeName = "", Guid = "" }
                })
            }, "GameObject #99 вне иерархии");
        }

        [Fact]
        public void InvalidModeObjects_AreRejected()
        {
            ExpectError(builder =>
            {
                int boxGo = builder.GameObjects[2].Id;
                int scriptId = builder.AddComponent(boxGo, "MonoBehaviour177");
                builder.AddModeObject(scriptId, boxGo, 233, 1u << 16);
            }, "Mode Object #1: скрипт MonoBehaviour177 не соответствует kind 233");
            ExpectError(builder =>
            {
                int boxGo = builder.GameObjects[2].Id;
                int scriptId = builder.AddComponent(boxGo, "MonoBehaviour177");
                builder.AddModeObject(scriptId, boxGo, 999, 1u << 16);
            }, "Mode Object #1: неизвестный kind 999");
            ExpectError(builder =>
            {
                int boxGo = builder.GameObjects[2].Id;
                int scriptId = builder.AddComponent(boxGo, "MonoBehaviour177");
                builder.AddModeObject(scriptId, boxGo, 177, 0u);
            }, "Mode Object #1: пустая маска режимов");
        }

        private static void ExpectError(Action<MapFixtureBuilder> mutate, string fragment)
        {
            MapFixtureBuilder builder = MapFixtureBuilder.CreateValid();
            mutate(builder);
            MapTestSupport.ExpectFormatError(() => MapTestSupport.LoadSynthetic(builder), fragment, -1);
        }
    }
}
