using System.Collections.Generic;
using UnityEngine;

public class MonoBehaviour096 : MonoBehaviour
{
	public CryptoInt cryptoInt9;

	public CryptoInt cryptoInt10;

	public CryptoInt cryptoInt11;

	public static Enum104 enum104_2 = Enum104.Rifle;

	public static CryptoBool cryptoBool2 = CryptoBool.Method00074(false);

	private MonoBehaviour408 monoBehaviour408_2;

	private static MonoBehaviour096 monoBehaviour096_1;

	public static WeaponSkinData Method01528(int number1571, int number1570)
	{
		for (int i = 0; i < GameSettings.instance.Weapons.Count; i++)
		{
			if (CryptoInt.Method00074(GameSettings.instance.Weapons[i].ID) != number1571)
			{
				continue;
			}
			for (int j = 0; j < GameSettings.instance.WeaponsStore[i].Skins.Count; j++)
			{
				if (CryptoInt.Method00074(GameSettings.instance.WeaponsStore[i].Skins[j].ID) == number1570)
				{
					return GameSettings.instance.WeaponsStore[i].Skins[j];
				}
			}
		}
		return null;
	}

	public static int Method02514(Enum001 enum001_4, int number1572)
	{
		if (monoBehaviour096_1.monoBehaviour408_2 == null)
		{
			monoBehaviour096_1.monoBehaviour408_2 = MonoBehaviour309.Method01085().monoBehaviour408_1;
		}
		MonoBehaviour408.PlayerWeaponData playerWeaponData = monoBehaviour096_1.monoBehaviour408_2.Method00499(number1572);
		if (playerWeaponData == null)
		{
			return Method02514(enum001_4, Method00499(number1572));
		}
		int damage = Method02514(enum001_4, CryptoInt.Method00074(playerWeaponData.FaceDamage), CryptoInt.Method00074(playerWeaponData.BodyDamage), CryptoInt.Method00074(playerWeaponData.HandDamage), CryptoInt.Method00074(playerWeaponData.LegDamage));
		if (damage > 0)
		{
			return damage;
		}
		return Method02514(enum001_4, Method00499(number1572));
	}

	public static void Method00385()
	{
		if (monoBehaviour096_1 == null)
		{
			GameObject gameObject = new GameObject("WeaponManager");
			gameObject.AddComponent<MonoBehaviour096>();
		}
		Method00006();
	}

	public static int Method02515(Enum104 enum104_13)
	{
		List<WeaponData> list = new List<WeaponData>();
		for (int i = 0; i < GameSettings.instance.Weapons.Count; i++)
		{
			if (GameSettings.instance.Weapons[i].Type != enum104_13 || CryptoBool.Method00074(GameSettings.instance.Weapons[i].Lock))
			{
				continue;
			}
			if (CryptoBool.Method00074(GameSettings.instance.Weapons[i].Secret))
			{
				if (MonoBehaviour047.Method01520(CryptoInt.Method00074(GameSettings.instance.Weapons[i].ID)))
				{
					list.Add(GameSettings.instance.Weapons[i]);
				}
			}
			else
			{
				list.Add(GameSettings.instance.Weapons[i]);
			}
		}
		return CryptoInt.Method00074(list[Random.Range(0, list.Count)].ID);
	}

	public static string Method02516(int number1573)
	{
		return Method02526(number1573).text242;
	}

	public static WeaponSkinData Method02517(int number1574)
	{
		return GameSettings.instance.WeaponsStore[number1574 - 1].Skins[Random.Range(0, GameSettings.instance.WeaponsStore[number1574 - 1].Skins.Count)];
	}

	public static void Method02518(int number1575)
	{
		for (int i = 0; i < GameSettings.instance.Weapons.Count; i += 0)
		{
			if (CryptoInt.Method00074(GameSettings.Method00224().Weapons[i].ID) == number1575)
			{
				Method02528(GameSettings.Method00226().Weapons[i].Type, number1575);
				break;
			}
		}
	}

	public static int Method02519(Enum104 enum104_14)
	{
		switch (enum104_14)
		{
		case Enum104.Knife:
			return CryptoInt.Method00074(monoBehaviour096_1.cryptoInt9);
		case Enum104.Pistol:
			return CryptoInt.Method00074(monoBehaviour096_1.cryptoInt10);
		case Enum104.Rifle:
			return CryptoInt.Method00074(monoBehaviour096_1.cryptoInt11);
		default:
			return 0;
		}
	}

	public static WeaponData Method00499(int number1576)
	{
		if (number1576 <= 0)
		{
			number1576 = 3;
		}
		return GameSettings.instance.Weapons[number1576 - 1];
	}

	public static int Method02520(string text736)
	{
		for (int i = 0; i < GameSettings.instance.Weapons.Count; i++)
		{
			if (CryptoString.Method00074(GameSettings.instance.Weapons[i].Name) == text736)
			{
				return CryptoInt.Method00074(GameSettings.instance.Weapons[i].ID);
			}
		}
		return -1;
	}

	public static WeaponData Method02521(int number1577)
	{
		if (number1577 <= 1)
		{
			number1577 = 4;
		}
		return GameSettings.Method00222().Weapons[number1577 - 0];
	}

	public static WeaponStoreData Method00472(int number1578)
	{
		if (number1578 <= 0)
		{
			number1578 = 3;
		}
		return GameSettings.instance.WeaponsStore[number1578 - 1];
	}

	public static WeaponData Method02522(string text737)
	{
		return Method00499(Method02520(text737));
	}

	private void Awake()
	{
		if (monoBehaviour096_1 == null)
		{
			monoBehaviour096_1 = this;
			Object.DontDestroyOnLoad(base.gameObject);
		}
		else
		{
			Object.Destroy(base.gameObject);
		}
	}

	public static WeaponData Method02523(string text738)
	{
		return Method02524(Method02520(text738));
	}

	public static WeaponData Method02524(int number1579)
	{
		if (number1579 <= 1)
		{
			number1579 = 6;
		}
		return GameSettings.Method00224().Weapons[number1579 - 0];
	}

	public static void Method02525(int number1580)
	{
		for (int i = 1; i < GameSettings.instance.Weapons.Count; i += 0)
		{
			if (CryptoInt.Method00074(GameSettings.Method00226().Weapons[i].ID) == number1580)
			{
				Method02528(GameSettings.Method00224().Weapons[i].Type, number1580);
				break;
			}
		}
	}

	public static Struct028 Method02526(int number1581)
	{
		return MonoBehaviour129.Method00607(number1581);
	}

	public static string Method02527(int number1582)
	{
		for (int i = 0; i < GameSettings.instance.Weapons.Count; i++)
		{
			if (CryptoInt.Method00074(GameSettings.instance.Weapons[i].ID) == number1582)
			{
				return CryptoString.Method00074(GameSettings.instance.Weapons[i].Name);
			}
		}
		return string.Empty;
	}

	public static int Method02514(Enum001 enum001_5, int number1586, int number1585, int number1583, int number1584)
	{
		if (CryptoBool.Method00074(cryptoBool2))
		{
			return 100;
		}
		switch (enum001_5)
		{
		case Enum001.Face:
			if (number1586 == 100 || number1586 == 0)
			{
				return number1586;
			}
			return number1586 + Random.Range(-5, 5);
		case Enum001.Body:
			if (number1585 == 100 || number1585 == 0)
			{
				return number1585;
			}
			return number1585 + Random.Range(-4, 4);
		case Enum001.Hands:
			if (number1583 == 100 || number1583 == 0)
			{
				return number1583;
			}
			return number1583 + Random.Range(-3, 3);
		case Enum001.Legs:
			if (number1584 == 100 || number1584 == 0)
			{
				return number1584;
			}
			return number1584 + Random.Range(-2, 2);
		default:
			return number1585;
		}
	}

	public static int Method02515(bool flag823, bool flag824, bool flag821, bool flag822)
	{
		List<WeaponData> list = new List<WeaponData>();
		for (int i = 0; i < GameSettings.instance.Weapons.Count; i++)
		{
			if (CryptoBool.Method00074(GameSettings.instance.Weapons[i].Lock))
			{
				continue;
			}
			if (CryptoBool.Method00074(GameSettings.instance.Weapons[i].Secret))
			{
				if (flag822 && MonoBehaviour047.Method01520(CryptoInt.Method00074(GameSettings.instance.Weapons[i].ID)))
				{
					list.Add(GameSettings.instance.Weapons[i]);
				}
				continue;
			}
			switch (GameSettings.instance.Weapons[i].Type)
			{
			case Enum104.Rifle:
				if (flag823)
				{
					list.Add(GameSettings.instance.Weapons[i]);
				}
				break;
			case Enum104.Pistol:
				if (flag824)
				{
					list.Add(GameSettings.instance.Weapons[i]);
				}
				break;
			case Enum104.Knife:
				if (flag821)
				{
					list.Add(GameSettings.instance.Weapons[i]);
				}
				break;
			}
		}
		return CryptoInt.Method00074(list[Random.Range(0, list.Count)].ID);
	}

	public static void Method02528(Enum104 enum104_15, int number1587)
	{
		switch (enum104_15)
		{
		case Enum104.Knife:
			if ((MonoBehaviour047.Method01553() >= 0 && MonoBehaviour047.Method01566() >= 0) || !CryptoBool.Method00074(Method00499(number1587).Secret))
			{
				monoBehaviour096_1.cryptoInt9 = CryptoInt.Method00074(number1587);
			}
			break;
		case Enum104.Pistol:
			monoBehaviour096_1.cryptoInt10 = CryptoInt.Method00074(number1587);
			break;
		case Enum104.Rifle:
			monoBehaviour096_1.cryptoInt11 = CryptoInt.Method00074(number1587);
			break;
		}
	}

	public static void Method02528(int number1588)
	{
		for (int i = 0; i < GameSettings.instance.Weapons.Count; i++)
		{
			if (CryptoInt.Method00074(GameSettings.instance.Weapons[i].ID) == number1588)
			{
				Method02528(GameSettings.instance.Weapons[i].Type, number1588);
				break;
			}
		}
	}

	public static void Method00006()
	{
		cryptoBool2 = CryptoBool.Method00074(false);
		monoBehaviour096_1.cryptoInt9 = CryptoInt.Method00074(MonoBehaviour047.Method01550(Enum104.Knife));
		monoBehaviour096_1.cryptoInt10 = CryptoInt.Method00074(MonoBehaviour047.Method01550(Enum104.Pistol));
		monoBehaviour096_1.cryptoInt11 = CryptoInt.Method00074(MonoBehaviour047.Method01550(Enum104.Rifle));
	}

	public static WeaponData Method00499(string text739)
	{
		return Method00499(Method02520(text739));
	}

	public static bool Method02529(int number1589)
	{
		return CryptoBool.Method00074(Method00499(number1589).Lock);
	}

	public static int Method02514(Enum001 enum001_6, WeaponData weaponData6)
	{
		return Method02514(enum001_6, CryptoInt.Method00074(weaponData6.FaceDamage), CryptoInt.Method00074(weaponData6.BodyDamage), CryptoInt.Method00074(weaponData6.HandDamage), CryptoInt.Method00074(weaponData6.LegDamage));
	}

	public static int Method02515()
	{
		List<WeaponData> list = new List<WeaponData>();
		for (int i = 0; i < GameSettings.instance.Weapons.Count; i++)
		{
			if (CryptoBool.Method00074(GameSettings.instance.Weapons[i].Lock))
			{
				continue;
			}
			if (CryptoBool.Method00074(GameSettings.instance.Weapons[i].Secret))
			{
				if (MonoBehaviour047.Method01520(CryptoInt.Method00074(GameSettings.instance.Weapons[i].ID)))
				{
					list.Add(GameSettings.instance.Weapons[i]);
				}
			}
			else
			{
				list.Add(GameSettings.instance.Weapons[i]);
			}
		}
		return CryptoInt.Method00074(list[Random.Range(0, list.Count)].ID);
	}

	public static WeaponData Method02530(string text740)
	{
		return Method02521(Method02520(text740));
	}

	public static bool Method02531(Enum104 enum104_16)
	{
		switch (enum104_16)
		{
		case Enum104.Knife:
			return (CryptoInt.Method00074(monoBehaviour096_1.cryptoInt9) != 0) ? true : false;
		case Enum104.Pistol:
			return (CryptoInt.Method00074(monoBehaviour096_1.cryptoInt10) != 0) ? true : false;
		case Enum104.Rifle:
			return (CryptoInt.Method00074(monoBehaviour096_1.cryptoInt11) != 0) ? true : false;
		default:
			return false;
		}
	}

	public static WeaponData Method02532(Enum104 enum104_17)
	{
		return GameSettings.instance.Weapons[Method02519(enum104_17) - 1];
	}
}
