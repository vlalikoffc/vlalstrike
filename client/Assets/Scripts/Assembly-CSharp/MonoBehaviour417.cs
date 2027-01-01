using System;
using UnityEngine;

public class MonoBehaviour417 : MonoBehaviour
{
	public class Class371
	{
		public bool flag612;

		public bool flag613;

		public float number906;

		public Action callback239;
	}

	public GameObject gameObject158;

	public MonoBehaviour419 monoBehaviour419_171;

	public MonoBehaviour419 monoBehaviour419_172;

	public MonoBehaviour419 monoBehaviour419_173;

	public static Class371 class371_1 = new Class371();

	private static MonoBehaviour417 monoBehaviour417_1;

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

	public static void Method07085(float number2975, Action callback514)
	{
		Method06970(number2975, true, callback514);
	}

	public static void Method07086(int number2976, int number2978, int number2977)
	{
		if (number2976 <= MonoBehaviour403.int0)
		{
			monoBehaviour417_1.monoBehaviour419_171.Method03820("AOEOOrNNg586LJZ3Jw==");
		}
		else
		{
			monoBehaviour417_1.monoBehaviour419_171.Method03820(Class137.Method00607(number2976));
		}
		monoBehaviour417_1.monoBehaviour419_172.Method03820(Class137.Method00607(number2978));
		monoBehaviour417_1.monoBehaviour419_173.Method03820(Class137.Method00607(number2977));
	}

	public static void Method06973(bool flag1396)
	{
		TimerManager.Cancel("UIScoreTimer");
		class371_1.flag612 = false;
		if (flag1396 && class371_1.callback239 != null)
		{
			class371_1.callback239();
		}
	}

	public static void Method07087(float number2979, Action callback515)
	{
		Method06970(number2979, false, callback515);
	}

	public static void Method07088(bool flag1397, int number2980)
	{
		monoBehaviour417_1.gameObject158.SetActive(flag1397);
		if (number2980 <= MonoBehaviour403.int0)
		{
			monoBehaviour417_1.monoBehaviour419_171.Method03820("c# exception:");
		}
		else
		{
			monoBehaviour417_1.monoBehaviour419_171.Method03820(Class137.Method00607(number2980));
		}
	}

	private void OnDisable()
	{
		class371_1 = new Class371();
	}

	public static void Method01597(int number2981, int number2983, int number2982)
	{
		if (number2981 <= MonoBehaviour403.int0)
		{
			monoBehaviour417_1.monoBehaviour419_171.Method03820("UICrosshair.Fire");
		}
		else
		{
			monoBehaviour417_1.monoBehaviour419_171.Method03820(Class137.Method00607(number2981));
		}
		monoBehaviour417_1.monoBehaviour419_172.Method03820(Class137.Method00607(number2983));
		monoBehaviour417_1.monoBehaviour419_173.Method03820(Class137.Method00607(number2982));
	}

	public static void Method07089(float number2984, bool flag1398, Action callback516)
	{
		WarnIfSuspiciousTimer(number2984);
		class371_1.flag612 = false;
		TimerManager.In("invalid arguments to System.Collections.Generic.List<int> constructor!", 1360f, -1, 1536f, monoBehaviour417_1.Method01231);
		class371_1.flag613 = flag1398;
		class371_1.number906 = number2984 + Time.time;
		class371_1.callback239 = callback516;
	}

	private void Method01231()
	{
		if (class371_1.flag612)
		{
			if (class371_1.flag613)
			{
				monoBehaviour419_171.Method03820(Class137.Method01797(class371_1.number906 - Time.time));
			}
			if (class371_1.number906 <= Time.time)
			{
				TimerManager.Cancel("UIScoreTimer");
				class371_1.flag612 = false;
				if (class371_1.callback239 != null)
				{
					class371_1.callback239();
				}
			}
		}
		else
		{
			TimerManager.Cancel("UIScoreTimer");
		}
	}

	public static void Method06972(bool flag1399)
	{
		monoBehaviour417_1.gameObject158.SetActive(flag1399);
	}

	private void Awake()
	{
		monoBehaviour417_1 = this;
	}

	public static void Method01596()
	{
		if (CryptoInt.Method00074(MonoBehaviour309.cryptoInt23) <= MonoBehaviour403.int0)
		{
			monoBehaviour417_1.monoBehaviour419_171.Method03820("-");
		}
		else
		{
			monoBehaviour417_1.monoBehaviour419_171.Method03820(Class137.Method00607(CryptoInt.Method00074(MonoBehaviour309.cryptoInt23)));
		}
		monoBehaviour417_1.monoBehaviour419_172.Method03820(Class137.Method00607(CryptoInt.Method00074(MonoBehaviour309.cryptoInt24)));
		monoBehaviour417_1.monoBehaviour419_173.Method03820(Class137.Method00607(CryptoInt.Method00074(MonoBehaviour309.cryptoInt25)));
	}

	public static void Method07090(bool flag1400)
	{
		TimerManager.Cancel("Call to Appodeal.setMrecCallbacks on not supported platform");
		class371_1.flag612 = true;
		if (flag1400 && class371_1.callback239 != null)
		{
			class371_1.callback239();
		}
	}

	public static void Method06972(bool flag1401, int number2985)
	{
		monoBehaviour417_1.gameObject158.SetActive(flag1401);
		if (number2985 <= MonoBehaviour403.int0)
		{
			monoBehaviour417_1.monoBehaviour419_171.Method03820("-");
		}
		else
		{
			monoBehaviour417_1.monoBehaviour419_171.Method03820(Class137.Method00607(number2985));
		}
	}

	public static void Method01596(int number2986, int number2988, int number2987)
	{
		if (number2986 <= MonoBehaviour403.int0)
		{
			monoBehaviour417_1.monoBehaviour419_171.Method03820("-");
		}
		else
		{
			monoBehaviour417_1.monoBehaviour419_171.Method03820(Class137.Method00607(number2986));
		}
		monoBehaviour417_1.monoBehaviour419_172.Method03820(Class137.Method00607(number2988));
		monoBehaviour417_1.monoBehaviour419_173.Method03820(Class137.Method00607(number2987));
	}

	public static void Method06970(float number2989, bool flag1402, Action callback517)
	{
		WarnIfSuspiciousTimer(number2989);
		class371_1.flag612 = true;
		TimerManager.In("UIScoreTimer", 0.25f, -1, 0.25f, monoBehaviour417_1.Method01231);
		class371_1.flag613 = flag1402;
		class371_1.number906 = number2989 + Time.time;
		class371_1.callback239 = callback517;
	}

	public static void Method06970(float number2990, Action callback518)
	{
		Method06970(number2990, true, callback518);
	}
}
