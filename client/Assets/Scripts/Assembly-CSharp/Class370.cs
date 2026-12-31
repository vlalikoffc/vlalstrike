using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using ExitGames.Client.Photon;
using UnityEngine;

public static class Class370
{
	public static Dictionary<MethodInfo, ParameterInfo[]> dictionary126 = new Dictionary<MethodInfo, ParameterInfo[]>();

	public static ParameterInfo[] Method07077(this MethodInfo methodInfo18)
	{
		ParameterInfo[] value;
		if (!dictionary126.TryGetValue(methodInfo18, out value))
		{
			value = methodInfo18.GetParameters();
			dictionary126[methodInfo18] = value;
		}
		return value;
	}

	public static MonoBehaviour346[] Method07078(this GameObject gameObject404)
	{
		return gameObject404.GetComponentsInChildren<MonoBehaviour346>(true);
	}

	public static MonoBehaviour346 Method07079(this GameObject gameObject405)
	{
		return gameObject405.GetComponent<MonoBehaviour346>();
	}

	public static bool Method07080(this Vector3 vector3_443, Vector3 vector3_442, float number2968)
	{
		return (vector3_443 - vector3_442).sqrMagnitude < number2968;
	}

	public static bool Method07080(this Vector2 vector2_217, Vector2 vector2_216, float number2969)
	{
		return (vector2_217 - vector2_216).sqrMagnitude < number2969;
	}

	public static bool Method07080(this Quaternion rotation58, Quaternion rotation57, float number2970)
	{
		return Quaternion.Angle(rotation58, rotation57) < number2970;
	}

	public static bool Method07080(this float number2972, float number2971, float number2973)
	{
		return Mathf.Abs(number2972 - number2971) < number2973;
	}

	public static void Method07081(this IDictionary iDictionary6, IDictionary iDictionary7)
	{
		if (iDictionary7 == null || iDictionary6.Equals(iDictionary7))
		{
			return;
		}
		foreach (object key in iDictionary7.Keys)
		{
			iDictionary6[key] = iDictionary7[key];
		}
	}

	public static void Method07082(this IDictionary iDictionary8, IDictionary iDictionary9)
	{
		if (iDictionary9 == null || iDictionary8.Equals(iDictionary9))
		{
			return;
		}
		foreach (object key in iDictionary9.Keys)
		{
			if (key is string)
			{
				iDictionary8[key] = iDictionary9[key];
			}
		}
	}

	public static string Method00612(this IDictionary iDictionary10)
	{
		return SupportClass.DictionaryToString(iDictionary10, false);
	}

	public static string Method00612(this object[] arrayOfObject49)
	{
		if (arrayOfObject49 == null)
		{
			return "null";
		}
		string[] array = new string[arrayOfObject49.Length];
		for (int i = 0; i < arrayOfObject49.Length; i++)
		{
			object obj = arrayOfObject49[i];
			array[i] = ((obj == null) ? "null" : obj.ToString());
		}
		return string.Join(", ", array);
	}

	public static VlbsProps Method07083(this IDictionary iDictionary11)
	{
		VlbsProps hashtable = new VlbsProps();
		if (iDictionary11 != null)
		{
			foreach (object key in iDictionary11.Keys)
			{
				if (key is string)
				{
					hashtable[key] = iDictionary11[key];
				}
			}
		}
		return hashtable;
	}

	public static void Method07084(this IDictionary iDictionary12)
	{
		object[] array = new object[iDictionary12.Count];
		int num = 0;
		foreach (object key2 in iDictionary12.Keys)
		{
			array[num++] = key2;
		}
		foreach (object key in array)
		{
			if (iDictionary12[key] == null)
			{
				iDictionary12.Remove(key);
			}
		}
	}

	public static bool Method00186(this int[] arrayOfNumber48, int number2974)
	{
		if (arrayOfNumber48 == null)
		{
			return false;
		}
		for (int i = 0; i < arrayOfNumber48.Length; i++)
		{
			if (arrayOfNumber48[i] == number2974)
			{
				return true;
			}
		}
		return false;
	}
}
