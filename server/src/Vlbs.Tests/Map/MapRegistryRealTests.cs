using System;
using System.Collections.Generic;
using System.IO;
using Vlbs.Server.Map;
using Xunit;

namespace Vlbs.Tests
{
    public class MapRegistryRealTests
    {
        [Fact]
        public void Registry_RealRepo_SharedLookupCacheAndLoadAllWork()
        {
            string mapsDirectory = MapRealSupport.MapsDirectory;
            MapRegistry registry = MapRegistry.Shared;
            Assert.Same(registry, MapRegistry.Shared);
            Assert.Equal(MapRealSupport.BaselineMaps, registry.Count);
            Assert.Equal(Path.GetFullPath(mapsDirectory), registry.MapsDirectory);
            MapRealSupport.AssertBaselineCounts(registry.Manifest.Totals);

            MapManifestEntry dust = MapRealSupport.RequireMap(registry.Manifest, "Dust");
            MapDocument byId = registry.GetById(dust.Id);
            Assert.Same(byId, registry.Get("Dust"));
            Assert.Same(byId, registry.Get(dust.Id));
            Assert.Equal("Dust", byId.SceneName);
            Assert.True(registry.Contains(dust.Id));
            Assert.True(registry.Contains(dust.Name));

            MapCollisionGeometry geometry = registry.GetGeometry(dust.Id);
            Assert.Same(geometry, registry.GetGeometry("Dust"));
            Assert.Equal("Dust", geometry.SceneName);
            Assert.Equal(byId.Statistics.BoxColliders, geometry.BoxCount);
            Assert.Equal(byId.Statistics.MeshColliders, geometry.MeshColliderCount);

            IReadOnlyList<MapDocument> all = registry.LoadAll();
            Assert.Equal(MapRealSupport.BaselineMaps, all.Count);
            for (int i = 0; i < registry.Manifest.Maps.Count; i++)
            {
                Assert.Equal(registry.Manifest.Maps[i].Name, all[i].SceneName);
                Assert.Same(all[i], registry.GetById(registry.Manifest.Maps[i].Id));
            }
        }

        [Fact]
        public void Registry_RealMaps_AllDocumentsAndGeometryAreConsistent()
        {
            MapRegistry registry = MapRegistry.Shared;
            IReadOnlyList<MapDocument> documents = registry.LoadAll();
            IReadOnlyList<MapManifestEntry> entries = registry.Manifest.Maps;
            Assert.Equal(MapRealSupport.BaselineMaps, entries.Count);
            Assert.Equal(entries.Count, documents.Count);
            int totalMissing = 0;

            for (int i = 0; i < entries.Count; i++)
            {
                MapManifestEntry entry = entries[i];
                MapDocument document = documents[i];
                Assert.Equal(entry.Id, registry.Manifest.Maps[i].Id);
                Assert.Equal(entry.Name, document.SceneName);
                Assert.Same(document, registry.GetById(entry.Id));
                MapCollisionGeometry geometry = registry.GetGeometry(entry.Id);
                Assert.Same(geometry, registry.GetGeometry(entry.Name));
                Assert.Equal(entry.Name, geometry.SceneName);
                AssertGeometryLengths(document, geometry);
                AssertBoxColliders(document, geometry);
                AssertMeshColliders(document, geometry, ref totalMissing);
                AssertColliderBounds(geometry);
            }
            Assert.Equal(2, totalMissing);
        }

        private static void AssertGeometryLengths(MapDocument document, MapCollisionGeometry geometry)
        {
            int boxes = geometry.BoxCount;
            int meshes = geometry.MeshColliderCount;
            Assert.Equal(document.Statistics.BoxColliders, boxes);
            Assert.Equal(document.BoxColliders.Length, boxes);
            Assert.Equal(boxes * 3, geometry.BoxCenters.Length);
            Assert.Equal(boxes * 3, geometry.BoxHalfExtents.Length);
            Assert.Equal(boxes * 4, geometry.BoxRotations.Length);
            Assert.Equal(boxes * 16, geometry.BoxWorldMatrices.Length);
            Assert.Equal(boxes, geometry.BoxLayers.Length);
            Assert.Equal(boxes, geometry.BoxGameObjectIds.Length);
            Assert.Equal(boxes, geometry.BoxRigidbodyIds.Length);
            Assert.Equal(boxes, geometry.BoxFlags.Length);

            Assert.Equal(document.Statistics.MeshColliders, meshes);
            Assert.Equal(document.MeshColliders.Length, meshes);
            Assert.Equal(meshes, geometry.MeshColliderLayers.Length);
            Assert.Equal(meshes, geometry.MeshColliderGameObjectIds.Length);
            Assert.Equal(meshes, geometry.MeshColliderRigidbodyIds.Length);
            Assert.Equal(meshes, geometry.MeshColliderMeshIndices.Length);
            Assert.Equal(meshes, geometry.MeshColliderFlags.Length);
            Assert.Equal(meshes, geometry.MeshColliderTriangleStart.Length);
            Assert.Equal(meshes, geometry.MeshColliderTriangleCount.Length);

            Assert.Equal(boxes + meshes, geometry.ColliderCount);
            Assert.Equal(geometry.ColliderCount, geometry.ColliderKinds.Length);
            Assert.Equal(geometry.ColliderCount * 3, geometry.ColliderAabbMin.Length);
            Assert.Equal(geometry.ColliderCount * 3, geometry.ColliderAabbMax.Length);
            Assert.Equal(document.Statistics.Triangles, geometry.TriangleCount);
            Assert.Equal(geometry.TriangleCount * 9, geometry.TriangleVertices.Length);
            Assert.Equal(geometry.TriangleCount, geometry.TriangleColliderIndices.Length);
        }

        private static void AssertBoxColliders(MapDocument document, MapCollisionGeometry geometry)
        {
            for (int i = 0; i < geometry.BoxCount; i++)
            {
                MapBoxCollider box = document.BoxColliders[i];
                Assert.Equal(box.Layer, geometry.BoxLayers[i]);
                Assert.Equal(box.GameObjectId, geometry.BoxGameObjectIds[i]);
                Assert.Equal(box.RigidbodyId, geometry.BoxRigidbodyIds[i]);
                Assert.Equal((byte)box.Flags, geometry.BoxFlags[i]);
                Assert.Equal(box.WorldCenter.X, geometry.BoxCenters[i * 3]);
                Assert.Equal(box.WorldCenter.Y, geometry.BoxCenters[i * 3 + 1]);
                Assert.Equal(box.WorldCenter.Z, geometry.BoxCenters[i * 3 + 2]);
                Assert.Equal(box.WorldHalfExtents.X, geometry.BoxHalfExtents[i * 3]);
                Assert.Equal(box.WorldHalfExtents.Y, geometry.BoxHalfExtents[i * 3 + 1]);
                Assert.Equal(box.WorldHalfExtents.Z, geometry.BoxHalfExtents[i * 3 + 2]);
                Assert.Equal(box.WorldRotation.X, geometry.BoxRotations[i * 4]);
                Assert.Equal(box.WorldRotation.Y, geometry.BoxRotations[i * 4 + 1]);
                Assert.Equal(box.WorldRotation.Z, geometry.BoxRotations[i * 4 + 2]);
                Assert.Equal(box.WorldRotation.W, geometry.BoxRotations[i * 4 + 3]);
                Assert.Equal(box.WorldMatrix.M00, geometry.BoxWorldMatrices[i * 16]);
                Assert.Equal(box.WorldMatrix.M33, geometry.BoxWorldMatrices[i * 16 + 15]);
            }
            MapRealSupport.AssertFinite(geometry.BoxCenters);
            MapRealSupport.AssertFinite(geometry.BoxHalfExtents);
            MapRealSupport.AssertFinite(geometry.BoxRotations);
            MapRealSupport.AssertFinite(geometry.BoxWorldMatrices);
        }

        private static void AssertMeshColliders(MapDocument document, MapCollisionGeometry geometry, ref int totalMissing)
        {
            int triangleOffset = 0;
            for (int i = 0; i < geometry.MeshColliderCount; i++)
            {
                MapMeshCollider collider = document.MeshColliders[i];
                Assert.Equal(collider.Layer, geometry.MeshColliderLayers[i]);
                Assert.Equal(collider.GameObjectId, geometry.MeshColliderGameObjectIds[i]);
                Assert.Equal(collider.RigidbodyId, geometry.MeshColliderRigidbodyIds[i]);
                Assert.Equal(collider.MeshIndex, geometry.MeshColliderMeshIndices[i]);
                Assert.Equal((byte)collider.Flags, geometry.MeshColliderFlags[i]);
                Assert.Equal(triangleOffset, geometry.MeshColliderTriangleStart[i]);
                int triangleCount = geometry.MeshColliderTriangleCount[i];
                if (collider.MissingMesh)
                {
                    Assert.Equal(0, triangleCount);
                    Assert.Equal(0, collider.MeshIndex);
                    totalMissing++;
                }
                else
                {
                    MapMesh mesh = document.FindMesh(collider.MeshIndex);
                    Assert.NotNull(mesh);
                    Assert.Equal(mesh.TriangleCount, triangleCount);
                    Assert.True(triangleCount > 0);
                }
                for (int t = 0; t < triangleCount; t++)
                {
                    Assert.Equal(i, geometry.TriangleColliderIndices[triangleOffset + t]);
                }
                triangleOffset += triangleCount;
            }
            Assert.Equal(geometry.TriangleCount, triangleOffset);
            MapRealSupport.AssertFinite(geometry.TriangleVertices);
        }

        private static void AssertColliderBounds(MapCollisionGeometry geometry)
        {
            Assert.True(geometry.BoundsMin.IsFinite);
            Assert.True(geometry.BoundsMax.IsFinite);
            Assert.True(geometry.BoundsMin.X <= geometry.BoundsMax.X);
            Assert.True(geometry.BoundsMin.Y <= geometry.BoundsMax.Y);
            Assert.True(geometry.BoundsMin.Z <= geometry.BoundsMax.Z);
            MapRealSupport.AssertFinite(geometry.ColliderAabbMin);
            MapRealSupport.AssertFinite(geometry.ColliderAabbMax);
            for (int i = 0; i < geometry.ColliderCount; i++)
            {
                byte expectedKind = i < geometry.BoxCount
                    ? MapGeometryBuilder.ColliderKindBox
                    : MapGeometryBuilder.ColliderKindMesh;
                Assert.Equal(expectedKind, geometry.ColliderKinds[i]);
                int offset = i * 3;
                Assert.True(geometry.ColliderAabbMin[offset] <= geometry.ColliderAabbMax[offset]);
                Assert.True(geometry.ColliderAabbMin[offset + 1] <= geometry.ColliderAabbMax[offset + 1]);
                Assert.True(geometry.ColliderAabbMin[offset + 2] <= geometry.ColliderAabbMax[offset + 2]);
                Assert.True(geometry.ColliderAabbMin[offset] >= geometry.BoundsMin.X);
                Assert.True(geometry.ColliderAabbMin[offset + 1] >= geometry.BoundsMin.Y);
                Assert.True(geometry.ColliderAabbMin[offset + 2] >= geometry.BoundsMin.Z);
                Assert.True(geometry.ColliderAabbMax[offset] <= geometry.BoundsMax.X);
                Assert.True(geometry.ColliderAabbMax[offset + 1] <= geometry.BoundsMax.Y);
                Assert.True(geometry.ColliderAabbMax[offset + 2] <= geometry.BoundsMax.Z);
            }
        }
    }
}
