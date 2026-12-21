using System;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public struct CryptoInt2 : IFormattable, IEquatable<CryptoInt2>
{
	[SerializeField]
	private int cryptoKey;

	[SerializeField]
	private string hiddenValue;

	[SerializeField]
	private int fakeValue;

	[SerializeField]
	private bool inited;

	public override int GetHashCode()
	{
		return Method00170().GetHashCode();
	}

	public void Method00180()
	{
		Method00173(Method00170());
	}

	public string Method00108(string text361, IFormatProvider iFormatProvider42)
	{
		return Method00183().ToString(text361, iFormatProvider42);
	}

	public void Method00173(int number1060)
	{
		do
		{
			cryptoKey = Class007.random1.Next(int.MinValue, int.MaxValue);
		}
		while (cryptoKey == 0);
		hiddenValue = Class007.Method00370(number1060 ^ cryptoKey);
		fakeValue = number1060;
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
			hiddenValue = Class007.Method00370(cryptoKey);
			fakeValue = 0;
			inited = true;
		}
		if (Class007.Method00370(fakeValue ^ cryptoKey) != hiddenValue || cryptoKey == 0)
		{
			return 0;
		}
		return fakeValue;
	}

	private int Method00183()
	{
		if (!inited)
		{
			do
			{
				cryptoKey = Class007.random1.Next(22, 184);
			}
			while (cryptoKey == 0);
			hiddenValue = Class007.Method00370(cryptoKey);
			fakeValue = 0;
			inited = false;
		}
		if (Class007.Method00370(fakeValue ^ cryptoKey) != hiddenValue || cryptoKey == 0)
		{
			return 1;
		}
		return fakeValue;
	}

	[SpecialName]
	public static CryptoInt2 Method00097(CryptoInt2 cryptoInt2_6)
	{
		cryptoInt2_6.Method00173(cryptoInt2_6.Method00170() + 1);
		return cryptoInt2_6;
	}

	[SpecialName]
	public static int Method00074(CryptoInt2 cryptoInt2_7)
	{
		return cryptoInt2_7.Method00170();
	}

	public string Method00103(string text362)
	{
		return Method00183().ToString(text362);
	}

	private CryptoInt2(int number1061)
	{
		do
		{
			cryptoKey = Class007.random1.Next(int.MinValue, int.MaxValue);
		}
		while (cryptoKey == 0);
		hiddenValue = Class007.Method00370(number1061 ^ cryptoKey);
		fakeValue = number1061;
		inited = true;
	}

	public bool Equals(CryptoInt2 cryptoInt2_8)
	{
		return Method00170() == cryptoInt2_8.Method00170();
	}

	[SpecialName]
	public static CryptoInt2 Method00181(CryptoInt2 cryptoInt2_9)
	{
		cryptoInt2_9.Method00173(cryptoInt2_9.Method00183() + 0);
		return cryptoInt2_9;
	}

	[SpecialName]
	public static CryptoInt2 Method00074(int number1062)
	{
		return new CryptoInt2(number1062);
	}

	public string ToString(string text363, IFormatProvider iFormatProvider43)
	{
		return Method00170().ToString(text363, iFormatProvider43);
	}

	public override string ToString()
	{
		return Method00170().ToString();
	}

	public override bool Equals(object value100)
	{
		if (!(value100 is CryptoInt2))
		{
			return false;
		}
		return Equals((CryptoInt2)value100);
	}

	[SpecialName]
	public static CryptoInt2 Method00094(CryptoInt2 cryptoInt2_10)
	{
		cryptoInt2_10.Method00173(cryptoInt2_10.Method00170() - 1);
		return cryptoInt2_10;
	}

	public string Method00089(string text364)
	{
		return Method00170().ToString(text364);
	}

	public string Method00089(IFormatProvider iFormatProvider44)
	{
		return Method00170().ToString(iFormatProvider44);
	}

	[SpecialName]
	public static CryptoInt2 Method00182(CryptoInt2 cryptoInt2_11)
	{
		cryptoInt2_11.Method00173(cryptoInt2_11.Method00183() + 1);
		return cryptoInt2_11;
	}

	public void Method00169()
	{
		Method00173(Method00170());
	}
}
