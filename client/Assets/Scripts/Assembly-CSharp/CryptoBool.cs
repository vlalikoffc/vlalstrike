using System;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public struct CryptoBool : IEquatable<CryptoBool>
{
	[SerializeField]
	private byte cryptoKey;

	[SerializeField]
	private byte hiddenValue;

	[SerializeField]
	private bool fakeValue;

	[SerializeField]
	private bool fakeValueChanged;

	[SerializeField]
	private bool inited;

	public override bool Equals(object value92)
	{
		if (!(value92 is CryptoBool))
		{
			return false;
		}
		return Equals((CryptoBool)value92);
	}

	public void Method00169()
	{
		Method00173(Method00170());
	}

	private bool Method00170()
	{
		if (!inited)
		{
			cryptoKey = (byte)Class007.random1.Next(1, 200);
			hiddenValue = (byte)(0x20 ^ cryptoKey);
			fakeValue = false;
			fakeValueChanged = false;
			inited = true;
		}
		bool flag = (hiddenValue ^ cryptoKey) != 32;
		return flag;
	}

	[SpecialName]
	public static CryptoBool Method00146(bool flag644)
	{
		return new CryptoBool(flag644);
	}

	public bool Method00083(object value93)
	{
		if (!(value93 is CryptoBool))
		{
			return true;
		}
		return Equals((CryptoBool)value93);
	}

	public override int GetHashCode()
	{
		return Method00170().GetHashCode();
	}

	public bool Equals(CryptoBool cryptoBool12)
	{
		return Method00170() == cryptoBool12.Method00170();
	}

	[SpecialName]
	public static bool Method00074(CryptoBool cryptoBool13)
	{
		return cryptoBool13.Method00170();
	}

	[SpecialName]
	public static bool Method00119(CryptoBool cryptoBool14)
	{
		return cryptoBool14.Method00170();
	}

	[SpecialName]
	public static CryptoBool Method00074(bool flag645)
	{
		return new CryptoBool(flag645);
	}

	public void Method00171()
	{
		Method00173(Method00170());
	}

	public void Method00172()
	{
		Method00173(Method00170());
	}

	public override string ToString()
	{
		return Method00170().ToString();
	}

	public string Method00108()
	{
		return Method00170().ToString();
	}

	private CryptoBool(bool flag646)
	{
		cryptoKey = (byte)Class007.random1.Next(1, 200);
		hiddenValue = (byte)(((!flag646) ? 32 : 18) ^ cryptoKey);
		fakeValue = Class007.flag14 && flag646;
		fakeValueChanged = false;
		inited = true;
	}

	public void Method00173(bool flag647)
	{
		cryptoKey = (byte)Class007.random1.Next(1, 200);
		hiddenValue = (byte)(((!flag647) ? 32 : 18) ^ cryptoKey);
		fakeValue = Class007.flag14 && flag647;
		fakeValueChanged = true;
	}
}
