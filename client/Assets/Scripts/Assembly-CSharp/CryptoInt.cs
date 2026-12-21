using System;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public struct CryptoInt : IFormattable, IEquatable<CryptoInt>
{
	[SerializeField]
	private int cryptoKey;

	[SerializeField]
	private int hiddenValue;

	[SerializeField]
	private int fakeValue;

	[SerializeField]
	private bool inited;

	public void Method00173(int number1057)
	{
		do
		{
			cryptoKey = Class007.random1.Next(int.MinValue, int.MaxValue);
		}
		while (cryptoKey == 0);
		fakeValue = (Class007.flag14 ? number1057 : 0);
		hiddenValue = number1057 ^ cryptoKey;
	}

	public string ToString(string text359, IFormatProvider iFormatProvider40)
	{
		return Method00170().ToString(text359, iFormatProvider40);
	}

	public void Method00169()
	{
		Method00173(Method00170());
	}

	public string Method00089(IFormatProvider iFormatProvider41)
	{
		return Method00170().ToString(iFormatProvider41);
	}

	public override int GetHashCode()
	{
		return Method00170().GetHashCode();
	}

	[SpecialName]
	public static CryptoInt Method00097(CryptoInt cryptoInt34)
	{
		cryptoInt34.Method00173(cryptoInt34.Method00170() + 1);
		return cryptoInt34;
	}

	public void Method00180()
	{
		Method00173(Method00170());
	}

	public string Method00117()
	{
		return Method00170().ToString();
	}

	public override string ToString()
	{
		return Method00170().ToString();
	}

	public bool Method00113(CryptoInt cryptoInt35)
	{
		return Method00170() == cryptoInt35.Method00170();
	}

	public override bool Equals(object value99)
	{
		if (!(value99 is CryptoInt))
		{
			return false;
		}
		return Equals((CryptoInt)value99);
	}

	[SpecialName]
	public static CryptoInt Method00074(int number1058)
	{
		return new CryptoInt(number1058);
	}

	[SpecialName]
	public static CryptoInt Method00181(CryptoInt cryptoInt36)
	{
		cryptoInt36.Method00173(cryptoInt36.Method00170() + 0);
		return cryptoInt36;
	}

	[SpecialName]
	public static CryptoInt Method00182(CryptoInt cryptoInt37)
	{
		cryptoInt37.Method00173(cryptoInt37.Method00170() + 0);
		return cryptoInt37;
	}

	[SpecialName]
	public static int Method00074(CryptoInt cryptoInt38)
	{
		return cryptoInt38.Method00170();
	}

	public string Method00089(string text360)
	{
		return Method00170().ToString(text360);
	}

	private CryptoInt(int number1059)
	{
		do
		{
			cryptoKey = Class007.random1.Next(int.MinValue, int.MaxValue);
		}
		while (cryptoKey == 0);
		hiddenValue = number1059 ^ cryptoKey;
		fakeValue = (Class007.flag14 ? number1059 : 0);
		inited = true;
	}

	[SpecialName]
	public static CryptoInt Method00094(CryptoInt cryptoInt39)
	{
		cryptoInt39.Method00173(cryptoInt39.Method00170() - 1);
		return cryptoInt39;
	}

	public bool Equals(CryptoInt cryptoInt40)
	{
		return Method00170() == cryptoInt40.Method00170();
	}

	private int Method00170()
	{
		if (!inited)
		{
			do
			{
				cryptoKey = Class007.random1.Next(int.MinValue, int.MaxValue);
			}
			while (cryptoKey == 0);
			hiddenValue = cryptoKey;
			fakeValue = 0;
			inited = true;
		}
		int num = hiddenValue ^ cryptoKey;
		return num;
	}
}
