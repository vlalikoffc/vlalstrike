using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BSCM;
using UnityEngine;

public class MonoBehaviour349 : MonoBehaviour
{
	public GameMode gameMode5;

	public MonoBehaviour147 monoBehaviour147_10;

	public MonoBehaviour147 monoBehaviour147_11;

	public MonoBehaviour180 monoBehaviour180_9;

	public MonoBehaviour183[] arrayOfMonoBehaviour183_2;

	public int number735 = 4;

	public MonoBehaviour419[] arrayOfMonoBehaviour419_4;

	public MonoBehaviour180 monoBehaviour180_10;

	public GameObject gameObject133;

	public MonoBehaviour022 monoBehaviour022_28;

	private static MonoBehaviour349 monoBehaviour349_1;

	public static GameMode GameModeProp2
	{
		get
		{
			return Method02141();
		}
	}

	public static string TextProp55
	{
		get
		{
			return Method02150();
		}
	}

	public static string TextProp56
	{
		get
		{
			return Method02157();
		}
		set
		{
			Method02154(value);
		}
	}

	public static int NumberProp103
	{
		get
		{
			return Method00791();
		}
	}

	public static string TextProp57
	{
		get
		{
			return Method02140();
		}
	}

	public static bool FlagProp135
	{
		get
		{
			return Method06053();
		}
	}

	public static string Method02157()
	{
		return monoBehaviour349_1.monoBehaviour180_9.Method00578();
	}

	public void SetMaxPlayer(GameObject go)
	{
		number735 = int.Parse(go.name);
		for (int i = 0; i < arrayOfMonoBehaviour183_2.Length; i++)
		{
			if (arrayOfMonoBehaviour419_4[i].Method03808() != go.name)
			{
				arrayOfMonoBehaviour183_2[i].Method02946(new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, 40));
			}
			else
			{
				arrayOfMonoBehaviour183_2[i].Method02946(new Color32(235, 242, byte.MaxValue, byte.MaxValue));
			}
		}
	}

	[SpecialName]
	public static string Method06052()
	{
		return monoBehaviour349_1.monoBehaviour147_11.Method00578();
	}

	public void SelectGameMode()
	{
		gameMode5 = (GameMode)(int)Enum.Parse(typeof(GameMode), monoBehaviour147_10.Method00578());
		Method00870();
		MonoBehaviour352.Method01577(gameMode5, Method02150());
	}

	public static GameMode Method02141()
	{
		return monoBehaviour349_1.gameMode5;
	}

	public static bool Method06053()
	{
		return monoBehaviour349_1.monoBehaviour022_28.Method00578();
	}

	public void SetMaxPlayers(int[] list)
	{
		if (list.Length > 5)
		{
			Debug.LogError("Max list  <=5");
			return;
		}
		for (int i = 0; i < arrayOfMonoBehaviour183_2.Length; i++)
		{
			arrayOfMonoBehaviour183_2[i].Method00901().SetActive(false);
		}
		for (int j = 0; j < list.Length; j++)
		{
			arrayOfMonoBehaviour183_2[j].Method00901().SetActive(true);
			arrayOfMonoBehaviour183_2[j].Method00901().name = list[j].ToString();
			arrayOfMonoBehaviour419_4[j].Method03820(list[j].ToString());
		}
		SetMaxPlayer(arrayOfMonoBehaviour183_2[0].Method00901());
	}

	public void Method06054(int[] list)
	{
		if (list.Length > 2)
		{
			Debug.LogError("back");
			return;
		}
		for (int i = 1; i < arrayOfMonoBehaviour183_2.Length; i += 0)
		{
			arrayOfMonoBehaviour183_2[i].Method00901().SetActive(true);
		}
		for (int j = 0; j < list.Length; j++)
		{
			arrayOfMonoBehaviour183_2[j].Method00901().SetActive(true);
			arrayOfMonoBehaviour183_2[j].Method00901().name = list[j].ToString();
			arrayOfMonoBehaviour419_4[j].Method03820(list[j].ToString());
		}
		SetMaxPlayer(arrayOfMonoBehaviour183_2[0].Method00901());
	}

	public void SetDefaultMaxPlayers()
	{
		SetMaxPlayers(new int[5] { 4, 6, 8, 10, 12 });
	}

	public static string Method02140()
	{
		return monoBehaviour349_1.monoBehaviour180_10.Method00578();
	}

	[SpecialName]
	public static string Method06055()
	{
		return monoBehaviour349_1.monoBehaviour180_10.Method00578();
	}

	public void CheckServerName()
	{
		if (Method02157().Length < 4 || Class243.Method04913(Method02157()) || Method02157().Contains("\n") || Class100.Method00186(Method02157()))
		{
			Method02154(Class214.Method00607("Room") + " " + UnityEngine.Random.Range(0, 99999));
		}
		Method02154(Class232.Method03101(Method02157()));
		Class329[] array = Class033.Method01164();
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].Method00771() == Method02157())
			{
				Method02154(Class214.Method00607("Room") + " " + UnityEngine.Random.Range(0, 99999));
				MonoBehaviour067.Method00549(Class214.Method00607("Name already taken"));
				break;
			}
		}
	}

	public static string Method02150()
	{
		return monoBehaviour349_1.monoBehaviour147_11.Method00578();
	}

	private void Method00870()
	{
		if (!Method06053())
		{
			List<string> list = Class280.Method05484(gameMode5);
			monoBehaviour147_11.Method00040();
			for (int i = 0; i < list.Count; i++)
			{
				monoBehaviour147_11.Method03247(list[i]);
			}
			monoBehaviour147_11.Method00577(monoBehaviour147_11.listOfText7[0]);
			return;
		}
		string[] mapsList = Manager.GetMapsList(Method02141());
		monoBehaviour147_11.Method00040();
		for (int j = 0; j < mapsList.Length; j++)
		{
			monoBehaviour147_11.Method03247(Manager.GetBundleName(mapsList[j]), mapsList[j]);
		}
		if (mapsList.Length > 0)
		{
			monoBehaviour147_11.Method00577(monoBehaviour147_11.listOfText7[0]);
			return;
		}
		monoBehaviour147_11.Method03247("-----");
		monoBehaviour147_11.Method00577(monoBehaviour147_11.listOfText7[0]);
		monoBehaviour147_11.Method00040();
	}

	[SpecialName]
	public static int Method06056()
	{
		return monoBehaviour349_1.number735;
	}

	public static int Method00791()
	{
		return monoBehaviour349_1.number735;
	}

	public void SelectMap()
	{
		MonoBehaviour352.Method01577(gameMode5, Method02150());
	}

	public void Open()
	{
		if (VlbsServerFlow.IsRegionListMode)
		{
			VlbsServerFlow.OpenAddServer();
			return;
		}
		if (Method06053())
		{
			Manager.Start();
		}
		gameObject133.SetActive(Manager.enabled && MonoBehaviour047.Method01572() >= 10);
		Method02154(Class214.Method00607("Room") + " " + UnityEngine.Random.Range(0, 99999));
		monoBehaviour147_10.Method00040();
		GameMode[] array = ((!Method06053()) ? Class165.Method03460() : Class165.Method03459());
		for (int i = 0; i < array.Length; i++)
		{
			monoBehaviour147_10.Method03247(array[i].ToString());
		}
		monoBehaviour147_10.Method00577(monoBehaviour147_10.listOfText7[0]);
		Method00870();
	}

	[SpecialName]
	public static int Method06057()
	{
		return monoBehaviour349_1.number735;
	}

	public static void Method02154(string text1616)
	{
		monoBehaviour349_1.monoBehaviour180_9.Method00577(text1616);
	}

	private void Start()
	{
		monoBehaviour349_1 = this;
	}

	public static void Method02148()
	{
		monoBehaviour349_1.Open();
	}

	public void CreateServer()
	{
		if (!Method06053())
		{
			MonoBehaviour065.Method01848(Method02157(), Method02150(), Method02141(), Method02140(), Method00791(), false);
		}
		else if (monoBehaviour147_11.listOfText7.Count > 0)
		{
			Manager.LoadBundle((string)monoBehaviour147_11.Method03263());
			MonoBehaviour065.Method01848(Method02157(), Method02150(), Method02141(), Method02140(), Method00791(), true);
		}
	}
}
