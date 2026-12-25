using System.Collections.Generic;

public static class MapTlvWriter
{
    public static void WriteComponentFields(MapBuf buf, List<MapFieldData> fields, MapStringPool pool)
    {
        buf.WriteU32((uint)fields.Count);
        for (int i = 0; i < fields.Count; i++)
        {
            buf.WriteU32((uint)pool.Intern(fields[i].Name));
            WriteValue(buf, fields[i].Value, pool);
        }
    }

    public static void WriteValue(MapBuf buf, MapValueData value, MapStringPool pool)
    {
        buf.WriteByte(value.Type);
        switch (value.Type)
        {
            case 0:
                return;
            case 1:
                buf.WriteI64(value.Int64);
                return;
            case 2:
                buf.WriteF32(value.Float32);
                return;
            case 3:
                buf.WriteF64(value.Float64);
                return;
            case 4:
                buf.WriteBool(value.Bool);
                return;
            case 5:
                buf.WriteU32((uint)pool.Intern(value.StringValue));
                return;
            case 6:
                WriteRef(buf, value.Ref, pool);
                return;
            case 7:
                buf.WriteU32((uint)value.Items.Count);
                for (int i = 0; i < value.Items.Count; i++)
                {
                    WriteValue(buf, value.Items[i], pool);
                }
                return;
            case 8:
                buf.WriteU32((uint)value.Fields.Count);
                for (int i = 0; i < value.Fields.Count; i++)
                {
                    buf.WriteU32((uint)pool.Intern(value.Fields[i].Name));
                    WriteValue(buf, value.Fields[i].Value, pool);
                }
                return;
            case 9:
                buf.WriteU32((uint)value.Calls.Count);
                for (int i = 0; i < value.Calls.Count; i++)
                {
                    WriteCall(buf, value.Calls[i], pool);
                }
                return;
            default:
                throw new System.InvalidOperationException("Неизвестный тип TLV: " + value.Type);
        }
    }

    public static void WriteRef(MapBuf buf, MapRefData reference, MapStringPool pool)
    {
        buf.WriteByte(reference.Kind);
        buf.WriteU32(reference.Id);
        buf.WriteU64(reference.FileId);
        buf.WriteU32((uint)pool.Intern(reference.TypeName));
        buf.WriteU32((uint)pool.Intern(reference.Guid));
    }

    public static void WriteCall(MapBuf buf, MapCallData call, MapStringPool pool)
    {
        WriteRef(buf, call.Target, pool);
        buf.WriteU32((uint)pool.Intern(call.TargetAssemblyTypeName));
        buf.WriteU32((uint)pool.Intern(call.MethodName));
        buf.WriteU32(call.Mode);
        WriteRef(buf, call.ObjectArgument, pool);
        buf.WriteU32((uint)pool.Intern(call.ObjectArgumentAssemblyTypeName));
        buf.WriteI32(call.IntArgument);
        buf.WriteF32(call.FloatArgument);
        buf.WriteU32((uint)pool.Intern(call.StringArgument));
        buf.WriteBool(call.BoolArgument);
        buf.WriteU32(call.CallState);
    }
}
