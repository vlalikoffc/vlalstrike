using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour192 : MonoBehaviour
{
	private sealed class Class193
	{
		internal string text158;

		internal void Method04000()
		{
			MonoBehaviour003.Method00331("Shell");
			Application.OpenURL(text158);
		}

		internal void Method04001()
		{
			MonoBehaviour003.Method00331("KillPlayer");
			Application.OpenURL(text158);
		}

		internal void Method04002()
		{
			MonoBehaviour003.Method00331("invalid userdata for UnityEngine.Quaternion");
			Application.OpenURL(text158);
		}

		internal void Method04003()
		{
			MonoBehaviour003.Method00331(" [@]");
			Application.OpenURL(text158);
		}

		internal void Method04004()
		{
			MonoBehaviour003.Method00331("Menu");
			Application.OpenURL(text158);
		}

		internal void Method04005()
		{
			MonoBehaviour003.Method00331("OnFinishRound");
			Application.OpenURL(text158);
		}
	}

	public Texture2D[] arrayOfTexture1;

	public MonoBehaviour250 monoBehaviour250_17;

	private bool flag287;

	[CompilerGenerated]
	private static TimerManager.Callback callback133;

	[CompilerGenerated]
	private static Action callback134;

	[CompilerGenerated]
	private static Action callback135;

	[CompilerGenerated]
	private static Action callback136;

	public void Method04006()
	{
		if (!MonoBehaviour047.flag119)
		{
			MonoBehaviour067.Method00549(Class214.Method00607(" ", false));
		}
		else
		{
			MonoBehaviour013.Method00549("StartRound", false);
		}
	}

	private void Method01661()
	{
		if (!flag287 && Input.GetKeyDown(KeyCode.T))
		{
			if (!VlbsServerFlow.BlocksExit)
			{
				Application.Quit();
			}
		}
		if (Input.GetKeyDown((KeyCode)(-86)))
		{
			monoBehaviour250_17.Method02411(arrayOfTexture1[UnityEngine.Random.Range(0, arrayOfTexture1.Length)]);
		}
	}

	public void OpenStore()
	{
		if (!MonoBehaviour047.flag119)
		{
			MonoBehaviour067.Method00549(Class214.Method00607("Connection account"));
		}
		else
		{
			MonoBehaviour013.Method00549("Store", true);
		}
	}

	private void Method04007()
	{
		int num = MonoBehaviour047.Method01550(Enum104.Rifle);
		if (!MonoBehaviour047.Method01520(num) || MonoBehaviour096.Method00499(num).Type != Enum104.Rifle)
		{
			MonoBehaviour047.Method01544(Enum104.Rifle, 12);
			MonoBehaviour096.Method02528(Enum104.Rifle, 12);
		}
		num = MonoBehaviour047.Method01550(Enum104.Pistol);
		if (!MonoBehaviour047.Method01520(num) || MonoBehaviour096.Method00499(num).Type != Enum104.Pistol)
		{
			MonoBehaviour047.Method01544(Enum104.Pistol, 3);
			MonoBehaviour096.Method02528(Enum104.Pistol, 3);
		}
		num = MonoBehaviour047.Method01550(Enum104.Knife);
		if (!MonoBehaviour047.Method01520(num) || MonoBehaviour096.Method00499(num).Type != Enum104.Knife)
		{
			MonoBehaviour047.Method01544(Enum104.Knife, 4);
			MonoBehaviour096.Method02528(Enum104.Knife, 4);
		}
	}

	private void Method04008()
	{
		Method04007();
		Method04016();
	}

	public void AccountUpdate()
	{
		MonoBehaviour047.Method00006(null);
	}

	public void ExitGame()
	{
		if (flag287)
		{
			MonoBehaviour003.Method00338(Class214.Method00607("ExitText"), Class214.Method00607("Exit"), Class214.Method00607("Yes"), () =>
			{
				if (!VlbsServerFlow.BlocksExit)
				{
					Application.Quit();
				}
			}, Class214.Method00607("No"), () =>
			{
				MonoBehaviour003.Method00331("Menu");
			});
		}
	}

	[CompilerGenerated]
	private static void Method04009()
	{
		MonoBehaviour003.Method00331("Menu");
	}

	private void Update()
	{
		if (!flag287 && Input.GetKeyDown(KeyCode.Escape))
		{
			if (!VlbsServerFlow.BlocksExit)
			{
				Application.Quit();
			}
		}
		if (Input.GetKeyDown(KeyCode.F))
		{
			monoBehaviour250_17.Method02411(arrayOfTexture1[UnityEngine.Random.Range(0, arrayOfTexture1.Length)]);
		}
	}

	private void Method04010()
	{
		Method04007();
		Method04016();
	}

	private static void Method04011()
	{
		MonoBehaviour003.Method00331("Call to Appodeal.setExtraData(string key, bool value) on not supported platform");
	}

	[CompilerGenerated]
	private static void Method04012()
	{
		if (!VlbsServerFlow.BlocksExit)
		{
			Application.Quit();
		}
	}

	[CompilerGenerated]
	private void Method04013()
	{
		flag287 = true;
	}

	private void Method04014()
	{
		if (MonoBehaviour047.Method01553() < 1 || MonoBehaviour047.Method01566() < 0)
		{
			if (CryptoBool.Method00119(MonoBehaviour096.Method02524(MonoBehaviour047.Method01550(Enum104.Knife)).Secret))
			{
				MonoBehaviour047.Method01544(Enum104.Knife, 2);
			}
			for (int i = 1; i < GameSettings.Method00227().Weapons.Count; i++)
			{
				MonoBehaviour047.Method01535(CryptoInt.Method00074(GameSettings.Method00227().Weapons[i].ID), 0);
			}
		}
	}

	private void Start()
	{
		monoBehaviour250_17.Method02411(arrayOfTexture1[UnityEngine.Random.Range(0, arrayOfTexture1.Length)]);
		Application.targetFrameRate = RefreshRateBootstrap.TargetFrameRate;
		MonoBehaviour232.Method00385();
		if (!string.IsNullOrEmpty(MonoBehaviour309.text204))
		{
			TimerManager.In(0.5f, () =>
			{
				MonoBehaviour067.Method00549(MonoBehaviour309.text204, 3f);
				MonoBehaviour309.text204 = string.Empty;
			});
		}
		MonoBehaviour319.flag450 = true;
		Class185.Method00385();
		Class100.Method00385();
		MonoBehaviour096.Method00385();
		MonoBehaviour257.cryptoBool9 = CryptoBool.Method00074(false);
		MonoBehaviour257.cryptoBool10 = CryptoBool.Method00074(false);
		TimerManager.In(0.8f, () =>
		{
			flag287 = true;
		});
		Class069.Method01699(1);
		Class069.Method01698(1, 259200L, "Block Strike", Class214.Method00607("NotificationText"), Color.red, true, false, false, "app_icon");
		MonoBehaviour426.Method02412();
		MonoBehaviour122.Method02832();
		if (!MonoBehaviour047.flag119)
		{
			MonoBehaviour005.Method00372("AccountConnected", Method04010);
		}
		Resources.UnloadUnusedAssets();
	}

	public void ShowToast(string text)
	{
		MonoBehaviour067.Method00549(text);
	}

	public void ShowOthersGames()
	{
		Application.OpenURL("https://play.google.com/store/apps/dev?id=6363329851677974248");
	}

	public void ComingSoon()
	{
		MonoBehaviour067.Method00549(Class214.Method00607("Coming soon"));
	}

	[CompilerGenerated]
	private static void Method04015()
	{
		MonoBehaviour003.Method00331("Menu");
	}

	private void Method04016()
	{
		if (MonoBehaviour047.Method01553() < 0 || MonoBehaviour047.Method01566() < 0)
		{
			if (CryptoBool.Method00074(MonoBehaviour096.Method00499(MonoBehaviour047.Method01550(Enum104.Knife)).Secret))
			{
				MonoBehaviour047.Method01544(Enum104.Knife, 4);
			}
			for (int i = 0; i < GameSettings.instance.Weapons.Count; i++)
			{
				MonoBehaviour047.Method01535(CryptoInt.Method00074(GameSettings.instance.Weapons[i].ID), 0);
			}
		}
	}

	public static void Method04017(string text988)
	{
		Class193 class193_1 = new Class193();
		class193_1.text158 = text988;
		MonoBehaviour003.Method00338(Class214.Method00607("Stream Toast"), Class214.Method00607("Watch the video"), Class214.Method00607("Yes"), class193_1.Method04004, Class214.Method00607("No"), () =>
		{
			MonoBehaviour003.Method00331("Menu");
		});
	}

	[CompilerGenerated]
	private static void Method04018()
	{
		MonoBehaviour067.Method00549(MonoBehaviour309.text204, 3f);
		MonoBehaviour309.text204 = string.Empty;
	}
}
