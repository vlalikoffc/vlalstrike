using System;
using System.IO;
using System.IO.Compression;
using System.Text;
using UnityEngine;

public sealed class MapEncodedFile
{
    public byte[] Bytes;
    public string FileSha256;
    public string SceneSha256;
    public string PayloadSha256;
}

public static class MapBinaryEncoder
{
    private static readonly string[] Tags =
    {
        "STR ", "HIER", "BOX ", "MESH", "MPOO", "RB  ", "SCRP", "MODE", "SPWN", "EVNT", "META"
    };

    public static MapEncodedFile Encode(MapSceneBuild build, string projectRoot, string metaJson)
    {
        string sceneFile = Path.Combine(projectRoot, build.ScenePath.Replace('/', Path.DirectorySeparatorChar));
        byte[] sceneBytes = File.ReadAllBytes(sceneFile);
        byte[] sceneHash = MapSha256.Hash(sceneBytes);
        MapStringPool pool = new MapStringPool();
        byte[][] bodies = new byte[Tags.Length][];
        bodies[1] = EncodeHierarchy(build, pool);
        bodies[2] = EncodeBoxes(build, pool);
        bodies[3] = EncodeMeshColliders(build, pool);
        bodies[4] = EncodeMeshPool(build, pool);
        bodies[5] = EncodeRigidbodies(build);
        bodies[6] = EncodeComponents(build, pool);
        bodies[7] = EncodeModeObjects(build, pool);
        bodies[8] = EncodeSpawns(build);
        bodies[9] = EncodeEvents(build, pool);
        bodies[10] = Encoding.UTF8.GetBytes(metaJson);
        bodies[0] = EncodeStrings(pool);
        byte[] payload = AssembleSections(bodies);
        byte[] payloadHash = MapSha256.Hash(payload);
        byte[] compressed = Compress(payload);
        MapEncodedFile result = new MapEncodedFile();
        result.Bytes = BuildFile(sceneHash, payloadHash, payload.Length, compressed);
        result.SceneSha256 = ToHex(sceneHash);
        result.PayloadSha256 = ToHex(payloadHash);
        result.FileSha256 = ToHex(MapSha256.Hash(result.Bytes));
        return result;
    }

    private static byte[] EncodeStrings(MapStringPool pool)
    {
        MapBuf buf = new MapBuf(4096);
        pool.Write(buf);
        return buf.ToArray();
    }

    private static byte[] EncodeHierarchy(MapSceneBuild build, MapStringPool pool)
    {
        MapBuf buf = new MapBuf(1024);
        buf.WriteU32((uint)build.Hierarchy.Count);
        for (int i = 0; i < build.Hierarchy.Count; i++)
        {
            MapHierarchyData item = build.Hierarchy[i];
            buf.WriteU32((uint)item.Id);
            buf.WriteU32((uint)item.ParentId);
            buf.WriteU32(item.FileId);
            buf.WriteU32((uint)item.Layer);
            buf.WriteU32((uint)pool.Intern(item.Name));
            buf.WriteU32((uint)pool.Intern(item.Path));
            buf.WriteU32((uint)pool.Intern(item.Tag));
            buf.WriteU32(item.Flags);
            buf.WriteVector3(item.LocalPos);
            buf.WriteQuaternion(item.LocalRot);
            buf.WriteVector3(item.LocalScale);
            buf.WriteVector3(item.WorldPos);
            buf.WriteQuaternion(item.WorldRot);
            buf.WriteVector3(item.WorldScale);
        }
        return buf.ToArray();
    }

    private static byte[] EncodeBoxes(MapSceneBuild build, MapStringPool pool)
    {
        MapBuf buf = new MapBuf(1024);
        buf.WriteU32((uint)build.Boxes.Count);
        for (int i = 0; i < build.Boxes.Count; i++)
        {
            MapBoxData item = build.Boxes[i];
            buf.WriteU32((uint)item.Id);
            buf.WriteU32((uint)item.GameObjectId);
            buf.WriteU32((uint)item.Layer);
            buf.WriteU32((uint)pool.Intern(item.Tag));
            buf.WriteU32(item.Flags);
            buf.WriteU32((uint)item.RigidbodyId);
            buf.WriteU32((uint)pool.Intern(item.PhysicMaterial));
            buf.WriteU32(item.FileId);
            buf.WriteVector3(item.CenterLocal);
            buf.WriteVector3(item.SizeLocal);
            buf.WriteMatrix(item.WorldMatrix);
            buf.WriteVector3(item.WorldCenter);
            buf.WriteVector3(item.WorldHalfExtents);
            buf.WriteQuaternion(item.WorldRotation);
            buf.WriteVector3(item.WorldSize);
        }
        return buf.ToArray();
    }

    private static byte[] EncodeMeshPool(MapSceneBuild build, MapStringPool pool)
    {
        MapBuf buf = new MapBuf(1024);
        buf.WriteU32((uint)build.Meshes.Count);
        for (int i = 0; i < build.Meshes.Count; i++)
        {
            MapMeshData mesh = build.Meshes[i];
            buf.WriteU32((uint)mesh.MeshIndex);
            buf.WriteU32((uint)pool.Intern(mesh.Guid));
            buf.WriteU32((uint)pool.Intern(mesh.Name));
            buf.WriteU32(mesh.Flags);
            buf.WriteU32((uint)mesh.VertexCount);
            buf.WriteU32((uint)mesh.IndexCount);
            buf.WriteU32((uint)mesh.SubMeshCount);
            buf.WriteVector3(mesh.BoundsMin);
            buf.WriteVector3(mesh.BoundsMax);
            for (int v = 0; v < mesh.Vertices.Length; v++)
            {
                buf.WriteF32(mesh.Vertices[v]);
            }
            for (int t = 0; t < mesh.Indices.Length; t++)
            {
                buf.WriteI32(mesh.Indices[t]);
            }
        }
        return buf.ToArray();
    }

    private static byte[] EncodeMeshColliders(MapSceneBuild build, MapStringPool pool)
    {
        MapBuf buf = new MapBuf(1024);
        buf.WriteU32((uint)build.MeshColliders.Count);
        for (int i = 0; i < build.MeshColliders.Count; i++)
        {
            MapMeshColliderData item = build.MeshColliders[i];
            buf.WriteU32((uint)item.Id);
            buf.WriteU32((uint)item.GameObjectId);
            buf.WriteU32((uint)item.MeshIndex);
            buf.WriteU32((uint)item.Layer);
            buf.WriteU32((uint)pool.Intern(item.Tag));
            buf.WriteU32(item.Flags);
            buf.WriteU32((uint)item.RigidbodyId);
            buf.WriteU32((uint)pool.Intern(item.PhysicMaterial));
            buf.WriteU32(item.FileId);
            buf.WriteMatrix(item.WorldMatrix);
        }
        return buf.ToArray();
    }

    private static byte[] EncodeRigidbodies(MapSceneBuild build)
    {
        MapBuf buf = new MapBuf(256);
        buf.WriteU32((uint)build.Rigidbodies.Count);
        for (int i = 0; i < build.Rigidbodies.Count; i++)
        {
            MapRigidbodyData item = build.Rigidbodies[i];
            buf.WriteU32((uint)item.Id);
            buf.WriteU32((uint)item.GameObjectId);
            buf.WriteU32((uint)item.Layer);
            buf.WriteU32(item.Flags);
            buf.WriteU32(item.FileId);
            buf.WriteF32(item.Mass);
            buf.WriteF32(item.Drag);
            buf.WriteF32(item.AngularDrag);
            buf.WriteBool(item.UseGravity);
            buf.WriteBool(item.IsKinematic);
            buf.WriteByte(0);
            buf.WriteByte(0);
            buf.WriteU32(item.Constraints);
            buf.WriteU32(item.Interpolation);
            buf.WriteU32(item.CollisionDetection);
        }
        return buf.ToArray();
    }

    private static byte[] EncodeComponents(MapSceneBuild build, MapStringPool pool)
    {
        MapBuf buf = new MapBuf(4096);
        buf.WriteU32((uint)build.Components.Count);
        for (int i = 0; i < build.Components.Count; i++)
        {
            MapComponentData item = build.Components[i];
            MapBuf blobBuf = new MapBuf(256);
            MapTlvWriter.WriteComponentFields(blobBuf, item.Fields, pool);
            byte[] blob = blobBuf.ToArray();
            item.FieldBlob = blob;
            if (blob.Length > 4 * 1024 * 1024)
            {
                throw new InvalidOperationException("SCRP#" + item.Id + ": fieldBlob больше 4 МБ");
            }
            buf.WriteU32((uint)item.Id);
            buf.WriteU32((uint)item.GameObjectId);
            buf.WriteU32((uint)pool.Intern(item.ClassName));
            buf.WriteU32((uint)pool.Intern(item.ScriptGuid));
            buf.WriteU32(item.FileId);
            buf.WriteU32(item.Flags);
            buf.WriteU32((uint)blob.Length);
            buf.WriteBytes(blob);
        }
        return buf.ToArray();
    }

    private static byte[] EncodeModeObjects(MapSceneBuild build, MapStringPool pool)
    {
        MapBuf buf = new MapBuf(256);
        buf.WriteU32((uint)build.ModeObjects.Count);
        for (int i = 0; i < build.ModeObjects.Count; i++)
        {
            MapModeObjectData item = build.ModeObjects[i];
            buf.WriteU32((uint)item.Id);
            buf.WriteU32((uint)item.ScriptId);
            buf.WriteU32((uint)item.GameObjectId);
            buf.WriteU32((uint)item.Kind);
            buf.WriteU32(item.RequiredModeMask);
            buf.WriteU32(item.Flags);
            buf.WriteU32((uint)item.ChildGoIds.Count);
            for (int c = 0; c < item.ChildGoIds.Count; c++)
            {
                buf.WriteU32((uint)item.ChildGoIds[c]);
            }
            buf.WriteU32((uint)item.References.Count);
            for (int r = 0; r < item.References.Count; r++)
            {
                buf.WriteU32((uint)pool.Intern(item.References[r].FieldName));
                MapTlvWriter.WriteRef(buf, item.References[r].Ref, pool);
            }
        }
        return buf.ToArray();
    }

    private static byte[] EncodeSpawns(MapSceneBuild build)
    {
        MapBuf buf = new MapBuf(512);
        buf.WriteU32((uint)build.SpawnManagers.Count);
        for (int i = 0; i < build.SpawnManagers.Count; i++)
        {
            MapSpawnManagerData manager = build.SpawnManagers[i];
            buf.WriteU32((uint)manager.ScriptId);
            buf.WriteU32((uint)manager.GameObjectId);
            buf.WriteU32((uint)manager.BluePointId);
            buf.WriteU32((uint)manager.RedPointId);
            buf.WriteU32((uint)manager.StaticPointId);
            buf.WriteU32((uint)manager.RandomPointIds.Count);
            for (int r = 0; r < manager.RandomPointIds.Count; r++)
            {
                buf.WriteU32((uint)manager.RandomPointIds[r]);
            }
        }
        buf.WriteU32((uint)build.SpawnPoints.Count);
        for (int i = 0; i < build.SpawnPoints.Count; i++)
        {
            MapSpawnPointData point = build.SpawnPoints[i];
            buf.WriteU32((uint)point.Id);
            buf.WriteU32((uint)point.ScriptId);
            buf.WriteU32((uint)point.GameObjectId);
            buf.WriteU32((uint)point.Role);
            buf.WriteU32((uint)point.RandomIndex);
            buf.WriteU32(point.Flags);
            buf.WriteVector3(point.WorldPos);
            buf.WriteQuaternion(point.WorldRot);
            buf.WriteVector3(point.EulerAngles);
            buf.WriteVector3(point.LocalScale);
        }
        return buf.ToArray();
    }

    private static byte[] EncodeEvents(MapSceneBuild build, MapStringPool pool)
    {
        MapBuf buf = new MapBuf(1024);
        buf.WriteU32((uint)build.EventCalls.Count);
        for (int i = 0; i < build.EventCalls.Count; i++)
        {
            MapEventCallData item = build.EventCalls[i];
            buf.WriteU32((uint)item.OwnerScriptId);
            buf.WriteU32((uint)pool.Intern(item.FieldName));
            buf.WriteU32(item.EventArrayIndex);
            buf.WriteU32(item.CallIndex);
            MapTlvWriter.WriteCall(buf, item.Call, pool);
        }
        return buf.ToArray();
    }

    private static byte[] AssembleSections(byte[][] bodies)
    {
        uint[] offsets = new uint[bodies.Length];
        uint[] lengths = new uint[bodies.Length];
        uint current = 272;
        for (int i = 0; i < bodies.Length; i++)
        {
            offsets[i] = current;
            lengths[i] = (uint)bodies[i].Length;
            current = Align8(current + lengths[i]);
        }
        MapBuf payload = new MapBuf((int)current);
        payload.WriteU32((uint)bodies.Length);
        for (int i = 0; i < bodies.Length; i++)
        {
            payload.WriteAscii4(Tags[i]);
            payload.WriteU32(1);
            payload.WriteU64(offsets[i]);
            payload.WriteU64(lengths[i]);
        }
        while (payload.Length < 272)
        {
            payload.WriteByte(0);
        }
        for (int i = 0; i < bodies.Length; i++)
        {
            while (payload.Length < offsets[i])
            {
                payload.WriteByte(0);
            }
            payload.WriteBytes(bodies[i]);
        }
        payload.Align8();
        if (payload.Length != current)
        {
            throw new InvalidOperationException("Сборка секций дала неверный размер: " + payload.Length + " вместо " + current);
        }
        return payload.ToArray();
    }

    private static byte[] Compress(byte[] payload)
    {
        using (MemoryStream output = new MemoryStream())
        {
            using (DeflateStream deflate = new DeflateStream(output, System.IO.Compression.CompressionLevel.Optimal, true))
            {
                deflate.Write(payload, 0, payload.Length);
            }
            return output.ToArray();
        }
    }

    private static byte[] BuildFile(byte[] sceneHash, byte[] payloadHash, int payloadSize, byte[] compressed)
    {
        MapBuf header = new MapBuf(128);
        header.WriteBytes(Encoding.ASCII.GetBytes("BSMAP001"));
        header.WriteU32(1);
        byte[] gameVersion = new byte[8];
        Encoding.ASCII.GetBytes("6.1.4", 0, 5, gameVersion, 0);
        header.WriteBytes(gameVersion);
        header.WriteU32(1);
        header.WriteU32((uint)payloadSize);
        header.WriteU32((uint)compressed.Length);
        header.WriteU64((ulong)(128 + compressed.Length));
        header.WriteBytes(sceneHash);
        header.WriteBytes(payloadHash);
        for (int i = 0; i < 24; i++)
        {
            header.WriteByte(0);
        }
        byte[] headerBytes = header.ToArray();
        if (headerBytes.Length != 128)
        {
            throw new InvalidOperationException("Заголовок BSMAP001 не 128 байт: " + headerBytes.Length);
        }
        byte[] file = new byte[128 + compressed.Length];
        Buffer.BlockCopy(headerBytes, 0, file, 0, 128);
        Buffer.BlockCopy(compressed, 0, file, 128, compressed.Length);
        return file;
    }


    private static string ToHex(byte[] bytes)
    {
        StringBuilder builder = new StringBuilder(bytes.Length * 2);
        for (int i = 0; i < bytes.Length; i++)
        {
            builder.Append(bytes[i].ToString("x2"));
        }
        return builder.ToString();
    }

    private static uint Align8(uint value)
    {
        return (value + 7u) & ~7u;
    }
}
