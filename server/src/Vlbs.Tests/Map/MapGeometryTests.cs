using System;
using Vlbs.Server.Map;
using Xunit;

namespace Vlbs.Tests
{
    public class MapGeometryTests
    {
        [Fact]
        public void Build_ValidSyntheticDocument_ProducesExactFlatArrays()
        {
            MapDocument document = MapTestSupport.LoadSynthetic(MapFixtureBuilder.CreateValid());

            MapCollisionGeometry geometry = MapGeometryBuilder.Build(document);

            Assert.Equal("TestScene", geometry.SceneName);
            Assert.Equal(1, geometry.BoxCount);
            Assert.Equal(new[] { 0f, 0f, 0f }, geometry.BoxCenters);
            Assert.Equal(new[] { 1f, 1f, 1f }, geometry.BoxHalfExtents);
            Assert.Equal(new[] { 0f, 0f, 0f, 1f }, geometry.BoxRotations);
            Assert.Equal(IdentityMatrix(), geometry.BoxWorldMatrices);
            Assert.Equal(new[] { 0 }, geometry.BoxLayers);
            Assert.Equal(new[] { 3 }, geometry.BoxGameObjectIds);
            Assert.Equal(new[] { 0 }, geometry.BoxRigidbodyIds);
            Assert.Equal(new byte[] { 6 }, geometry.BoxFlags);

            Assert.Equal(1, geometry.MeshColliderCount);
            Assert.Equal(new[] { 0 }, geometry.MeshColliderLayers);
            Assert.Equal(new[] { 4 }, geometry.MeshColliderGameObjectIds);
            Assert.Equal(new[] { 0 }, geometry.MeshColliderRigidbodyIds);
            Assert.Equal(new[] { 1 }, geometry.MeshColliderMeshIndices);
            Assert.Equal(new byte[] { 12 }, geometry.MeshColliderFlags);
            Assert.Equal(new[] { 0 }, geometry.MeshColliderTriangleStart);
            Assert.Equal(new[] { 1 }, geometry.MeshColliderTriangleCount);

            Assert.Equal(1, geometry.TriangleCount);
            Assert.Equal(new[] { 0f, 0f, 0f, 1f, 0f, 0f, 0f, 1f, 0f }, geometry.TriangleVertices);
            Assert.Equal(new[] { 0 }, geometry.TriangleColliderIndices);

            Assert.Equal(2, geometry.ColliderCount);
            Assert.Equal(new[] { -1f, -1f, -1f, 0f, 0f, 0f }, geometry.ColliderAabbMin);
            Assert.Equal(new[] { 1f, 1f, 1f, 1f, 1f, 0f }, geometry.ColliderAabbMax);
            Assert.Equal(new byte[] { 0, 1 }, geometry.ColliderKinds);
            Assert.Equal(new MapVector3(-1f, -1f, -1f), geometry.BoundsMin);
            Assert.Equal(new MapVector3(1f, 1f, 1f), geometry.BoundsMax);
            AssertFinite(geometry);
        }

        [Fact]
        public void Build_RotatedTranslatedBox_ComputesWorldAabbFromMatrix()
        {
            MapDocument document = MapTestSupport.LoadSynthetic(MapFixtureBuilder.CreateValid());
            document.MeshColliders = Array.Empty<MapMeshCollider>();
            MapBoxCollider box = document.BoxColliders[0];
            MapMatrix4x4 matrix = new MapMatrix4x4
            {
                M00 = 0f, M01 = 0f, M02 = 1f, M03 = 5f,
                M10 = 0f, M11 = 1f, M12 = 0f, M13 = 2f,
                M20 = -1f, M21 = 0f, M22 = 0f, M23 = 0f,
                M30 = 0f, M31 = 0f, M32 = 0f, M33 = 1f
            };
            float halfSqrt = MathF.Sqrt(0.5f);
            box.WorldMatrix = matrix;
            box.WorldCenter = new MapVector3(5f, 2f, 0f);
            box.WorldHalfExtents = new MapVector3(1f, 1f, 1f);
            box.WorldRotation = new MapQuaternion(0f, halfSqrt, 0f, halfSqrt);
            box.WorldSize = new MapVector3(2f, 2f, 2f);

            MapCollisionGeometry geometry = MapGeometryBuilder.Build(document);

            Assert.Equal(1, geometry.ColliderCount);
            Assert.Equal(new[] { 5f, 2f, 0f }, geometry.BoxCenters);
            Assert.Equal(new[] { 4f, 1f, -1f }, geometry.ColliderAabbMin);
            Assert.Equal(new[] { 6f, 3f, 1f }, geometry.ColliderAabbMax);
            Assert.Equal(4f, geometry.BoundsMin.X);
            Assert.Equal(1f, geometry.BoundsMin.Y);
            Assert.Equal(-1f, geometry.BoundsMin.Z);
            Assert.Equal(6f, geometry.BoundsMax.X);
            Assert.Equal(3f, geometry.BoundsMax.Y);
            Assert.Equal(1f, geometry.BoundsMax.Z);
            Assert.InRange(MathF.Abs(geometry.BoxRotations[1] - halfSqrt), 0f, 1e-6f);
            Assert.InRange(MathF.Abs(geometry.BoxRotations[3] - halfSqrt), 0f, 1e-6f);
            Assert.Equal(0, geometry.TriangleCount);
            Assert.Empty(geometry.TriangleVertices);
            AssertFinite(geometry);
        }

        [Fact]
        public void Build_ScaledTranslatedMesh_TransformsVerticesAndBounds()
        {
            MapDocument document = MapTestSupport.LoadSynthetic(MapFixtureBuilder.CreateValid());
            document.BoxColliders = Array.Empty<MapBoxCollider>();
            document.MeshColliders[0].WorldMatrix = new MapMatrix4x4
            {
                M00 = 2f, M01 = 0f, M02 = 0f, M03 = -3f,
                M10 = 0f, M11 = 2f, M12 = 0f, M13 = 0f,
                M20 = 0f, M21 = 0f, M22 = 2f, M23 = 0f,
                M30 = 0f, M31 = 0f, M32 = 0f, M33 = 1f
            };

            MapCollisionGeometry geometry = MapGeometryBuilder.Build(document);

            Assert.Equal(1, geometry.ColliderCount);
            Assert.Equal(new byte[] { 1 }, geometry.ColliderKinds);
            Assert.Equal(1, geometry.TriangleCount);
            Assert.Equal(new[] { -3f, 0f, 0f, -1f, 0f, 0f, -3f, 2f, 0f }, geometry.TriangleVertices);
            Assert.Equal(new[] { -3f, 0f, 0f }, geometry.ColliderAabbMin);
            Assert.Equal(new[] { -1f, 2f, 0f }, geometry.ColliderAabbMax);
            Assert.Equal(new MapVector3(-3f, 0f, 0f), geometry.BoundsMin);
            Assert.Equal(new MapVector3(-1f, 2f, 0f), geometry.BoundsMax);
            AssertFinite(geometry);
        }

        [Fact]
        public void Build_MissingMeshCollider_IsSkippedAndUsesMatrixPointBounds()
        {
            MapDocument document = MapTestSupport.LoadSynthetic(MapFixtureBuilder.CreateValid());
            document.BoxColliders = Array.Empty<MapBoxCollider>();
            document.MeshColliders[0].MeshIndex = 0;
            document.MeshColliders[0].Flags = MapMeshColliderFlags.MissingMesh
                | MapMeshColliderFlags.Enabled | MapMeshColliderFlags.ActiveInHierarchy;
            MapMatrix4x4 matrix = MapMatrix4x4.Identity;
            matrix.M03 = 7f;
            matrix.M13 = 8f;
            matrix.M23 = 9f;
            document.MeshColliders[0].WorldMatrix = matrix;

            MapCollisionGeometry geometry = MapGeometryBuilder.Build(document);

            Assert.Equal(1, geometry.MeshColliderCount);
            Assert.Equal(new byte[] { 44 }, geometry.MeshColliderFlags);
            Assert.Equal(new[] { 0 }, geometry.MeshColliderMeshIndices);
            Assert.Equal(new[] { 0 }, geometry.MeshColliderTriangleStart);
            Assert.Equal(new[] { 0 }, geometry.MeshColliderTriangleCount);
            Assert.Equal(0, geometry.TriangleCount);
            Assert.Empty(geometry.TriangleVertices);
            Assert.Equal(new[] { 7f, 8f, 9f }, geometry.ColliderAabbMin);
            Assert.Equal(new[] { 7f, 8f, 9f }, geometry.ColliderAabbMax);
            Assert.Equal(new MapVector3(7f, 8f, 9f), geometry.BoundsMin);
            Assert.Equal(new MapVector3(7f, 8f, 9f), geometry.BoundsMax);
        }

        [Fact]
        public void Build_WithoutColliders_HasZeroBoundsAndEmptyArrays()
        {
            MapDocument document = MapTestSupport.LoadSynthetic(MapFixtureBuilder.CreateValid());
            document.BoxColliders = Array.Empty<MapBoxCollider>();
            document.MeshColliders = Array.Empty<MapMeshCollider>();

            MapCollisionGeometry geometry = MapGeometryBuilder.Build(document);

            Assert.Equal(0, geometry.BoxCount);
            Assert.Equal(0, geometry.MeshColliderCount);
            Assert.Equal(0, geometry.ColliderCount);
            Assert.Equal(0, geometry.TriangleCount);
            Assert.Empty(geometry.ColliderAabbMin);
            Assert.Empty(geometry.ColliderAabbMax);
            Assert.Empty(geometry.ColliderKinds);
            Assert.Equal(MapVector3.Zero, geometry.BoundsMin);
            Assert.Equal(MapVector3.Zero, geometry.BoundsMax);
        }

        [Fact]
        public void Build_MultipleMeshColliders_PreservesFlatTriangleOrdering()
        {
            MapFixtureBuilder builder = MapFixtureBuilder.CreateValid();
            MapMatrix4x4 secondMatrix = MapMatrix4x4.Identity;
            secondMatrix.M23 = 5f;
            int meshGo = builder.GameObjects[3].Id;
            builder.AddMeshCollider(meshGo, 1, secondMatrix,
                MapMeshColliderFlags.Enabled | MapMeshColliderFlags.ActiveInHierarchy);
            MapDocument document = MapTestSupport.LoadSynthetic(builder);

            MapCollisionGeometry geometry = MapGeometryBuilder.Build(document);

            Assert.Equal(1, geometry.BoxCount);
            Assert.Equal(2, geometry.MeshColliderCount);
            Assert.Equal(2, geometry.TriangleCount);
            Assert.Equal(new[] { 0, 1 }, geometry.MeshColliderTriangleStart);
            Assert.Equal(new[] { 1, 1 }, geometry.MeshColliderTriangleCount);
            Assert.Equal(new[] { 1, 1 }, geometry.MeshColliderMeshIndices);
            Assert.Equal(new byte[] { 12, 12 }, geometry.MeshColliderFlags);
            Assert.Equal(new[] { 0, 1 }, geometry.TriangleColliderIndices);
            Assert.Equal(new[] { 0f, 0f, 0f, 1f, 0f, 0f, 0f, 1f, 0f }, SliceFloats(geometry.TriangleVertices, 0, 9));
            Assert.Equal(new[] { 0f, 0f, 5f, 1f, 0f, 5f, 0f, 1f, 5f }, SliceFloats(geometry.TriangleVertices, 9, 9));
            Assert.Equal(new byte[] { 0, 1, 1 }, geometry.ColliderKinds);
            Assert.Equal(new[] { -1f, -1f, -1f, 0f, 0f, 0f, 0f, 0f, 5f }, geometry.ColliderAabbMin);
            Assert.Equal(new[] { 1f, 1f, 1f, 1f, 1f, 0f, 1f, 1f, 5f }, geometry.ColliderAabbMax);
        }

        [Fact]
        public void Build_InvalidInputAndNonFiniteGeometry_ThrowsClearErrors()
        {
            Assert.Throws<ArgumentNullException>(() => MapGeometryBuilder.Build(null));
            ExpectGeometryError(document => document.BoxColliders[0].WorldMatrix.M00 = float.NaN,
                "BoxCollider #1: NaN/Inf в геометрии");
            ExpectGeometryError(document => document.BoxColliders[0].WorldCenter = new MapVector3(float.NaN, 0f, 0f),
                "BoxCollider #1: NaN/Inf в мировых полях");
            ExpectGeometryError(document => document.MeshColliders[0].MeshIndex = 5,
                "meshIndex 5 вне пула мешей");
            ExpectGeometryError(document => document.Meshes[0].Vertices[0] = float.PositiveInfinity,
                "вершина содержит NaN/Inf");
            ExpectGeometryError(document => document.Meshes[0].Indices[0] = 9,
                "индекс вершины 9 вне 0..2");
            ExpectGeometryError(document => document.Meshes[0].IndexCount = 2,
                "некорректное число индексов");
            ExpectGeometryError(document => document.MeshColliders[0].WorldMatrix.M00 = float.NaN,
                "MeshCollider #1: NaN/Inf в worldMatrix");
        }

        private static void ExpectGeometryError(Action<MapDocument> mutate, string fragment)
        {
            MapDocument document = MapTestSupport.LoadSynthetic(MapFixtureBuilder.CreateValid());
            mutate(document);
            MapTestSupport.ExpectFormatError(() => MapGeometryBuilder.Build(document), fragment, -1);
        }

        private static void AssertFinite(MapCollisionGeometry geometry)
        {
            for (int i = 0; i < geometry.BoxCenters.Length; i++) Assert.True(float.IsFinite(geometry.BoxCenters[i]));
            for (int i = 0; i < geometry.BoxHalfExtents.Length; i++) Assert.True(float.IsFinite(geometry.BoxHalfExtents[i]));
            for (int i = 0; i < geometry.TriangleVertices.Length; i++) Assert.True(float.IsFinite(geometry.TriangleVertices[i]));
            for (int i = 0; i < geometry.ColliderAabbMin.Length; i++) Assert.True(float.IsFinite(geometry.ColliderAabbMin[i]));
            for (int i = 0; i < geometry.ColliderAabbMax.Length; i++) Assert.True(float.IsFinite(geometry.ColliderAabbMax[i]));
        }

        private static float[] SliceFloats(float[] source, int offset, int count)
        {
            float[] result = new float[count];
            Array.Copy(source, offset, result, 0, count);
            return result;
        }

        private static float[] IdentityMatrix()
        {
            return new[]
            {
                1f, 0f, 0f, 0f,
                0f, 1f, 0f, 0f,
                0f, 0f, 1f, 0f,
                0f, 0f, 0f, 1f
            };
        }
    }
}
