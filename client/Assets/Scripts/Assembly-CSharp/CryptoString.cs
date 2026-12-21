using System;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public struct CryptoString : IEquatable<CryptoString>
{
	[SerializeField]
	private byte[] cryptoKey;

	[SerializeField]
	private byte[] hiddenValue;

	[SerializeField]
	private string fakeValue;

	[SerializeField]
	private bool inited;

	public int Length
	{
		get
		{
			return Method00170().Length;
		}
	}

	private string Method00170()
	{
		if (!inited)
		{
			cryptoKey = new byte[Class007.random1.Next(10, 30)];
			Class007.random1.NextBytes(cryptoKey);
			hiddenValue = new byte[0];
			fakeValue = string.Empty;
			inited = true;
		}
		byte[] array = new byte[hiddenValue.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = (byte)(hiddenValue[i] ^ cryptoKey[i % cryptoKey.Length]);
		}
		string text = Method00133(array);
		return text;
	}

	public bool Method00186(string text367)
	{
		return Method00170().Contains(text367);
	}

	public override string ToString()
	{
		return Method00170().ToString();
	}

	public void Method00173(string text368)
	{
		cryptoKey = new byte[Class007.random1.Next(10, 30)];
		Class007.random1.NextBytes(cryptoKey);
		hiddenValue = Method00139(text368);
		for (int i = 0; i < hiddenValue.Length; i++)
		{
			hiddenValue[i] ^= cryptoKey[i % cryptoKey.Length];
		}
		fakeValue = ((!Class007.flag14) ? string.Empty : text368);
	}

	[SpecialName]
	public static string Method00114(CryptoString cryptoString4)
	{
		return cryptoString4.Method00170();
	}

	public bool Method00127(object value102)
	{
		if (!(value102 is CryptoString))
		{
			return false;
		}
		return Method00079((CryptoString)value102);
	}

	public bool Method00113(CryptoString cryptoString5)
	{
		return Method00170() == cryptoString5.Method00170();
	}

	public override bool Equals(object value103)
	{
		if (!(value103 is CryptoString))
		{
			return false;
		}
		return Equals((CryptoString)value103);
	}

	private CryptoString(string text369)
	{
		cryptoKey = new byte[Class007.random1.Next(10, 30)];
		Class007.random1.NextBytes(cryptoKey);
		hiddenValue = Method00139(text369);
		for (int i = 0; i < hiddenValue.Length; i++)
		{
			hiddenValue[i] ^= cryptoKey[i % cryptoKey.Length];
		}
		fakeValue = ((!Class007.flag14) ? string.Empty : text369);
		inited = true;
	}

	public override int GetHashCode()
	{
		return Method00170().GetHashCode();
	}

	public bool Method00079(CryptoString cryptoString6)
	{
		return Method00170() == cryptoString6.Method00170();
	}

	public bool Equals(CryptoString cryptoString7)
	{
		return Method00170() == cryptoString7.Method00170();
	}

	[SpecialName]
	public static CryptoString Method00074(string text370)
	{
		return new CryptoString(text370);
	}

	[SpecialName]
	public static string Method00074(CryptoString cryptoString8)
	{
		return cryptoString8.Method00170();
	}

	public static byte[] Method00139(string text371)
	{
		byte[] array = new byte[text371.Length * 2];
		Buffer.BlockCopy(text371.ToCharArray(), 0, array, 0, array.Length);
		return array;
	}

	public bool Method00187(string text372)
	{
		return Method00170().Contains(text372);
	}

	public static string Method00133(byte[] arrayOfbyteValue35)
	{
		char[] array = new char[arrayOfbyteValue35.Length / 2];
		Buffer.BlockCopy(arrayOfbyteValue35, 0, array, 0, arrayOfbyteValue35.Length);
		return new string(array);
	}
}
