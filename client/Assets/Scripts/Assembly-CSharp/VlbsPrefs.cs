using UnityEngine;

// Перенесено 1:1 из удалённой MonoBehaviour086: ключи и формат PlayerPrefs сохранены.
public static class VlbsPrefs
{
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

    public static T Method00699<T>(string text717)
    {
        return Method00699(text717, default(T));
    }

    public static void Method00698(string text707, Color32 color48)
    {
        string value = color48.r + "|" + color48.g + "|" + color48.b + "|" + color48.a;
        PlayerPrefs.SetString("console:" + text707, value);
    }

    public static void Method00698(string text709, int number1531)
    {
        PlayerPrefs.SetInt("console:" + text709, number1531);
    }

    public static void Method00698(string text711, float number1533)
    {
        PlayerPrefs.SetFloat("console:" + text711, number1533);
    }

    public static void Method00698(string text716, bool flag802)
    {
        PlayerPrefs.SetInt("console:" + text716, flag802 ? 1 : 0);
    }

    public static void Method01704(string text710, int number1532)
    {
        PlayerPrefs.SetInt("bPkZNKRCpIo7IJtlLZc=" + text710, number1532);
    }
}
