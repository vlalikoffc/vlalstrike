using System.Collections.Generic;
using FreeJSON;
using UnityEngine;

public class Class280
{
	public static bool flag418 = false;

	private static Dictionary<GameMode, List<string>> dictionary88 = new Dictionary<GameMode, List<string>>();

	private static List<string> listOfText13 = new List<string>();

	public static List<string> Method05484(GameMode gameMode20)
	{
		Method00385();
		return dictionary88[gameMode20];
	}

	public static bool Method05485(string text1417)
	{
		Method00385();
		return listOfText13.Contains(text1417);
	}

	public static bool Method05486(GameMode gameMode21)
	{
		return Method05486(gameMode21, Method05497());
	}

	public static string Method05487(GameMode gameMode22)
	{
		return Method05492(gameMode22, Method05497());
	}

	private static string Method05488(string text1418)
	{
		string text = Class243.Method04915(text1418, Class243.text187, true);
		return text.Replace("/", "#");
	}

	public static string Method05489(GameMode gameMode23)
	{
		return Method05492(gameMode23, Method05497());
	}

	public static List<string> Method05490()
	{
		Method00385();
		return listOfText13;
	}

	public static bool Method05491(string text1419)
	{
		Method00385();
		return listOfText13.Contains(text1419);
	}

	public static string Method05492(GameMode gameMode24)
	{
		return Method05492(gameMode24, Method05497());
	}

	public static bool Method05486(GameMode gameMode25, string text1420)
	{
		List<string> list = Method05484(gameMode25);
		return list.Contains(text1420);
	}

	public static List<string> Method05493(GameMode gameMode26)
	{
		Method00385();
		return dictionary88[gameMode26];
	}

	public static bool Method05494(string text1421)
	{
		Method00385();
		return listOfText13.Contains(text1421);
	}

	public static void Method05495(string text1422)
	{
		Application.LoadLevel(text1422);
	}

	public static string Method05492(GameMode gameMode27, string text1423)
	{
		Method00385();
		if (flag418)
		{
			return text1423;
		}
		List<string> list = dictionary88[gameMode27];
		for (int i = 0; i < list.Count; i++)
		{
			if (text1423 == list[i])
			{
				if (list.Count - 1 == i)
				{
					return list[0];
				}
				return list[i + 1];
			}
		}
		return string.Empty;
	}

	public static string Method05499(GameMode mode, string currentMap, string previousMap)
	{
		Method00385();
		if (flag418)
		{
			return currentMap;
		}
		if (!dictionary88.ContainsKey(mode))
		{
			return string.Empty;
		}
		List<string> maps = Method05484(mode);
		if (maps == null || maps.Count == 0)
		{
			return string.Empty;
		}
		if (maps.Count == 1)
		{
			return maps[0];
		}
		if (!maps.Contains(currentMap))
		{
			return maps[Random.Range(0, maps.Count)];
		}
		List<string> candidates = CollectMapsExcept(maps, currentMap, previousMap);
		if (candidates.Count > 0)
		{
			return candidates[Random.Range(0, candidates.Count)];
		}
		// В режиме из двух карт предыдущая неизбежно повторится — берём другую относительно текущей.
		if (maps.Count == 2)
		{
			if (maps[0] == currentMap)
			{
				return maps[1];
			}
			return maps[0];
		}
		// Список с дублями целиком состоит из текущей и предыдущей карт — берём любую не текущую.
		candidates = CollectMapsExcept(maps, currentMap, null);
		if (candidates.Count > 0)
		{
			return candidates[Random.Range(0, candidates.Count)];
		}
		return maps[Random.Range(0, maps.Count)];
	}

	private static List<string> CollectMapsExcept(List<string> maps, string firstExcluded, string secondExcluded)
	{
		List<string> candidates = new List<string>();
		for (int i = 0; i < maps.Count; i++)
		{
			if (maps[i] != firstExcluded && maps[i] != secondExcluded)
			{
				candidates.Add(maps[i]);
			}
		}
		return candidates;
	}

	public static void Method00385()
	{
		if (dictionary88.Count != 0)
		{
			return;
		}
		TextAsset textAsset = Resources.Load("Others/SceneManager") as TextAsset;
		JsonArray jsonArray = JsonArray.Parse(Class243.Method04914(textAsset.text));
		for (int i = 0; i < jsonArray.Length; i++)
		{
			GameMode key = jsonArray.Get<JsonObject>(i).Get<GameMode>("GameMode");
			List<string> list = new List<string>();
			JsonArray jsonArray2 = jsonArray.Get<JsonObject>(i).Get<JsonArray>("Scenes");
			for (int j = 0; j < jsonArray2.Length; j++)
			{
				list.Add(jsonArray2.Get<string>(j));
				if (!listOfText13.Contains(jsonArray2.Get<string>(j)))
				{
					listOfText13.Add(jsonArray2.Get<string>(j));
				}
			}
			dictionary88.Add(key, list);
		}
	}

	public static List<string> Method05496(GameMode gameMode28)
	{
		Method00385();
		return dictionary88[gameMode28];
	}

	public static string Method05497()
	{
		return Application.loadedLevelName;
	}
}
