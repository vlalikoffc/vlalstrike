using System.Runtime.CompilerServices;
using UnityEngine;

public struct Struct016
{
	public int number290;

	public Vector3 vector3_59;

	public Enum092 enum092_3;

	public int number291;

	public int number292;

	public int number293;

	public bool flag197;

	public bool FlagProp66
	{
		get
		{
			return Method02985();
		}
	}

	[SpecialName]
	public bool Method02984()
	{
		return number293 == -1 || number293 != Class033.Method01085().Method00620();
	}

	public bool Method02985()
	{
		return number293 != -1 && number293 != Class033.Method01085().Method00620();
	}

	public static Struct016 Method02986(int number1739, Vector3 vector3_280, Enum092 enum092_26, int number1738, int number1740, int number1741, bool flag870)
	{
		return new Struct016
		{
			number290 = number1739,
			vector3_59 = vector3_280,
			enum092_3 = enum092_26,
			number291 = number1738,
			number292 = number1740,
			number293 = number1741,
			flag197 = flag870
		};
	}

	public void Method00210(int number1745, Vector3 vector3_281, Enum092 enum092_27, int number1743, int number1742, int number1744, bool flag871)
	{
		number290 = number1745;
		vector3_59 = vector3_281;
		enum092_3 = enum092_27;
		number291 = number1743;
		number292 = number1742;
		number293 = number1744;
		flag197 = flag871;
	}

	[SpecialName]
	public bool Method02987()
	{
		return number293 == -1 || number293 != Class033.Method01085().Method00620();
	}

	public static Struct016 Method00028(byte[] arrayOfbyteValue53)
	{
		Struct016 result = Method00607();
		int offset = 0;
		byte b = arrayOfbyteValue53[18];
		for (int i = 0; i < arrayOfbyteValue53.Length; i++)
		{
			if (i != 18)
			{
				arrayOfbyteValue53[i] ^= b;
			}
		}
		result.vector3_59.x = VlbsBinary.ReadFloat(arrayOfbyteValue53, ref offset);
		result.vector3_59.y = VlbsBinary.ReadFloat(arrayOfbyteValue53, ref offset);
		result.vector3_59.z = VlbsBinary.ReadFloat(arrayOfbyteValue53, ref offset);
		result.number290 = VlbsBinary.ReadInt32(arrayOfbyteValue53, ref offset);
		result.enum092_3 = (Enum092)arrayOfbyteValue53[16];
		result.number291 = arrayOfbyteValue53[17];
		result.number292 = arrayOfbyteValue53[19];
		result.flag197 = arrayOfbyteValue53[20] == 1;
		offset += 5;
		result.number293 = VlbsBinary.ReadInt32(arrayOfbyteValue53, ref offset);
		return result;
	}

	[SpecialName]
	public bool Method02988()
	{
		return number293 != -1 && number293 == Class033.Method01085().Method00620();
	}

	public static Struct016 Method00607(int number1747, Vector3 vector3_282, Enum092 enum092_28, int number1746, int number1748, int number1749, bool flag872)
	{
		return new Struct016
		{
			number290 = number1747,
			vector3_59 = vector3_282,
			enum092_3 = enum092_28,
			number291 = number1746,
			number292 = number1748,
			number293 = number1749,
			flag197 = flag872
		};
	}

	public static Struct016 Method00607()
	{
		return default(Struct016);
	}

	public static Struct016 Method02989()
	{
		return default(Struct016);
	}

	public static Struct016 Method02990()
	{
		return default(Struct016);
	}

	public byte[] Method00016()
	{
		byte[] array = new byte[25];
		int targetOffset = 0;
		byte b = (byte)Random.Range(1, 255);
		VlbsBinary.WriteFloat(array, ref targetOffset, vector3_59.x);
		VlbsBinary.WriteFloat(array, ref targetOffset, vector3_59.y);
		VlbsBinary.WriteFloat(array, ref targetOffset, vector3_59.z);
		VlbsBinary.WriteInt32(array, ref targetOffset, number290);
		array[16] = (byte)enum092_3;
		array[17] = (byte)number291;
		array[18] = b;
		array[19] = (byte)number292;
		array[20] = (byte)(flag197 ? 1u : 0u);
		targetOffset += 5;
		VlbsBinary.WriteInt32(array, ref targetOffset, number293);
		for (int i = 0; i < array.Length; i++)
		{
			if (i != 18)
			{
				array[i] ^= b;
			}
		}
		return array;
	}

	public byte[] Method00018()
	{
		return Method00016();
	}
}
