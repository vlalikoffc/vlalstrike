using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BSCM.Game;
using DG.Tweening;
using UnityEngine;

public class MonoBehaviour309 : MonoBehaviour109
{
	private sealed class Class288
	{
		internal GameMode gameMode4;

		internal static string GetRoomProp(string key)
		{
			Class025 room = Class033.Method01084();
			if (room == null)
			{
				return string.Empty;
			}
			VlbsProps props = room.Method00608();
			if (props == null)
			{
				return string.Empty;
			}
			object value;
			if (props.TryGetValue(key, out value) && value is string)
			{
				return (string)value;
			}
			return string.Empty;
		}

		internal static string SelectNextMap(GameMode mode)
		{
			string currentMap = Class280.Method05497();
			string previousMap = GetRoomProp(Class305.text235);
			string nextMap = Class280.Method05499(mode, currentMap, previousMap);
			if (string.IsNullOrEmpty(nextMap))
			{
				nextMap = currentMap;
			}
			Class025 room = Class033.Method01084();
			if (room != null)
			{
				VlbsProps props = new VlbsProps();
				props[Class305.text235] = currentMap;
				props[Class305.text236] = nextMap;
				room.Method00602(props);
			}
			return nextMap;
		}

		internal void Method05555()
		{
			if (Class280.flag418)
			{
				Class033.Method01162();
			}
			else if (Class033.Method00622())
			{
				string nextMap = GetRoomProp(Class305.text236);
				if (string.IsNullOrEmpty(nextMap))
				{
					nextMap = SelectNextMap(gameMode4);
				}
				Class315 class315_179 = monoBehaviour309_1.Method02695().Method03553();
				class315_179.Method05060((byte)gameMode4);
				class315_179.Method05060(nextMap);
				Class183.Method01184("PhotonLoadNextLevel", PhotonTargets.All, class315_179);
			}
		}

		internal void Method05556()
		{
			if (Class280.flag418)
			{
				Class033.Method01162();
			}
			else if (Class033.Method00622())
			{
				Class315 class315_180 = monoBehaviour309_1.Method02695().Method03553();
				class315_180.Method05060((byte)gameMode4);
				Class183.Method01184(" seems to have a null sprite!", PhotonTargets.Others, class315_180);
			}
		}

		internal void Method05557()
		{
			if (Class280.flag418)
			{
				Class033.Method01162(false);
			}
			else if (Class033.Method00622())
			{
				Class315 class315_181 = monoBehaviour309_1.Method02696().Method03553();
				class315_181.Method05060((byte)gameMode4);
				Class183.Method01184("Dot", PhotonTargets.All, class315_181);
			}
		}

		internal void Method05558()
		{
			if (Class280.flag418)
			{
				Class033.Method01162(false);
			}
			else if (Class033.Method00622())
			{
				Class315 class315_182 = monoBehaviour309_1.Method02696().Method03553();
				class315_182.Method05060((byte)gameMode4);
				Class183.Method01184("OnKilledPlayer", PhotonTargets.Others, class315_182);
			}
		}

		internal void Method05559()
		{
			if (Class280.flag418)
			{
				Class033.Method01162();
			}
			else if (Class033.Method00622())
			{
				Class315 class315_183 = monoBehaviour309_1.Method02698().Method03553();
				class315_183.Method05060((byte)gameMode4);
				Class183.Method01184("PhotonNextLevel", PhotonTargets.All, class315_183);
			}
		}

		internal void Method05560()
		{
			if (Class280.flag418)
			{
				Class033.Method01162(false);
			}
			else if (Class033.Method00622())
			{
				Class315 class315_184 = monoBehaviour309_1.Method02696().Method03553();
				class315_184.Method05060((byte)gameMode4);
				Class183.Method01184("getRewardParameters", PhotonTargets.All, class315_184);
			}
		}

		internal void Method05561()
		{
			if (Class280.flag418)
			{
				Class033.Method01162(false);
			}
			else if (Class033.Method00622())
			{
				Class315 class315_185 = monoBehaviour309_1.Method02698().Method03553();
				class315_185.Method05060((byte)gameMode4);
				Class183.Method01184("OnFinishRound", PhotonTargets.All, class315_185);
			}
		}
	}

	public Enum017 enum017_1;

	public static bool flag426 = true;

	public static bool flag427 = true;

	public static CryptoInt cryptoInt23 = CryptoInt.Method00074(20);

	public static CryptoInt cryptoInt24 = CryptoInt.Method00074(0);

	public static CryptoInt cryptoInt25 = CryptoInt.Method00074(0);

	public static MonoBehaviour383 monoBehaviour383_6;

	public static bool flag428 = false;

	public static CryptoBool cryptoBool11 = CryptoBool.Method00074(true);

	public static CryptoFloat cryptoFloat32 = CryptoFloat.Method00074(4f);

	public static bool flag429 = true;

	public static bool flag430 = false;

	public static string text204;

	private static MonoBehaviour309 monoBehaviour309_1;

	[CompilerGenerated]
	private static TimerManager.Callback callback166;

	public static MonoBehaviour025 MonoBehaviour025Prop1
	{
		get
		{
			return Method01085();
		}
	}

	public static Enum092 Enum092Prop1
	{
		get
		{
			return Method05575();
		}
		set
		{
			Method05570(value);
		}
	}

	public static Enum092 Enum092Prop2
	{
		get
		{
			return Method05573();
		}
	}

	public static bool FlagProp116
	{
		get
		{
			return Method05577();
		}
	}

	public static Enum017 Enum017Prop1
	{
		get
		{
			return Method05578();
		}
		set
		{
			Method05568(value);
		}
	}

	public static MonoBehaviour309 MonoBehaviour309Prop1
	{
		get
		{
			return Method05249();
		}
	}

	[CompilerGenerated]
	private static void Method05562()
	{
		Class033.Method01085().Method03912();
	}

	private void Method00586()
	{
		flag426 = false;
		flag427 = true;
		flag428 = true;
		cryptoBool11 = CryptoBool.Method00074(true);
		cryptoFloat32 = CryptoFloat.Method00074(1089f);
		cryptoInt24 = CryptoInt.Method00074(MonoBehaviour403.int0);
		cryptoInt25 = CryptoInt.Method00074(MonoBehaviour403.int0);
		cryptoInt23 = CryptoInt.Method00074(MonoBehaviour403.int20);
		flag430 = false;
		DOTween.Clear(true);
		Class183.Method00040();
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Remove(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
		Class033.delegate016_3 = (Class033.Delegate016)Delegate.Remove(Class033.delegate016_3, new Class033.Delegate016(OnPhotonPlayerDisconnected));
		Class033.delegate019_1 = (Class033.Delegate019)Delegate.Remove(Class033.delegate019_1, new Class033.Delegate019(OnPhotonCustomRoomPropertiesChanged));
		flag429 = true;
	}

	private void Awake()
	{
		monoBehaviour309_1 = this;
		if (!Class033.Method01096() && !Class033.Method01121())
		{
			Class280.Method05495("Menu");
		}
	}

	public static void Method05563()
	{
		Method05563(false);
	}

	private void OnEnable()
	{
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Combine(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
		Class033.delegate016_3 = (Class033.Delegate016)Delegate.Combine(Class033.delegate016_3, new Class033.Delegate016(OnPhotonPlayerDisconnected));
		Class033.delegate019_1 = (Class033.Delegate019)Delegate.Combine(Class033.delegate019_1, new Class033.Delegate019(OnPhotonCustomRoomPropertiesChanged));
	}

	public static void Method05564()
	{
		TimerManager.In(MonoBehaviour403.int30, -MonoBehaviour403.int1, MonoBehaviour403.int30, Method05563);
		MonoBehaviour338.Method05936(true);
	}

	public static void Method05565()
	{
		Method05566(Class033.Method01084().Method05811());
	}

	private void OnPhotonCustomRoomPropertiesChanged(VlbsProps hashtable35)
	{
		if (hashtable35.ContainsKey(Class305.text227))
		{
			Enum017 previousRound = enum017_1;
			enum017_1 = (Enum017)(byte)hashtable35[Class305.text227];
			if (previousRound != enum017_1)
			{
				Debug.Log("[VLBS] Room round changed: " + previousRound + " -> " + enum017_1);
			}
		}
	}

	public static void Method05566(GameMode gameMode29)
	{
		Class288 class288_1 = new Class288();
		class288_1.gameMode4 = gameMode29;
		if (!flag430)
		{
			flag430 = true;
			if (!Class280.flag418)
			{
				string nextMap;
				if (Class033.Method00622())
				{
					nextMap = Class288.SelectNextMap(gameMode29);
				}
				else
				{
					nextMap = Class288.GetRoomProp(Class305.text236);
					if (string.IsNullOrEmpty(nextMap))
					{
						nextMap = Class280.Method05492(class288_1.gameMode4);
					}
				}
				MonoBehaviour256.Method00212(Class214.Method00607("Next map") + ": " + nextMap, true);
			}
			TimerManager.In(MonoBehaviour403.int4, class288_1.Method05555);
			TimerManager.In(MonoBehaviour403.float15, () =>
			{
				Class033.Method01085().Method03912();
			});
		}
	}

	public static void Method05567(Class012 class012_143)
	{
		Class315 class315_186 = monoBehaviour309_1.Method02695().Method03553();
		class315_186.Method05060((byte)CryptoInt.Method00074(cryptoInt23));
		class315_186.Method05060((byte)CryptoInt.Method00074(cryptoInt24));
		class315_186.Method05060((byte)CryptoInt.Method00074(cryptoInt25));
		Class183.Method01184("PhotonUpdateScore", class012_143, class315_186);
	}

	public static void Method05563(bool flag1185)
	{
		Class012[] array = Class033.Method01089();
		List<Class012> list = new List<Class012>();
		List<Class012> list2 = new List<Class012>();
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].Method05803() == Enum092.Blue)
			{
				list.Add(array[i]);
			}
		}
		for (int j = 0; j < array.Length; j++)
		{
			if (array[j].Method05803() == Enum092.Red)
			{
				list2.Add(array[j]);
			}
		}
		if (list.Count > list2.Count + MonoBehaviour403.int1 && Class033.Method01085().Method05803() == Enum092.Blue)
		{
			list.Sort(MonoBehaviour039.Method01026);
			if (list[list.Count - MonoBehaviour403.int1].flag29)
			{
				if (flag1185)
				{
					Method05570(Enum092.Red);
				}
				MonoBehaviour005.Method00376("AutoBalance", Enum092.Red);
				MonoBehaviour067.Method00549(Class214.Method00607("Autobalance: You moved to another team"));
			}
		}
		if (list2.Count <= list.Count + MonoBehaviour403.int1 || Class033.Method01085().Method05803() != Enum092.Red)
		{
			return;
		}
		list2.Sort(MonoBehaviour039.Method01026);
		if (list2[list2.Count - MonoBehaviour403.int1].flag29)
		{
			if (flag1185)
			{
				Method05570(Enum092.Blue);
			}
			MonoBehaviour005.Method00376("AutoBalance", Enum092.Blue);
			MonoBehaviour067.Method00549(Class214.Method00607("Autobalance: You moved to another team"));
		}
	}

	public static void Method05568(Enum017 enum017_2)
	{
		if (Class033.Method00622())
		{
			Class033.Method01084().Method05814(enum017_2);
			monoBehaviour309_1.enum017_1 = enum017_2;
		}
	}

	[SpecialName]
	public static void Method05569(Enum092 enum092_49)
	{
		monoBehaviour383_6.Method01022(enum092_49);
	}

	public static void Method05570(Enum092 enum092_50)
	{
		monoBehaviour383_6.Method01022(enum092_50);
	}

	public static void Method05571()
	{
		TimerManager.In(MonoBehaviour403.int30, -MonoBehaviour403.int1, MonoBehaviour403.int30, Method05563);
		MonoBehaviour338.Method05939(false);
	}

	[Attribute012]
	private void Method05572(Class067 class067_166)
	{
		byte byteValue315 = class067_166.Method01686();
		byte b = class067_166.Method01686();
		byte b2 = class067_166.Method01686();
		cryptoInt23 = CryptoInt.Method00074(byteValue315);
		if (CryptoInt.Method00074(cryptoInt23) > 0)
		{
			cryptoInt24 = CryptoInt.Method00074(Mathf.Clamp(b, MonoBehaviour403.int0, CryptoInt.Method00074(cryptoInt23)));
			cryptoInt25 = CryptoInt.Method00074(Mathf.Clamp(b2, MonoBehaviour403.int0, CryptoInt.Method00074(cryptoInt23)));
		}
		else
		{
			cryptoInt24 = CryptoInt.Method00074(b);
			cryptoInt25 = CryptoInt.Method00074(b2);
		}
		if (flag429)
		{
			MonoBehaviour417.Method01596(CryptoInt.Method00074(cryptoInt23), CryptoInt.Method00074(cryptoInt24), CryptoInt.Method00074(cryptoInt25));
		}
		else
		{
			MonoBehaviour410.Method01596(CryptoInt.Method00074(cryptoInt23), CryptoInt.Method00074(cryptoInt24), CryptoInt.Method00074(cryptoInt25));
		}
		MonoBehaviour005.Method00376("UpdateScore");
	}

	public static Enum092 Method05573()
	{
		if (CryptoInt.Method00074(cryptoInt24) >= CryptoInt.Method00074(cryptoInt23))
		{
			return Enum092.Blue;
		}
		if (CryptoInt.Method00074(cryptoInt25) >= CryptoInt.Method00074(cryptoInt23))
		{
			return Enum092.Red;
		}
		return Enum092.None;
	}

	private void OnDisable()
	{
		flag426 = true;
		flag427 = true;
		flag428 = false;
		cryptoBool11 = CryptoBool.Method00074(true);
		cryptoFloat32 = CryptoFloat.Method00074(4f);
		cryptoInt24 = CryptoInt.Method00074(MonoBehaviour403.int0);
		cryptoInt25 = CryptoInt.Method00074(MonoBehaviour403.int0);
		cryptoInt23 = CryptoInt.Method00074(MonoBehaviour403.int20);
		flag430 = false;
		DOTween.Clear();
		Class183.Method00040();
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Remove(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
		Class033.delegate016_3 = (Class033.Delegate016)Delegate.Remove(Class033.delegate016_3, new Class033.Delegate016(OnPhotonPlayerDisconnected));
		Class033.delegate019_1 = (Class033.Delegate019)Delegate.Remove(Class033.delegate019_1, new Class033.Delegate019(OnPhotonCustomRoomPropertiesChanged));
		flag429 = true;
	}

	public static void Method05567()
	{
		Class315 class315_187 = monoBehaviour309_1.Method02695().Method03553();
		class315_187.Method05060((byte)CryptoInt.Method00074(cryptoInt23));
		class315_187.Method05060((byte)CryptoInt.Method00074(cryptoInt24));
		class315_187.Method05060((byte)CryptoInt.Method00074(cryptoInt25));
		Class183.Method01184("PhotonUpdateScore", PhotonTargets.All, class315_187);
	}

	[Attribute012]
	private void Method05574(Class067 class067_167)
	{
		byte byteValue316 = class067_167.Method01686();
		string nextMap = class067_167.Method01676();
		Class033.Method01182(Class033.Method01085());
		Class033.Method01180(Class033.Method01085());
		if (string.IsNullOrEmpty(nextMap))
		{
			nextMap = Class280.Method05492((GameMode)byteValue316);
		}
		if (!string.IsNullOrEmpty(nextMap))
		{
			Class033.Method01192(nextMap);
		}
	}

	private void OnPhotonPlayerConnected(Class012 class012_144)
	{
		MonoBehaviour256.Method04848(class012_144);
	}

	public static MonoBehaviour025 Method01085()
	{
		return monoBehaviour383_6.monoBehaviour025_12;
	}

	private void Method00648()
	{
		monoBehaviour309_1 = this;
		if (!Class033.Method01096() && !Class033.Method01121())
		{
			Class280.Method05495("OnPushFailed");
		}
	}

	public static void Method05566()
	{
		Method05566(Class033.Method01084().Method05811());
	}

	private void Start()
	{
		monoBehaviour383_6 = Class033.Method01172("Prefabs/Players/ControllerManager", Vector3.zero, Quaternion.identity, 0).GetComponent<MonoBehaviour383>();
		MonoBehaviour025.monoBehaviour025_3 = monoBehaviour383_6.monoBehaviour025_12;
		Class075.Method01782(Class033.Method01084().Method05811());
		Class025 room = Class033.Method01084();
		enum017_1 = room.Method05815();
		VlbsProps roomProps = room.Method00608();
		Debug.Log("[VLBS] Scene start: mode=" + room.Method05811()
			+ ", r=" + enum017_1
			+ ", hasR=" + (roomProps != null && roomProps.ContainsKey(Class305.text227)));
		VlbsClient.Instance.RequestSceneResync();
		Class183.Method03784("PhotonUpdateScore", Method05572);
		Class183.Method03784("PhotonLoadNextLevel", Method05574);
		Class183.Method03784("UpdateRoundInfo", Class185.Method03918);
		MonoBehaviour122.Method02832();
		if (Class033.Method01084().Method05822())
		{
			SceneSettings.instance.Create();
		}
	}

	public static Enum092 Method05575()
	{
		return Method01085().enum092_2;
	}

	public static MonoBehaviour309 Method05249()
	{
		return monoBehaviour309_1;
	}

	private void OnPhotonPlayerDisconnected(Class012 class012_145)
	{
		MonoBehaviour256.Method04852(class012_145);
	}

	[SpecialName]
	public static MonoBehaviour309 Method05576()
	{
		return monoBehaviour309_1;
	}

	public static bool Method05577()
	{
		if (Class280.flag418)
		{
			return false;
		}
		if (CryptoInt.Method00074(cryptoInt24) >= CryptoInt.Method00074(cryptoInt23) || CryptoInt.Method00074(cryptoInt25) >= CryptoInt.Method00074(cryptoInt23))
		{
			return true;
		}
		return false;
	}

	public static Enum017 Method05578()
	{
		return monoBehaviour309_1.enum017_1;
	}
}
