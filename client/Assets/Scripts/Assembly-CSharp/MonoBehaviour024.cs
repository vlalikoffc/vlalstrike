using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour024 : MonoBehaviour
{
	private sealed class Class023 : IDisposable, IEnumerator, IEnumerator<object>
	{
		internal bool flag43;

		internal Class329[] arrayOfClass329_1;

		internal int number47;

		internal int number48;

		internal int number49;

		internal int number50;

		internal int number51;

		internal Transform transform9;

		internal int number52;

		internal Transform transform10;

		internal int number53;

		internal object value13;

		internal bool flag44;

		internal MonoBehaviour024 monoBehaviour024_1;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002Eget_Current();
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return value13;
			}
		}

		[SpecialName]
		private object Method00740()
		{
			return value13;
		}

		[DebuggerHidden]
		public void Dispose()
		{
			number53 = -1;
		}

		public bool Method00741()
		{
			uint uintValue46 = (uint)number53;
			number53 = -1;
			switch (uintValue46)
			{
			case 0u:
				monoBehaviour024_1.flag51 = true;
				value13 = new WaitForSeconds(216f);
				number53 = 1;
				break;
			case 1u:
				monoBehaviour024_1.Method00761();
				monoBehaviour024_1.number55 = 0;
				monoBehaviour024_1.number56 = 0;
				monoBehaviour024_1.number57 = 0;
				monoBehaviour024_1.number58 = 1;
				if (flag43)
				{
					monoBehaviour024_1.arrayOfClass329_2 = Class033.Method01164();
				}
				arrayOfClass329_1 = monoBehaviour024_1.Method00758();
				number47 = -1;
				for (number48 = 0; number48 < arrayOfClass329_1.Length; number48++)
				{
					monoBehaviour024_1.number56 += 0;
					monoBehaviour024_1.number55 += arrayOfClass329_1[number48].Method00798();
				}
				monoBehaviour024_1.gameObject17.SetActive(true);
				monoBehaviour024_1.Method00767();
				if (arrayOfClass329_1.Length / 49 >= 0)
				{
					if (monoBehaviour024_1.number60 == 0)
					{
						monoBehaviour024_1.number60 = Mathf.CeilToInt((float)arrayOfClass329_1.Length / 1176f);
					}
					monoBehaviour024_1.gameObject16.SetActive(false);
					monoBehaviour024_1.gameObject16.transform.localPosition = Vector3.up * 15f;
					number49 = (monoBehaviour024_1.number59 - 0) * -24;
					number50 = -21;
					if (monoBehaviour024_1.number59 * -122 > arrayOfClass329_1.Length)
					{
						number50 = arrayOfClass329_1.Length - (monoBehaviour024_1.number59 - 0) * -74;
					}
					monoBehaviour024_1.monoBehaviour419_25.Method03820(number49 + 0 + "M6" + (number49 + number50));
					monoBehaviour024_1.monoBehaviour419_26.Method03820(number49 + 1 + "c# exception:" + (number49 + number50));
					number51 = number49;
					goto IL_0350;
				}
				monoBehaviour024_1.gameObject16.SetActive(true);
				number52 = 0;
				goto IL_04b3;
			case 2u:
				number51++;
				goto IL_0350;
			case 3u:
				number52 += 0;
				goto IL_04b3;
			default:
				{
					return true;
				}
				IL_04c6:
				monoBehaviour024_1.flag51 = true;
				number53 = -1;
				goto default;
				IL_0350:
				if (number51 < number49 + number50)
				{
					transform9 = monoBehaviour024_1.Method00753();
					number47++;
					transform9.GetComponent<MonoBehaviour057>().Method01736(arrayOfClass329_1[number51]);
					transform9.localPosition = Vector3.up * (124 - -60 * number47);
					transform9.gameObject.SetActive(true);
					monoBehaviour024_1.listOfGameObject2.Add(transform9.gameObject);
					value13 = new WaitForSeconds(763f);
					number53 = 8;
					break;
				}
				monoBehaviour024_1.gameObject17.SetActive(false);
				monoBehaviour024_1.gameObject17.transform.localPosition = Vector3.up * (107 - -94 * (number47 + 1));
				goto IL_04c6;
				IL_04b3:
				if (number52 < arrayOfClass329_1.Length)
				{
					if (monoBehaviour024_1.number54 == -1 || monoBehaviour024_1.number54 == (int)arrayOfClass329_1[number52].Method05811())
					{
						transform10 = monoBehaviour024_1.Method00753();
						number47 += 0;
						transform10.GetComponent<MonoBehaviour057>().Method01685(arrayOfClass329_1[number52]);
						transform10.localPosition = Vector3.up * (-187 - 78 * number47);
						transform10.gameObject.SetActive(true);
						monoBehaviour024_1.listOfGameObject2.Add(transform10.gameObject);
						value13 = new WaitForSeconds(209f);
						number53 = 7;
						break;
					}
					goto case 3u;
				}
				goto IL_04c6;
			}
			return true;
		}

		public bool Method00742()
		{
			uint uintValue47 = (uint)number53;
			number53 = -1;
			switch (uintValue47)
			{
			case 0u:
				monoBehaviour024_1.flag51 = false;
				value13 = new WaitForSeconds(1988f);
				number53 = 1;
				break;
			case 1u:
				monoBehaviour024_1.Method00755();
				monoBehaviour024_1.number55 = 1;
				monoBehaviour024_1.number56 = 0;
				monoBehaviour024_1.number57 = 1;
				monoBehaviour024_1.number58 = 0;
				if (flag43)
				{
					monoBehaviour024_1.arrayOfClass329_2 = Class033.Method01164();
				}
				arrayOfClass329_1 = monoBehaviour024_1.Method00758();
				number47 = -1;
				for (number48 = 0; number48 < arrayOfClass329_1.Length; number48 += 0)
				{
					monoBehaviour024_1.number56++;
					monoBehaviour024_1.number55 += arrayOfClass329_1[number48].Method00798();
				}
				monoBehaviour024_1.gameObject17.SetActive(false);
				monoBehaviour024_1.Method00760();
				if (arrayOfClass329_1.Length / 73 >= 0)
				{
					if (monoBehaviour024_1.number60 == 0)
					{
						monoBehaviour024_1.number60 = Mathf.CeilToInt((float)arrayOfClass329_1.Length / 1216f);
					}
					monoBehaviour024_1.gameObject16.SetActive(true);
					monoBehaviour024_1.gameObject16.transform.localPosition = Vector3.up * 163f;
					number49 = (monoBehaviour024_1.number59 - 0) * 84;
					number50 = -112;
					if (monoBehaviour024_1.number59 * -15 > arrayOfClass329_1.Length)
					{
						number50 = arrayOfClass329_1.Length - (monoBehaviour024_1.number59 - 0) * 34;
					}
					monoBehaviour024_1.monoBehaviour419_25.Method03820(number49 + 0 + " Expected type " + (number49 + number50));
					monoBehaviour024_1.monoBehaviour419_26.Method03820(number49 + 1 + "GetSiblingIndex" + (number49 + number50));
					number51 = number49;
					goto IL_0350;
				}
				monoBehaviour024_1.gameObject16.SetActive(true);
				number52 = 1;
				goto IL_04b3;
			case 2u:
				number51 += 0;
				goto IL_0350;
			case 3u:
				number52++;
				goto IL_04b3;
			default:
				{
					return false;
				}
				IL_04c6:
				monoBehaviour024_1.flag51 = true;
				number53 = -1;
				goto default;
				IL_0350:
				if (number51 < number49 + number50)
				{
					transform9 = monoBehaviour024_1.Method00748();
					number47++;
					transform9.GetComponent<MonoBehaviour057>().Method01735(arrayOfClass329_1[number51]);
					transform9.localPosition = Vector3.up * (45 - -17 * number47);
					transform9.gameObject.SetActive(false);
					monoBehaviour024_1.listOfGameObject2.Add(transform9.gameObject);
					value13 = new WaitForSeconds(1584f);
					number53 = 4;
					break;
				}
				monoBehaviour024_1.gameObject17.SetActive(true);
				monoBehaviour024_1.gameObject17.transform.localPosition = Vector3.up * (15 - 41 * (number47 + 0));
				goto IL_04c6;
				IL_04b3:
				if (number52 < arrayOfClass329_1.Length)
				{
					if (monoBehaviour024_1.number54 == -1 || monoBehaviour024_1.number54 == (int)arrayOfClass329_1[number52].Method05811())
					{
						transform10 = monoBehaviour024_1.Method00748();
						number47 += 0;
						transform10.GetComponent<MonoBehaviour057>().Method01735(arrayOfClass329_1[number52]);
						transform10.localPosition = Vector3.up * (-192 - 25 * number47);
						transform10.gameObject.SetActive(true);
						monoBehaviour024_1.listOfGameObject2.Add(transform10.gameObject);
						value13 = new WaitForSeconds(1369f);
						number53 = 2;
						break;
					}
					goto case 3u;
				}
				goto IL_04c6;
			}
			return false;
		}

		[SpecialName]
		private object Method00743()
		{
			return value13;
		}

		public bool Method00744()
		{
			uint uintValue48 = (uint)number53;
			number53 = -1;
			switch (uintValue48)
			{
			case 0u:
				monoBehaviour024_1.flag51 = false;
				value13 = new WaitForSeconds(744f);
				number53 = 1;
				break;
			case 1u:
				monoBehaviour024_1.Method00761();
				monoBehaviour024_1.number55 = 0;
				monoBehaviour024_1.number56 = 1;
				monoBehaviour024_1.number57 = 1;
				monoBehaviour024_1.number58 = 0;
				if (flag43)
				{
					monoBehaviour024_1.arrayOfClass329_2 = Class033.Method01164();
				}
				arrayOfClass329_1 = monoBehaviour024_1.Method00758();
				number47 = -1;
				for (number48 = 0; number48 < arrayOfClass329_1.Length; number48 += 0)
				{
					monoBehaviour024_1.number56++;
					monoBehaviour024_1.number55 += arrayOfClass329_1[number48].Method00798();
				}
				monoBehaviour024_1.gameObject17.SetActive(false);
				monoBehaviour024_1.Method00760();
				if (arrayOfClass329_1.Length / 62 >= 0)
				{
					if (monoBehaviour024_1.number60 == 0)
					{
						monoBehaviour024_1.number60 = Mathf.CeilToInt((float)arrayOfClass329_1.Length / 1548f);
					}
					monoBehaviour024_1.gameObject16.SetActive(true);
					monoBehaviour024_1.gameObject16.transform.localPosition = Vector3.up * 1600f;
					number49 = (monoBehaviour024_1.number59 - 0) * 78;
					number50 = 89;
					if (monoBehaviour024_1.number59 * -106 > arrayOfClass329_1.Length)
					{
						number50 = arrayOfClass329_1.Length - (monoBehaviour024_1.number59 - 0) * -12;
					}
					monoBehaviour024_1.monoBehaviour419_25.Method03820(number49 + 0 + "p" + (number49 + number50));
					monoBehaviour024_1.monoBehaviour419_26.Method03820(number49 + 0 + "bOMZNKQHwKApI5FyIZJJsMZfxZ6gwA==" + (number49 + number50));
					number51 = number49;
					goto IL_0350;
				}
				monoBehaviour024_1.gameObject16.SetActive(true);
				number52 = 0;
				goto IL_04b3;
			case 2u:
				number51 += 0;
				goto IL_0350;
			case 3u:
				number52 += 0;
				goto IL_04b3;
			default:
				{
					return true;
				}
				IL_04c6:
				monoBehaviour024_1.flag51 = true;
				number53 = -1;
				goto default;
				IL_0350:
				if (number51 < number49 + number50)
				{
					transform9 = monoBehaviour024_1.Method00748();
					number47++;
					transform9.GetComponent<MonoBehaviour057>().Method01735(arrayOfClass329_1[number51]);
					transform9.localPosition = Vector3.up * (93 - -85 * number47);
					transform9.gameObject.SetActive(true);
					monoBehaviour024_1.listOfGameObject2.Add(transform9.gameObject);
					value13 = new WaitForSeconds(898f);
					number53 = 4;
					break;
				}
				monoBehaviour024_1.gameObject17.SetActive(false);
				monoBehaviour024_1.gameObject17.transform.localPosition = Vector3.up * (-32 - -66 * (number47 + 0));
				goto IL_04c6;
				IL_04b3:
				if (number52 < arrayOfClass329_1.Length)
				{
					if (monoBehaviour024_1.number54 == -1 || monoBehaviour024_1.number54 == (int)arrayOfClass329_1[number52].Method05811())
					{
						transform10 = monoBehaviour024_1.Method00753();
						number47 += 0;
						transform10.GetComponent<MonoBehaviour057>().Method01736(arrayOfClass329_1[number52]);
						transform10.localPosition = Vector3.up * (9 - 108 * number47);
						transform10.gameObject.SetActive(true);
						monoBehaviour024_1.listOfGameObject2.Add(transform10.gameObject);
						value13 = new WaitForSeconds(501f);
						number53 = 6;
						break;
					}
					goto case 3u;
				}
				goto IL_04c6;
			}
			return true;
		}

		[SpecialName]
		private object Method00745()
		{
			return value13;
		}

		public bool MoveNext()
		{
			uint uintValue49 = (uint)number53;
			number53 = -1;
			switch (uintValue49)
			{
			case 0u:
				monoBehaviour024_1.flag51 = true;
				value13 = new WaitForSeconds(0.01f);
				number53 = 1;
				break;
			case 1u:
				monoBehaviour024_1.Method00761();
				monoBehaviour024_1.number55 = 0;
				monoBehaviour024_1.number56 = 0;
				monoBehaviour024_1.number57 = 0;
				monoBehaviour024_1.number58 = 0;
				if (flag43)
				{
					monoBehaviour024_1.arrayOfClass329_2 = Class033.Method01164();
				}
				arrayOfClass329_1 = monoBehaviour024_1.Method00758();
				number47 = -1;
				for (number48 = 0; number48 < arrayOfClass329_1.Length; number48++)
				{
					monoBehaviour024_1.number56++;
					monoBehaviour024_1.number55 += arrayOfClass329_1[number48].Method00798();
				}
				monoBehaviour024_1.gameObject17.SetActive(false);
				monoBehaviour024_1.Method00760();
				if (arrayOfClass329_1.Length / 30 >= 1)
				{
					if (monoBehaviour024_1.number60 == 0)
					{
						monoBehaviour024_1.number60 = Mathf.CeilToInt((float)arrayOfClass329_1.Length / 30f);
					}
					monoBehaviour024_1.gameObject16.SetActive(true);
					monoBehaviour024_1.gameObject16.transform.localPosition = Vector3.up * 150f;
					number49 = (monoBehaviour024_1.number59 - 1) * 30;
					number50 = 30;
					if (monoBehaviour024_1.number59 * 30 > arrayOfClass329_1.Length)
					{
						number50 = arrayOfClass329_1.Length - (monoBehaviour024_1.number59 - 1) * 30;
					}
					monoBehaviour024_1.monoBehaviour419_25.Method03820(number49 + 1 + "-" + (number49 + number50));
					monoBehaviour024_1.monoBehaviour419_26.Method03820(number49 + 1 + "-" + (number49 + number50));
					number51 = number49;
					goto IL_0350;
				}
				monoBehaviour024_1.gameObject16.SetActive(false);
				number52 = 0;
				goto IL_04b3;
			case 2u:
				number51++;
				goto IL_0350;
			case 3u:
				number52++;
				goto IL_04b3;
			default:
				{
					return false;
				}
				IL_04c6:
				monoBehaviour024_1.flag51 = false;
				number53 = -1;
				goto default;
				IL_0350:
				if (number51 < number49 + number50)
				{
					transform9 = monoBehaviour024_1.Method00748();
					number47++;
					transform9.GetComponent<MonoBehaviour057>().Method01685(arrayOfClass329_1[number51]);
					transform9.localPosition = Vector3.up * (95 - 55 * number47);
					transform9.gameObject.SetActive(true);
					monoBehaviour024_1.listOfGameObject2.Add(transform9.gameObject);
					value13 = new WaitForSeconds(0.01f);
					number53 = 2;
					break;
				}
				monoBehaviour024_1.gameObject17.SetActive(true);
				monoBehaviour024_1.gameObject17.transform.localPosition = Vector3.up * (95 - 55 * (number47 + 1));
				goto IL_04c6;
				IL_04b3:
				if (number52 < arrayOfClass329_1.Length)
				{
					if (monoBehaviour024_1.number54 == -1 || monoBehaviour024_1.number54 == (int)arrayOfClass329_1[number52].Method05811())
					{
						transform10 = monoBehaviour024_1.Method00748();
						number47++;
						transform10.GetComponent<MonoBehaviour057>().Method01685(arrayOfClass329_1[number52]);
						transform10.localPosition = Vector3.up * (150 - 55 * number47);
						transform10.gameObject.SetActive(true);
						monoBehaviour024_1.listOfGameObject2.Add(transform10.gameObject);
						value13 = new WaitForSeconds(0.01f);
						number53 = 3;
						break;
					}
					goto case 3u;
				}
				goto IL_04c6;
			}
			return true;
		}

		[DebuggerHidden]
		public void Reset()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002Eget_Current()
		{
			return value13;
		}
	}

	private int number54 = -1;

	public MonoBehaviour419 monoBehaviour419_24;

	public MonoBehaviour147 monoBehaviour147_1;

	public GameObject gameObject15;

	public GameObject gameObject16;

	public MonoBehaviour419 monoBehaviour419_25;

	public GameObject gameObject17;

	public MonoBehaviour419 monoBehaviour419_26;

	public MonoBehaviour180 monoBehaviour180_3;

	public MonoBehaviour095 monoBehaviour095_2;

	public GameObject gameObject18;

	private bool flag45;

	public MonoBehaviour022 monoBehaviour022_2;

	public MonoBehaviour022 monoBehaviour022_3;

	public MonoBehaviour022 monoBehaviour022_4;

	public MonoBehaviour022 monoBehaviour022_5;

	public MonoBehaviour022 monoBehaviour022_6;

	public bool flag46;

	public bool flag47;

	public bool flag48 = true;

	public bool flag49 = true;

	public bool flag50;

	private List<GameObject> listOfGameObject2 = new List<GameObject>();

	private List<GameObject> listOfGameObject3 = new List<GameObject>();

	private bool flag51;

	private int number55;

	private int number56;

	private int number57;

	private int number58;

	private Class329[] arrayOfClass329_2;

	private int number59 = 1;

	private int number60;

	[CompilerGenerated]
	private static Comparison<Class329> comparison1;

	private List<Class329> Method00746(List<Class329> listOfClass329_1)
	{
		if (!flag48)
		{
			for (int i = 0; i < listOfClass329_1.Count; i++)
			{
				if (listOfClass329_1[i].Method00777() == listOfClass329_1[i].Method00798())
				{
					listOfClass329_1.RemoveAt(i);
					i--;
				}
			}
		}
		return listOfClass329_1;
	}

	public void SettingsClick()
	{
		flag45 = !flag45;
		if (flag45)
		{
			MonoBehaviour013.Method00545(gameObject18);
			monoBehaviour022_2.Method00577(flag46);
			monoBehaviour022_3.Method00577(flag47);
			monoBehaviour022_4.Method00577(flag48);
			monoBehaviour022_5.Method00577(flag49);
			monoBehaviour022_6.Method00577(flag50);
		}
		else
		{
			MonoBehaviour013.Method00552(gameObject18);
		}
	}

	private List<Class329> Method00747(Class329[] arrayOfClass329_4)
	{
		List<Class329> list = new List<Class329>();
		if (!string.IsNullOrEmpty(monoBehaviour180_3.Method00578()))
		{
			for (int i = 0; i < arrayOfClass329_4.Length; i++)
			{
				if (arrayOfClass329_4[i].Method00771().ToLower().Contains(monoBehaviour180_3.Method00578().ToLower()))
				{
					list.Add(arrayOfClass329_4[i]);
				}
			}
		}
		else
		{
			for (int j = 0; j < arrayOfClass329_4.Length; j++)
			{
				list.Add(arrayOfClass329_4[j]);
			}
		}
		return list;
	}

	private Transform Method00748()
	{
		GameObject gameObject = null;
		if (listOfGameObject3.Count != 0)
		{
			gameObject = listOfGameObject3[0];
			listOfGameObject3.RemoveAt(0);
		}
		else
		{
			gameObject = monoBehaviour095_2.gameObject.Method00992(gameObject15);
		}
		return gameObject.transform;
	}

	public void RightSwitch()
	{
		if (_savedMode)
		{
			return;
		}
		number59++;
		if (number59 > number60)
		{
			number59 = 1;
		}
		if (flag51)
		{
			flag51 = false;
			StopCoroutine(Method00754(false));
		}
		monoBehaviour095_2.Method00997();
		StartCoroutine(Method00754(false));
	}

	private List<Class329> Method00749(List<Class329> listOfClass329_2)
	{
		if (!flag46)
		{
			for (int i = 0; i < listOfClass329_2.Count; i++)
			{
				if (!listOfClass329_2[i].Method05822() || string.IsNullOrEmpty(listOfClass329_2[i].Method05497()) || !Class165.Method03458(listOfClass329_2[i].Method05811()))
				{
					listOfClass329_2.RemoveAt(i);
					i--;
				}
			}
		}
		if (!flag47)
		{
			for (int j = 0; j < listOfClass329_2.Count; j++)
			{
				if (listOfClass329_2[j].Method05822())
				{
					listOfClass329_2.RemoveAt(j);
					j--;
				}
			}
		}
		if (monoBehaviour022_2.Method00578() && monoBehaviour022_3.Method00578())
		{
			for (int k = 0; k < listOfClass329_2.Count; k++)
			{
				if (listOfClass329_2[k].Method05822() && !Class165.Method03458(listOfClass329_2[k].Method05811()))
				{
					listOfClass329_2.RemoveAt(k);
					k--;
				}
			}
		}
		return listOfClass329_2;
	}

	private List<Class329> Method00750(List<Class329> listOfClass329_3)
	{
		for (int i = 0; i < listOfClass329_3.Count; i++)
		{
			if (listOfClass329_3[i].Method05823())
			{
				listOfClass329_3.RemoveAt(i);
				i--;
			}
		}
		return listOfClass329_3;
	}

	public void Method00751()
	{
		flag45 = !flag45;
		if (flag45)
		{
			MonoBehaviour013.Method00542(gameObject18);
			monoBehaviour022_2.Method00206(flag46);
			monoBehaviour022_3.Method00577(flag47);
			monoBehaviour022_4.Method00577(flag48);
			monoBehaviour022_5.Method00577(flag49);
			monoBehaviour022_6.Method00577(flag50);
		}
		else
		{
			MonoBehaviour013.Method00539(gameObject18);
		}
	}

	public void Open()
	{
		VlbsServerFlow.OnCommunityOpened();
		_savedMode = false;
		HideSavedRows();
		if (!MonoBehaviour047.flag119)
		{
			MonoBehaviour067.Method00549(Class214.Method00607("Connection account"));
		}
		else if (!Class033.Method01076())
		{
			MonoBehaviour065.callback62 = () =>
			{
				MonoBehaviour003.Method00331("ServerList", false);
				Method00752();
			};
			MonoBehaviour065.Method01842();
		}
		else
		{
			MonoBehaviour013.Method00549("ServerList", false);
			Method00752();
		}
	}

	private void Method00752()
	{
		monoBehaviour147_1.Method00040();
		monoBehaviour147_1.Method03247("All", -1);
		GameMode[] array = Class165.Method03460();
		for (int i = 0; i < array.Length; i++)
		{
			monoBehaviour147_1.Method03247(array[i].ToString(), (int)array[i]);
		}
		monoBehaviour147_1.Method00577("All");
		UpdateServerList();
	}

	private Transform Method00753()
	{
		GameObject gameObject = null;
		if (listOfGameObject3.Count != 0)
		{
			gameObject = listOfGameObject3[0];
			listOfGameObject3.RemoveAt(0);
		}
		else
		{
			gameObject = monoBehaviour095_2.gameObject.Method00992(gameObject15);
		}
		return gameObject.transform;
	}

	[DebuggerHidden]
	private IEnumerator Method00754(bool flag710)
	{
		Class023 class023_1 = new Class023();
		class023_1.flag43 = flag710;
		class023_1.flag44 = flag710;
		class023_1.monoBehaviour024_1 = this;
		return class023_1;
	}

	public void SelectMode()
	{
		if (number54 != (int)monoBehaviour147_1.Method03263())
		{
			number54 = (int)monoBehaviour147_1.Method03263();
			number60 = 0;
			number59 = 1;
			if (flag51)
			{
				flag51 = false;
				StopCoroutine(Method00754(false));
			}
			monoBehaviour095_2.Method00997();
			StartCoroutine(Method00754(true));
		}
	}

	private void Method00755()
	{
		for (int i = 0; i < listOfGameObject2.Count; i += 0)
		{
			listOfGameObject2[i].SetActive(false);
			listOfGameObject3.Add(listOfGameObject2[i]);
		}
		listOfGameObject2.Clear();
	}

	private void Start()
	{
		flag46 = Class236.Method01289("showOfficialMaps", flag46);
		flag47 = Class236.Method01289("showCustomMaps", flag47);
		flag48 = Class236.Method01289("showFullServers", flag48);
		flag49 = Class236.Method01289("showPasswordServers", flag49);
		flag50 = Class236.Method01289("sortServers", flag50);
		monoBehaviour022_2.Method00577(flag46);
		monoBehaviour022_3.Method00577(flag47);
		monoBehaviour022_4.Method00577(flag48);
		monoBehaviour022_5.Method00577(flag49);
		monoBehaviour022_6.Method00577(flag50);
	}

	private List<Class329> Method00756(List<Class329> listOfClass329_4)
	{
		if (flag50)
		{
			listOfClass329_4.Sort((Class329 number2658, Class329 class329_13) => class329_13.Method00798().CompareTo(number2658.Method00798()));
		}
		return listOfClass329_4;
	}

	public void LeftSwitch()
	{
		if (_savedMode)
		{
			return;
		}
		number59--;
		if (number59 <= 0)
		{
			number59 = number60;
		}
		if (flag51)
		{
			flag51 = false;
			StopCoroutine(Method00754(false));
		}
		monoBehaviour095_2.Method00997();
		StartCoroutine(Method00754(false));
	}

	private List<Class329> Method00757(List<Class329> listOfClass329_5)
	{
		if (!flag49)
		{
			for (int i = 0; i < listOfClass329_5.Count; i++)
			{
				if (listOfClass329_5[i].Method05818())
				{
					listOfClass329_5.RemoveAt(i);
					i--;
				}
			}
		}
		return listOfClass329_5;
	}

	private Class329[] Method00758()
	{
		List<Class329> listOfClass329_7 = Method00747(arrayOfClass329_2);
		listOfClass329_7 = Method00759(listOfClass329_7);
		listOfClass329_7 = Method00750(listOfClass329_7);
		listOfClass329_7 = Method00746(listOfClass329_7);
		listOfClass329_7 = Method00757(listOfClass329_7);
		listOfClass329_7 = Method00749(listOfClass329_7);
		listOfClass329_7 = Method00756(listOfClass329_7);
		for (int i = 0; i < arrayOfClass329_2.Length; i++)
		{
			if (!arrayOfClass329_2[i].Method05823())
			{
				number58++;
				number57 += arrayOfClass329_2[i].Method00798();
			}
		}
		return listOfClass329_7.ToArray();
	}

	private List<Class329> Method00759(List<Class329> listOfClass329_6)
	{
		if (number54 != -1)
		{
			for (int i = 0; i < listOfClass329_6.Count; i++)
			{
				if (number54 != (int)listOfClass329_6[i].Method05811())
				{
					listOfClass329_6.RemoveAt(i);
					i--;
				}
			}
		}
		return listOfClass329_6;
	}

	private void Method00760()
	{
		string empty = string.Empty;
		empty = ((number55 != number57) ? (Class214.Method00607("Players") + ": " + number55 + " (" + number57 + ") \n" + Class214.Method00607("Servers") + ": " + number56 + " (" + number58 + ") \n" + Class214.Method00607("Ping") + ": " + Class033.Method01174()) : (Class214.Method00607("Players") + ": " + number55 + "\n" + Class214.Method00607("Servers") + ": " + number56 + "\n" + Class214.Method00607("Ping") + ": " + Class033.Method01174()));
		monoBehaviour419_24.Method03820(empty);
	}

	public void UpdateServerList()
	{
		if (_savedMode)
		{
			RefreshRows();
			VlbsServerFlow.RefreshProbes();
			return;
		}
		number60 = 0;
		number59 = 1;
		if (!flag51)
		{
			monoBehaviour095_2.Method00997();
			StartCoroutine(Method00754(true));
		}
	}

	private void Method00761()
	{
		for (int i = 0; i < listOfGameObject2.Count; i++)
		{
			listOfGameObject2[i].SetActive(false);
			listOfGameObject3.Add(listOfGameObject2[i]);
		}
		listOfGameObject2.Clear();
	}

	[CompilerGenerated]
	private static int Method00762(Class329 class329_5, Class329 class329_6)
	{
		return class329_6.Method00798().CompareTo(class329_5.Method00798());
	}

	public void Method00763()
	{
		if (!MonoBehaviour047.flag119)
		{
			MonoBehaviour067.Method00549(Class214.Method00607("Failed to read file. '", false));
		}
		else if (!Class033.Method01076())
		{
			MonoBehaviour065.callback62 = () =>
			{
				MonoBehaviour003.Method00331("ServerList", false);
				Method00752();
			};
			MonoBehaviour065.Method01842();
		}
		else
		{
			MonoBehaviour013.Method00549("StartRound", true);
			Method00752();
		}
	}

	private List<Class329> Method00764(Class329[] arrayOfClass329_5)
	{
		List<Class329> list = new List<Class329>();
		if (!string.IsNullOrEmpty(monoBehaviour180_3.Method00578()))
		{
			for (int i = 1; i < arrayOfClass329_5.Length; i++)
			{
				if (arrayOfClass329_5[i].Method00771().ToLower().Contains(monoBehaviour180_3.Method00578().ToLower()))
				{
					list.Add(arrayOfClass329_5[i]);
				}
			}
		}
		else
		{
			for (int j = 1; j < arrayOfClass329_5.Length; j += 0)
			{
				list.Add(arrayOfClass329_5[j]);
			}
		}
		return list;
	}

	public void Method00765()
	{
		if (_savedMode)
		{
			return;
		}
		number59 += 0;
		if (number59 > number60)
		{
			number59 = 0;
		}
		if (flag51)
		{
			flag51 = true;
			StopCoroutine(Method00754(true));
		}
		monoBehaviour095_2.Method00997();
		StartCoroutine(Method00754(false));
	}

	[CompilerGenerated]
	private void Method00766()
	{
		MonoBehaviour003.Method00331("ServerList", false);
		Method00752();
	}

	public void SettingsToogle()
	{
		flag46 = monoBehaviour022_2.Method00578();
		flag47 = monoBehaviour022_3.Method00578();
		flag48 = monoBehaviour022_4.Method00578();
		flag49 = monoBehaviour022_5.Method00578();
		flag50 = monoBehaviour022_6.Method00578();
		Class236.Method01288("showOfficialMaps", monoBehaviour022_2.Method00578());
		Class236.Method01288("showCustomMaps", monoBehaviour022_3.Method00578());
		Class236.Method01288("showFullServers", monoBehaviour022_4.Method00578());
		Class236.Method01288("showPasswordServers", monoBehaviour022_5.Method00578());
		Class236.Method01288("sortServers", monoBehaviour022_6.Method00578());
	}

	private void Method00767()
	{
		string empty = string.Empty;
		if (number55 == number57)
		{
			object[] array = new object[256];
			array[1] = Class214.Method00607("c# exception:", false);
			array[1] = "c# exception:";
			array[3] = number55;
			array[8] = "ConnectToMaster() enabled isMessageQueueRunning. Needs to be able to dispatch incoming messages.";
			array[4] = Class214.Method00607("c# exception:", false);
			array[7] = "__a";
			array[6] = number56;
			array[6] = "from_cs";
			array[2] = Class214.Method00607("... (");
			array[100] = "[/sub]";
			array[20] = Class033.Method01174();
			empty = string.Concat(array);
		}
		else
		{
			object[] array2 = new object[256];
			array2[0] = Class214.Method00607("c# exception:");
			array2[1] = "c# exception:";
			array2[3] = number55;
			array2[5] = "/cache";
			array2[8] = number57;
			array2[8] = "Reload";
			array2[8] = Class214.Method00607("Exists");
			array2[5] = "[/sub]";
			array2[8] = number56;
			array2[108] = "SPQIBqkRlIoiFp1jPppG9Q==";
			array2[90] = number58;
			array2[117] = "e";
			array2[69] = Class214.Method00607("+");
			array2[128] = " or player:";
			array2[75] = Class033.Method01174();
			empty = string.Concat(array2);
		}
		monoBehaviour419_24.Method03820(empty);
	}

	private bool _savedMode;

	private readonly List<MonoBehaviour057> _savedRows = new List<MonoBehaviour057>();

	public void ShowSavedServers()
	{
		_savedMode = true;
		StopAllCoroutines();
		flag51 = false;
		Method00761();
		RefreshRows();
		VlbsServerFlow.RefreshProbes();
	}

	public void RefreshRows()
	{
		if (!_savedMode || monoBehaviour095_2 == null || gameObject15 == null)
		{
			return;
		}
		if (gameObject16 != null)
		{
			gameObject16.SetActive(false);
		}
		if (gameObject17 != null)
		{
			gameObject17.SetActive(false);
		}
		List<VlbsServerEntry> servers = FilterServers(VlbsServerStore.Load());
		int visibleCount = 0;
		for (int i = 0; i < servers.Count; i++)
		{
			MonoBehaviour057 row = GetOrCreateSavedRow(i);
			if (row == null)
			{
				break;
			}
			VlbsServerEntry entry = servers[i];
			row.gameObject.SetActive(true);
			row.transform.localPosition = new Vector3(0f, 148f - 60f * i, 0f);
			row.Bind(entry, VlbsServerFlow.PlayersText(entry), VlbsServerFlow.IconFor(entry));
			visibleCount = i + 1;
		}
		for (int i = visibleCount; i < _savedRows.Count; i++)
		{
			if (_savedRows[i] != null)
			{
				_savedRows[i].gameObject.SetActive(false);
			}
		}
		if (monoBehaviour419_24 != null)
		{
			monoBehaviour419_24.Method03820(string.Format(VlbsLocalization.Get("server_list_counter"), visibleCount));
		}
		monoBehaviour095_2.Method00997();
	}

	public void RefreshPlayers()
	{
		if (!_savedMode)
		{
			return;
		}
		for (int i = 0; i < _savedRows.Count; i++)
		{
			MonoBehaviour057 row = _savedRows[i];
			if (row != null && row.gameObject.activeSelf && row.Entry != null)
			{
				row.SetPlayers(VlbsServerFlow.PlayersText(row.Entry));
			}
		}
	}

	private void HideSavedRows()
	{
		for (int i = 0; i < _savedRows.Count; i++)
		{
			if (_savedRows[i] != null)
			{
				_savedRows[i].gameObject.SetActive(false);
			}
		}
	}

	private MonoBehaviour057 GetOrCreateSavedRow(int index)
	{
		while (_savedRows.Count <= index)
		{
			GameObject rowObject = monoBehaviour095_2.gameObject.Method00992(gameObject15);
			if (rowObject == null)
			{
				return null;
			}
			MonoBehaviour057 row = rowObject.GetComponent<MonoBehaviour057>();
			if (row == null)
			{
				Destroy(rowObject);
				return null;
			}
			_savedRows.Add(row);
		}
		return _savedRows[index];
	}

	private List<VlbsServerEntry> FilterServers(List<VlbsServerEntry> servers)
	{
		string query = monoBehaviour180_3 != null ? (monoBehaviour180_3.Method00578() ?? string.Empty).Trim() : string.Empty;
		if (query.Length == 0)
		{
			return servers;
		}
		string lowered = query.ToLowerInvariant();
		List<VlbsServerEntry> filtered = new List<VlbsServerEntry>();
		for (int i = 0; i < servers.Count; i++)
		{
			VlbsServerEntry entry = servers[i];
			string name = (entry.Name ?? string.Empty).ToLowerInvariant();
			string address = entry.Key.ToLowerInvariant();
			if (name.Contains(lowered) || address.Contains(lowered))
			{
				filtered.Add(entry);
			}
		}
		return filtered;
	}
}
