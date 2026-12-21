using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;

[Serializable]
public struct CryptoVector3 : IEquatable<CryptoVector3>
{
	[Serializable]
	public struct EncryptVector3
	{
		public int x;

		public int y;

		public int z;
	}

	[Serializable]
	private struct Byte4
	{
		public byte b1;

		public byte b2;

		public byte b3;

		public byte b4;
	}

	[StructLayout(LayoutKind.Explicit)]
	private struct Struct006
	{
		[FieldOffset(0)]
		public float number7;

		[FieldOffset(0)]
		public int number8;
	}

	[SerializeField]
	private int cryptoKey;

	[SerializeField]
	private EncryptVector3 hiddenValue;

	[SerializeField]
	private Vector3 fakeValue;

	[SerializeField]
	private bool inited;

	public float x
	{
		get
		{
			float num = Method00193(hiddenValue.x);
			return num;
		}
		set
		{
			hiddenValue.x = Method00188(value);
			if (Class007.flag14)
			{
				fakeValue.x = value;
			}
		}
	}

	public float y
	{
		get
		{
			float num = Method00193(hiddenValue.y);
			return num;
		}
		set
		{
			hiddenValue.y = Method00188(value);
			if (Class007.flag14)
			{
				fakeValue.y = value;
			}
		}
	}

	public float z
	{
		get
		{
			float num = Method00193(hiddenValue.z);
			return num;
		}
		set
		{
			hiddenValue.z = Method00188(value);
			if (Class007.flag14)
			{
				fakeValue.z = value;
			}
		}
	}

	private float Method00193(int number1072)
	{
		Struct006 struct006_1 = new Struct006
		{
			number8 = (number1072 ^ cryptoKey)
		};
		return struct006_1.number7;
	}

	[SpecialName]
	public static bool Method00141(CryptoVector3 cryptoVector3_24, CryptoVector3 cryptoVector3_25)
	{
		return cryptoVector3_24.Method00170() == cryptoVector3_25.Method00170();
	}

	[SpecialName]
	public static CryptoVector3 Method00162(CryptoVector3 cryptoVector3_26)
	{
		return Method00074(-cryptoVector3_26.Method00170());
	}

	[SpecialName]
	public static CryptoVector3 Method00159(float number1073, CryptoVector3 cryptoVector3_27)
	{
		return Method00074(number1073 * cryptoVector3_27.Method00170());
	}

	public override string ToString()
	{
		return Method00170().ToString();
	}

	[SpecialName]
	public static bool Method00140(Vector3 vector3_185, CryptoVector3 cryptoVector3_28)
	{
		return vector3_185 != cryptoVector3_28.Method00170();
	}

	public void Method00173(Vector3 vector3_186)
	{
		cryptoKey = Class007.random1.Next(int.MinValue, int.MaxValue);
		hiddenValue = Method00073(vector3_186);
		if (Class007.flag14)
		{
			fakeValue = vector3_186;
		}
	}

	[SpecialName]
	public static CryptoVector3 Method00165(Vector3 vector3_187, CryptoVector3 cryptoVector3_29)
	{
		return Method00074(vector3_187 + cryptoVector3_29.Method00170());
	}

	private Vector3 Method00081(EncryptVector3 encryptVector3_1)
	{
		Vector3 result = default(Vector3);
		result.x = Method00193(encryptVector3_1.x);
		result.y = Method00193(encryptVector3_1.y);
		result.z = Method00193(encryptVector3_1.z);
		return result;
	}

	private EncryptVector3 Method00194(Vector3 vector3_188)
	{
		EncryptVector3 result = default(EncryptVector3);
		result.x = Method00188(vector3_188.x);
		result.y = Method00188(vector3_188.y);
		result.z = Method00188(vector3_188.z);
		return result;
	}

	[SpecialName]
	public static CryptoVector3 Method00074(Vector3 vector3_189)
	{
		return new CryptoVector3(vector3_189);
	}

	[SpecialName]
	public static bool Method00195(Vector3 vector3_190, CryptoVector3 cryptoVector3_30)
	{
		return vector3_190 != cryptoVector3_30.Method00170();
	}

	private Vector3 Method00170()
	{
		if (!inited)
		{
			cryptoKey = Class007.random1.Next(int.MinValue, int.MaxValue);
			hiddenValue = Method00073(Vector3.zero);
			fakeValue = Vector3.zero;
			inited = true;
		}
		Vector3 vector = Method00081(hiddenValue);
		return vector;
	}

	[SpecialName]
	public static Vector3 Method00074(CryptoVector3 cryptoVector3_31)
	{
		return cryptoVector3_31.Method00170();
	}

	private int Method00188(float number1074)
	{
		Struct006 struct006_2 = new Struct006
		{
			number7 = number1074
		};
		struct006_2.number8 ^= cryptoKey;
		return struct006_2.number8;
	}

	[SpecialName]
	public static CryptoVector3 Method00163(Vector3 vector3_191, CryptoVector3 cryptoVector3_32)
	{
		return Method00074(vector3_191 - cryptoVector3_32.Method00170());
	}

	[SpecialName]
	public static bool Method00141(Vector3 vector3_192, CryptoVector3 cryptoVector3_33)
	{
		return vector3_192 == cryptoVector3_33.Method00170();
	}

	[SpecialName]
	public static CryptoVector3 Method00163(CryptoVector3 cryptoVector3_34, Vector3 vector3_193)
	{
		return Method00074(cryptoVector3_34.Method00170() - vector3_193);
	}

	public override bool Equals(object value105)
	{
		if (!(value105 is CryptoVector3))
		{
			return false;
		}
		return Equals((CryptoVector3)value105);
	}

	public override int GetHashCode()
	{
		return Method00170().GetHashCode();
	}

	[SpecialName]
	public static CryptoVector3 Method00164(CryptoVector3 cryptoVector3_35, float number1075)
	{
		return Method00074(cryptoVector3_35.Method00170() / number1075);
	}

	[SpecialName]
	public static bool Method00196(Vector3 vector3_194, CryptoVector3 cryptoVector3_36)
	{
		return vector3_194 != cryptoVector3_36.Method00170();
	}

	[SpecialName]
	public static CryptoVector3 Method00197(CryptoVector3 cryptoVector3_37, float number1076)
	{
		return Method00074(cryptoVector3_37.Method00170() / number1076);
	}

	[SpecialName]
	public static bool Method00140(CryptoVector3 cryptoVector3_38, CryptoVector3 cryptoVector3_39)
	{
		return cryptoVector3_38.Method00170() != cryptoVector3_39.Method00170();
	}

	public void Method00169()
	{
		Method00173(Method00170());
	}

	[SpecialName]
	public static CryptoVector3 Method00159(CryptoVector3 cryptoVector3_40, float number1077)
	{
		return Method00074(cryptoVector3_40.Method00170() * number1077);
	}

	public bool Equals(CryptoVector3 cryptoVector3_41)
	{
		return Method00170() == cryptoVector3_41.Method00170();
	}

	[SpecialName]
	public static bool Method00140(CryptoVector3 cryptoVector3_42, Vector3 vector3_195)
	{
		return cryptoVector3_42.Method00170() != vector3_195;
	}

	[SpecialName]
	public static bool Method00198(CryptoVector3 cryptoVector3_43, CryptoVector3 cryptoVector3_44)
	{
		return cryptoVector3_43.Method00170() != cryptoVector3_44.Method00170();
	}

	[SpecialName]
	public static CryptoVector3 Method00165(CryptoVector3 cryptoVector3_45, Vector3 vector3_196)
	{
		return Method00074(cryptoVector3_45.Method00170() + vector3_196);
	}

	private CryptoVector3(Vector3 vector3_197)
	{
		cryptoKey = Class007.random1.Next(int.MinValue, int.MaxValue);
		Struct006 struct006_3 = new Struct006
		{
			number7 = vector3_197.x
		};
		EncryptVector3 encryptVector = default(EncryptVector3);
		encryptVector.x = struct006_3.number8 ^ cryptoKey;
		Struct006 jJJJIIJJIJJJIIIIJJIJIJJIIIJIIJJIJJJJIIJIJIIJJJJ2 = new Struct006
		{
			number7 = vector3_197.y
		};
		encryptVector.y = jJJJIIJJIJJJIIIIJJIJIJJIIIJIIJJIJJJJIIJIJIIJJJJ2.number8 ^ cryptoKey;
		Struct006 jJJJIIJJIJJJIIIIJJIJIJJIIIJIIJJIJJJJIIJIJIIJJJJ3 = new Struct006
		{
			number7 = vector3_197.z
		};
		encryptVector.z = jJJJIIJJIJJJIIIIJJIJIJJIIIJIIJJIJJJJIIJIJIIJJJJ3.number8 ^ cryptoKey;
		hiddenValue = encryptVector;
		fakeValue = ((!Class007.flag14) ? Vector3.zero : vector3_197);
		inited = true;
	}

	private EncryptVector3 Method00073(Vector3 vector3_198)
	{
		EncryptVector3 result = default(EncryptVector3);
		result.x = Method00188(vector3_198.x);
		result.y = Method00188(vector3_198.y);
		result.z = Method00188(vector3_198.z);
		return result;
	}

	[SpecialName]
	public static CryptoVector3 Method00163(CryptoVector3 cryptoVector3_46, CryptoVector3 cryptoVector3_47)
	{
		return Method00074(cryptoVector3_46.Method00170() - cryptoVector3_47.Method00170());
	}

	[SpecialName]
	public static bool Method00141(CryptoVector3 cryptoVector3_48, Vector3 vector3_199)
	{
		return cryptoVector3_48.Method00170() == vector3_199;
	}

	[SpecialName]
	public static CryptoVector3 Method00165(CryptoVector3 cryptoVector3_49, CryptoVector3 cryptoVector3_50)
	{
		return Method00074(cryptoVector3_49.Method00170() + cryptoVector3_50.Method00170());
	}
}
