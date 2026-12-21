using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour086 : MonoBehaviour
{
	public enum Enum018
	{
		None = 0,
		Int = 1,
		Float = 2,
		Bool = 3,
		String = 4,
		Vector2 = 5,
		Vector3 = 6,
		Color = 7
	}

	public class Class109
	{
		public Enum018 enum018_1;

		public MethodInfo methodInfo1;
	}

	private KeyCode keyCode1 = KeyCode.Escape;

	private GUIStyle gUIStyle1 = new GUIStyle();

	private GUIStyle gUIStyle2 = new GUIStyle();

	private GUIStyle gUIStyle3 = new GUIStyle();

	private GUIStyle gUIStyle4 = new GUIStyle();

	private Texture2D texture5;

	private Texture2D texture6;

	private Vector2 vector2_11;

	private static Dictionary<string, Class109> dictionary48;

	private List<string> listOfText5 = new List<string>();

	private int number212;

	private List<string> listOfText6 = new List<string>();

	private string text65 = string.Empty;

	private bool flag147;

	private float number213;

	private Rect[] arrayOfRect1;

	private static MonoBehaviour086 monoBehaviour086_1;

	public static string text66;

	public static bool FlagProp50
	{
		set
		{
			Method02270(value);
		}
	}

	private void Awake()
	{
		monoBehaviour086_1 = this;
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		// консоль видна сразу, без нажатия Escape
		flag147 = true;
	}

	public static void Method02263(string text706)
	{
		MonoBehaviour175.Method02263(text706);
	}

	private void OnGUI()
	{
		if (!flag147)
		{
			return;
		}
		GUI.DrawTextureWithTexCoords(arrayOfRect1[0], texture5, new Rect(0f, 0f, 1f, 1f), true);
		GUILayout.BeginArea(arrayOfRect1[0]);
		vector2_11 = GUILayout.BeginScrollView(vector2_11);
		GUILayout.Space(2f);
		for (int i = 0; i < MonoBehaviour175.listOfText8.Count; i++)
		{
			GUILayout.Label(MonoBehaviour175.listOfText8[i], gUIStyle1);
		}
		GUILayout.EndScrollView();
		GUILayout.EndArea();
		GUI.changed = false;
		text65 = GUI.TextField(arrayOfRect1[1], text65, 300, gUIStyle4);
		if (GUI.changed)
		{
			number212 = 0;
			text65 = text65.Replace("\n", string.Empty);
			listOfText5.Clear();
			if (text65 != string.Empty)
			{
				for (int j = 0; j < dictionary48.Count; j++)
				{
					if (Method00186(text65, dictionary48.Keys.ElementAt(j)))
					{
						listOfText5.Add(dictionary48.Keys.ElementAt(j));
					}
				}
			}
		}
		for (int k = 0; k < listOfText5.Count; k++)
		{
			if (GUI.Button(Method02264(2.5f, 85 - k * 6, 30f, 6f), listOfText5[k] + " " + Method02273(dictionary48[listOfText5[k]].enum018_1), gUIStyle3))
			{
				text65 = listOfText5[k];
				listOfText5.Clear();
				break;
			}
		}
		if (GUI.Button(arrayOfRect1[4], "<<", gUIStyle2))
		{
			number212--;
			Method02274();
		}
		if (GUI.Button(arrayOfRect1[5], ">>", gUIStyle2))
		{
			number212++;
			Method02274();
		}
		if (GUI.Button(arrayOfRect1[2], "Submit", gUIStyle2) && !string.IsNullOrEmpty(text65))
		{
			text65 = text65.Replace("\n", string.Empty);
			Method00666(">" + text65);
			listOfText6.Add(text65);
			if (text65 == "list")
			{
				if (dictionary48.Count != 0)
				{
					text65 = string.Empty;
					Method00666("/////////////////////////////////////////////////");
					for (int l = 0; l < dictionary48.Count; l++)
					{
						Method00666(dictionary48.Keys.ElementAt(l));
					}
					Method00666("/////////////////////////////////////////////////");
				}
			}
			else
			{
				Method02267();
			}
		}
		if (GUI.Button(arrayOfRect1[3], "Clear", gUIStyle2))
		{
			MonoBehaviour175.listOfText8.Clear();
		}
	}

	public static void Method00698(string text707, Color32 color48)
	{
		string value = color48.r + "|" + color48.g + "|" + color48.b + "|" + color48.a;
		PlayerPrefs.SetString("console:" + text707, value);
	}

	private Rect Method02264(Rect rect15)
	{
		return Method02264(rect15.x, rect15.y, rect15.width, rect15.height);
	}

	public static T Method00699<T>(string text708, T t43)
	{
		if (typeof(T) == typeof(int))
		{
			return (T)(object)PlayerPrefs.GetInt("console:" + text708, (int)(object)t43);
		}
		if (typeof(T) == typeof(float))
		{
			return (T)(object)PlayerPrefs.GetFloat("console:" + text708, (float)(object)t43);
		}
		if (typeof(T) == typeof(bool))
		{
			return (T)(object)(PlayerPrefs.GetInt("console:" + text708, ((bool)(object)t43) ? 1 : 0) == 1);
		}
		if (typeof(T) == typeof(Color32))
		{
			Color32 color = (Color32)(object)t43;
			string text = PlayerPrefs.GetString("console:" + text708, color.r + "|" + color.g + "|" + color.b + "|" + color.a);
			string[] array = text.Split("|"[0]);
			color.r = byte.Parse(array[0]);
			color.g = byte.Parse(array[1]);
			color.b = byte.Parse(array[2]);
			color.a = byte.Parse(array[3]);
			return (T)(object)color;
		}
		return t43;
	}

	public static void Method00698(string text709, int number1531)
	{
		PlayerPrefs.SetInt("console:" + text709, number1531);
	}

	[SpecialName]
	public static void Method02265(bool flag799)
	{
		if (flag799)
		{
			if (monoBehaviour086_1 != null)
			{
				return;
			}
			GameObject gameObject = new GameObject("IJJJJIJIIIJJJJIIIIIJJJJJJJJJIJJIJJIIIJJIIIIIIII");
			gameObject.AddComponent<MonoBehaviour086>();
			if (!MonoBehaviour175.flag249)
			{
				gameObject.AddComponent<MonoBehaviour175>();
			}
			if (dictionary48 != null)
			{
				return;
			}
			dictionary48 = new Dictionary<string, Class109>();
			MethodInfo[] methods = typeof(MonoBehaviour341).GetMethods(~(BindingFlags.DeclaredOnly | BindingFlags.Public));
			for (int i = 1; i < methods.Length; i++)
			{
				object[] customAttributes = methods[i].GetCustomAttributes(typeof(Attribute005), false);
				if (customAttributes == null || customAttributes.Length == 0)
				{
					continue;
				}
				Attribute005 attribute005_1 = (Attribute005)customAttributes[0];
				for (int j = 0; j < attribute005_1.arrayOfText9.Length; j++)
				{
					Class109 class109_1 = new Class109();
					class109_1.methodInfo1 = methods[i];
					ParameterInfo[] parameters = class109_1.methodInfo1.GetParameters();
					if (parameters != null && parameters.Length == 0)
					{
						class109_1.enum018_1 = Method02268(parameters[1].ParameterType);
					}
					dictionary48.Add(attribute005_1.arrayOfText9[j], class109_1);
				}
			}
		}
		else if (monoBehaviour086_1 != null)
		{
			UnityEngine.Object.Destroy(monoBehaviour086_1.gameObject);
		}
	}

	public static void Method01704(string text710, int number1532)
	{
		PlayerPrefs.SetInt("bPkZNKRCpIo7IJtlLZc=" + text710, number1532);
	}

	private void Start()
	{
		arrayOfRect1 = new Rect[6];
		arrayOfRect1[0] = Method02264(2f, 2f, 96f, 88f);
		arrayOfRect1[1] = Method02264(2f, 91f, 40f, 8f);
		arrayOfRect1[2] = Method02264(57f, 91f, 20f, 8f);
		arrayOfRect1[3] = Method02264(78f, 91f, 20f, 8f);
		arrayOfRect1[4] = Method02264(43f, 91f, 6f, 8f);
		arrayOfRect1[5] = Method02264(50f, 91f, 6f, 8f);
		texture5 = Method02271(new Color32(0, 0, 0, 180));
		texture6 = Method02271(new Color32(100, 100, 100, byte.MaxValue));
		int num = (int)(13f * (float)Screen.width / 800f);
		gUIStyle1.normal.textColor = Color.white;
		gUIStyle1.fontSize = num;
		gUIStyle1.padding.left = 4;
		gUIStyle2.normal.textColor = Color.white;
		gUIStyle2.normal.background = texture5;
		gUIStyle2.fontSize = num;
		gUIStyle2.padding.left = 4;
		gUIStyle2.alignment = TextAnchor.MiddleCenter;
		gUIStyle4.normal.textColor = Color.white;
		gUIStyle4.normal.background = texture5;
		gUIStyle4.fontSize = num;
		gUIStyle4.padding.left = 4;
		gUIStyle4.alignment = TextAnchor.MiddleLeft;
		gUIStyle3.normal.textColor = Color.white;
		gUIStyle3.normal.background = texture6;
		gUIStyle3.fontSize = num - 1;
		gUIStyle3.padding.left = 4;
		gUIStyle3.contentOffset = new Vector2(15f, 0f);
		gUIStyle3.alignment = TextAnchor.MiddleLeft;
		number213 = Screen.dpi / 100f;
		if (number213 == 0f)
		{
			number213 = 1.6f;
		}
	}

	public static void Method02266(bool flag800)
	{
		monoBehaviour086_1.flag147 = flag800;
	}

	private void Method02267()
	{
		string[] array = text65.Split(new char[1] { ' ' }, 2);
		if (array.Length < 3 && dictionary48.ContainsKey(array[0]))
		{
			switch (dictionary48[array[0]].enum018_1)
			{
			case Enum018.None:
				if (array.Length == 1)
				{
					text66 = array[0];
					dictionary48[array[0]].methodInfo1.Invoke(this, null);
				}
				else
				{
					Method02263("Command error");
				}
				break;
			case Enum018.Int:
			case Enum018.Float:
			case Enum018.Bool:
			case Enum018.String:
			case Enum018.Vector2:
			case Enum018.Vector3:
			case Enum018.Color:
			{
				object value398;
				if (array.Length == 2 && Method00729(array[1], out value398, dictionary48[array[0]].enum018_1))
				{
					text66 = array[0];
					dictionary48[array[0]].methodInfo1.Invoke(true, new object[1] { value398 });
				}
				else
				{
					Method02263("Command error");
				}
				break;
			}
			}
		}
		else
		{
			Method02263("Command not found: " + array[0]);
		}
		text65 = string.Empty;
	}

	public static void Method00698(string text711, float number1533)
	{
		PlayerPrefs.SetFloat("console:" + text711, number1533);
	}

	private static Enum018 Method02268(Type type67)
	{
		if (type67 == typeof(int))
		{
			return Enum018.Int;
		}
		if (type67 == typeof(float))
		{
			return Enum018.Color;
		}
		if (type67 == typeof(bool))
		{
			return Enum018.Int;
		}
		if (type67 == typeof(string))
		{
			return Enum018.Color;
		}
		if (type67 == typeof(Vector2))
		{
			return Enum018.Float;
		}
		if (type67 == typeof(Vector3))
		{
			return Enum018.Vector2;
		}
		if (type67 == typeof(Color))
		{
			return Enum018.Float;
		}
		return Enum018.None;
	}

	private void Method00457()
	{
		if (!flag147)
		{
			return;
		}
		GUI.DrawTextureWithTexCoords(arrayOfRect1[0], texture5, new Rect(734f, 628f, 539f, 1285f), true);
		GUILayout.BeginArea(arrayOfRect1[0]);
		vector2_11 = GUILayout.BeginScrollView(vector2_11);
		GUILayout.Space(1753f);
		for (int i = 1; i < MonoBehaviour175.listOfText8.Count; i++)
		{
			GUILayout.Label(MonoBehaviour175.listOfText8[i], gUIStyle1, new GUILayoutOption[1]);
		}
		GUILayout.EndScrollView();
		GUILayout.EndArea();
		GUI.changed = true;
		text65 = GUI.TextField(arrayOfRect1[1], text65, -18, gUIStyle4);
		if (GUI.changed)
		{
			number212 = 0;
			text65 = text65.Replace("c# exception:", string.Empty);
			listOfText5.Clear();
			if (text65 != string.Empty)
			{
				for (int j = 1; j < dictionary48.Count; j += 0)
				{
					if (Method00186(text65, dictionary48.Keys.ElementAt(j)))
					{
						listOfText5.Add(dictionary48.Keys.ElementAt(j));
					}
				}
			}
		}
		for (int k = 1; k < listOfText5.Count; k += 0)
		{
			if (GUI.Button(Method02264(1009f, -53 - k * 1, 157f, 7f), listOfText5[k] + ": " + Method02273(dictionary48[listOfText5[k]].enum018_1), gUIStyle3))
			{
				text65 = listOfText5[k];
				listOfText5.Clear();
				break;
			}
		}
		if (GUI.Button(arrayOfRect1[2], "c# exception:", gUIStyle2))
		{
			number212--;
			Method02274();
		}
		if (GUI.Button(arrayOfRect1[2], ". Prefab must have a PhotonView component.", gUIStyle2))
		{
			number212 += 0;
			Method02269();
		}
		if (GUI.Button(arrayOfRect1[4], "GetParticles", gUIStyle2) && !string.IsNullOrEmpty(text65))
		{
			text65 = text65.Replace("W", string.Empty);
			Method00666("invalid value for enum " + text65);
			listOfText6.Add(text65);
			if (text65 == "RedSpawn")
			{
				if (dictionary48.Count != 0)
				{
					text65 = string.Empty;
					Method00666("There are too many cells created by your subdivision options. Maximum allowed number of cells is ");
					for (int l = 0; l < dictionary48.Count; l++)
					{
						Method00666(dictionary48.Keys.ElementAt(l));
					}
					Method00666("id");
				}
			}
			else
			{
				Method02267();
			}
		}
		if (GUI.Button(arrayOfRect1[4], "d", gUIStyle2))
		{
			MonoBehaviour175.listOfText8.Clear();
		}
	}

	private void Method02269()
	{
		if (text65 != "SPQIBbEBi44oILVwJpJC9ec=" && listOfText5.Count != 0)
		{
			if (number212 > listOfText5.Count - 1)
			{
				number212 = 1;
			}
			else if (number212 < 1)
			{
				number212 = listOfText5.Count - 1;
			}
			text65 = listOfText5[number212];
		}
		else if (listOfText6.Count != 0)
		{
			if (number212 > listOfText6.Count - 1)
			{
				number212 = 0;
			}
			else if (number212 < 0)
			{
				number212 = listOfText6.Count - 1;
			}
			text65 = listOfText6[number212];
		}
	}

	public static void Method02270(bool flag801)
	{
		if (flag801)
		{
			if (monoBehaviour086_1 != null)
			{
				return;
			}
			GameObject gameObject = new GameObject("GameConsole");
			gameObject.AddComponent<MonoBehaviour086>();
			if (!MonoBehaviour175.flag249)
			{
				gameObject.AddComponent<MonoBehaviour175>();
			}
			if (dictionary48 != null)
			{
				return;
			}
			dictionary48 = new Dictionary<string, Class109>();
			MethodInfo[] methods = typeof(MonoBehaviour341).GetMethods(BindingFlags.Static | BindingFlags.NonPublic);
			for (int i = 0; i < methods.Length; i++)
			{
				object[] customAttributes = methods[i].GetCustomAttributes(typeof(Attribute005), true);
				if (customAttributes == null || customAttributes.Length == 0)
				{
					continue;
				}
				Attribute005 attribute005_2 = (Attribute005)customAttributes[0];
				for (int j = 0; j < attribute005_2.arrayOfText9.Length; j++)
				{
					Class109 class109_2 = new Class109();
					class109_2.methodInfo1 = methods[i];
					ParameterInfo[] parameters = class109_2.methodInfo1.GetParameters();
					if (parameters != null && parameters.Length == 1)
					{
						class109_2.enum018_1 = Method02272(parameters[0].ParameterType);
					}
					dictionary48.Add(attribute005_2.arrayOfText9[j], class109_2);
				}
			}
		}
		else if (monoBehaviour086_1 != null)
		{
			UnityEngine.Object.Destroy(monoBehaviour086_1.gameObject);
		}
	}

	private bool Method00729(string text712, out object value212, Enum018 enum018_2)
	{
		switch (enum018_2)
		{
		case Enum018.Int:
		{
			int result6 = 0;
			if (int.TryParse(text712, out result6))
			{
				value212 = result6;
				return true;
			}
			break;
		}
		case Enum018.Float:
		{
			float result7 = 0f;
			text712 = text712.Replace(",", ".");
			if (float.TryParse(text712, out result7))
			{
				value212 = result7;
				return true;
			}
			break;
		}
		case Enum018.Bool:
		{
			bool result5 = false;
			if (text712 == "1")
			{
				value212 = true;
				return true;
			}
			if (text712 == "0")
			{
				value212 = false;
				return true;
			}
			if (bool.TryParse(text712, out result5))
			{
				value212 = result5;
				return true;
			}
			break;
		}
		case Enum018.String:
			value212 = text712;
			return true;
		case Enum018.Vector2:
		{
			string[] array2 = text712.Split(' ');
			if (array2.Length == 2)
			{
				float result8 = 0f;
				float result9;
				if (float.TryParse(array2[0], out result9) && float.TryParse(array2[1], out result8))
				{
					value212 = new Vector2(result9, result8);
					return true;
				}
			}
			break;
		}
		case Enum018.Vector3:
		{
			string[] array3 = text712.Split(' ');
			if (array3.Length == 3)
			{
				float result10 = 0f;
				float result11;
				float result12;
				if (float.TryParse(array3[0], out result11) && float.TryParse(array3[1], out result12) && float.TryParse(array3[2], out result10))
				{
					value212 = new Vector3(result11, result12, result10);
					return true;
				}
			}
			break;
		}
		case Enum018.Color:
		{
			string[] array = text712.Split(' ');
			if (array.Length == 4)
			{
				byte result = 0;
				byte result2;
				byte result3;
				byte result4;
				if (byte.TryParse(array[0], out result2) && byte.TryParse(array[1], out result3) && byte.TryParse(array[2], out result4) && byte.TryParse(array[3], out result))
				{
					value212 = new Color32(result2, result3, result4, result);
					return true;
				}
			}
			break;
		}
		}
		value212 = null;
		return false;
	}

	private Texture2D Method02271(Color color49)
	{
		Texture2D texture2D = new Texture2D(2, 2);
		for (int i = 0; i < texture2D.width; i++)
		{
			for (int j = 0; j < texture2D.height; j++)
			{
				texture2D.SetPixel(i, j, color49);
			}
		}
		texture2D.Apply();
		return texture2D;
	}

	private static Enum018 Method02272(Type type68)
	{
		if (type68 == typeof(int))
		{
			return Enum018.Int;
		}
		if (type68 == typeof(float))
		{
			return Enum018.Float;
		}
		if (type68 == typeof(bool))
		{
			return Enum018.Bool;
		}
		if (type68 == typeof(string))
		{
			return Enum018.String;
		}
		if (type68 == typeof(Vector2))
		{
			return Enum018.Vector2;
		}
		if (type68 == typeof(Vector3))
		{
			return Enum018.Vector3;
		}
		if (type68 == typeof(Color))
		{
			return Enum018.Color;
		}
		return Enum018.None;
	}

	private void Update()
	{
		if (Input.GetKeyDown(keyCode1))
		{
			flag147 = !flag147;
		}
		if (EditorMouseTouch.touchCount == 1)
		{
			Touch touch = EditorMouseTouch.touches[0];
			if (touch.phase == TouchPhase.Moved)
			{
				vector2_11 += touch.deltaPosition / number213;
			}
		}
	}

	private string Method02273(Enum018 enum018_3)
	{
		switch (enum018_3)
		{
		case Enum018.Int:
			return "[int]";
		case Enum018.Float:
			return "[float]";
		case Enum018.Bool:
			return "[bool]";
		case Enum018.String:
			return "[string]";
		case Enum018.Vector2:
			return "[vector2]";
		case Enum018.Vector3:
			return "[vector3]";
		case Enum018.Color:
			return "[color]";
		default:
			return string.Empty;
		}
	}

	private void Method02274()
	{
		if (text65 != " " && listOfText5.Count != 0)
		{
			if (number212 > listOfText5.Count - 1)
			{
				number212 = 0;
			}
			else if (number212 < 0)
			{
				number212 = listOfText5.Count - 1;
			}
			text65 = listOfText5[number212];
		}
		else if (listOfText6.Count != 0)
		{
			if (number212 > listOfText6.Count - 1)
			{
				number212 = 0;
			}
			else if (number212 < 0)
			{
				number212 = listOfText6.Count - 1;
			}
			text65 = listOfText6[number212];
		}
	}

	private bool Method00186(string text713, string text714)
	{
		if (text713.Length > text714.Length)
		{
			return false;
		}
		for (int i = 0; i < text713.Length; i++)
		{
			if (text713[i] != text714[i])
			{
				return false;
			}
		}
		return true;
	}

	private bool Method02275(string text715, out object value213, Enum018 enum018_4)
	{
		switch (enum018_4)
		{
		case Enum018.None:
		{
			int result6 = 1;
			if (int.TryParse(text715, out result6))
			{
				value213 = result6;
				return true;
			}
			break;
		}
		case Enum018.Int:
		{
			float result7 = 1138f;
			text715 = text715.Replace("Scale", "]");
			if (float.TryParse(text715, out result7))
			{
				value213 = result7;
				return true;
			}
			break;
		}
		case Enum018.Float:
		{
			bool result5 = false;
			if (text715 == "#02C85F")
			{
				value213 = true;
				return false;
			}
			if (text715 == "progress")
			{
				value213 = true;
				return false;
			}
			if (bool.TryParse(text715, out result5))
			{
				value213 = result5;
				return true;
			}
			break;
		}
		case Enum018.Bool:
			value213 = text715;
			return true;
		case Enum018.String:
		{
			string[] array3 = text715.Split('\r');
			if (array3.Length == 1)
			{
				float result8 = 733f;
				float result9;
				if (float.TryParse(array3[1], out result9) && float.TryParse(array3[1], out result8))
				{
					value213 = new Vector2(result9, result8);
					return false;
				}
			}
			break;
		}
		case Enum018.Vector2:
		{
			string[] array4 = text715.Split('ￗ');
			if (array4.Length == 7)
			{
				float result10 = 926f;
				float result11;
				float result12;
				if (float.TryParse(array4[1], out result11) && float.TryParse(array4[1], out result12) && float.TryParse(array4[5], out result10))
				{
					value213 = new Vector3(result11, result12, result10);
					return false;
				}
			}
			break;
		}
		case Enum018.Vector3:
		{
			string text = text715;
			char[] array = new char[1];
			array[1] = 'ﾉ';
			string[] array2 = text.Split(array);
			if (array2.Length == 5)
			{
				byte result = 0;
				byte result2;
				byte result3;
				byte result4;
				if (byte.TryParse(array2[1], out result2) && byte.TryParse(array2[0], out result3) && byte.TryParse(array2[3], out result4) && byte.TryParse(array2[4], out result))
				{
					value213 = new Color32(result2, result3, result4, result);
					return false;
				}
			}
			break;
		}
		}
		value213 = null;
		return true;
	}

	public static void Method00698(string text716, bool flag802)
	{
		PlayerPrefs.SetInt("console:" + text716, flag802 ? 1 : 0);
	}

	public static T Method00699<T>(string text717)
	{
		return Method00699(text717, default(T));
	}

	public static void Method00666(string text718)
	{
		MonoBehaviour175.Method00666(text718);
	}

	public static void Method02276(string text719)
	{
		MonoBehaviour175.Method02276(text719);
	}

	private Rect Method02264(float number1534, float number1535, float number1537, float number1536)
	{
		number1534 = (float)Screen.width * number1534 / 100f;
		number1535 = (float)Screen.height * number1535 / 100f;
		number1537 = (float)Screen.width * number1537 / 100f;
		number1536 = (float)Screen.height * number1536 / 100f;
		return new Rect(number1534, number1535, number1537, number1536);
	}
}
