
internal static class Class305
{
	public static string text216 = "t";

	public static string text217 = "l";

	public static string text218 = "c";

	public static string text219 = "p";

	public static string text220 = "d";

	public static string text221 = "k";

	public static string text222 = "de";

	public static string text223 = "pl";

	public static string text224 = "a";

	public static string text225 = "g";

	public static string text226 = "o";

	public static string text227 = "r";

	public static string text228 = "s";

	public static string text229 = "p";

	public static string text230 = "of";

	public static string text231 = "ml";

	public static string text232 = "c1";

	public static string text233 = "c2";

	public static string text234 = "c3";

	public const string text235 = "pm";

	public const string text236 = "ns";

	public static void Method01022(this Class012 class012_152, Enum092 enum092_52)
	{
		VlbsProps hashtable = new VlbsProps();
		hashtable[text216] = (byte)enum092_52;
		class012_152.Method00602(hashtable);
	}

	public static Enum092 Method05803(this Class012 class012_153)
	{
		object value;
		if (class012_153.Method00608().TryGetValue(text216, out value))
		{
			return (Enum092)(byte)value;
		}
		return Enum092.None;
	}

	public static void Method05804(this Class012 class012_154, int number2515)
	{
		VlbsProps hashtable = new VlbsProps();
		hashtable[text217] = (byte)number2515;
		class012_154.Method00602(hashtable);
	}

	public static int Method01572(this Class012 class012_155)
	{
		object value;
		if (class012_155.Method00608().TryGetValue(text217, out value))
		{
			return (byte)value;
		}
		return 1;
	}

	public static void Method05805(this Class012 class012_156, string text1537)
	{
		VlbsProps hashtable = new VlbsProps();
		hashtable[text218] = text1537;
		class012_156.Method00602(hashtable);
	}

	public static string Method01539(this Class012 class012_157)
	{
		object value;
		if (class012_157.Method00608().TryGetValue(text218, out value))
		{
			return (string)value;
		}
		return string.Empty;
	}

	public static void Method05806(this Class012 class012_158, int number2516)
	{
		VlbsProps hashtable = new VlbsProps();
		hashtable[text223] = number2516;
		class012_158.Method00602(hashtable);
	}

	public static int Method05807(this Class012 class012_159)
	{
		object value;
		if (class012_159.Method00608().TryGetValue(text223, out value))
		{
			return (int)value;
		}
		return 0;
	}

	public static void Method05808(this Class012 class012_160, string text1538)
	{
		VlbsProps hashtable = new VlbsProps();
		hashtable[text224] = text1538;
		class012_160.Method00602(hashtable);
	}

	public static string Method05809(this Class012 class012_161)
	{
		object value;
		if (class012_161.Method00608().TryGetValue(text224, out value))
		{
			return (string)value;
		}
		return string.Empty;
	}

	public static void Method05810(this Class025 class025_3, GameMode gameMode30)
	{
		VlbsProps hashtable = new VlbsProps();
		hashtable[text225] = (byte)gameMode30;
		class025_3.Method00602(hashtable);
	}

	public static GameMode Method05811(this Class025 class025_4)
	{
		object value;
		if (class025_4.Method00608().TryGetValue(text225, out value))
		{
			return (GameMode)(byte)value;
		}
		return GameMode.TeamDeathmatch;
	}

	public static void Method05812(this Class025 class025_5, int number2517)
	{
		VlbsProps hashtable = new VlbsProps();
		hashtable[text226] = (byte)number2517;
		class025_5.Method00602(hashtable);
	}

	public static int Method05813(this Class025 class025_6)
	{
		object value;
		if (class025_6.Method00608().TryGetValue(text226, out value))
		{
			return (byte)value;
		}
		return 1;
	}

	public static void Method05814(this Class025 class025_7, Enum017 enum017_3)
	{
		VlbsProps hashtable = new VlbsProps();
		hashtable[text227] = (byte)enum017_3;
		class025_7.Method00602(hashtable);
	}

	public static Enum017 Method05815(this Class025 class025_8)
	{
		object value;
		if (class025_8.Method00608().TryGetValue(text227, out value))
		{
			return (Enum017)(byte)value;
		}
		return Enum017.WaitPlayer;
	}

	public static GameMode Method05811(this Class329 class329_21)
	{
		object value;
		if (class329_21.Method00608().TryGetValue(text225, out value))
		{
			return (GameMode)(byte)value;
		}
		return GameMode.TeamDeathmatch;
	}

	public static string Method05497(this Class329 class329_22)
	{
		object value;
		if (class329_22.Method00608().TryGetValue(text228, out value))
		{
			return (string)value;
		}
		return string.Empty;
	}

	public static int Method05813(this Class329 class329_23)
	{
		object value;
		if (class329_23.Method00608().TryGetValue(text226, out value))
		{
			return (byte)value;
		}
		return 1;
	}

	public static VlbsProps Method05816(this Class329 class329_24, string text1539, GameMode gameMode31, bool flag1203)
	{
		VlbsProps hashtable = new VlbsProps();
		hashtable[text229] = text1539;
		hashtable[text225] = (byte)gameMode31;
		hashtable[text230] = flag1203;
		return hashtable;
	}

	public static string Method05817(this Class329 class329_25)
	{
		object value;
		if (class329_25.Method00608().TryGetValue(text229, out value))
		{
			return (string)value;
		}
		return string.Empty;
	}

	public static bool Method05818(this Class329 class329_26)
	{
		object value;
		if (class329_26.Method00608().TryGetValue(text229, out value))
		{
			return !string.IsNullOrEmpty((string)value);
		}
		return false;
	}

	public static int Method05819(this Class329 class329_27)
	{
		object value;
		if (class329_27.Method00608().TryGetValue(text233, out value))
		{
			return (int)value;
		}
		return 0;
	}

	public static string Method05820(this Class329 class329_28)
	{
		object value;
		if (class329_28.Method00608().TryGetValue(text234, out value))
		{
			return (string)value;
		}
		return string.Empty;
	}

	public static int[] Method05821(this Class329 class329_29)
	{
		object value;
		if (class329_29.Method00608().TryGetValue(text232, out value))
		{
			return (int[])value;
		}
		return new int[0];
	}

	public static bool Method05822(this Class329 class329_30)
	{
		object value;
		if (class329_30.Method00608().TryGetValue(text233, out value))
		{
			return ((int)value != 0) ? true : false;
		}
		return false;
	}

	public static bool Method05823(this Class329 class329_31)
	{
		object value;
		if (class329_31 != null && class329_31.Method00608().TryGetValue(text230, out value))
		{
			return (bool)value;
		}
		return false;
	}

	public static void Method05824(this Class025 class025_9, byte byteValue244)
	{
		VlbsProps hashtable = new VlbsProps();
		hashtable[text231] = byteValue244;
		class025_9.Method00602(hashtable);
	}

	public static byte Method05825(this Class329 class329_32)
	{
		object value;
		if (class329_32.Method00608().TryGetValue(text231, out value))
		{
			return (byte)value;
		}
		return 1;
	}
}
