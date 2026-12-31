using System.Runtime.InteropServices;

public static class VlbsBinary
{
	[StructLayout(LayoutKind.Explicit)]
	private struct FloatInt
	{
		[FieldOffset(0)]
		public float FloatValue;

		[FieldOffset(0)]
		public int IntValue;
	}

	public static void WriteInt16(byte[] buffer, ref int offset, short value)
	{
		buffer[offset++] = (byte)(value >> 8);
		buffer[offset++] = (byte)value;
	}

	public static short ReadInt16(byte[] buffer, ref int offset)
	{
		short value = (short)((buffer[offset] << 8) | buffer[offset + 1]);
		offset += 2;
		return value;
	}

	public static void WriteInt32(byte[] buffer, ref int offset, int value)
	{
		buffer[offset++] = (byte)(value >> 24);
		buffer[offset++] = (byte)(value >> 16);
		buffer[offset++] = (byte)(value >> 8);
		buffer[offset++] = (byte)value;
	}

	public static int ReadInt32(byte[] buffer, ref int offset)
	{
		int value = (buffer[offset] << 24) | (buffer[offset + 1] << 16) | (buffer[offset + 2] << 8) | buffer[offset + 3];
		offset += 4;
		return value;
	}

	public static void WriteFloat(byte[] buffer, ref int offset, float value)
	{
		FloatInt union = default(FloatInt);
		union.FloatValue = value;
		WriteInt32(buffer, ref offset, union.IntValue);
	}

	public static float ReadFloat(byte[] buffer, ref int offset)
	{
		FloatInt union = default(FloatInt);
		union.IntValue = ReadInt32(buffer, ref offset);
		return union.FloatValue;
	}
}
