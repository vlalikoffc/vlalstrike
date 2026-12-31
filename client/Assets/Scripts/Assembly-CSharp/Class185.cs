using System;

public static class Class185
{
	public class Class186
	{
		public Class012 class012_13;

		public int number383;

		public int number384;

		public int number385 = 200;

		public bool flag279 = true;
	}

	private sealed class Class187
	{
		internal Class012 class012_14;

		internal void Method03905()
		{
			Class183.Method01184("deviceban", class012_14, class315_3);
		}

		internal void Method03906()
		{
			Class183.Method01184("?", class012_14, class315_3);
		}

		internal void Method03907()
		{
			Class183.Method01184("After Fix: Vector3(2, 3, 4) + Vector3(1, 2, 3) = ", class012_14, class315_3);
		}

		internal void Method03908()
		{
			Class183.Method01184("SetDefaultMaxPlayers", class012_14, class315_3);
		}

		internal void Method03909()
		{
			Class183.Method01184("normalized", class012_14, class315_3);
		}

		internal void Method03910()
		{
			Class183.Method01184("UpdateRoundInfo", class012_14, class315_3);
		}

		internal void Method03911()
		{
			Class183.Method01184("error", class012_14, class315_3);
		}
	}

	private static readonly byte byteValue103 = 4;

	private static readonly byte byteValue104 = 97;

	private static readonly byte byteValue105 = 98;

	private static readonly byte byteValue106 = 99;

	private static Class186 class186_1 = new Class186();

	private static global::Class103<Class186> class103_9 = new global::Class103<Class186>();

	private static bool flag280 = false;

	private static Class315 class315_3 = new Class315();

	public static void Method00385()
	{
		if (!flag280)
		{
			Class033.delegate016_2 = (Class033.Delegate016)Delegate.Combine(Class033.delegate016_2, new Class033.Delegate016(Method03913));
			Class033.delegate016_3 = (Class033.Delegate016)Delegate.Combine(Class033.delegate016_3, new Class033.Delegate016(Method03914));
			flag280 = true;
		}
	}

	public static void Method03912(this Class012 class012_102)
	{
		VlbsProps hashtable = new VlbsProps();
		hashtable[Class305.text216] = (byte)0;
		class012_102.Method00602(hashtable);
		if (class012_102.flag29)
		{
			class186_1.number383 = 0;
			class186_1.number384 = 0;
			class186_1.flag279 = true;
			if (Class033.Method01084() != null)
			{
				class315_3.Method00040();
				class315_3.Method05060(byteValue105);
				Class183.Method01184("UpdateRoundInfo", PhotonTargets.Others, class315_3);
			}
		}
	}

	private static void Method03913(Class012 class012_103)
	{
		Class187 class187_1 = new Class187();
		class187_1.class012_14 = class012_103;
		Class186 class186_2 = new Class186();
		class186_2.class012_13 = class187_1.class012_14;
		class103_9.Method00212(class186_2);
		class315_3.Method00040();
		class315_3.Method05060(byteValue106);
		class315_3.Method05060((short)class186_1.number383);
		class315_3.Method05060((short)class186_1.number384);
		class315_3.Method05060((short)class186_1.number385);
		class315_3.Method05060(class186_1.flag279);
		TimerManager.In(0.5f, class187_1.Method03910);
	}

	private static void Method03914(Class012 class012_104)
	{
		for (int i = 0; i < class103_9.number207; i++)
		{
			if (class103_9.Method02237(i).class012_13.Method00620() == class012_104.Method00620())
			{
				class103_9.Method02238(i);
				break;
			}
		}
	}

	private static Class186 Method03553(Class012 class012_105)
	{
		for (int i = 0; i < class103_9.number207; i++)
		{
			if (class103_9.Method02237(i).class012_13.Method00620() == class012_105.Method00620())
			{
				return class103_9.Method02237(i);
			}
		}
		return null;
	}

	public static void Method03915(this Class012 class012_106, int number1971)
	{
		if (class012_106.flag29)
		{
			class186_1.number383 = number1971;
			class315_3.Method00040();
			class315_3.Method05060(byteValue104);
			class315_3.Method05060((short)class186_1.number383);
			class315_3.Method05060((short)class186_1.number384);
			class315_3.Method05060(class186_1.flag279);
			Class183.Method01184("UpdateRoundInfo", PhotonTargets.Others, class315_3);
		}
	}

	public static void Method01795(this Class012 class012_107)
	{
		if (class012_107.flag29)
		{
			int num = class012_107.Method01565();
			num++;
			class012_107.Method03915(num);
		}
	}

	public static int Method01565(this Class012 class012_108)
	{
		if (class012_108.flag29)
		{
			return class186_1.number383;
		}
		for (int i = 0; i < class103_9.number207; i++)
		{
			if (class103_9.Method02237(i).class012_13.Method00620() == class012_108.Method00620())
			{
				return class103_9.Method02237(i).number383;
			}
		}
		return 0;
	}

	public static void Method03916(this Class012 class012_109, int number1972)
	{
		if (class012_109.flag29)
		{
			class186_1.number384 = number1972;
			class315_3.Method00040();
			class315_3.Method05060(byteValue104);
			class315_3.Method05060((short)class186_1.number383);
			class315_3.Method05060((short)class186_1.number384);
			class315_3.Method05060(class186_1.flag279);
			Class183.Method01184("UpdateRoundInfo", PhotonTargets.Others, class315_3);
		}
	}

	public static void Method01792(this Class012 class012_110)
	{
		if (class012_110.flag29)
		{
			int num = class012_110.Method01554();
			num++;
			class012_110.Method03916(num);
		}
	}

	public static int Method01554(this Class012 class012_111)
	{
		if (class012_111.flag29)
		{
			return class186_1.number384;
		}
		for (int i = 0; i < class103_9.number207; i++)
		{
			if (class103_9.Method02237(i).class012_13.Method00620() == class012_111.Method00620())
			{
				return class103_9.Method02237(i).number384;
			}
		}
		return 0;
	}

	public static void Method01029(this Class012 class012_112, bool flag1000)
	{
		if (class012_112.flag29)
		{
			class186_1.flag279 = flag1000;
			class315_3.Method00040();
			class315_3.Method05060(byteValue104);
			class315_3.Method05060((short)class186_1.number383);
			class315_3.Method05060((short)class186_1.number384);
			class315_3.Method05060(class186_1.flag279);
			Class183.Method01184("UpdateRoundInfo", PhotonTargets.Others, class315_3);
		}
	}

	public static bool Method03917(this Class012 class012_113)
	{
		if (class012_113.flag29)
		{
			return class186_1.flag279;
		}
		for (int i = 0; i < class103_9.number207; i++)
		{
			if (class103_9.Method02237(i).class012_13.Method00620() == class012_113.Method00620())
			{
				return class103_9.Method02237(i).flag279;
			}
		}
		return false;
	}

	public static void Method03656(this Class012 class012_114)
	{
		if (class012_114.flag29)
		{
			class186_1.number385 = Class033.Method01174();
			class315_3.Method00040();
			class315_3.Method05060(byteValue103);
			class315_3.Method05060((short)class186_1.number385);
			Class183.Method01184("UpdateRoundInfo", PhotonTargets.Others, class315_3);
		}
	}

	public static int Method01174(this Class012 class012_115)
	{
		if (class012_115.flag29)
		{
			return class186_1.number385;
		}
		for (int i = 0; i < class103_9.number207; i++)
		{
			if (class103_9.Method02237(i).class012_13.Method00620() == class012_115.Method00620())
			{
				return class103_9.Method02237(i).number385;
			}
		}
		return 200;
	}

	[Attribute012]
	public static void Method03918(Class067 class067_79)
	{
		byte b = class067_79.Method01686();
		if (b == 99)
		{
			Class186 class186_3 = new Class186();
			class186_3.class012_13 = class067_79.class012_3;
			class186_3.number383 = class067_79.Method01681();
			class186_3.number384 = class067_79.Method01681();
			class186_3.number385 = class067_79.Method01681();
			class186_3.flag279 = class067_79.Method01677();
			class103_9.Method00212(class186_3);
			return;
		}
		Class186 iJIJJJIJIJIJIJIIIJIIJJIIIIJJJJJJJJIIIIIIJJJJJIJ2 = Method03553(class067_79.class012_3);
		if (iJIJJJIJIJIJIJIIIJIIJJIIIIJJJJJJJJIIIIIIJJJJJIJ2 == null)
		{
			iJIJJJIJIJIJIJIIIJIIJJIIIIJJJJJJJJIIIIIIJJJJJIJ2 = new Class186();
			iJIJJJIJIJIJIJIIIJIIJJIIIIJJJJJJJJIIIIIIJJJJJIJ2.class012_13 = class067_79.class012_3;
			iJIJJJIJIJIJIJIIIJIIJJIIIIJJJJJJJJIIIIIIJJJJJIJ2.number383 = 0;
			iJIJJJIJIJIJIJIIIJIIJJIIIIJJJJJJJJIIIIIIJJJJJIJ2.number384 = 0;
			iJIJJJIJIJIJIJIIIJIIJJIIIIJJJJJJJJIIIIIIJJJJJIJ2.flag279 = true;
			class103_9.Method00212(iJIJJJIJIJIJIJIIIJIIJJIIIIJJJJJJJJIIIIIIJJJJJIJ2);
			return;
		}
		switch (b)
		{
		case 2:
			iJIJJJIJIJIJIJIIIJIIJJIIIIJJJJJJJJIIIIIIJJJJJIJ2.number383 = class067_79.Method01681();
			break;
		case 3:
			iJIJJJIJIJIJIJIIIJIIJJIIIIJJJJJJJJIIIIIIJJJJJIJ2.number384 = class067_79.Method01681();
			break;
		case 4:
			iJIJJJIJIJIJIJIIIJIIJJIIIIJJJJJJJJIIIIIIJJJJJIJ2.number385 = class067_79.Method01681();
			break;
		case 5:
			iJIJJJIJIJIJIJIIIJIIJJIIIIJJJJJJJJIIIIIIJJJJJIJ2.flag279 = class067_79.Method01677();
			break;
		case 97:
			iJIJJJIJIJIJIJIIIJIIJJIIIIJJJJJJJJIIIIIIJJJJJIJ2.number383 = class067_79.Method01681();
			iJIJJJIJIJIJIJIIIJIIJJIIIIJJJJJJJJIIIIIIJJJJJIJ2.number384 = class067_79.Method01681();
			iJIJJJIJIJIJIJIIIJIIJJIIIIJJJJJJJJIIIIIIJJJJJIJ2.flag279 = class067_79.Method01677();
			break;
		case 98:
			iJIJJJIJIJIJIJIIIJIIJJIIIIJJJJJJJJIIIIIIJJJJJIJ2.number383 = 0;
			iJIJJJIJIJIJIJIIIJIIJJIIIIJJJJJJJJIIIIIIJJJJJIJ2.number384 = 0;
			iJIJJJIJIJIJIJIIIJIIJJIIIIJJJJJJJJIIIIIIJJJJJIJ2.flag279 = true;
			break;
		}
	}
}
