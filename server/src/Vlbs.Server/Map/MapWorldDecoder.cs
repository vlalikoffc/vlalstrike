using System;
using System.Collections.Generic;

namespace Vlbs.Server.Map
{
    internal static class MapWorldDecoder
    {
        public static void Decode(
            MapDocument document,
            byte[] payload,
            string[] strings,
            Dictionary<string, MapSection> sections,
            string path)
        {
            document.GameObjects = ReadHierarchy(payload, sections["HIER"], strings, path);
            document.BoxColliders = ReadBoxColliders(payload, sections["BOX "], strings, path);
            document.Meshes = ReadMeshPool(payload, sections["MPOO"], strings, path);
            document.MeshColliders = ReadMeshColliders(payload, sections["MESH"], strings, path);
            document.Rigidbodies = ReadRigidbodies(payload, sections["RB  "], path);
        }

        private static MapGameObject[] ReadHierarchy(
            byte[] payload, MapSection section, string[] strings, string path)
        {
            MapBinaryReader reader = MapSectionDecoder.Open(payload, section, path);
            int count = MapSectionDecoder.ReadCount(reader, MapLimits.MaxGameObjects, "GameObject");
            MapSectionDecoder.RequireMinimumBytes(reader, count, 112, "GameObject");
            MapGameObject[] result = new MapGameObject[count];
            for (int i = 0; i < count; i++)
            {
                MapGameObject item = new MapGameObject();
                item.Id = (int)reader.ReadUInt32();
                item.ParentId = (int)reader.ReadUInt32();
                item.FileId = reader.ReadUInt32();
                item.Layer = reader.ReadInt32();
                item.Name = MapFieldReader.ReadString(reader, strings);
                item.Path = MapFieldReader.ReadString(reader, strings);
                item.Tag = MapFieldReader.ReadString(reader, strings);
                item.Flags = (MapHierarchyFlags)reader.ReadUInt32();
                item.LocalPosition = MapSectionDecoder.ReadVector3(reader);
                item.LocalRotation = MapSectionDecoder.ReadQuaternion(reader);
                item.LocalScale = MapSectionDecoder.ReadVector3(reader);
                item.WorldPosition = MapSectionDecoder.ReadVector3(reader);
                item.WorldRotation = MapSectionDecoder.ReadQuaternion(reader);
                item.WorldScale = MapSectionDecoder.ReadVector3(reader);
                result[i] = item;
            }
            reader.RequireFinished("HIER");
            return result;
        }

        private static MapBoxCollider[] ReadBoxColliders(
            byte[] payload, MapSection section, string[] strings, string path)
        {
            MapBinaryReader reader = MapSectionDecoder.Open(payload, section, path);
            int count = MapSectionDecoder.ReadCount(reader, MapLimits.MaxBoxColliders, "BoxCollider");
            MapSectionDecoder.RequireMinimumBytes(reader, count, 172, "BoxCollider");
            MapBoxCollider[] result = new MapBoxCollider[count];
            for (int i = 0; i < count; i++)
            {
                MapBoxCollider item = new MapBoxCollider();
                item.Id = (int)reader.ReadUInt32();
                item.GameObjectId = (int)reader.ReadUInt32();
                item.Layer = reader.ReadInt32();
                item.Tag = MapFieldReader.ReadString(reader, strings);
                item.Flags = (MapBoxFlags)reader.ReadUInt32();
                item.RigidbodyId = (int)reader.ReadUInt32();
                item.PhysicMaterial = MapFieldReader.ReadString(reader, strings);
                item.FileId = reader.ReadUInt32();
                item.CenterLocal = MapSectionDecoder.ReadVector3(reader);
                item.SizeLocal = MapSectionDecoder.ReadVector3(reader);
                item.WorldMatrix = MapSectionDecoder.ReadMatrix4x4(reader);
                item.WorldCenter = MapSectionDecoder.ReadVector3(reader);
                item.WorldHalfExtents = MapSectionDecoder.ReadVector3(reader);
                item.WorldRotation = MapSectionDecoder.ReadQuaternion(reader);
                item.WorldSize = MapSectionDecoder.ReadVector3(reader);
                result[i] = item;
            }
            reader.RequireFinished("BOX ");
            return result;
        }

        private static MapMesh[] ReadMeshPool(
            byte[] payload, MapSection section, string[] strings, string path)
        {
            MapBinaryReader reader = MapSectionDecoder.Open(payload, section, path);
            int count = MapSectionDecoder.ReadCount(reader, MapLimits.MaxMeshes, "мешей");
            MapSectionDecoder.RequireMinimumBytes(reader, count, 48, "мешей");
            MapMesh[] result = new MapMesh[count];
            for (int i = 0; i < count; i++)
            {
                MapMesh item = new MapMesh();
                item.MeshIndex = (int)reader.ReadUInt32();
                item.Guid = MapFieldReader.ReadString(reader, strings);
                item.Name = MapFieldReader.ReadString(reader, strings);
                item.Flags = reader.ReadUInt32();
                item.VertexCount = MapSectionDecoder.ReadCount(reader, MapLimits.MaxMeshVertices, "вершин меша");
                item.IndexCount = MapSectionDecoder.ReadCount(reader, MapLimits.MaxMeshIndices, "индексов меша");
                item.SubMeshCount = MapSectionDecoder.ReadCount(reader, MapLimits.MaxMeshes, "сабмешей меша");
                item.BoundsMin = MapSectionDecoder.ReadVector3(reader);
                item.BoundsMax = MapSectionDecoder.ReadVector3(reader);
                long bytesNeeded = (long)item.VertexCount * 3 * sizeof(float)
                    + (long)item.IndexCount * sizeof(int);
                if (bytesNeeded > reader.Remaining)
                {
                    throw reader.Error("меш " + item.MeshIndex + " объявляет " + bytesNeeded
                        + " байт геометрии, а в секции осталось " + reader.Remaining);
                }
                float[] vertices = new float[item.VertexCount * 3];
                for (int v = 0; v < vertices.Length; v++)
                {
                    vertices[v] = reader.ReadSingle();
                }
                int[] indices = new int[item.IndexCount];
                for (int v = 0; v < indices.Length; v++)
                {
                    indices[v] = reader.ReadInt32();
                }
                item.Vertices = vertices;
                item.Indices = indices;
                result[i] = item;
            }
            reader.RequireFinished("MPOO");
            return result;
        }

        private static MapMeshCollider[] ReadMeshColliders(
            byte[] payload, MapSection section, string[] strings, string path)
        {
            MapBinaryReader reader = MapSectionDecoder.Open(payload, section, path);
            int count = MapSectionDecoder.ReadCount(reader, MapLimits.MaxMeshColliders, "MeshCollider");
            MapSectionDecoder.RequireMinimumBytes(reader, count, 100, "MeshCollider");
            MapMeshCollider[] result = new MapMeshCollider[count];
            for (int i = 0; i < count; i++)
            {
                MapMeshCollider item = new MapMeshCollider();
                item.Id = (int)reader.ReadUInt32();
                item.GameObjectId = (int)reader.ReadUInt32();
                item.MeshIndex = (int)reader.ReadUInt32();
                item.Layer = reader.ReadInt32();
                item.Tag = MapFieldReader.ReadString(reader, strings);
                item.Flags = (MapMeshColliderFlags)reader.ReadUInt32();
                item.RigidbodyId = (int)reader.ReadUInt32();
                item.PhysicMaterial = MapFieldReader.ReadString(reader, strings);
                item.FileId = reader.ReadUInt32();
                item.WorldMatrix = MapSectionDecoder.ReadMatrix4x4(reader);
                result[i] = item;
            }
            reader.RequireFinished("MESH");
            return result;
        }

        private static MapRigidbody[] ReadRigidbodies(byte[] payload, MapSection section, string path)
        {
            MapBinaryReader reader = MapSectionDecoder.Open(payload, section, path);
            int count = MapSectionDecoder.ReadCount(reader, MapLimits.MaxRigidbodies, "Rigidbody");
            MapSectionDecoder.RequireMinimumBytes(reader, count, 48, "Rigidbody");
            MapRigidbody[] result = new MapRigidbody[count];
            for (int i = 0; i < count; i++)
            {
                MapRigidbody item = new MapRigidbody();
                item.Id = (int)reader.ReadUInt32();
                item.GameObjectId = (int)reader.ReadUInt32();
                item.Layer = reader.ReadInt32();
                item.Flags = (MapRigidbodyFlags)reader.ReadUInt32();
                item.FileId = reader.ReadUInt32();
                item.Mass = reader.ReadSingle();
                item.Drag = reader.ReadSingle();
                item.AngularDrag = reader.ReadSingle();
                item.UseGravity = reader.ReadBool();
                item.IsKinematic = reader.ReadBool();
                reader.RequireZeroBytes(2, "RB.pad");
                item.Constraints = reader.ReadUInt32();
                item.Interpolation = reader.ReadUInt32();
                item.CollisionDetection = reader.ReadUInt32();
                result[i] = item;
            }
            reader.RequireFinished("RB  ");
            return result;
        }
    }
}
