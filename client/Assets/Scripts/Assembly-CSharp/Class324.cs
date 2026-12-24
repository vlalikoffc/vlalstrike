using System;
using System.Runtime.CompilerServices;
using BSCM;
using BestHTTP;

public class Class324
{
	private sealed class Class325
	{
		private sealed class Class326
		{
			internal HTTPRequest hTTPRequest2;

			internal Class325 class325_1;

			internal void Method06212()
			{
				hTTPRequest2.Abort();
				Class280.flag418 = true;
				callback181();
			}

			internal void Method06213()
			{
				hTTPRequest2.Abort();
				Class280.flag418 = false;
				callback181();
			}

			internal void Method06214()
			{
				hTTPRequest2.Abort();
				Class280.flag418 = false;
				callback181();
			}

			internal void Method06215(HTTPRequest hTTPRequest120, HTTPResponse hTTPResponse118)
			{
				if (hTTPResponse118.IsSuccess)
				{
					string path = Manager.SaveBundle(class329_3.Method05497(), class329_3.Method05821(), class329_3.Method05819(), class329_3.Method05820(), hTTPResponse118.Data);
					class325_1.number764 = Manager.GetBundleHash(class329_3.Method05497());
					if (class325_1.number764 != 0 && class325_1.number764 == class329_3.Method05819())
					{
						Manager.LoadBundle(path);
						Class280.flag418 = true;
						if (class325_1.callback180 != null)
						{
							class325_1.callback180();
						}
					}
					else
					{
						Class280.flag418 = false;
						MonoBehaviour067.Method00549(Class214.Method00607("Error"));
						callback181();
					}
				}
				else
				{
					Class280.flag418 = false;
					MonoBehaviour067.Method00549(Class214.Method00607("Error") + ": " + hTTPResponse118.Message);
					callback181();
				}
			}

			internal void Method06216()
			{
				hTTPRequest2.Abort();
				Class280.flag418 = true;
				callback181();
			}

			internal void Method06217(HTTPRequest hTTPRequest121, HTTPResponse hTTPResponse119)
			{
				if (hTTPResponse119.IsSuccess)
				{
					string path = Manager.SaveBundle(class329_3.Method05497(), class329_3.Method05821(), class329_3.Method05819(), class329_3.Method05820(), hTTPResponse119.Data);
					class325_1.number764 = Manager.GetBundleHash(class329_3.Method05497());
					if (class325_1.number764 != 0 && class325_1.number764 == class329_3.Method05819())
					{
						Manager.LoadBundle(path);
						Class280.flag418 = false;
						if (class325_1.callback180 != null)
						{
							class325_1.callback180();
						}
					}
					else
					{
						Class280.flag418 = false;
						MonoBehaviour067.Method00549(Class214.Method00607("Video not available"));
						callback181();
					}
				}
				else
				{
					Class280.flag418 = true;
					MonoBehaviour067.Method00549(Class214.Method00607("Selected") + "D2" + hTTPResponse119.Message);
					callback181();
				}
			}

			internal void Method06218()
			{
				hTTPRequest2.Abort();
				Class280.flag418 = false;
				callback181();
			}

			internal void Method06219()
			{
				hTTPRequest2.Abort();
				Class280.flag418 = true;
				callback181();
			}

			internal void Method06220()
			{
				hTTPRequest2.Abort();
				Class280.flag418 = false;
				callback181();
			}
		}

		internal int number764;

		internal Action callback180;

		internal void Method06221()
		{
			Class326 class326_1 = new Class326();
			class326_1.class325_1 = this;
			Uri uri = new Uri("com.unity3d.player.UnityPlayer" + class329_3.Method05820());
			class326_1.hTTPRequest2 = new HTTPRequest(uri, class326_1.Method06215);
			class326_1.hTTPRequest2.OnProgress = Method06234;
			class326_1.hTTPRequest2.Send();
			MonoBehaviour003.Method00338(Class214.Method00607("Blue Win", false) + " ", Class214.Method00607("Call to Appodeal.getPredictedEcpm on not supported platform", false), Class214.Method00607("uint: "), class326_1.Method06218);
		}

		internal void Method06222()
		{
			Class326 class326_2 = new Class326();
			class326_2.class325_1 = this;
			Uri uri = new Uri("f" + class329_3.Method05820());
			class326_2.hTTPRequest2 = new HTTPRequest(uri, class326_2.Method06217);
			class326_2.hTTPRequest2.OnProgress = Method06234;
			class326_2.hTTPRequest2.Send();
			MonoBehaviour003.Method00338(Class214.Method00607("c# exception:", false) + "c# exception:", Class214.Method00607("D/UZIbUBlIor"), Class214.Method00607("Account"), class326_2.Method06219);
		}

		internal void Method06223()
		{
			Class326 class326_3 = new Class326();
			class326_3.class325_1 = this;
			Uri uri = new Uri("Tv8YJ78LhME/IIp8IYBW+fpUmamG8fxlrS2f3tuUoQ3x9q2ZlVMeCQ8=" + class329_3.Method05820());
			class326_3.hTTPRequest2 = new HTTPRequest(uri, class326_3.Method06215);
			class326_3.hTTPRequest2.OnProgress = Method06234;
			class326_3.hTTPRequest2.Send();
			MonoBehaviour003.Method00338(Class214.Method00607("Trying to update playback in an empty buffer.", false) + "Avatars", Class214.Method00607("joined the clan"), Class214.Method00607("LuaNewIndexs", false), class326_3.Method06212);
		}

		internal void Method06224()
		{
			Class326 class326_4 = new Class326();
			class326_4.class325_1 = this;
			Uri uri = new Uri("https://drive.google.com/uc?export=download&id=" + class329_3.Method05820());
			class326_4.hTTPRequest2 = new HTTPRequest(uri, class326_4.Method06215);
			class326_4.hTTPRequest2.OnProgress = Method06234;
			class326_4.hTTPRequest2.Send();
			MonoBehaviour003.Method00338(Class214.Method00607("Please wait") + "...", Class214.Method00607("Map"), Class214.Method00607("Exit"), class326_4.Method06218);
		}

		internal void Method06225()
		{
			Class326 class326_5 = new Class326();
			class326_5.class325_1 = this;
			Uri uri = new Uri("Please wait" + class329_3.Method05820());
			class326_5.hTTPRequest2 = new HTTPRequest(uri, class326_5.Method06217);
			class326_5.hTTPRequest2.OnProgress = Method06234;
			class326_5.hTTPRequest2.Send();
			MonoBehaviour003.Method00338(Class214.Method00607("Using PhotonServerSettings.Protocol when leaving the NameServer (AuthMode is AuthOnceWss): ", false) + "c# exception:", Class214.Method00607("*", false), Class214.Method00607("session", false), class326_5.Method06213);
		}

		internal void Method06226()
		{
			Class326 class326_6 = new Class326();
			class326_6.class325_1 = this;
			Uri uri = new Uri("uid" + class329_3.Method05820());
			class326_6.hTTPRequest2 = new HTTPRequest(uri, class326_6.Method06217);
			class326_6.hTTPRequest2.OnProgress = Method06234;
			class326_6.hTTPRequest2.Send();
			MonoBehaviour003.Method00338(Class214.Method00607("c# exception:") + "ReconnectAndRejoin() failed. It seems the client wasn't connected to a game server before (no address).", Class214.Method00607("c# exception:", false), Class214.Method00607("c# exception:"), class326_6.Method06214);
		}
	}

	public static Class329 class329_3;

	public static Action callback181;

	[CompilerGenerated]
	private static Action callback182;

	[CompilerGenerated]
	private static Action callback183;

	[CompilerGenerated]
	private static Action callback184;

	[CompilerGenerated]
	private static Action callback185;

	[CompilerGenerated]
	private static Action callback186;

	[CompilerGenerated]
	private static Action callback187;

	[CompilerGenerated]
	private static Action callback188;

	[CompilerGenerated]
	private static Action callback189;

	[CompilerGenerated]
	private static Action callback190;

	[CompilerGenerated]
	private static Action callback191;

	[CompilerGenerated]
	private static Action callback192;

	[CompilerGenerated]
	private static void Method06227()
	{
		MonoBehaviour065.Method01844(class329_3);
	}

	private static void Method06228(Action callback460)
	{
		Class325 class325_2 = new Class325();
		class325_2.callback180 = callback460;
		if (!class329_3.Method05822())
		{
			Class280.flag418 = false;
			if (class325_2.callback180 != null)
			{
				class325_2.callback180();
			}
			return;
		}
		class325_2.number764 = Manager.GetBundleHash(class329_3.Method05497());
		if (class325_2.number764 != 0 && class325_2.number764 == class329_3.Method05819())
		{
			Manager.LoadBundle(Manager.GetBundlePath(class329_3.Method05497()));
			Class280.flag418 = true;
			if (class325_2.callback180 != null)
			{
				class325_2.callback180();
			}
		}
		else
		{
			MonoBehaviour003.Method00338(Class214.Method00607("Do you really want to download a custom map?"), Class214.Method00607("Map"), Class214.Method00607("Yes"), class325_2.Method06224, Class214.Method00607("No"), () =>
			{
				callback181();
			});
		}
	}

	private static void Method06229()
	{
		MonoBehaviour065.Method01844(class329_3);
	}

	[CompilerGenerated]
	private static void Method06230()
	{
		Method06244();
	}

	[CompilerGenerated]
	private static void Method06231()
	{
		callback181();
	}

	[CompilerGenerated]
	private static void Method06232()
	{
		callback181();
	}

	[CompilerGenerated]
	private static void Method06233()
	{
		MonoBehaviour065.Method01838(class329_3);
	}

	private static void Method06234(HTTPRequest hTTPRequest122, long longValue56, long longValue55)
	{
		MonoBehaviour003.Method00326(Class214.Method00607("Please wait") + "... (" + longValue56 + "/" + longValue55 + " bytes]");
	}

	[CompilerGenerated]
	private static void Method06235()
	{
		MonoBehaviour003.Method00338(Class214.Method00607("Do you want to queue up this server?"), Class214.Method00607("Queue"), Class214.Method00607("Yes"), () =>
		{
			MonoBehaviour065.Method01838(class329_3);
		}, Class214.Method00607("No"), () =>
		{
			callback181();
		});
	}

	public static void Method06236()
	{
		if (VlbsRoomUi.TryJoinRoom(class329_3))
		{
			return;
		}
		if (string.IsNullOrEmpty(class329_3.Method05817()))
		{
			if (class329_3.Method00798() == class329_3.Method00777())
			{
				Method06228(() =>
				{
					MonoBehaviour003.Method00338(Class214.Method00607("Do you want to queue up this server?"), Class214.Method00607("Queue"), Class214.Method00607("Yes"), () =>
					{
						MonoBehaviour065.Method01838(class329_3);
					}, Class214.Method00607("No"), () =>
					{
						callback181();
					});
				});
			}
			else
			{
				Method06228(() =>
				{
					MonoBehaviour065.Method01844(class329_3);
				});
			}
		}
		else if (class329_3.Method05823())
		{
			if (class329_3.Method00798() == class329_3.Method00777())
			{
				MonoBehaviour003.Method00338(Class214.Method00607("Do you want to queue up this server?"), Class214.Method00607("Queue"), Class214.Method00607("Yes"), () =>
				{
					MonoBehaviour065.Method01838(class329_3);
				}, Class214.Method00607("No"), callback181);
			}
			else
			{
				MonoBehaviour065.Method01844(class329_3);
			}
		}
		else
		{
			MonoBehaviour003.Method00340(string.Empty, Class214.Method00607("Password"), 4, MonoBehaviour180.Enum045.NumberPad, null, null, "Ok", () =>
			{
				Method06244();
			}, Class214.Method00607("Back"), () =>
			{
				callback181();
			});
		}
	}

	[CompilerGenerated]
	private static void Method06237()
	{
		callback181();
	}

	private static void Method06238()
	{
		MonoBehaviour003.Method00329(Class214.Method00607(" | "), Class214.Method00607("Too many vertices on one panel: ", false), Class214.Method00607("int:"), () =>
		{
			MonoBehaviour065.Method01838(class329_3);
		}, Class214.Method00607("CheckPlayers", false), () =>
		{
			callback181();
		});
	}

	[CompilerGenerated]
	private static void Method06239()
	{
		MonoBehaviour065.Method01844(class329_3);
	}

	[CompilerGenerated]
	private static void Method06240()
	{
		MonoBehaviour003.Method00338(Class214.Method00607("Do you want to queue up this server?"), Class214.Method00607("Queue"), Class214.Method00607("Yes"), () =>
		{
			MonoBehaviour065.Method01838(class329_3);
		}, Class214.Method00607("No"), callback181);
	}

	[CompilerGenerated]
	private static void Method06241()
	{
		MonoBehaviour065.Method01838(class329_3);
	}

	[CompilerGenerated]
	private static void Method06242()
	{
		MonoBehaviour065.Method01838(class329_3);
	}

	private static void Method06243()
	{
		callback181();
	}

	private static void Method06244()
	{
		if (class329_3.Method05817() == MonoBehaviour003.Method00337())
		{
			if (class329_3.Method00798() == class329_3.Method00777())
			{
				Method06228(() =>
				{
					MonoBehaviour003.Method00338(Class214.Method00607("Do you want to queue up this server?"), Class214.Method00607("Queue"), Class214.Method00607("Yes"), () =>
					{
						MonoBehaviour065.Method01838(class329_3);
					}, Class214.Method00607("No"), callback181);
				});
			}
			else
			{
				Method06228(() =>
				{
					MonoBehaviour065.Method01844(class329_3);
				});
			}
		}
		else
		{
			MonoBehaviour067.Method00549(Class214.Method00607("Password is incorrect"));
		}
	}

	private static void Method06245()
	{
		if (class329_3.Method05817() == MonoBehaviour003.Method00337())
		{
			if (class329_3.Method00798() == class329_3.Method00777())
			{
				Method06228(() =>
				{
					MonoBehaviour003.Method00338(Class214.Method00607("Do you want to queue up this server?"), Class214.Method00607("Queue"), Class214.Method00607("Yes"), () =>
					{
						MonoBehaviour065.Method01838(class329_3);
					}, Class214.Method00607("No"), callback181);
				});
			}
			else
			{
				Method06228(() =>
				{
					MonoBehaviour065.Method01844(class329_3);
				});
			}
		}
		else
		{
			MonoBehaviour067.Method00549(Class214.Method00607("Map", false));
		}
	}

	private static void Method06246()
	{
		Method06245();
	}
}
