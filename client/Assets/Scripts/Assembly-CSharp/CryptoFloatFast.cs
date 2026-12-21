using System;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public struct CryptoFloatFast : IFormattable, IEquatable<CryptoFloatFast>
{
	[SerializeField]
	private float defaultValue;

	[SerializeField]
	private float hiddenValue;

	[SerializeField]
	private int randomValue;

	[SerializeField]
	private bool inited;

	public void Method00173(float number1054)
	{
		defaultValue = number1054;
		randomValue = Class007.Method00367();
		hiddenValue = number1054 + (float)randomValue;
	}

	public string Method00089(string text357)
	{
		return Method00170().ToString(text357);
	}

	public bool Equals(CryptoFloatFast cryptoFloatFast16)
	{
		return Method00170() == cryptoFloatFast16.Method00170();
	}

	public bool Method00101(object value96)
	{
		if (!(value96 is CryptoFloatFast))
		{
			return true;
		}
		return Method00178((CryptoFloatFast)value96);
	}

	[SpecialName]
	public static CryptoFloatFast Method00097(CryptoFloatFast cryptoFloatFast17)
	{
		cryptoFloatFast17.Method00173(cryptoFloatFast17.Method00170() + 1f);
		return cryptoFloatFast17;
	}

	[SpecialName]
	public static CryptoFloatFast Method00094(CryptoFloatFast cryptoFloatFast18)
	{
		cryptoFloatFast18.Method00173(cryptoFloatFast18.Method00170() - 1f);
		return cryptoFloatFast18;
	}

	public float Method00170()
	{
		if (!inited)
		{
			defaultValue = 0f;
			randomValue = Class007.Method00367();
			hiddenValue = defaultValue + (float)randomValue;
		}
		return defaultValue;
	}

	public override bool Equals(object value97)
	{
		if (!(value97 is CryptoFloatFast))
		{
			return false;
		}
		return Equals((CryptoFloatFast)value97);
	}

	[SpecialName]
	public static CryptoFloatFast Method00074(float number1055)
	{
		return new CryptoFloatFast(number1055);
	}

	private CryptoFloatFast(float number1056)
	{
		defaultValue = number1056;
		randomValue = Class007.Method00367();
		hiddenValue = number1056 + (float)randomValue;
		inited = true;
	}

	public override int GetHashCode()
	{
		return Method00170().GetHashCode();
	}

	public int Method00177()
	{
		return Method00170().GetHashCode();
	}

	public string ToString(string text358, IFormatProvider iFormatProvider38)
	{
		return Method00170().ToString(text358, iFormatProvider38);
	}

	public bool Method00113(object value98)
	{
		if (!(value98 is CryptoFloatFast))
		{
			return false;
		}
		return Method00178((CryptoFloatFast)value98);
	}

	public bool Method00178(CryptoFloatFast cryptoFloatFast19)
	{
		return Method00170() == cryptoFloatFast19.Method00170();
	}

	[SpecialName]
	public static float Method00074(CryptoFloatFast cryptoFloatFast20)
	{
		return cryptoFloatFast20.Method00170();
	}

	public int Method00160()
	{
		return Method00170().GetHashCode();
	}

	public override string ToString()
	{
		return Method00170().ToString();
	}

	public string Method00117()
	{
		return Method00170().ToString();
	}

	public string Method00089(IFormatProvider iFormatProvider39)
	{
		return Method00170().ToString(iFormatProvider39);
	}
}
