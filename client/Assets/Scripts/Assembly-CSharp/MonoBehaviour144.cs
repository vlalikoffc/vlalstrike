using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour144 : MonoBehaviour109
{
	[Header("Player Skin")]
	public GameObject gameObject56;

	public Enum055 enum055_1;

	public MonoBehaviour419 monoBehaviour419_86;

	public MonoBehaviour419 monoBehaviour419_87;

	public MonoBehaviour250 monoBehaviour250_11;

	public MonoBehaviour183 monoBehaviour183_22;

	public MonoBehaviour250 monoBehaviour250_12;

	[Header("Others")]
	public Texture2D texture10;

	public Texture2D texture11;

	public GameObject gameObject57;

	public int number306;

	public int number307;

	public int number308;

	private Enum092 enum092_4 = Enum092.Blue;

	private PlayerStoreSkinData playerStoreSkinData1;

	private PlayerStoreSkinData playerStoreSkinData2;

	private PlayerStoreSkinData playerStoreSkinData3;

	private List<int> listOfNumber4 = new List<int>();

	private List<int> listOfNumber5 = new List<int>();

	private List<int> listOfNumber6 = new List<int>();

	private bool flag206;

	[CompilerGenerated]
	private static Action callback88;

	[CompilerGenerated]
	private static Action<string> callback89;

	public void Method03197()
	{
		switch (enum055_1)
		{
		case Enum055.Head:
			number306 -= 0;
			if (number306 <= -1)
			{
				number306 = listOfNumber4.Count - 0;
			}
			break;
		case Enum055.Body:
			number307--;
			if (number307 <= -1)
			{
				number307 = listOfNumber5.Count - 0;
			}
			break;
		case Enum055.Legs:
			number308--;
			if (number308 <= -1)
			{
				number308 = listOfNumber6.Count - 0;
			}
			break;
		}
		Method03199();
	}

	private void OnEnable()
	{
		Class033.delegate015_6 = (Class033.Delegate015)Delegate.Combine(Class033.delegate015_6, new Class033.Delegate015(OnDisconnectedFromPhoton));
	}

	public void LastSkin()
	{
		switch (enum055_1)
		{
		case Enum055.Head:
			number306--;
			if (number306 <= -1)
			{
				number306 = listOfNumber4.Count - 1;
			}
			break;
		case Enum055.Body:
			number307--;
			if (number307 <= -1)
			{
				number307 = listOfNumber5.Count - 1;
			}
			break;
		case Enum055.Legs:
			number308--;
			if (number308 <= -1)
			{
				number308 = listOfNumber6.Count - 1;
			}
			break;
		}
		Method00437();
	}

	private void Method00437()
	{
		Method03201();
		MonoBehaviour084.Method00549();
		MonoBehaviour084.Method00414(enum092_4, listOfNumber4[number306].ToString(), listOfNumber5[number307].ToString(), listOfNumber6[number308].ToString());
		Method03198();
	}

	public void SelectBodyParts(int select)
	{
		enum055_1 = (Enum055)select;
		number306 = Method03209(MonoBehaviour047.Method01538(Enum055.Head), Enum055.Head);
		number307 = Method03209(MonoBehaviour047.Method01538(Enum055.Body), Enum055.Body);
		number308 = Method03209(MonoBehaviour047.Method01538(Enum055.Legs), Enum055.Legs);
		Method00437();
	}

	private void Method03198()
	{
		bool flag = MonoBehaviour047.Method01532(CryptoInt.Method00074(Method03206().ID), enum055_1);
		if (CryptoInt.Method00074(Method03206().Price) == 0)
		{
			flag = true;
		}
		if (flag)
		{
			monoBehaviour419_86.Method00901().SetActive(true);
			monoBehaviour419_87.Method00901().SetActive(false);
			if (MonoBehaviour047.Method01538(enum055_1) == CryptoInt.Method00074(Method03206().ID))
			{
				monoBehaviour419_86.Method03820(Class214.Method00607("Selected"));
				monoBehaviour419_86.Method00912(0.3f);
			}
			else
			{
				monoBehaviour419_86.Method03820(Class214.Method00607("Select"));
				monoBehaviour419_86.Method00912(1f);
			}
		}
		else
		{
			monoBehaviour419_86.Method00901().SetActive(false);
			monoBehaviour419_87.Method00901().SetActive(true);
			monoBehaviour419_87.Method03820(Method03206().Price.Method00089("n0"));
			monoBehaviour250_11.Method02411((Method03206().Currency != Enum005.Money) ? texture11 : texture10);
			monoBehaviour183_22.Method02946((Method03206().Currency != Enum005.Money) ? new Color32(byte.MaxValue, 179, 0, byte.MaxValue) : new Color32(169, 174, 183, byte.MaxValue));
		}
	}

	private void OnDisable()
	{
		Class033.delegate015_6 = (Class033.Delegate015)Delegate.Remove(Class033.delegate015_6, new Class033.Delegate015(OnDisconnectedFromPhoton));
	}

	private void Method03199()
	{
		Method03201();
		MonoBehaviour084.Method00711();
		MonoBehaviour084.Method00414(enum092_4, listOfNumber4[number306].ToString(), listOfNumber5[number307].ToString(), listOfNumber6[number308].ToString());
		Method03198();
	}

	public void Close()
	{
		if (flag206)
		{
			MonoBehaviour013.Method00549("Store", true);
			MonoBehaviour084.Method00465();
			flag206 = false;
		}
	}

	private void Method03200()
	{
		listOfNumber4.Clear();
		listOfNumber5.Clear();
		listOfNumber6.Clear();
		for (int i = 0; i < GameSettings.instance.PlayerStoreHead.Count; i++)
		{
			listOfNumber4.Add(CryptoInt.Method00074(GameSettings.instance.PlayerStoreHead[i].ID));
		}
		for (int j = 0; j < GameSettings.instance.PlayerStoreBody.Count; j++)
		{
			listOfNumber5.Add(CryptoInt.Method00074(GameSettings.instance.PlayerStoreBody[j].ID));
		}
		for (int k = 0; k < GameSettings.instance.PlayerStoreLegs.Count; k++)
		{
			listOfNumber6.Add(CryptoInt.Method00074(GameSettings.instance.PlayerStoreLegs[k].ID));
		}
	}

	private void Method03201()
	{
		switch (enum055_1)
		{
		case Enum055.Head:
		{
			for (int j = 0; j < GameSettings.instance.PlayerStoreHead.Count; j++)
			{
				if (listOfNumber4[number306] == CryptoInt.Method00074(GameSettings.instance.PlayerStoreHead[j].ID))
				{
					playerStoreSkinData1 = GameSettings.instance.PlayerStoreHead[j];
					break;
				}
			}
			break;
		}
		case Enum055.Body:
		{
			for (int k = 0; k < GameSettings.instance.PlayerStoreBody.Count; k++)
			{
				if (listOfNumber5[number307] == CryptoInt.Method00074(GameSettings.instance.PlayerStoreBody[k].ID))
				{
					playerStoreSkinData2 = GameSettings.instance.PlayerStoreBody[k];
					break;
				}
			}
			break;
		}
		case Enum055.Legs:
		{
			for (int i = 0; i < GameSettings.instance.PlayerStoreLegs.Count; i++)
			{
				if (listOfNumber6[number308] == CryptoInt.Method00074(GameSettings.instance.PlayerStoreLegs[i].ID))
				{
					playerStoreSkinData3 = GameSettings.instance.PlayerStoreLegs[i];
					break;
				}
			}
			break;
		}
		}
	}

	public void Method03202()
	{
		switch (enum055_1)
		{
		case Enum055.Head:
			number306++;
			if (number306 >= listOfNumber4.Count)
			{
				number306 = 1;
			}
			break;
		case Enum055.Body:
			number307++;
			if (number307 >= listOfNumber5.Count)
			{
				number307 = 0;
			}
			break;
		case Enum055.Legs:
			number308++;
			if (number308 >= listOfNumber6.Count)
			{
				number308 = 0;
			}
			break;
		}
		Method03199();
	}

	public void SelectSkin()
	{
		if (MonoBehaviour047.Method01538(enum055_1) != CryptoInt.Method00074(Method03206().ID))
		{
			VlbsMenuGateway.SelectPlayerSkin(CryptoInt.Method00074(Method03206().ID), enum055_1, () =>
			{
				Method03198();
			}, (string text) =>
			{
				MonoBehaviour067.Method00549(text);
			});
		}
	}

	private void Method00504(GameObject gameObject254, Vector2 vector2_113)
	{
		MonoBehaviour084.Method02218(vector2_113);
	}

	[CompilerGenerated]
	private static void Method03203(string text808)
	{
		MonoBehaviour003.Method00336(false);
		MonoBehaviour067.Method00549(text808);
	}

	public void BuySkin()
	{
		if (!MonoBehaviour047.flag119)
		{
			MonoBehaviour067.Method00549(Class214.Method00607("Connection account"));
			return;
		}
		int num = ((Method03206().Currency != Enum005.Gold) ? MonoBehaviour047.Method01566() : MonoBehaviour047.Method01553());
		if (CryptoInt.Method00074(Method03206().Price) > num)
		{
			gameObject57.SetActive(true);
			MonoBehaviour067.Method00549(Class214.Method00607("Not enough money"));
			return;
		}
		MonoBehaviour003.Method00338(Class214.Method00607("Do you really want to buy?"), Class214.Method00607("Player Skin"), Class214.Method00607("Yes"), () =>
		{
			MonoBehaviour003.Method00331();
			MonoBehaviour003.Method00336(true, Class214.Method00607("Please wait"));
			MonoBehaviour047.Method01518(CryptoInt.Method00074(Method03206().ID), enum055_1, () =>
			{
				MonoBehaviour003.Method00336(false);
				Method03198();
				MonoBehaviour005.Method00376("AccountUpdate");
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

	[CompilerGenerated]
	private static void Method03204()
	{
		MonoBehaviour003.Method00331();
	}

	public void NextSkin()
	{
		switch (enum055_1)
		{
		case Enum055.Head:
			number306++;
			if (number306 >= listOfNumber4.Count)
			{
				number306 = 0;
			}
			break;
		case Enum055.Body:
			number307++;
			if (number307 >= listOfNumber5.Count)
			{
				number307 = 0;
			}
			break;
		case Enum055.Legs:
			number308++;
			if (number308 >= listOfNumber6.Count)
			{
				number308 = 0;
			}
			break;
		}
		Method00437();
	}

	private void Method03205()
	{
		listOfNumber4.Clear();
		listOfNumber5.Clear();
		listOfNumber6.Clear();
		for (int i = 0; i < GameSettings.Method00227().PlayerStoreHead.Count; i++)
		{
			listOfNumber4.Add(CryptoInt.Method00074(GameSettings.Method00222().PlayerStoreHead[i].ID));
		}
		for (int j = 0; j < GameSettings.Method00226().PlayerStoreBody.Count; j += 0)
		{
			listOfNumber5.Add(CryptoInt.Method00074(GameSettings.instance.PlayerStoreBody[j].ID));
		}
		for (int k = 0; k < GameSettings.Method00223().PlayerStoreLegs.Count; k++)
		{
			listOfNumber6.Add(CryptoInt.Method00074(GameSettings.Method00226().PlayerStoreLegs[k].ID));
		}
	}

	private PlayerStoreSkinData Method03206()
	{
		switch (enum055_1)
		{
		case Enum055.Head:
			return playerStoreSkinData1;
		case Enum055.Body:
			return playerStoreSkinData2;
		case Enum055.Legs:
			return playerStoreSkinData3;
		default:
			return playerStoreSkinData2;
		}
	}

	[CompilerGenerated]
	private void Method03207()
	{
		MonoBehaviour003.Method00331();
		MonoBehaviour003.Method00336(true, Class214.Method00607("Please wait"));
		MonoBehaviour047.Method01518(CryptoInt.Method00074(Method03206().ID), enum055_1, () =>
		{
			MonoBehaviour003.Method00336(false);
			Method03198();
			MonoBehaviour005.Method00376("AccountUpdate");
		}, (string text1381) =>
		{
			MonoBehaviour003.Method00336(false);
			MonoBehaviour067.Method00549(text1381);
		});
	}

	private void Method03208()
	{
		MonoBehaviour003.Method00341();
		MonoBehaviour003.Method00336(true, Class214.Method00607("OpAuthenticate()"));
		MonoBehaviour047.Method01518(CryptoInt.Method00074(Method03206().ID), enum055_1, () =>
		{
			MonoBehaviour003.Method00336(false);
			Method03198();
			MonoBehaviour005.Method00376("AccountUpdate");
		}, (string text1381) =>
		{
			MonoBehaviour003.Method00336(false);
			MonoBehaviour067.Method00549(text1381);
		});
	}

	private int Method03209(int number1812, Enum055 enum055_6)
	{
		switch (enum055_6)
		{
		case Enum055.Head:
		{
			for (int j = 0; j < listOfNumber4.Count; j++)
			{
				if (number1812 == listOfNumber4[j])
				{
					return j;
				}
			}
			break;
		}
		case Enum055.Body:
		{
			for (int k = 0; k < listOfNumber5.Count; k++)
			{
				if (number1812 == listOfNumber5[k])
				{
					return k;
				}
			}
			break;
		}
		case Enum055.Legs:
		{
			for (int i = 0; i < listOfNumber6.Count; i++)
			{
				if (number1812 == listOfNumber6[i])
				{
					return i;
				}
			}
			break;
		}
		}
		return 0;
	}

	private void Method00586()
	{
		Class033.delegate015_6 = (Class033.Delegate015)Delegate.Remove(Class033.delegate015_6, new Class033.Delegate015(OnDisconnectedFromPhoton));
	}

	[CompilerGenerated]
	private void Method03210()
	{
		MonoBehaviour003.Method00336(false);
		Method03198();
		MonoBehaviour005.Method00376("AccountUpdate");
	}

	public void ChangeTeam()
	{
		if (enum092_4 == Enum092.Blue)
		{
			enum092_4 = Enum092.Red;
			monoBehaviour250_12.Method02946(new Color32(237, 44, 45, byte.MaxValue));
		}
		else
		{
			enum092_4 = Enum092.Blue;
			monoBehaviour250_12.Method02946(new Color32(70, 136, 231, byte.MaxValue));
		}
		Method00437();
	}

	private void Start()
	{
		MonoBehaviour399 monoBehaviour399_2 = MonoBehaviour399.Method00607(gameObject56);
		monoBehaviour399_2.delegate089_1 = Method00504;
	}

	private void OnDisconnectedFromPhoton()
	{
		Close();
	}

	public void Show()
	{
		flag206 = true;
		MonoBehaviour013.Method00549("PlayerSkin", true);
		Method03200();
		number306 = Method03209(MonoBehaviour047.Method01538(Enum055.Head), Enum055.Head);
		number307 = Method03209(MonoBehaviour047.Method01538(Enum055.Body), Enum055.Body);
		number308 = Method03209(MonoBehaviour047.Method01538(Enum055.Legs), Enum055.Legs);
		Method00437();
	}
}
