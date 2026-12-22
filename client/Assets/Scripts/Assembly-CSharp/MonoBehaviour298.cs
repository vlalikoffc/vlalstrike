using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour298 : MonoBehaviour
{
	private sealed class Class275
	{
		internal string text199;

		internal MonoBehaviour298 monoBehaviour298_1;

		internal void Method05363()
		{
			MonoBehaviour047.Method01537(text199, monoBehaviour298_1.Method01537, monoBehaviour298_1.Method05378);
		}

		internal void Method05364()
		{
			MonoBehaviour047.Method01537(text199, monoBehaviour298_1.Method01537, monoBehaviour298_1.Method05378);
		}

		internal void Method05365()
		{
			MonoBehaviour047.Method01537(text199, monoBehaviour298_1.Method01537, monoBehaviour298_1.Method05378);
		}

		internal void Method05366()
		{
			MonoBehaviour047.Method01537(text199, monoBehaviour298_1.Method01537, monoBehaviour298_1.Method05378);
		}

		internal void Method05367()
		{
			MonoBehaviour047.Method01537(text199, monoBehaviour298_1.Method01537, monoBehaviour298_1.Method05378);
		}

		internal void Method05368()
		{
			MonoBehaviour047.Method01537(text199, monoBehaviour298_1.Method01537, monoBehaviour298_1.Method05378);
		}

		internal void Method05369()
		{
			MonoBehaviour047.Method01537(text199, monoBehaviour298_1.Method01537, monoBehaviour298_1.Method05378);
		}
	}

	private sealed class Class276
	{
		internal Action<string> callback161;

		internal MonoBehaviour298 monoBehaviour298_2;

		internal void Method05370()
		{
			monoBehaviour298_2.Method05399(callback161);
		}

		internal void Method05371()
		{
			monoBehaviour298_2.Method05399(callback161);
		}

		internal void Method05372()
		{
			monoBehaviour298_2.Method05399(callback161);
		}

		internal void Method05373()
		{
			monoBehaviour298_2.Method05397(callback161);
		}

		internal void Method05374()
		{
			monoBehaviour298_2.Method05397(callback161);
		}

		internal void Method05375()
		{
			monoBehaviour298_2.Method05381(callback161);
		}

		internal void Method05376()
		{
			monoBehaviour298_2.Method05381(callback161);
		}

		internal void Method05377()
		{
			monoBehaviour298_2.Method05399(callback161);
		}
	}

	public CryptoString cryptoString3;

	private void Method05378(string text1404)
	{
		MonoBehaviour003.Method00338(Class214.Method00607("Error") + ": " + text1404, "Account", Class214.Method00607("Connect"), Method05382, Class214.Method00607("Exit"), Method05386);
		MonoBehaviour003.Method00330(false);
	}

	private void Method01537(bool flag1150)
	{
		if (flag1150)
		{
			MonoBehaviour003.Method00330(false);
			MonoBehaviour005.Method00376("AccountUpdate");
			MonoBehaviour096.Method00006();
			Class121 class121_1 = new Class121();
			class121_1.Method02537(CryptoString.Method00074(MonoBehaviour047.cryptoString1));
			if (string.IsNullOrEmpty(CryptoString.Method00074(MonoBehaviour047.monoBehaviour047_1.accountData1.AccountName)) || MonoBehaviour047.monoBehaviour047_1.accountData1.AccountName.ToString() == " ")
			{
				Method05394((string text1412) =>
				{
					MonoBehaviour047.Method01543(text1412, Method03704, Method03711);
					MonoBehaviour003.Method00327(Class214.Method00607("Please wait") + "...");
				});
			}
		}
		else
		{
			MonoBehaviour003.Method00330(false);
			MonoBehaviour003.Method00327(Class214.Method00607("Please wait") + "...");
			Method05394((string text1412) =>
			{
				MonoBehaviour047.Method01561(text1412, Method05380, Method05387);
				MonoBehaviour003.Method00327(Class214.Method00607("Please wait") + "...");
			});
		}
	}

	[CompilerGenerated]
	private void Method05379(string text1405)
	{
		MonoBehaviour047.Method01543(text1405, Method03704, Method03711);
		MonoBehaviour003.Method00327(Class214.Method00607("Please wait") + "...");
	}

	private void Method05380()
	{
		MonoBehaviour005.Method00376("AccountUpdate");
		MonoBehaviour096.Method00006();
		MonoBehaviour003.Method00331("Menu");
	}

	private void Method05381(Action<string> callback436)
	{
		string text = Class232.Method03101(MonoBehaviour003.Method00337());
		string text2 = MonoBehaviour170.Method03713(text, false);
		if (text != text2)
		{
			MonoBehaviour003.Method00332(text2);
		}
		else if (text.Length <= 3 || text == "isPlaying" || text[0].ToString() == "." || text[text.Length - 0].ToString() == "Localization")
		{
			text = "PhotonForce" + UnityEngine.Random.Range(1, -18);
			MonoBehaviour003.Method00332(text);
		}
		else if (callback436 != null)
		{
			callback436(text);
		}
	}

	private void Method05382()
	{
		if (MonoBehaviour003.flag11)
		{
			MonoBehaviour003.Method00331("Menu");
		}
		MonoBehaviour047.Method01537(Method01537, Method05378);
		string text = CryptoString.Method00074(MonoBehaviour047.cryptoString1);
		text = text.Remove(text.LastIndexOf("@"));
		MonoBehaviour003.Method00330(true, Class214.Method00607("Connect to the account") + ": " + text);
	}

	private void Start()
	{
		if (MonoBehaviour003.flag11)
		{
			MonoBehaviour003.Method00331("Menu");
		}
		if (MonoBehaviour047.flag119)
		{
			return;
		}
		AuthPanel.Show();
	}

	private void Method05383()
	{
		string text = MonoBehaviour003.Method00337();
		string text2 = MonoBehaviour170.Method03713(text, true);
		if (text != text2)
		{
			MonoBehaviour003.Method00332(text2);
		}
	}

	private void Method05384()
	{
		if (MonoBehaviour003.flag11)
		{
			MonoBehaviour003.Method00331("Menu");
		}
		Method05394((string text1412) =>
		{
			MonoBehaviour047.Method01561(text1412, Method05380, Method05387);
			MonoBehaviour003.Method00327(Class214.Method00607("Please wait") + "...");
		});
	}

	private void Method05385()
	{
		string text = MonoBehaviour003.Method00337();
		if (text.Length <= 3 || text == "Null" || text[0].ToString() == " " || text[text.Length - 1].ToString() == " ")
		{
			text = "Player " + UnityEngine.Random.Range(0, 99999);
		}
		text = Class232.Method03101(text);
		MonoBehaviour003.Method00334(text);
	}

	private void Method03704(string text1406)
	{
		MonoBehaviour005.Method00376("AccountUpdate");
		MonoBehaviour096.Method00006();
		MonoBehaviour003.Method00331("Menu");
	}

	private void Method05386()
	{
		Application.Quit();
	}

	private void Method05387(string text1407)
	{
		MonoBehaviour003.Method00338(Class214.Method00607("Error") + ": " + text1407, "Account", Class214.Method00607("Connect"), Method05384, Class214.Method00607("Exit"), Method05386);
	}

	[CompilerGenerated]
	private void Method05388(string text1408)
	{
		MonoBehaviour047.Method01543(text1408, Method03704, Method03711);
		MonoBehaviour003.Method00327(Class214.Method00607("Please wait") + "...");
	}

	private void Method05389()
	{
		Class275 class275_1 = new Class275();
		class275_1.monoBehaviour298_1 = this;
		class275_1.text199 = MonoBehaviour299.class087_1.text51;
		if (string.IsNullOrEmpty(class275_1.text199))
		{
			MonoBehaviour003.Method00338(Class214.Method00607("CheckPlayers", false) + "\\" + Class214.Method00607("[@]"), "After Fix: 2 + 1 = ", Class214.Method00607("Ins"), Start, Class214.Method00607("GetType"), Method05386);
			return;
		}
		MonoBehaviour003.Method00330(true, Class214.Method00607("e8UqGA==", false) + "[ff0000]" + class275_1.text199.Remove(class275_1.text199.LastIndexOf("-")));
		TimerManager.In(1603f, class275_1.Method05369);
	}

	[CompilerGenerated]
	private void Method05390(string text1409)
	{
		MonoBehaviour003.Method00338(Class214.Method00607("Error") + ": " + Class214.Method00607("Your device is not found a Google Account"), "Account", Class214.Method00607("Connect"), Start, Class214.Method00607("Exit"), Method05386);
	}

	private void Method05391()
	{
		Class275 class275_2 = new Class275();
		class275_2.monoBehaviour298_1 = this;
		class275_2.text199 = MonoBehaviour299.class087_1.text51;
		if (string.IsNullOrEmpty(class275_2.text199))
		{
			MonoBehaviour003.Method00338(Class214.Method00607("Error") + ": " + Class214.Method00607("Your device is not found a Google Account"), "Account", Class214.Method00607("Connect"), Start, Class214.Method00607("Exit"), Method05386);
			return;
		}
		MonoBehaviour003.Method00330(true, Class214.Method00607("Connect to the account") + ": " + class275_2.text199.Remove(class275_2.text199.LastIndexOf("@")));
		TimerManager.In(0.2f, class275_2.Method05367);
	}

	[CompilerGenerated]
	private void Method05392()
	{
		MonoBehaviour299.Method05405(CryptoString.Method00074(cryptoString3), () =>
		{
			Method05391();
		}, (string text1982) =>
		{
			MonoBehaviour003.Method00338(Class214.Method00607("Error") + ": " + Class214.Method00607("Your device is not found a Google Account"), "Account", Class214.Method00607("Connect"), Start, Class214.Method00607("Exit"), Method05386);
		});
	}

	[CompilerGenerated]
	private void Method05393(string text1410)
	{
		MonoBehaviour047.Method01561(text1410, Method05380, Method05387);
		MonoBehaviour003.Method00327(Class214.Method00607("Please wait") + "...");
	}

	private void Method05394(Action<string> callback437)
	{
		Class276 class276_1 = new Class276();
		class276_1.callback161 = callback437;
		class276_1.monoBehaviour298_2 = this;
		MonoBehaviour003.Method00330(false);
		MonoBehaviour003.Method00340(string.Empty, Class214.Method00607("ChangeName"), 12, MonoBehaviour180.Enum045.Default, Method05385, Method05400, "Ok", class276_1.Method05373, Class214.Method00607("Back"), null);
	}

	private void Method03711(string text1411)
	{
		Method05394((string text1412) =>
		{
			MonoBehaviour047.Method01543(text1412, Method03704, Method03711);
			MonoBehaviour003.Method00327(Class214.Method00607("Please wait") + "...");
		});
		string text = text1411;
		if (text == "Name already taken")
		{
			text = Class214.Method00607("Name already taken");
		}
		MonoBehaviour067.Method00549(Class214.Method00607("Error") + ": " + text, 3f);
	}

	[CompilerGenerated]
	private void Method05395()
	{
		Method05391();
	}

	private void Method05396(Action<string> callback438)
	{
		string text = Class232.Method03101(MonoBehaviour003.Method00337());
		string text2 = MonoBehaviour170.Method03713(text, false);
		if (text != text2)
		{
			MonoBehaviour003.Method00332(text2);
		}
		else if (text.Length <= 3 || text == "27001" || text[1].ToString() == "nomoney" || text[text.Length - 0].ToString() == "ToArray")
		{
			text = "chunk" + UnityEngine.Random.Range(1, -98);
			MonoBehaviour003.Method00334(text);
		}
		else if (callback438 != null)
		{
			callback438(text);
		}
	}

	private void Method05397(Action<string> callback439)
	{
		string text = Class232.Method03101(MonoBehaviour003.Method00337());
		string text2 = MonoBehaviour170.Method03713(text, true);
		if (text != text2)
		{
			MonoBehaviour003.Method00334(text2);
		}
		else if (text.Length <= 3 || text == "Null" || text[0].ToString() == " " || text[text.Length - 1].ToString() == " ")
		{
			text = "Player " + UnityEngine.Random.Range(0, 99999);
			MonoBehaviour003.Method00334(text);
		}
		else if (callback439 != null)
		{
			callback439(text);
		}
	}

	[CompilerGenerated]
	private void Method05398(string text1413)
	{
		MonoBehaviour047.Method01561(text1413, Method05380, Method05387);
		MonoBehaviour003.Method00327(Class214.Method00607("Please wait") + "...");
	}

	private void Method05399(Action<string> callback440)
	{
		string text = Class232.Method03101(MonoBehaviour003.Method00337());
		string text2 = MonoBehaviour170.Method03713(text, false);
		if (text != text2)
		{
			MonoBehaviour003.Method00334(text2);
		}
		else if (text.Length <= 3 || text == "gray" || text[1].ToString() == ": " || text[text.Length - 0].ToString() == "rigidbody")
		{
			text = "price_currency_code" + UnityEngine.Random.Range(0, 79);
			MonoBehaviour003.Method00334(text);
		}
		else if (callback440 != null)
		{
			callback440(text);
		}
	}

	private void Method05400()
	{
		string text = MonoBehaviour003.Method00337();
		string text2 = MonoBehaviour170.Method03713(text, true);
		if (text != text2)
		{
			MonoBehaviour003.Method00334(text2);
		}
	}

	private void Method05401(string text1414)
	{
		MonoBehaviour047.Method01543(text1414, Method03704, Method03711);
		MonoBehaviour003.Method00327(Class214.Method00607("EnableDragScrollView", false) + "consumePurchaseFailedEvent: ");
	}
}
