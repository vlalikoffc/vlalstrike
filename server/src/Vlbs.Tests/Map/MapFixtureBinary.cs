using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Vlbs.Server.Map;

namespace Vlbs.Tests
{
    internal sealed class MapFixtureStringPool
    {
        private readonly Dictionary<string, int> _index = new Dictionary<string, int>(StringComparer.Ordinal);
        private readonly List<string> _values = new List<string>();

        public MapFixtureStringPool()
        {
            _index[string.Empty] = 0;
            _values.Add(string.Empty);
        }

        public void Write(BinaryWriter writer, string value)
        {
            string text = value ?? string.Empty;
            int existing;
            if (!_index.TryGetValue(text, out existing))
            {
                existing = _values.Count;
                _index[text] = existing;
                _values.Add(text);
            }
            writer.Write((uint)existing);
        }

        public byte[] Build()
        {
            using (MemoryStream stream = new MemoryStream())
            {
                using (BinaryWriter writer = new BinaryWriter(stream, Encoding.UTF8, true))
                {
                    writer.Write((uint)(_values.Count - 1));
                    for (int i = 1; i < _values.Count; i++)
                    {
                        byte[] bytes = Encoding.UTF8.GetBytes(_values[i]);
                        writer.Write((uint)bytes.Length);
                        writer.Write(bytes);
                    }
                }
                return stream.ToArray();
            }
        }
    }

    internal static class MapFixtureBinary
    {
        public static byte[] WriteSection(Action<BinaryWriter> write)
        {
            using (MemoryStream stream = new MemoryStream())
            {
                using (BinaryWriter writer = new BinaryWriter(stream, Encoding.UTF8, true))
                {
                    write(writer);
                }
                return stream.ToArray();
            }
        }

        public static void WriteVector(BinaryWriter writer, MapVector3 value)
        {
            writer.Write(value.X);
            writer.Write(value.Y);
            writer.Write(value.Z);
        }

        public static void WriteQuaternion(BinaryWriter writer, MapQuaternion value)
        {
            writer.Write(value.X);
            writer.Write(value.Y);
            writer.Write(value.Z);
            writer.Write(value.W);
        }

        public static void WriteMatrix(BinaryWriter writer, MapMatrix4x4 m)
        {
            writer.Write(m.M00);
            writer.Write(m.M01);
            writer.Write(m.M02);
            writer.Write(m.M03);
            writer.Write(m.M10);
            writer.Write(m.M11);
            writer.Write(m.M12);
            writer.Write(m.M13);
            writer.Write(m.M20);
            writer.Write(m.M21);
            writer.Write(m.M22);
            writer.Write(m.M23);
            writer.Write(m.M30);
            writer.Write(m.M31);
            writer.Write(m.M32);
            writer.Write(m.M33);
        }

        public static byte[] WriteFieldBlob(MapField[] fields, MapFixtureStringPool pool)
        {
            return WriteSection(writer =>
            {
                writer.Write((uint)fields.Length);
                for (int i = 0; i < fields.Length; i++)
                {
                    pool.Write(writer, fields[i].Name);
                    WriteValue(writer, fields[i].Value, pool);
                }
            });
        }

        public static void WriteCall(BinaryWriter writer, MapUnityEventCall call, MapFixtureStringPool pool)
        {
            WriteRef(writer, call.Target, pool);
            pool.Write(writer, call.TargetAssemblyTypeName);
            pool.Write(writer, call.MethodName);
            writer.Write(call.Mode);
            WriteRef(writer, call.ObjectArgument, pool);
            pool.Write(writer, call.ObjectArgumentAssemblyTypeName);
            writer.Write(call.IntArgument);
            writer.Write(call.FloatArgument);
            pool.Write(writer, call.StringArgument);
            writer.Write((byte)(call.BoolArgument ? 1 : 0));
            writer.Write(call.CallState);
        }

        private static void WriteValue(BinaryWriter writer, MapValue value, MapFixtureStringPool pool)
        {
            writer.Write((byte)value.Kind);
            switch (value.Kind)
            {
                case MapValueKind.Null:
                    break;
                case MapValueKind.Int64:
                    writer.Write(value.Int64);
                    break;
                case MapValueKind.Float32:
                    writer.Write(value.Float32);
                    break;
                case MapValueKind.Float64:
                    writer.Write(value.Float64);
                    break;
                case MapValueKind.Bool:
                    writer.Write((byte)(value.Bool ? 1 : 0));
                    break;
                case MapValueKind.String:
                    pool.Write(writer, value.StringValue);
                    break;
                case MapValueKind.Ref:
                    WriteRef(writer, value.Reference, pool);
                    break;
                case MapValueKind.Array:
                    writer.Write((uint)value.Items.Length);
                    for (int i = 0; i < value.Items.Length; i++)
                    {
                        WriteValue(writer, value.Items[i], pool);
                    }
                    break;
                case MapValueKind.Struct:
                    writer.Write((uint)value.Fields.Length);
                    for (int i = 0; i < value.Fields.Length; i++)
                    {
                        pool.Write(writer, value.Fields[i].Name);
                        WriteValue(writer, value.Fields[i].Value, pool);
                    }
                    break;
                case MapValueKind.UnityEvent:
                    writer.Write((uint)value.Calls.Length);
                    for (int i = 0; i < value.Calls.Length; i++)
                    {
                        WriteCall(writer, value.Calls[i], pool);
                    }
                    break;
            }
        }

        private static void WriteRef(BinaryWriter writer, MapRef reference, MapFixtureStringPool pool)
        {
            writer.Write(reference.Kind);
            writer.Write(reference.Id);
            writer.Write(reference.FileId);
            pool.Write(writer, reference.TypeName);
            pool.Write(writer, reference.Guid);
        }
    }
}
