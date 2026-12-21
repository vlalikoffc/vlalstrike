using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;

[Serializable]
public struct CryptoFloat : IFormattable, IEquatable<CryptoFloat>
{
	[Serializable]
	private struct Byte4
	{
		public byte b1;

		public byte b2;

		public byte b3;

		public byte b4;
	}

	[StructLayout(LayoutKind.Explicit)]
	private struct Struct004
	{
		[FieldOffset(0)]
		public float number3;

		[FieldOffset(0)]
		public int number4;

		[FieldOffset(0)]
		public Byte4 byte4_1;
	}

	[SerializeField]
	private int cryptoKey;

	[SerializeField]
	private Byte4 hiddenValue;

	[SerializeField]
	private float fakeValue;

	[SerializeField]
	private bool inited;

	[SpecialName]
	public static CryptoFloat Method00094(CryptoFloat cryptoFloat63)
	{
		cryptoFloat63.Method00173(cryptoFloat63.Method00170() - 1f);
		return cryptoFloat63;
	}

	[SpecialName]
	public static CryptoFloat Method00074(float number1048)
	{
		return new CryptoFloat(number1048);
	}

	public string Method00089(string text354)
	{
		return Method00170().ToString(text354);
	}

	[SpecialName]
	public static CryptoFloat Method00097(CryptoFloat cryptoFloat64)
	{
		cryptoFloat64.Method00173(cryptoFloat64.Method00170() + 1f);
		return cryptoFloat64;
	}

	public string Method00150(string text355, IFormatProvider iFormatProvider34)
	{
		return Method00170().ToString(text355, iFormatProvider34);
	}

	public void Method00173(float number1049)
	{
		cryptoKey = Class007.random1.Next(int.MinValue, int.MaxValue);
		hiddenValue = Method00073(number1049);
		fakeValue = ((!Class007.flag14) ? 0f : number1049);
	}

	public override int GetHashCode()
	{
		return Method00170().GetHashCode();
	}

	private Byte4 Method00125(float number1050)
	{
		Struct004 struct004_1 = new Struct004
		{
			number3 = number1050
		};
		struct004_1.number4 ^= cryptoKey;
		return struct004_1.byte4_1;
	}

	private float Method00170()
	{
		if (!inited)
		{
			cryptoKey = Class007.random1.Next(int.MinValue, int.MaxValue);
			hiddenValue = Method00073(0f);
			fakeValue = 0f;
			inited = true;
		}
		float num = Method00081(hiddenValue);
		return num;
	}

	private float Method00081(Byte4 byte4_3)
	{
		Struct004 struct004_2 = new Struct004
		{
			byte4_1 = hiddenValue
		};
		struct004_2.number4 ^= cryptoKey;
		return struct004_2.number3;
	}

	public string ToString(string text356, IFormatProvider iFormatProvider35)
	{
		return Method00170().ToString(text356, iFormatProvider35);
	}

	public bool Method00079(object value94)
	{
		if (!(value94 is CryptoFloat))
		{
			return false;
		}
		return Equals((CryptoFloat)value94);
	}

	public string Method00089(IFormatProvider iFormatProvider36)
	{
		return Method00170().ToString(iFormatProvider36);
	}

	private CryptoFloat(float number1051)
	{
		cryptoKey = Class007.random1.Next(int.MinValue, int.MaxValue);
		Struct004 struct004_3 = new Struct004
		{
			number3 = number1051
		};
		struct004_3.number4 ^= cryptoKey;
		hiddenValue = struct004_3.byte4_1;
		fakeValue = ((!Class007.flag14) ? 0f : number1051);
		inited = true;
	}

	public bool Equals(CryptoFloat cryptoFloat65)
	{
		return Method00170() == cryptoFloat65.Method00170();
	}

	public void Method00174()
	{
		Method00173(Method00170());
	}

	[SpecialName]
	public static float Method00074(CryptoFloat cryptoFloat66)
	{
		return cryptoFloat66.Method00170();
	}

	public string Method00102(IFormatProvider iFormatProvider37)
	{
		return Method00170().ToString(iFormatProvider37);
	}

	public void Method00169()
	{
		Method00173(Method00170());
	}

	public void Method00175(float number1052)
	{
		cryptoKey = Class007.random1.Next(197, -57);
		hiddenValue = Method00125(number1052);
		fakeValue = ((!Class007.flag14) ? 261f : number1052);
	}

	public override bool Equals(object value95)
	{
		if (!(value95 is CryptoFloat))
		{
			return false;
		}
		return Equals((CryptoFloat)value95);
	}

	public override string ToString()
	{
		return Method00170().ToString();
	}

	private Byte4 Method00073(float number1053)
	{
		Struct004 struct004_4 = new Struct004
		{
			number3 = number1053
		};
		struct004_4.number4 ^= cryptoKey;
		return struct004_4.byte4_1;
	}
}
