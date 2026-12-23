using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour011 : MonoBehaviour109
{
	public enum Enum002
	{
		Weapon = 0,
		Skins = 1,
		Stickers = 2
	}

	[Serializable]
	public class WeaponInfo
	{
		public GameObject panel;

		public MonoBehaviour419 nameLabel;

		public MonoBehaviour419 damageLabel;

		public MonoBehaviour186 damageProgressBar;

		public MonoBehaviour419 fireRateLabel;

		public MonoBehaviour186 fireRateProgressBar;

		public MonoBehaviour419 accuracyLabel;

		public MonoBehaviour186 accuracyProgressBar;

		public MonoBehaviour419 ammoLabel;

		public MonoBehaviour186 ammoProgressBar;

		public MonoBehaviour419 maxAmmoLabel;

		public MonoBehaviour186 maxAmmoProgressBar;

		public MonoBehaviour419 mobilityLabel;

		public MonoBehaviour186 mobilityProgressBar;

		[Space(10f)]
		public float maxDamage = 200f;

		public float maxFireRate = 100f;

		public float maxAccuracy = 100f;

		public float maxAmmo = 100f;

		public float maxMaxAmmo = 500f;

		public float maxMobility = 100f;
	}

	[Header("Weapon Info")]
	public WeaponInfo weaponInfo1;

	[Header("Weapon Panel")]
	public MonoBehaviour301 monoBehaviour301_1;

	public MonoBehaviour301[] arrayOfMonoBehaviour301_1;

	public MonoBehaviour419 monoBehaviour419_14;

	public MonoBehaviour419 monoBehaviour419_15;

	public MonoBehaviour250 monoBehaviour250_1;

	public MonoBehaviour183 monoBehaviour183_2;

	public MonoBehaviour419 monoBehaviour419_16;

	private List<string> listOfText1 = new List<string>();

	private int number31;

	private int number32;

	private Enum104 enum104_1;

	private WeaponData weaponData1;

	private WeaponStoreData weaponStoreData1;

	[Header("Weapon Skin")]
	public Color color1 = new Color(255f, 255f, 255f, 255f);

	public Color color3 = new Color(33f, 153f, 255f, 255f);

	public Color color4 = new Color(255f, 57f, 57f, 255f);

	public Color color5 = new Color(255f, 32f, 147f, 255f);

	public MonoBehaviour419 monoBehaviour419_17;

	public MonoBehaviour419 monoBehaviour419_18;

	public MonoBehaviour419 monoBehaviour419_19;

	public MonoBehaviour419 monoBehaviour419_20;

	public GameObject gameObject9;

	public MonoBehaviour419 monoBehaviour419_21;

	[Header("Weapon Stickers")]
	public MonoBehaviour250 monoBehaviour250_2;

	public BoxCollider collider2;

	public MonoBehaviour095 monoBehaviour095_1;

	public MonoBehaviour183 monoBehaviour183_3;

	public List<MonoBehaviour183> listOfMonoBehaviour183_1 = new List<MonoBehaviour183>();

	public List<MonoBehaviour183> listOfMonoBehaviour183_2 = new List<MonoBehaviour183>();

	private int number33 = 1;

	public MonoBehaviour419 monoBehaviour419_22;

	public MonoBehaviour301 monoBehaviour301_2;

	public MonoBehaviour301 monoBehaviour301_3;

	public MonoBehaviour183 monoBehaviour183_4;

	private int number34;

	private int[] arrayOfNumber1;

	private int number35;

	[Header("Others")]
	public GameObject gameObject10;

	public GameObject gameObject11;

	public GameObject gameObject12;

	public MonoBehaviour183 monoBehaviour183_5;

	public GameObject gameObject13;

	public Texture2D texture1;

	public Texture2D texture3;

	private Enum002 enum002_1;

	private bool flag26;

	[CompilerGenerated]
	private static Action callback6;

	[CompilerGenerated]
	private static Action callback7;

	[CompilerGenerated]
	private static Action callback8;

	[CompilerGenerated]
	private static Action<string> callback9;

	[CompilerGenerated]
	private static Action<string> callback10;

	[CompilerGenerated]
	private static Action<string> callback11;

	private void Method00470()
	{
		if (weaponData1.Type == Enum104.Knife || !CryptoBool.Method00074(weaponData1.CanFire))
		{
			weaponInfo1.fireRateLabel.Method03820("-");
			weaponInfo1.fireRateProgressBar.Method00577(0f);
		}
		else
		{
			int num = Mathf.FloorToInt(100f - CryptoFloat.Method00074(weaponData1.FireRate) * 100f / 1.5f);
			weaponInfo1.fireRateLabel.Method03820(num.ToString());
			weaponInfo1.fireRateProgressBar.Method00577((float)num / weaponInfo1.maxFireRate);
		}
	}

	[CompilerGenerated]
	private static void Method00471(string text446)
	{
		MonoBehaviour003.Method00336(false);
		MonoBehaviour067.Method00549(text446);
	}

	public void LastStickerPos()
	{
		number33--;
		if (number33 <= 0)
		{
			number33 = number34;
		}
		Method00481();
	}

	private void Method00472()
	{
		for (int i = 0; i < GameSettings.instance.Weapons.Count; i++)
		{
			if (CryptoString.Method00074(GameSettings.instance.Weapons[i].Name) == listOfText1[number31])
			{
				weaponStoreData1 = GameSettings.instance.WeaponsStore[i];
				break;
			}
		}
	}

	private void Method00473()
	{
		if (weaponData1.Type == Enum104.Knife || !CryptoBool.Method00074(weaponData1.CanFire))
		{
			weaponInfo1.accuracyLabel.Method03820("-");
			weaponInfo1.accuracyProgressBar.Method00577(0f);
		}
		else
		{
			int num = Mathf.FloorToInt(100f - CryptoFloat.Method00074(weaponData1.FireAccuracy) - CryptoFloat.Method00074(weaponData1.Accuracy));
			weaponInfo1.accuracyLabel.Method03820(num.ToString());
			weaponInfo1.accuracyProgressBar.Method00577((float)num / weaponInfo1.maxAccuracy);
		}
	}

	public void ShowSkinPanel()
	{
		if (enum002_1 == Enum002.Weapon)
		{
			enum002_1 = Enum002.Skins;
			gameObject10.SetActive(false);
			gameObject11.SetActive(true);
		}
	}

	public void BuyWeapon()
	{
		if (!MonoBehaviour047.flag119)
		{
			MonoBehaviour067.Method00549(Class214.Method00607("Connection account"));
			return;
		}
		int num = ((weaponStoreData1.Currency != Enum005.Gold) ? MonoBehaviour047.Method01566() : MonoBehaviour047.Method01553());
		if (CryptoInt.Method00074(weaponStoreData1.Price) > num)
		{
			gameObject13.SetActive(true);
			MonoBehaviour067.Method00549(Class214.Method00607("Not enough money"));
			return;
		}
		MonoBehaviour003.Method00338(Class214.Method00607("Do you really want to buy?"), Class214.Method00607("Weapon"), Class214.Method00607("Yes"), () =>
		{
			MonoBehaviour003.Method00331();
			MonoBehaviour003.Method00336(true, Class214.Method00607("Please wait"));
			MonoBehaviour047.Method01563(CryptoInt.Method00074(weaponData1.ID), () =>
			{
				MonoBehaviour003.Method00336(false);
				RequestSelectWeapon();
			}, (string text1381) =>
			{
				MonoBehaviour003.Method00336(false);
				MonoBehaviour067.Method00549(text1381);
			});
		}, Class214.Method00607("No"), () =>
		{
			MonoBehaviour003.Method00331();
		});
	}

	private void Method00474()
	{
		AccountWeaponStickers accountWeaponStickers8 = MonoBehaviour047.Method01534(CryptoInt.Method00074(weaponData1.ID), CryptoInt.Method00074(weaponStoreData1.Skins[number32].ID));
		MonoBehaviour297.Method01568(accountWeaponStickers8);
	}

	public void SetSticker()
	{
		if (enum002_1 != Enum002.Stickers || MonoBehaviour047.Method01553() < 0 || MonoBehaviour047.Method01566() < 0)
		{
			return;
		}
		MonoBehaviour003.Method00338(Class214.Method00607("Do you really want to stick a sticker?"), Class214.Method00607("Stickers"), Class214.Method00607("Yes"), () =>
		{
			MonoBehaviour003.Method00331();
			MonoBehaviour003.Method00336(true, Class214.Method00607("Please wait"));
			MonoBehaviour047.Method01558(CryptoInt.Method00074(weaponData1.ID), CryptoInt.Method00074(weaponStoreData1.Skins[number32].ID), arrayOfNumber1[number35], number33, () =>
			{
				MonoBehaviour003.Method00336(false);
				arrayOfNumber1 = MonoBehaviour047.Method01541();
				number35 = 0;
				Method00481();
				Method00489();
			}, (string text1381) =>
			{
				MonoBehaviour003.Method00336(false);
				MonoBehaviour067.Method00549(text1381);
			});
		}, Class214.Method00607("No"), () =>
		{
			MonoBehaviour003.Method00331();
		});
	}

	private void Method00475()
	{
		weaponInfo1.nameLabel.Method03820(CryptoString.Method00074(weaponData1.Name));
		Method00486();
		Method00470();
		Method00473();
		Method00488();
		Method00500();
		Method00505();
	}

	public void NextWeapon()
	{
		if (enum002_1 == Enum002.Weapon)
		{
			number31++;
			if (number31 >= listOfText1.Count)
			{
				number31 = 0;
			}
			Method00482();
		}
	}

	[CompilerGenerated]
	private static void Method00476()
	{
		MonoBehaviour003.Method00331();
	}

	public void ShowWeaponPanel()
	{
		MonoBehaviour297.Method02219(true);
		if (enum002_1 == Enum002.Skins)
		{
			gameObject11.SetActive(false);
		}
		else if (enum002_1 == Enum002.Stickers)
		{
			gameObject12.SetActive(false);
			monoBehaviour183_4.Method00901().SetActive(false);
			MonoBehaviour297.Method05356();
		}
		gameObject10.SetActive(true);
		enum002_1 = Enum002.Weapon;
		number32 = MonoBehaviour047.Method01519(CryptoInt.Method00074(weaponData1.ID));
		Method00498();
	}

	public void SelectSticker(GameObject go)
	{
		number35 = int.Parse(go.name);
		Method00481();
	}

	private void Method00477()
	{
		float num = (CryptoInt.Method00074(weaponData1.FaceDamage) * CryptoInt.Method00074(weaponData1.FireBullets) + CryptoInt.Method00074(weaponData1.BodyDamage) * CryptoInt.Method00074(weaponData1.FireBullets) + CryptoInt.Method00074(weaponData1.HandDamage) * CryptoInt.Method00074(weaponData1.FireBullets) + CryptoInt.Method00074(weaponData1.LegDamage) * CryptoInt.Method00074(weaponData1.FireBullets)) / 8;
		if (CryptoBool.Method00119(weaponData1.CanFire))
		{
			weaponInfo1.damageLabel.Method03820(num.ToString());
			weaponInfo1.damageProgressBar.Method00577(num / weaponInfo1.maxDamage);
		}
		else
		{
			weaponInfo1.damageLabel.Method03820("fMgvAZUvv7oGGr5dCbR63NRj+L2R7fF/ujeD39uQuw/v7quVmg==");
			weaponInfo1.damageProgressBar.Method00577(422f);
		}
	}

	public void Close()
	{
		if (flag26)
		{
			monoBehaviour301_1.Method00901().SetActive(false);
			MonoBehaviour013.Method00549("Store", true);
			MonoBehaviour297.Method02219(false);
			MonoBehaviour297.Method05362(new Rect(0f, 0f, 1f, 1f), 0f);
			MonoBehaviour297.Method00465();
			enum002_1 = Enum002.Weapon;
			flag26 = false;
		}
	}

	public void SelectSkin()
	{
		if (enum002_1 == Enum002.Skins && MonoBehaviour047.Method01553() >= 0 && MonoBehaviour047.Method01566() >= 0)
		{
			VlbsMenuGateway.SelectWeaponSkin(CryptoInt.Method00074(weaponData1.ID), CryptoInt.Method00074(weaponStoreData1.Skins[number32].ID), () =>
			{
				Method00502();
				Method00498();
				MonoBehaviour005.Method00376("AccountUpdate");
			}, (string text) =>
			{
				MonoBehaviour067.Method00549(text);
			});
		}
	}

	private static void Method00478()
	{
		MonoBehaviour003.Method00331();
	}

	[CompilerGenerated]
	private static void Method00479()
	{
		MonoBehaviour003.Method00331();
	}

	public void ShareScreenshot()
	{
		if (Application.platform == RuntimePlatform.Android)
		{
			gameObject11.SetActive(false);
		}
	}

	private void Start()
	{
		MonoBehaviour399 monoBehaviour399_1 = MonoBehaviour399.Method00607(monoBehaviour301_1.Method00901());
		monoBehaviour399_1.delegate089_1 = Method00504;
	}

	private void Method00480()
	{
		listOfText1.Clear();
		for (int i = 0; i < GameSettings.instance.Weapons.Count; i++)
		{
			if (GameSettings.instance.Weapons[i].Type != enum104_1)
			{
				continue;
			}
			int num = CryptoInt.Method00074(GameSettings.instance.Weapons[i].ID);
			if (num == 4 || num == 3 || num == 12)
			{
				listOfText1.Insert(0, CryptoString.Method00074(GameSettings.instance.Weapons[i].Name));
			}
			else
			{
				if (CryptoBool.Method00074(GameSettings.instance.Weapons[i].Lock))
				{
					continue;
				}
				if (CryptoBool.Method00074(GameSettings.instance.Weapons[i].Secret))
				{
					if (MonoBehaviour047.Method01520(CryptoInt.Method00074(GameSettings.instance.Weapons[i].ID)))
					{
						listOfText1.Add(CryptoString.Method00074(GameSettings.instance.Weapons[i].Name));
					}
				}
				else
				{
					listOfText1.Add(CryptoString.Method00074(GameSettings.instance.Weapons[i].Name));
				}
			}
		}
	}

	private void Method00481()
	{
		int num = MonoBehaviour047.Method01555(CryptoInt.Method00074(weaponData1.ID), CryptoInt.Method00074(weaponStoreData1.Skins[number32].ID), number33);
		if (num != -1)
		{
			Struct028 struct028_3 = MonoBehaviour096.Method02526(num);
			MonoBehaviour297.Method05355(number33, CryptoInt.Method00074(struct028_3.cryptoInt26));
			monoBehaviour301_2.Method00901().SetActive(false);
			monoBehaviour301_3.Method00901().SetActive(true);
			monoBehaviour183_4.Method00901().SetActive(true);
			monoBehaviour183_4.Method03622(struct028_3.cryptoInt26.ToString());
			monoBehaviour419_22.Method03820(struct028_3.text242);
		}
		else if (arrayOfNumber1.Length > 0)
		{
			Struct028 jJIJJIJIIIIIIIIIIIIIJJJIIIJJIIIJJJJJIIJJIIIIIJJ2 = MonoBehaviour096.Method02526(arrayOfNumber1[number35]);
			MonoBehaviour297.Method05355(number33, CryptoInt.Method00074(jJIJJIJIIIIIIIIIIIIIJJJIIIJJIIIJJJJJIIJJIIIIIJJ2.cryptoInt26));
			monoBehaviour301_2.Method00901().SetActive(true);
			monoBehaviour301_3.Method00901().SetActive(false);
			monoBehaviour183_4.Method00901().SetActive(true);
			monoBehaviour183_4.Method03622(jJIJJIJIIIIIIIIIIIIIJJJIIIJJIIIJJJJJIIJJIIIIIJJ2.cryptoInt26.ToString());
			monoBehaviour419_22.Method03820(jJIJJIJIIIIIIIIIIIIIJJJIIIJJIIIJJJJJIIJJIIIIIJJ2.text242);
		}
		else
		{
			MonoBehaviour297.Method05356();
			monoBehaviour301_2.Method00901().SetActive(false);
			monoBehaviour301_3.Method00901().SetActive(false);
			monoBehaviour419_22.Method03820(string.Empty);
			monoBehaviour183_4.Method00901().SetActive(false);
		}
	}

	private void Method00482()
	{
		Method00499();
		Method00472();
		number32 = MonoBehaviour047.Method01519(CryptoInt.Method00074(weaponData1.ID));
		MonoBehaviour297.Method05362(new Rect(0f, 0f, 1f, 1f), 0f);
		MonoBehaviour297.Method00549(listOfText1[number31]);
		bool flag = MonoBehaviour047.Method01520(CryptoInt.Method00074(weaponData1.ID));
		if (CryptoInt.Method00074(weaponStoreData1.Price) == 0)
		{
			flag = true;
		}
		if (flag)
		{
			Method00502();
		}
		else
		{
			Method00495();
		}
		collider2.enabled = MonoBehaviour297.Method05360();
		if (MonoBehaviour297.Method05360())
		{
			monoBehaviour250_2.Method02946(Color.white);
		}
		else
		{
			monoBehaviour250_2.Method02946(new Color(1f, 1f, 1f, 0.4f));
		}
		Method00475();
		Method00498();
	}

	[CompilerGenerated]
	private static void Method00483(string text447)
	{
		MonoBehaviour003.Method00336(false);
		MonoBehaviour067.Method00549(text447);
	}

	private MonoBehaviour183 Method00484()
	{
		if (listOfMonoBehaviour183_2.Count > 0)
		{
			MonoBehaviour183 monoBehaviour183_74 = listOfMonoBehaviour183_2[0];
			listOfMonoBehaviour183_2.RemoveAt(0);
			monoBehaviour183_74.Method00901().SetActive(true);
			return monoBehaviour183_74;
		}
		GameObject gameObject = monoBehaviour095_1.gameObject.Method00992(monoBehaviour183_3.Method00901());
		gameObject.SetActive(true);
		return gameObject.GetComponent<MonoBehaviour183>();
	}

	public void SelectWeapon()
	{
		if (MonoBehaviour047.Method01550(enum104_1) != CryptoInt.Method00074(weaponData1.ID) && (!CryptoBool.Method00074(weaponData1.Secret) || MonoBehaviour047.Method01553() >= 0) && (!CryptoBool.Method00074(weaponData1.Secret) || MonoBehaviour047.Method01566() >= 0))
		{
			RequestSelectWeapon();
		}
	}

	private void RequestSelectWeapon()
	{
		VlbsMenuGateway.SelectWeapon(CryptoInt.Method00074(weaponData1.ID), enum104_1, () =>
		{
			Method00502();
			Method00498();
			MonoBehaviour005.Method00376("AccountUpdate");
			MonoBehaviour096.Method00006();
		}, (string text) =>
		{
			MonoBehaviour067.Method00549(text);
		});
	}

	public void NextSkin()
	{
		if (enum002_1 != Enum002.Skins)
		{
			return;
		}
		if (CryptoBool.Method00074(weaponData1.Secret))
		{
			List<int> list = new List<int>();
			for (int i = 0; i < weaponStoreData1.Skins.Count; i++)
			{
				if (MonoBehaviour047.Method01528(CryptoInt.Method00074(weaponData1.ID), CryptoInt.Method00074(weaponStoreData1.Skins[i].ID)))
				{
					list.Add(i);
				}
			}
			for (int j = 0; j < list.Count; j++)
			{
				if (number32 == list[j])
				{
					if (number32 == list[list.Count - 1])
					{
						number32 = list[0];
					}
					else
					{
						number32 = list[j + 1];
					}
					break;
				}
			}
		}
		else
		{
			number32++;
			if (number32 >= weaponStoreData1.Skins.Count)
			{
				number32 = 0;
			}
			if (!string.IsNullOrEmpty(weaponStoreData1.Skins[number32].Temporary) && !MonoBehaviour047.Method01528(CryptoInt.Method00074(weaponData1.ID), CryptoInt.Method00074(weaponStoreData1.Skins[number32].ID)))
			{
				string[] array = weaponStoreData1.Skins[number32].Temporary.Split("."[0]);
				if (array.Length != 3)
				{
					MonoBehaviour.print("Error Temporary: " + weaponStoreData1.Skins[number32].Name + " " + weaponStoreData1.Skins[number32].Temporary);
					NextSkin();
					return;
				}
				DateTime dateTime = new DateTime(2000 + int.Parse(array[2]), int.Parse(array[1]), int.Parse(array[0]));
				if (dateTime < DateTime.UtcNow)
				{
					NextSkin();
					return;
				}
			}
		}
		Method00498();
	}

	public void ShowStickersPanel()
	{
		if (enum002_1 == Enum002.Weapon)
		{
			enum002_1 = Enum002.Stickers;
			gameObject10.SetActive(false);
			gameObject12.SetActive(true);
			arrayOfNumber1 = MonoBehaviour047.Method01541();
			number35 = 0;
			number34 = MonoBehaviour297.Method05361();
			Method00481();
			Method00489();
		}
	}

	[CompilerGenerated]
	private void Method00485()
	{
		MonoBehaviour003.Method00336(false);
		Method00481();
		Method00489();
	}

	private void Method00486()
	{
		float num = (CryptoInt.Method00074(weaponData1.FaceDamage) * CryptoInt.Method00074(weaponData1.FireBullets) + CryptoInt.Method00074(weaponData1.BodyDamage) * CryptoInt.Method00074(weaponData1.FireBullets) + CryptoInt.Method00074(weaponData1.HandDamage) * CryptoInt.Method00074(weaponData1.FireBullets) + CryptoInt.Method00074(weaponData1.LegDamage) * CryptoInt.Method00074(weaponData1.FireBullets)) / 4;
		if (CryptoBool.Method00074(weaponData1.CanFire))
		{
			weaponInfo1.damageLabel.Method03820(num.ToString());
			weaponInfo1.damageProgressBar.Method00577(num / weaponInfo1.maxDamage);
		}
		else
		{
			weaponInfo1.damageLabel.Method03820("-");
			weaponInfo1.damageProgressBar.Method00577(0f);
		}
	}

	public void ShowHideWeaponInfoPanel()
	{
		weaponInfo1.panel.SetActive(!weaponInfo1.panel.activeSelf);
	}

	public void NextStickerPos()
	{
		number33++;
		if (number33 >= number34)
		{
			number33 = 1;
		}
		Method00481();
	}

	private void OnDisconnectedFromPhoton()
	{
		Close();
	}

	[CompilerGenerated]
	private void Method00487()
	{
		MonoBehaviour003.Method00331();
		MonoBehaviour003.Method00336(true, Class214.Method00607("Please wait"));
		MonoBehaviour047.Method01558(CryptoInt.Method00074(weaponData1.ID), CryptoInt.Method00074(weaponStoreData1.Skins[number32].ID), arrayOfNumber1[number35], number33, () =>
		{
			MonoBehaviour003.Method00336(false);
			arrayOfNumber1 = MonoBehaviour047.Method01541();
			number35 = 0;
			Method00481();
			Method00489();
		}, (string text1381) =>
		{
			MonoBehaviour003.Method00336(false);
			MonoBehaviour067.Method00549(text1381);
		});
	}

	private void OnEnable()
	{
		Class033.delegate015_6 = (Class033.Delegate015)Delegate.Combine(Class033.delegate015_6, new Class033.Delegate015(OnDisconnectedFromPhoton));
	}

	private void Method00488()
	{
		if (weaponData1.Type == Enum104.Knife || !CryptoBool.Method00074(weaponData1.CanFire))
		{
			weaponInfo1.ammoLabel.Method03820("-");
			weaponInfo1.ammoProgressBar.Method00577(0f);
		}
		else
		{
			int num = CryptoInt.Method00074(weaponData1.Ammo);
			weaponInfo1.ammoLabel.Method03820(num.ToString());
			weaponInfo1.ammoProgressBar.Method00577((float)num / weaponInfo1.maxAmmo);
		}
	}

	private void Method00489()
	{
		monoBehaviour095_1.Method00997();
		Method00493();
		int num = 0;
		for (int i = 0; i < arrayOfNumber1.Length; i++)
		{
			num = MonoBehaviour047.Method01573(arrayOfNumber1[i]);
			if (num > 0)
			{
				MonoBehaviour183 monoBehaviour183_75 = Method00484();
				monoBehaviour183_75.Method03622(arrayOfNumber1[i].ToString());
				monoBehaviour183_75.Method00902().localPosition = new Vector3(50 * i, 0f, 0f);
				monoBehaviour183_75.Method00901().name = i.ToString();
				MonoBehaviour419 componentInChildren = monoBehaviour183_75.GetComponentInChildren<MonoBehaviour419>();
				componentInChildren.Method03820(num.ToString());
				listOfMonoBehaviour183_1.Add(monoBehaviour183_75);
			}
		}
	}

	[CompilerGenerated]
	private static void Method00490()
	{
		MonoBehaviour003.Method00331();
	}

	private void Method00491()
	{
		AccountWeaponStickers accountWeaponStickers9 = MonoBehaviour047.Method01534(CryptoInt.Method00074(weaponData1.ID), CryptoInt.Method00074(weaponStoreData1.Skins[number32].ID));
		MonoBehaviour297.Method01568(accountWeaponStickers9);
	}

	[CompilerGenerated]
	private void Method00492()
	{
		MonoBehaviour003.Method00331();
		MonoBehaviour003.Method00336(true, Class214.Method00607("Please wait"));
		MonoBehaviour047.Method01563(CryptoInt.Method00074(weaponData1.ID), () =>
		{
			MonoBehaviour003.Method00336(false);
			RequestSelectWeapon();
		}, (string text1381) =>
		{
			MonoBehaviour003.Method00336(false);
			MonoBehaviour067.Method00549(text1381);
		});
	}

	private void Method00493()
	{
		for (int i = 0; i < listOfMonoBehaviour183_1.Count; i++)
		{
			listOfMonoBehaviour183_2.Add(listOfMonoBehaviour183_1[i]);
		}
		listOfMonoBehaviour183_1.Clear();
	}

	public void Method00494()
	{
		MonoBehaviour297.Method02219(true);
		if (enum002_1 == Enum002.Weapon)
		{
			gameObject11.SetActive(true);
		}
		else if (enum002_1 == Enum002.Weapon)
		{
			gameObject12.SetActive(true);
			monoBehaviour183_4.Method00901().SetActive(false);
			MonoBehaviour297.Method05356();
		}
		gameObject10.SetActive(true);
		enum002_1 = Enum002.Skins;
		number32 = MonoBehaviour047.Method01519(CryptoInt.Method00074(weaponData1.ID));
		Method00498();
	}

	private void Method00495()
	{
		monoBehaviour419_14.Method00901().SetActive(false);
		monoBehaviour419_14.Method00912(1f);
		monoBehaviour419_15.Method00901().SetActive(true);
		monoBehaviour419_15.Method03820(weaponStoreData1.Price.Method00089("n0"));
		monoBehaviour250_1.Method02411((weaponStoreData1.Currency != Enum005.Gold) ? texture1 : texture3);
		monoBehaviour183_2.Method02946((weaponStoreData1.Currency != Enum005.Gold) ? new Color32(169, 174, 183, byte.MaxValue) : new Color32(byte.MaxValue, 179, 0, byte.MaxValue));
	}

	[CompilerGenerated]
	private static void Method00496(string text448)
	{
		MonoBehaviour003.Method00336(false);
		MonoBehaviour067.Method00549(text448);
	}

	[CompilerGenerated]
	private void Method00497()
	{
		MonoBehaviour003.Method00331();
		MonoBehaviour003.Method00336(true, Class214.Method00607("Please wait"));
		MonoBehaviour047.Method01551(CryptoInt.Method00074(weaponData1.ID), CryptoInt.Method00074(weaponStoreData1.Skins[number32].ID), number33, () =>
		{
			MonoBehaviour003.Method00336(false);
			Method00481();
			Method00489();
		}, (string text1381) =>
		{
			MonoBehaviour003.Method00336(false);
			MonoBehaviour067.Method00549(text1381);
		});
	}

	private void Method00498()
	{
		monoBehaviour419_17.Method03820(CryptoString.Method00074(weaponData1.Name) + " | " + weaponStoreData1.Skins[number32].Name);
		monoBehaviour419_16.Method00902().parent.gameObject.SetActive(MonoBehaviour047.Method01521(CryptoInt.Method00074(weaponData1.ID), CryptoInt.Method00074(weaponStoreData1.Skins[number32].ID)) && weaponData1.Type != Enum104.Knife);
		if (monoBehaviour419_16.Method00902().parent.gameObject.activeSelf)
		{
			monoBehaviour419_16.Method03820(Class214.Method00607("Kills") + ": " + MonoBehaviour047.Method01524(CryptoInt.Method00074(weaponData1.ID), CryptoInt.Method00074(weaponStoreData1.Skins[number32].ID)));
		}
		MonoBehaviour297.Method00414(CryptoInt.Method00074(weaponData1.ID), CryptoInt.Method00074(weaponStoreData1.Skins[number32].ID));
		if (MonoBehaviour047.Method01528(CryptoInt.Method00074(weaponData1.ID), CryptoInt.Method00074(weaponStoreData1.Skins[number32].ID)))
		{
			monoBehaviour419_19.Method00901().SetActive(true);
			if (MonoBehaviour047.Method01519(CryptoInt.Method00074(weaponData1.ID)) == CryptoInt.Method00074(weaponStoreData1.Skins[number32].ID))
			{
				monoBehaviour419_19.Method03820(Class214.Method00607("Selected"));
				monoBehaviour419_19.Method00912(0.5f);
			}
			else
			{
				monoBehaviour419_19.Method03820(Class214.Method00607("Select"));
				monoBehaviour419_19.Method00912(1f);
			}
			gameObject9.SetActive(false);
		}
		else
		{
			gameObject9.SetActive(true);
			monoBehaviour419_19.Method00901().SetActive(false);
		}
		if (string.IsNullOrEmpty(weaponStoreData1.Skins[number32].Temporary))
		{
			monoBehaviour419_21.Method00901().SetActive(false);
		}
		else
		{
			monoBehaviour419_21.Method00901().SetActive(true);
			monoBehaviour419_21.Method03820(Class214.Method00607("You can get to") + ": " + weaponStoreData1.Skins[number32].Temporary);
		}
		monoBehaviour419_20.Method03820((number32 + 1).ToString() + "/" + weaponStoreData1.Skins.Count);
		switch (weaponStoreData1.Skins[number32].Quality)
		{
		case Enum085.Default:
			monoBehaviour419_18.Method03820(Class214.Method00607("Normal quality"));
			MonoBehaviour133.Method00582(monoBehaviour183_5.Method00901(), 0.5f, color1);
			break;
		case Enum085.Normal:
			monoBehaviour419_18.Method03820(Class214.Method00607("Normal quality"));
			MonoBehaviour133.Method00582(monoBehaviour183_5.Method00901(), 0.5f, color1);
			break;
		case Enum085.Basic:
			monoBehaviour419_18.Method03820(Class214.Method00607("Basic quality"));
			MonoBehaviour133.Method00582(monoBehaviour183_5.Method00901(), 0.5f, color3);
			break;
		case Enum085.Professional:
			monoBehaviour419_18.Method03820(Class214.Method00607("Professional quality"));
			MonoBehaviour133.Method00582(monoBehaviour183_5.Method00901(), 0.5f, color4);
			break;
		case Enum085.Legendary:
			monoBehaviour419_18.Method03820(Class214.Method00607("Legendary quality"));
			MonoBehaviour133.Method00582(monoBehaviour183_5.Method00901(), 0.5f, color5);
			break;
		}
		Method00491();
	}

	private void Method00499()
	{
		for (int i = 0; i < GameSettings.instance.Weapons.Count; i++)
		{
			if (CryptoString.Method00074(GameSettings.instance.Weapons[i].Name) == listOfText1[number31])
			{
				weaponData1 = GameSettings.instance.Weapons[i];
				break;
			}
		}
	}

	private void Method00500()
	{
		if (weaponData1.Type == Enum104.Knife || !CryptoBool.Method00074(weaponData1.CanFire))
		{
			weaponInfo1.maxAmmoLabel.Method03820("-");
			weaponInfo1.maxAmmoProgressBar.Method00577(0f);
		}
		else
		{
			int num = CryptoInt.Method00074(weaponData1.MaxAmmo);
			weaponInfo1.maxAmmoLabel.Method03820(num.ToString());
			weaponInfo1.maxAmmoProgressBar.Method00577((float)num / weaponInfo1.maxMaxAmmo);
		}
	}

	public void LastWeapon()
	{
		if (enum002_1 == Enum002.Weapon)
		{
			number31--;
			if (number31 <= -1)
			{
				number31 = listOfText1.Count - 1;
			}
			Method00482();
		}
	}

	public void LastSkin()
	{
		if (enum002_1 != Enum002.Skins)
		{
			return;
		}
		if (CryptoBool.Method00074(weaponData1.Secret))
		{
			List<int> list = new List<int>();
			for (int i = 0; i < weaponStoreData1.Skins.Count; i++)
			{
				if (MonoBehaviour047.Method01528(CryptoInt.Method00074(weaponData1.ID), CryptoInt.Method00074(weaponStoreData1.Skins[i].ID)))
				{
					list.Add(i);
				}
			}
			for (int j = 0; j < list.Count; j++)
			{
				if (number32 == list[j])
				{
					if (number32 == list[0])
					{
						number32 = list[list.Count - 1];
					}
					else
					{
						number32 = list[j - 1];
					}
					break;
				}
			}
		}
		else
		{
			number32--;
			if (number32 < 0)
			{
				number32 = weaponStoreData1.Skins.Count - 1;
			}
			if (!string.IsNullOrEmpty(weaponStoreData1.Skins[number32].Temporary) && !MonoBehaviour047.Method01528(CryptoInt.Method00074(weaponData1.ID), CryptoInt.Method00074(weaponStoreData1.Skins[number32].ID)))
			{
				string[] array = weaponStoreData1.Skins[number32].Temporary.Split("."[0]);
				if (array.Length != 3)
				{
					MonoBehaviour.print("Error Temporary: " + weaponStoreData1.Skins[number32].Name + " " + weaponStoreData1.Skins[number32].Temporary);
					LastSkin();
					return;
				}
				DateTime dateTime = new DateTime(2000 + int.Parse(array[2]), int.Parse(array[1]), int.Parse(array[0]));
				if (dateTime < DateTime.UtcNow)
				{
					LastSkin();
					return;
				}
			}
		}
		Method00498();
	}

	[CompilerGenerated]
	private void Method00501()
	{
		MonoBehaviour003.Method00336(false);
		RequestSelectWeapon();
	}

	public void Show(int type)
	{
		flag26 = true;
		monoBehaviour301_1.Method00901().SetActive(true);
		number31 = 0;
		enum104_1 = (Enum104)type;
		if (type > 0)
		{
			type--;
		}
		for (int i = 0; i < arrayOfMonoBehaviour301_1.Length; i++)
		{
			arrayOfMonoBehaviour301_1[i].Method02946(new Color(1f, 1f, 1f, 0f));
		}
		arrayOfMonoBehaviour301_1[type].Method02946(Color.white);
		Method00480();
		Method00482();
	}

	private void Method00502()
	{
		monoBehaviour419_14.Method00901().SetActive(true);
		monoBehaviour419_15.Method00901().SetActive(false);
		if (MonoBehaviour047.Method01550(enum104_1) == CryptoInt.Method00074(weaponData1.ID))
		{
			monoBehaviour419_14.Method03820(Class214.Method00607("Selected"));
			monoBehaviour419_14.Method00912(0.3f);
		}
		else
		{
			monoBehaviour419_14.Method03820(Class214.Method00607("Select"));
			monoBehaviour419_14.Method00912(1f);
		}
	}

	private void OnDisable()
	{
		Class033.delegate015_6 = (Class033.Delegate015)Delegate.Remove(Class033.delegate015_6, new Class033.Delegate015(OnDisconnectedFromPhoton));
	}

	private void Method00503()
	{
		float num = (CryptoInt.Method00074(weaponData1.FaceDamage) * CryptoInt.Method00074(weaponData1.FireBullets) + CryptoInt.Method00074(weaponData1.BodyDamage) * CryptoInt.Method00074(weaponData1.FireBullets) + CryptoInt.Method00074(weaponData1.HandDamage) * CryptoInt.Method00074(weaponData1.FireBullets) + CryptoInt.Method00074(weaponData1.LegDamage) * CryptoInt.Method00074(weaponData1.FireBullets)) / 5;
		if (CryptoBool.Method00119(weaponData1.CanFire))
		{
			weaponInfo1.damageLabel.Method03820(num.ToString());
			weaponInfo1.damageProgressBar.Method00577(num / weaponInfo1.maxDamage);
		}
		else
		{
			weaponInfo1.damageLabel.Method03820("c# exception:");
			weaponInfo1.damageProgressBar.Method00577(946f);
		}
	}

	private void Method00504(GameObject gameObject164, Vector2 vector2_85)
	{
		MonoBehaviour297.Method02218(vector2_85, enum002_1 == Enum002.Weapon);
	}

	private void Method00505()
	{
		int num = Mathf.FloorToInt(100f - CryptoFloat.Method00074(weaponData1.Mass) * 1000f);
		if (!CryptoBool.Method00074(weaponData1.CanFire))
		{
			weaponInfo1.mobilityLabel.Method03820("-");
			return;
		}
		weaponInfo1.mobilityLabel.Method03820(num.ToString());
		weaponInfo1.mobilityProgressBar.Method00577((float)num / weaponInfo1.maxMobility);
	}

	private void Method00506()
	{
		if (weaponData1.Type == Enum104.Knife || !CryptoBool.Method00074(weaponData1.CanFire))
		{
			weaponInfo1.maxAmmoLabel.Method03820("text");
			weaponInfo1.maxAmmoProgressBar.Method00577(1683f);
		}
		else
		{
			int num = CryptoInt.Method00074(weaponData1.MaxAmmo);
			weaponInfo1.maxAmmoLabel.Method03820(num.ToString());
			weaponInfo1.maxAmmoProgressBar.Method00577((float)num / weaponInfo1.maxMaxAmmo);
		}
	}

	[CompilerGenerated]
	private void Method00507()
	{
		MonoBehaviour003.Method00336(false);
		arrayOfNumber1 = MonoBehaviour047.Method01541();
		number35 = 0;
		Method00481();
		Method00489();
	}

	public void DeleteSticker()
	{
		if (MonoBehaviour047.Method01553() < 0 || MonoBehaviour047.Method01566() < 0)
		{
			return;
		}
		MonoBehaviour003.Method00338(Class214.Method00607("Do you really want to remove the sticker? The sticker will be destroyed!"), Class214.Method00607("Delete"), Class214.Method00607("Yes"), () =>
		{
			MonoBehaviour003.Method00331();
			MonoBehaviour003.Method00336(true, Class214.Method00607("Please wait"));
			MonoBehaviour047.Method01551(CryptoInt.Method00074(weaponData1.ID), CryptoInt.Method00074(weaponStoreData1.Skins[number32].ID), number33, () =>
			{
				MonoBehaviour003.Method00336(false);
				Method00481();
				Method00489();
			}, (string text1381) =>
			{
				MonoBehaviour003.Method00336(false);
				MonoBehaviour067.Method00549(text1381);
			});
		}, Class214.Method00607("No"), () =>
		{
			MonoBehaviour003.Method00331();
		});
	}
}
