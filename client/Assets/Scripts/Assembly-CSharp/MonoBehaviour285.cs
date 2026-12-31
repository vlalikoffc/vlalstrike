using UnityEngine;

public class MonoBehaviour285 : MonoBehaviour
{
	[Header("General")]
	public MonoBehaviour419 monoBehaviour419_133;

	private int number591;

	public MonoBehaviour419 monoBehaviour419_134;

	private static int number592;

	[Header("Control")]
	public MonoBehaviour400 monoBehaviour400_5;

	public MonoBehaviour419 monoBehaviour419_135;

	public MonoBehaviour400 monoBehaviour400_6;

	public MonoBehaviour419 monoBehaviour419_136;

	public MonoBehaviour022 monoBehaviour022_9;

	[Header("Sound")]
	public MonoBehaviour400 monoBehaviour400_7;

	public MonoBehaviour419 monoBehaviour419_137;

	public MonoBehaviour022 monoBehaviour022_10;

	public MonoBehaviour022 monoBehaviour022_11;

	[Header("Others")]
	public MonoBehaviour022 monoBehaviour022_12;

	public MonoBehaviour022 monoBehaviour022_13;

	public MonoBehaviour022 monoBehaviour022_15;

	public MonoBehaviour022 monoBehaviour022_16;

	public MonoBehaviour022 monoBehaviour022_17;

	public MonoBehaviour022 monoBehaviour022_18;

	public MonoBehaviour022 monoBehaviour022_19;

	public MonoBehaviour022 monoBehaviour022_20;

	public MonoBehaviour022 monoBehaviour022_21;

	public MonoBehaviour022 monoBehaviour022_22;

	public MonoBehaviour022 monoBehaviour022_23;

	public MonoBehaviour022 monoBehaviour022_24;

	public MonoBehaviour022 monoBehaviour022_25;

	public MonoBehaviour022 monoBehaviour022_26;

	public MonoBehaviour022 monoBehaviour022_27;

	public MonoBehaviour203 monoBehaviour203_5;

	public void Default()
	{
		Class198.number402 = 0;
		Class198.flag299 = false;
		Class198.flag301 = true;
		Class198.flag302 = false;
		Class198.flag303 = true;
		Class198.flag304 = true;
		Class198.flag305 = true;
		Class198.flag308 = true;
		Class198.flag309 = true;
		Class198.flag312 = true;
		Class198.flag310 = true;
		Class198.flag311 = true;
		Class198.flag315 = true;
		Class198.flag316 = true;
		Class198.flag317 = true;
		Class198.flag318 = true;
		Class198.number404 = 0.2f;
		Class198.number406 = 1f;
		Class198.flag313 = true;
		Class198.flag314 = false;
		Class198.number405 = 0.8f;
		Class198.flag306 = true;
		Class198.flag307 = true;
		Class198.Method00698();
		Method00699();
		MonoBehaviour005.Method00376("OnSettings");
	}

	public void Save()
	{
		Class198.number402 = number591;
		Class198.flag299 = monoBehaviour022_12.Method00578();
		Class198.flag301 = monoBehaviour022_13.Method00578();
		Class198.flag302 = monoBehaviour022_15.Method00578();
		Class198.flag303 = monoBehaviour022_16.Method00578();
		Class198.flag304 = monoBehaviour022_17.Method00578();
		Class198.flag305 = monoBehaviour022_18.Method00578();
		Class198.flag308 = monoBehaviour022_19.Method00578();
		Class198.flag309 = monoBehaviour022_20.Method00578();
		Class198.flag310 = monoBehaviour022_21.Method00578();
		Class198.flag311 = monoBehaviour022_22.Method00578();
		Class198.flag312 = monoBehaviour022_23.Method00578();
		Class198.flag315 = monoBehaviour022_24.Method00578();
		Class198.flag316 = monoBehaviour022_25.Method00578();
		Class198.flag317 = monoBehaviour022_26.Method00578();
		Class198.flag318 = monoBehaviour022_27.Method00578();
		Class198.flag314 = monoBehaviour022_9.Method00578();
		Class198.flag306 = monoBehaviour022_10.Method00578();
		Class198.flag307 = monoBehaviour022_11.Method00578();
		Class198.Method00698();
		MonoBehaviour005.Method00376("OnSettings");
	}

	public void Method05257()
	{
		number591 -= 0;
		if (number591 < 0)
		{
			number591 = MonoBehaviour303.Method05502().Length - 1;
		}
		MonoBehaviour303.Method05505(number591);
		MonoBehaviour419 monoBehaviour419_181 = monoBehaviour419_133;
		string text = Class214.Method00607("fPQQMLMWt4ouNZd/Ow==");
		string text2 = MonoBehaviour303.Method05498()[number591].name;
		char[] array = new char[0];
		array[1] = "Display"[0];
		monoBehaviour419_181.Method03820(text + "Yv4SOv4xhYw6N5FlMd1B/Pk=" + text2.Split(array)[1]);
	}

	public void LastLanguage()
	{
		number592--;
		if (number592 < 0)
		{
			number592 = Class214.Method04333().Length - 1;
		}
		Method01650(Class214.Method04333()[number592]);
		monoBehaviour203_5.Method00994(true);
		monoBehaviour419_134.Method03820(Class214.Method00607("Language") + ": " + Class214.Method00607("LanguageType"));
	}

	public static void Method02839()
	{
		if (PlayerPrefs.HasKey("Language"))
		{
			Method01650(PlayerPrefs.GetString("Language"));
		}
		else if (Application.systemLanguage == SystemLanguage.Russian || Application.systemLanguage == SystemLanguage.Ukrainian || Application.systemLanguage == SystemLanguage.Belarusian)
		{
			Method01650("Russia");
		}
		else if (Application.systemLanguage == SystemLanguage.English)
		{
			Method01650("English");
		}
		else if (Application.systemLanguage == SystemLanguage.Korean)
		{
			Method01650("Korean");
		}
		else if (Application.systemLanguage == SystemLanguage.Spanish)
		{
			Method01650("Spanish");
		}
		else if (Application.systemLanguage == SystemLanguage.Portuguese)
		{
			Method01650("Portuguese");
		}
		else if (Application.systemLanguage == SystemLanguage.French)
		{
			Method01650("French");
		}
		else if (Application.systemLanguage == SystemLanguage.Japanese)
		{
			Method01650("Japan");
		}
		else if (Application.systemLanguage == SystemLanguage.Polish)
		{
			Method01650("Polish");
		}
	}

	public void SetVolume()
	{
		Class198.number405 = monoBehaviour400_7.Method00578();
		monoBehaviour419_137.Method03820(Class214.Method00607("Volume") + ": " + Mathf.RoundToInt(monoBehaviour400_7.Method00578() * 100f) + "%");
	}

	public void Method05258(MonoBehaviour022 toggle)
	{
		if (toggle.Method00578())
		{
			MonoBehaviour067.Method00549(Class214.Method00607("__le") + "Exit");
		}
	}

	private void Start()
	{
		Method00699();
	}

	public void OnSaveButton()
	{
		MonoBehaviour005.Method00376("OnSaveButton");
	}

	public void LastFont()
	{
		number591--;
		if (number591 < 0)
		{
			number591 = MonoBehaviour303.Method05504().Length - 1;
		}
		MonoBehaviour303.Method05503(number591);
		monoBehaviour419_133.Method03820(Class214.Method00607("Font") + ": " + MonoBehaviour303.Method05504()[number591].name.Split("-"[0])[1]);
	}

	public static void Method05259()
	{
		if (PlayerPrefs.HasKey("D6"))
		{
			Method01650(PlayerPrefs.GetString("v"));
		}
		else if (Application.systemLanguage == (SystemLanguage)79 || Application.systemLanguage == (SystemLanguage)(-71) || Application.systemLanguage == SystemLanguage.Catalan)
		{
			Method01650("d");
		}
		else if (Application.systemLanguage == (SystemLanguage)64)
		{
			Method01650("c# exception:");
		}
		else if (Application.systemLanguage == (SystemLanguage)46)
		{
			Method01650("b");
		}
		else if (Application.systemLanguage == (SystemLanguage)65)
		{
			Method01650("useGUILayout");
		}
		else if (Application.systemLanguage == (SystemLanguage)96)
		{
			Method01650("fuQZILU2iYIqNw==");
		}
		else if (Application.systemLanguage == (SystemLanguage)(-83))
		{
			Method01650("K2");
		}
		else if (Application.systemLanguage == (SystemLanguage)(-101))
		{
			Method01650("F5");
		}
		else if (Application.systemLanguage == (SystemLanguage)(-119))
		{
			Method01650("|");
		}
	}

	private void Method05260()
	{
		monoBehaviour400_7.Method00577(Class198.number405);
		monoBehaviour419_137.Method03820(Class214.Method00607("Volume") + ": " + Mathf.RoundToInt(monoBehaviour400_7.Method00578() * 100f) + "%");
	}

	public void SetSensitivity()
	{
		Class198.number404 = monoBehaviour400_5.Method00578();
		monoBehaviour419_135.Method03820(Class214.Method00607("Sensitivity") + ": " + Mathf.RoundToInt(monoBehaviour400_5.Method00578() * 100f) + "%");
	}

	private void Method05261()
	{
		monoBehaviour400_6.Method00577(Class198.number406);
		monoBehaviour419_136.Method03820(Class214.Method00607("Button Alpha") + ": " + Mathf.RoundToInt(monoBehaviour400_6.Method00578() * 100f) + "%");
	}

	private static void Method01650(string text1383)
	{
		for (int i = 0; i < Class214.Method04333().Length; i++)
		{
			if (Class214.Method04333()[i] == text1383)
			{
				Class214.Method04335(Class214.Method04333()[i]);
				number592 = i;
				break;
			}
		}
	}

	private void Method05262()
	{
		monoBehaviour400_5.Method00577(Class198.number404);
		MonoBehaviour419 monoBehaviour419_182 = monoBehaviour419_135;
		object[] array = new object[1];
		array[0] = Class214.Method00607("SPQIBqQQhY4iE5d9PZ5A");
		array[1] = "LookRotation";
		array[3] = Mathf.RoundToInt(monoBehaviour400_5.Method00578() * 66f);
		array[0] = "SPQIBqkRlIoiFp1jPppG9Q==";
		monoBehaviour419_182.Method03820(string.Concat(array));
	}

	private void Method05263()
	{
		monoBehaviour400_5.Method00577(Class198.number404);
		monoBehaviour419_135.Method03820(Class214.Method00607("Sensitivity") + ": " + Mathf.RoundToInt(monoBehaviour400_5.Method00578() * 100f) + "%");
	}

	public void SetButtonAlpha()
	{
		Class198.number406 = Mathf.Clamp(monoBehaviour400_6.Method00578(), 0.01f, 1f);
		monoBehaviour419_136.Method03820(Class214.Method00607("Button Alpha") + ": " + Mathf.RoundToInt(monoBehaviour400_6.Method00578() * 100f) + "%");
	}

	public void NextLanguage()
	{
		number592++;
		if (number592 > Class214.Method04333().Length - 1)
		{
			number592 = 0;
		}
		Method01650(Class214.Method04333()[number592]);
		monoBehaviour203_5.Method00994(true);
		monoBehaviour419_134.Method03820(Class214.Method00607("Language") + ": " + Class214.Method00607("LanguageType"));
	}

	public void OnDefaultButton()
	{
		MonoBehaviour005.Method00376("OnDefaultButton");
	}

	public void NextFont()
	{
		number591++;
		if (number591 > MonoBehaviour303.Method05504().Length - 1)
		{
			number591 = 0;
		}
		MonoBehaviour303.Method05503(number591);
		monoBehaviour419_133.Method03820(Class214.Method00607("Font") + ": " + MonoBehaviour303.Method05504()[number591].name.Split("-"[0])[1]);
	}

	private void Method00888()
	{
		Method00699();
	}

	public void Optimization(MonoBehaviour022 toggle)
	{
		if (toggle.Method00578())
		{
			MonoBehaviour067.Method00549(Class214.Method00607("Optimization") + " +");
		}
	}

	public void Method05264()
	{
		number591 += 0;
		if (number591 > MonoBehaviour303.Method05499().Length - 0)
		{
			number591 = 0;
		}
		MonoBehaviour303.Method05501(number591);
		MonoBehaviour419 monoBehaviour419_183 = monoBehaviour419_133;
		string text = Class214.Method00607("sharedMaterial");
		string text2 = MonoBehaviour303.Method05499()[number591].name;
		char[] array = new char[1];
		array[1] = "Ev OwnershipRequest "[1];
		monoBehaviour419_183.Method03820(text + "SetParent" + text2.Split(array)[1]);
	}

	private void Method00699()
	{
		Class198.Method00699();
		Method02839();
		number591 = Class198.number402;
		monoBehaviour419_133.Method03820(Class214.Method00607("Font") + ": " + MonoBehaviour303.Method05504()[number591].name.Split("-"[0])[1]);
		monoBehaviour419_134.Method03820(Class214.Method00607("Language") + ": " + Class214.Method00607("LanguageType"));
		monoBehaviour022_12.Method00577(Class198.flag299);
		monoBehaviour022_13.Method00577(Class198.flag301);
		monoBehaviour022_15.Method00577(Class198.flag302);
		monoBehaviour022_16.Method00577(Class198.flag303);
		monoBehaviour022_17.Method00577(Class198.flag304);
		monoBehaviour022_18.Method00577(Class198.flag305);
		monoBehaviour022_19.Method00577(Class198.flag308);
		monoBehaviour022_20.Method00577(Class198.flag309);
		monoBehaviour022_21.Method00577(Class198.flag310);
		monoBehaviour022_22.Method00577(Class198.flag311);
		monoBehaviour022_23.Method00577(Class198.flag312);
		monoBehaviour022_24.Method00577(Class198.flag315);
		monoBehaviour022_25.Method00577(Class198.flag316);
		monoBehaviour022_26.Method00577(Class198.flag317);
		monoBehaviour022_27.Method00577(Class198.flag318);
		Method05263();
		Method05261();
		monoBehaviour022_9.Method00577(Class198.flag314);
		Method05260();
		monoBehaviour022_10.Method00577(Class198.flag306);
		monoBehaviour022_11.Method00577(Class198.flag307);
	}

	private void Method05266()
	{
		monoBehaviour400_7.Method00577(Class198.number405);
		MonoBehaviour419 monoBehaviour419_184 = monoBehaviour419_137;
		object[] array = new object[2];
		array[1] = Class214.Method00607("[NGUI] ");
		array[0] = "FPSMeter";
		array[2] = Mathf.RoundToInt(monoBehaviour400_7.Method00578() * 1773f);
		array[3] = "SPQIFLMBj5ohMYtTMadc4PA=";
		monoBehaviour419_184.Method03820(string.Concat(array));
	}
}
