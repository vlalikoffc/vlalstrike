using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;

[Serializable]
public struct CryptoVector2 : IEquatable<CryptoVector2>
{
	[Serializable]
	public struct EncryptVector2
	{
		public int x;

		public int y;
	}

	[StructLayout(LayoutKind.Explicit)]
	private struct Struct005
	{
		[FieldOffset(0)]
		public float number5;

		[FieldOffset(0)]
		public int number6;
	}

	[SerializeField]
	private int cryptoKey;

	[SerializeField]
	private EncryptVector2 hiddenValue;

	[SerializeField]
	private Vector2 fakeValue;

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

	public void Method00173(Vector2 vector2_70)
	{
		cryptoKey = Class007.random1.Next(int.MinValue, int.MaxValue);
		hiddenValue = Method00073(vector2_70);
		if (Class007.flag14)
		{
			fakeValue = vector2_70;
		}
	}

	public bool Equals(CryptoVector2 cryptoVector2_4)
	{
		return Method00170() == cryptoVector2_4.Method00170();
	}

	[SpecialName]
	public static Vector2 Method00074(CryptoVector2 cryptoVector2_5)
	{
		return cryptoVector2_5.Method00170();
	}

	[SpecialName]
	public static bool Method00140(CryptoVector2 cryptoVector2_6, CryptoVector2 cryptoVector2_7)
	{
		return cryptoVector2_6.Method00170() != cryptoVector2_7.Method00170();
	}

	public override string ToString()
	{
		return Method00170().ToString();
	}

	private EncryptVector2 Method00073(Vector2 vector2_71)
	{
		EncryptVector2 result = default(EncryptVector2);
		result.x = Method00188(vector2_71.x);
		result.y = Method00188(vector2_71.y);
		return result;
	}

	[SpecialName]
	public static CryptoVector2 Method00162(CryptoVector2 cryptoVector2_8)
	{
		return Method00074(-cryptoVector2_8.Method00170());
	}

	[SpecialName]
	public static bool Method00140(Vector2 vector2_72, CryptoVector2 cryptoVector2_9)
	{
		return vector2_72 != cryptoVector2_9.Method00170();
	}

	[SpecialName]
	public static CryptoVector2 Method00163(CryptoVector2 cryptoVector2_10, CryptoVector2 cryptoVector2_11)
	{
		return Method00074(cryptoVector2_10.Method00170() - cryptoVector2_11.Method00170());
	}

	[SpecialName]
	public static CryptoVector2 Method00165(CryptoVector2 cryptoVector2_12, Vector2 vector2_73)
	{
		return Method00074(cryptoVector2_12.Method00170() + vector2_73);
	}

	private int Method00188(float number1066)
	{
		Struct005 struct005_1 = new Struct005
		{
			number5 = number1066
		};
		struct005_1.number6 ^= cryptoKey;
		return struct005_1.number6;
	}

	public override bool Equals(object value104)
	{
		if (!(value104 is CryptoVector2))
		{
			return false;
		}
		return Equals((CryptoVector2)value104);
	}

	[SpecialName]
	public static bool Method00189(CryptoVector2 cryptoVector2_13, Vector2 vector2_74)
	{
		return cryptoVector2_13.Method00170() == vector2_74;
	}

	[SpecialName]
	public static bool Method00141(CryptoVector2 cryptoVector2_14, CryptoVector2 cryptoVector2_15)
	{
		return cryptoVector2_14.Method00170() == cryptoVector2_15.Method00170();
	}

	private int Method00190(float number1067)
	{
		Struct005 struct005_2 = new Struct005
		{
			number5 = number1067
		};
		struct005_2.number6 ^= cryptoKey;
		return struct005_2.number6;
	}

	[SpecialName]
	public static CryptoVector2 Method00164(CryptoVector2 cryptoVector2_16, float number1068)
	{
		return Method00074(cryptoVector2_16.Method00170() / number1068);
	}

	[SpecialName]
	public static bool Method00141(Vector2 vector2_75, CryptoVector2 cryptoVector2_17)
	{
		return vector2_75 == cryptoVector2_17.Method00170();
	}

	[SpecialName]
	public static Vector2 Method00191(CryptoVector2 cryptoVector2_18)
	{
		return cryptoVector2_18.Method00170();
	}

	[SpecialName]
	public static bool Method00141(CryptoVector2 cryptoVector2_19, Vector2 vector2_76)
	{
		return cryptoVector2_19.Method00170() == vector2_76;
	}

	[SpecialName]
	public static bool Method00140(CryptoVector2 cryptoVector2_20, Vector2 vector2_77)
	{
		return cryptoVector2_20.Method00170() != vector2_77;
	}

	[SpecialName]
	public static CryptoVector2 Method00192(Vector2 vector2_78, CryptoVector2 cryptoVector2_21)
	{
		return Method00074(vector2_78 + cryptoVector2_21.Method00170());
	}

	private Vector2 Method00170()
	{
		if (!inited)
		{
			cryptoKey = Class007.random1.Next(int.MinValue, int.MaxValue);
			hiddenValue = Method00073(Vector2.zero);
			fakeValue = Vector2.zero;
			inited = true;
		}
		Vector2 vector = Method00081(hiddenValue);
		return vector;
	}

	[SpecialName]
	public static CryptoVector2 Method00165(Vector2 vector2_79, CryptoVector2 cryptoVector2_22)
	{
		return Method00074(vector2_79 + cryptoVector2_22.Method00170());
	}

	[SpecialName]
	public static CryptoVector2 Method00159(CryptoVector2 cryptoVector2_23, float number1069)
	{
		return Method00074(cryptoVector2_23.Method00170() * number1069);
	}

	[SpecialName]
	public static CryptoVector2 Method00165(CryptoVector2 cryptoVector2_24, CryptoVector2 cryptoVector2_25)
	{
		return Method00074(cryptoVector2_24.Method00170() + cryptoVector2_25.Method00170());
	}

	public void Method00169()
	{
		Method00173(Method00170());
	}

	[SpecialName]
	public static CryptoVector2 Method00163(Vector2 vector2_80, CryptoVector2 cryptoVector2_26)
	{
		return Method00074(vector2_80 - cryptoVector2_26.Method00170());
	}

	[SpecialName]
	public static CryptoVector2 Method00163(CryptoVector2 cryptoVector2_27, Vector2 vector2_81)
	{
		return Method00074(cryptoVector2_27.Method00170() - vector2_81);
	}

	private CryptoVector2(Vector2 vector2_82)
	{
		cryptoKey = Class007.random1.Next(int.MinValue, int.MaxValue);
		Struct005 struct005_3 = new Struct005
		{
			number5 = vector2_82.x
		};
		EncryptVector2 encryptVector = default(EncryptVector2);
		encryptVector.x = struct005_3.number6 ^ cryptoKey;
		Struct005 iJIJIIIJIJJIJIJJJIJJJJJJJJIIIIJIJIJJJJJIJJJJIII2 = new Struct005
		{
			number5 = vector2_82.y
		};
		encryptVector.y = iJIJIIIJIJJIJIJJJIJJJJJJJJIIIIJIJIJJJJJIJJJJIII2.number6 ^ cryptoKey;
		hiddenValue = encryptVector;
		fakeValue = ((!Class007.flag14) ? Vector2.zero : vector2_82);
		inited = true;
	}

	public override int GetHashCode()
	{
		return Method00170().GetHashCode();
	}

	public string Method00117()
	{
		return Method00170().ToString();
	}

	[SpecialName]
	public static CryptoVector2 Method00159(float number1070, CryptoVector2 cryptoVector2_28)
	{
		return Method00074(number1070 * cryptoVector2_28.Method00170());
	}

	[SpecialName]
	public static CryptoVector2 Method00074(Vector2 vector2_83)
	{
		return new CryptoVector2(vector2_83);
	}

	private Vector2 Method00081(EncryptVector2 encryptVector2_1)
	{
		Vector2 result = default(Vector2);
		result.x = Method00193(encryptVector2_1.x);
		result.y = Method00193(encryptVector2_1.y);
		return result;
	}

	private float Method00193(int number1071)
	{
		Struct005 struct005_4 = new Struct005
		{
			number6 = (number1071 ^ cryptoKey)
		};
		return struct005_4.number5;
	}
}
