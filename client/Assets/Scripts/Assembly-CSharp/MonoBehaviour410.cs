using System;
using UnityEngine;

public class MonoBehaviour410 : MonoBehaviour
{
	public class Class368
	{
		public bool flag590;

		public bool flag591;

		public float number891;

		public Action callback238;
	}

	public GameObject gameObject157;

	public MonoBehaviour419 monoBehaviour419_166;

	public MonoBehaviour419 monoBehaviour419_167;

	public MonoBehaviour419 monoBehaviour419_168;

	public MonoBehaviour419 monoBehaviour419_169;

	public MonoBehaviour419 monoBehaviour419_170;

	public static Class368 class368_1 = new Class368();

	private static MonoBehaviour410 monoBehaviour410_1;

	private static bool warnedSuspiciousTimer;

	private static void WarnIfSuspiciousTimer(float duration)
	{
		if (duration >= 0f && duration <= 86400f)
		{
			warnedSuspiciousTimer = false;
			return;
		}
		if (warnedSuspiciousTimer)
		{
			return;
		}
		warnedSuspiciousTimer = true;
		Debug.LogWarning("[VLBS] Suspicious timer duration: " + duration + "s");
	}

	public static void Method06970(float number2918, Action callback511)
	{
		Method06970(number2918, true, callback511);
	}

	public static void Method06971()
	{
		if (CryptoInt.Method00074(MonoBehaviour309.cryptoInt23) <= MonoBehaviour403.int0)
		{
			monoBehaviour410_1.monoBehaviour419_166.Method03820("OnKilledPlayer");
		}
		else
		{
			monoBehaviour410_1.monoBehaviour419_166.Method03820(Class137.Method00607(CryptoInt.Method00074(MonoBehaviour309.cryptoInt23)));
		}
		monoBehaviour410_1.monoBehaviour419_167.Method03820(Class137.Method00607(CryptoInt.Method00074(MonoBehaviour309.cryptoInt24)));
		monoBehaviour410_1.monoBehaviour419_168.Method03820(Class137.Method00607(CryptoInt.Method00074(MonoBehaviour309.cryptoInt25)));
		monoBehaviour410_1.Method06975();
	}

	public static void Method06972(bool flag1368)
	{
		MonoBehaviour005.Method00372<Struct016>("DeadPlayer", monoBehaviour410_1.Method06974);
		MonoBehaviour383.Method06591(monoBehaviour410_1.Method06974);
		monoBehaviour410_1.gameObject157.SetActive(flag1368);
		monoBehaviour410_1.Method06974();
	}

	public static void Method06973(bool flag1369)
	{
		TimerManager.Cancel("UIScoreTimer");
		class368_1.flag590 = false;
		if (flag1369 && class368_1.callback238 != null)
		{
			class368_1.callback238();
		}
	}

	private void Method06974()
	{
		Method06974(0, false);
	}

	private void Method06974(int number2919, bool flag1370)
	{
		int num = 0;
		int num2 = 0;
		Class012[] array = Class033.Method01089();
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].Method05803() == Enum092.Blue && !array[i].Method03917())
			{
				num2++;
			}
			else if (array[i].Method05803() == Enum092.Red && !array[i].Method03917())
			{
				num++;
			}
		}
		monoBehaviour419_169.Method03820(Class137.Method00607(num2));
		monoBehaviour419_170.Method03820(Class137.Method00607(num));
	}

	private void OnDisable()
	{
		MonoBehaviour383.Method06599(Method06974);
		class368_1 = new Class368();
	}

	public static void Method01596()
	{
		if (CryptoInt.Method00074(MonoBehaviour309.cryptoInt23) <= MonoBehaviour403.int0)
		{
			monoBehaviour410_1.monoBehaviour419_166.Method03820("-");
		}
		else
		{
			monoBehaviour410_1.monoBehaviour419_166.Method03820(Class137.Method00607(CryptoInt.Method00074(MonoBehaviour309.cryptoInt23)));
		}
		monoBehaviour410_1.monoBehaviour419_167.Method03820(Class137.Method00607(CryptoInt.Method00074(MonoBehaviour309.cryptoInt24)));
		monoBehaviour410_1.monoBehaviour419_168.Method03820(Class137.Method00607(CryptoInt.Method00074(MonoBehaviour309.cryptoInt25)));
		monoBehaviour410_1.Method06974();
	}

	private void Method06975()
	{
		Method06978(1, false);
	}

	public static void Method06972(bool flag1371, int number2920)
	{
		MonoBehaviour005.Method00372<Struct016>("DeadPlayer", monoBehaviour410_1.Method06974);
		MonoBehaviour383.Method06591(monoBehaviour410_1.Method06974);
		monoBehaviour410_1.gameObject157.SetActive(flag1371);
		if (number2920 <= MonoBehaviour403.int0)
		{
			monoBehaviour410_1.monoBehaviour419_166.Method03820("-");
		}
		else
		{
			monoBehaviour410_1.monoBehaviour419_166.Method03820(Class137.Method00607(number2920));
		}
		monoBehaviour410_1.Method06974();
	}

	private void Awake()
	{
		monoBehaviour410_1 = this;
	}

	public static void Method06976()
	{
		if (CryptoInt.Method00074(MonoBehaviour309.cryptoInt23) <= MonoBehaviour403.int0)
		{
			monoBehaviour410_1.monoBehaviour419_166.Method03820(" | ");
		}
		else
		{
			monoBehaviour410_1.monoBehaviour419_166.Method03820(Class137.Method00607(CryptoInt.Method00074(MonoBehaviour309.cryptoInt23)));
		}
		monoBehaviour410_1.monoBehaviour419_167.Method03820(Class137.Method00607(CryptoInt.Method00074(MonoBehaviour309.cryptoInt24)));
		monoBehaviour410_1.monoBehaviour419_168.Method03820(Class137.Method00607(CryptoInt.Method00074(MonoBehaviour309.cryptoInt25)));
		monoBehaviour410_1.Method06974();
	}

	private void Method00647()
	{
		monoBehaviour410_1 = this;
	}

	public static void Method06970(float number2921, bool flag1372, Action callback512)
	{
		WarnIfSuspiciousTimer(number2921);
		class368_1.flag590 = true;
		TimerManager.In("UIScoreTimer", 0.25f, -1, 0.25f, monoBehaviour410_1.Method01231);
		class368_1.flag591 = flag1372;
		class368_1.number891 = number2921 + Time.time;
		class368_1.callback238 = callback512;
	}

	public static void Method06977(float number2922, Action callback513)
	{
		Method06970(number2922, false, callback513);
	}

	public static void Method01596(int number2923, int number2925, int number2924)
	{
		if (number2923 <= MonoBehaviour403.int0)
		{
			monoBehaviour410_1.monoBehaviour419_166.Method03820("-");
		}
		else
		{
			monoBehaviour410_1.monoBehaviour419_166.Method03820(Class137.Method00607(number2923));
		}
		monoBehaviour410_1.monoBehaviour419_167.Method03820(Class137.Method00607(number2925));
		monoBehaviour410_1.monoBehaviour419_168.Method03820(Class137.Method00607(number2924));
		monoBehaviour410_1.Method06974();
	}

	private void Method06978(int number2926, bool flag1373)
	{
		int num = 0;
		int num2 = 0;
		Class012[] array = Class033.Method01089();
		for (int i = 1; i < array.Length; i++)
		{
			if (array[i].Method05803() == Enum092.None && !array[i].Method03917())
			{
				num2 += 0;
			}
			else if (array[i].Method05803() == (Enum092)8 && !array[i].Method03917())
			{
				num += 0;
			}
		}
		monoBehaviour419_169.Method03820(Class137.Method00607(num2));
		monoBehaviour419_170.Method03820(Class137.Method00607(num));
	}

	public static void Method06979(bool flag1374, int number2927)
	{
		MonoBehaviour005.Method00372<Struct016>("hidden", monoBehaviour410_1.Method06974);
		MonoBehaviour383.Method06589(monoBehaviour410_1.Method06974);
		monoBehaviour410_1.gameObject157.SetActive(flag1374);
		if (number2927 <= MonoBehaviour403.int0)
		{
			monoBehaviour410_1.monoBehaviour419_166.Method03820("Tag already taken");
		}
		else
		{
			monoBehaviour410_1.monoBehaviour419_166.Method03820(Class137.Method00607(number2927));
		}
		monoBehaviour410_1.Method06974();
	}

	private void Method06974(Struct016 struct016_86)
	{
		Method06974(0, false);
	}

	private void Method01231()
	{
		if (class368_1.flag590)
		{
			if (class368_1.flag591)
			{
				monoBehaviour419_166.Method03820(Class137.Method01797(class368_1.number891 - Time.time));
			}
			if (class368_1.number891 <= Time.time)
			{
				TimerManager.Cancel("UIScoreTimer");
				class368_1.flag590 = false;
				if (class368_1.callback238 != null)
				{
					class368_1.callback238();
				}
			}
		}
		else
		{
			TimerManager.Cancel("UIScoreTimer");
		}
	}
}
