using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BSCM;
using FreeJSON;
using UnityEngine;

public class MonoBehaviour065 : MonoBehaviour
{
	private static string text47;

	private static bool flag132;

	private static Class329 class329_2;

	public static Action callback62;

	[CompilerGenerated]
	private static TimerManager.Callback callback63;

	[CompilerGenerated]
	private static Dictionary<string, int> dictionary44;

	[CompilerGenerated]
	private static Action callback64;

	[CompilerGenerated]
	private static TimerManager.Callback callback65;

	public static string TextProp17
	{
		get
		{
			return Method01836();
		}
		set
		{
			Method01846(value);
		}
	}

	[CompilerGenerated]
	private static void Method01835()
	{
		if (class329_2 == null)
		{
			TimerManager.Cancel(Class243.Method04914("fuQZILU2iYIqNw=="));
			return;
		}
		Class329[] array = Class033.Method01164();
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].Method00771() == class329_2.Method00771())
			{
				if (array[i].Method00798() != array[i].Method00777())
				{
					TimerManager.Cancel(Class243.Method04914("fuQZILU2iYIqNw=="));
					Method01844(class329_2);
				}
				break;
			}
		}
	}

	private void OnPhotonCreateRoomFailed(short shortValue14, string text642)
	{
		MonoBehaviour003.Method00331(Class243.Method04914("bOMZNKQHs4o9M51j"));
		if (shortValue14 == 32766)
		{
			MonoBehaviour067.Method00549(Class214.Method00607(Class243.Method04914("fPQOI7UQwJgmMZAxPJtM47VU1oWgkthajBe99ePmlzDHyZap")));
			return;
		}
		MonoBehaviour067.Method00549(Class243.Method04914("auMOOqJCo4ArIMIx") + shortValue14 + Class243.Method04914("D9wZJqMDh4p1ZQ==") + text642);
	}

	public static string Method01836()
	{
		return Class236.Method00133(Class243.Method04914("ffQbPL8M"), Class243.Method04914("bfQPIQ=="));
	}

	private void OnEnable()
	{
		Class033.delegate015_1 = (Class033.Delegate015)Delegate.Combine(Class033.delegate015_1, new Class033.Delegate015(OnConnectedToPhoton));
		Class033.delegate015_6 = (Class033.Delegate015)Delegate.Combine(Class033.delegate015_6, new Class033.Delegate015(OnDisconnectedFromPhoton));
		Class033.delegate021_2 = (Class033.Delegate021)Delegate.Combine(Class033.delegate021_2, new Class033.Delegate021(OnConnectionFail));
		Class033.delegate015_8 = (Class033.Delegate015)Delegate.Combine(Class033.delegate015_8, new Class033.Delegate015(OnJoinedRoom));
		Class033.delegate018_2 = (Class033.Delegate018)Delegate.Combine(Class033.delegate018_2, new Class033.Delegate018(OnPhotonJoinRoomFailed));
		Class033.delegate018_1 = (Class033.Delegate018)Delegate.Combine(Class033.delegate018_1, new Class033.Delegate018(OnPhotonCreateRoomFailed));
	}

	private void Method01837(short shortValue15, string text643)
	{
		Class324.callback181();
		if (text643 == Class243.Method04914("22-"))
		{
			MonoBehaviour067.Method00549(Class214.Method00607(Class243.Method04914("Warning: The 'Default' state cannot be disabled.")));
			return;
		}
		object[] array = new object[8];
		array[1] = Class243.Method04914("\n\tno such file '{0}' in CustomLoaders!");
		array[1] = shortValue15;
		array[8] = Class243.Method04914("Plane");
		array[6] = text643;
		MonoBehaviour067.Method00549(string.Concat(array));
	}



	public void CreateServerOffline(string map)
	{
		if (!MonoBehaviour047.flag119)
		{
			MonoBehaviour067.Method00549(Class214.Method00607(Class243.Method04914("bP4SO7UBlIYgK9hwK5BK5ftO")));
			return;
		}
		if (Class033.Method01076())
		{
			Class033.Method01152();
		}
		MonoBehaviour003.Method00327(Class214.Method00607(Class243.Method04914("Y/4dMbkMhw==")) + Class243.Method04914("Ab9S"));
		text47 = map;
		Class033.Method01097(true);
		Class280.flag418 = false;
		Class033.Method01154(map);
	}

	public void SelectRegion(string region)
	{
		if (!(Method01836() == region))
		{
			Method01846(region);
			flag132 = true;
			MonoBehaviour224.Method04413();
			if (Class033.Method01076())
			{
				Class033.Method01152();
			}
		}
	}

	private void Start()
	{
		Class033.Method01099(true);
		Class033.Method01097(false);
		Class033.flag100 = true;
	}

	private void OnDisconnectedFromPhoton()
	{
		MonoBehaviour003.Method00331(Class243.Method04914("YvQSIA=="));
	}

	private void OnJoinedRoom()
	{
		Class075.Method00040();
		Class075.Method01782(Class033.Method01084().Method05811());
		string map = ResolveJoinMap();
		if (Class033.Method01096())
		{
			Class280.Method05495(map);
			return;
		}
		Class033.Method01116(false);
		Class033.Method01192(map);
	}

	private static string ResolveJoinMap()
	{
		Class025 room = Class033.Method01084();
		string map = room != null ? room.Method05497() : string.Empty;
		return string.IsNullOrEmpty(map) ? text47 : map;
	}

	public static void Method01838(Class329 class329_19)
	{
		class329_2 = class329_19;
		MonoBehaviour003.Method00338(Class214.Method00607(Class243.Method04914("f/0ZNKMHwJguLIw=")) + Class243.Method04914("Ab9S"), Class214.Method00607(Class243.Method04914("fuQZILU=")), Class214.Method00607(Class243.Method04914("aukVIQ==")), () =>
		{
			class329_2 = null;
			TimerManager.Cancel(Class243.Method04914("fuQZILU2iYIqNw=="));
			Class324.callback181();
		});
		TimerManager.In(Class243.Method04914("fuQZILU2iYIqNw=="), 1f, -1, 1f, () =>
		{
			if (class329_2 == null)
			{
				TimerManager.Cancel(Class243.Method04914("fuQZILU2iYIqNw=="));
			}
			else
			{
				Class329[] array = Class033.Method01164();
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i].Method00771() == class329_2.Method00771())
					{
						if (array[i].Method00798() != array[i].Method00777())
						{
							TimerManager.Cancel(Class243.Method04914("fuQZILU2iYIqNw=="));
							Method01844(class329_2);
						}
						break;
					}
				}
			}
		});
	}

	private void OnDisable()
	{
		Class033.delegate015_1 = (Class033.Delegate015)Delegate.Remove(Class033.delegate015_1, new Class033.Delegate015(OnConnectedToPhoton));
		Class033.delegate015_6 = (Class033.Delegate015)Delegate.Remove(Class033.delegate015_6, new Class033.Delegate015(OnDisconnectedFromPhoton));
		Class033.delegate021_2 = (Class033.Delegate021)Delegate.Remove(Class033.delegate021_2, new Class033.Delegate021(OnConnectionFail));
		Class033.delegate015_8 = (Class033.Delegate015)Delegate.Remove(Class033.delegate015_8, new Class033.Delegate015(OnJoinedRoom));
		Class033.delegate018_2 = (Class033.Delegate018)Delegate.Remove(Class033.delegate018_2, new Class033.Delegate018(OnPhotonJoinRoomFailed));
		Class033.delegate018_1 = (Class033.Delegate018)Delegate.Remove(Class033.delegate018_1, new Class033.Delegate018(OnPhotonCreateRoomFailed));
	}

	private void OnFailedToConnectToPhoton(DisconnectCause disconnectCause4)
	{
		TimerManager.Cancel(Class243.Method04914("f/kTIb8Mo4AhK51yPJZB"));
		MonoBehaviour067.Method00549(Class243.Method04914("afAVObUG2s8=") + disconnectCause4);
	}

	[SpecialName]
	public static void Method01839(string text644)
	{
		Class236.Method01290(Class243.Method04914(", "), text644);
	}

	[SpecialName]
	public static void Method01840(string text645)
	{
		Class236.Method01290(Class243.Method04914("DecalInfo.Get"), text645);
	}

	private void Method01841(string text646)
	{
		TimerManager.Cancel(Class243.Method04914("Get Friends Name Error: "));
		if (text646.Contains(Class243.Method04914("invalid arguments to right hand of / operator, need UnityEngine.Vector3!")))
		{
			MonoBehaviour067.Method00549(Class243.Method04914("c# exception:"));
			return;
		}
		string text = text646;
		if (text != null)
		{
			if (dictionary44 == null)
			{
				Dictionary<string, int> dictionary = new Dictionary<string, int>(6);
				dictionary.Add(Class243.Method04914("m"), 0);
				dictionary.Add(Class243.Method04914("print"), 1);
				dictionary.Add(Class243.Method04914("[ACTk] WallHack Detector: was started without any callbacks. Please configure Detection Event in the inspector, or pass the callback Action to the StartDetection method."), 1);
				dictionary44 = dictionary;
			}
			int value;
			if (dictionary44.TryGetValue(text, out value))
			{
				if (value != 0)
				{
					if (value == 0)
					{
						text646 = Class214.Method00607(Class243.Method04914("Add random value"));
					}
				}
				else
				{
					text646 = Class214.Method00607(Class243.Method04914("L"));
					MonoBehaviour047.flag119 = false;
				}
			}
		}
		MonoBehaviour067.Method00549(Class243.Method04914("Y") + text646);
	}

	public static void Method01842()
	{
		if (!MonoBehaviour047.flag119)
		{
			MonoBehaviour067.Method00549(Class214.Method00607(Class243.Method04914("bP4SO7UBlIYgK9hwK5BK5ftO")));
			return;
		}
		if (Class033.Method01076() && !flag132)
		{
			callback62();
			return;
		}
		if (Class033.Method01076())
		{
			Class033.Method01152();
		}
		MonoBehaviour003.Method00327(Class214.Method00607(Class243.Method04914("bP4SO7UBlIYhIthlJ9NR+PAaxY2i29ZY")) + Class243.Method04914("Ab9S"));
		Class033.Method01140(string.Empty);
		flag132 = false;
	}

	[CompilerGenerated]
	private static void Method01843()
	{
		class329_2 = null;
		TimerManager.Cancel(Class243.Method04914("fuQZILU2iYIqNw=="));
		Class324.callback181();
	}

	public static void Method01844(Class329 class329_20)
	{
		if (VlbsRoomUi.TryJoinRoom(class329_20))
		{
			return;
		}
		if (!MonoBehaviour047.flag119)
		{
			MonoBehaviour067.Method00549(Class214.Method00607(Class243.Method04914("bP4SO7UBlIYgK9hwK5BK5ftO")));
			return;
		}
		if (class329_2 == null)
		{
			MonoBehaviour003.Method00327(Class214.Method00607(Class243.Method04914("bP4SO7UBlIYhIg==")) + Class243.Method04914("Ab9S"));
			MonoBehaviour379.Method01031().Method04259(Class243.Method04914("Zf4VO/AxhZ05IIo="), class329_20.Method05811().ToString(), class329_20.Method05497());
		}
		Class033.Method01085().Method05806(CryptoInt2.Method00074(MonoBehaviour047.monoBehaviour047_1.accountData1.ID));
		Class033.Method01085().Method03912();
		text47 = class329_20.Method05497();
		Class033.Method01155(class329_20.Method00771());
	}

	public static void Method01845(string text647, GameMode gameMode8)
	{
		if (!MonoBehaviour047.flag119)
		{
			MonoBehaviour067.Method00549(Class214.Method00607(Class243.Method04914("bP4SO7UBlIYgK9hwK5BK5ftO")));
			return;
		}
		if (Class033.Method01076())
		{
			Class033.Method01152();
		}
		MonoBehaviour003.Method00327(Class214.Method00607(Class243.Method04914("Y/4dMbkMhw==")) + Class243.Method04914("Ab9S"));
		VlbsProps hashtable47 = Class033.Method01084().Method05816(string.Empty, gameMode8, false);
		Class321 class321_10 = new Class321();
		class321_10.byteValue166 = 1;
		class321_10.Method00806(false);
		class321_10.Method00804(false);
		class321_10.hashtable5 = hashtable47;
		text47 = text647;
		Class033.Method01097(true);
		Class280.flag418 = true;
		Class033.Method01154(text647, class321_10, null);
	}



	public static void Method01846(string text649)
	{
		Class236.Method01290(Class243.Method04914("ffQbPL8M"), text649);
	}

	public static void Method01847(string text650, GameMode gameMode9)
	{
		if (!MonoBehaviour047.flag119)
		{
			MonoBehaviour067.Method00549(Class214.Method00607(Class243.Method04914(": "), false));
			return;
		}
		if (Class033.Method01076())
		{
			Class033.Method01152();
		}
		MonoBehaviour003.Method00328(Class214.Method00607(Class243.Method04914("Item")) + Class243.Method04914("Japan"));
		VlbsProps hashtable48 = Class033.Method01084().Method05816(string.Empty, gameMode9, false);
		Class321 class321_11 = new Class321();
		class321_11.byteValue166 = 1;
		class321_11.Method00806(true);
		class321_11.Method00804(false);
		class321_11.hashtable5 = hashtable48;
		text47 = text650;
		Class033.Method01097(false);
		Class280.flag418 = false;
		Class033.Method01154(text650, class321_11, null);
	}

	public static void Method01848(string text652, string text651, GameMode gameMode10, string text653, int number1480, bool flag784)
	{
		if (VlbsRoomUi.IsConnected)
		{
			VlbsRoomUi.CreateRoom(text652, text651, (byte)gameMode10, text653, number1480, flag784);
			return;
		}
		if (!MonoBehaviour047.flag119)
		{
			MonoBehaviour067.Method00549(Class214.Method00607(Class243.Method04914("bP4SO7UBlIYgK9hwK5BK5ftO")));
			return;
		}
		MonoBehaviour003.Method00327(Class214.Method00607(Class243.Method04914("bOMZNKQLjohvFp1jPpZX")) + Class243.Method04914("Ab9S"));
		Class033.Method01085().Method05806(CryptoInt2.Method00074(MonoBehaviour047.monoBehaviour047_1.accountData1.ID));
		Class033.Method01085().Method03912();
		number1480 = ((!(text651 == Class243.Method04914("GqEoJ7ESkw=="))) ? Mathf.Clamp(number1480, 4, 12) : Mathf.Clamp(number1480, 4, 32));
		text47 = text651;
		VlbsProps hashtable = Class033.Method01084().Method05816(text653, gameMode10, false);
		if (gameMode10 == GameMode.Only)
		{
			hashtable[Class305.text226] = (byte)MonoBehaviour352.Method05813();
		}
		if (flag784)
		{
			hashtable[Class305.text233] = Manager.hash;
			hashtable[Class305.text234] = Manager.bundleUrl;
			hashtable[Class305.text232] = Manager.modes;
		}
		Class321 class321_12 = new Class321();
		class321_12.byteValue166 = (byte)number1480;
		class321_12.Method00806(true);
		class321_12.Method00804(true);
		class321_12.Method06146(true);
		class321_12.hashtable5 = hashtable;
		if (flag784)
		{
			class321_12.arrayOfText16 = new string[6]
			{
				Class305.text228,
				Class305.text229,
				Class305.text225,
				Class305.text233,
				Class305.text234,
				Class305.text232
			};
		}
		else if (gameMode10 == GameMode.Only)
		{
			class321_12.arrayOfText16 = new string[4]
			{
				Class305.text228,
				Class305.text229,
				Class305.text225,
				Class305.text226
			};
		}
		else
		{
			class321_12.arrayOfText16 = new string[3]
			{
				Class305.text228,
				Class305.text229,
				Class305.text225
			};
		}
		Class280.flag418 = flag784;
		Class033.Method01154(text652, class321_12, null);
		MonoBehaviour379.Method01031().Method04259((!flag784) ? Class243.Method04914("bOMZNKQHwLwqN450Og==") : Class243.Method04914("bOMZNKQHwKw6Nox+JdN29edM0po="), gameMode10.ToString(), text47);
	}

	private void Method01849()
	{
		Class075.Method00040();
		Class075.Method01782(Class033.Method01084().Method05811());
		string map = ResolveJoinMap();
		if (Class033.Method01096())
		{
			Class280.Method05495(map);
			return;
		}
		Class033.Method01116(false);
		Class033.Method01192(map);
	}

	private void OnConnectedToPhoton()
	{
		if (Class033.Method01076())
		{
			MonoBehaviour224.Method04413();
			Class033.Method01085().Method05804(MonoBehaviour047.Method01572());
			Class033.Method01085().Method05805(MonoBehaviour047.Method01539());
			Class033.Method01085().Method05808(MonoBehaviour047.monoBehaviour047_1.accountData1.AvatarUrl);
			TimerManager.In(Class243.Method04914("f/kTIb8Mo4AhK51yPJZB"), 1.5f, () =>
			{
				callback62();
			});
		}
	}

	[CompilerGenerated]
	private static void Method01850()
	{
		callback62();
	}

	private static void Method01851()
	{
		callback62();
	}

	private void OnPhotonJoinRoomFailed(short shortValue16, string text654)
	{
		Class324.callback181();
		if (text654 == Class243.Method04914("aPARMPAElYMj"))
		{
			MonoBehaviour067.Method00549(Class214.Method00607(Class243.Method04914("e/kZdaMHkpkqN9h4O9ND5flW")));
			return;
		}
		MonoBehaviour067.Method00549(Class243.Method04914("auMOOqJCo4ArIMIx") + shortValue16 + Class243.Method04914("D9wZJqMDh4p1ZQ==") + text654);
	}

	private void OnConnectionFail(DisconnectCause disconnectCause5)
	{
		TimerManager.Cancel(Class243.Method04914("f/kTIb8Mo4AhK51yPJZB"));
		MonoBehaviour067.Method00549(Class243.Method04914("afAVOepC") + disconnectCause5);
	}

	public static void Method01852(string text656, string text655, GameMode gameMode11)
	{
		if (!MonoBehaviour047.flag119)
		{
			MonoBehaviour067.Method00549(Class214.Method00607(Class243.Method04914("bP4SO7UBlIYgK9hwK5BK5ftO")));
			return;
		}
		MonoBehaviour003.Method00327(Class214.Method00607(Class243.Method04914("bP4SO7UBlIYhIg==")) + Class243.Method04914("Ab9S"));
		Class033.Method01085().Method05806(CryptoInt2.Method00074(MonoBehaviour047.monoBehaviour047_1.accountData1.ID));
		Class033.Method01085().Method03912();
		text47 = text655;
		VlbsProps hashtable = Class033.Method01084().Method05816(Class243.Method04914("QPca"), gameMode11, true);
		hashtable[Class305.text231] = (byte)MonoBehaviour047.Method01572();
		Class321 class321_13 = new Class321();
		class321_13.byteValue166 = 12;
		class321_13.Method00806(true);
		class321_13.Method00804(true);
		class321_13.Method06146(true);
		class321_13.hashtable5 = hashtable;
		class321_13.arrayOfText16 = new string[5]
		{
			Class305.text228,
			Class305.text229,
			Class305.text225,
			Class305.text230,
			Class305.text231
		};
		Class033.Method01154(text656, class321_13, null);
		MonoBehaviour379.Method01031().Method04259(Class243.Method04914("bOMZNKQHwKApI5FyIZJJsMZfxZ6gwA=="), gameMode11.ToString(), text47);
	}
}
