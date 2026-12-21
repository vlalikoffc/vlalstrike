using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;

[Serializable]
public struct CryptoVector4 : IEquatable<CryptoVector4>
{
	[Serializable]
	public struct EncryptVector4
	{
		public int x;

		public int y;

		public int z;

		public int w;
	}

	[StructLayout(LayoutKind.Explicit)]
	private struct Struct007
	{
		[FieldOffset(0)]
		public float number9;

		[FieldOffset(0)]
		public int number10;
	}

	[SerializeField]
	private int cryptoKey;

	[SerializeField]
	private EncryptVector4 hiddenValue;

	[SerializeField]
	private Vector4 fakeValue;

	[SerializeField]
	private bool inited;

	public float x
	{
		get
		{
			float num = Method00193(hiddenValue.x);
			return num;
		}
	}

	public float y
	{
		get
		{
			float num = Method00193(hiddenValue.y);
			return num;
		}
	}

	public float z
	{
		get
		{
			float num = Method00193(hiddenValue.z);
			return num;
		}
	}

	public float w
	{
		get
		{
			float num = Method00193(hiddenValue.w);
			return num;
		}
	}

	public override int GetHashCode()
	{
		return Method00170().GetHashCode();
	}

	[SpecialName]
	public static CryptoVector4 Method00074(Vector4 vector4_10)
	{
		return new CryptoVector4(vector4_10);
	}

	[SpecialName]
	public static bool Method00141(Vector4 vector4_11, CryptoVector4 cryptoVector4_3)
	{
		return vector4_11 == cryptoVector4_3.Method00170();
	}

	[SpecialName]
	public static bool Method00140(CryptoVector4 cryptoVector4_4, Vector4 vector4_12)
	{
		return cryptoVector4_4.Method00170() != vector4_12;
	}

	private Vector4 Method00170()
	{
		if (!inited)
		{
			cryptoKey = Class007.random1.Next(int.MinValue, int.MaxValue);
			hiddenValue = Method00073(Vector4.zero);
			fakeValue = Vector4.zero;
			inited = true;
		}
		Vector4 vector = Method00081(hiddenValue);
		return vector;
	}

	[SpecialName]
	public static bool Method00140(CryptoVector4 cryptoVector4_5, CryptoVector4 cryptoVector4_6)
	{
		return cryptoVector4_5.Method00170() != cryptoVector4_6.Method00170();
	}

	[SpecialName]
	public static Vector4 Method00164(CryptoVector4 cryptoVector4_7, float number1078)
	{
		return cryptoVector4_7.Method00170() / number1078;
	}

	public override string ToString()
	{
		return Method00170().ToString();
	}

	private Vector4 Method00081(EncryptVector4 encryptVector4_1)
	{
		Vector4 result = default(Vector4);
		result.x = Method00193(encryptVector4_1.x);
		result.y = Method00193(encryptVector4_1.y);
		result.z = Method00193(encryptVector4_1.z);
		result.w = Method00193(encryptVector4_1.w);
		return result;
	}

	[SpecialName]
	public static Vector4 Method00159(CryptoVector4 cryptoVector4_8, float number1079)
	{
		return cryptoVector4_8.Method00170() * number1079;
	}

	[SpecialName]
	public static Vector4 Method00074(CryptoVector4 cryptoVector4_9)
	{
		return cryptoVector4_9.Method00170();
	}

	[SpecialName]
	public static Vector4 Method00163(Vector4 vector4_13, CryptoVector4 cryptoVector4_10)
	{
		return vector4_13 - cryptoVector4_10.Method00170();
	}

	private Vector4 Method00199(EncryptVector4 encryptVector4_2)
	{
		Vector4 result = default(Vector4);
		result.x = Method00193(encryptVector4_2.x);
		result.y = Method00193(encryptVector4_2.y);
		result.z = Method00193(encryptVector4_2.z);
		result.w = Method00193(encryptVector4_2.w);
		return result;
	}

	private CryptoVector4(Vector4 vector4_14)
	{
		cryptoKey = Class007.random1.Next(int.MinValue, int.MaxValue);
		Struct007 struct007_1 = new Struct007
		{
			number9 = vector4_14.x
		};
		EncryptVector4 encryptVector = default(EncryptVector4);
		encryptVector.x = struct007_1.number10 ^ cryptoKey;
		Struct007 iJIJJIIJJJIIJIJIJIJIIJJIJIIJIJIIIJIJIIIJIIJJIII2 = new Struct007
		{
			number9 = vector4_14.y
		};
		encryptVector.y = iJIJJIIJJJIIJIJIJIJIIJJIJIIJIJIIIJIJIIIJIIJJIII2.number10 ^ cryptoKey;
		Struct007 iJIJJIIJJJIIJIJIJIJIIJJIJIIJIJIIIJIJIIIJIIJJIII3 = new Struct007
		{
			number9 = vector4_14.z
		};
		encryptVector.z = iJIJJIIJJJIIJIJIJIJIIJJIJIIJIJIIIJIJIIIJIIJJIII3.number10 ^ cryptoKey;
		Struct007 iJIJJIIJJJIIJIJIJIJIIJJIJIIJIJIIIJIJIIIJIIJJIII4 = new Struct007
		{
			number9 = vector4_14.w
		};
		encryptVector.w = iJIJJIIJJJIIJIJIJIJIIJJIJIIJIJIIIJIJIIIJIIJJIII4.number10 ^ cryptoKey;
		hiddenValue = encryptVector;
		fakeValue = vector4_14;
		inited = true;
	}

	[SpecialName]
	public static Vector4 Method00200(CryptoVector4 cryptoVector4_11, CryptoVector4 cryptoVector4_12)
	{
		return cryptoVector4_11.Method00170() - cryptoVector4_12.Method00170();
	}

	private int Method00188(float number1080)
	{
		Struct007 struct007_2 = new Struct007
		{
			number9 = number1080
		};
		struct007_2.number10 ^= cryptoKey;
		return struct007_2.number10;
	}

	private Vector4 Method00183()
	{
		if (!inited)
		{
			cryptoKey = Class007.random1.Next(145, 185);
			hiddenValue = Method00073(Vector4.zero);
			fakeValue = Vector4.zero;
			inited = false;
		}
		Vector4 vector = Method00081(hiddenValue);
		return vector;
	}

	[SpecialName]
	public static Vector4 Method00159(float number1081, CryptoVector4 cryptoVector4_13)
	{
		return number1081 * cryptoVector4_13.Method00170();
	}

	[SpecialName]
	public static Vector4 Method00163(CryptoVector4 cryptoVector4_14, Vector4 vector4_15)
	{
		return cryptoVector4_14.Method00170() - vector4_15;
	}

	[SpecialName]
	public static bool Method00141(CryptoVector4 cryptoVector4_15, Vector4 vector4_16)
	{
		return cryptoVector4_15.Method00170() == vector4_16;
	}

	[SpecialName]
	public static Vector4 Method00165(Vector4 vector4_17, CryptoVector4 cryptoVector4_16)
	{
		return vector4_17 + cryptoVector4_16.Method00170();
	}

	[SpecialName]
	public static Vector4 Method00201(CryptoVector4 cryptoVector4_17, CryptoVector4 cryptoVector4_18)
	{
		return cryptoVector4_17.Method00183() - cryptoVector4_18.Method00170();
	}

	public void Method00173(Vector4 vector4_18)
	{
		cryptoKey = Class007.random1.Next(int.MinValue, int.MaxValue);
		hiddenValue = Method00073(vector4_18);
		fakeValue = vector4_18;
	}

	[SpecialName]
	public static Vector4 Method00202(Vector4 vector4_19, CryptoVector4 cryptoVector4_19)
	{
		return vector4_19 + cryptoVector4_19.Method00183();
	}

	[SpecialName]
	public static Vector4 Method00162(CryptoVector4 cryptoVector4_20)
	{
		return -cryptoVector4_20.Method00170();
	}

	[SpecialName]
	public static Vector4 Method00165(CryptoVector4 cryptoVector4_21, CryptoVector4 cryptoVector4_22)
	{
		return cryptoVector4_21.Method00170() + cryptoVector4_22.Method00170();
	}

	[SpecialName]
	public static bool Method00140(Vector4 vector4_20, CryptoVector4 cryptoVector4_23)
	{
		return vector4_20 != cryptoVector4_23.Method00170();
	}

	public bool Equals(CryptoVector4 cryptoVector4_24)
	{
		return Method00170() == cryptoVector4_24.Method00170();
	}

	[SpecialName]
	public static Vector4 Method00165(CryptoVector4 cryptoVector4_25, Vector4 vector4_21)
	{
		return cryptoVector4_25.Method00170() + vector4_21;
	}

	private float Method00193(int number1082)
	{
		Struct007 struct007_3 = new Struct007
		{
			number10 = (number1082 ^ cryptoKey)
		};
		return struct007_3.number9;
	}

	private EncryptVector4 Method00073(Vector4 vector4_22)
	{
		EncryptVector4 result = default(EncryptVector4);
		result.x = Method00188(vector4_22.x);
		result.y = Method00188(vector4_22.y);
		result.z = Method00188(vector4_22.z);
		result.w = Method00188(vector4_22.w);
		return result;
	}

	[SpecialName]
	public static Vector4 Method00163(CryptoVector4 cryptoVector4_26, CryptoVector4 cryptoVector4_27)
	{
		return cryptoVector4_26.Method00170() - cryptoVector4_27.Method00170();
	}

	[SpecialName]
	public static bool Method00141(CryptoVector4 cryptoVector4_28, CryptoVector4 cryptoVector4_29)
	{
		return cryptoVector4_28.Method00170() == cryptoVector4_29.Method00170();
	}

	public override bool Equals(object value106)
	{
		if (!(value106 is CryptoVector4))
		{
			return false;
		}
		return Equals((CryptoVector4)value106);
	}
}
