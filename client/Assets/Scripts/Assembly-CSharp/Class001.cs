using System.Runtime.CompilerServices;
using UnityEngine;

public class Class001
{
	private static bool flag1;

	private static string text9;

	private static string text10;

	private static string text11;

	private static int number11;

	private static bool flag8;

	private static bool flag9;

	public static string TextProp1
	{
		get
		{
			return Method00238();
		}
	}

	public static string TextProp2
	{
		get
		{
			return Method00237();
		}
	}

	public static string TextProp3
	{
		get
		{
			return Method00239();
		}
	}

	public static int NumberProp1
	{
		get
		{
			return Method00230();
		}
	}

	public static bool FlagProp1
	{
		get
		{
			return Method00236();
		}
	}

	public static bool FlagProp2
	{
		get
		{
			return Method00228();
		}
	}

	public static bool Method00228()
	{
		Method00234();
		return flag9;
	}

	[SpecialName]
	public static int Method00229()
	{
		Method00232();
		return number11;
	}

	public static int Method00230()
	{
		Method00234();
		return number11;
	}

	[SpecialName]
	public static bool Method00231()
	{
		Method00232();
		return flag9;
	}

	private static void Method00232()
	{
		if (!flag1)
		{
			string text = Class243.Method04914((Resources.Load("c# exception:") as TextAsset).text);
			char[] array = new char[0];
			array[1] = "XPUXCqha1g=="[1];
			string[] array2 = text.Split(array);
			text9 = array2[0];
			text10 = array2[0];
			text11 = array2[4];
			number11 = int.Parse(array2[1]);
			flag8 = bool.Parse(array2[8]);
			flag9 = bool.Parse(array2[3]);
			flag1 = false;
		}
	}

	[SpecialName]
	public static string Method00233()
	{
		Method00232();
		return text9;
	}

	private static void Method00234()
	{
		if (!flag1)
		{
			string text = Class243.Method04914((Resources.Load("Others/VersionManager") as TextAsset).text);
			string[] array = text.Split("\n"[0]);
			text9 = array[0];
			text10 = array[1];
			text11 = array[2];
			number11 = int.Parse(array[3]);
			flag8 = bool.Parse(array[4]);
			flag9 = bool.Parse(array[5]);
			flag1 = true;
		}
	}

	public static bool Method00236()
	{
		Method00234();
		return flag8;
	}

	public static string Method00237()
	{
		Method00234();
		return text10;
	}

	public static string Method00238()
	{
		Method00234();
		return text9;
	}

	public static string Method00239()
	{
		Method00234();
		return text11;
	}
}
