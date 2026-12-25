using System.IO;
using Vlbs.Server.Map;

namespace Vlbs.Tests
{
    internal static class MapFixtureWorldWriter
    {
        public static byte[] WriteHierarchy(MapFixtureBuilder builder, MapFixtureStringPool pool)
        {
            return MapFixtureBinary.WriteSection(writer =>
            {
                writer.Write((uint)builder.GameObjects.Count);
                for (int i = 0; i < builder.GameObjects.Count; i++)
                {
                    MapGameObject item = builder.GameObjects[i];
                    writer.Write((uint)item.Id);
                    writer.Write((uint)item.ParentId);
                    writer.Write(item.FileId);
                    writer.Write(item.Layer);
                    pool.Write(writer, item.Name);
                    pool.Write(writer, item.Path);
                    pool.Write(writer, item.Tag);
                    writer.Write((uint)item.Flags);
                    MapFixtureBinary.WriteVector(writer, item.LocalPosition);
                    MapFixtureBinary.WriteQuaternion(writer, item.LocalRotation);
                    MapFixtureBinary.WriteVector(writer, item.LocalScale);
                    MapFixtureBinary.WriteVector(writer, item.WorldPosition);
                    MapFixtureBinary.WriteQuaternion(writer, item.WorldRotation);
                    MapFixtureBinary.WriteVector(writer, item.WorldScale);
                }
            });
        }

        public static byte[] WriteBoxes(MapFixtureBuilder builder, MapFixtureStringPool pool)
        {
            return MapFixtureBinary.WriteSection(writer =>
            {
                writer.Write((uint)builder.BoxColliders.Count);
                for (int i = 0; i < builder.BoxColliders.Count; i++)
                {
                    MapBoxCollider item = builder.BoxColliders[i];
                    writer.Write((uint)item.Id);
                    writer.Write((uint)item.GameObjectId);
                    writer.Write(item.Layer);
                    pool.Write(writer, item.Tag);
                    writer.Write((uint)item.Flags);
                    writer.Write((uint)item.RigidbodyId);
                    pool.Write(writer, item.PhysicMaterial);
                    writer.Write(item.FileId);
                    MapFixtureBinary.WriteVector(writer, item.CenterLocal);
                    MapFixtureBinary.WriteVector(writer, item.SizeLocal);
                    MapFixtureBinary.WriteMatrix(writer, item.WorldMatrix);
                    MapFixtureBinary.WriteVector(writer, item.WorldCenter);
                    MapFixtureBinary.WriteVector(writer, item.WorldHalfExtents);
                    MapFixtureBinary.WriteQuaternion(writer, item.WorldRotation);
                    MapFixtureBinary.WriteVector(writer, item.WorldSize);
                }
            });
        }

        public static byte[] WriteMeshes(MapFixtureBuilder builder, MapFixtureStringPool pool)
        {
            return MapFixtureBinary.WriteSection(writer =>
            {
                writer.Write((uint)builder.Meshes.Count);
                for (int i = 0; i < builder.Meshes.Count; i++)
                {
                    MapMesh item = builder.Meshes[i];
                    writer.Write((uint)item.MeshIndex);
                    pool.Write(writer, item.Guid);
                    pool.Write(writer, item.Name);
                    writer.Write(item.Flags);
                    writer.Write((uint)item.VertexCount);
                    writer.Write((uint)item.IndexCount);
                    writer.Write((uint)item.SubMeshCount);
                    MapFixtureBinary.WriteVector(writer, item.BoundsMin);
                    MapFixtureBinary.WriteVector(writer, item.BoundsMax);
                    for (int v = 0; v < item.Vertices.Length; v++)
                    {
                        writer.Write(item.Vertices[v]);
                    }
                    for (int v = 0; v < item.Indices.Length; v++)
                    {
                        writer.Write(item.Indices[v]);
                    }
                }
            });
        }

        public static byte[] WriteMeshColliders(MapFixtureBuilder builder, MapFixtureStringPool pool)
        {
            return MapFixtureBinary.WriteSection(writer =>
            {
                writer.Write((uint)builder.MeshColliders.Count);
                for (int i = 0; i < builder.MeshColliders.Count; i++)
                {
                    MapMeshCollider item = builder.MeshColliders[i];
                    writer.Write((uint)item.Id);
                    writer.Write((uint)item.GameObjectId);
                    writer.Write((uint)item.MeshIndex);
                    writer.Write(item.Layer);
                    pool.Write(writer, item.Tag);
                    writer.Write((uint)item.Flags);
                    writer.Write((uint)item.RigidbodyId);
                    pool.Write(writer, item.PhysicMaterial);
                    writer.Write(item.FileId);
                    MapFixtureBinary.WriteMatrix(writer, item.WorldMatrix);
                }
            });
        }

        public static byte[] WriteRigidbodies(MapFixtureBuilder builder)
        {
            return MapFixtureBinary.WriteSection(writer =>
            {
                writer.Write((uint)builder.Rigidbodies.Count);
                for (int i = 0; i < builder.Rigidbodies.Count; i++)
                {
                    MapRigidbody item = builder.Rigidbodies[i];
                    writer.Write((uint)item.Id);
                    writer.Write((uint)item.GameObjectId);
                    writer.Write(item.Layer);
                    writer.Write((uint)item.Flags);
                    writer.Write(item.FileId);
                    writer.Write(item.Mass);
                    writer.Write(item.Drag);
                    writer.Write(item.AngularDrag);
                    writer.Write((byte)(item.UseGravity ? 1 : 0));
                    writer.Write((byte)(item.IsKinematic ? 1 : 0));
                    writer.Write((byte)0);
                    writer.Write((byte)0);
                    writer.Write(item.Constraints);
                    writer.Write(item.Interpolation);
                    writer.Write(item.CollisionDetection);
                }
            });
        }
    }
}
