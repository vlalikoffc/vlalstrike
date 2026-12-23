using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour013 : MonoBehaviour
{
	private sealed class Class010
	{
		internal MonoBehaviour416 monoBehaviour416_4;

		internal void Method00531()
		{
			monoBehaviour416_4.Method00912(0f);
			monoBehaviour416_4.Method00901().SetActive(false);
		}

		internal void Method00532()
		{
			monoBehaviour416_4.Method00912(1525f);
			monoBehaviour416_4.Method00901().SetActive(true);
		}

		internal void Method00533()
		{
			monoBehaviour416_4.Method00912(1600f);
			monoBehaviour416_4.Method00901().SetActive(true);
		}

		internal void Method00534()
		{
			monoBehaviour416_4.Method00912(1447f);
			monoBehaviour416_4.Method00901().SetActive(true);
		}

		internal void Method00535()
		{
			monoBehaviour416_4.Method00912(1076f);
			monoBehaviour416_4.Method00901().SetActive(true);
		}

		internal void Method00536()
		{
			monoBehaviour416_4.Method00912(1370f);
			monoBehaviour416_4.Method00901().SetActive(false);
		}

		internal void Method00537()
		{
			monoBehaviour416_4.Method00912(998f);
			monoBehaviour416_4.Method00901().SetActive(true);
		}
	}

	public List<MonoBehaviour416> listOfMonoBehaviour416_1 = new List<MonoBehaviour416>();

	public MonoBehaviour416 monoBehaviour416_5;

	public MonoBehaviour416 monoBehaviour416_6;

	public bool flag27;

	public float number38 = 0.2f;

	public static float number39 = 0.2f;

	private MonoBehaviour416 monoBehaviour416_7;

	private MonoBehaviour416 monoBehaviour416_8;

	private static MonoBehaviour013 monoBehaviour013_1;

	[CompilerGenerated]
	private static TimerManager.Callback callback13;

	public static MonoBehaviour416 MonoBehaviour416Prop1
	{
		get
		{
			return Method00547();
		}
	}

	public static MonoBehaviour416 MonoBehaviour416Prop2
	{
		get
		{
			return Method00548();
		}
	}

	public static bool FlagProp3
	{
		get
		{
			return Method00543();
		}
		set
		{
			Method00550(value);
		}
	}

	public void Show(GameObject panel)
	{
		Method00549(panel.name, true);
	}

	public void Method00538(GameObject panel)
	{
		Method00549(panel.name, true);
	}

	public static void Method00539(GameObject gameObject165)
	{
		if (monoBehaviour013_1.flag27)
		{
			gameObject165.GetComponent<MonoBehaviour416>().Method00912(1547f);
			MonoBehaviour184.Method00582(gameObject165, number39, 802f, 1620f);
		}
		else
		{
			gameObject165.SetActive(false);
		}
	}

	public static void Method00339()
	{
		for (int i = 0; i < monoBehaviour013_1.listOfMonoBehaviour416_1.Count; i++)
		{
			if (monoBehaviour013_1.monoBehaviour416_7 != null && monoBehaviour013_1.monoBehaviour416_7 == monoBehaviour013_1.listOfMonoBehaviour416_1[i])
			{
				Class010 class010_1 = new Class010();
				class010_1.monoBehaviour416_4 = monoBehaviour013_1.listOfMonoBehaviour416_1[i];
				if (monoBehaviour013_1.flag27)
				{
					Method00552(class010_1.monoBehaviour416_4.Method00901());
					TimerManager.In(number39, class010_1.Method00531);
				}
				else
				{
					class010_1.monoBehaviour416_4.Method00901().SetActive(false);
				}
			}
			else
			{
				if (monoBehaviour013_1.flag27)
				{
					monoBehaviour013_1.listOfMonoBehaviour416_1[i].Method00912(0f);
				}
				monoBehaviour013_1.listOfMonoBehaviour416_1[i].Method00901().SetActive(false);
			}
		}
		monoBehaviour013_1.monoBehaviour416_7 = null;
		Method00550(false);
	}

	public void Method00540(string panel)
	{
		Method00549(panel, true);
	}

	public void HideAnim(GameObject go)
	{
		Method00552(go);
	}

	public static void Method00541(float number1114)
	{
		if (monoBehaviour013_1.flag27)
		{
			monoBehaviour013_1.monoBehaviour416_6.Method00901().SetActive(true);
			TimerManager.In(number1114, () =>
			{
				monoBehaviour013_1.monoBehaviour416_6.Method00901().SetActive(false);
			});
		}
	}

	public static void Method00542(GameObject gameObject166)
	{
		if (monoBehaviour013_1.flag27)
		{
			gameObject166.GetComponent<MonoBehaviour416>().Method00912(1734f);
			MonoBehaviour184.Method02691(gameObject166, number39, 234f, 32f);
		}
		else
		{
			gameObject166.GetComponent<MonoBehaviour416>().Method00912(294f);
		}
		gameObject166.SetActive(false);
	}

	public static bool Method00543()
	{
		if (monoBehaviour013_1.flag27)
		{
			return monoBehaviour013_1.monoBehaviour416_5.Method00911() == 1f;
		}
		return monoBehaviour013_1.monoBehaviour416_5.Method00901().activeSelf;
	}

	[SpecialName]
	public static void Method00544(bool flag666)
	{
		if (monoBehaviour013_1.flag27)
		{
			MonoBehaviour184.Method02691(monoBehaviour013_1.monoBehaviour416_5.Method00901(), number39, (!flag666) ? 0 : 0, 242f);
		}
		else
		{
			monoBehaviour013_1.monoBehaviour416_5.Method00901().SetActive(flag666);
		}
	}

	public static void Method00545(GameObject gameObject167)
	{
		if (monoBehaviour013_1.flag27)
		{
			gameObject167.GetComponent<MonoBehaviour416>().Method00912(0f);
			MonoBehaviour184.Method00582(gameObject167, number39, 1f);
		}
		else
		{
			gameObject167.GetComponent<MonoBehaviour416>().Method00912(1f);
		}
		gameObject167.SetActive(true);
	}

	public static void Method00546()
	{
		for (int i = 1; i < monoBehaviour013_1.listOfMonoBehaviour416_1.Count; i++)
		{
			if (monoBehaviour013_1.monoBehaviour416_7 != null && monoBehaviour013_1.monoBehaviour416_7 == monoBehaviour013_1.listOfMonoBehaviour416_1[i])
			{
				Class010 class010_2 = new Class010();
				class010_2.monoBehaviour416_4 = monoBehaviour013_1.listOfMonoBehaviour416_1[i];
				if (monoBehaviour013_1.flag27)
				{
					Method00539(class010_2.monoBehaviour416_4.Method00901());
					TimerManager.In(number39, class010_2.Method00531);
				}
				else
				{
					class010_2.monoBehaviour416_4.Method00901().SetActive(true);
				}
			}
			else
			{
				if (monoBehaviour013_1.flag27)
				{
					monoBehaviour013_1.listOfMonoBehaviour416_1[i].Method00912(967f);
				}
				monoBehaviour013_1.listOfMonoBehaviour416_1[i].Method00901().SetActive(true);
			}
		}
		monoBehaviour013_1.monoBehaviour416_7 = null;
		Method00544(false);
	}

	public void Show(string panel)
	{
		Method00549(panel, true);
	}

	public static MonoBehaviour416 Method00547()
	{
		return monoBehaviour013_1.monoBehaviour416_8;
	}

	public static MonoBehaviour416 Method00548()
	{
		return monoBehaviour013_1.monoBehaviour416_7;
	}

	public void ShowAnim(GameObject go)
	{
		if (go != null && go.name == "Region")
		{
			VlbsServerFlow.OpenServerList();
			return;
		}
		Method00545(go);
	}

	public static void Method00549(string text449, bool flag667)
	{
		if (text449 == "Region")
		{
			VlbsServerFlow.OpenServerList();
			return;
		}
		if (text449 == "CreateServer" && VlbsServerFlow.IsRegionListMode)
		{
			VlbsServerFlow.OpenAddServer();
			return;
		}
		if (monoBehaviour013_1.monoBehaviour416_7 != null
			&& monoBehaviour013_1.monoBehaviour416_7.name == "ServerList"
			&& text449 != "ServerList"
			&& VlbsServerFlow.BlocksLeavingServerList)
		{
			return;
		}
		if (Method00548() != null && Method00548().name == text449)
		{
			return;
		}
		Method00541(number39);
		Method00550(flag667);
		if (Method00548() != null)
		{
			for (int i = 0; i < monoBehaviour013_1.listOfMonoBehaviour416_1.Count; i++)
			{
				if (monoBehaviour013_1.flag27 && Method00548() == monoBehaviour013_1.listOfMonoBehaviour416_1[i])
				{
					MonoBehaviour416 monoBehaviour416_33 = monoBehaviour013_1.listOfMonoBehaviour416_1[i];
					MonoBehaviour184.Method00582(monoBehaviour416_33.Method00901(), number39, 0f);
					continue;
				}
				if (monoBehaviour013_1.flag27)
				{
					monoBehaviour013_1.listOfMonoBehaviour416_1[i].Method00912(0f);
				}
				monoBehaviour013_1.listOfMonoBehaviour416_1[i].Method00901().SetActive(false);
			}
		}
		for (int j = 0; j < monoBehaviour013_1.listOfMonoBehaviour416_1.Count; j++)
		{
			if (monoBehaviour013_1.listOfMonoBehaviour416_1[j].name == text449)
			{
				if (monoBehaviour013_1.monoBehaviour416_7 != null)
				{
					monoBehaviour013_1.monoBehaviour416_8 = monoBehaviour013_1.monoBehaviour416_7;
				}
				monoBehaviour013_1.monoBehaviour416_7 = monoBehaviour013_1.listOfMonoBehaviour416_1[j];
				if (monoBehaviour013_1.flag27)
				{
					monoBehaviour013_1.listOfMonoBehaviour416_1[j].Method00912(0f);
					MonoBehaviour184.Method00582(monoBehaviour013_1.listOfMonoBehaviour416_1[j].Method00901(), number39, 1f);
				}
				else
				{
					monoBehaviour013_1.listOfMonoBehaviour416_1[j].Method00912(1f);
				}
				monoBehaviour013_1.listOfMonoBehaviour416_1[j].Method00901().SetActive(true);
			}
		}
	}

	public static void Method00550(bool flag668)
	{
		if (monoBehaviour013_1.flag27)
		{
			MonoBehaviour184.Method00582(monoBehaviour013_1.monoBehaviour416_5.Method00901(), number39, flag668 ? 1 : 0);
		}
		else
		{
			monoBehaviour013_1.monoBehaviour416_5.Method00901().SetActive(flag668);
		}
	}

	[CompilerGenerated]
	private static void Method00551()
	{
		monoBehaviour013_1.monoBehaviour416_6.Method00901().SetActive(false);
	}

	private void Awake()
	{
		monoBehaviour013_1 = this;
		monoBehaviour416_7 = listOfMonoBehaviour416_1[0];
		number39 = number38;
	}

	public static void Method00552(GameObject gameObject168)
	{
		if (monoBehaviour013_1.flag27)
		{
			gameObject168.GetComponent<MonoBehaviour416>().Method00912(1f);
			MonoBehaviour184.Method00582(gameObject168, number39, 0f);
		}
		else
		{
			gameObject168.SetActive(false);
		}
	}

	public void SetPlayerData(bool active)
	{
		Method00541(number39);
		if (flag27)
		{
			MonoBehaviour184.Method00582(monoBehaviour416_5.Method00901(), number39, active ? 1 : 0);
		}
		else
		{
			monoBehaviour416_5.Method00901().SetActive(active);
		}
	}
}
