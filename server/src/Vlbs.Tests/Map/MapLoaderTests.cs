using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Vlbs.Server.Map;
using Xunit;

namespace Vlbs.Tests
{
    public class MapLoaderTests
    {
        [Fact]
        public void Parse_ValidSyntheticFixture_DecodesDocumentAndStatistics()
        {
            MapFixtureBuilder builder = MapFixtureBuilder.CreateValid();
            byte[] file = builder.BuildFile();
            byte[] payload = MapTestSupport.ReadPayload(file);
            string path = "synthetic.bsmap";

            MapDocument document = MapLoader.Parse(file, path);

            Assert.Equal(path, document.SourcePath);
            Assert.Equal(1u, document.FormatVersion);
            Assert.Equal("6.1.4", document.GameVersion);
            Assert.Equal(1u, document.Flags);
            Assert.Equal(MapTestSupport.Slice(file, 40, 32), document.SceneSha256);
            Assert.Equal(MapTestSupport.Slice(file, 72, 32), document.PayloadSha256);
            Assert.Equal(SHA256.HashData(payload), document.PayloadSha256);
            Assert.Equal("TestScene", document.SceneName);
            Assert.Equal("Assets/Levels/Maps/TestScene.unity", document.Meta.ScenePath);
            Assert.Equal(new[] { 2 }, document.Meta.Modes);
            Assert.True(document.Meta.BuildSettingsEnabled);
            Assert.Empty(document.Meta.ModeControllers);
            Assert.Empty(document.Meta.Warnings);
            Assert.Empty(document.Meta.MissingRefs);

            Assert.Equal(9, document.GameObjects.Length);
            Assert.Single(document.BoxColliders);
            Assert.Single(document.Meshes);
            Assert.Single(document.MeshColliders);
            Assert.Empty(document.Rigidbodies);
            Assert.Equal(5, document.Components.Length);
            Assert.Empty(document.ModeObjects);
            Assert.Single(document.SpawnManagers);
            Assert.Equal(4, document.SpawnPoints.Length);
            Assert.Empty(document.EventCalls);
            Assert.Empty(document.Anomalies);

            Assert.Equal(MapBoxFlags.Enabled | MapBoxFlags.ActiveInHierarchy, document.BoxColliders[0].Flags);
            Assert.Equal(new MapVector3(0f, 0f, 0f), document.BoxColliders[0].CenterLocal);
            Assert.Equal(new MapVector3(2f, 2f, 2f), document.BoxColliders[0].SizeLocal);
            Assert.Equal(1, document.Meshes[0].MeshIndex);
            Assert.Equal(3, document.Meshes[0].VertexCount);
            Assert.Equal(new[] { 0, 1, 2 }, document.Meshes[0].Indices);
            Assert.Equal(MapMeshColliderFlags.Enabled | MapMeshColliderFlags.ActiveInHierarchy,
                document.MeshColliders[0].Flags);
            Assert.Equal(1, document.MeshColliders[0].MeshIndex);

            Assert.Equal(1, document.SpawnPoints[0].Role);
            Assert.Equal(new MapVector3(10f, 0f, 0f), document.SpawnPoints[0].WorldPosition);
            Assert.Equal(2, document.SpawnPoints[1].Role);
            Assert.Equal(new MapVector3(-10f, 0f, 0f), document.SpawnPoints[1].WorldPosition);
            Assert.Equal(3, document.SpawnPoints[2].Role);
            Assert.Equal(new MapVector3(0f, 0f, 20f), document.SpawnPoints[2].WorldPosition);
            Assert.Equal(4, document.SpawnPoints[3].Role);
            Assert.Equal(1, document.SpawnPoints[3].RandomIndex);
            Assert.Equal(new MapVector3(0f, 0f, 10f), document.SpawnPoints[3].WorldPosition);
            Assert.Equal(new[] { 4 }, document.SpawnManagers[0].RandomPointIds);
            Assert.Equal(MapSpawnProblem.None, document.SpawnPoints[0].Problems);
            Assert.Equal(MapSpawnPointFlags.ActiveInHierarchy | MapSpawnPointFlags.PositionFinite,
                document.SpawnPoints[0].Flags);

            MapStatistics stats = document.Statistics;
            Assert.Equal(9, stats.GameObjects);
            Assert.Equal(1, stats.BoxColliders);
            Assert.Equal(1, stats.BoxSolid);
            Assert.Equal(0, stats.BoxTrigger);
            Assert.Equal(1, stats.MeshColliders);
            Assert.Equal(1, stats.MeshSolid);
            Assert.Equal(0, stats.MeshTrigger);
            Assert.Equal(0, stats.MeshConvex);
            Assert.Equal(0, stats.MeshMissing);
            Assert.Equal(1, stats.Triangles);
            Assert.Equal(3, stats.Vertices);
            Assert.Equal(1, stats.UniqueMeshes);
            Assert.Equal(0, stats.Rigidbodies);
            Assert.Equal(1, stats.SpawnManagers);
            Assert.Equal(4, stats.SpawnPoints);
            Assert.Equal(0, stats.ModeObjects);
            Assert.Equal(0, stats.ModeObjects177);
            Assert.Equal(0, stats.ModeObjects233);
            Assert.Equal(0, stats.ModeObjects056);
            Assert.Equal(0, stats.ModeObjects355);
            Assert.Equal(5, stats.MonoBehaviours);
            Assert.Equal(0, stats.UnityEventCalls);
            Assert.Equal("Box", document.GameObjects[2].Name);
            Assert.Equal("SpawnManager", document.GameObjects[4].Name);
            Assert.True(document.GameObjects[4].ActiveInHierarchy);
            Assert.True(document.GameObjects[4].ActiveSelf);
        }

        [Fact]
        public void Parse_RichFieldsModeObjectRigidbodyAndEventCall_DecodesAndValidates()
        {
            MapFixtureBuilder builder = MapFixtureBuilder.CreateValid();
            builder.Modes = new[] { 2, 7 };
            int boxGo = builder.GameObjects[2].Id;
            int rigidbodyId = builder.AddRigidbody(boxGo);
            builder.BoxColliders[0].RigidbodyId = rigidbodyId;
            MapRef objectRef = new MapRef { Kind = 1, Id = 1, FileId = 1001, TypeName = "GameObject", Guid = "go-guid" };
            MapValue array = new MapValue
            {
                Kind = MapValueKind.Array,
                Items = new[]
                {
                    new MapValue { Kind = MapValueKind.Int64, Int64 = 7 },
                    new MapValue { Kind = MapValueKind.String, StringValue = "item" }
                }
            };
            MapValue nested = new MapValue
            {
                Kind = MapValueKind.Struct,
                Fields = new[] { new MapField("inner", new MapValue { Kind = MapValueKind.Int64, Int64 = 9 }) }
            };
            MapUnityEventCall call = new MapUnityEventCall
            {
                Target = objectRef,
                TargetAssemblyTypeName = "UnityEngine.GameObject",
                MethodName = "SetActive",
                Mode = 0,
                ObjectArgument = MapRef.Null,
                ObjectArgumentAssemblyTypeName = "",
                IntArgument = 5,
                FloatArgument = 0.25f,
                StringArgument = "arg",
                BoolArgument = true,
                CallState = 1
            };
            MapValue eventValue = new MapValue { Kind = MapValueKind.UnityEvent, Calls = new[] { call } };
            int scriptId = builder.AddComponent(boxGo, "MonoBehaviour177", new[]
            {
                new MapField("nothing", new MapValue { Kind = MapValueKind.Null }),
                new MapField("intValue", new MapValue { Kind = MapValueKind.Int64, Int64 = -42 }),
                new MapField("floatValue", new MapValue { Kind = MapValueKind.Float32, Float32 = 1.5f }),
                new MapField("doubleValue", new MapValue { Kind = MapValueKind.Float64, Float64 = 2.5 }),
                new MapField("boolValue", new MapValue { Kind = MapValueKind.Bool, Bool = true }),
                new MapField("text", new MapValue { Kind = MapValueKind.String, StringValue = "привет" }),
                new MapField("ref", new MapValue { Kind = MapValueKind.Ref, Reference = objectRef }),
                new MapField("array", array),
                new MapField("struct", nested),
                new MapField("onHit", eventValue)
            });
            builder.AddModeObject(scriptId, boxGo, 177, 1u << 7);
            builder.EventCalls.Add(new MapEventCall
            {
                OwnerScriptId = scriptId,
                FieldName = "onHit",
                EventArrayIndex = 0,
                CallIndex = 0,
                Call = call
            });

            MapDocument document = MapTestSupport.LoadSynthetic(builder);

            Assert.Empty(document.Anomalies);
            Assert.Single(document.Rigidbodies);
            MapRigidbody body = document.Rigidbodies[0];
            Assert.Equal(1, body.Id);
            Assert.Equal(boxGo, body.GameObjectId);
            Assert.Equal(MapRigidbodyFlags.Enabled | MapRigidbodyFlags.ActiveInHierarchy, body.Flags);
            Assert.Equal(5f, body.Mass);
            Assert.Equal(0.1f, body.Drag);
            Assert.Equal(0.2f, body.AngularDrag);
            Assert.True(body.UseGravity);
            Assert.False(body.IsKinematic);
            Assert.Equal(1, builder.BoxColliders[0].RigidbodyId);
            Assert.Equal(1, document.BoxColliders[0].RigidbodyId);

            Assert.Single(document.ModeObjects);
            MapModeObject modeObject = document.ModeObjects[0];
            Assert.Equal(177, modeObject.Kind);
            Assert.Equal(1u << 7, modeObject.RequiredModeMask);
            Assert.Equal(scriptId, modeObject.ScriptId);
            Assert.Equal(boxGo, modeObject.GameObjectId);
            Assert.Equal(MapModeObjectFlags.Enabled | MapModeObjectFlags.ActiveInHierarchy, modeObject.Flags);
            Assert.True(modeObject.RequiresMode(7));
            Assert.False(modeObject.RequiresMode(2));
            Assert.Empty(modeObject.ChildGameObjectIds);
            Assert.Empty(modeObject.References);

            MapComponent component = document.FindComponent(scriptId);
            Assert.Equal("MonoBehaviour177", component.ClassName);
            Assert.Equal(10, component.Fields.Length);
            Assert.Equal(MapValueKind.Null, component.FindField("nothing").Kind);
            Assert.Equal(-42, component.FindField("intValue").Int64);
            Assert.Equal(1.5f, component.FindField("floatValue").Float32);
            Assert.Equal(2.5, component.FindField("doubleValue").Float64);
            Assert.True(component.FindField("boolValue").Bool);
            Assert.Equal("привет", component.FindField("text").StringValue);
            MapValue refValue = component.FindField("ref");
            Assert.Equal(MapValueKind.Ref, refValue.Kind);
            Assert.Equal(1, refValue.Reference.Kind);
            Assert.Equal(1u, refValue.Reference.Id);
            Assert.Equal("GameObject", refValue.Reference.TypeName);
            MapValue arrayValue = component.FindField("array");
            Assert.Equal(2, arrayValue.Items.Length);
            Assert.Equal(7, arrayValue.Items[0].Int64);
            Assert.Equal("item", arrayValue.Items[1].StringValue);
            MapValue structValue = component.FindField("struct");
            Assert.Equal(9, structValue.FindStructField("inner").Int64);
            MapValue eventField = component.FindField("onHit");
            Assert.Single(eventField.Calls);
            Assert.Equal("SetActive", eventField.Calls[0].MethodName);

            Assert.Single(document.EventCalls);
            MapEventCall decodedCall = document.EventCalls[0];
            Assert.Equal(scriptId, decodedCall.OwnerScriptId);
            Assert.Equal("onHit", decodedCall.FieldName);
            Assert.Equal("SetActive", decodedCall.Call.MethodName);
            Assert.Equal("UnityEngine.GameObject", decodedCall.Call.TargetAssemblyTypeName);
            Assert.Equal(1, decodedCall.Call.Target.Kind);
            Assert.Equal(1u, decodedCall.Call.Target.Id);
            Assert.Equal(0, decodedCall.Call.ObjectArgument.Kind);
            Assert.Equal(5, decodedCall.Call.IntArgument);
            Assert.Equal(0.25f, decodedCall.Call.FloatArgument);
            Assert.Equal("arg", decodedCall.Call.StringArgument);
            Assert.True(decodedCall.Call.BoolArgument);
            Assert.Equal(1u, decodedCall.Call.CallState);

            MapStatistics stats = document.Statistics;
            Assert.Equal(1, stats.Rigidbodies);
            Assert.Equal(1, stats.ModeObjects);
            Assert.Equal(1, stats.ModeObjects177);
            Assert.Equal(0, stats.ModeObjects233);
            Assert.Equal(0, stats.ModeObjects056);
            Assert.Equal(0, stats.ModeObjects355);
            Assert.Equal(6, stats.MonoBehaviours);
            Assert.Equal(1, stats.UnityEventCalls);
        }

        [Fact]
        public void Parse_RepeatedBuildsAndParses_AreDeterministic()
        {
            MapFixtureBuilder builder = MapFixtureBuilder.CreateValid();
            byte[] firstFile = builder.BuildFile();
            byte[] secondFile = builder.BuildFile();
            Assert.Equal(firstFile, secondFile);

            MapDocument first = MapLoader.Parse(firstFile, "first.bsmap");
            MapDocument second = MapLoader.Parse(secondFile, "second.bsmap");

            Assert.Equal(first.Statistics.GameObjects, second.Statistics.GameObjects);
            Assert.Equal(first.Statistics.Triangles, second.Statistics.Triangles);
            Assert.Equal(first.Statistics.SpawnPoints, second.Statistics.SpawnPoints);
            Assert.Equal(first.SceneSha256, second.SceneSha256);
            Assert.Equal(first.PayloadSha256, second.PayloadSha256);
            Assert.Equal(first.SceneName, second.SceneName);
            Assert.Equal(first.GameObjects.Length, second.GameObjects.Length);
            Assert.Equal(first.BoxColliders.Length, second.BoxColliders.Length);
            Assert.Equal(first.SpawnPoints.Length, second.SpawnPoints.Length);
            Assert.Equal("first.bsmap", first.SourcePath);
            Assert.Equal("second.bsmap", second.SourcePath);
        }
    }
}
