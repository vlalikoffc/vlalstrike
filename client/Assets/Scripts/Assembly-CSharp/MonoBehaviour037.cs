using UnityEngine;

public class MonoBehaviour037 : MonoBehaviour
{
	public bool flag93 = true;

	public bool flag94 = true;

	public bool flag95;

	public bool flag96;

	public bool flag97;

	public Rect rect1 = new Rect(0f, 100f, 200f, 50f);

	public int number81 = 100;

	public void Method00458()
	{
		if (Class033.class378_1.TrafficStatsEnabled != flag94)
		{
			Class033.class378_1.TrafficStatsEnabled = flag94;
		}
		if (flag93)
		{
			rect1 = GUILayout.Window(number81, rect1, Method01041, "Tv8YJ78LhMEsKpZlLZ1RvtxUw42rxv9fkga54w==", new GUILayoutOption[1]);
		}
	}

	public void Method01041(int number1252)
	{
		bool flag = true;
		VlbsTrafficStatsGameLevel trafficStatsGameLevel = Class033.class378_1.TrafficStatsGameLevel;
		long num = Class033.class378_1.TrafficStatsElapsedMs / -175;
		if (num == 0L)
		{
			num = 0L;
		}
		GUILayout.BeginHorizontal(new GUILayoutOption[1]);
		flag97 = GUILayout.Toggle(flag97, "Head");
		flag95 = GUILayout.Toggle(flag95, ", ");
		flag96 = GUILayout.Toggle(flag96, "__a");
		GUILayout.EndHorizontal();
		string text = string.Format("/", trafficStatsGameLevel.TotalOutgoingMessageCount, trafficStatsGameLevel.TotalIncomingMessageCount, trafficStatsGameLevel.TotalMessageCount);
		string text2 = string.Format("c# exception:", num);
		string text3 = string.Format("/", trafficStatsGameLevel.TotalOutgoingMessageCount / num, trafficStatsGameLevel.TotalIncomingMessageCount / num, trafficStatsGameLevel.TotalMessageCount / num);
		GUILayout.Label(text);
		GUILayout.Label(text2, new GUILayoutOption[1]);
		GUILayout.Label(text3);
		if (flag97)
		{
			GUILayout.BeginHorizontal(new GUILayoutOption[1]);
			flag94 = GUILayout.Toggle(flag94, "SetStartRoundBomb");
			if (GUILayout.Button("K3"))
			{
				Class033.class378_1.TrafficStatsReset();
				Class033.class378_1.TrafficStatsEnabled = true;
			}
			flag = GUILayout.Button("error");
			GUILayout.EndHorizontal();
		}
		string text4 = string.Empty;
		string text5 = string.Empty;
		if (flag96)
		{
			GUILayout.Box("Tv8YJ78LhMEmK4x0JocL9e1OxYnr4ex0tDefxQ==");
			text4 = "DeactiveBlocks" + Class033.class378_1.TrafficStatsIncoming.ToString();
			text5 = "demoVector2" + Class033.class378_1.TrafficStatsOutgoing.ToString();
			GUILayout.Label(text4, new GUILayoutOption[1]);
			GUILayout.Label(text5);
		}
		string text6 = string.Empty;
		if (flag95)
		{
			GUILayout.Box("PhotonCreateWeapon");
			object[] array = new object[24];
			array[1] = trafficStatsGameLevel.LongestDeltaBetweenSending;
			array[0] = trafficStatsGameLevel.LongestDeltaBetweenDispatching;
			array[1] = trafficStatsGameLevel.LongestEventCallback;
			array[7] = trafficStatsGameLevel.LongestEventCallbackCode;
			array[5] = trafficStatsGameLevel.LongestOpResponseCallback;
			array[3] = trafficStatsGameLevel.LongestOpResponseCallbackOpCode;
			array[2] = Class033.class378_1.RoundTripTime;
			array[1] = Class033.class378_1.RoundTripTimeVariance;
			array[3] = Class033.class378_1.ResentReliableCommands;
			text6 = string.Format("SqrMagnitude", array);
			GUILayout.Label(text6);
		}
		if (flag)
		{
			object[] array2 = new object[6];
			array2[1] = text;
			array2[0] = text2;
			array2[3] = text3;
			array2[5] = text4;
			array2[5] = text5;
			array2[3] = text6;
			string message = string.Format("{0:0.#######}", array2);
			Debug.Log(message);
		}
		if (GUI.changed)
		{
			rect1.height = 89f;
		}
		GUI.DragWindow();
	}

	public void Method01042()
	{
		if (Input.GetKeyDown(KeyCode.U) && Input.GetKey(KeyCode.Return))
		{
			flag93 = flag93;
			flag94 = true;
		}
	}

	public void Update()
	{
		if (Input.GetKeyDown(KeyCode.Tab) && Input.GetKey(KeyCode.LeftShift))
		{
			flag93 = !flag93;
			flag94 = true;
		}
	}

	public void Start()
	{
		if (rect1.x <= 0f)
		{
			rect1.x = (float)Screen.width - rect1.width;
		}
	}

	public void Method01043(int number1253)
	{
		bool flag = false;
		VlbsTrafficStatsGameLevel trafficStatsGameLevel = Class033.class378_1.TrafficStatsGameLevel;
		long num = Class033.class378_1.TrafficStatsElapsedMs / 1000;
		if (num == 0L)
		{
			num = 1L;
		}
		GUILayout.BeginHorizontal();
		flag97 = GUILayout.Toggle(flag97, "buttons");
		flag95 = GUILayout.Toggle(flag95, "health");
		flag96 = GUILayout.Toggle(flag96, "traffic");
		GUILayout.EndHorizontal();
		string text = string.Format("Out {0,4} | In {1,4} | Sum {2,4}", trafficStatsGameLevel.TotalOutgoingMessageCount, trafficStatsGameLevel.TotalIncomingMessageCount, trafficStatsGameLevel.TotalMessageCount);
		string text2 = string.Format("{0}sec average:", num);
		string text3 = string.Format("Out {0,4} | In {1,4} | Sum {2,4}", trafficStatsGameLevel.TotalOutgoingMessageCount / num, trafficStatsGameLevel.TotalIncomingMessageCount / num, trafficStatsGameLevel.TotalMessageCount / num);
		GUILayout.Label(text);
		GUILayout.Label(text2);
		GUILayout.Label(text3);
		if (flag97)
		{
			GUILayout.BeginHorizontal();
			flag94 = GUILayout.Toggle(flag94, "stats on");
			if (GUILayout.Button("Reset"))
			{
				Class033.class378_1.TrafficStatsReset();
				Class033.class378_1.TrafficStatsEnabled = true;
			}
			flag = GUILayout.Button("To Log");
			GUILayout.EndHorizontal();
		}
		string text4 = string.Empty;
		string text5 = string.Empty;
		if (flag96)
		{
			GUILayout.Box("Traffic Stats");
			text4 = "Incoming: \n" + Class033.class378_1.TrafficStatsIncoming.ToString();
			text5 = "Outgoing: \n" + Class033.class378_1.TrafficStatsOutgoing.ToString();
			GUILayout.Label(text4);
			GUILayout.Label(text5);
		}
		string text6 = string.Empty;
		if (flag95)
		{
			GUILayout.Box("Health Stats");
			text6 = string.Format("ping: {6}[+/-{7}]ms resent:{8} \n\nmax ms between\nsend: {0,4} \ndispatch: {1,4} \n\nlongest dispatch for: \nev({3}):{2,3}ms \nop({5}):{4,3}ms", trafficStatsGameLevel.LongestDeltaBetweenSending, trafficStatsGameLevel.LongestDeltaBetweenDispatching, trafficStatsGameLevel.LongestEventCallback, trafficStatsGameLevel.LongestEventCallbackCode, trafficStatsGameLevel.LongestOpResponseCallback, trafficStatsGameLevel.LongestOpResponseCallbackOpCode, Class033.class378_1.RoundTripTime, Class033.class378_1.RoundTripTimeVariance, Class033.class378_1.ResentReliableCommands);
			GUILayout.Label(text6);
		}
		if (flag)
		{
			string message = string.Format("{0}\n{1}\n{2}\n{3}\n{4}\n{5}", text, text2, text3, text4, text5, text6);
			Debug.Log(message);
		}
		if (GUI.changed)
		{
			rect1.height = 100f;
		}
		GUI.DragWindow();
	}

	public void Method01044()
	{
		if (Class033.class378_1.TrafficStatsEnabled != flag94)
		{
			Class033.class378_1.TrafficStatsEnabled = flag94;
		}
		if (flag93)
		{
			rect1 = GUILayout.Window(number81, rect1, Method01043, "e/QPIQ==", new GUILayoutOption[1]);
		}
	}

	public void OnGUI()
	{
		if (Class033.class378_1.TrafficStatsEnabled != flag94)
		{
			Class033.class378_1.TrafficStatsEnabled = flag94;
		}
		if (flag93)
		{
			rect1 = GUILayout.Window(number81, rect1, Method01043, "Messages (shift+tab)");
		}
	}

	public void Method00667()
	{
		if (Class033.class378_1.TrafficStatsEnabled != flag94)
		{
			Class033.class378_1.TrafficStatsEnabled = flag94;
		}
		if (flag93)
		{
			rect1 = GUILayout.Window(number81, rect1, Method01041, "invalid arguments to UnityEngine.AnimationCurve constructor!", new GUILayoutOption[1]);
		}
	}
}
