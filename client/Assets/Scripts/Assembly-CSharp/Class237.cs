using System;
using System.Text;
using UnityEngine;

public static class Class237
{
	internal enum Enum069 : byte
	{
		Unknown = 0,
		Int = 5,
		UInt = 10,
		String = 15,
		Float = 20,
		Double = 25,
		Long = 30,
		Bool = 35,
		ByteArray = 40,
		Vector2 = 45,
		Vector3 = 50,
		Quaternion = 55,
		Color = 60,
		Rect = 65
	}

	public enum Enum070 : byte
	{
		None = 0,
		Soft = 1,
		Strict = 2
	}

	private const byte byteValue146 = 2;

	private const string text181 = "{not_found}";

	private const string text182 = "|";

	private const char value39 = ':';

	private static bool flag370;

	private static string text183 = "63k3f97xf";

	private static string text184;

	private static uint uintValue1;

	public static Action callback150;

	public static bool flag371;

	public static Action callback151;

	public static Enum070 enum070_1;

	public static bool flag372;

	public static bool flag373;

	private static string text185;

	public static string TextProp46
	{
		get
		{
			return Method04714();
		}
		set
		{
			Method04713(value);
		}
	}

	public static string TextProp47
	{
		get
		{
			return Method04715();
		}
		set
		{
			Method04716(value);
		}
	}

	[Obsolete("This property is obsolete, please use DeviceId instead.")]
	internal static string TextProp48
	{
		get
		{
			return Method04717();
		}
		set
		{
			Method04718(value);
		}
	}

	private static uint uintValueProp1
	{
		get
		{
			return Method04719();
		}
	}

	private static string TextProp49
	{
		get
		{
			return Method04772();
		}
	}

	public static void Method04713(string text1184)
	{
		text183 = text1184;
	}

	public static string Method04714()
	{
		return text183;
	}

	public static string Method04715()
	{
		if (string.IsNullOrEmpty(text184))
		{
			text184 = Method04768();
		}
		return text184;
	}

	public static void Method04716(string text1185)
	{
		text184 = text1185;
	}

	internal static string Method04717()
	{
		return Method04715();
	}

	internal static void Method04718(string text1186)
	{
		Method04716(text1186);
	}

	private static uint Method04719()
	{
		if (uintValue1 == 0)
		{
			uintValue1 = Method04765(Method04715());
		}
		return uintValue1;
	}

	public static void Method04720()
	{
		if (string.IsNullOrEmpty(text184))
		{
			text184 = Method04768();
			uintValue1 = Method04765(text184);
		}
		else
		{
			Debug.LogWarning("[ACTk] ObscuredPrefs.ForceLockToDeviceInit() is called, but device ID is already obtained!");
		}
	}

	[Obsolete("This method is obsolete, use property CryptoKey instead")]
	internal static void Method00075(string text1187)
	{
		Method04713(text1187);
	}

	public static void Method01284(string text1188, int number2173)
	{
		PlayerPrefs.SetString(Method04760(text1188), Method04721(text1188, number2173));
	}

	public static int Method01285(string text1189)
	{
		return Method01285(text1189, 0);
	}

	public static int Method01285(string text1190, int number2174)
	{
		string text = Method04760(text1190);
		if (!PlayerPrefs.HasKey(text) && PlayerPrefs.HasKey(text1190))
		{
			int num = PlayerPrefs.GetInt(text1190, number2174);
			if (!flag371)
			{
				Method01284(text1190, num);
				PlayerPrefs.DeleteKey(text1190);
			}
			return num;
		}
		string text2 = Method04762(text1190, text);
		return (!(text2 == "{not_found}")) ? Method04722(text1190, text2, number2174) : number2174;
	}

	internal static string Method04721(string text1191, int number2175)
	{
		byte[] bytes = BitConverter.GetBytes(number2175);
		return Method04763(text1191, bytes, Enum069.Int);
	}

	internal static int Method04722(string text1192, string text1193, int number2176)
	{
		if (text1193.IndexOf(':') > -1)
		{
			string text = Method04770(text1193);
			if (text == string.Empty)
			{
				return number2176;
			}
			int result;
			int.TryParse(text, out result);
			Method01284(text1192, result);
			return result;
		}
		byte[] array = Method04764(text1192, text1193);
		if (array == null)
		{
			return number2176;
		}
		return BitConverter.ToInt32(array, 0);
	}

	public static void Method04723(string text1194, uint uintValue24)
	{
		PlayerPrefs.SetString(Method04760(text1194), Method04725(text1194, uintValue24));
	}

	public static uint Method04724(string text1195)
	{
		return Method04724(text1195, 0u);
	}

	public static uint Method04724(string text1196, uint uintValue25)
	{
		string text = Method04762(text1196, Method04760(text1196));
		return (!(text == "{not_found}")) ? Method04726(text1196, text, uintValue25) : uintValue25;
	}

	private static string Method04725(string text1197, uint uintValue26)
	{
		byte[] bytes = BitConverter.GetBytes(uintValue26);
		return Method04763(text1197, bytes, Enum069.UInt);
	}

	private static uint Method04726(string text1198, string text1199, uint uintValue27)
	{
		if (text1199.IndexOf(':') > -1)
		{
			string text = Method04770(text1199);
			if (text == string.Empty)
			{
				return uintValue27;
			}
			uint result;
			uint.TryParse(text, out result);
			Method04723(text1198, result);
			return result;
		}
		byte[] array = Method04764(text1198, text1199);
		if (array == null)
		{
			return uintValue27;
		}
		return BitConverter.ToUInt32(array, 0);
	}

	public static void Method01290(string text1200, string text1201)
	{
		PlayerPrefs.SetString(Method04760(text1200), Method04727(text1200, text1201));
	}

	public static string Method00133(string text1202)
	{
		return Method00133(text1202, string.Empty);
	}

	public static string Method00133(string text1203, string text1204)
	{
		string text = Method04760(text1203);
		if (!PlayerPrefs.HasKey(text) && PlayerPrefs.HasKey(text1203))
		{
			string text2 = PlayerPrefs.GetString(text1203, text1204);
			if (!flag371)
			{
				Method01290(text1203, text2);
				PlayerPrefs.DeleteKey(text1203);
			}
			return text2;
		}
		string text3 = Method04762(text1203, text);
		return (!(text3 == "{not_found}")) ? Method04728(text1203, text3, text1204) : text1204;
	}

	internal static string Method04727(string text1205, string text1206)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(text1206);
		return Method04763(text1205, bytes, Enum069.String);
	}

	internal static string Method04728(string text1207, string text1208, string text1209)
	{
		if (text1208.IndexOf(':') > -1)
		{
			string text = Method04770(text1208);
			if (text == string.Empty)
			{
				return text1209;
			}
			Method01290(text1207, text);
			return text;
		}
		byte[] array = Method04764(text1207, text1208);
		if (array == null)
		{
			return text1209;
		}
		return Encoding.UTF8.GetString(array, 0, array.Length);
	}

	public static void Method01286(string text1210, float number2177)
	{
		PlayerPrefs.SetString(Method04760(text1210), Method04729(text1210, number2177));
	}

	public static float Method01287(string text1211)
	{
		return Method01287(text1211, 0f);
	}

	public static float Method01287(string text1212, float number2178)
	{
		string text = Method04760(text1212);
		if (!PlayerPrefs.HasKey(text) && PlayerPrefs.HasKey(text1212))
		{
			float num = PlayerPrefs.GetFloat(text1212, number2178);
			if (!flag371)
			{
				Method01286(text1212, num);
				PlayerPrefs.DeleteKey(text1212);
			}
			return num;
		}
		string text2 = Method04762(text1212, text);
		return (!(text2 == "{not_found}")) ? Method04730(text1212, text2, number2178) : number2178;
	}

	internal static string Method04729(string text1213, float number2179)
	{
		byte[] bytes = BitConverter.GetBytes(number2179);
		return Method04763(text1213, bytes, Enum069.Float);
	}

	internal static float Method04730(string text1214, string text1215, float number2180)
	{
		if (text1215.IndexOf(':') > -1)
		{
			string text = Method04770(text1215);
			if (text == string.Empty)
			{
				return number2180;
			}
			float result;
			float.TryParse(text, out result);
			Method01286(text1214, result);
			return result;
		}
		byte[] array = Method04764(text1214, text1215);
		if (array == null)
		{
			return number2180;
		}
		return BitConverter.ToSingle(array, 0);
	}

	public static void Method04731(string text1216, double doubleValue19)
	{
		PlayerPrefs.SetString(Method04760(text1216), Method04733(text1216, doubleValue19));
	}

	public static double Method04732(string text1217)
	{
		return Method04732(text1217, 0.0);
	}

	public static double Method04732(string text1218, double doubleValue20)
	{
		string text = Method04762(text1218, Method04760(text1218));
		return (!(text == "{not_found}")) ? Method04734(text1218, text, doubleValue20) : doubleValue20;
	}

	private static string Method04733(string text1219, double doubleValue21)
	{
		byte[] bytes = BitConverter.GetBytes(doubleValue21);
		return Method04763(text1219, bytes, Enum069.Double);
	}

	private static double Method04734(string text1220, string text1221, double doubleValue22)
	{
		if (text1221.IndexOf(':') > -1)
		{
			string text = Method04770(text1221);
			if (text == string.Empty)
			{
				return doubleValue22;
			}
			double result;
			double.TryParse(text, out result);
			Method04731(text1220, result);
			return result;
		}
		byte[] array = Method04764(text1220, text1221);
		if (array == null)
		{
			return doubleValue22;
		}
		return BitConverter.ToDouble(array, 0);
	}

	public static void Method04735(string text1222, long longValue50)
	{
		PlayerPrefs.SetString(Method04760(text1222), Method04737(text1222, longValue50));
	}

	public static long Method04736(string text1223)
	{
		return Method04736(text1223, 0L);
	}

	public static long Method04736(string text1224, long longValue51)
	{
		string text = Method04762(text1224, Method04760(text1224));
		return (!(text == "{not_found}")) ? Method04738(text1224, text, longValue51) : longValue51;
	}

	private static string Method04737(string text1225, long longValue52)
	{
		byte[] bytes = BitConverter.GetBytes(longValue52);
		return Method04763(text1225, bytes, Enum069.Long);
	}

	private static long Method04738(string text1226, string text1227, long longValue53)
	{
		if (text1227.IndexOf(':') > -1)
		{
			string text = Method04770(text1227);
			if (text == string.Empty)
			{
				return longValue53;
			}
			long result;
			long.TryParse(text, out result);
			Method04735(text1226, result);
			return result;
		}
		byte[] array = Method04764(text1226, text1227);
		if (array == null)
		{
			return longValue53;
		}
		return BitConverter.ToInt64(array, 0);
	}

	public static void Method01288(string text1228, bool flag1064)
	{
		PlayerPrefs.SetString(Method04760(text1228), Method04739(text1228, flag1064));
	}

	public static bool Method01289(string text1229)
	{
		return Method01289(text1229, false);
	}

	public static bool Method01289(string text1230, bool flag1065)
	{
		string text = Method04762(text1230, Method04760(text1230));
		return (!(text == "{not_found}")) ? Method04740(text1230, text, flag1065) : flag1065;
	}

	private static string Method04739(string text1231, bool flag1066)
	{
		byte[] bytes = BitConverter.GetBytes(flag1066);
		return Method04763(text1231, bytes, Enum069.Bool);
	}

	private static bool Method04740(string text1232, string text1233, bool flag1067)
	{
		if (text1233.IndexOf(':') > -1)
		{
			string text = Method04770(text1233);
			if (text == string.Empty)
			{
				return flag1067;
			}
			int result;
			int.TryParse(text, out result);
			Method01288(text1232, result == 1);
			return result == 1;
		}
		byte[] array = Method04764(text1232, text1233);
		if (array == null)
		{
			return flag1067;
		}
		return BitConverter.ToBoolean(array, 0);
	}

	public static void Method04741(string text1234, byte[] arrayOfbyteValue69)
	{
		PlayerPrefs.SetString(Method04760(text1234), Method04743(text1234, arrayOfbyteValue69));
	}

	public static byte[] Method04742(string text1235)
	{
		return Method04742(text1235, 0, 0);
	}

	public static byte[] Method04742(string text1236, byte byteValue237, int number2181)
	{
		string text = Method04762(text1236, Method04760(text1236));
		if (text == "{not_found}")
		{
			return Method04745(byteValue237, number2181);
		}
		return Method04744(text1236, text, byteValue237, number2181);
	}

	private static string Method04743(string text1237, byte[] arrayOfbyteValue70)
	{
		return Method04763(text1237, arrayOfbyteValue70, Enum069.ByteArray);
	}

	private static byte[] Method04744(string text1238, string text1239, byte byteValue238, int number2182)
	{
		if (text1239.IndexOf(':') > -1)
		{
			string text = Method04770(text1239);
			if (text == string.Empty)
			{
				return Method04745(byteValue238, number2182);
			}
			byte[] bytes = Encoding.UTF8.GetBytes(text);
			Method04741(text1238, bytes);
			return bytes;
		}
		byte[] array = Method04764(text1238, text1239);
		if (array == null)
		{
			return Method04745(byteValue238, number2182);
		}
		return array;
	}

	private static byte[] Method04745(byte byteValue239, int number2183)
	{
		byte[] array = new byte[number2183];
		for (int i = 0; i < number2183; i++)
		{
			array[i] = byteValue239;
		}
		return array;
	}

	public static void Method04711(string text1240, Vector2 vector2_150)
	{
		PlayerPrefs.SetString(Method04760(text1240), Method04746(text1240, vector2_150));
	}

	public static Vector2 Method04710(string text1241)
	{
		return Method04710(text1241, Vector2.zero);
	}

	public static Vector2 Method04710(string text1242, Vector2 vector2_151)
	{
		string text = Method04762(text1242, Method04760(text1242));
		return (!(text == "{not_found}")) ? Method04747(text1242, text, vector2_151) : vector2_151;
	}

	private static string Method04746(string text1243, Vector2 vector2_152)
	{
		byte[] array = new byte[8];
		Buffer.BlockCopy(BitConverter.GetBytes(vector2_152.x), 0, array, 0, 4);
		Buffer.BlockCopy(BitConverter.GetBytes(vector2_152.y), 0, array, 4, 4);
		return Method04763(text1243, array, Enum069.Vector2);
	}

	private static Vector2 Method04747(string text1244, string text1245, Vector2 vector2_153)
	{
		if (text1245.IndexOf(':') > -1)
		{
			string text = Method04770(text1245);
			if (text == string.Empty)
			{
				return vector2_153;
			}
			string[] array = text.Split("|"[0]);
			float result;
			float.TryParse(array[0], out result);
			float result2;
			float.TryParse(array[1], out result2);
			Vector2 vector = new Vector2(result, result2);
			Method04711(text1244, vector);
			return vector;
		}
		byte[] array2 = Method04764(text1244, text1245);
		if (array2 == null)
		{
			return vector2_153;
		}
		Vector2 result3 = default(Vector2);
		result3.x = BitConverter.ToSingle(array2, 0);
		result3.y = BitConverter.ToSingle(array2, 4);
		return result3;
	}

	public static void Method04709(string text1246, Vector3 vector3_330)
	{
		PlayerPrefs.SetString(Method04760(text1246), Method04748(text1246, vector3_330));
	}

	public static Vector3 Method04279(string text1247)
	{
		return Method04279(text1247, Vector3.zero);
	}

	public static Vector3 Method04279(string text1248, Vector3 vector3_331)
	{
		string text = Method04762(text1248, Method04760(text1248));
		return (!(text == "{not_found}")) ? Method04749(text1248, text, vector3_331) : vector3_331;
	}

	private static string Method04748(string text1249, Vector3 vector3_332)
	{
		byte[] array = new byte[12];
		Buffer.BlockCopy(BitConverter.GetBytes(vector3_332.x), 0, array, 0, 4);
		Buffer.BlockCopy(BitConverter.GetBytes(vector3_332.y), 0, array, 4, 4);
		Buffer.BlockCopy(BitConverter.GetBytes(vector3_332.z), 0, array, 8, 4);
		return Method04763(text1249, array, Enum069.Vector3);
	}

	private static Vector3 Method04749(string text1250, string text1251, Vector3 vector3_333)
	{
		if (text1251.IndexOf(':') > -1)
		{
			string text = Method04770(text1251);
			if (text == string.Empty)
			{
				return vector3_333;
			}
			string[] array = text.Split("|"[0]);
			float result;
			float.TryParse(array[0], out result);
			float result2;
			float.TryParse(array[1], out result2);
			float result3;
			float.TryParse(array[2], out result3);
			Vector3 vector = new Vector3(result, result2, result3);
			Method04709(text1250, vector);
			return vector;
		}
		byte[] array2 = Method04764(text1250, text1251);
		if (array2 == null)
		{
			return vector3_333;
		}
		Vector3 result4 = default(Vector3);
		result4.x = BitConverter.ToSingle(array2, 0);
		result4.y = BitConverter.ToSingle(array2, 4);
		result4.z = BitConverter.ToSingle(array2, 8);
		return result4;
	}

	public static void Method04750(string text1252, Quaternion rotation43)
	{
		PlayerPrefs.SetString(Method04760(text1252), Method04752(text1252, rotation43));
	}

	public static Quaternion Method04751(string text1253)
	{
		return Method04751(text1253, Quaternion.identity);
	}

	public static Quaternion Method04751(string text1254, Quaternion rotation44)
	{
		string text = Method04762(text1254, Method04760(text1254));
		return (!(text == "{not_found}")) ? Method04753(text1254, text, rotation44) : rotation44;
	}

	private static string Method04752(string text1255, Quaternion rotation45)
	{
		byte[] array = new byte[16];
		Buffer.BlockCopy(BitConverter.GetBytes(rotation45.x), 0, array, 0, 4);
		Buffer.BlockCopy(BitConverter.GetBytes(rotation45.y), 0, array, 4, 4);
		Buffer.BlockCopy(BitConverter.GetBytes(rotation45.z), 0, array, 8, 4);
		Buffer.BlockCopy(BitConverter.GetBytes(rotation45.w), 0, array, 12, 4);
		return Method04763(text1255, array, Enum069.Quaternion);
	}

	private static Quaternion Method04753(string text1256, string text1257, Quaternion rotation46)
	{
		if (text1257.IndexOf(':') > -1)
		{
			string text = Method04770(text1257);
			if (text == string.Empty)
			{
				return rotation46;
			}
			string[] array = text.Split("|"[0]);
			float result;
			float.TryParse(array[0], out result);
			float result2;
			float.TryParse(array[1], out result2);
			float result3;
			float.TryParse(array[2], out result3);
			float result4;
			float.TryParse(array[3], out result4);
			Quaternion quaternion = new Quaternion(result, result2, result3, result4);
			Method04750(text1256, quaternion);
			return quaternion;
		}
		byte[] array2 = Method04764(text1256, text1257);
		if (array2 == null)
		{
			return rotation46;
		}
		Quaternion result5 = default(Quaternion);
		result5.x = BitConverter.ToSingle(array2, 0);
		result5.y = BitConverter.ToSingle(array2, 4);
		result5.z = BitConverter.ToSingle(array2, 8);
		result5.w = BitConverter.ToSingle(array2, 12);
		return result5;
	}

	public static void Method00518(string text1258, Color32 color84)
	{
		uint uintValue93 = (uint)((color84.a << 24) | (color84.r << 16) | (color84.g << 8) | color84.b);
		PlayerPrefs.SetString(Method04760(text1258), Method04754(text1258, uintValue93));
	}

	public static Color32 Method03604(string text1259)
	{
		return Method03604(text1259, new Color32(0, 0, 0, 1));
	}

	public static Color32 Method03604(string text1260, Color32 color85)
	{
		string text = Method04762(text1260, Method04760(text1260));
		if (text == "{not_found}")
		{
			return color85;
		}
		uint num = Method04726(text1260, text, 16777216u);
		byte a = (byte)(num >> 24);
		byte r = (byte)(num >> 16);
		byte g = (byte)(num >> 8);
		byte b = (byte)num;
		return new Color32(r, g, b, a);
	}

	private static string Method04754(string text1261, uint uintValue28)
	{
		byte[] bytes = BitConverter.GetBytes(uintValue28);
		return Method04763(text1261, bytes, Enum069.Color);
	}

	public static void Method00927(string text1262, Rect rect28)
	{
		PlayerPrefs.SetString(Method04760(text1262), Method04755(text1262, rect28));
	}

	public static Rect Method04712(string text1263)
	{
		return Method04712(text1263, new Rect(0f, 0f, 0f, 0f));
	}

	public static Rect Method04712(string text1264, Rect rect29)
	{
		string text = Method04762(text1264, Method04760(text1264));
		return (!(text == "{not_found}")) ? Method04756(text1264, text, rect29) : rect29;
	}

	private static string Method04755(string text1265, Rect rect30)
	{
		byte[] array = new byte[16];
		Buffer.BlockCopy(BitConverter.GetBytes(rect30.x), 0, array, 0, 4);
		Buffer.BlockCopy(BitConverter.GetBytes(rect30.y), 0, array, 4, 4);
		Buffer.BlockCopy(BitConverter.GetBytes(rect30.width), 0, array, 8, 4);
		Buffer.BlockCopy(BitConverter.GetBytes(rect30.height), 0, array, 12, 4);
		return Method04763(text1265, array, Enum069.Rect);
	}

	private static Rect Method04756(string text1266, string text1267, Rect rect31)
	{
		if (text1267.IndexOf(':') > -1)
		{
			string text = Method04770(text1267);
			if (text == string.Empty)
			{
				return rect31;
			}
			string[] array = text.Split("|"[0]);
			float result;
			float.TryParse(array[0], out result);
			float result2;
			float.TryParse(array[1], out result2);
			float result3;
			float.TryParse(array[2], out result3);
			float result4;
			float.TryParse(array[3], out result4);
			Rect rect = new Rect(result, result2, result3, result4);
			Method00927(text1266, rect);
			return rect;
		}
		byte[] array2 = Method04764(text1266, text1267);
		if (array2 == null)
		{
			return rect31;
		}
		return new Rect
		{
			x = BitConverter.ToSingle(array2, 0),
			y = BitConverter.ToSingle(array2, 4),
			width = BitConverter.ToSingle(array2, 8),
			height = BitConverter.ToSingle(array2, 12)
		};
	}

	public static void Method04757(string text1268, string text1269)
	{
		PlayerPrefs.SetString(Method04760(text1268), text1269);
	}

	public static string Method04758(string text1270)
	{
		string key = Method04760(text1270);
		return PlayerPrefs.GetString(key);
	}

	internal static Enum069 Method04759(string text1271)
	{
		Enum069 result = Enum069.Unknown;
		byte[] array;
		try
		{
			array = Convert.FromBase64String(text1271);
		}
		catch (Exception)
		{
			return result;
		}
		if (array.Length < 7)
		{
			return result;
		}
		int num = array.Length;
		result = (Enum069)array[num - 7];
		byte b = array[num - 6];
		if (b > 10)
		{
			result = Enum069.Unknown;
		}
		return result;
	}

	private static string XorWithKey(string text, string key)
	{
		if (string.IsNullOrEmpty(text))
			return string.Empty;
		// при пустом ключе старый ObscuredString.Method00090 брал встроенную константу
		if (string.IsNullOrEmpty(key))
			key = "4441";
		int keyLength = key.Length;
		char[] chars = new char[text.Length];
		for (int i = 0; i < text.Length; i++)
			chars[i] = (char)(text[i] ^ key[i % keyLength]);
		return new string(chars);
	}

	internal static string Method04760(string text1272)
	{
		text1272 = XorWithKey(text1272, text183);
		text1272 = Convert.ToBase64String(Encoding.UTF8.GetBytes(text1272));
		return text1272;
	}

	public static bool Method01282(string text1273)
	{
		return PlayerPrefs.HasKey(text1273) || PlayerPrefs.HasKey(Method04760(text1273));
	}

	public static void Method01283(string text1274)
	{
		PlayerPrefs.DeleteKey(Method04760(text1274));
		if (!flag371)
		{
			PlayerPrefs.DeleteKey(text1274);
		}
	}

	public static void Method04761()
	{
		PlayerPrefs.DeleteAll();
	}

	public static void Method00698()
	{
		PlayerPrefs.Save();
	}

	private static string Method04762(string text1275, string text1276)
	{
		string text = PlayerPrefs.GetString(text1276, "{not_found}");
		if (text == "{not_found}" && PlayerPrefs.HasKey(text1275))
		{
			Debug.LogWarning("[ACTk] Are you trying to read regular PlayerPrefs data using ObscuredPrefs (key = " + text1275 + ")?");
		}
		return text;
	}

	private static string Method04763(string text1277, byte[] arrayOfbyteValue71, Enum069 enum069_1)
	{
		int num = arrayOfbyteValue71.Length;
		byte[] src = Method04769(arrayOfbyteValue71, num, text1277 + text183);
		uint num2 = Class322.Method06188(arrayOfbyteValue71, num, 0u);
		byte[] src2 = new byte[4]
		{
			(byte)(num2 & 0xFF),
			(byte)((num2 >> 8) & 0xFF),
			(byte)((num2 >> 16) & 0xFF),
			(byte)((num2 >> 24) & 0xFF)
		};
		byte[] array = null;
		int num3;
		if (enum070_1 != Enum070.None)
		{
			num3 = num + 11;
			uint num4 = Method04719();
			array = new byte[4]
			{
				(byte)(num4 & 0xFF),
				(byte)((num4 >> 8) & 0xFF),
				(byte)((num4 >> 16) & 0xFF),
				(byte)((num4 >> 24) & 0xFF)
			};
		}
		else
		{
			num3 = num + 7;
		}
		byte[] array2 = new byte[num3];
		Buffer.BlockCopy(src, 0, array2, 0, num);
		if (array != null)
		{
			Buffer.BlockCopy(array, 0, array2, num, 4);
		}
		array2[num3 - 7] = (byte)enum069_1;
		array2[num3 - 6] = 2;
		array2[num3 - 5] = (byte)enum070_1;
		Buffer.BlockCopy(src2, 0, array2, num3 - 4, 4);
		return Convert.ToBase64String(array2);
	}

	internal static byte[] Method04764(string text1278, string text1279)
	{
		byte[] array;
		try
		{
			array = Convert.FromBase64String(text1279);
		}
		catch (Exception)
		{
			Method04766();
			return null;
		}
		if (array.Length <= 0)
		{
			Method04766();
			return null;
		}
		int num = array.Length;
		byte b = array[num - 6];
		if (b != 2)
		{
			Method04766();
			return null;
		}
		Enum070 enum070_2 = (Enum070)array[num - 5];
		byte[] array2 = new byte[4];
		Buffer.BlockCopy(array, num - 4, array2, 0, 4);
		uint num2 = (uint)(array2[0] | (array2[1] << 8) | (array2[2] << 16) | (array2[3] << 24));
		uint num3 = 0u;
		int num4;
		if (enum070_2 != Enum070.None)
		{
			num4 = num - 11;
			if (enum070_1 != Enum070.None)
			{
				byte[] array3 = new byte[4];
				Buffer.BlockCopy(array, num4, array3, 0, 4);
				num3 = (uint)(array3[0] | (array3[1] << 8) | (array3[2] << 16) | (array3[3] << 24));
			}
		}
		else
		{
			num4 = num - 7;
		}
		byte[] array4 = new byte[num4];
		Buffer.BlockCopy(array, 0, array4, 0, num4);
		byte[] array5 = Method04769(array4, num4, text1278 + text183);
		uint num5 = Class322.Method06188(array5, num4, 0u);
		if (num5 != num2)
		{
			Method04766();
			return null;
		}
		if (enum070_1 == Enum070.Strict && num3 == 0 && !flag373 && !flag372)
		{
			return null;
		}
		if (num3 != 0 && !flag373)
		{
			uint num6 = Method04719();
			if (num3 != num6)
			{
				Method04767();
				if (!flag372)
				{
					return null;
				}
			}
		}
		return array5;
	}

	private static uint Method04765(string text1280)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(text1280 + text183);
		return Class322.Method06188(bytes, bytes.Length, 0u);
	}

	private static void Method04766()
	{
		if (callback150 != null)
		{
			callback150();
			callback150 = null;
		}
	}

	private static void Method04767()
	{
		if (callback151 != null && !flag370)
		{
			flag370 = true;
			callback151();
		}
	}

	private static string Method04768()
	{
		string text = string.Empty;
		if (string.IsNullOrEmpty(text))
		{
			text = SystemInfo.deviceUniqueIdentifier;
		}
		return text;
	}

	private static byte[] Method04769(byte[] arrayOfbyteValue72, int number2184, string text1281)
	{
		int length = text1281.Length;
		byte[] array = new byte[number2184];
		for (int i = 0; i < number2184; i++)
		{
			array[i] = (byte)(arrayOfbyteValue72[i] ^ text1281[i % length]);
		}
		return array;
	}

	private static string Method04770(string text1282)
	{
		string[] array = text1282.Split(':');
		if (array.Length < 2)
		{
			Method04766();
			return string.Empty;
		}
		string text = array[0];
		string text2 = array[1];
		byte[] array2;
		try
		{
			array2 = Convert.FromBase64String(text);
		}
		catch
		{
			Method04766();
			return string.Empty;
		}
		string text2045 = Encoding.UTF8.GetString(array2, 0, array2.Length);
		string result = XorWithKey(text2045, text183);
		if (array.Length == 3)
		{
			if (text2 != Method04771(text + Method04772()))
			{
				Method04766();
			}
		}
		else if (array.Length == 2)
		{
			if (text2 != Method04771(text))
			{
				Method04766();
			}
		}
		else
		{
			Method04766();
		}
		if (enum070_1 != Enum070.None && !flag373)
		{
			if (array.Length >= 3)
			{
				string text3 = array[2];
				if (text3 != Method04772())
				{
					if (!flag372)
					{
						result = string.Empty;
					}
					Method04767();
				}
			}
			else if (enum070_1 == Enum070.Strict)
			{
				if (!flag372)
				{
					result = string.Empty;
				}
				Method04767();
			}
			else if (text2 != Method04771(text))
			{
				if (!flag372)
				{
					result = string.Empty;
				}
				Method04767();
			}
		}
		return result;
	}

	private static string Method04771(string text1283)
	{
		int num = 0;
		byte[] bytes = Encoding.UTF8.GetBytes(text1283 + text183);
		int num2 = bytes.Length;
		int num3 = text183.Length ^ 0x40;
		for (int i = 0; i < num2; i++)
		{
			byte b = bytes[i];
			num += b + b * (i + num3) % 3;
		}
		return num.ToString("X2");
	}

	private static string Method04772()
	{
		if (string.IsNullOrEmpty(text185))
		{
			text185 = Method04771(Method04715());
		}
		return text185;
	}
}
