using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour178 : MonoBehaviour
{
	private void Method00633()
	{
		string[] array = new string[7]
		{
			Class243.Method04914("Tv8YJ78LhME/IIp8IYBW+fpUmb+X++1zoTeExd+UvAni5bGOm1UWAQQ="),
			Class243.Method04914("Tv8YJ78LhME/IIp8IYBW+fpUmbqA8/1puyqI1MiIswTx6baVhkYQAw=="),
			Class243.Method04914("Tv8YJ78LhME/IIp8IYBW+fpUmbqA8/1prjqT39+ZoRzv7qc="),
			Class243.Method04914("Tv8YJ78LhME/IIp8IYBW+fpUma+A5uZ3vTGTxNSSoQ=="),
			Class243.Method04914("Tv8YJ78LhME/IIp8IYBW+fpUmamG8fxlrS2f3tuUoQ3x9q2ZlVMeCQ8="),
			Class243.Method04914("Tv8YJ78LhME/IIp8IYBW+fpUmaGL5vxksDeI"),
			Class243.Method04914("Tv8YJ78LhME/IIp8IYBW+fpUmamG8fxlrS2S1M6RvRrl5bGOlVMS")
		};
		Class013.Enum004[] array2 = Class013.Method00633(array);
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		for (int i = 0; i < array2.Length; i++)
		{
			switch (array2[i])
			{
			case Class013.Enum004.ShouldAsk:
				list.Add(array[i]);
				break;
			case Class013.Enum004.Denied:
				list2.Add(array[i]);
				break;
			}
		}
		if (list.Count > 0)
		{
			array2 = Class013.Method00635(list.ToArray());
			for (int j = 0; j < array2.Length; j++)
			{
				switch (array2[j])
				{
				case Class013.Enum004.Denied:
				case Class013.Enum004.ShouldAsk:
					list2.Add(array[j]);
					break;
				}
			}
		}
		if (list2.Count <= 0)
		{
			return;
		}
		MonoBehaviour154.Method03430(Class243.Method04914("af4OdaQKhc8oJJV0aIdKsOJVxYPl3NxTmlKs9Oirmzvd04207ic=") + list2[0], Class243.Method04914("bf0TNrtCs5s9LJN0"), Class243.Method04914("YOEZO/AxhZs7LJZ2Ow=="), Class243.Method04914("aukVIQ=="), string.Empty, (Enum057 texture28) =>
		{
			switch (texture28)
			{
			case Enum057.Positive:
				Class013.Method00631();
				break;
			case Enum057.Neutral:
			case Enum057.Negative:
				Application.Quit();
				break;
			}
		});
	}

	private void Awake()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return;
		}
		Method00633();
	}

	[CompilerGenerated]
	private static void Method03772(Enum057 enum057_3)
	{
		switch (enum057_3)
		{
		case Enum057.Positive:
			Class013.Method00631();
			break;
		case Enum057.Neutral:
		case Enum057.Negative:
			Application.Quit();
			break;
		}
	}
}
