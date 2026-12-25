using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Vlbs.Tests
{
    internal static class MapFixtureWriter
    {
        private static readonly string[] KnownTags =
        {
            "STR ", "HIER", "BOX ", "MESH", "MPOO", "RB  ", "SCRP", "MODE", "SPWN", "EVNT", "META"
        };

        public static byte[] BuildPayload(MapFixtureBuilder builder)
        {
            MapFixtureStringPool pool = new MapFixtureStringPool();
            Dictionary<string, byte[]> content = new Dictionary<string, byte[]>(StringComparer.Ordinal);
            content["HIER"] = MapFixtureWorldWriter.WriteHierarchy(builder, pool);
            content["BOX "] = MapFixtureWorldWriter.WriteBoxes(builder, pool);
            content["MESH"] = MapFixtureWorldWriter.WriteMeshColliders(builder, pool);
            content["MPOO"] = MapFixtureWorldWriter.WriteMeshes(builder, pool);
            content["RB  "] = MapFixtureWorldWriter.WriteRigidbodies(builder);
            content["SCRP"] = MapFixtureScriptWriter.WriteComponents(builder, pool);
            content["MODE"] = MapFixtureScriptWriter.WriteModeObjects(builder, pool);
            content["SPWN"] = MapFixtureScriptWriter.WriteSpawns(builder);
            content["EVNT"] = MapFixtureScriptWriter.WriteEvents(builder, pool);
            content["META"] = MapFixtureScriptWriter.WriteMeta(builder);
            content["STR "] = pool.Build();
            foreach (KeyValuePair<string, byte[]> pair in builder.SectionOverrides)
            {
                content[pair.Key] = pair.Value;
            }
            return WritePayload(builder, content);
        }

        private static byte[] WritePayload(MapFixtureBuilder builder, Dictionary<string, byte[]> content)
        {
            List<KeyValuePair<string, byte[]>> entries = new List<KeyValuePair<string, byte[]>>();
            for (int i = 0; i < KnownTags.Length; i++)
            {
                string tag = KnownTags[i];
                if (builder.OmitSections.Contains(tag))
                {
                    continue;
                }
                entries.Add(new KeyValuePair<string, byte[]>(tag, content[tag]));
                if (builder.DuplicateSections.Contains(tag))
                {
                    entries.Add(new KeyValuePair<string, byte[]>(tag, content[tag]));
                }
            }
            for (int i = 0; i < builder.ExtraSections.Count; i++)
            {
                entries.Add(builder.ExtraSections[i]);
            }
            long tableEnd = 4L + entries.Count * 24L;
            long[] offsets = new long[entries.Count];
            long cursor = Align8(tableEnd);
            for (int i = 0; i < entries.Count; i++)
            {
                offsets[i] = cursor;
                cursor = Align8(cursor + entries[i].Value.Length);
            }
            using (MemoryStream stream = new MemoryStream())
            {
                using (BinaryWriter writer = new BinaryWriter(stream, Encoding.UTF8, true))
                {
                    writer.Write((uint)entries.Count);
                    for (int i = 0; i < entries.Count; i++)
                    {
                        byte[] tagBytes = Encoding.ASCII.GetBytes(entries[i].Key);
                        if (tagBytes.Length != 4)
                        {
                            throw new InvalidOperationException("Тег секции должен быть 4 байта: " + entries[i].Key);
                        }
                        writer.Write(tagBytes);
                        writer.Write(1u);
                        writer.Write((ulong)offsets[i]);
                        writer.Write((ulong)entries[i].Value.Length);
                    }
                    for (int i = 0; i < entries.Count; i++)
                    {
                        PadTo(stream, offsets[i]);
                        stream.Write(entries[i].Value, 0, entries[i].Value.Length);
                    }
                }
                return stream.ToArray();
            }
        }

        private static void PadTo(MemoryStream stream, long target)
        {
            while (stream.Length < target)
            {
                stream.WriteByte(0);
            }
        }

        private static long Align8(long value)
        {
            return (value + 7L) & ~7L;
        }
    }
}
