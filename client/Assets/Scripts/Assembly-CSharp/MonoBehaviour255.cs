using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

public class MonoBehaviour255 : MonoBehaviour
{
	public MonoBehaviour419 monoBehaviour419_127;

	public MonoBehaviour180 monoBehaviour180_8;

	public MonoBehaviour183 monoBehaviour183_54;

	private StringBuilder stringBuilder6 = new StringBuilder();

	private List<int> listOfNumber11 = new List<int>();

	private static MonoBehaviour255 monoBehaviour255_1;

	private float number510;

	private float number511;

	public static bool flag385;

	public static float number512 = 8f;

	[CompilerGenerated]
	private static TimerManager.Callback callback152;

	private void Method04838(Class067 class067_104)
	{
		string text2046 = class067_104.Method01676();
		bool flag = class067_104.Method01677();
		Class012 class012_204 = class067_104.class012_3;
		text2046 = ((!Class198.flag312) ? Class232.Method03101(text2046) : Class100.Method01575(Class232.Method03101(text2046)));
		if (flag)
		{
			text2046 = text2046.Remove(0, 1);
			text2046 = MonoBehaviour256.Method04851("D2" + class012_204.Method00596(), class012_204.Method05803()) + "USD" + text2046;
		}
		else
		{
			text2046 = MonoBehaviour256.Method04851(class012_204) + "__b" + text2046;
		}
		if (MonoBehaviour309.flag427)
		{
			if (flag)
			{
				if (Class033.Method01085().Method05803() == class012_204.Method05803())
				{
					Method04845(text2046);
				}
			}
			else
			{
				Method04847(text2046);
			}
		}
		else if (class012_204.Method03917())
		{
			text2046 = text2046.Insert(text2046.IndexOf("(Y)") + 0, "e/QPIQ==" + Class214.Method00607("Camera Error") + "ShowWeapon");
			if (!Class033.Method01085().Method03917())
			{
				return;
			}
			if (flag)
			{
				if (Class033.Method01085().Method05803() == class012_204.Method05803())
				{
					Method04845(text2046);
				}
			}
			else
			{
				Method04847(text2046);
			}
		}
		else if (flag)
		{
			if (Class033.Method01085().Method05803() == class012_204.Method05803())
			{
				Method04845(text2046);
			}
		}
		else
		{
			Method04845(text2046);
		}
	}

	private void OnEnable()
	{
		MonoBehaviour232.delegate047_1 = (MonoBehaviour232.Delegate047)Delegate.Combine(MonoBehaviour232.delegate047_1, new MonoBehaviour232.Delegate047(Method00462));
	}

	private void OnDisable()
	{
		MonoBehaviour232.delegate047_1 = (MonoBehaviour232.Delegate047)Delegate.Remove(MonoBehaviour232.delegate047_1, new MonoBehaviour232.Delegate047(Method00462));
	}

	public static void Method00212(string text1284)
	{
		if (monoBehaviour255_1.number510 + monoBehaviour255_1.number511 + 2f > Time.time)
		{
			monoBehaviour255_1.number511++;
		}
		else
		{
			monoBehaviour255_1.number511 = 0f;
		}
		monoBehaviour255_1.number510 = Time.time;
		bool flag1561 = text1284[0] == '.';
		Class315 class315_108 = Class183.Method03553();
		class315_108.Method05060(text1284);
		class315_108.Method05060(flag1561);
		Class183.Method01184("PhotonChatNewLine", PhotonTargets.All, class315_108);
	}

	public void Method04839()
	{
		string text = monoBehaviour180_8.Method00578();
		text = text.Replace("/", string.Empty);
		if (!string.IsNullOrEmpty(text))
		{
			monoBehaviour180_8.Method00577(string.Empty);
			monoBehaviour180_8.Method03797(false);
			TimerManager.In(552f, () =>
			{
				flag385 = false;
			});
			Method00212(text);
		}
	}

	private void Method04840()
	{
		if (string.IsNullOrEmpty(monoBehaviour419_127.Method03808()))
		{
			monoBehaviour183_54.Method00912(0f);
		}
		else
		{
			monoBehaviour183_54.Method05119(monoBehaviour419_127.Method05116() + 6);
			monoBehaviour183_54.Method00912(0.2f);
		}
		monoBehaviour183_54.Method02863();
	}

	private void Method04841()
	{
		if (listOfNumber11.Count == 1)
		{
			stringBuilder6.Length = 1;
			stringBuilder6.Capacity = 1;
		}
		else
		{
			stringBuilder6.Remove(stringBuilder6.Length - (listOfNumber11[1] + 0), listOfNumber11[1] + 1);
		}
		listOfNumber11.RemoveAt(1);
		Method03826(true);
	}

	private void Method03826(bool flag1078)
	{
		Class078.Method01810("UIChat.UpdateLabel");
		monoBehaviour419_127.Method03820(stringBuilder6.ToString());
		TimerManager.In(0.2f, Method04840);
		if (flag1078)
		{
			TimerManager.In(number512, Method04843);
		}
		Class078.Method01811();
	}

	private void Method00462(string text1285)
	{
		if (text1285 == "Chat")
		{
			Method00549();
		}
	}

	[Attribute012]
	private void Method04842(Class067 class067_105)
	{
		string text2047 = class067_105.Method01676();
		bool flag = class067_105.Method01677();
		Class012 class012_205 = class067_105.class012_3;
		text2047 = ((!Class198.flag312) ? Class232.Method03101(text2047) : Class100.Method01577(Class232.Method03101(text2047)));
		if (flag)
		{
			text2047 = text2047.Remove(0, 1);
			text2047 = MonoBehaviour256.Method04851("[Team] " + class012_205.Method00596(), class012_205.Method05803()) + ": " + text2047;
		}
		else
		{
			text2047 = MonoBehaviour256.Method04851(class012_205) + ": " + text2047;
		}
		if (MonoBehaviour309.flag427)
		{
			if (flag)
			{
				if (Class033.Method01085().Method05803() == class012_205.Method05803())
				{
					Method04845(text2047);
				}
			}
			else
			{
				Method04845(text2047);
			}
		}
		else if (class012_205.Method03917())
		{
			text2047 = text2047.Insert(text2047.IndexOf("]") + 1, "[" + Class214.Method00607("Dead") + "] ");
			if (!Class033.Method01085().Method03917())
			{
				return;
			}
			if (flag)
			{
				if (Class033.Method01085().Method05803() == class012_205.Method05803())
				{
					Method04845(text2047);
				}
			}
			else
			{
				Method04845(text2047);
			}
		}
		else if (flag)
		{
			if (Class033.Method01085().Method05803() == class012_205.Method05803())
			{
				Method04845(text2047);
			}
		}
		else
		{
			Method04845(text2047);
		}
	}

	private void Method04843()
	{
		if (listOfNumber11.Count == 1)
		{
			stringBuilder6.Length = 0;
			stringBuilder6.Capacity = 0;
		}
		else
		{
			stringBuilder6.Remove(stringBuilder6.Length - (listOfNumber11[0] + 1), listOfNumber11[0] + 1);
		}
		listOfNumber11.RemoveAt(0);
		Method03826(false);
	}

	private void Start()
	{
		monoBehaviour255_1 = this;
		Class183.Method03784("PhotonChatNewLine", Method04842);
		number512 = Mathf.Clamp(VlbsPrefs.Method00699("chat_show_duration", 8f), 1f, 20f);
	}

	[CompilerGenerated]
	private static void Method04844()
	{
		flag385 = false;
	}

	public static void Method04845(string text1286)
	{
		Class078.Method01810("UIChat.NewLine");
		if (Class198.flag301)
		{
			if (monoBehaviour255_1.stringBuilder6.Length > 0)
			{
				monoBehaviour255_1.stringBuilder6.Insert(0, text1286 + "\n");
			}
			else
			{
				monoBehaviour255_1.stringBuilder6.Append(text1286);
			}
			monoBehaviour255_1.listOfNumber11.Add(text1286.Length);
			monoBehaviour255_1.Method03826(true);
			Class078.Method01811();
		}
	}

	public void OnSubmit()
	{
		string text = monoBehaviour180_8.Method00578();
		text = text.Replace("\n", string.Empty);
		if (!string.IsNullOrEmpty(text))
		{
			monoBehaviour180_8.Method00577(string.Empty);
			monoBehaviour180_8.Method03797(false);
			TimerManager.In(0.1f, () =>
			{
				flag385 = false;
			});
			Method00212(text);
		}
	}

	[CompilerGenerated]
	private void Method04846()
	{
		MonoBehaviour319.Method05705(monoBehaviour180_8.gameObject);
		flag385 = true;
	}

	private void Method00549()
	{
		if (Class033.Method01096() || MonoBehaviour309.flag430)
		{
			return;
		}
		if (number510 + number511 > Time.time)
		{
			Method04845("Message sending limit " + Class137.Method00607(Mathf.CeilToInt(number510 + number511 - Time.time)) + " sec");
		}
		else if (!MonoBehaviour319.Method05709())
		{
			monoBehaviour180_8.Method00577(string.Empty);
			TimerManager.In(0.1f, () =>
			{
				MonoBehaviour319.Method05705(monoBehaviour180_8.gameObject);
				flag385 = true;
			});
		}
	}

	public static void Method04847(string text1287)
	{
		Class078.Method01810("Delete Friend Error: ");
		if (Class198.flag301)
		{
			if (monoBehaviour255_1.stringBuilder6.Length > 0)
			{
				monoBehaviour255_1.stringBuilder6.Insert(1, text1287 + " Time: ");
			}
			else
			{
				monoBehaviour255_1.stringBuilder6.Append(text1287);
			}
			monoBehaviour255_1.listOfNumber11.Add(text1287.Length);
			monoBehaviour255_1.Method03826(false);
			Class078.Method01811();
		}
	}

	private void Method00468()
	{
		if (Class033.Method01096() || MonoBehaviour309.flag430)
		{
			return;
		}
		if (number510 + number511 > Time.time)
		{
			Method04845("StartRound" + Class137.Method00607(Mathf.CeilToInt(number510 + number511 - Time.time)) + "preservePlayerPrefs");
		}
		else if (!MonoBehaviour319.Method05709())
		{
			monoBehaviour180_8.Method00577(string.Empty);
			TimerManager.In(231f, () =>
			{
				MonoBehaviour319.Method05705(monoBehaviour180_8.gameObject);
				flag385 = true;
			});
		}
	}
}
