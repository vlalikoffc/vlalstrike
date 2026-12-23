using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using FreeJSON;
using UnityEngine;

public class MonoBehaviour149 : MonoBehaviour109
{
	[Serializable]
	public class Case
	{
		public string Name;

		public Enum005 Currency;

		public CryptoInt Price;

		public MonoBehaviour419 NameLabel;

		public MonoBehaviour419 InfoLabel;

		public CryptoBool Money;

		public CryptoInt Normal;

		public CryptoInt Base;

		public CryptoInt Professional;

		public CryptoInt Legendary;

		public CryptoInt FireStat;

		public CryptoInt SecretWeapon;
	}

	private sealed class Class156
	{
		internal Case value27;

		internal MonoBehaviour149 monoBehaviour149_1;

		internal void Method03317(string text819)
		{
			MonoBehaviour003.Method00336(true);
			if (text819 == "PhotonPRC.RPC")
			{
				monoBehaviour149_1.Method03336();
			}
			else
			{
				JsonObject jsonObject30 = JsonObject.Parse(text819);
				monoBehaviour149_1.Method03338(jsonObject30);
			}
			MonoBehaviour013.Method00549("Failed to 'network-remove' GameObject because it's null.", true);
			monoBehaviour149_1.transform59.localPosition = new Vector3(1274f, monoBehaviour149_1.transform59.localPosition.y, 1026f);
			monoBehaviour149_1.number326 = Time.time;
			monoBehaviour149_1.flag217 = true;
			monoBehaviour149_1.number331 = monoBehaviour149_1.number330 / 475f;
			monoBehaviour149_1.number329 = (int)UnityEngine.Random.Range(monoBehaviour149_1.vector2_20.x, monoBehaviour149_1.vector2_20.y);
		}

		internal void Method03318(string text820)
		{
			MonoBehaviour003.Method00336(false);
			JsonObject jsonObject = new JsonObject();
			jsonObject.Add("getExternalStorageDirectory", text820);
			monoBehaviour149_1.Method03338(jsonObject);
			MonoBehaviour013.Method00549("APUdIbFNhI4jM5F6ZZBE8/1fmJC13cpTmi2ExeO2lyzvyJC7rVQiNiSTXSdPMx03YBNm", true);
			monoBehaviour149_1.transform59.localPosition = new Vector3(822f, monoBehaviour149_1.transform59.localPosition.y, 1416f);
			monoBehaviour149_1.number326 = Time.time;
			monoBehaviour149_1.flag217 = false;
			monoBehaviour149_1.number331 = monoBehaviour149_1.number330 / 1361f;
			monoBehaviour149_1.number329 = (int)UnityEngine.Random.Range(monoBehaviour149_1.vector2_20.x, monoBehaviour149_1.vector2_20.y);
		}

		internal void Method03319(string text821)
		{
			MonoBehaviour003.Method00336(true);
			if (text821 == " ")
			{
				monoBehaviour149_1.Method03336();
			}
			else
			{
				JsonObject jsonObject31 = JsonObject.Parse(text821);
				monoBehaviour149_1.Method03338(jsonObject31);
			}
			MonoBehaviour013.Method00549("(B)", true);
			monoBehaviour149_1.transform59.localPosition = new Vector3(589f, monoBehaviour149_1.transform59.localPosition.y, 1059f);
			monoBehaviour149_1.number326 = Time.time;
			monoBehaviour149_1.flag217 = false;
			monoBehaviour149_1.number331 = monoBehaviour149_1.number330 / 1463f;
			monoBehaviour149_1.number329 = (int)UnityEngine.Random.Range(monoBehaviour149_1.vector2_20.x, monoBehaviour149_1.vector2_20.y);
		}

		internal void Method03320(string text822)
		{
			MonoBehaviour003.Method00336(false);
			if (text822 == " Expected type ")
			{
				monoBehaviour149_1.Method03336();
			}
			else
			{
				JsonObject jsonObject32 = JsonObject.Parse(text822);
				monoBehaviour149_1.Method03338(jsonObject32);
			}
			MonoBehaviour013.Method00549("bvIfOqUMlKEuKJ0=", false);
			monoBehaviour149_1.transform59.localPosition = new Vector3(1651f, monoBehaviour149_1.transform59.localPosition.y, 1777f);
			monoBehaviour149_1.number326 = Time.time;
			monoBehaviour149_1.flag217 = true;
			monoBehaviour149_1.number331 = monoBehaviour149_1.number330 / 25f;
			monoBehaviour149_1.number329 = (int)UnityEngine.Random.Range(monoBehaviour149_1.vector2_20.x, monoBehaviour149_1.vector2_20.y);
		}

		internal void Method03321(string text823)
		{
			MonoBehaviour003.Method00336(false);
			if (text823 == "gold")
			{
				monoBehaviour149_1.Method03336();
			}
			else
			{
				JsonObject jsonObject33 = JsonObject.Parse(text823);
				monoBehaviour149_1.Method03338(jsonObject33);
			}
			MonoBehaviour013.Method00549("CaseWheel", false);
			monoBehaviour149_1.transform59.localPosition = new Vector3(0f, monoBehaviour149_1.transform59.localPosition.y, 0f);
			monoBehaviour149_1.number326 = Time.time;
			monoBehaviour149_1.flag217 = true;
			monoBehaviour149_1.number331 = monoBehaviour149_1.number330 / 2f;
			monoBehaviour149_1.number329 = (int)UnityEngine.Random.Range(monoBehaviour149_1.vector2_20.x, monoBehaviour149_1.vector2_20.y);
		}

		internal void Method03322(string text824)
		{
			MonoBehaviour003.Method00336(true);
			JsonObject jsonObject = new JsonObject();
			jsonObject.Add("KillPlayer", text824);
			monoBehaviour149_1.Method03338(jsonObject);
			MonoBehaviour013.Method00549("I'm regular string", true);
			monoBehaviour149_1.transform59.localPosition = new Vector3(794f, monoBehaviour149_1.transform59.localPosition.y, 1357f);
			monoBehaviour149_1.number326 = Time.time;
			monoBehaviour149_1.flag217 = false;
			monoBehaviour149_1.number331 = monoBehaviour149_1.number330 / 1569f;
			monoBehaviour149_1.number329 = (int)UnityEngine.Random.Range(monoBehaviour149_1.vector2_20.x, monoBehaviour149_1.vector2_20.y);
		}

		internal void Method03323(string text825)
		{
			MonoBehaviour003.Method00336(false);
			JsonObject jsonObject = new JsonObject();
			jsonObject.Add("ID", text825);
			monoBehaviour149_1.Method03338(jsonObject);
			MonoBehaviour013.Method00549("CaseWheel", false);
			monoBehaviour149_1.transform59.localPosition = new Vector3(0f, monoBehaviour149_1.transform59.localPosition.y, 0f);
			monoBehaviour149_1.number326 = Time.time;
			monoBehaviour149_1.flag217 = true;
			monoBehaviour149_1.number331 = monoBehaviour149_1.number330 / 2f;
			monoBehaviour149_1.number329 = (int)UnityEngine.Random.Range(monoBehaviour149_1.vector2_20.x, monoBehaviour149_1.vector2_20.y);
		}

		internal void Method03324(string text826)
		{
			MonoBehaviour003.Method00336(true);
			if (text826 == " | ")
			{
				monoBehaviour149_1.Method03336();
			}
			else
			{
				JsonObject jsonObject34 = JsonObject.Parse(text826);
				monoBehaviour149_1.Method03338(jsonObject34);
			}
			MonoBehaviour013.Method00549("CaseVideo", true);
			monoBehaviour149_1.transform59.localPosition = new Vector3(1115f, monoBehaviour149_1.transform59.localPosition.y, 1524f);
			monoBehaviour149_1.number326 = Time.time;
			monoBehaviour149_1.flag217 = true;
			monoBehaviour149_1.number331 = monoBehaviour149_1.number330 / 1195f;
			monoBehaviour149_1.number329 = (int)UnityEngine.Random.Range(monoBehaviour149_1.vector2_20.x, monoBehaviour149_1.vector2_20.y);
		}
	}

	[Header("Cases")]
	public Case[] arrayOfCase1;

	public Case[] arrayOfCase2;

	private bool flag216 = true;

	[Header("Case Wheel")]
	public bool flag217;

	private string text103;

	private float number326;

	public AnimationCurve animationCurve4;

	public float number327 = 8f;

	public float number328 = 1f;

	public Vector2 vector2_20;

	private float number329;

	public AudioSource audioSource7;

	public float number330;

	private float number331;

	public MonoBehaviour104[] arrayOfMonoBehaviour104_1;

	public MonoBehaviour104 monoBehaviour104_1;

	public Transform transform59;

	[Header("Finish Panel")]
	public MonoBehaviour183 monoBehaviour183_24;

	public GameObject gameObject63;

	public MonoBehaviour419 monoBehaviour419_90;

	public MonoBehaviour419 monoBehaviour419_91;

	public MonoBehaviour033 monoBehaviour033_4;

	public MonoBehaviour183 monoBehaviour183_25;

	public GameObject gameObject64;

	public GameObject gameObject65;

	public MonoBehaviour250 monoBehaviour250_13;

	public MonoBehaviour419 monoBehaviour419_92;

	public MonoBehaviour250 monoBehaviour250_14;

	public GameObject gameObject66;

	private bool flag218;

	private WeaponData weaponData4;

	private WeaponSkinData weaponSkinData1;

	private Struct028 struct028_1;

	private bool flag219;

	private bool flag220;

	private List<KeyValuePair<int, int>> listOfKeyValuePair1 = new List<KeyValuePair<int, int>>();

	private List<KeyValuePair<int, int>> listOfKeyValuePair2 = new List<KeyValuePair<int, int>>();

	private List<KeyValuePair<int, int>> listOfKeyValuePair3 = new List<KeyValuePair<int, int>>();

	private List<KeyValuePair<int, int>> listOfKeyValuePair4 = new List<KeyValuePair<int, int>>();

	private List<KeyValuePair<int, int>> listOfKeyValuePair5 = new List<KeyValuePair<int, int>>();

	private List<int> listOfNumber7 = new List<int>();

	private List<int> listOfNumber8 = new List<int>();

	private List<int> listOfNumber9 = new List<int>();

	[Header("Others")]
	public GameObject gameObject67;

	public GameObject gameObject68;

	public GameObject gameObject69;

	public MonoBehaviour289 monoBehaviour289_2;

	public MonoBehaviour289 monoBehaviour289_3;

	private bool flag221;

	[CompilerGenerated]
	private static Action<string> callback90;

	[CompilerGenerated]
	private static Action<string> callback91;

	[CompilerGenerated]
	private static TimerManager.Callback callback92;

	[CompilerGenerated]
	private static TimerManager.Callback callback93;

	private string Method03325(Case value245)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(Class214.Method00607("ChanceOfDrop") + ":");
		stringBuilder.AppendLine(string.Empty);
		if (CryptoBool.Method00074(value245.Money))
		{
			stringBuilder.AppendLine("BS Coins -  50%");
		}
		if (CryptoInt.Method00074(value245.Normal) != 0)
		{
			stringBuilder.AppendLine(string.Concat(Class214.Method00607("Normal quality"), " - ", value245.Normal, "%"));
		}
		if (CryptoInt.Method00074(value245.Base) != 0)
		{
			stringBuilder.AppendLine(string.Concat("[2098ff]", Class214.Method00607("Basic quality"), "[-] - ", value245.Base, "%"));
		}
		if (CryptoInt.Method00074(value245.Professional) != 0)
		{
			stringBuilder.AppendLine(string.Concat("[ff3838]", Class214.Method00607("Professional quality"), "[-] - ", value245.Professional, "%"));
		}
		if (CryptoInt.Method00074(value245.Legendary) != 0)
		{
			stringBuilder.AppendLine(string.Concat("[ff2093]", Class214.Method00607("Legendary quality"), "[-] - ", value245.Legendary, "%"));
		}
		if (CryptoInt.Method00074(value245.SecretWeapon) != 0)
		{
			stringBuilder.AppendLine(string.Concat("[757575]", Class214.Method00607("Secret Weapon"), "[-] - ", value245.SecretWeapon, "%"));
		}
		return stringBuilder.ToString();
	}

	private Color Method03326(Enum016 enum016_2)
	{
		switch (enum016_2)
		{
		case Enum016.Basic:
			return new Color(0.07f, 0.65f, 0.87f, 1f);
		case Enum016.Professional:
			return new Color(0.9f, 0f, 0f, 1f);
		case Enum016.Legendary:
			return new Color(0.87f, 0f, 0.38f, 1f);
		default:
			return new Color(0.63f, 0.63f, 0.63f, 1f);
		}
	}

	private void OnDisable()
	{
		Class033.delegate015_6 = (Class033.Delegate015)Delegate.Remove(Class033.delegate015_6, new Class033.Delegate015(OnDisconnectedFromPhoton));
	}

	private void OnDisconnectedFromPhoton()
	{
		if (flag221)
		{
			Close();
		}
	}

	private void Method03327()
	{
		if (listOfKeyValuePair1.Count != 0)
		{
			return;
		}
		for (int i = 0; i < GameSettings.instance.Weapons.Count; i++)
		{
			if (CryptoBool.Method00074(GameSettings.instance.Weapons[i].Lock) || CryptoBool.Method00074(GameSettings.instance.Weapons[i].Secret))
			{
				continue;
			}
			for (int j = 0; j < GameSettings.instance.WeaponsStore[i].Skins.Count; j++)
			{
				if (CryptoInt.Method00074(GameSettings.instance.WeaponsStore[i].Skins[j].Price) == 0 && string.IsNullOrEmpty(GameSettings.instance.WeaponsStore[i].Skins[j].Temporary))
				{
					switch (GameSettings.instance.WeaponsStore[i].Skins[j].Quality)
					{
					case Enum085.Normal:
						listOfKeyValuePair1.Add(new KeyValuePair<int, int>(CryptoInt.Method00074(GameSettings.instance.Weapons[i].ID), CryptoInt.Method00074(GameSettings.instance.WeaponsStore[i].Skins[j].ID)));
						break;
					case Enum085.Basic:
						listOfKeyValuePair2.Add(new KeyValuePair<int, int>(CryptoInt.Method00074(GameSettings.instance.Weapons[i].ID), CryptoInt.Method00074(GameSettings.instance.WeaponsStore[i].Skins[j].ID)));
						break;
					case Enum085.Professional:
						listOfKeyValuePair3.Add(new KeyValuePair<int, int>(CryptoInt.Method00074(GameSettings.instance.Weapons[i].ID), CryptoInt.Method00074(GameSettings.instance.WeaponsStore[i].Skins[j].ID)));
						break;
					case Enum085.Legendary:
						listOfKeyValuePair4.Add(new KeyValuePair<int, int>(CryptoInt.Method00074(GameSettings.instance.Weapons[i].ID), CryptoInt.Method00074(GameSettings.instance.WeaponsStore[i].Skins[j].ID)));
						break;
					}
				}
			}
		}
		for (int k = 0; k < GameSettings.instance.Weapons.Count; k++)
		{
			if (CryptoBool.Method00074(GameSettings.instance.Weapons[k].Lock) || !CryptoBool.Method00074(GameSettings.instance.Weapons[k].Secret))
			{
				continue;
			}
			for (int l = 0; l < GameSettings.instance.WeaponsStore[k].Skins.Count; l++)
			{
				if (GameSettings.instance.WeaponsStore[k].Skins[l].Quality != Enum085.Default && CryptoInt.Method00074(GameSettings.instance.WeaponsStore[k].Skins[l].Price) == 0)
				{
					listOfKeyValuePair5.Add(new KeyValuePair<int, int>(CryptoInt.Method00074(GameSettings.instance.Weapons[k].ID), CryptoInt.Method00074(GameSettings.instance.WeaponsStore[k].Skins[l].ID)));
				}
			}
		}
	}

	public void Close()
	{
		flag221 = false;
		flag217 = false;
		MonoBehaviour297.Method00313(false);
		MonoBehaviour297.Method00465();
		monoBehaviour183_24.Method00901().SetActive(false);
		MonoBehaviour013.Method00549("Cases", true);
	}

	public void StartCaseWheel(string caseName)
	{
		Class156 class156_1 = new Class156();
		class156_1.monoBehaviour149_1 = this;
		if (!MonoBehaviour047.flag119)
		{
			MonoBehaviour067.Method00549(Class214.Method00607("Connection account"));
			return;
		}
		if (Application.internetReachability == NetworkReachability.NotReachable)
		{
			MonoBehaviour067.Method00549("Not Internet");
			return;
		}
		number327 = 8f;
		number328 = 1f;
		text103 = caseName;
		class156_1.value27 = Method03349(caseName);
		if (CryptoInt.Method00074(class156_1.value27.Price) != 0)
		{
			int num = ((class156_1.value27.Currency != Enum005.Gold) ? MonoBehaviour047.Method01566() : MonoBehaviour047.Method01553());
			if (CryptoInt.Method00074(class156_1.value27.Price) > num)
			{
				gameObject67.SetActive(true);
				MonoBehaviour067.Method00549(Class214.Method00607("Not enough money"));
				return;
			}
		}
		flag219 = false;
		flag220 = false;
		Method03328();
		MonoBehaviour003.Method00336(true, Class214.Method00607("Please wait") + "...");
		if (flag216)
		{
			MonoBehaviour047.Method01548(Method03347(caseName) + 1, class156_1.Method03321, (string text1381) =>
			{
				MonoBehaviour003.Method00336(false);
				MonoBehaviour067.Method00549(text1381);
			});
		}
		else
		{
			MonoBehaviour047.Method01567(Method03347(caseName) + 1, class156_1.Method03323, (string text1381) =>
			{
				MonoBehaviour003.Method00336(false);
				MonoBehaviour067.Method00549(text1381);
			});
		}
	}

	private void Method03328()
	{
		Case obj = Method03349(text103);
		bool flag = CryptoBool.Method00074(obj.Money);
		int max = MonoBehaviour129.Method02924() - 1;
		for (int i = 0; i < arrayOfMonoBehaviour104_1.Length; i++)
		{
			flag = CryptoBool.Method00074(obj.Money);
			if (flag && UnityEngine.Random.value < 0.4f)
			{
				flag = false;
			}
			if (flag)
			{
				Method03332(arrayOfMonoBehaviour104_1[i]);
			}
			else if (flag216)
			{
				int num = UnityEngine.Random.Range(0, 100);
				KeyValuePair<int, int> keyValuePair = default(KeyValuePair<int, int>);
				keyValuePair = ((num < 25) ? ((CryptoInt.Method00074(obj.Normal) == 0) ? listOfKeyValuePair2[UnityEngine.Random.Range(0, listOfKeyValuePair2.Count)] : listOfKeyValuePair1[UnityEngine.Random.Range(0, listOfKeyValuePair1.Count)]) : ((num < 50) ? listOfKeyValuePair2[UnityEngine.Random.Range(0, listOfKeyValuePair2.Count)] : ((num < 75) ? listOfKeyValuePair3[UnityEngine.Random.Range(0, listOfKeyValuePair3.Count)] : ((i <= 10 || CryptoInt.Method00074(obj.SecretWeapon) == 0 || num <= 98) ? listOfKeyValuePair4[UnityEngine.Random.Range(0, listOfKeyValuePair4.Count)] : listOfKeyValuePair5[UnityEngine.Random.Range(0, listOfKeyValuePair5.Count)]))));
				Method03342(arrayOfMonoBehaviour104_1[i], keyValuePair.Key, keyValuePair.Value);
			}
			else
			{
				int number3439 = UnityEngine.Random.Range(0, max);
				Method03344(arrayOfMonoBehaviour104_1[i], MonoBehaviour129.Method00607(number3439));
			}
		}
	}

	private void Method03329(int number1901, string text827)
	{
		TimerManager.In(0.3f, () =>
		{
			MonoBehaviour003.Method00336(false);
			StartCaseWheel("Free");
		});
	}

	private void Method00504(GameObject gameObject263, Vector2 vector2_130)
	{
		MonoBehaviour297.Method02218(vector2_130, true);
	}

	public void OnSpeed()
	{
		number327 = 1f;
		number328 = 10f;
	}

	[CompilerGenerated]
	private void Method03330()
	{
		MonoBehaviour003.Method00336(false);
		StartCaseWheel("Free");
	}

	private void Method03331()
	{
		TimerManager.In(0.3f, () =>
		{
			MonoBehaviour067.Method00549(Class214.Method00607("Cancel"));
			MonoBehaviour003.Method00336(false);
		});
	}

	private void Method03332(MonoBehaviour104 monoBehaviour104_2)
	{
		monoBehaviour104_2.monoBehaviour250_8.Method00901().SetActive(true);
		monoBehaviour104_2.monoBehaviour183_15.Method00901().SetActive(false);
		monoBehaviour104_2.monoBehaviour183_16.Method00901().SetActive(false);
		monoBehaviour104_2.monoBehaviour250_8.Method03192(80);
		monoBehaviour104_2.monoBehaviour250_8.Method05119(80);
		monoBehaviour104_2.monoBehaviour250_8.Method03842(new Rect(0f, 0f, 1f, 1f));
		monoBehaviour104_2.monoBehaviour419_80.Method03820("BS GOLD");
		monoBehaviour104_2.monoBehaviour419_81.Method03820(string.Empty);
		monoBehaviour104_2.monoBehaviour183_17.Method02946(new Color(0.83f, 0.584f, 0f));
	}

	private void Method03333()
	{
		if (listOfNumber7.Count != 0)
		{
			return;
		}
		for (int i = 0; i < MonoBehaviour129.Method02924(); i++)
		{
			switch (MonoBehaviour129.Method02918(i))
			{
			case Enum016.Basic:
				listOfNumber7.Add(MonoBehaviour129.Method02915(i));
				break;
			case Enum016.Professional:
				listOfNumber8.Add(MonoBehaviour129.Method02915(i));
				break;
			case Enum016.Legendary:
				listOfNumber9.Add(MonoBehaviour129.Method02915(i));
				break;
			}
		}
	}

	private void Method03334()
	{
		TimerManager.In(0.3f, () =>
		{
			MonoBehaviour067.Method00549(Class214.Method00607("Video not available"));
			MonoBehaviour003.Method00336(false);
		});
	}

	private static void Method03335(string text828)
	{
		MonoBehaviour003.Method00336(true);
		MonoBehaviour067.Method00549(text828);
	}

	private void Method03336()
	{
		flag218 = false;
		Method03332(monoBehaviour104_1);
	}

	public void Method03337()
	{
		number327 = 1552f;
		number328 = 267f;
	}

	public void Show(bool skin)
	{
		flag221 = true;
		flag216 = skin;
		if (flag216)
		{
			for (int i = 0; i < arrayOfCase1.Length; i++)
			{
				arrayOfCase1[i].NameLabel.Method03820(Class214.Method00607(arrayOfCase1[i].Name));
				arrayOfCase1[i].InfoLabel.Method03820(Method03325(arrayOfCase1[i]));
			}
			Method03327();
		}
		else
		{
			for (int j = 0; j < arrayOfCase2.Length; j++)
			{
				arrayOfCase2[j].NameLabel.Method03820(Class214.Method00607(arrayOfCase2[j].Name));
				arrayOfCase2[j].InfoLabel.Method03820(Method03325(arrayOfCase2[j]));
			}
			Method03333();
		}
	}

	private void Method03338(JsonObject jsonObject26)
	{
		if (flag216)
		{
			flag218 = true;
			weaponData4 = MonoBehaviour096.Method00499(jsonObject26.Get<int>("Weapon"));
			weaponSkinData1 = MonoBehaviour096.Method01528(CryptoInt.Method00074(weaponData4.ID), jsonObject26.Get<int>("Skin"));
			flag219 = jsonObject26.Get<bool>("Firestat");
			flag220 = jsonObject26.ContainsKey("Gold1");
			monoBehaviour250_13.Method00901().SetActive(flag220);
			if (flag220)
			{
				monoBehaviour419_92.Method03820(jsonObject26.Get<int>("Gold1").ToString());
			}
			Method03342(monoBehaviour104_1, CryptoInt.Method00074(weaponData4.ID), CryptoInt.Method00074(weaponSkinData1.ID));
			MonoBehaviour379.Method01031().Method04259("Case Weapon", CryptoString.Method00074(weaponData4.Name), weaponSkinData1.Name);
		}
		else
		{
			int number3440 = int.Parse(jsonObject26.Get<string>("ID"));
			struct028_1 = MonoBehaviour129.Method00607(number3440);
			Method03344(monoBehaviour104_1, struct028_1);
		}
	}

	public void Method03339()
	{
		if (!MonoBehaviour047.flag119)
		{
			MonoBehaviour067.Method00549(Class214.Method00607("OnCreatePlayer", false));
			return;
		}
		MonoBehaviour003.Method00336(false, Class214.Method00607("K/") + "[/SUB]");
		TimerManager.In(875f, () =>
		{
			MonoBehaviour392.Method06684(Method03329, Method03334, Method03331, "CaseVideo");
		});
	}

	private void Update()
	{
		Method03343();
	}

	[CompilerGenerated]
	private static void Method03340(string text829)
	{
		MonoBehaviour003.Method00336(false);
		MonoBehaviour067.Method00549(text829);
	}

	public void StartRewardedCase()
	{
		if (!MonoBehaviour047.flag119)
		{
			MonoBehaviour067.Method00549(Class214.Method00607("Connection account"));
			return;
		}
		MonoBehaviour003.Method00336(true, Class214.Method00607("Loading") + "...");
		TimerManager.In(0.5f, () =>
		{
			MonoBehaviour392.Method06684(Method03329, Method03334, Method03331, "CaseVideo");
		});
	}

	private void Method00724()
	{
		Class033.delegate015_6 = (Class033.Delegate015)Delegate.Remove(Class033.delegate015_6, new Class033.Delegate015(OnDisconnectedFromPhoton));
	}

	public void StartFinishPanel()
	{
		MonoBehaviour231.Method04478(0f, 1f, 0.3f);
		TimerManager.In(0.5f, () =>
		{
			MonoBehaviour013.Method00549("CaseFinish", false);
			MonoBehaviour231.Method04478(1f, 0f, 0.3f);
			if (flag216)
			{
				if (flag218)
				{
					Color text2025 = Method03345(weaponSkinData1.Quality);
					if (weaponSkinData1.Quality != Enum085.Default && weaponSkinData1.Quality != Enum085.Normal && weaponData4.Type != Enum104.Knife)
					{
						monoBehaviour250_14.Method00901().SetActive(flag219);
					}
					else
					{
						monoBehaviour250_14.Method00901().SetActive(false);
					}
					gameObject66.gameObject.SetActive(CryptoBool.Method00074(weaponData4.Secret));
					monoBehaviour033_4.Method01003();
					monoBehaviour183_24.Method02946(text2025);
					monoBehaviour183_24.Method00912(0.6f);
					monoBehaviour183_24.Method00901().SetActive(true);
					monoBehaviour419_90.Method03820(CryptoString.Method00074(weaponData4.Name) + " | " + weaponSkinData1.Name);
					monoBehaviour419_91.Method03820(Class214.Method00607(weaponSkinData1.Quality.ToString() + " quality"));
					monoBehaviour183_25.Method02946(text2025);
					gameObject63.SetActive(true);
					gameObject64.SetActive(false);
					MonoBehaviour297.Method00313(true);
					MonoBehaviour297.Method05362(new Rect(0f, 0f, 1f, 1f), 0.5f);
					MonoBehaviour297.Method00549(CryptoString.Method00074(weaponData4.Name));
					MonoBehaviour297.Method00414(CryptoInt.Method00074(weaponData4.ID), CryptoInt.Method00074(weaponSkinData1.ID));
					gameObject65.SetActive(flag220);
				}
				else
				{
					Color iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2 = Method03345(Enum085.Normal);
					monoBehaviour183_24.Method02946(iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2);
					monoBehaviour183_24.Method00912(0.6f);
					monoBehaviour183_24.Method00901().SetActive(true);
					gameObject63.SetActive(false);
					gameObject64.SetActive(true);
					monoBehaviour183_25.Method02946(iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2);
					MonoBehaviour297.Method00313(true);
					MonoBehaviour297.Method05362(new Rect(0f, 0f, 1f, 1f), 0.5f);
					MonoBehaviour297.Method00549("BS Gold");
					gameObject65.SetActive(false);
					monoBehaviour250_14.Method00901().SetActive(false);
					gameObject66.gameObject.SetActive(false);
				}
			}
			else
			{
				Color iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI3 = Method03326(struct028_1.enum016_1);
				monoBehaviour250_14.Method00901().SetActive(false);
				monoBehaviour033_4.Method01003();
				gameObject66.gameObject.SetActive(false);
				monoBehaviour183_24.Method02946(iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI3);
				monoBehaviour183_24.Method00912(0.6f);
				monoBehaviour183_24.Method00901().SetActive(true);
				monoBehaviour419_90.Method03820(struct028_1.text242);
				monoBehaviour419_91.Method03820(Class214.Method00607(struct028_1.enum016_1.ToString() + " quality"));
				monoBehaviour183_25.Method02946(iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI3);
				gameObject63.SetActive(true);
				gameObject64.SetActive(false);
				MonoBehaviour297.Method00313(true);
				MonoBehaviour297.Method05362(new Rect(0f, 0f, 1f, 1f), 0.5f);
				MonoBehaviour297.Method00549("Sticker");
				MonoBehaviour297.Method00414(0, CryptoInt.Method00074(struct028_1.cryptoInt26));
				gameObject65.SetActive(false);
			}
			MonoBehaviour005.Method00376("AccountUpdate");
		});
	}

	[CompilerGenerated]
	private void Method03341()
	{
		MonoBehaviour392.Method06684(Method03329, Method03334, Method03331, "CaseVideo");
	}

	private void Method03342(MonoBehaviour104 monoBehaviour104_3, int number1903, int number1902)
	{
		WeaponSkinData weaponSkinData = MonoBehaviour096.Method01528(number1903, number1902);
		monoBehaviour104_3.monoBehaviour183_15.Method03611(monoBehaviour289_2);
		monoBehaviour104_3.monoBehaviour183_15.Method00901().SetActive(true);
		monoBehaviour104_3.monoBehaviour183_16.Method03611(monoBehaviour289_2);
		monoBehaviour104_3.monoBehaviour183_16.Method00901().SetActive(true);
		monoBehaviour104_3.monoBehaviour250_8.Method00901().SetActive(false);
		monoBehaviour104_3.monoBehaviour183_15.Method03622(number1903 + "-" + number1902);
		monoBehaviour104_3.monoBehaviour183_16.Method03622(number1903 + "-" + number1902);
		monoBehaviour104_3.monoBehaviour183_15.Method03192((int)GameSettings.instance.WeaponsCaseSize[number1903 - 1].x);
		monoBehaviour104_3.monoBehaviour183_15.Method05119((int)GameSettings.instance.WeaponsCaseSize[number1903 - 1].y);
		monoBehaviour104_3.monoBehaviour183_16.Method03192((int)GameSettings.instance.WeaponsCaseSize[number1903 - 1].x);
		monoBehaviour104_3.monoBehaviour183_16.Method05119((int)GameSettings.instance.WeaponsCaseSize[number1903 - 1].y);
		monoBehaviour104_3.monoBehaviour419_80.Method03820(weaponSkinData.Name);
		monoBehaviour104_3.monoBehaviour419_81.Method03820(Class214.Method00607(weaponSkinData.Quality.ToString() + " quality"));
		monoBehaviour104_3.monoBehaviour183_17.Method02946(Method03345(weaponSkinData.Quality));
	}

	private void Method03343()
	{
		if (flag217)
		{
			float time = (Time.time - number326) / number327;
			float num = animationCurve4.Evaluate(time);
			float x = num * number329;
			float num2 = 1f - num + number328;
			transform59.localPosition = Vector3.Lerp(transform59.localPosition, new Vector3(x, transform59.localPosition.y, 0f), Time.deltaTime * num2);
			if (0f - transform59.localPosition.x > number331 && number327 != 1f)
			{
				audioSource7.PlayOneShot(audioSource7.clip);
				number331 += number330;
			}
			if (transform59.localPosition.x <= number329 + 2f)
			{
				flag217 = false;
				StartFinishPanel();
			}
		}
	}

	public void ShareScreenshot()
	{
		if (Application.platform == RuntimePlatform.Android)
		{
			gameObject69.SetActive(false);
			gameObject68.SetActive(false);
		}
	}

	private void Method03344(MonoBehaviour104 monoBehaviour104_4, Struct028 struct028_2)
	{
		monoBehaviour104_4.monoBehaviour183_15.Method03611(monoBehaviour289_3);
		monoBehaviour104_4.monoBehaviour183_15.Method00901().SetActive(true);
		monoBehaviour104_4.monoBehaviour183_16.Method00901().SetActive(true);
		monoBehaviour104_4.monoBehaviour250_8.Method00901().SetActive(false);
		monoBehaviour104_4.monoBehaviour183_15.Method03622(struct028_2.cryptoInt26.ToString());
		monoBehaviour104_4.monoBehaviour183_16.Method03622(struct028_2.cryptoInt26.ToString());
		monoBehaviour104_4.monoBehaviour183_15.Method03192(64);
		monoBehaviour104_4.monoBehaviour183_15.Method05119(64);
		monoBehaviour104_4.monoBehaviour183_16.Method03192(64);
		monoBehaviour104_4.monoBehaviour183_16.Method05119(64);
		monoBehaviour104_4.monoBehaviour419_80.Method03820(struct028_2.text242);
		monoBehaviour104_4.monoBehaviour419_81.Method03820(Class214.Method00607(struct028_2.enum016_1.ToString() + " quality"));
		monoBehaviour104_4.monoBehaviour183_17.Method02946(Method03326(struct028_2.enum016_1));
	}

	public void Method00245()
	{
		flag221 = true;
		flag217 = true;
		MonoBehaviour297.Method00313(false);
		MonoBehaviour297.Method00465();
		monoBehaviour183_24.Method00901().SetActive(false);
		MonoBehaviour013.Method00549("JJJJIIJIJIJJJJIIIJIJIIIJJJJIJJJIJIJJJJIJIJJJIII", true);
	}

	private Color Method03345(Enum085 enum085_1)
	{
		switch (enum085_1)
		{
		case Enum085.Default:
		case Enum085.Normal:
			return new Color(0.63f, 0.63f, 0.63f, 1f);
		case Enum085.Basic:
			return new Color(0.07f, 0.65f, 0.87f, 1f);
		case Enum085.Professional:
			return new Color(0.9f, 0f, 0f, 1f);
		case Enum085.Legendary:
			return new Color(0.87f, 0f, 0.38f, 1f);
		default:
			return new Color(0.63f, 0.63f, 0.63f, 1f);
		}
	}

	[CompilerGenerated]
	private static void Method03346()
	{
		MonoBehaviour067.Method00549(Class214.Method00607("Cancel"));
		MonoBehaviour003.Method00336(false);
	}

	private int Method03347(string text830)
	{
		if (flag216)
		{
			for (int i = 0; i < arrayOfCase1.Length; i++)
			{
				if (arrayOfCase1[i].Name == text830)
				{
					return i;
				}
			}
		}
		else
		{
			for (int j = 0; j < arrayOfCase2.Length; j++)
			{
				if (arrayOfCase2[j].Name == text830)
				{
					return j;
				}
			}
		}
		return -1;
	}

	[CompilerGenerated]
	private static void Method03348()
	{
		MonoBehaviour067.Method00549(Class214.Method00607("Video not available"));
		MonoBehaviour003.Method00336(false);
	}

	private Case Method03349(string text831)
	{
		if (flag216)
		{
			for (int i = 0; i < arrayOfCase1.Length; i++)
			{
				if (arrayOfCase1[i].Name == text831)
				{
					return arrayOfCase1[i];
				}
			}
		}
		else
		{
			for (int j = 0; j < arrayOfCase2.Length; j++)
			{
				if (arrayOfCase2[j].Name == text831)
				{
					return arrayOfCase2[j];
				}
			}
		}
		return null;
	}

	[CompilerGenerated]
	private static void Method03350(string text832)
	{
		MonoBehaviour003.Method00336(false);
		MonoBehaviour067.Method00549(text832);
	}

	[CompilerGenerated]
	private void Method03351()
	{
		MonoBehaviour013.Method00549("CaseFinish", false);
		MonoBehaviour231.Method04478(1f, 0f, 0.3f);
		if (flag216)
		{
			if (flag218)
			{
				Color color109 = Method03345(weaponSkinData1.Quality);
				if (weaponSkinData1.Quality != Enum085.Default && weaponSkinData1.Quality != Enum085.Normal && weaponData4.Type != Enum104.Knife)
				{
					monoBehaviour250_14.Method00901().SetActive(flag219);
				}
				else
				{
					monoBehaviour250_14.Method00901().SetActive(false);
				}
				gameObject66.gameObject.SetActive(CryptoBool.Method00074(weaponData4.Secret));
				monoBehaviour033_4.Method01003();
				monoBehaviour183_24.Method02946(color109);
				monoBehaviour183_24.Method00912(0.6f);
				monoBehaviour183_24.Method00901().SetActive(true);
				monoBehaviour419_90.Method03820(CryptoString.Method00074(weaponData4.Name) + " | " + weaponSkinData1.Name);
				monoBehaviour419_91.Method03820(Class214.Method00607(weaponSkinData1.Quality.ToString() + " quality"));
				monoBehaviour183_25.Method02946(color109);
				gameObject63.SetActive(true);
				gameObject64.SetActive(false);
				MonoBehaviour297.Method00313(true);
				MonoBehaviour297.Method05362(new Rect(0f, 0f, 1f, 1f), 0.5f);
				MonoBehaviour297.Method00549(CryptoString.Method00074(weaponData4.Name));
				MonoBehaviour297.Method00414(CryptoInt.Method00074(weaponData4.ID), CryptoInt.Method00074(weaponSkinData1.ID));
				gameObject65.SetActive(flag220);
			}
			else
			{
				Color iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2 = Method03345(Enum085.Normal);
				monoBehaviour183_24.Method02946(iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2);
				monoBehaviour183_24.Method00912(0.6f);
				monoBehaviour183_24.Method00901().SetActive(true);
				gameObject63.SetActive(false);
				gameObject64.SetActive(true);
				monoBehaviour183_25.Method02946(iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2);
				MonoBehaviour297.Method00313(true);
				MonoBehaviour297.Method05362(new Rect(0f, 0f, 1f, 1f), 0.5f);
				MonoBehaviour297.Method00549("BS Gold");
				gameObject65.SetActive(false);
				monoBehaviour250_14.Method00901().SetActive(false);
				gameObject66.gameObject.SetActive(false);
			}
		}
		else
		{
			Color iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI3 = Method03326(struct028_1.enum016_1);
			monoBehaviour250_14.Method00901().SetActive(false);
			monoBehaviour033_4.Method01003();
			gameObject66.gameObject.SetActive(false);
			monoBehaviour183_24.Method02946(iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI3);
			monoBehaviour183_24.Method00912(0.6f);
			monoBehaviour183_24.Method00901().SetActive(true);
			monoBehaviour419_90.Method03820(struct028_1.text242);
			monoBehaviour419_91.Method03820(Class214.Method00607(struct028_1.enum016_1.ToString() + " quality"));
			monoBehaviour183_25.Method02946(iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI3);
			gameObject63.SetActive(true);
			gameObject64.SetActive(false);
			MonoBehaviour297.Method00313(true);
			MonoBehaviour297.Method05362(new Rect(0f, 0f, 1f, 1f), 0.5f);
			MonoBehaviour297.Method00549("Sticker");
			MonoBehaviour297.Method00414(0, CryptoInt.Method00074(struct028_1.cryptoInt26));
			gameObject65.SetActive(false);
		}
		MonoBehaviour005.Method00376("AccountUpdate");
	}

	private void Start()
	{
		MonoBehaviour399 monoBehaviour399_5 = MonoBehaviour399.Method00607(monoBehaviour183_24.Method00901());
		monoBehaviour399_5.delegate089_1 = Method00504;
	}

	private void OnEnable()
	{
		Class033.delegate015_6 = (Class033.Delegate015)Delegate.Combine(Class033.delegate015_6, new Class033.Delegate015(OnDisconnectedFromPhoton));
	}
}
