using System.Collections.Generic;
using UnityEngine;

internal static class Class372
{
	public const byte TypeVector2 = 87;

	public const byte TypeVector3 = 86;

	public const byte TypeQuaternion = 81;

	public static byte[] WriteVector2(Vector2 value)
	{
		byte[] buffer = new byte[8];
		int offset = 0;
		VlbsBinary.WriteFloat(buffer, ref offset, value.x);
		VlbsBinary.WriteFloat(buffer, ref offset, value.y);
		return buffer;
	}

	public static Vector2 ReadVector2(byte[] buffer)
	{
		int offset = 0;
		return new Vector2(VlbsBinary.ReadFloat(buffer, ref offset), VlbsBinary.ReadFloat(buffer, ref offset));
	}

	public static byte[] WriteVector3(Vector3 value)
	{
		byte[] buffer = new byte[12];
		int offset = 0;
		VlbsBinary.WriteFloat(buffer, ref offset, value.x);
		VlbsBinary.WriteFloat(buffer, ref offset, value.y);
		VlbsBinary.WriteFloat(buffer, ref offset, value.z);
		return buffer;
	}

	public static Vector3 ReadVector3(byte[] buffer)
	{
		int offset = 0;
		return new Vector3(VlbsBinary.ReadFloat(buffer, ref offset), VlbsBinary.ReadFloat(buffer, ref offset), VlbsBinary.ReadFloat(buffer, ref offset));
	}

	public static byte[] WriteQuaternion(Quaternion value)
	{
		byte[] buffer = new byte[16];
		int offset = 0;
		VlbsBinary.WriteFloat(buffer, ref offset, value.w);
		VlbsBinary.WriteFloat(buffer, ref offset, value.x);
		VlbsBinary.WriteFloat(buffer, ref offset, value.y);
		VlbsBinary.WriteFloat(buffer, ref offset, value.z);
		return buffer;
	}

	public static Quaternion ReadQuaternion(byte[] buffer)
	{
		int offset = 0;
		float w = VlbsBinary.ReadFloat(buffer, ref offset);
		float x = VlbsBinary.ReadFloat(buffer, ref offset);
		float y = VlbsBinary.ReadFloat(buffer, ref offset);
		float z = VlbsBinary.ReadFloat(buffer, ref offset);
		return new Quaternion(x, y, z, w);
	}

	public static byte[] WriteVector3List(List<Vector3> list)
	{
		byte[] buffer = new byte[4 + list.Count * 12];
		int offset = 0;
		VlbsBinary.WriteInt32(buffer, ref offset, list.Count);
		for (int i = 0; i < list.Count; i++)
		{
			VlbsBinary.WriteFloat(buffer, ref offset, list[i].x);
			VlbsBinary.WriteFloat(buffer, ref offset, list[i].y);
			VlbsBinary.WriteFloat(buffer, ref offset, list[i].z);
		}
		return buffer;
	}

	public static List<Vector3> ReadVector3List(byte[] buffer)
	{
		int offset = 0;
		int count = VlbsBinary.ReadInt32(buffer, ref offset);
		List<Vector3> result = new List<Vector3>(count);
		for (int i = 0; i < count; i++)
		{
			float x = VlbsBinary.ReadFloat(buffer, ref offset);
			float y = VlbsBinary.ReadFloat(buffer, ref offset);
			float z = VlbsBinary.ReadFloat(buffer, ref offset);
			result.Add(new Vector3(x, y, z));
		}
		return result;
	}
}
