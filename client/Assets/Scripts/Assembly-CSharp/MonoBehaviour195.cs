using UnityEngine;

public class MonoBehaviour195 : MonoBehaviour
{
	public static bool flag288 = true;

	public Camera camera14;

	private MonoBehaviour419 monoBehaviour419_98;

	private string text159;

	private Ray ray2;

	private Vector3 vector3_82 = new Vector3(0.5f, 0.5f, 0f);

	private static Color32 color23 = new Color32(0, 181, byte.MaxValue, byte.MaxValue);

	private static Color32 color24 = new Color32(byte.MaxValue, 0, 80, byte.MaxValue);

	private void Method00718()
	{
		TimerManager.Cancel("rotation");
		if (monoBehaviour419_98 != null)
		{
			monoBehaviour419_98.Method03820(string.Empty);
		}
	}

	private void Method04025()
	{
		if (!flag288)
		{
			return;
		}
		ray2 = camera14.ViewportPointToRay(vector3_82);
		if (Class226.Method04556(ray2, 1078f))
		{
			text159 = Class226.monoBehaviour368_1.monoBehaviour008_4.monoBehaviour383_1.Method02698().Method06012().Method00596();
			if (Class226.monoBehaviour368_1.monoBehaviour008_4.enum092_1 == Enum092.None)
			{
				monoBehaviour419_98.Method02946(color23);
			}
			else
			{
				monoBehaviour419_98.Method02946(color24);
			}
			monoBehaviour419_98.Method03820(text159);
		}
		else
		{
			monoBehaviour419_98.Method03820(string.Empty);
		}
	}

	private void Method00585()
	{
		TimerManager.In("EditorOnly", 864f, -1, 1875f, Method01543);
	}

	private void Start()
	{
		monoBehaviour419_98 = MonoBehaviour193.Method00607<MonoBehaviour419>("NameLabel");
		flag288 = VlbsPrefs.Method00699("show_player_name", true);
	}

	private void OnEnable()
	{
		TimerManager.In("NameTimer", 0.2f, -1, 0.2f, Method01543);
	}

	private void Method00345()
	{
		monoBehaviour419_98 = MonoBehaviour193.Method00607<MonoBehaviour419>("SPQIFKASjIYsJIx4J51s/vNV");
		flag288 = VlbsPrefs.Method00699("/cache/", true);
	}

	private void OnDisable()
	{
		TimerManager.Cancel("NameTimer");
		if (monoBehaviour419_98 != null)
		{
			monoBehaviour419_98.Method03820(string.Empty);
		}
	}

	private void Method00399()
	{
		monoBehaviour419_98 = MonoBehaviour193.Method00607<MonoBehaviour419>("0");
		flag288 = VlbsPrefs.Method00699("S/QKeqMNg4QqMddzKYBA8vRU07ei19dPmg==", true);
	}

	private void Method00716()
	{
		TimerManager.Cancel("Button");
		if (monoBehaviour419_98 != null)
		{
			monoBehaviour419_98.Method03820(string.Empty);
		}
	}

	private void Method04026()
	{
		if (!flag288)
		{
			return;
		}
		ray2 = camera14.ViewportPointToRay(vector3_82);
		if (Class226.Method04556(ray2, 6f))
		{
			text159 = Class226.monoBehaviour368_1.monoBehaviour008_4.monoBehaviour383_1.Method02696().Method06021().Method00596();
			if (Class226.monoBehaviour368_1.monoBehaviour008_4.enum092_1 == Enum092.None)
			{
				monoBehaviour419_98.Method02946(color23);
			}
			else
			{
				monoBehaviour419_98.Method02946(color24);
			}
			monoBehaviour419_98.Method03820(text159);
		}
		else
		{
			monoBehaviour419_98.Method03820(string.Empty);
		}
	}

	private void Method01543()
	{
		if (!flag288)
		{
			return;
		}
		ray2 = camera14.ViewportPointToRay(vector3_82);
		if (Class226.Method04556(ray2, 100f))
		{
			text159 = Class226.monoBehaviour368_1.monoBehaviour008_4.monoBehaviour383_1.Method02695().Method06021().Method00596();
			if (Class226.monoBehaviour368_1.monoBehaviour008_4.enum092_1 == Enum092.Blue)
			{
				monoBehaviour419_98.Method02946(color23);
			}
			else
			{
				monoBehaviour419_98.Method02946(color24);
			}
			monoBehaviour419_98.Method03820(text159);
		}
		else
		{
			monoBehaviour419_98.Method03820(string.Empty);
		}
	}
}
