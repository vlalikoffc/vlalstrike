using System;
using System.Security.Cryptography;
using System.Text;

public static class Class007
{
	public static string text14;

	public static byte[] arrayOfbyteValue1;

	public static Random random1;

	public static bool flag14;

	private static int number17;

	private static int number18;

	private static int number19;

	public static int NumberProp2
	{
		get
		{
			return Method00367();
		}
	}

	static Class007()
	{
		text14 = "^8b1v]x4";
		arrayOfbyteValue1 = new byte[5] { 1, 61, 42, 250, 125 };
		random1 = new Random();
		flag14 = false;
		number19 = 0;
		number17 = DateTime.Now.Millisecond;
		number18 = number17;
	}

	public static int Method00367()
	{
		if (number19 == 0)
		{
			number19 = Method00371(1, 10);
		}
		return number19;
	}

	public static string Method00370(int number1089)
	{
		return Method00370(BitConverter.GetBytes(number1089));
	}

	public static string Method00370(string text414)
	{
		UTF8Encoding uTF8Encoding = new UTF8Encoding();
		return Method00370(uTF8Encoding.GetBytes(text414));
	}

	public static string Method00370(byte[] arrayOfbyteValue36)
	{
		MD5CryptoServiceProvider mD5CryptoServiceProvider = new MD5CryptoServiceProvider();
		byte[] array = mD5CryptoServiceProvider.ComputeHash(arrayOfbyteValue36);
		string text = string.Empty;
		for (int i = 0; i < array.Length; i++)
		{
			text += Convert.ToString(array[i], 16).PadLeft(2, '0');
		}
		return text.PadLeft(32, '0');
	}

	public static int Method00371()
	{
		number18 ^= number18 << 21;
		number18 ^= number18 >> 3;
		number18 ^= number18 << 4;
		return number18;
	}

	public static int Method00371(int number1091, int number1090)
	{
		number18 ^= number18 << 21;
		number18 ^= number18 >> 3;
		number18 ^= number18 << 4;
		return (int)(((float)number18 / 2.1474836E+09f + 1f) / 2f * (float)(number1090 - number1091) + (float)number1091);
	}
}
