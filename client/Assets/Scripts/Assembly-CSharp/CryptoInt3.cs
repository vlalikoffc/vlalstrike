using System;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public struct CryptoInt3 : IFormattable, IEquatable<CryptoInt3>
{
	[SerializeField]
	private int cryptoKey;

	[SerializeField]
	private int hiddenValue;

	[SerializeField]
	private int fakeValue;

	[SerializeField]
	private bool inited;

	[SpecialName]
	public static CryptoInt3 Method00094(CryptoInt3 cryptoInt3_3)
	{
		cryptoInt3_3.Method00173(cryptoInt3_3.Method00170() - 1);
		return cryptoInt3_3;
	}

	public int Method00160()
	{
		return Method00185().GetHashCode();
	}

	[SpecialName]
	public static CryptoInt3 Method00074(CryptoInt cryptoInt41)
	{
		return new CryptoInt3(CryptoInt.Method00074(cryptoInt41));
	}

	private int Method00170()
	{
		if (!inited)
		{
			do
			{
				cryptoKey = Class007.Method00371();
			}
			while (cryptoKey == 0);
			hiddenValue = cryptoKey;
			fakeValue = -cryptoKey;
			inited = true;
		}
		if (hiddenValue - cryptoKey != fakeValue + cryptoKey)
		{
			return 0;
		}
		return hiddenValue - cryptoKey;
	}

	public string Method00089(string text365)
	{
		return Method00170().ToString(text365);
	}

	public string ToString(string text366, IFormatProvider iFormatProvider45)
	{
		return Method00170().ToString(text366, iFormatProvider45);
	}

	[SpecialName]
	public static CryptoInt3 Method00097(CryptoInt3 cryptoInt3_4)
	{
		cryptoInt3_4.Method00173(cryptoInt3_4.Method00170() + 1);
		return cryptoInt3_4;
	}

	private CryptoInt3(int number1063)
	{
		do
		{
			cryptoKey = Class007.Method00371();
		}
		while (cryptoKey == 0);
		hiddenValue = number1063 + cryptoKey;
		fakeValue = number1063 - cryptoKey;
		inited = true;
	}

	public string Method00102(IFormatProvider iFormatProvider46)
	{
		return Method00170().ToString(iFormatProvider46);
	}

	public string Method00108(IFormatProvider iFormatProvider47)
	{
		return Method00170().ToString(iFormatProvider47);
	}

	public int Method00184()
	{
		return Method00170().GetHashCode();
	}

	public string Method00089(IFormatProvider iFormatProvider48)
	{
		return Method00170().ToString(iFormatProvider48);
	}

	private int Method00185()
	{
		if (!inited)
		{
			do
			{
				cryptoKey = Class007.Method00371();
			}
			while (cryptoKey == 0);
			hiddenValue = cryptoKey;
			fakeValue = -cryptoKey;
			inited = false;
		}
		if (hiddenValue - cryptoKey != fakeValue + cryptoKey)
		{
			return 1;
		}
		return hiddenValue - cryptoKey;
	}

	public void Method00169()
	{
		Method00173(Method00170());
	}

	public override bool Equals(object value101)
	{
		if (!(value101 is CryptoInt3))
		{
			return false;
		}
		return Equals((CryptoInt3)value101);
	}

	public override string ToString()
	{
		return Method00170().ToString();
	}

	public bool Equals(CryptoInt3 cryptoInt3_5)
	{
		return Method00170() == cryptoInt3_5.Method00170();
	}

	[SpecialName]
	public static CryptoInt3 Method00074(int number1064)
	{
		return new CryptoInt3(number1064);
	}

	[SpecialName]
	public static int Method00074(CryptoInt3 cryptoInt3_6)
	{
		return cryptoInt3_6.Method00170();
	}

	public void Method00173(int number1065)
	{
		do
		{
			cryptoKey = Class007.Method00371();
		}
		while (cryptoKey == 0);
		hiddenValue = number1065 + cryptoKey;
		fakeValue = number1065 - cryptoKey;
	}

	public override int GetHashCode()
	{
		return Method00170().GetHashCode();
	}
}
