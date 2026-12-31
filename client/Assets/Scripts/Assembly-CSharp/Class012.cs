using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Class012 : IComparable<Class012>, IComparable<int>, IEquatable<Class012>, IEquatable<int>
{
	private int number44 = -1;

	private string text23 = string.Empty;

	public readonly bool flag29;

	public object value6;

	private string text24;

	private bool flag30;

	private VlbsProps hashtable1;

	public int NumberProp5
	{
		get
		{
			return Method00620();
		}
	}

	public string TextProp5
	{
		get
		{
			return Method00599();
		}
		set
		{
			Method00609(value);
		}
	}

	public string TextProp6
	{
		get
		{
			return Method00596();
		}
		internal set
		{
			Method00605(value);
		}
	}

	public bool FlagProp4
	{
		get
		{
			return Method00617();
		}
	}

	public bool FlagProp5
	{
		get
		{
			return Method00614();
		}
		set
		{
			Method00588(value);
		}
	}

	public VlbsProps HashtableProp1
	{
		get
		{
			return Method00608();
		}
		internal set
		{
			Method00595(value);
		}
	}

	public VlbsProps HashtableProp2
	{
		get
		{
			return Method00616();
		}
	}

	[Obsolete("Please use NickName (updated case for naming).")]
	public string TextProp7
	{
		get
		{
			return Method00611();
		}
		set
		{
			Method00613(value);
		}
	}

	[Obsolete("Please use UserId (updated case for naming).")]
	public string TextProp8
	{
		get
		{
			return Method00597();
		}
		internal set
		{
			Method00591(value);
		}
	}

	[Obsolete("Please use IsLocal (updated case for naming).")]
	public bool FlagProp6
	{
		get
		{
			return Method00590();
		}
	}

	[Obsolete("Please use IsMasterClient (updated case for naming).")]
	public bool FlagProp7
	{
		get
		{
			return Method00622();
		}
	}

	[Obsolete("Please use IsInactive (updated case for naming).")]
	public bool FlagProp8
	{
		get
		{
			return Method00603();
		}
		set
		{
			Method00606(value);
		}
	}

	[Obsolete("Please use CustomProperties (updated case for naming).")]
	public VlbsProps HashtableProp3
	{
		get
		{
			return Method00610();
		}
		internal set
		{
			Method00593(value);
		}
	}

	[Obsolete("Please use AllProperties (updated case for naming).")]
	public VlbsProps HashtableProp4
	{
		get
		{
			return Method00618();
		}
	}

	public void Method00588(bool flag671)
	{
		flag30 = flag671;
	}

	public static Class012 Method00589(int number1132)
	{
		if (Class033.class378_1 != null)
		{
			return Class033.class378_1.Method07293(number1132);
		}
		return null;
	}

	public bool Method00590()
	{
		return flag29;
	}

	internal void Method00591(string text456)
	{
		Method00605(text456);
	}

	internal void Method00592(int number1133)
	{
		if (!flag29)
		{
			Debug.LogError("ERROR You should never change PhotonPlayer IDs!");
		}
		else
		{
			number44 = number1133;
		}
	}

	internal void Method00593(VlbsProps hashtable7)
	{
		Method00595(hashtable7);
	}

	public Class012 Method00594()
	{
		return Method00601(Method00620());
	}

	internal void Method00595(VlbsProps hashtable8)
	{
		hashtable1 = hashtable8;
	}

	public int CompareTo(Class012 class012_33)
	{
		if (class012_33 == null)
		{
			return 0;
		}
		return GetHashCode().CompareTo(class012_33.GetHashCode());
	}

	public string Method00596()
	{
		return text24;
	}

	public string Method00597()
	{
		return Method00596();
	}

	public override string ToString()
	{
		if (string.IsNullOrEmpty(Method00599()))
		{
			return string.Format("#{0:00}{1}{2}", Method00620(), (!Method00614()) ? " " : " (inactive)", (!Method00617()) ? string.Empty : "(master)");
		}
		return string.Format("'{0}'{1}{2}", Method00599(), (!Method00614()) ? " " : " (inactive)", (!Method00617()) ? string.Empty : "(master)");
	}

	public int Method00598(Class012 class012_34)
	{
		if (class012_34 == null)
		{
			return 0;
		}
		return GetHashCode().CompareTo(class012_34.GetHashCode());
	}

	public string Method00599()
	{
		return text23;
	}

	internal void Method00600(VlbsProps hashtable9)
	{
		if (hashtable9 != null && hashtable9.Count != 0 && !Method00608().Equals(hashtable9))
		{
			if (hashtable9.ContainsKey(byte.MaxValue))
			{
				text23 = (string)hashtable9[byte.MaxValue];
			}
			if (hashtable9.ContainsKey((byte)253))
			{
				Method00605((string)hashtable9[(byte)253]);
			}
			if (hashtable9.ContainsKey((byte)254))
			{
				Method00588((bool)hashtable9[(byte)254]);
			}
			Method00608().Method07082(hashtable9);
			Method00608().Method07084();
		}
	}

	public virtual bool Method00079(object value117)
	{
		Class012 class012_187 = value117 as Class012;
		return class012_187 != null && GetHashCode() == class012_187.GetHashCode();
	}

	public Class012 Method00601(Class012 class012_35)
	{
		if (class012_35 == null)
		{
			return null;
		}
		return Method00601(class012_35.Method00620());
	}

	public override int GetHashCode()
	{
		return Method00620();
	}

	public void Method00602(VlbsProps hashtable10, VlbsProps hashtable11 = null, bool flag672 = false)
	{
		Class078.Method01810("PhotonPlayer.SetCustomProperties");
		if (hashtable10 != null)
		{
			VlbsProps hashtable = hashtable10.Method07083();
			VlbsProps hashtable2 = hashtable11.Method07083();
			bool flag = hashtable2 == null || hashtable2.Count == 0;
			bool flag2 = number44 > 0 && !Class033.Method01096();
			if (flag)
			{
				Method00608().Method07081(hashtable);
				Method00608().Method07084();
			}
			if (flag2)
			{
				Class033.class378_1.Method03565(number44, hashtable, hashtable2, flag672);
			}
			if (!flag2 || flag)
			{
				Method00600(hashtable);
				Class378.Method07326(PhotonNetworkingMessage.OnPhotonPlayerPropertiesChanged, this, hashtable);
			}
			Class078.Method01811();
		}
	}

	public bool Method00603()
	{
		return Method00614();
	}

	public Class012 Method00604()
	{
		return Method00601(Method00620());
	}

	internal void Method00605(string text457)
	{
		text24 = text457;
	}

	public void Method00606(bool flag673)
	{
		Method00588(flag673);
	}

	public Class012 Method00607(int number1134)
	{
		return Method00589(number1134);
	}

	public VlbsProps Method00608()
	{
		return hashtable1;
	}

	public void Method00609(string text458)
	{
		if (!flag29)
		{
			Debug.LogError("Error: Cannot change the name of a remote player!");
		}
		else if (!string.IsNullOrEmpty(text458) && !text458.Equals(text23))
		{
			text23 = text458;
			Class033.Method01088(text458);
		}
	}

	public override bool Equals(object value118)
	{
		Class012 class012_188 = value118 as Class012;
		return class012_188 != null && GetHashCode() == class012_188.GetHashCode();
	}

	public bool Equals(int number1135)
	{
		return GetHashCode().Equals(number1135);
	}

	public VlbsProps Method00610()
	{
		return Method00608();
	}

	public string Method00611()
	{
		return Method00599();
	}

	public Class012 Method00601(int number1136)
	{
		if (Class033.class378_1 == null || Class033.class378_1.dictionary131 == null || Class033.class378_1.dictionary131.Count < 2)
		{
			return null;
		}
		Dictionary<int, Class012> dictionary169 = Class033.class378_1.dictionary131;
		int num = int.MaxValue;
		int num2 = number1136;
		foreach (int key in dictionary169.Keys)
		{
			if (key < num2)
			{
				num2 = key;
			}
			else if (key > number1136 && key < num)
			{
				num = key;
			}
		}
		return (num == int.MaxValue) ? dictionary169[num2] : dictionary169[num];
	}

	public Class012(bool flag674, int number1137, string text459)
	{
		Method00595(new VlbsProps());
		flag29 = flag674;
		this.number44 = number1137;
		text23 = text459;
	}

	protected internal Class012(bool flag675, int number1138, VlbsProps hashtable12)
	{
		Method00595(new VlbsProps());
		flag29 = flag675;
		this.number44 = number1138;
		Method00600(hashtable12);
	}

	public string Method00612()
	{
		return string.Format("#{0:00} '{1}'{2} {3}", Method00620(), Method00599(), (!Method00614()) ? string.Empty : " (inactive)", Method00608().Method00612());
	}

	public void Method00613(string text460)
	{
		Method00609(text460);
	}

	public bool Method00614()
	{
		return flag30;
	}

	[SpecialName]
	public void Method00615(bool flag676)
	{
		flag30 = flag676;
	}

	public bool Equals(Class012 class012_36)
	{
		if (class012_36 == null)
		{
			return false;
		}
		return GetHashCode().Equals(class012_36.GetHashCode());
	}

	public int CompareTo(int number1139)
	{
		return GetHashCode().CompareTo(number1139);
	}

	public VlbsProps Method00616()
	{
		VlbsProps hashtable = new VlbsProps();
		hashtable.Method07081(Method00608());
		hashtable[byte.MaxValue] = Method00599();
		return hashtable;
	}

	public bool Method00617()
	{
		return Class033.class378_1.Method07350() == Method00620();
	}

	public VlbsProps Method00618()
	{
		return Method00616();
	}

	[SpecialName]
	public void Method00619(string text461)
	{
		if (!flag29)
		{
			Debug.LogError("</color>");
		}
		else if (!string.IsNullOrEmpty(text461) && !text461.Equals(text23))
		{
			text23 = text461;
			Class033.Method01088(text461);
		}
	}

	public int Method00620()
	{
		return number44;
	}

	[SpecialName]
	public VlbsProps Method00621()
	{
		VlbsProps hashtable = new VlbsProps();
		hashtable.Method07081(Method00608());
		hashtable[(byte)195] = Method00599();
		return hashtable;
	}

	public bool Method00622()
	{
		return Method00617();
	}
}
