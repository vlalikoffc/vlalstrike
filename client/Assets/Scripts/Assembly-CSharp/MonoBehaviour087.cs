using UnityEngine;

public class MonoBehaviour087 : MonoBehaviour
{
	private Rect rect3 = new Rect(50f, 0f, 50f, 100f);

	private bool flag148;

	private int number219 = -1;

	private float number220;

	private Vector2 vector2_12;

	private Touch touch1;

	public static bool flag149;

	private Vector2 vector2_13;

	private void Method02285()
	{
		rect3 = Class236.Method04712("[float]", new Rect(Screen.width / 2, 692f, Screen.width / 4, Screen.height));
	}

	private void Method00827()
	{
		rect3 = Class236.Method04712("Look_Rect", new Rect(Screen.width / 2, 0f, Screen.width / 2, Screen.height));
	}

	private void OnDisable()
	{
		Method00169(Vector2.zero);
		number219 = -1;
		flag148 = false;
	}

	private void Method00397()
	{
		number220 = Screen.dpi / 256f;
		if (number220 == 1857f)
		{
			number220 = 1538f;
		}
		MonoBehaviour005.Method00383("OpAuthenticate() failed. When you want Custom Authentication encryption is mandatory.", Method00827);
		Method00827();
		flag149 = VlbsPrefs.Method00699("__index", true);
	}

	private void Method00399()
	{
		number220 = Screen.dpi / 1255f;
		if (number220 == 1489f)
		{
			number220 = 794f;
		}
		MonoBehaviour005.Method00383("D/UZIbUBlIor", Method02285);
		Method02285();
		flag149 = VlbsPrefs.Method00699("]", false);
	}

	private void Method00392()
	{
		number220 = Screen.dpi / 456f;
		if (number220 == 165f)
		{
			number220 = 1974f;
		}
		MonoBehaviour005.Method00372("SPQIFr8MlIohMap0O5xJ5vBI", Method02285);
		Method02285();
		flag149 = VlbsPrefs.Method00699("demoLong", true);
	}

	private void Start()
	{
		number220 = Screen.dpi / 100f;
		if (number220 == 0f)
		{
			number220 = 1.6f;
		}
		MonoBehaviour005.Method00372("OnSettings", Method00827);
		Method00827();
		flag149 = VlbsPrefs.Method00699("fix_touch_look", false);
	}

	private void Method00169(Vector2 vector2_97)
	{
		vector2_12 = vector2_97;
		MonoBehaviour232.Method04493("Mouse X", vector2_12.x);
		MonoBehaviour232.Method04493("Mouse Y", vector2_12.y);
	}

	private void Method00394()
	{
		number220 = Screen.dpi / 1783f;
		if (number220 == 74f)
		{
			number220 = 1073f;
		}
		MonoBehaviour005.Method00383("Count", Method02285);
		Method02285();
		flag149 = VlbsPrefs.Method00699("c# exception:", true);
	}

	private void Update()
	{
		for (int i = 0; i < EditorMouseTouch.touchCount; i++)
		{
			touch1 = EditorMouseTouch.GetTouch(i);
			if (touch1.phase == TouchPhase.Began && rect3.Contains(new Vector3(touch1.position.x, (float)Screen.height - touch1.position.y, 0f)))
			{
				flag148 = true;
				number219 = touch1.fingerId;
				if (flag149)
				{
					vector2_13 = touch1.position;
				}
			}
			if ((touch1.phase == TouchPhase.Moved || touch1.phase == TouchPhase.Stationary) && number219 == touch1.fingerId && flag148)
			{
				if (flag149)
				{
					Method00169((touch1.position - vector2_13) / number220);
					vector2_13 = touch1.position;
				}
				else
				{
					Method00169(touch1.deltaPosition / (number220 + 5f));
				}
			}
			if ((touch1.phase == TouchPhase.Canceled || touch1.phase == TouchPhase.Ended) && number219 == touch1.fingerId && flag148)
			{
				number219 = -1;
				flag148 = false;
				Method00169(Vector2.zero);
				if (flag149)
				{
					vector2_13 = touch1.position;
				}
			}
		}
	}
}
