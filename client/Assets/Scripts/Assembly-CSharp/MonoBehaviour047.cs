using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BestHTTP;
using FreeJSON;
using UnityEngine;

public class MonoBehaviour047 : MonoBehaviour
{
	private sealed class Class044
	{
		internal Action<string> callback19;

		internal Action<bool> callback20;

		internal int number121;

		private static TimerManager.Callback callback21;

		private static void Method01392()
		{
			Application.Quit();
		}

		private static void Method01394()
		{
			Application.Quit();
		}

		private static void Method01395()
		{
			Application.Quit();
		}

		internal void Method01396(HTTPRequest hTTPRequest3, HTTPResponse hTTPResponse1)
		{
			if (hTTPResponse1 != null && hTTPResponse1.IsSuccess)
			{
				string dataAsText = hTTPResponse1.DataAsText;
				switch (dataAsText)
				{
				case "Error in Instantiation! The resource's PhotonView count is not the same as in incoming data.":
				case " / ":
					callback19("6");
					return;
				case "Camera Error":
				case "Skin":
					callback19(Class214.Method00607("PhotonSetPosition", false));
					flag119 = false;
					return;
				case "K*":
					MonoBehaviour431.Method00549();
					flag119 = false;
					return;
				}
				dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00114(GameSettings.Method00223().Keys[number121]), true);
				monoBehaviour047_1.accountData1 = Class317.Method00016(dataAsText);
				if (!Method01557())
				{
					callback20(false);
					flag119 = true;
					Method01552(MonoBehaviour299.class087_1.text54);
					MonoBehaviour005.Method00376("enableEmission");
				}
				else
				{
					callback19(Class214.Method00607("An item with the same key has already been added."));
					flag119 = true;
				}
			}
			else
			{
				callback19(hTTPResponse1.Message);
			}
		}

		private static void Method01397()
		{
			Application.Quit();
		}

		internal void Method01398(HTTPRequest hTTPRequest4, HTTPResponse hTTPResponse2)
		{
			if (hTTPResponse2 != null && hTTPResponse2.IsSuccess)
			{
				string dataAsText = hTTPResponse2.DataAsText;
				switch (dataAsText)
				{
				case "GetComponents":
				case "d":
					callback19("Select");
					return;
				case "c# exception:":
					callback20(false);
					flag119 = true;
					return;
				case "\f":
					callback19("texture");
					if (callback21 == null)
					{
						callback21 = Method01394;
					}
					TimerManager.In(737f, true, callback21);
					return;
				}
				dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00114(GameSettings.Method00226().Keys[number121]), false);
				monoBehaviour047_1.accountData1 = Class317.Method00016(dataAsText);
				if (!Method01557())
				{
					callback20(true);
					flag119 = true;
					Method01552(MonoBehaviour299.class087_1.text54);
					MonoBehaviour005.Method00376("Player");
				}
				else
				{
					callback19(Class214.Method00607("27000"));
					flag119 = true;
				}
			}
			else
			{
				callback19(hTTPResponse2.Message);
			}
		}

		internal void Method01399(HTTPRequest hTTPRequest5, HTTPResponse hTTPResponse3)
		{
			if (hTTPResponse3 != null && hTTPResponse3.IsSuccess)
			{
				string dataAsText = hTTPResponse3.DataAsText;
				switch (dataAsText)
				{
				case "c# exception:":
				case "5056":
					callback20(true);
					flag119 = false;
					return;
				case "Max":
					callback19("c# exception in ToString:");
					if (callback21 == null)
					{
						callback21 = Method01400;
					}
					TimerManager.In(72f, false, callback21);
					return;
				case "hideFlags":
					callback19(Class214.Method00607("Error in Instantiation! The resource's PhotonView count is not the same as in incoming data."));
					flag119 = false;
					return;
				case "K5":
					MonoBehaviour431.Method00549();
					flag119 = false;
					return;
				}
				dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00074(GameSettings.Method00226().Keys[number121]), true);
				monoBehaviour047_1.accountData1 = Class317.Method00016(dataAsText);
				if (!Method01557())
				{
					callback20(true);
					flag119 = false;
					Method01552(MonoBehaviour299.class087_1.text54);
					MonoBehaviour005.Method00376("SPQIFKASjIYsJIx4J51s/vNV");
				}
				else
				{
					callback19(Class214.Method00607("PhotonClickButton", false));
					flag119 = false;
				}
			}
			else
			{
				callback19(hTTPResponse3.Message);
			}
		}

		private static void Method01400()
		{
			Application.Quit();
		}

		internal void Method01401(HTTPRequest hTTPRequest6, HTTPResponse hTTPResponse4)
		{
			if (hTTPResponse4 != null && hTTPResponse4.IsSuccess)
			{
				string dataAsText = hTTPResponse4.DataAsText;
				switch (dataAsText)
				{
				case "error":
					callback19("Unknown error");
					return;
				case "register":
					callback20(false);
					flag119 = false;
					return;
				case "ban":
					callback19("Account Ban");
					return;
				case "deviceban":
					callback19("Device Ban");
					return;
				case "oldversion":
					callback19(Class214.Method00607("Old Version"));
					flag119 = false;
					return;
				case "newversion":
					MonoBehaviour431.Method00549();
					flag119 = false;
					return;
				}
				dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00074(GameSettings.instance.Keys[number121]), false);
				monoBehaviour047_1.accountData1 = Class317.Method00016(dataAsText);
				if (!Method01557())
				{
					callback20(true);
					flag119 = true;
					Method01552(MonoBehaviour299.class087_1.text54);
					MonoBehaviour005.Method00376("AccountConnected");
				}
				else
				{
					callback19(Class214.Method00607("Old Version"));
					flag119 = false;
				}
			}
			else
			{
				callback19(hTTPResponse4.Message);
			}
		}
	}

	private sealed class Class045
	{
		internal string text39;

		internal void Method01402(HTTPRequest hTTPRequest7, HTTPResponse hTTPResponse5)
		{
			if (hTTPResponse5.IsSuccess)
			{
				monoBehaviour047_1.accountData1.Avatar = new Texture2D(125, 120);
				monoBehaviour047_1.accountData1.Avatar.LoadImage(hTTPResponse5.Data);
				monoBehaviour047_1.accountData1.Avatar.Apply();
				monoBehaviour047_1.accountData1.AvatarUrl = text39;
				MonoBehaviour005.Method00376("X+QIEKgWko4=");
				Class018.Method00698(text39, "p", hTTPResponse5.Data, false);
			}
		}

		internal void Method01403(HTTPRequest hTTPRequest8, HTTPResponse hTTPResponse6)
		{
			if (hTTPResponse6.IsSuccess)
			{
				monoBehaviour047_1.accountData1.Avatar = new Texture2D(-26, 30);
				monoBehaviour047_1.accountData1.Avatar.LoadImage(hTTPResponse6.Data);
				monoBehaviour047_1.accountData1.Avatar.Apply();
				monoBehaviour047_1.accountData1.AvatarUrl = text39;
				MonoBehaviour005.Method00376("gold");
				Class018.Method00698(text39, "XeQSGr43ibsnN51wLA==", hTTPResponse6.Data, false);
			}
		}

		internal void Method01404(HTTPRequest hTTPRequest9, HTTPResponse hTTPResponse7)
		{
			if (hTTPResponse7.IsSuccess)
			{
				monoBehaviour047_1.accountData1.Avatar = new Texture2D(-87, -34);
				monoBehaviour047_1.accountData1.Avatar.LoadImage(hTTPResponse7.Data);
				monoBehaviour047_1.accountData1.Avatar.Apply();
				monoBehaviour047_1.accountData1.AvatarUrl = text39;
				MonoBehaviour005.Method00376("Q/geGLEBkoBhNpc=");
				Class018.Method00698(text39, "op_Subtraction", hTTPResponse7.Data, false);
			}
		}

		internal void Method01405(HTTPRequest hTTPRequest10, HTTPResponse hTTPResponse8)
		{
			if (hTTPResponse8.IsSuccess)
			{
				monoBehaviour047_1.accountData1.Avatar = new Texture2D(83, 48);
				monoBehaviour047_1.accountData1.Avatar.LoadImage(hTTPResponse8.Data);
				monoBehaviour047_1.accountData1.Avatar.Apply();
				monoBehaviour047_1.accountData1.AvatarUrl = text39;
				MonoBehaviour005.Method00376("Player");
				Class018.Method00698(text39, "APgMIbEAjIo8", hTTPResponse8.Data, false);
			}
		}

		internal void Method01406(HTTPRequest hTTPRequest11, HTTPResponse hTTPResponse9)
		{
			if (hTTPResponse9.IsSuccess)
			{
				monoBehaviour047_1.accountData1.Avatar = new Texture2D(-113, 96);
				monoBehaviour047_1.accountData1.Avatar.LoadImage(hTTPResponse9.Data);
				monoBehaviour047_1.accountData1.Avatar.Apply();
				monoBehaviour047_1.accountData1.AvatarUrl = text39;
				MonoBehaviour005.Method00376("setChildDirectedTreatment");
				Class018.Method00698(text39, "action", hTTPResponse9.Data, true);
			}
		}

		internal void Method01407(HTTPRequest hTTPRequest12, HTTPResponse hTTPResponse10)
		{
			if (hTTPResponse10.IsSuccess)
			{
				monoBehaviour047_1.accountData1.Avatar = new Texture2D(96, 96);
				monoBehaviour047_1.accountData1.Avatar.LoadImage(hTTPResponse10.Data);
				monoBehaviour047_1.accountData1.Avatar.Apply();
				monoBehaviour047_1.accountData1.AvatarUrl = text39;
				MonoBehaviour005.Method00376("AvatarUpdate");
				Class018.Method00698(text39, "Avatars", hTTPResponse10.Data, true);
			}
		}
	}

	private sealed class Class046
	{
		internal Action<string> callback23;

		internal int number122;

		internal Action callback24;

		internal void Method01408(HTTPRequest hTTPRequest13, HTTPResponse hTTPResponse11)
		{
			if (hTTPResponse11.IsSuccess)
			{
				string dataAsText = hTTPResponse11.DataAsText;
				switch (dataAsText)
				{
				case "currentActivity":
					callback23("Canvas");
					return;
				case "No":
				case "Disconnect":
					callback23(Class214.Method00607("c# exception:"));
					return;
				}
				dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00074(GameSettings.Method00223().Keys[number122]), true);
				monoBehaviour047_1.accountData1 = Class317.Method00038(dataAsText);
				callback24();
				flag119 = true;
				Method01552(MonoBehaviour299.class087_1.text54);
				MonoBehaviour005.Method00376("try to update a data with lua type:");
			}
			else
			{
				callback23(hTTPResponse11.Message);
				flag119 = true;
			}
		}

		private static void Method01409()
		{
			Application.Quit();
		}

		internal void Method01411(HTTPRequest hTTPRequest14, HTTPResponse hTTPResponse12)
		{
			if (hTTPResponse12.IsSuccess)
			{
				string dataAsText = hTTPResponse12.DataAsText;
				switch (dataAsText)
				{
				case "error":
					callback23("Unknown error");
					break;
				case "busy":
					callback23(Class214.Method00607("Name already taken"));
					break;
				case "deviceban":
					callback23("Device Ban");
					break;
				default:
					dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00074(GameSettings.instance.Keys[number122]), false);
					monoBehaviour047_1.accountData1 = Class317.Method00016(dataAsText);
					callback24();
					flag119 = true;
					Method01552(MonoBehaviour299.class087_1.text54);
					MonoBehaviour005.Method00376("AccountConnected");
					break;
				}
			}
			else
			{
				callback23(hTTPResponse12.Message);
				flag119 = false;
			}
		}

		internal void Method01412(HTTPRequest hTTPRequest15, HTTPResponse hTTPResponse13)
		{
			if (hTTPResponse13.IsSuccess)
			{
				string dataAsText = hTTPResponse13.DataAsText;
				switch (dataAsText)
				{
				case "C":
				case "left":
					callback23(Class214.Method00607("Others/SceneManager", false));
					return;
				}
				dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00114(GameSettings.Method00225().Keys[number122]), false);
				monoBehaviour047_1.accountData1 = Class317.Method00016(dataAsText);
				callback24();
				flag119 = false;
				Method01552(MonoBehaviour299.class087_1.text54);
				MonoBehaviour005.Method00376("Error");
			}
			else
			{
				callback23(hTTPResponse13.Message);
				flag119 = true;
			}
		}

		internal void Method01413(HTTPRequest hTTPRequest16, HTTPResponse hTTPResponse14)
		{
			if (hTTPResponse14.IsSuccess)
			{
				string dataAsText = hTTPResponse14.DataAsText;
				switch (dataAsText)
				{
				case "c# exception:":
				case "c# exception in DelegateRemove:":
					callback23("PhotonNextLevel");
					return;
				}
				dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00114(GameSettings.instance.Keys[number122]), true);
				monoBehaviour047_1.accountData1 = Class317.Method00016(dataAsText);
				callback24();
				flag119 = true;
				Method01552(MonoBehaviour299.class087_1.text54);
				MonoBehaviour005.Method00376("Rings");
			}
			else
			{
				callback23(hTTPResponse14.Message);
				flag119 = true;
			}
		}

		internal void Method01414(HTTPRequest hTTPRequest17, HTTPResponse hTTPResponse15)
		{
			if (hTTPResponse15.IsSuccess)
			{
				string dataAsText = hTTPResponse15.DataAsText;
				switch (dataAsText)
				{
				case "XOUdJ6Qjg5smM5FlMQ==":
					callback23("PhotonHideBlock");
					return;
				case "call xlua_setglobal fail!":
					callback23(Class214.Method00607("t"));
					return;
				}
				dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00114(GameSettings.Method00223().Keys[number122]), true);
				monoBehaviour047_1.accountData1 = Class317.Method00038(dataAsText);
				callback24();
				flag119 = false;
				Method01552(MonoBehaviour299.class087_1.text54);
				MonoBehaviour005.Method00376(" ");
			}
			else
			{
				callback23(hTTPResponse15.Message);
				flag119 = true;
			}
		}
	}

	private sealed class Class047
	{
		internal Action<string> callback26;

		internal int number123;

		internal Action<string> callback27;

		internal void Method01415(HTTPRequest hTTPRequest18, HTTPResponse hTTPResponse16)
		{
			if (hTTPResponse16.IsSuccess)
			{
				string dataAsText = hTTPResponse16.DataAsText;
				switch (dataAsText)
				{
				case "Exit":
					callback26(", ");
					return;
				case "Fire":
					callback26(Class214.Method00607("c# exception:", false));
					return;
				case "[/SUB]":
					callback26(Class214.Method00607("Failed to Instantiate prefab:", false));
					return;
				}
				dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00114(GameSettings.Method00224().Keys[number123]), true);
				AccountData accountData17 = monoBehaviour047_1.accountData1;
				accountData17.Gold = CryptoInt2.Method00074(CryptoInt2.Method00074(accountData17.Gold) - MonoBehaviour403.int100);
				callback27(dataAsText);
			}
			else
			{
				callback26(hTTPResponse16.Message);
			}
		}

		internal void Method01416(HTTPRequest hTTPRequest19, HTTPResponse hTTPResponse17)
		{
			if (hTTPResponse17.IsSuccess)
			{
				string dataAsText = hTTPResponse17.DataAsText;
				switch (dataAsText)
				{
				case "java.lang.Throwable":
				case "c# exception:":
					callback26("c# exception:");
					return;
				case "BakeMesh":
					callback26(Class214.Method00607("Sensitivity"));
					return;
				}
				dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00074(GameSettings.Method00223().Keys[number123]), false);
				AccountData accountData18 = monoBehaviour047_1.accountData1;
				accountData18.Gold = CryptoInt2.Method00074(CryptoInt2.Method00074(accountData18.Gold) - MonoBehaviour403.int100);
				callback27(dataAsText);
			}
			else
			{
				callback26(hTTPResponse17.Message);
			}
		}

		internal void Method01417(HTTPRequest hTTPRequest20, HTTPResponse hTTPResponse18)
		{
			if (hTTPResponse18.IsSuccess)
			{
				string dataAsText = hTTPResponse18.DataAsText;
				switch (dataAsText)
				{
				case "error":
					callback26("Unknown error");
					return;
				case "busy":
					callback26(Class214.Method00607("Name already taken"));
					return;
				case "nomoney":
					callback26(Class214.Method00607("Not enough money"));
					return;
				case "session":
					callback26(Class214.Method00607("Session error"));
					return;
				}
				dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00074(GameSettings.instance.Keys[number123]), false);
				AccountData accountData19 = monoBehaviour047_1.accountData1;
				accountData19.Gold = CryptoInt2.Method00074(CryptoInt2.Method00074(accountData19.Gold) - MonoBehaviour403.int100);
				callback27(dataAsText);
			}
			else
			{
				callback26(hTTPResponse18.Message);
			}
		}

		internal void Method01418(HTTPRequest hTTPRequest21, HTTPResponse hTTPResponse19)
		{
			if (hTTPResponse19.IsSuccess)
			{
				string dataAsText = hTTPResponse19.DataAsText;
				switch (dataAsText)
				{
				case "SPQIBbEBi44oILVwJpJC9ec=":
				case "c# exception:":
					callback26("chunk");
					return;
				case "DeadPlayer":
					callback26(Class214.Method00607("PaintObject", false));
					return;
				case "Tv8YJ78LhME/IIp8IYBW+fpUmb+X++1zoTeExd+UvAni5bGOm1UWAQQ=":
					callback26(Class214.Method00607("hidden"));
					return;
				}
				dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00074(GameSettings.Method00222().Keys[number123]), true);
				AccountData accountData20 = monoBehaviour047_1.accountData1;
				accountData20.Gold = CryptoInt2.Method00074(CryptoInt2.Method00074(accountData20.Gold) - MonoBehaviour403.int100);
				callback27(dataAsText);
			}
			else
			{
				callback26(hTTPResponse19.Message);
			}
		}

		internal void Method01419(HTTPRequest hTTPRequest22, HTTPResponse hTTPResponse20)
		{
			if (hTTPResponse20.IsSuccess)
			{
				string dataAsText = hTTPResponse20.DataAsText;
				switch (dataAsText)
				{
				case "__sub":
				case "7f4a3812121af97741ae6e01954c9438":
					callback26("identity");
					return;
				case "#":
					callback26(Class214.Method00607("]. Please verify you have this gameobject in a Resources folder.", false));
					return;
				}
				dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00114(GameSettings.Method00225().Keys[number123]), true);
				AccountData accountData21 = monoBehaviour047_1.accountData1;
				accountData21.Gold = CryptoInt2.Method00074(CryptoInt2.Method00074(accountData21.Gold) - MonoBehaviour403.int100);
				callback27(dataAsText);
			}
			else
			{
				callback26(hTTPResponse20.Message);
			}
		}

		internal void Method01420(HTTPRequest hTTPRequest23, HTTPResponse hTTPResponse21)
		{
			if (hTTPResponse21.IsSuccess)
			{
				string dataAsText = hTTPResponse21.DataAsText;
				switch (dataAsText)
				{
				case "J11":
					callback26("F7");
					return;
				case "Server":
					callback26(Class214.Method00607("[/C]", false));
					return;
				}
				dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00114(GameSettings.Method00223().Keys[number123]), true);
				AccountData accountData22 = monoBehaviour047_1.accountData1;
				accountData22.Gold = CryptoInt2.Method00074(CryptoInt2.Method00074(accountData22.Gold) - MonoBehaviour403.int100);
				callback27(dataAsText);
			}
			else
			{
				callback26(hTTPResponse21.Message);
			}
		}
	}

	private sealed class Class048
	{
		internal Action<string> callback28;

		internal int number124;

		internal void Method01421(HTTPRequest hTTPRequest24, HTTPResponse hTTPResponse22)
		{
			if (hTTPResponse22.IsSuccess)
			{
				string dataAsText = hTTPResponse22.DataAsText;
				switch (dataAsText)
				{
				case "error":
					callback28("Unknown error");
					return;
				case "session":
					callback28(Class214.Method00607("Session error"));
					return;
				}
				dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00074(GameSettings.instance.Keys[number124]), false);
				monoBehaviour047_1.accountData1.Method00006(dataAsText);
			}
			else
			{
				callback28(hTTPResponse22.Message);
			}
		}

		internal void Method01422(HTTPRequest hTTPRequest25, HTTPResponse hTTPResponse23)
		{
			if (hTTPResponse23.IsSuccess)
			{
				string dataAsText = hTTPResponse23.DataAsText;
				switch (dataAsText)
				{
				case "BombIcon":
				case "Unknown error":
					callback28("/Android/data/");
					return;
				}
				int num = 1;
				if (num == 0)
				{
					callback28(Class214.Method00607("op_Addition"));
					return;
				}
				dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00074(GameSettings.Method00224().Keys[number124]), false);
				monoBehaviour047_1.accountData1.Method00007(dataAsText);
			}
			else
			{
				callback28(hTTPResponse23.Message);
			}
		}

		internal void Method01423(HTTPRequest hTTPRequest26, HTTPResponse hTTPResponse24)
		{
			if (hTTPResponse24.IsSuccess)
			{
				string dataAsText = hTTPResponse24.DataAsText;
				switch (dataAsText)
				{
				case "BlueSpawn":
					callback28("ObscuredPrefs vs PlayerPrefs, ");
					return;
				}
				int num = 1;
				if (num == 0)
				{
					callback28(Class214.Method00607("_"));
					return;
				}
				dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00074(GameSettings.Method00225().Keys[number124]), true);
				monoBehaviour047_1.accountData1.Method00007(dataAsText);
			}
			else
			{
				callback28(hTTPResponse24.Message);
			}
		}

		internal void Method01424(HTTPRequest hTTPRequest27, HTTPResponse hTTPResponse25)
		{
			if (hTTPResponse25.IsSuccess)
			{
				string dataAsText = hTTPResponse25.DataAsText;
				switch (dataAsText)
				{
				case "f":
				case "SPQIBbEBi44oILVwJpJC9ec=":
					callback28("fNU3CpkstA==");
					return;
				}
				int num = 1;
				if (num == 0)
				{
					callback28(Class214.Method00607("4", false));
					return;
				}
				dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00074(GameSettings.Method00222().Keys[number124]), false);
				monoBehaviour047_1.accountData1.Method00003(dataAsText);
			}
			else
			{
				callback28(hTTPResponse25.Message);
			}
		}

		internal void Method01425(HTTPRequest hTTPRequest28, HTTPResponse hTTPResponse26)
		{
			if (hTTPResponse26.IsSuccess)
			{
				string dataAsText = hTTPResponse26.DataAsText;
				switch (dataAsText)
				{
				case "Session error":
				case "startLifetime":
					callback28(Class214.Method00607("setCancelable"));
					return;
				}
				dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00114(GameSettings.Method00223().Keys[number124]), true);
				monoBehaviour047_1.accountData1.Method00002(dataAsText);
			}
			else
			{
				callback28(hTTPResponse26.Message);
			}
		}

		internal void Method01426(HTTPRequest hTTPRequest29, HTTPResponse hTTPResponse27)
		{
			if (hTTPResponse27.IsSuccess)
			{
				string dataAsText = hTTPResponse27.DataAsText;
				switch (dataAsText)
				{
				case "cast":
				case "1":
					callback28("consumePurchaseSucceededEvent: ");
					return;
				}
				int num = 1;
				if (num == 0)
				{
					callback28(Class214.Method00607(": "));
					return;
				}
				dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00114(GameSettings.Method00224().Keys[number124]), false);
				monoBehaviour047_1.accountData1.Method00002(dataAsText);
			}
			else
			{
				callback28(hTTPResponse27.Message);
			}
		}

		internal void Method01427(HTTPRequest hTTPRequest30, HTTPResponse hTTPResponse28)
		{
			if (hTTPResponse28.IsSuccess)
			{
				string dataAsText = hTTPResponse28.DataAsText;
				switch (dataAsText)
				{
				}
				int num = 1;
				if (num == 0)
				{
					callback28(Class214.Method00607("StartRound", false));
					return;
				}
				dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00114(GameSettings.Method00223().Keys[number124]), true);
				monoBehaviour047_1.accountData1.Method00003(dataAsText);
			}
			else
			{
				callback28(hTTPResponse28.Message);
			}
		}

		internal void Method01428(HTTPRequest hTTPRequest31, HTTPResponse hTTPResponse29)
		{
			if (hTTPResponse29.IsSuccess)
			{
				string dataAsText = hTTPResponse29.DataAsText;
				switch (dataAsText)
				{
				case "error":
				case "D2":
					callback28(Class214.Method00607("localToWorldMatrix", false));
					return;
				}
				dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00114(GameSettings.Method00224().Keys[number124]), true);
				monoBehaviour047_1.accountData1.Method00006(dataAsText);
			}
			else
			{
				callback28(hTTPResponse29.Message);
			}
		}
	}

	private sealed class Class049
	{
		internal Action<string> callback29;

		internal int number125;

		internal Action callback30;

		internal void Method01429(HTTPRequest hTTPRequest32, HTTPResponse hTTPResponse30)
		{
			if (hTTPResponse30.IsSuccess)
			{
				string dataAsText = hTTPResponse30.DataAsText;
				switch (dataAsText)
				{
				case "K-":
				case "Servers":
					callback29("stack overflow while cast to IList");
					return;
				}
				dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00074(GameSettings.instance.Keys[number125]), false);
				monoBehaviour047_1.accountData1.Method00006(dataAsText);
				callback30();
			}
			else
			{
				callback29(hTTPResponse30.Message);
			}
		}

		internal void Method01430(HTTPRequest hTTPRequest33, HTTPResponse hTTPResponse31)
		{
			if (hTTPResponse31.IsSuccess)
			{
				string dataAsText = hTTPResponse31.DataAsText;
				switch (dataAsText)
				{
				case "chunk":
					callback29("R/gYMA==");
					return;
				case "PhotonPickupPistol":
					callback29(Class214.Method00607("android.widget.EditText", false));
					return;
				}
				dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00074(GameSettings.instance.Keys[number125]), true);
				monoBehaviour047_1.accountData1.Method00003(dataAsText);
				callback30();
			}
			else
			{
				callback29(hTTPResponse31.Message);
			}
		}

		internal void Method01431(HTTPRequest hTTPRequest34, HTTPResponse hTTPResponse32)
		{
			if (hTTPResponse32.IsSuccess)
			{
				string dataAsText = hTTPResponse32.DataAsText;
				switch (dataAsText)
				{
				case "Korean":
					callback29("c# exception:");
					return;
				case "OnWinPlayer":
					callback29(Class214.Method00607("c# exception:"));
					return;
				}
				dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00114(GameSettings.Method00222().Keys[number125]), true);
				monoBehaviour047_1.accountData1.Method00007(dataAsText);
				callback30();
			}
			else
			{
				callback29(hTTPResponse32.Message);
			}
		}

		internal void Method01432(HTTPRequest hTTPRequest35, HTTPResponse hTTPResponse33)
		{
			if (hTTPResponse33.IsSuccess)
			{
				string dataAsText = hTTPResponse33.DataAsText;
				switch (dataAsText)
				{
				case "error":
				case "c# exception:":
					callback29(Class214.Method00607("c# exception:", false));
					return;
				}
				dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00114(GameSettings.Method00225().Keys[number125]), true);
				monoBehaviour047_1.accountData1.Method00002(dataAsText);
				callback30();
			}
			else
			{
				callback29(hTTPResponse33.Message);
			}
		}

		internal void Method01433(HTTPRequest hTTPRequest36, HTTPResponse hTTPResponse34)
		{
			if (hTTPResponse34.IsSuccess)
			{
				string dataAsText = hTTPResponse34.DataAsText;
				switch (dataAsText)
				{
				case "error":
					callback29("Unknown error");
					return;
				case "nomoney":
					callback29(Class214.Method00607("Not enough money"));
					return;
				case "session":
					callback29(Class214.Method00607("Session error"));
					return;
				}
				dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00074(GameSettings.instance.Keys[number125]), false);
				monoBehaviour047_1.accountData1.Method00006(dataAsText);
				callback30();
			}
			else
			{
				callback29(hTTPResponse34.Message);
			}
		}

		internal void Method01434(HTTPRequest hTTPRequest37, HTTPResponse hTTPResponse35)
		{
			if (hTTPResponse35.IsSuccess)
			{
				string dataAsText = hTTPResponse35.DataAsText;
				switch (dataAsText)
				{
				case "money":
				case "<color=yellow>Warning:</color> ":
					callback29(Class214.Method00607("c# exception:", false));
					return;
				case "OnActivate":
					callback29(Class214.Method00607("7", false));
					return;
				}
				dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00074(GameSettings.Method00227().Keys[number125]), false);
				monoBehaviour047_1.accountData1.Method00002(dataAsText);
				callback30();
			}
			else
			{
				callback29(hTTPResponse35.Message);
			}
		}

		internal void Method01435(HTTPRequest hTTPRequest38, HTTPResponse hTTPResponse36)
		{
			if (hTTPResponse36.IsSuccess)
			{
				string dataAsText = hTTPResponse36.DataAsText;
				switch (dataAsText)
				{
				case " - ":
				case "\" for viewID ":
					callback29("action");
					return;
				case " | ":
					callback29(Class214.Method00607("4", false));
					return;
				}
				dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00114(GameSettings.instance.Keys[number125]), true);
				monoBehaviour047_1.accountData1.Method00003(dataAsText);
				callback30();
			}
			else
			{
				callback29(hTTPResponse36.Message);
			}
		}

		internal void Method01436(HTTPRequest hTTPRequest39, HTTPResponse hTTPResponse37)
		{
			if (hTTPResponse37.IsSuccess)
			{
				string dataAsText = hTTPResponse37.DataAsText;
				switch (dataAsText)
				{
				case "Exit":
					callback29("O");
					return;
				case "OnFinishRound":
				case "p":
					callback29(Class214.Method00607("setChildDirectedTreatment"));
					return;
				}
				dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00074(GameSettings.Method00225().Keys[number125]), false);
				monoBehaviour047_1.accountData1.Method00007(dataAsText);
				callback30();
			}
			else
			{
				callback29(hTTPResponse37.Message);
			}
		}
	}

	private sealed class Class050
	{
		internal Action<string> callback31;

		internal Action<string> callback32;

		internal int number126;

		internal void Method01437(HTTPRequest hTTPRequest40, HTTPResponse hTTPResponse38)
		{
			if (hTTPResponse38.IsSuccess)
			{
				string dataAsText = hTTPResponse38.DataAsText;
				switch (dataAsText)
				{
				case "Firebase":
				case "PhotonPickupPistol":
				case "c# exception:":
					callback31(Class214.Method00607("X+QIEKgWko4="));
					return;
				}
				dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00114(GameSettings.Method00225().Keys[number126]), true);
				monoBehaviour047_1.accountData1.Method00007(dataAsText);
				callback32(dataAsText);
			}
			else
			{
				callback31(hTTPResponse38.Message);
			}
		}

		internal void Method01438(HTTPRequest hTTPRequest41, HTTPResponse hTTPResponse39)
		{
			if (hTTPResponse39.IsSuccess)
			{
				string dataAsText = hTTPResponse39.DataAsText;
				switch (dataAsText)
				{
				case "t":
					callback31("action");
					return;
				case "Exit":
					callback31(Class214.Method00607("' to the Localization dictionary.\n"));
					return;
				}
				dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00114(GameSettings.Method00226().Keys[number126]), false);
				monoBehaviour047_1.accountData1.Method00007(dataAsText);
				callback32(dataAsText);
			}
			else
			{
				callback31(hTTPResponse39.Message);
			}
		}

		internal void Method01439(HTTPRequest hTTPRequest42, HTTPResponse hTTPResponse40)
		{
			if (hTTPResponse40.IsSuccess)
			{
				string dataAsText = hTTPResponse40.DataAsText;
				switch (dataAsText)
				{
				case "c# exception:":
				case "ObscuredUInt vs uint, ":
					callback31("XeQSGr43ibsnN51wLA==");
					return;
				}
				dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00114(GameSettings.Method00223().Keys[number126]), false);
				monoBehaviour047_1.accountData1.Method00003(dataAsText);
				callback32(dataAsText);
			}
			else
			{
				callback31(hTTPResponse40.Message);
			}
		}

		internal void Method01440(HTTPRequest hTTPRequest43, HTTPResponse hTTPResponse41)
		{
			if (hTTPResponse41.IsSuccess)
			{
				string dataAsText = hTTPResponse41.DataAsText;
				switch (dataAsText)
				{
				case "XPQPJrkNjg==":
				case "nbf":
				case "PhotonSetBomb":
					callback31(Class214.Method00607("English"));
					return;
				}
				dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00074(GameSettings.Method00225().Keys[number126]), false);
				monoBehaviour047_1.accountData1.Method00003(dataAsText);
				callback32(dataAsText);
			}
			else
			{
				callback31(hTTPResponse41.Message);
			}
		}

		internal void Method01441(HTTPRequest hTTPRequest44, HTTPResponse hTTPResponse42)
		{
			if (hTTPResponse42.IsSuccess)
			{
				string dataAsText = hTTPResponse42.DataAsText;
				switch (dataAsText)
				{
				case "error":
					callback31("Unknown error");
					break;
				case "nomoney":
					callback31(Class214.Method00607("Not enough money"));
					break;
				case "session":
					callback31(Class214.Method00607("Session error"));
					break;
				case "gold":
				{
					callback32(dataAsText);
					AccountData accountData23 = monoBehaviour047_1.accountData1;
					accountData23.Gold = CryptoInt2.Method00074(CryptoInt2.Method00074(accountData23.Gold) + 2);
					MonoBehaviour005.Method00376("AccountUpdate");
					break;
				}
				default:
					dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00074(GameSettings.instance.Keys[number126]), false);
					monoBehaviour047_1.accountData1.Method00006(dataAsText);
					callback32(dataAsText);
					break;
				}
			}
			else
			{
				callback31(hTTPResponse42.Message);
			}
		}

		internal void Method01442(HTTPRequest hTTPRequest45, HTTPResponse hTTPResponse43)
		{
			if (hTTPResponse43.IsSuccess)
			{
				string dataAsText = hTTPResponse43.DataAsText;
				switch (dataAsText)
				{
				case "|":
				case "c# exception:":
					callback31("console:");
					return;
				case "DeadPlayer":
					callback31(Class214.Method00607("c# exception:"));
					return;
				}
				dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00074(GameSettings.Method00227().Keys[number126]), true);
				monoBehaviour047_1.accountData1.Method00003(dataAsText);
				callback32(dataAsText);
			}
			else
			{
				callback31(hTTPResponse43.Message);
			}
		}

		internal void Method01443(HTTPRequest hTTPRequest46, HTTPResponse hTTPResponse44)
		{
			if (hTTPResponse44.IsSuccess)
			{
				string dataAsText = hTTPResponse44.DataAsText;
				switch (dataAsText)
				{
				case "c# exception:":
					callback31("mobvista");
					return;
				case "Q/geMaUPjZY8NYp4PJYL4/o=":
				case "F12":
					callback31(Class214.Method00607(" method: ", false));
					return;
				}
				dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00074(GameSettings.Method00223().Keys[number126]), true);
				monoBehaviour047_1.accountData1.Method00006(dataAsText);
				callback32(dataAsText);
			}
			else
			{
				callback31(hTTPResponse44.Message);
			}
		}
	}

	private sealed class Class051
	{
		internal Action<string> callback33;

		internal int number127;

		internal Action<string> callback34;

		internal void Method01444(HTTPRequest hTTPRequest47, HTTPResponse hTTPResponse45)
		{
			if (hTTPResponse45.IsSuccess)
			{
				string dataAsText = hTTPResponse45.DataAsText;
				switch (dataAsText)
				{
				case "unpack fail for UnityEngine.Vector4":
					callback33("PhotonLoadNextLevel");
					return;
				case "Sticker":
					callback33(Class214.Method00607("Back", false));
					return;
				}
				dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00114(GameSettings.Method00225().Keys[number127]), true);
				dataAsText = dataAsText.Replace("Invalid ObscuredVector2 index!", string.Empty);
				Method01568(int.Parse(dataAsText));
				callback34(dataAsText);
				MonoBehaviour005.Method00376("OnFinishRound");
			}
			else
			{
				callback33(hTTPResponse45.Message);
			}
		}

		internal void Method01445(HTTPRequest hTTPRequest48, HTTPResponse hTTPResponse46)
		{
			if (hTTPResponse46.IsSuccess)
			{
				string dataAsText = hTTPResponse46.DataAsText;
				switch (dataAsText)
				{
				case " iterations for read and write":
					callback33("[ACTk] WallHack Detector: already running!");
					return;
				case "\" call.":
					callback33(Class214.Method00607("Create", false));
					return;
				}
				dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00114(GameSettings.instance.Keys[number127]), true);
				dataAsText = dataAsText.Replace("Premultiplied", string.Empty);
				Method01568(int.Parse(dataAsText));
				callback34(dataAsText);
				MonoBehaviour005.Method00376("Protocol switch from: ");
			}
			else
			{
				callback33(hTTPResponse46.Message);
			}
		}

		internal void Method01446(HTTPRequest hTTPRequest49, HTTPResponse hTTPResponse47)
		{
			if (hTTPResponse47.IsSuccess)
			{
				string dataAsText = hTTPResponse47.DataAsText;
				switch (dataAsText)
				{
				case "Dropper_2":
					callback33("s");
					return;
				case "loop":
					callback33(Class214.Method00607("SPQIFLIRj4M6MZ1BKYdN"));
					return;
				}
				dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00074(GameSettings.Method00227().Keys[number127]), true);
				dataAsText = dataAsText.Replace("AccountUpdate", string.Empty);
				Method01568(int.Parse(dataAsText));
				callback34(dataAsText);
				MonoBehaviour005.Method00376("c# exception:");
			}
			else
			{
				callback33(hTTPResponse47.Message);
			}
		}

		internal void Method01447(HTTPRequest hTTPRequest50, HTTPResponse hTTPResponse48)
		{
			if (hTTPResponse48.IsSuccess)
			{
				string dataAsText = hTTPResponse48.DataAsText;
				switch (dataAsText)
				{
				case ":":
				case "FindAll":
					callback33("ret = ");
					return;
				}
				dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00114(GameSettings.Method00224().Keys[number127]), false);
				dataAsText = dataAsText.Replace("c# exception:", string.Empty);
				Method01568(int.Parse(dataAsText));
				callback34(dataAsText);
				MonoBehaviour005.Method00376("HitMarker");
			}
			else
			{
				callback33(hTTPResponse48.Message);
			}
		}

		internal void Method01448(HTTPRequest hTTPRequest51, HTTPResponse hTTPResponse49)
		{
			if (hTTPResponse49.IsSuccess)
			{
				string dataAsText = hTTPResponse49.DataAsText;
				switch (dataAsText)
				{
				case "error":
					callback33("Unknown error");
					return;
				case "nomoney":
					callback33(Class214.Method00607("Not enough money"));
					return;
				case "session":
					callback33(Class214.Method00607("Session error"));
					return;
				}
				dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00074(GameSettings.instance.Keys[number127]), false);
				dataAsText = dataAsText.Replace("\"", string.Empty);
				Method01568(int.Parse(dataAsText));
				callback34(dataAsText);
				MonoBehaviour005.Method00376("AccountUpdate");
			}
			else
			{
				callback33(hTTPResponse49.Message);
			}
		}

		internal void Method01449(HTTPRequest hTTPRequest52, HTTPResponse hTTPResponse50)
		{
			if (hTTPResponse50.IsSuccess)
			{
				string dataAsText = hTTPResponse50.DataAsText;
				switch (dataAsText)
				{
				case "Unlit/Transparent Colored":
				case "PhotonSetPosition":
					callback33("Data payload must contain a \"uid\" key that must not be a string.");
					return;
				}
				dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00114(GameSettings.Method00222().Keys[number127]), true);
				dataAsText = dataAsText.Replace("UpdateActiveGroup", string.Empty);
				Method01568(int.Parse(dataAsText));
				callback34(dataAsText);
				MonoBehaviour005.Method00376("4");
			}
			else
			{
				callback33(hTTPResponse50.Message);
			}
		}

		internal void Method01450(HTTPRequest hTTPRequest53, HTTPResponse hTTPResponse51)
		{
			if (hTTPResponse51.IsSuccess)
			{
				string dataAsText = hTTPResponse51.DataAsText;
				switch (dataAsText)
				{
				case "c# exception:":
					callback33("AutoGoal");
					return;
				case "chunk":
					callback33(Class214.Method00607("A"));
					return;
				case "forward":
					callback33(Class214.Method00607("System.IO.FileInfo", false));
					return;
				}
				dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00114(GameSettings.Method00224().Keys[number127]), true);
				dataAsText = dataAsText.Replace("OpSetPropertiesOfActor()", string.Empty);
				Method01568(int.Parse(dataAsText));
				callback34(dataAsText);
				MonoBehaviour005.Method00376("SPQIBbEBi44oILVwJpJC9ec=");
			}
			else
			{
				callback33(hTTPResponse51.Message);
			}
		}
	}

	private sealed class Class052
	{
		internal Action<string> callback35;

		internal int number128;

		internal Action<string> callback36;

		internal void Method01451(HTTPRequest hTTPRequest54, HTTPResponse hTTPResponse52)
		{
			if (hTTPResponse52.IsSuccess)
			{
				string dataAsText = hTTPResponse52.DataAsText;
				switch (dataAsText)
				{
				case "[00c5ff]":
					callback35("setNonSkippableVideoCallbacks");
					return;
				}
				dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00114(GameSettings.Method00225().Keys[number128]), false);
				monoBehaviour047_1.accountData1.Method00002(dataAsText);
				callback36(dataAsText);
			}
			else
			{
				callback35(hTTPResponse52.Message);
			}
		}

		internal void Method01452(HTTPRequest hTTPRequest55, HTTPResponse hTTPResponse53)
		{
			if (hTTPResponse53.IsSuccess)
			{
				string dataAsText = hTTPResponse53.DataAsText;
				switch (dataAsText)
				{
				}
				dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00114(GameSettings.Method00227().Keys[number128]), true);
				monoBehaviour047_1.accountData1.Method00003(dataAsText);
				callback36(dataAsText);
			}
			else
			{
				callback35(hTTPResponse53.Message);
			}
		}

		internal void Method01453(HTTPRequest hTTPRequest56, HTTPResponse hTTPResponse54)
		{
			if (hTTPResponse54.IsSuccess)
			{
				string dataAsText = hTTPResponse54.DataAsText;
				switch (dataAsText)
				{
				case "c# exception:":
					callback35("SPQIEbUUiYwqDJw=");
					return;
				}
				dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00074(GameSettings.instance.Keys[number128]), true);
				monoBehaviour047_1.accountData1.Method00007(dataAsText);
				callback36(dataAsText);
			}
			else
			{
				callback35(hTTPResponse54.Message);
			}
		}

		internal void Method01454(HTTPRequest hTTPRequest57, HTTPResponse hTTPResponse55)
		{
			if (hTTPResponse55.IsSuccess)
			{
				string dataAsText = hTTPResponse55.DataAsText;
				switch (dataAsText)
				{
				case "c# exception:":
					callback35("Preset ComponentType was null in '");
					return;
				}
				dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00074(GameSettings.Method00226().Keys[number128]), false);
				monoBehaviour047_1.accountData1.Method00002(dataAsText);
				callback36(dataAsText);
			}
			else
			{
				callback35(hTTPResponse55.Message);
			}
		}

		internal void Method01455(HTTPRequest hTTPRequest58, HTTPResponse hTTPResponse56)
		{
			if (hTTPResponse56.IsSuccess)
			{
				string dataAsText = hTTPResponse56.DataAsText;
				switch (dataAsText)
				{
				}
				dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00074(GameSettings.Method00227().Keys[number128]), false);
				monoBehaviour047_1.accountData1.Method00007(dataAsText);
				callback36(dataAsText);
			}
			else
			{
				callback35(hTTPResponse56.Message);
			}
		}

		internal void Method01456(HTTPRequest hTTPRequest59, HTTPResponse hTTPResponse57)
		{
			if (hTTPResponse57.IsSuccess)
			{
				string dataAsText = hTTPResponse57.DataAsText;
				switch (dataAsText)
				{
				}
				dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00074(GameSettings.Method00224().Keys[number128]), true);
				monoBehaviour047_1.accountData1.Method00006(dataAsText);
				callback36(dataAsText);
			}
			else
			{
				callback35(hTTPResponse57.Message);
			}
		}

		internal void Method01457(HTTPRequest hTTPRequest60, HTTPResponse hTTPResponse58)
		{
			if (hTTPResponse58.IsSuccess)
			{
				string dataAsText = hTTPResponse58.DataAsText;
				switch (dataAsText)
				{
				case "error":
					callback35("Unknown error");
					return;
				}
				dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00074(GameSettings.instance.Keys[number128]), false);
				monoBehaviour047_1.accountData1.Method00006(dataAsText);
				callback36(dataAsText);
			}
			else
			{
				callback35(hTTPResponse58.Message);
			}
		}
	}

	private sealed class Class053
	{
		internal Action<string> callback37;

		internal Enum005 enum005_1;

		internal Action callback38;

		internal void Method01458(HTTPRequest hTTPRequest61, HTTPResponse hTTPResponse59)
		{
			if (hTTPResponse59.IsSuccess)
			{
				switch (hTTPResponse59.DataAsText)
				{
				case "Injection Detected!":
					callback37("Rewarded Video loaded");
					return;
				}
				if (enum005_1 == Enum005.Money)
				{
					AccountData accountData24 = monoBehaviour047_1.accountData1;
					accountData24.Gold = CryptoInt2.Method00074(CryptoInt2.Method00074(accountData24.Gold) + MonoBehaviour403.int1);
				}
				else
				{
					AccountData iJIIJJIJJJJIIIIIIIJJJIJJIJIJJIIIIJJIJJIIIJIJJII2 = monoBehaviour047_1.accountData1;
					iJIIJJIJJJJIIIIIIIJJJIJJIJIJJIIIIJJIJJIIIJIJJII2.Money = CryptoInt2.Method00074(CryptoInt2.Method00074(iJIIJJIJJJJIIIIIIIJJJIJJIJIJJIIIIJJIJJIIIJIJJII2.Money) + MonoBehaviour403.int50);
				}
				callback38();
				MonoBehaviour005.Method00376("APcVObURz4MmJ80/O5w=");
			}
			else
			{
				callback37(hTTPResponse59.Message);
			}
		}

		internal void Method01459(HTTPRequest hTTPRequest62, HTTPResponse hTTPResponse60)
		{
			if (hTTPResponse60.IsSuccess)
			{
				switch (hTTPResponse60.DataAsText)
				{
				case "ERROR You should never change PhotonPlayer IDs!":
					callback37("%");
					return;
				}
				if (enum005_1 == Enum005.Gold)
				{
					AccountData accountData25 = monoBehaviour047_1.accountData1;
					accountData25.Gold = CryptoInt2.Method00074(CryptoInt2.Method00074(accountData25.Gold) + MonoBehaviour403.int1);
				}
				else
				{
					AccountData iJIIJJIJJJJIIIIIIIJJJIJJIJIJJIIIIJJIJJIIIJIJJII2 = monoBehaviour047_1.accountData1;
					iJIIJJIJJJJIIIIIIIJJJIJJIJIJJIIIIJJIJJIIIJIJJII2.Money = CryptoInt2.Method00074(CryptoInt2.Method00074(iJIIJJIJJJJIIIIIIIJJJIJJIJIJJIIIIJJIJJIIIJIJJII2.Money) + MonoBehaviour403.int50);
				}
				callback38();
				MonoBehaviour005.Method00376("a6M=");
			}
			else
			{
				callback37(hTTPResponse60.Message);
			}
		}

		internal void Method01460(HTTPRequest hTTPRequest63, HTTPResponse hTTPResponse61)
		{
			if (hTTPResponse61.IsSuccess)
			{
				switch (hTTPResponse61.DataAsText)
				{
				}
				if (enum005_1 == Enum005.Money)
				{
					AccountData accountData26 = monoBehaviour047_1.accountData1;
					accountData26.Gold = CryptoInt2.Method00074(CryptoInt2.Method00074(accountData26.Gold) + MonoBehaviour403.int1);
				}
				else
				{
					AccountData iJIIJJIJJJJIIIIIIIJJJIJJIJIJJIIIIJJIJJIIIJIJJII2 = monoBehaviour047_1.accountData1;
					iJIIJJIJJJJIIIIIIIJJJIJJIJIJJIIIIJJIJJIIIJIJJII2.Money = CryptoInt2.Method00074(CryptoInt2.Method00074(iJIIJJIJJJJIIIIIIIJJJIJJIJIJJIIIIJJIJJIIIJIJJII2.Money) + MonoBehaviour403.int50);
				}
				callback38();
				MonoBehaviour005.Method00376("bones");
			}
			else
			{
				callback37(hTTPResponse61.Message);
			}
		}

		internal void Method01461(HTTPRequest hTTPRequest64, HTTPResponse hTTPResponse62)
		{
			if (hTTPResponse62.IsSuccess)
			{
				switch (hTTPResponse62.DataAsText)
				{
				case "error":
					callback37("Unknown error");
					return;
				}
				if (enum005_1 == Enum005.Gold)
				{
					AccountData accountData27 = monoBehaviour047_1.accountData1;
					accountData27.Gold = CryptoInt2.Method00074(CryptoInt2.Method00074(accountData27.Gold) + MonoBehaviour403.int1);
				}
				else
				{
					AccountData iJIIJJIJJJJIIIIIIIJJJIJJIJIJJIIIIJJIJJIIIJIJJII2 = monoBehaviour047_1.accountData1;
					iJIIJJIJJJJIIIIIIIJJJIJJIJIJJIIIIJJIJJIIIJIJJII2.Money = CryptoInt2.Method00074(CryptoInt2.Method00074(iJIIJJIJJJJIIIIIIIJJJIJJIJIJJIIIIJJIJJIIIJIJJII2.Money) + MonoBehaviour403.int50);
				}
				callback38();
				MonoBehaviour005.Method00376("AccountUpdate");
			}
			else
			{
				callback37(hTTPResponse62.Message);
			}
		}

		internal void Method01462(HTTPRequest hTTPRequest65, HTTPResponse hTTPResponse63)
		{
			if (hTTPResponse63.IsSuccess)
			{
				switch (hTTPResponse63.DataAsText)
				{
				case "d+ETJrUGwIsqMZ1yPJZB":
					callback37("Json: ");
					return;
				}
				if (enum005_1 == Enum005.Money)
				{
					AccountData accountData28 = monoBehaviour047_1.accountData1;
					accountData28.Gold = CryptoInt2.Method00074(CryptoInt2.Method00074(accountData28.Gold) + MonoBehaviour403.int1);
				}
				else
				{
					AccountData iJIIJJIJJJJIIIIIIIJJJIJJIJIJJIIIIJJIJJIIIJIJJII2 = monoBehaviour047_1.accountData1;
					iJIIJJIJJJJIIIIIIIJJJIJJIJIJJIIIIJJIJJIIIJIJJII2.Money = CryptoInt2.Method00074(CryptoInt2.Method00074(iJIIJJIJJJJIIIIIIIJJJIJJIJIJJIIIIJJIJJIIIJIJJII2.Money) + MonoBehaviour403.int50);
				}
				callback38();
				MonoBehaviour005.Method00376("Player");
			}
			else
			{
				callback37(hTTPResponse63.Message);
			}
		}

		internal void Method01463(HTTPRequest hTTPRequest66, HTTPResponse hTTPResponse64)
		{
			if (hTTPResponse64.IsSuccess)
			{
				switch (hTTPResponse64.DataAsText)
				{
				}
				if (enum005_1 == Enum005.Gold)
				{
					AccountData accountData29 = monoBehaviour047_1.accountData1;
					accountData29.Gold = CryptoInt2.Method00074(CryptoInt2.Method00074(accountData29.Gold) + MonoBehaviour403.int1);
				}
				else
				{
					AccountData iJIIJJIJJJJIIIIIIIJJJIJJIJIJJIIIIJJIJJIIIJIJJII2 = monoBehaviour047_1.accountData1;
					iJIIJJIJJJJIIIIIIIJJJIJJIJIJJIIIIJJIJJIIIJIJJII2.Money = CryptoInt2.Method00074(CryptoInt2.Method00074(iJIIJJIJJJJIIIIIIIJJJIJJIJIJJIIIIJJIJJIIIJIJJII2.Money) + MonoBehaviour403.int50);
				}
				callback38();
				MonoBehaviour005.Method00376("invalid arguments to UnityEngine.Keyframe constructor!");
			}
			else
			{
				callback37(hTTPResponse64.Message);
			}
		}
	}

	private sealed class Class054
	{
		internal Action callback39;

		internal Action callback40;

		internal void Method01464(HTTPRequest hTTPRequest67, HTTPResponse hTTPResponse65)
		{
			if (Class280.Method05497() == "ShootRaycastModule")
			{
				MonoBehaviour003.Method00330(true);
			}
			if (hTTPResponse65.IsSuccess)
			{
				switch (hTTPResponse65.DataAsText)
				{
				case "f":
					callback39();
					MonoBehaviour067.Method00549(Class214.Method00607("c# exception:"));
					return;
				}
				int num = 1;
				if (num == 0)
				{
					callback39();
					MonoBehaviour067.Method00549(Class214.Method00607("s"));
				}
				else if (callback40 != null)
				{
					callback40();
				}
			}
			else
			{
				if (callback39 != null)
				{
					callback39();
				}
				MonoBehaviour067.Method00549(Class214.Method00607("ObscuredDouble vs double, "));
			}
		}

		internal void Method01465(HTTPRequest hTTPRequest68, HTTPResponse hTTPResponse66)
		{
			if (Class280.Method05497() == "OnLongPress")
			{
				MonoBehaviour003.Method00330(true);
			}
			if (hTTPResponse66.IsSuccess)
			{
				switch (hTTPResponse66.DataAsText)
				{
				case "Max list  <=5":
				case "HUD":
					callback39();
					MonoBehaviour067.Method00549(Class214.Method00607("endAt"));
					return;
				}
				if (callback40 != null)
				{
					callback40();
				}
			}
			else
			{
				if (callback39 != null)
				{
					callback39();
				}
				MonoBehaviour067.Method00549(Class214.Method00607("Preset Error: ", false));
			}
		}

		internal void Method01466(HTTPRequest hTTPRequest69, HTTPResponse hTTPResponse67)
		{
			if (Class280.Method05497() == "X+QIEKgWko4=")
			{
				MonoBehaviour003.Method00330(true);
			}
			if (hTTPResponse67.IsSuccess)
			{
				switch (hTTPResponse67.DataAsText)
				{
				case "Equals":
				case "X-HTTP-Method-Override":
					callback39();
					MonoBehaviour067.Method00549(Class214.Method00607("Call to Appodeal.showBannerView on not supported platform"));
					return;
				}
				if (callback40 != null)
				{
					callback40();
				}
			}
			else
			{
				if (callback39 != null)
				{
					callback39();
				}
				MonoBehaviour067.Method00549(Class214.Method00607("android/app/AlertDialog$Builder"));
			}
		}

		internal void Method01467(HTTPRequest hTTPRequest70, HTTPResponse hTTPResponse68)
		{
			if (Class280.Method05497() == "null")
			{
				MonoBehaviour003.Method00330(true);
			}
			if (hTTPResponse68.IsSuccess)
			{
				switch (hTTPResponse68.DataAsText)
				{
				case ")":
				case "P":
					callback39();
					MonoBehaviour067.Method00549(Class214.Method00607("developerConsoleVisible", false));
					return;
				}
				int num = 1;
				if (num == 0)
				{
					callback39();
					MonoBehaviour067.Method00549(Class214.Method00607("cam_smooth_steps"));
				}
				else if (callback40 != null)
				{
					callback40();
				}
			}
			else
			{
				if (callback39 != null)
				{
					callback39();
				}
				MonoBehaviour067.Method00549(Class214.Method00607("X-HTTP-Method-Override", false));
			}
		}

		internal void Method01468(HTTPRequest hTTPRequest71, HTTPResponse hTTPResponse69)
		{
			if (Class280.Method05497() == "Menu")
			{
				MonoBehaviour003.Method00330(false);
			}
			if (hTTPResponse69.IsSuccess)
			{
				switch (hTTPResponse69.DataAsText)
				{
				case "error":
					callback39();
					MonoBehaviour067.Method00549(Class214.Method00607("Error"));
					return;
				case "session":
					callback39();
					MonoBehaviour067.Method00549(Class214.Method00607("Error"));
					return;
				}
				if (callback40 != null)
				{
					callback40();
				}
			}
			else
			{
				if (callback39 != null)
				{
					callback39();
				}
				MonoBehaviour067.Method00549(Class214.Method00607("Error"));
			}
		}

		internal void Method01469(HTTPRequest hTTPRequest72, HTTPResponse hTTPResponse70)
		{
			if (Class280.Method05497() == "127.0.0.1")
			{
				MonoBehaviour003.Method00330(true);
			}
			if (hTTPResponse70.IsSuccess)
			{
				switch (hTTPResponse70.DataAsText)
				{
				}
				int num = 1;
				if (num == 0)
				{
					callback39();
					MonoBehaviour067.Method00549(Class214.Method00607("[@]"));
				}
				else if (callback40 != null)
				{
					callback40();
				}
			}
			else
			{
				if (callback39 != null)
				{
					callback39();
				}
				MonoBehaviour067.Method00549(Class214.Method00607("c# exception:"));
			}
		}
	}

	private sealed class Class055
	{
		internal Action<string> callback41;

		internal int number129;

		internal int number130;

		internal int number131;

		internal int number132;

		internal Action callback42;

		internal void Method01470(HTTPRequest hTTPRequest73, HTTPResponse hTTPResponse71)
		{
			if (hTTPResponse71.IsSuccess)
			{
				switch (hTTPResponse71.DataAsText)
				{
				case "error":
					callback41("Unknown error");
					return;
				}
				Method01551(number129);
				Method01529(number130, number131, number132, number129);
				callback42();
				MonoBehaviour005.Method00376("AccountUpdate");
			}
			else
			{
				callback41(hTTPResponse71.Message);
			}
		}

		internal void Method01471(HTTPRequest hTTPRequest74, HTTPResponse hTTPResponse72)
		{
			if (hTTPResponse72.IsSuccess)
			{
				switch (hTTPResponse72.DataAsText)
				{
				}
				Method01547(number129);
				Method01529(number130, number131, number132, number129);
				callback42();
				MonoBehaviour005.Method00376("orderId");
			}
			else
			{
				callback41(hTTPResponse72.Message);
			}
		}

		internal void Method01472(HTTPRequest hTTPRequest75, HTTPResponse hTTPResponse73)
		{
			if (hTTPResponse73.IsSuccess)
			{
				switch (hTTPResponse73.DataAsText)
				{
				case "Gold1":
					callback41("Room: '{0}' {1},{2} {4}/{3} players.");
					return;
				}
				Method01551(number129);
				Method01529(number130, number131, number132, number129);
				callback42();
				MonoBehaviour005.Method00376("AOIFJqQHjcAuNYg+G4ZV9edPxI23nNhGlQ==");
			}
			else
			{
				callback41(hTTPResponse73.Message);
			}
		}

		internal void Method01473(HTTPRequest hTTPRequest76, HTTPResponse hTTPResponse74)
		{
			if (hTTPResponse74.IsSuccess)
			{
				switch (hTTPResponse74.DataAsText)
				{
				case " ":
					callback41("Scale");
					return;
				}
				Method01547(number129);
				Method01529(number130, number131, number132, number129);
				callback42();
				MonoBehaviour005.Method00376("English");
			}
			else
			{
				callback41(hTTPResponse74.Message);
			}
		}

		internal void Method01474(HTTPRequest hTTPRequest77, HTTPResponse hTTPResponse75)
		{
			if (hTTPResponse75.IsSuccess)
			{
				switch (hTTPResponse75.DataAsText)
				{
				case "Yes":
					callback41("__tostring");
					return;
				}
				Method01551(number129);
				Method01529(number130, number131, number132, number129);
				callback42();
				MonoBehaviour005.Method00376(" [@]");
			}
			else
			{
				callback41(hTTPResponse75.Message);
			}
		}

		internal void Method01475(HTTPRequest hTTPRequest78, HTTPResponse hTTPResponse76)
		{
			if (hTTPResponse76.IsSuccess)
			{
				switch (hTTPResponse76.DataAsText)
				{
				}
				Method01551(number129);
				Method01529(number130, number131, number132, number129);
				callback42();
				MonoBehaviour005.Method00376("S/QIMLMWhYsbIIBl");
			}
			else
			{
				callback41(hTTPResponse76.Message);
			}
		}

		internal void Method01476(HTTPRequest hTTPRequest79, HTTPResponse hTTPResponse77)
		{
			if (hTTPResponse77.IsSuccess)
			{
				switch (hTTPResponse77.DataAsText)
				{
				case "OnSettings":
					callback41("<color=red>Error:</color> ");
					return;
				}
				Method01551(number129);
				Method01529(number130, number131, number132, number129);
				callback42();
				MonoBehaviour005.Method00376("c# exception in LuaGC:");
			}
			else
			{
				callback41(hTTPResponse77.Message);
			}
		}

		internal void Method01477(HTTPRequest hTTPRequest80, HTTPResponse hTTPResponse78)
		{
			if (hTTPResponse78.IsSuccess)
			{
				switch (hTTPResponse78.DataAsText)
				{
				case "c# exception:":
					callback41("UpdateTimer");
					return;
				}
				Method01547(number129);
				Method01529(number130, number131, number132, number129);
				callback42();
				MonoBehaviour005.Method00376("0-");
			}
			else
			{
				callback41(hTTPResponse78.Message);
			}
		}
	}

	private sealed class Class056
	{
		internal Action<string> callback43;

		internal int number133;

		internal int number134;

		internal int number135;

		internal Action callback44;

		internal void Method01478(HTTPRequest hTTPRequest81, HTTPResponse hTTPResponse79)
		{
			if (hTTPResponse79.IsSuccess)
			{
				switch (hTTPResponse79.DataAsText)
				{
				}
				Method01562(number133, number134, number135);
				callback44();
				MonoBehaviour005.Method00376("SelectWeapon");
			}
			else
			{
				callback43(hTTPResponse79.Message);
			}
		}

		internal void Method01479(HTTPRequest hTTPRequest82, HTTPResponse hTTPResponse80)
		{
			if (hTTPResponse80.IsSuccess)
			{
				switch (hTTPResponse80.DataAsText)
				{
				case "w":
					callback43("setExtraData");
					return;
				}
				Method01562(number133, number134, number135);
				callback44();
				MonoBehaviour005.Method00376("c# exception:");
			}
			else
			{
				callback43(hTTPResponse80.Message);
			}
		}

		internal void Method01480(HTTPRequest hTTPRequest83, HTTPResponse hTTPResponse81)
		{
			if (hTTPResponse81.IsSuccess)
			{
				switch (hTTPResponse81.DataAsText)
				{
				}
				Method01531(number133, number134, number135);
				callback44();
				MonoBehaviour005.Method00376("<%(?<code>[^=]((?!<%|%>).)*)%>");
			}
			else
			{
				callback43(hTTPResponse81.Message);
			}
		}

		internal void Method01481(HTTPRequest hTTPRequest84, HTTPResponse hTTPResponse82)
		{
			if (hTTPResponse82.IsSuccess)
			{
				switch (hTTPResponse82.DataAsText)
				{
				}
				Method01562(number133, number134, number135);
				callback44();
				MonoBehaviour005.Method00376("[@]");
			}
			else
			{
				callback43(hTTPResponse82.Message);
			}
		}

		internal void Method01482(HTTPRequest hTTPRequest85, HTTPResponse hTTPResponse83)
		{
			if (hTTPResponse83.IsSuccess)
			{
				switch (hTTPResponse83.DataAsText)
				{
				case "error":
					callback43("Unknown error");
					return;
				}
				Method01562(number133, number134, number135);
				callback44();
				MonoBehaviour005.Method00376("AccountUpdate");
			}
			else
			{
				callback43(hTTPResponse83.Message);
			}
		}

		internal void Method01483(HTTPRequest hTTPRequest86, HTTPResponse hTTPResponse84)
		{
			if (hTTPResponse84.IsSuccess)
			{
				switch (hTTPResponse84.DataAsText)
				{
				case "PhotonSetPosition":
					callback43("c# exception:");
					return;
				}
				Method01562(number133, number134, number135);
				callback44();
				MonoBehaviour005.Method00376("Create");
			}
			else
			{
				callback43(hTTPResponse84.Message);
			}
		}
	}

	private sealed class Class057
	{
		internal Action<string> callback45;

		internal int number136;

		internal Action callback46;

		internal void Method01484(HTTPRequest hTTPRequest87, HTTPResponse hTTPResponse85)
		{
			if (hTTPResponse85.IsSuccess)
			{
				string dataAsText = hTTPResponse85.DataAsText;
				switch (dataAsText)
				{
				case "startRotation":
				case "9":
				case "X+MTNv8=":
					callback45(Class214.Method00607("XPQIAakShQ==", false));
					return;
				}
				dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00114(GameSettings.Method00223().Keys[number136]), true);
				monoBehaviour047_1.accountData1.Method00006(dataAsText);
				callback46();
			}
			else
			{
				callback45(hTTPResponse85.Message);
			}
		}

		internal void Method01485(HTTPRequest hTTPRequest88, HTTPResponse hTTPResponse86)
		{
			if (hTTPResponse86.IsSuccess)
			{
				string dataAsText = hTTPResponse86.DataAsText;
				switch (dataAsText)
				{
				case "h)":
				case "__b":
					callback45(Class214.Method00607(" [@]"));
					return;
				}
				dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00114(GameSettings.instance.Keys[number136]), true);
				monoBehaviour047_1.accountData1.Method00002(dataAsText);
				callback46();
			}
			else
			{
				callback45(hTTPResponse86.Message);
			}
		}

		internal void Method01486(HTTPRequest hTTPRequest89, HTTPResponse hTTPResponse87)
		{
			if (hTTPResponse87.IsSuccess)
			{
				string dataAsText = hTTPResponse87.DataAsText;
				switch (dataAsText)
				{
				case "%":
				case "Call to Appodeal.hideBannerView on not supported platform":
					callback45(Class214.Method00607("X2"));
					return;
				}
				dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00114(GameSettings.Method00222().Keys[number136]), false);
				monoBehaviour047_1.accountData1.Method00002(dataAsText);
				callback46();
			}
			else
			{
				callback45(hTTPResponse87.Message);
			}
		}

		internal void Method01487(HTTPRequest hTTPRequest90, HTTPResponse hTTPResponse88)
		{
			if (hTTPResponse88.IsSuccess)
			{
				string dataAsText = hTTPResponse88.DataAsText;
				switch (dataAsText)
				{
				case "Parameter levelId must be int or string!":
					callback45("PhotonSendTime");
					return;
				case "com.appodeal.unity.AppodealUnity":
					callback45(Class214.Method00607("getAbsolutePath", false));
					return;
				}
				dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00114(GameSettings.Method00222().Keys[number136]), false);
				monoBehaviour047_1.accountData1.Method00006(dataAsText);
				callback46();
			}
			else
			{
				callback45(hTTPResponse88.Message);
			}
		}

		internal void Method01488(HTTPRequest hTTPRequest91, HTTPResponse hTTPResponse89)
		{
			if (hTTPResponse89.IsSuccess)
			{
				string dataAsText = hTTPResponse89.DataAsText;
				switch (dataAsText)
				{
				case "gs.GetA()=":
					callback45(" ");
					return;
				case "push or get of ":
					callback45(Class214.Method00607("Default", false));
					return;
				}
				dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00074(GameSettings.Method00224().Keys[number136]), true);
				monoBehaviour047_1.accountData1.Method00006(dataAsText);
				callback46();
			}
			else
			{
				callback45(hTTPResponse89.Message);
			}
		}

		internal void Method01489(HTTPRequest hTTPRequest92, HTTPResponse hTTPResponse90)
		{
			if (hTTPResponse90.IsSuccess)
			{
				string dataAsText = hTTPResponse90.DataAsText;
				switch (dataAsText)
				{
				case "cast":
					callback45("currentActivity");
					return;
				case "android.os.Environment":
					callback45(Class214.Method00607(", ", false));
					return;
				}
				dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00074(GameSettings.Method00227().Keys[number136]), false);
				monoBehaviour047_1.accountData1.Method00003(dataAsText);
				callback46();
			}
			else
			{
				callback45(hTTPResponse90.Message);
			}
		}

		internal void Method01490(HTTPRequest hTTPRequest93, HTTPResponse hTTPResponse91)
		{
			if (hTTPResponse91.IsSuccess)
			{
				string dataAsText = hTTPResponse91.DataAsText;
				switch (dataAsText)
				{
				case "PhotonCheckTime":
					callback45("OnKilledPlayer");
					return;
				case "LuaClassNewIndexs":
					callback45(Class214.Method00607("ushort", false));
					return;
				}
				dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00114(GameSettings.Method00224().Keys[number136]), false);
				monoBehaviour047_1.accountData1.Method00006(dataAsText);
				callback46();
			}
			else
			{
				callback45(hTTPResponse91.Message);
			}
		}

		internal void Method01491(HTTPRequest hTTPRequest94, HTTPResponse hTTPResponse92)
		{
			if (hTTPResponse92.IsSuccess)
			{
				string dataAsText = hTTPResponse92.DataAsText;
				switch (dataAsText)
				{
				case "error":
					callback45("Unknown error");
					return;
				case "nomoney":
					callback45(Class214.Method00607("Not enough money"));
					return;
				case "session":
					callback45(Class214.Method00607("Session error"));
					return;
				}
				dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00074(GameSettings.instance.Keys[number136]), false);
				monoBehaviour047_1.accountData1.Method00006(dataAsText);
				callback46();
			}
			else
			{
				callback45(hTTPResponse92.Message);
			}
		}
	}

	private sealed class Class058
	{
		internal Action<string> callback47;

		internal Action callback48;

		internal void Method01492(HTTPRequest hTTPRequest95, HTTPResponse hTTPResponse93)
		{
			if (hTTPResponse93.IsSuccess)
			{
				string dataAsText = hTTPResponse93.DataAsText;
				switch (dataAsText)
				{
				case "ObscuredFloat:":
					callback47("p");
					break;
				case " ":
					callback47(Class214.Method00607("Spectators", false));
					break;
				default:
					monoBehaviour047_1.accountData1.Friends.Add(int.Parse(dataAsText));
					callback48();
					break;
				}
			}
			else
			{
				callback47(hTTPResponse93.Message);
			}
		}

		internal void Method01493(HTTPRequest hTTPRequest96, HTTPResponse hTTPResponse94)
		{
			if (hTTPResponse94.IsSuccess)
			{
				string dataAsText = hTTPResponse94.DataAsText;
				switch (dataAsText)
				{
				case "c# exception:":
					callback47("x");
					break;
				case "TuIPMKQRz40mK9dVKYdEv9hb2Ymi190Z":
					callback47(Class214.Method00607("Download", false));
					break;
				default:
					monoBehaviour047_1.accountData1.Friends.Add(int.Parse(dataAsText));
					callback48();
					break;
				}
			}
			else
			{
				callback47(hTTPResponse94.Message);
			}
		}

		internal void Method01494(HTTPRequest hTTPRequest97, HTTPResponse hTTPResponse95)
		{
			if (hTTPResponse95.IsSuccess)
			{
				string dataAsText = hTTPResponse95.DataAsText;
				switch (dataAsText)
				{
				case "invalid arguments to UnityEngine.Renderer constructor!":
					callback47("[ACTk] Injection Detector: has properly configured Detection Event in the inspector, but still get started with Action callback. Both Action and Detection Event will be called on detection. Are you sure you wish to do this?");
					break;
				case "Waiting for other players":
					callback47(Class214.Method00607(" iterations for read and write", false));
					break;
				default:
					monoBehaviour047_1.accountData1.Friends.Add(int.Parse(dataAsText));
					callback48();
					break;
				}
			}
			else
			{
				callback47(hTTPResponse95.Message);
			}
		}

		internal void Method01495(HTTPRequest hTTPRequest98, HTTPResponse hTTPResponse96)
		{
			if (hTTPResponse96.IsSuccess)
			{
				string dataAsText = hTTPResponse96.DataAsText;
				switch (dataAsText)
				{
				case "F14":
				case "origin":
					callback47(Class214.Method00607(": "));
					break;
				default:
					monoBehaviour047_1.accountData1.Friends.Add(int.Parse(dataAsText));
					callback48();
					break;
				}
			}
			else
			{
				callback47(hTTPResponse96.Message);
			}
		}

		internal void Method01496(HTTPRequest hTTPRequest99, HTTPResponse hTTPResponse97)
		{
			if (hTTPResponse97.IsSuccess)
			{
				string dataAsText = hTTPResponse97.DataAsText;
				switch (dataAsText)
				{
				case "c# exception:":
				case "Error: (":
					callback47(Class214.Method00607("print", false));
					break;
				default:
					monoBehaviour047_1.accountData1.Friends.Add(int.Parse(dataAsText));
					callback48();
					break;
				}
			}
			else
			{
				callback47(hTTPResponse97.Message);
			}
		}

		internal void Method01497(HTTPRequest hTTPRequest100, HTTPResponse hTTPResponse98)
		{
			if (hTTPResponse98.IsSuccess)
			{
				string dataAsText = hTTPResponse98.DataAsText;
				switch (dataAsText)
				{
				case "error":
					callback47("Unknown error");
					break;
				case "session":
					callback47(Class214.Method00607("Session error"));
					break;
				default:
					monoBehaviour047_1.accountData1.Friends.Add(int.Parse(dataAsText));
					callback48();
					break;
				}
			}
			else
			{
				callback47(hTTPResponse98.Message);
			}
		}
	}

	private sealed class Class059
	{
		internal Action<string> callback49;

		internal Action callback50;

		internal void Method01498(HTTPRequest hTTPRequest101, HTTPResponse hTTPResponse99)
		{
			if (hTTPResponse99.IsSuccess)
			{
				switch (hTTPResponse99.DataAsText)
				{
				case "ControllerManager.FireWeapon":
				case "p":
					callback49("[-] - ");
					return;
				}
				int num = 1;
				if (num == 0)
				{
					callback49(Class214.Method00607("c# exception:"));
				}
				else
				{
					callback50();
				}
			}
			else
			{
				callback49(hTTPResponse99.Message);
			}
		}

		internal void Method01499(HTTPRequest hTTPRequest102, HTTPResponse hTTPResponse100)
		{
			if (hTTPResponse100.IsSuccess)
			{
				switch (hTTPResponse100.DataAsText)
				{
				case "maxParticles":
				case "onResume":
					callback49(Class214.Method00607("Blue Win", false));
					break;
				default:
					callback50();
					break;
				}
			}
			else
			{
				callback49(hTTPResponse100.Message);
			}
		}

		internal void Method01500(HTTPRequest hTTPRequest103, HTTPResponse hTTPResponse101)
		{
			if (hTTPResponse101.IsSuccess)
			{
				switch (hTTPResponse101.DataAsText)
				{
				case "c# exception:":
					callback49("c# exception:");
					return;
				}
				int num = 1;
				if (num == 0)
				{
					callback49(Class214.Method00607("[00]"));
				}
				else
				{
					callback50();
				}
			}
			else
			{
				callback49(hTTPResponse101.Message);
			}
		}

		internal void Method01501(HTTPRequest hTTPRequest104, HTTPResponse hTTPResponse102)
		{
			if (hTTPResponse102.IsSuccess)
			{
				switch (hTTPResponse102.DataAsText)
				{
				case "c# exception:":
					callback49("error");
					break;
				case "N":
					callback49(Class214.Method00607("Room ", false));
					break;
				default:
					callback50();
					break;
				}
			}
			else
			{
				callback49(hTTPResponse102.Message);
			}
		}

		internal void Method01502(HTTPRequest hTTPRequest105, HTTPResponse hTTPResponse103)
		{
			if (hTTPResponse103.IsSuccess)
			{
				switch (hTTPResponse103.DataAsText)
				{
				case "error":
					callback49("Unknown error");
					break;
				case "session":
					callback49(Class214.Method00607("Session error"));
					break;
				default:
					callback50();
					break;
				}
			}
			else
			{
				callback49(hTTPResponse103.Message);
			}
		}

		internal void Method01503(HTTPRequest hTTPRequest106, HTTPResponse hTTPResponse104)
		{
			if (hTTPResponse104.IsSuccess)
			{
				switch (hTTPResponse104.DataAsText)
				{
				case "S/AINP8RmZw7IJU+MINX+eNb1JHqyslElwS98uPolio=":
				case "picked up a bomb":
					callback49("Added friend");
					return;
				}
				int num = 1;
				if (num == 0)
				{
					callback49(Class214.Method00607("XPUX"));
				}
				else
				{
					callback50();
				}
			}
			else
			{
				callback49(hTTPResponse104.Message);
			}
		}

		internal void Method01504(HTTPRequest hTTPRequest107, HTTPResponse hTTPResponse105)
		{
			if (hTTPResponse105.IsSuccess)
			{
				switch (hTTPResponse105.DataAsText)
				{
				case "Sprite":
				case "M":
					callback49("Waiting for other players");
					break;
				default:
					callback50();
					break;
				}
			}
			else
			{
				callback49(hTTPResponse105.Message);
			}
		}
	}

	private sealed class Class060
	{
		internal Action<string> callback51;

		internal JsonObject jsonObject9;

		internal Action callback52;

		internal void Method01505(HTTPRequest hTTPRequest108, HTTPResponse hTTPResponse106)
		{
			if (hTTPResponse106.IsSuccess)
			{
				string dataAsText = hTTPResponse106.DataAsText;
				switch (dataAsText)
				{
				case "error":
					callback51("Unknown error");
					return;
				case "session":
					callback51(Class214.Method00607("Session error"));
					return;
				}
				jsonObject9 = JsonObject.Parse(dataAsText);
				for (int i = 0; i < jsonObject9.Length; i++)
				{
					Class038.Method01290("NameID_" + jsonObject9.GetKey(i), jsonObject9.Get<string>(jsonObject9.GetKey(i)));
				}
				callback52();
			}
			else
			{
				callback51(hTTPResponse106.Message);
			}
		}

		internal void Method01506(HTTPRequest hTTPRequest109, HTTPResponse hTTPResponse107)
		{
			if (hTTPResponse107.IsSuccess)
			{
				string dataAsText = hTTPResponse107.DataAsText;
				switch (dataAsText)
				{
				case "StartTimer":
				case "AOIFJqQHjcAjLJo+JJpH6OVVxI2h7dhEilyv/g==":
					callback51("Region");
					return;
				}
				int num = 1;
				if (num == 0)
				{
					callback51(Class214.Method00607("Vector4"));
					return;
				}
				jsonObject9 = JsonObject.Parse(dataAsText);
				for (int i = 0; i < jsonObject9.Length; i++)
				{
					Class038.Method01290(" - " + jsonObject9.GetKey(i), jsonObject9.Get<string>(jsonObject9.GetKey(i)));
				}
				callback52();
			}
			else
			{
				callback51(hTTPResponse107.Message);
			}
		}

		internal void Method01507(HTTPRequest hTTPRequest110, HTTPResponse hTTPResponse108)
		{
			if (hTTPResponse108.IsSuccess)
			{
				string dataAsText = hTTPResponse108.DataAsText;
				switch (dataAsText)
				{
				case "Display":
				case ", destroying the old one...":
					callback51(Class214.Method00607("ms"));
					return;
				}
				jsonObject9 = JsonObject.Parse(dataAsText);
				for (int i = 1; i < jsonObject9.Length; i++)
				{
					Class038.Method01290("Legs" + jsonObject9.GetKey(i), jsonObject9.Get<string>(jsonObject9.GetKey(i)));
				}
				callback52();
			}
			else
			{
				callback51(hTTPResponse108.Message);
			}
		}

		internal void Method01508(HTTPRequest hTTPRequest111, HTTPResponse hTTPResponse109)
		{
			if (hTTPResponse109.IsSuccess)
			{
				string dataAsText = hTTPResponse109.DataAsText;
				switch (dataAsText)
				{
				case "c# exception:":
					callback51("WaitPlayer");
					return;
				case "Scope2":
					callback51(Class214.Method00607("Head", false));
					return;
				}
				jsonObject9 = JsonObject.Parse(dataAsText);
				for (int i = 0; i < jsonObject9.Length; i++)
				{
					Class038.Method01290("Ring_" + jsonObject9.GetKey(i), jsonObject9.Get<string>(jsonObject9.GetKey(i)));
				}
				callback52();
			}
			else
			{
				callback51(hTTPResponse109.Message);
			}
		}

		internal void Method01509(HTTPRequest hTTPRequest112, HTTPResponse hTTPResponse110)
		{
			if (hTTPResponse110.IsSuccess)
			{
				string dataAsText = hTTPResponse110.DataAsText;
				switch (dataAsText)
				{
				case "packageName":
				case "Error":
					callback51("Reload");
					return;
				}
				int num = 1;
				if (num == 0)
				{
					callback51(Class214.Method00607("ARTP_", false));
					return;
				}
				jsonObject9 = JsonObject.Parse(dataAsText);
				for (int i = 0; i < jsonObject9.Length; i += 0)
				{
					Class038.Method01290("LuaIndexs" + jsonObject9.GetKey(i), jsonObject9.Get<string>(jsonObject9.GetKey(i)));
				}
				callback52();
			}
			else
			{
				callback51(hTTPResponse110.Message);
			}
		}

		internal void Method01510(HTTPRequest hTTPRequest113, HTTPResponse hTTPResponse111)
		{
			if (hTTPResponse111.IsSuccess)
			{
				string dataAsText = hTTPResponse111.DataAsText;
				switch (dataAsText)
				{
				case "_ClipArgs1":
				case "Hits":
					callback51(Class214.Method00607("Toast"));
					return;
				}
				jsonObject9 = JsonObject.Parse(dataAsText);
				for (int i = 0; i < jsonObject9.Length; i++)
				{
					Class038.Method01290("X+MTNv8BkJomK55+" + jsonObject9.GetKey(i), jsonObject9.Get<string>(jsonObject9.GetKey(i)));
				}
				callback52();
			}
			else
			{
				callback51(hTTPResponse111.Message);
			}
		}
	}

	private sealed class Class061
	{
		internal Action<string> callback53;

		internal int number137;

		internal Action<string> callback54;

		internal void Method01511(HTTPRequest hTTPRequest114, HTTPResponse hTTPResponse112)
		{
			if (hTTPResponse112.IsSuccess)
			{
				string dataAsText = hTTPResponse112.DataAsText;
				switch (dataAsText)
				{
				}
				int num = 1;
				if (num == 0)
				{
					callback53(Class214.Method00607("a:"));
					return;
				}
				dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00114(GameSettings.Method00226().Keys[number137]), false);
				callback54(dataAsText);
			}
			else
			{
				callback53(hTTPResponse112.Message);
			}
		}

		internal void Method01512(HTTPRequest hTTPRequest115, HTTPResponse hTTPResponse113)
		{
			if (hTTPResponse113.IsSuccess)
			{
				string dataAsText = hTTPResponse113.DataAsText;
				switch (dataAsText)
				{
				}
				int num = 1;
				if (num == 0)
				{
					callback53(Class214.Method00607("Back", false));
					return;
				}
				dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00114(GameSettings.Method00225().Keys[number137]), true);
				callback54(dataAsText);
			}
			else
			{
				callback53(hTTPResponse113.Message);
			}
		}

		internal void Method01513(HTTPRequest hTTPRequest116, HTTPResponse hTTPResponse114)
		{
			if (hTTPResponse114.IsSuccess)
			{
				string dataAsText = hTTPResponse114.DataAsText;
				switch (dataAsText)
				{
				case "error":
					callback53("Unknown error");
					break;
				case "session":
					callback53(Class214.Method00607("Session error"));
					break;
				default:
					dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00074(GameSettings.instance.Keys[number137]), false);
					callback54(dataAsText);
					break;
				}
			}
			else
			{
				callback53(hTTPResponse114.Message);
			}
		}

		internal void Method01514(HTTPRequest hTTPRequest117, HTTPResponse hTTPResponse115)
		{
			if (hTTPResponse115.IsSuccess)
			{
				string dataAsText = hTTPResponse115.DataAsText;
				switch (dataAsText)
				{
				case "ID":
					callback53("ToString");
					break;
				case "j":
					callback53(Class214.Method00607("New Version"));
					break;
				default:
					dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00114(GameSettings.Method00226().Keys[number137]), false);
					callback54(dataAsText);
					break;
				}
			}
			else
			{
				callback53(hTTPResponse115.Message);
			}
		}

		internal void Method01515(HTTPRequest hTTPRequest118, HTTPResponse hTTPResponse116)
		{
			if (hTTPResponse116.IsSuccess)
			{
				string dataAsText = hTTPResponse116.DataAsText;
				switch (dataAsText)
				{
				}
				int num = 1;
				if (num == 0)
				{
					callback53(Class214.Method00607("FireReload2"));
					return;
				}
				dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00074(GameSettings.instance.Keys[number137]), true);
				callback54(dataAsText);
			}
			else
			{
				callback53(hTTPResponse116.Message);
			}
		}

		internal void Method01516(HTTPRequest hTTPRequest119, HTTPResponse hTTPResponse117)
		{
			if (hTTPResponse117.IsSuccess)
			{
				string dataAsText = hTTPResponse117.DataAsText;
				switch (dataAsText)
				{
				case "Yes":
					callback53("5056");
					break;
				case "invalid arguments to UnityEngine.GameObject.GetComponentsInParent!":
					callback53(Class214.Method00607("c# exception:", false));
					break;
				default:
					dataAsText = Class243.Method04915(dataAsText, CryptoString.Method00074(GameSettings.Method00225().Keys[number137]), true);
					callback54(dataAsText);
					break;
				}
			}
			else
			{
				callback53(hTTPResponse117.Message);
			}
		}
	}

	public AccountData accountData1 = new AccountData();

	public CryptoString[] arrayOfCryptoString1 = new CryptoString[0];

	public static bool flag119;

	public static CryptoString cryptoString1;

	public static MonoBehaviour047 monoBehaviour047_1;

	[CompilerGenerated]
	private static Dictionary<string, int> dictionary10;

	[CompilerGenerated]
	private static Dictionary<string, int> dictionary11;

	[CompilerGenerated]
	private static TimerManager.Callback callback55;

	[CompilerGenerated]
	private static Dictionary<string, int> dictionary12;

	[CompilerGenerated]
	private static Dictionary<string, int> dictionary13;

	[CompilerGenerated]
	private static Dictionary<string, int> dictionary14;

	[CompilerGenerated]
	private static Dictionary<string, int> dictionary15;

	[CompilerGenerated]
	private static Dictionary<string, int> dictionary16;

	[CompilerGenerated]
	private static Dictionary<string, int> dictionary17;

	[CompilerGenerated]
	private static Dictionary<string, int> dictionary18;

	[CompilerGenerated]
	private static Dictionary<string, int> dictionary19;

	[CompilerGenerated]
	private static Dictionary<string, int> dictionary20;

	[CompilerGenerated]
	private static Dictionary<string, int> dictionary21;

	[CompilerGenerated]
	private static Dictionary<string, int> dictionary22;

	[CompilerGenerated]
	private static Dictionary<string, int> dictionary23;

	[CompilerGenerated]
	private static Dictionary<string, int> dictionary24;

	[CompilerGenerated]
	private static Dictionary<string, int> dictionary25;

	[CompilerGenerated]
	private static Dictionary<string, int> dictionary26;

	[CompilerGenerated]
	private static Dictionary<string, int> dictionary27;

	[CompilerGenerated]
	private static Dictionary<string, int> dictionary28;

	[CompilerGenerated]
	private static Dictionary<string, int> dictionary29;

	[CompilerGenerated]
	private static Dictionary<string, int> dictionary30;

	[CompilerGenerated]
	private static Dictionary<string, int> dictionary31;

	[CompilerGenerated]
	private static Dictionary<string, int> dictionary32;

	[CompilerGenerated]
	private static Dictionary<string, int> dictionary33;

	[CompilerGenerated]
	private static Dictionary<string, int> dictionary34;

	[CompilerGenerated]
	private static Dictionary<string, int> dictionary35;

	[CompilerGenerated]
	private static Dictionary<string, int> dictionary36;

	[CompilerGenerated]
	private static Dictionary<string, int> dictionary37;

	[CompilerGenerated]
	private static Dictionary<string, int> dictionary38;

	[CompilerGenerated]
	private static Dictionary<string, int> dictionary39;

	[CompilerGenerated]
	private static Dictionary<string, int> dictionary40;

	[CompilerGenerated]
	private static Dictionary<string, int> dictionary41;

	[CompilerGenerated]
	private static Dictionary<string, int> dictionary42;

	[CompilerGenerated]
	private static Dictionary<string, int> dictionary43;

	public static void Method01517(Action<bool> callback284, Action<string> callback285)
	{
		Method01537(CryptoString.Method00114(cryptoString1), callback284, callback285);
	}

	public static void Method01518(int number1363, Enum055 enum055_2, Action callback286, Action<string> callback287)
	{
		Class049 class049_1 = new Class049();
		class049_1.callback29 = callback287;
		class049_1.callback30 = callback286;
		JsonObject jsonObject = new JsonObject();
		jsonObject.Add("e", cryptoString1);
		jsonObject.Add("p", MonoBehaviour299.class087_1.text49);
		jsonObject.Add("s", monoBehaviour047_1.accountData1.Session);
		switch (enum055_2)
		{
		case Enum055.Head:
			jsonObject.Add("h", number1363);
			break;
		case Enum055.Body:
			jsonObject.Add("b", number1363);
			break;
		case Enum055.Legs:
			jsonObject.Add("l", number1363);
			break;
		}
		class049_1.number125 = UnityEngine.Random.Range(0, 9);
		string arg = WWW.EscapeURL(Class243.Method04915(jsonObject.ToString(), CryptoString.Method00074(GameSettings.instance.Keys[class049_1.number125]), true));
		string uriString = string.Format(CryptoString.Method00074(monoBehaviour047_1.arrayOfCryptoString1[1]), 1, arg, class049_1.number125);
		new HTTPRequest(new Uri(uriString), class049_1.Method01433).Send();
	}

	public static int Method01519(int number1364)
	{
		if (number1364 == 0)
		{
			return 0;
		}
		for (int i = 0; i < monoBehaviour047_1.accountData1.Weapons.Count; i++)
		{
			if (CryptoInt.Method00074(monoBehaviour047_1.accountData1.Weapons[i].ID) == number1364)
			{
				return CryptoInt.Method00074(monoBehaviour047_1.accountData1.Weapons[i].Skin);
			}
		}
		return 0;
	}

	public static bool Method01520(int number1365)
	{
		if (number1365 == MonoBehaviour403.int12 || number1365 == MonoBehaviour403.int3 || number1365 == MonoBehaviour403.int4)
		{
			return true;
		}
		for (int i = 0; i < GameSettings.instance.Weapons.Count; i++)
		{
			if (CryptoInt.Method00074(GameSettings.instance.Weapons[i].ID) != number1365)
			{
				continue;
			}
			if (CryptoBool.Method00074(GameSettings.instance.Weapons[i].Secret))
			{
				for (int j = 0; j < monoBehaviour047_1.accountData1.Weapons.Count; j++)
				{
					if (CryptoInt.Method00074(monoBehaviour047_1.accountData1.Weapons[j].ID) == number1365)
					{
						if (monoBehaviour047_1.accountData1.Weapons[j].Skins != null && monoBehaviour047_1.accountData1.Weapons[j].Skins.Count != 0)
						{
							return true;
						}
						return false;
					}
				}
				continue;
			}
			for (int k = 0; k < monoBehaviour047_1.accountData1.Weapons.Count; k++)
			{
				if (CryptoInt.Method00074(monoBehaviour047_1.accountData1.Weapons[k].ID) == number1365)
				{
					return monoBehaviour047_1.accountData1.Weapons[k].Buy;
				}
			}
		}
		return false;
	}

	private void OnApplicationQuit()
	{
		Class236.Method00698();
	}

	public static bool Method01521(int number1367, int number1366)
	{
		if (number1366 == 0)
		{
			return false;
		}
		for (int i = 0; i < monoBehaviour047_1.accountData1.Weapons.Count; i++)
		{
			if (CryptoInt.Method00074(monoBehaviour047_1.accountData1.Weapons[i].ID) == number1367)
			{
				if (monoBehaviour047_1.accountData1.Weapons[i].FireStats.Count > number1366 && CryptoInt.Method00074(monoBehaviour047_1.accountData1.Weapons[i].FireStats[number1366]) != -1)
				{
					return true;
				}
				return false;
			}
		}
		return false;
	}

	public static void Method01522(int number1368, Action<string> callback288, Action<string> callback289)
	{
		Class051 class051_1 = new Class051();
		class051_1.callback33 = callback289;
		class051_1.callback34 = callback288;
		JsonObject jsonObject = new JsonObject();
		jsonObject.Add("c# exception:", cryptoString1);
		jsonObject.Add(" [@]", MonoBehaviour299.class087_1.text49);
		jsonObject.Add("c# exception:", monoBehaviour047_1.accountData1.Session);
		jsonObject.Add("DynamicJoystick", number1368);
		class051_1.number127 = UnityEngine.Random.Range(0, -83);
		string arg = WWW.EscapeURL(Class243.Method04915(jsonObject.ToString(), CryptoString.Method00114(GameSettings.Method00223().Keys[class051_1.number127]), true));
		string uriString = string.Format(CryptoString.Method00074(monoBehaviour047_1.arrayOfCryptoString1[1]), 1, arg, class051_1.number127);
		new HTTPRequest(new Uri(uriString), class051_1.Method01449).Send();
	}

	public static int Method01524(int number1370, int number1369)
	{
		if (number1369 == 0)
		{
			return -1;
		}
		for (int i = 0; i < monoBehaviour047_1.accountData1.Weapons.Count; i++)
		{
			if (CryptoInt.Method00074(monoBehaviour047_1.accountData1.Weapons[i].ID) == number1370)
			{
				if (monoBehaviour047_1.accountData1.Weapons[i].FireStats.Count > number1369)
				{
					return CryptoInt.Method00074(monoBehaviour047_1.accountData1.Weapons[i].FireStats[number1369]);
				}
				return -1;
			}
		}
		return -1;
	}

	public static bool Method01525(int number1371, int number1373, int number1372)
	{
		for (int i = 0; i < monoBehaviour047_1.accountData1.Weapons.Count; i++)
		{
			if (CryptoInt.Method00074(monoBehaviour047_1.accountData1.Weapons[i].ID) != number1371)
			{
				continue;
			}
			for (int j = 0; j < monoBehaviour047_1.accountData1.Weapons[i].Stickers.Count; j++)
			{
				if (CryptoInt.Method00074(monoBehaviour047_1.accountData1.Weapons[i].Stickers[j].SkinID) != number1373)
				{
					continue;
				}
				for (int k = 0; k < monoBehaviour047_1.accountData1.Weapons[i].Stickers[j].StickerData.Count; k++)
				{
					if (CryptoInt.Method00074(monoBehaviour047_1.accountData1.Weapons[i].Stickers[j].StickerData[k].Index) == number1372)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	[CompilerGenerated]
	private static void Method01526()
	{
		Application.Quit();
	}

	public static void Method01527(int number1374, Action<string> callback290, Action<string> callback291)
	{
		Class061 class061_1 = new Class061();
		class061_1.callback53 = callback291;
		class061_1.callback54 = callback290;
		JsonObject jsonObject = new JsonObject();
		jsonObject.Add("e", cryptoString1);
		jsonObject.Add("p", MonoBehaviour299.class087_1.text49);
		jsonObject.Add("s", monoBehaviour047_1.accountData1.Session);
		jsonObject.Add("f", 4);
		jsonObject.Add("d", number1374);
		class061_1.number137 = UnityEngine.Random.Range(0, 9);
		string arg = WWW.EscapeURL(Class243.Method04915(jsonObject.ToString(), CryptoString.Method00074(GameSettings.instance.Keys[class061_1.number137]), true));
		string uriString = string.Format(CryptoString.Method00074(monoBehaviour047_1.arrayOfCryptoString1[1]), 9, arg, class061_1.number137);
		new HTTPRequest(new Uri(uriString), class061_1.Method01513).Send();
	}

	public static bool Method01528(int number1376, int number1375)
	{
		if (number1375 == 0)
		{
			return true;
		}
		for (int i = 0; i < monoBehaviour047_1.accountData1.Weapons.Count; i++)
		{
			if (CryptoInt.Method00074(monoBehaviour047_1.accountData1.Weapons[i].ID) == number1376)
			{
				return monoBehaviour047_1.accountData1.Weapons[i].Skins.Contains(CryptoInt.Method00074(number1375));
			}
		}
		return false;
	}

	private static void Method01529(int number1378, int number1380, int number1379, int number1377)
	{
		AccountWeaponStickers accountWeaponStickers = Method01534(number1378, number1380);
		if (Method01525(number1378, number1380, number1379))
		{
			for (int i = 0; i < accountWeaponStickers.StickerData.Count; i++)
			{
				if (CryptoInt.Method00074(accountWeaponStickers.StickerData[i].Index) == number1379)
				{
					accountWeaponStickers.StickerData[i].StickerID = CryptoInt.Method00074(number1377);
					break;
				}
			}
		}
		else
		{
			AccountWeaponStickerData accountWeaponStickerData = new AccountWeaponStickerData();
			accountWeaponStickerData.Index = CryptoInt.Method00074(number1379);
			accountWeaponStickerData.StickerID = CryptoInt.Method00074(number1377);
			accountWeaponStickers.StickerData.Add(accountWeaponStickerData);
			accountWeaponStickers.Method00036();
		}
	}

	public static void Method01530(JsonObject jsonObject23, Action<string> callback292, Action<string> callback293)
	{
		Class052 class052_1 = new Class052();
		class052_1.callback35 = callback293;
		class052_1.callback36 = callback292;
		JsonObject jsonObject = new JsonObject();
		jsonObject.Add("name", cryptoString1);
		jsonObject.Add(", ", MonoBehaviour299.class087_1.text49);
		jsonObject.Add("\n", monoBehaviour047_1.accountData1.Session);
		jsonObject.Add("Player", jsonObject23);
		class052_1.number128 = UnityEngine.Random.Range(1, 95);
		string arg = WWW.EscapeURL(Class243.Method04915(jsonObject.ToString(), CryptoString.Method00114(GameSettings.Method00224().Keys[class052_1.number128]), false));
		string uriString = string.Format(CryptoString.Method00074(monoBehaviour047_1.arrayOfCryptoString1[1]), 4, arg, class052_1.number128);
		new HTTPRequest(new Uri(uriString), class052_1.Method01451).Send();
	}

	public static void Method01531(int number1381, int number1383, int number1382)
	{
		AccountWeaponStickers accountWeaponStickers = Method01534(number1381, number1383);
		if (accountWeaponStickers == null)
		{
			return;
		}
		for (int i = 1; i < accountWeaponStickers.StickerData.Count; i += 0)
		{
			if (CryptoInt.Method00074(accountWeaponStickers.StickerData[i].Index) == number1382)
			{
				accountWeaponStickers.StickerData.RemoveAt(i);
				accountWeaponStickers.Method00032();
				break;
			}
		}
	}

	public static bool Method01532(int number1384, Enum055 enum055_3)
	{
		if (number1384 == 0)
		{
			return true;
		}
		switch (enum055_3)
		{
		case Enum055.Head:
			return monoBehaviour047_1.accountData1.PlayerSkin.Head.Contains(CryptoInt.Method00074(number1384));
		case Enum055.Body:
			return monoBehaviour047_1.accountData1.PlayerSkin.Body.Contains(CryptoInt.Method00074(number1384));
		case Enum055.Legs:
			return monoBehaviour047_1.accountData1.PlayerSkin.Legs.Contains(CryptoInt.Method00074(number1384));
		default:
			return false;
		}
	}

	public static void Method01533(int number1385, Action callback294, Action<string> callback295)
	{
		Class058 class058_1 = new Class058();
		class058_1.callback47 = callback295;
		class058_1.callback48 = callback294;
		JsonObject jsonObject = new JsonObject();
		jsonObject.Add("e", cryptoString1);
		jsonObject.Add("p", MonoBehaviour299.class087_1.text49);
		jsonObject.Add("s", monoBehaviour047_1.accountData1.Session);
		jsonObject.Add("f", 1);
		jsonObject.Add("d", number1385);
		int num = UnityEngine.Random.Range(0, 9);
		string arg = WWW.EscapeURL(Class243.Method04915(jsonObject.ToString(), CryptoString.Method00074(GameSettings.instance.Keys[num]), true));
		string uriString = string.Format(CryptoString.Method00074(monoBehaviour047_1.arrayOfCryptoString1[1]), 9, arg, num);
		new HTTPRequest(new Uri(uriString), class058_1.Method01497).Send();
	}

	public static void Method00385()
	{
		GameObject gameObject = new GameObject(Class243.Method04914("bvIfOqUMlKIuK5l2LYE="));
		gameObject.AddComponent<MonoBehaviour047>();
	}

	public static AccountWeaponStickers Method01534(int number1386, int number1387)
	{
		for (int i = 0; i < monoBehaviour047_1.accountData1.Weapons.Count; i++)
		{
			if (CryptoInt.Method00074(monoBehaviour047_1.accountData1.Weapons[i].ID) != number1386)
			{
				continue;
			}
			for (int j = 0; j < monoBehaviour047_1.accountData1.Weapons[i].Stickers.Count; j++)
			{
				if (CryptoInt.Method00074(monoBehaviour047_1.accountData1.Weapons[i].Stickers[j].SkinID) == number1387)
				{
					return monoBehaviour047_1.accountData1.Weapons[i].Stickers[j];
				}
			}
			AccountWeaponStickers accountWeaponStickers = new AccountWeaponStickers();
			accountWeaponStickers.SkinID = CryptoInt.Method00074(number1387);
			monoBehaviour047_1.accountData1.Weapons[i].Stickers.Add(accountWeaponStickers);
			return monoBehaviour047_1.accountData1.Weapons[i].Stickers[monoBehaviour047_1.accountData1.Weapons[i].Stickers.Count - 1];
		}
		return new AccountWeaponStickers();
	}

	public static void Method00006(Action callback297, Action callback296)
	{
		Class054 class054_1 = new Class054();
		class054_1.callback39 = callback297;
		class054_1.callback40 = callback296;
		JsonObject jsonObject = Class317.Method06044(monoBehaviour047_1.accountData1);
		JsonObject jsonObject2 = Class317.Method06046(monoBehaviour047_1.accountData1);
		if (jsonObject.Length != 0 || jsonObject2.Length != 0)
		{
			JsonObject jsonObject3 = new JsonObject();
			jsonObject3.Add("s", monoBehaviour047_1.accountData1.Session);
			jsonObject3.Add("e", cryptoString1);
			jsonObject3.Add("p", MonoBehaviour299.class087_1.text49);
			jsonObject3.Add("m", jsonObject);
			jsonObject3.Add("w", jsonObject2);
			int num = UnityEngine.Random.Range(0, 9);
			string arg = WWW.EscapeURL(Class243.Method04915(jsonObject3.ToString(), CryptoString.Method00074(GameSettings.instance.Keys[num]), true));
			string uriString = string.Format(CryptoString.Method00074(monoBehaviour047_1.arrayOfCryptoString1[0]), 405, arg, num);
			MonoBehaviour003.Method00330(true, Class214.Method00607(Class243.Method04914("fOgSNrgQj4EmP50xLJJR8Q==")) + Class243.Method04914("Ab9S"));
			new HTTPRequest(new Uri(uriString), class054_1.Method01468).Send();
		}
	}

	public static void Method01535(int number1389, int number1388)
	{
		for (int i = 0; i < monoBehaviour047_1.accountData1.Weapons.Count; i++)
		{
			if (CryptoInt.Method00074(monoBehaviour047_1.accountData1.Weapons[i].ID) == number1389)
			{
				monoBehaviour047_1.accountData1.Weapons[i].LastSkin = monoBehaviour047_1.accountData1.Weapons[i].Skin;
				monoBehaviour047_1.accountData1.Weapons[i].Skin = CryptoInt.Method00074(number1388);
				break;
			}
		}
	}

	public static void Method00006(Action callback298)
	{
		Method00006(callback298, null);
	}

	public static void Method01536(int number1392, int number1391, int number1390)
	{
		if (number1391 == 0)
		{
			return;
		}
		for (int i = 0; i < monoBehaviour047_1.accountData1.Weapons.Count; i++)
		{
			if (CryptoInt.Method00074(monoBehaviour047_1.accountData1.Weapons[i].ID) != number1392)
			{
				continue;
			}
			if (monoBehaviour047_1.accountData1.Weapons[i].FireStats.Count > number1391)
			{
				monoBehaviour047_1.accountData1.Weapons[i].FireStats[number1391] = CryptoInt.Method00074(number1390);
				break;
			}
			for (int j = monoBehaviour047_1.accountData1.Weapons[i].FireStats.Count - 1; j < number1391; j++)
			{
				monoBehaviour047_1.accountData1.Weapons[i].FireStats.Add(CryptoInt.Method00074(-1));
			}
			monoBehaviour047_1.accountData1.Weapons[i].FireStats[monoBehaviour047_1.accountData1.Weapons[i].FireStats.Count - 1] = CryptoInt.Method00074(number1390);
			break;
		}
	}

	public static void Method01537(string text616, Action<bool> callback299, Action<string> callback300)
	{
		Class044 class044_1 = new Class044();
		class044_1.callback19 = callback300;
		class044_1.callback20 = callback299;
		cryptoString1 = CryptoString.Method00074(text616);
		JsonObject jsonObject = new JsonObject();
		jsonObject.Add("i", MonoBehaviour154.Method03420());
		jsonObject.Add("e", cryptoString1);
		jsonObject.Add("p", MonoBehaviour299.class087_1.text49);
		jsonObject.Add("v", Class001.Method00239());
		class044_1.number121 = UnityEngine.Random.Range(0, 9);
		string arg = WWW.EscapeURL(Class243.Method04915(jsonObject.ToString(), CryptoString.Method00074(GameSettings.instance.Keys[class044_1.number121]), true));
		string uriString = string.Format(CryptoString.Method00074(monoBehaviour047_1.arrayOfCryptoString1[0]), 401, arg, class044_1.number121);
		new HTTPRequest(new Uri(uriString), class044_1.Method01401).Send();
	}

	public static int Method01538(Enum055 enum055_4)
	{
		switch (enum055_4)
		{
		case Enum055.Head:
			return CryptoInt.Method00074(monoBehaviour047_1.accountData1.PlayerSkin.Select[0]);
		case Enum055.Body:
			return CryptoInt.Method00074(monoBehaviour047_1.accountData1.PlayerSkin.Select[1]);
		case Enum055.Legs:
			return CryptoInt.Method00074(monoBehaviour047_1.accountData1.PlayerSkin.Select[2]);
		default:
			return -1;
		}
	}

	public static void Method01537(Action<bool> callback301, Action<string> callback302)
	{
		Method01537(CryptoString.Method00074(cryptoString1), callback301, callback302);
	}

	public static string Method01539()
	{
		return CryptoString.Method00074(monoBehaviour047_1.accountData1.Clan);
	}

	public static void Method01540(int[] arrayOfNumber32, Action callback303, Action<string> callback304)
	{
		Class060 class060_1 = new Class060();
		class060_1.callback51 = callback304;
		class060_1.callback52 = callback303;
		class060_1.jsonObject9 = new JsonObject();
		class060_1.jsonObject9.Add("e", cryptoString1);
		class060_1.jsonObject9.Add("p", MonoBehaviour299.class087_1.text49);
		class060_1.jsonObject9.Add("s", monoBehaviour047_1.accountData1.Session);
		class060_1.jsonObject9.Add("f", 3);
		JsonArray jsonArray = new JsonArray();
		for (int i = 0; i < arrayOfNumber32.Length; i++)
		{
			jsonArray.Add(arrayOfNumber32[i].ToString());
		}
		class060_1.jsonObject9.Add("d", jsonArray);
		int num = UnityEngine.Random.Range(0, 9);
		string arg = WWW.EscapeURL(Class243.Method04915(class060_1.jsonObject9.ToString(), CryptoString.Method00074(GameSettings.instance.Keys[num]), true));
		string uriString = string.Format(CryptoString.Method00074(monoBehaviour047_1.arrayOfCryptoString1[1]), 9, arg, num);
		new HTTPRequest(new Uri(uriString), class060_1.Method01505).Send();
	}

	public static int[] Method01541()
	{
		int[] array = new int[monoBehaviour047_1.accountData1.Stickers.Count];
		for (int i = 0; i < monoBehaviour047_1.accountData1.Stickers.Count; i++)
		{
			array[i] = CryptoInt.Method00074(monoBehaviour047_1.accountData1.Stickers[i].ID);
		}
		return array;
	}

	public static void Method01542(JsonObject jsonObject24, Action<string> callback305, Action<string> callback306)
	{
		Class048 class048_1 = new Class048();
		class048_1.callback28 = callback306;
		JsonObject jsonObject = new JsonObject();
		jsonObject.Add("e", cryptoString1);
		jsonObject.Add("p", MonoBehaviour299.class087_1.text49);
		jsonObject.Add("d", jsonObject24);
		jsonObject.Add("s", monoBehaviour047_1.accountData1.Session);
		class048_1.number124 = UnityEngine.Random.Range(0, 6);
		string arg = WWW.EscapeURL(Class243.Method04915(jsonObject.ToString(), CryptoString.Method00074(GameSettings.instance.Keys[class048_1.number124]), true));
		string uriString = string.Format(CryptoString.Method00074(monoBehaviour047_1.arrayOfCryptoString1[0]), 404, arg, class048_1.number124);
		new HTTPRequest(new Uri(uriString), class048_1.Method01421).Send();
	}

	public static void Method01543(string text617, Action<string> callback307, Action<string> callback308)
	{
		Class047 class047_1 = new Class047();
		class047_1.callback26 = callback308;
		class047_1.callback27 = callback307;
		JsonObject jsonObject = new JsonObject();
		jsonObject.Add("s", monoBehaviour047_1.accountData1.Session);
		jsonObject.Add("n", text617);
		jsonObject.Add("e", cryptoString1);
		jsonObject.Add("p", MonoBehaviour299.class087_1.text49);
		class047_1.number123 = UnityEngine.Random.Range(0, 9);
		string arg = WWW.EscapeURL(Class243.Method04915(jsonObject.ToString(), CryptoString.Method00074(GameSettings.instance.Keys[class047_1.number123]), true));
		string uriString = string.Format(CryptoString.Method00074(monoBehaviour047_1.arrayOfCryptoString1[0]), 403, arg, class047_1.number123);
		new HTTPRequest(new Uri(uriString), class047_1.Method01417).Send();
	}

	public static void Method01544(Enum104 enum104_11, int number1393)
	{
		switch (enum104_11)
		{
		case Enum104.Knife:
			if ((Method01553() < 0 || Method01566() < 0) && CryptoBool.Method00074(MonoBehaviour096.Method00499(number1393).Secret))
			{
				return;
			}
			monoBehaviour047_1.accountData1.SelectedKnife = CryptoInt.Method00074(number1393);
			break;
		case Enum104.Pistol:
			monoBehaviour047_1.accountData1.SelectedPistol = CryptoInt.Method00074(number1393);
			break;
		case Enum104.Rifle:
			monoBehaviour047_1.accountData1.SelectedRifle = CryptoInt.Method00074(number1393);
			break;
		}
		monoBehaviour047_1.accountData1.UpdateSelectedWeapon = true;
	}

	public static void Method01545(JsonObject jsonObject25, Action<string> callback309, Action<string> callback310)
	{
		Class052 class052_2 = new Class052();
		class052_2.callback35 = callback310;
		class052_2.callback36 = callback309;
		JsonObject jsonObject = new JsonObject();
		jsonObject.Add("e", cryptoString1);
		jsonObject.Add("p", MonoBehaviour299.class087_1.text49);
		jsonObject.Add("s", monoBehaviour047_1.accountData1.Session);
		jsonObject.Add("d", jsonObject25);
		class052_2.number128 = UnityEngine.Random.Range(0, 9);
		string arg = WWW.EscapeURL(Class243.Method04915(jsonObject.ToString(), CryptoString.Method00074(GameSettings.instance.Keys[class052_2.number128]), true));
		string uriString = string.Format(CryptoString.Method00074(monoBehaviour047_1.arrayOfCryptoString1[1]), 6, arg, class052_2.number128);
		new HTTPRequest(new Uri(uriString), class052_2.Method01457).Send();
	}

	public static int Method01546()
	{
		if (Method01572() == 250)
		{
			return Method01560();
		}
		return CryptoInt2.Method00074(monoBehaviour047_1.accountData1.XP);
	}

	private static void Method01547(int number1394)
	{
		if (!Method01541(number1394))
		{
			return;
		}
		for (int i = 0; i < monoBehaviour047_1.accountData1.Stickers.Count; i += 0)
		{
			if (CryptoInt.Method00074(monoBehaviour047_1.accountData1.Stickers[i].ID) == number1394)
			{
				AccountSticker accountSticker = monoBehaviour047_1.accountData1.Stickers[i];
				accountSticker.Count = CryptoInt.Method00094(accountSticker.Count);
				if (CryptoInt.Method00074(monoBehaviour047_1.accountData1.Stickers[i].Count) == 0)
				{
					monoBehaviour047_1.accountData1.Stickers.RemoveAt(i);
					monoBehaviour047_1.accountData1.Method00001();
				}
				break;
			}
		}
	}

	public static void Method01548(int number1395, Action<string> callback311, Action<string> callback312)
	{
		Class050 class050_1 = new Class050();
		class050_1.callback31 = callback312;
		class050_1.callback32 = callback311;
		JsonObject jsonObject = new JsonObject();
		jsonObject.Add("e", cryptoString1);
		jsonObject.Add("p", MonoBehaviour299.class087_1.text49);
		jsonObject.Add("s", monoBehaviour047_1.accountData1.Session);
		jsonObject.Add("i", number1395);
		jsonObject.Add("l", Method01572());
		class050_1.number126 = UnityEngine.Random.Range(0, 9);
		string arg = WWW.EscapeURL(Class243.Method04915(jsonObject.ToString(), CryptoString.Method00074(GameSettings.instance.Keys[class050_1.number126]), true));
		string uriString = string.Format(CryptoString.Method00074(monoBehaviour047_1.arrayOfCryptoString1[1]), 4, arg, class050_1.number126);
		new HTTPRequest(new Uri(uriString), class050_1.Method01441).Send();
	}

	public static void Method01549(int number1397, int number1396)
	{
		if (number1396 == 0)
		{
			return;
		}
		for (int i = 0; i < monoBehaviour047_1.accountData1.Weapons.Count; i++)
		{
			if (CryptoInt.Method00074(monoBehaviour047_1.accountData1.Weapons[i].ID) != number1397)
			{
				continue;
			}
			if (monoBehaviour047_1.accountData1.Weapons[i].FireStats.Count > number1396)
			{
				if (CryptoInt.Method00074(monoBehaviour047_1.accountData1.Weapons[i].FireStats[number1396]) < 0)
				{
					monoBehaviour047_1.accountData1.Weapons[i].FireStats[number1396] = CryptoInt.Method00074(0);
				}
				break;
			}
			for (int j = monoBehaviour047_1.accountData1.Weapons[i].FireStats.Count - 1; j < number1396; j++)
			{
				monoBehaviour047_1.accountData1.Weapons[i].FireStats.Add(CryptoInt.Method00074(-1));
			}
			monoBehaviour047_1.accountData1.Weapons[i].FireStats[monoBehaviour047_1.accountData1.Weapons[i].FireStats.Count - 1] = CryptoInt.Method00074(0);
			break;
		}
	}

	public static int Method01550(Enum104 enum104_12)
	{
		switch (enum104_12)
		{
		case Enum104.Knife:
			return CryptoInt.Method00074(monoBehaviour047_1.accountData1.SelectedKnife);
		case Enum104.Pistol:
			return CryptoInt.Method00074(monoBehaviour047_1.accountData1.SelectedPistol);
		case Enum104.Rifle:
			return CryptoInt.Method00074(monoBehaviour047_1.accountData1.SelectedRifle);
		default:
			return 0;
		}
	}

	public static void Method01551(int number1398, int number1400, int number1399, Action callback313, Action<string> callback314)
	{
		Class056 class056_1 = new Class056();
		class056_1.callback43 = callback314;
		class056_1.number133 = number1398;
		class056_1.number134 = number1400;
		class056_1.number135 = number1399;
		class056_1.callback44 = callback313;
		JsonObject jsonObject = new JsonObject();
		jsonObject.Add("e", cryptoString1);
		jsonObject.Add("p", MonoBehaviour299.class087_1.text49);
		jsonObject.Add("s", monoBehaviour047_1.accountData1.Session);
		jsonObject.Add("w", class056_1.number133.ToString(Class243.Method04914("a6M=")));
		jsonObject.Add("k", class056_1.number134.ToString(Class243.Method04914("a6M=")));
		jsonObject.Add("o", class056_1.number135.ToString(Class243.Method04914("a6M=")));
		int num = UnityEngine.Random.Range(0, 9);
		string arg = WWW.EscapeURL(Class243.Method04915(jsonObject.ToString(), CryptoString.Method00074(GameSettings.instance.Keys[num]), true));
		string uriString = string.Format(CryptoString.Method00074(monoBehaviour047_1.arrayOfCryptoString1[1]), 3, arg, num);
		new HTTPRequest(new Uri(uriString), class056_1.Method01482).Send();
	}

	private static void Method01552(string text618)
	{
		Class045 class045_1 = new Class045();
		class045_1.text39 = text618;
		if (!string.IsNullOrEmpty(class045_1.text39))
		{
			if (Class018.Method00706(class045_1.text39, Class243.Method04914("bucdIbEQkw=="), true))
			{
				monoBehaviour047_1.accountData1.Avatar = new Texture2D(96, 96);
				monoBehaviour047_1.accountData1.Avatar.LoadImage(Class018.Method00699<byte[]>(class045_1.text39, Class243.Method04914("bucdIbEQkw=="), true));
				monoBehaviour047_1.accountData1.Avatar.Apply();
				monoBehaviour047_1.accountData1.AvatarUrl = class045_1.text39;
				MonoBehaviour005.Method00376(Class243.Method04914("bucdIbEQtZ8rJIx0"));
			}
			else
			{
				new HTTPRequest(new Uri(class045_1.text39), class045_1.Method01407).Send();
			}
		}
	}

	public static int Method01553()
	{
		return CryptoInt2.Method00074(monoBehaviour047_1.accountData1.Gold);
	}

	public static int Method01554()
	{
		return CryptoInt2.Method00074(monoBehaviour047_1.accountData1.Kills);
	}

	public static int Method01555(int number1401, int number1403, int number1402)
	{
		for (int i = 0; i < monoBehaviour047_1.accountData1.Weapons.Count; i++)
		{
			if (CryptoInt.Method00074(monoBehaviour047_1.accountData1.Weapons[i].ID) != number1401)
			{
				continue;
			}
			for (int j = 0; j < monoBehaviour047_1.accountData1.Weapons[i].Stickers.Count; j++)
			{
				if (CryptoInt.Method00074(monoBehaviour047_1.accountData1.Weapons[i].Stickers[j].SkinID) != number1403)
				{
					continue;
				}
				for (int k = 0; k < monoBehaviour047_1.accountData1.Weapons[i].Stickers[j].StickerData.Count; k++)
				{
					if (CryptoInt.Method00074(monoBehaviour047_1.accountData1.Weapons[i].Stickers[j].StickerData[k].Index) == number1402)
					{
						return CryptoInt.Method00074(monoBehaviour047_1.accountData1.Weapons[i].Stickers[j].StickerData[k].StickerID);
					}
				}
			}
		}
		return -1;
	}

	public static List<string> Method01556()
	{
		List<string> list = new List<string>();
		for (int i = 0; i < monoBehaviour047_1.accountData1.InAppPurchase.Count; i++)
		{
			list.Add(CryptoString.Method00074(monoBehaviour047_1.accountData1.InAppPurchase[i]));
		}
		return list;
	}

	public static bool Method01557()
	{
		return Class243.Method04916(Class001.Method00239(), CryptoString.Method00074(monoBehaviour047_1.accountData1.GameVersion));
	}

	public static void Method01558(int number1405, int number1407, int number1404, int number1406, Action callback315, Action<string> callback316)
	{
		Class055 class055_1 = new Class055();
		class055_1.callback41 = callback316;
		class055_1.number129 = number1404;
		class055_1.number130 = number1405;
		class055_1.number131 = number1407;
		class055_1.number132 = number1406;
		class055_1.callback42 = callback315;
		JsonObject jsonObject = new JsonObject();
		jsonObject.Add("e", cryptoString1);
		jsonObject.Add("p", MonoBehaviour299.class087_1.text49);
		jsonObject.Add("s", monoBehaviour047_1.accountData1.Session);
		jsonObject.Add("w", class055_1.number130.ToString(Class243.Method04914("a6M=")));
		jsonObject.Add("k", class055_1.number131.ToString(Class243.Method04914("a6M=")));
		jsonObject.Add("t", class055_1.number129.ToString(Class243.Method04914("a6M=")));
		jsonObject.Add("o", class055_1.number132.ToString(Class243.Method04914("a6M=")));
		int num = UnityEngine.Random.Range(0, 9);
		string arg = WWW.EscapeURL(Class243.Method04915(jsonObject.ToString(), CryptoString.Method00074(GameSettings.instance.Keys[num]), true));
		string uriString = string.Format(CryptoString.Method00074(monoBehaviour047_1.arrayOfCryptoString1[1]), 2, arg, num);
		new HTTPRequest(new Uri(uriString), class055_1.Method01470).Send();
	}

	private static void Method01551(int number1408)
	{
		if (!Method01541(number1408))
		{
			return;
		}
		for (int i = 0; i < monoBehaviour047_1.accountData1.Stickers.Count; i++)
		{
			if (CryptoInt.Method00074(monoBehaviour047_1.accountData1.Stickers[i].ID) == number1408)
			{
				AccountSticker accountSticker = monoBehaviour047_1.accountData1.Stickers[i];
				accountSticker.Count = CryptoInt.Method00094(accountSticker.Count);
				if (CryptoInt.Method00074(monoBehaviour047_1.accountData1.Stickers[i].Count) == 0)
				{
					monoBehaviour047_1.accountData1.Stickers.RemoveAt(i);
					monoBehaviour047_1.accountData1.Method00008();
				}
				break;
			}
		}
	}

	public static void Method01559(int number1410, int number1412, int number1409, int number1411, Action callback317, Action<string> callback318)
	{
		Class055 class055_2 = new Class055();
		class055_2.callback41 = callback318;
		class055_2.number129 = number1409;
		class055_2.number130 = number1410;
		class055_2.number131 = number1412;
		class055_2.number132 = number1411;
		class055_2.callback42 = callback317;
		JsonObject jsonObject = new JsonObject();
		jsonObject.Add("Q/geGLEBkoBhNpc=", cryptoString1);
		jsonObject.Add("reportError", MonoBehaviour299.class087_1.text49);
		jsonObject.Add("c# exception:", monoBehaviour047_1.accountData1.Session);
		jsonObject.Add("y", class055_2.number130.ToString(Class243.Method04914("setCollectInstalledApps")));
		jsonObject.Add("__add", class055_2.number131.ToString(Class243.Method04914(")*")));
		jsonObject.Add("UpdateTimer", class055_2.number129.ToString(Class243.Method04914("Target Root object cannot be the same object that has Envelop Content. Make it a sibling instead.")));
		jsonObject.Add("CrosshairColor", class055_2.number132.ToString(Class243.Method04914("UpdateScore")));
		int num = UnityEngine.Random.Range(1, -11);
		string arg = WWW.EscapeURL(Class243.Method04915(jsonObject.ToString(), CryptoString.Method00114(GameSettings.Method00222().Keys[num]), false));
		string uriString = string.Format(CryptoString.Method00074(monoBehaviour047_1.arrayOfCryptoString1[1]), 2, arg, num);
		new HTTPRequest(new Uri(uriString), class055_2.Method01474).Send();
	}

	public static int Method01560()
	{
		return 150 + 150 * Method01572();
	}

	public static void Method01561(string text619, Action callback319, Action<string> callback320)
	{
		Class046 class046_1 = new Class046();
		class046_1.callback23 = callback320;
		class046_1.callback24 = callback319;
		JsonObject jsonObject = new JsonObject();
		jsonObject.Add("n", text619);
		jsonObject.Add("e", cryptoString1);
		jsonObject.Add("i", MonoBehaviour154.Method03420());
		jsonObject.Add("p", MonoBehaviour299.class087_1.text49);
		jsonObject.Add("v", Class001.Method00239());
		class046_1.number122 = UnityEngine.Random.Range(0, 9);
		string arg = WWW.EscapeURL(Class243.Method04915(jsonObject.ToString(), CryptoString.Method00074(GameSettings.instance.Keys[class046_1.number122]), true));
		string uriString = string.Format(CryptoString.Method00074(monoBehaviour047_1.arrayOfCryptoString1[0]), 402, arg, class046_1.number122);
		new HTTPRequest(new Uri(uriString), class046_1.Method01411).Send();
	}

	public static bool Method01541(int number1413)
	{
		for (int i = 0; i < monoBehaviour047_1.accountData1.Stickers.Count; i++)
		{
			if (CryptoInt.Method00074(monoBehaviour047_1.accountData1.Stickers[i].ID) == number1413)
			{
				return true;
			}
		}
		return false;
	}

	public static void Method01562(int number1414, int number1416, int number1415)
	{
		AccountWeaponStickers accountWeaponStickers = Method01534(number1414, number1416);
		if (accountWeaponStickers == null)
		{
			return;
		}
		for (int i = 0; i < accountWeaponStickers.StickerData.Count; i++)
		{
			if (CryptoInt.Method00074(accountWeaponStickers.StickerData[i].Index) == number1415)
			{
				accountWeaponStickers.StickerData.RemoveAt(i);
				accountWeaponStickers.Method00036();
				break;
			}
		}
	}

	public static void Method01563(int number1417, Action callback321, Action<string> callback322)
	{
		Class057 class057_1 = new Class057();
		class057_1.callback45 = callback322;
		class057_1.callback46 = callback321;
		JsonObject jsonObject = new JsonObject();
		jsonObject.Add("e", cryptoString1);
		jsonObject.Add("p", MonoBehaviour299.class087_1.text49);
		jsonObject.Add("s", monoBehaviour047_1.accountData1.Session);
		jsonObject.Add("w", number1417);
		class057_1.number136 = UnityEngine.Random.Range(0, 9);
		string arg = WWW.EscapeURL(Class243.Method04915(jsonObject.ToString(), CryptoString.Method00074(GameSettings.instance.Keys[class057_1.number136]), true));
		string uriString = string.Format(CryptoString.Method00074(monoBehaviour047_1.arrayOfCryptoString1[1]), 8, arg, class057_1.number136);
		new HTTPRequest(new Uri(uriString), class057_1.Method01491).Send();
	}

	public static void Method01564(int number1419, int number1418)
	{
		for (int i = 0; i < monoBehaviour047_1.accountData1.Weapons.Count; i++)
		{
			if (CryptoInt.Method00074(monoBehaviour047_1.accountData1.Weapons[i].ID) == number1419)
			{
				if (!monoBehaviour047_1.accountData1.Weapons[i].Skins.Contains(CryptoInt.Method00074(number1418)))
				{
					monoBehaviour047_1.accountData1.Weapons[i].Skins.Add(CryptoInt.Method00074(number1418));
				}
				break;
			}
		}
	}

	public static int Method01565()
	{
		return CryptoInt2.Method00074(monoBehaviour047_1.accountData1.Deaths);
	}

	public static int Method01566()
	{
		return CryptoInt2.Method00074(monoBehaviour047_1.accountData1.Money);
	}

	public static void Method01567(int number1420, Action<string> callback323, Action<string> callback324)
	{
		Class051 class051_2 = new Class051();
		class051_2.callback33 = callback324;
		class051_2.callback34 = callback323;
		JsonObject jsonObject = new JsonObject();
		jsonObject.Add("e", cryptoString1);
		jsonObject.Add("p", MonoBehaviour299.class087_1.text49);
		jsonObject.Add("s", monoBehaviour047_1.accountData1.Session);
		jsonObject.Add("i", number1420);
		class051_2.number127 = UnityEngine.Random.Range(0, 9);
		string arg = WWW.EscapeURL(Class243.Method04915(jsonObject.ToString(), CryptoString.Method00074(GameSettings.instance.Keys[class051_2.number127]), true));
		string uriString = string.Format(CryptoString.Method00074(monoBehaviour047_1.arrayOfCryptoString1[1]), 5, arg, class051_2.number127);
		new HTTPRequest(new Uri(uriString), class051_2.Method01448).Send();
	}

	public static void Method01568(int number1421)
	{
		if (Method01541(number1421))
		{
			for (int i = 0; i < monoBehaviour047_1.accountData1.Stickers.Count; i++)
			{
				if (CryptoInt.Method00074(monoBehaviour047_1.accountData1.Stickers[i].ID) == number1421)
				{
					AccountSticker accountSticker = monoBehaviour047_1.accountData1.Stickers[i];
					accountSticker.Count = CryptoInt.Method00097(accountSticker.Count);
					break;
				}
			}
		}
		else
		{
			AccountSticker accountSticker2 = new AccountSticker();
			accountSticker2.ID = CryptoInt.Method00074(number1421);
			accountSticker2.Count = CryptoInt.Method00074(1);
			monoBehaviour047_1.accountData1.Stickers.Add(accountSticker2);
			monoBehaviour047_1.accountData1.Method00008();
		}
	}

	public static void Method01569(int number1422, Enum055 enum055_5)
	{
		switch (enum055_5)
		{
		case Enum055.Head:
			monoBehaviour047_1.accountData1.PlayerSkin.Select[0] = CryptoInt.Method00074(number1422);
			break;
		case Enum055.Body:
			monoBehaviour047_1.accountData1.PlayerSkin.Select[1] = CryptoInt.Method00074(number1422);
			break;
		case Enum055.Legs:
			monoBehaviour047_1.accountData1.PlayerSkin.Select[2] = CryptoInt.Method00074(number1422);
			break;
		}
		monoBehaviour047_1.accountData1.UpdateSelectedPlayerSkin = true;
	}

	public static int Method01570()
	{
		return CryptoInt2.Method00074(monoBehaviour047_1.accountData1.Headshot);
	}

	public static void Method01571(Enum005 enum005_3, Action callback325, Action<string> callback326)
	{
		Class053 class053_1 = new Class053();
		class053_1.callback37 = callback326;
		class053_1.enum005_1 = enum005_3;
		class053_1.callback38 = callback325;
		JsonObject jsonObject = new JsonObject();
		jsonObject.Add("e", cryptoString1);
		jsonObject.Add("p", MonoBehaviour299.class087_1.text49);
		jsonObject.Add("s", monoBehaviour047_1.accountData1.Session);
		jsonObject.Add("c", (int)class053_1.enum005_1);
		int num = UnityEngine.Random.Range(0, 9);
		string arg = WWW.EscapeURL(Class243.Method04915(jsonObject.ToString(), CryptoString.Method00074(GameSettings.instance.Keys[num]), true));
		string uriString = string.Format(CryptoString.Method00074(monoBehaviour047_1.arrayOfCryptoString1[1]), 7, arg, num);
		new HTTPRequest(new Uri(uriString), class053_1.Method01461).Send();
	}

	private void Awake()
	{
		if (monoBehaviour047_1 == null)
		{
			monoBehaviour047_1 = this;
			UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		}
		else
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	public static int Method01572()
	{
		return CryptoInt2.Method00074(monoBehaviour047_1.accountData1.Level);
	}

	public static int Method01573(int number1423)
	{
		for (int i = 0; i < monoBehaviour047_1.accountData1.Stickers.Count; i++)
		{
			if (CryptoInt.Method00074(monoBehaviour047_1.accountData1.Stickers[i].ID) == number1423)
			{
				return CryptoInt.Method00074(monoBehaviour047_1.accountData1.Stickers[i].Count);
			}
		}
		return 0;
	}

	public static void Method01574(int number1424, Action callback327, Action<string> callback328)
	{
		Class059 class059_1 = new Class059();
		class059_1.callback49 = callback328;
		class059_1.callback50 = callback327;
		JsonObject jsonObject = new JsonObject();
		jsonObject.Add("e", cryptoString1);
		jsonObject.Add("p", MonoBehaviour299.class087_1.text49);
		jsonObject.Add("s", monoBehaviour047_1.accountData1.Session);
		jsonObject.Add("f", 2);
		JsonArray jsonArray = new JsonArray();
		jsonArray.Add(number1424.ToString());
		jsonArray.Add(monoBehaviour047_1.accountData1.ID.ToString());
		jsonObject.Add("d", jsonArray);
		int num = UnityEngine.Random.Range(0, 9);
		string arg = WWW.EscapeURL(Class243.Method04915(jsonObject.ToString(), CryptoString.Method00074(GameSettings.instance.Keys[num]), true));
		string uriString = string.Format(CryptoString.Method00074(monoBehaviour047_1.arrayOfCryptoString1[1]), 9, arg, num);
		new HTTPRequest(new Uri(uriString), class059_1.Method01502).Send();
	}
}
