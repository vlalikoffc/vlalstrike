using System;
using System.Runtime.CompilerServices;

public class Class329
{
	private VlbsProps hashtable6 = new VlbsProps();

	protected byte byteValue171;

	protected int number770;

	protected int number771;

	protected string[] arrayOfText18;

	protected bool flag518 = true;

	protected bool flag519 = true;

	protected bool flag520 = Class033.Method01100();

	protected string text259;

	protected internal int number772;

	private bool flag521;

	private bool flag522;

	private int number773;

	private bool flag523;

	public bool FlagProp153
	{
		get
		{
			return Method06318();
		}
		internal set
		{
			Method06321(value);
		}
	}

	protected internal bool FlagProp154
	{
		get
		{
			return Method06320();
		}
		private set
		{
			Method06328(value);
		}
	}

	public VlbsProps HashtableProp6
	{
		get
		{
			return Method00608();
		}
	}

	public string TextProp67
	{
		get
		{
			return Method00771();
		}
	}

	public int NumberProp111
	{
		get
		{
			return Method00798();
		}
		private set
		{
			Method06324(value);
		}
	}

	public bool FlagProp155
	{
		get
		{
			return Method06322();
		}
		set
		{
			Method06330(value);
		}
	}

	public byte byteValueProp2
	{
		get
		{
			return Method00777();
		}
	}

	public bool FlagProp156
	{
		get
		{
			return Method00800();
		}
	}

	public bool FlagProp157
	{
		get
		{
			return Method00785();
		}
	}

	[Obsolete("Please use CustomProperties (updated case for naming).")]
	public VlbsProps HashtableProp7
	{
		get
		{
			return Method00610();
		}
	}

	[Obsolete("Please use Name (updated case for naming).")]
	public string TextProp68
	{
		get
		{
			return Method00611();
		}
	}

	[Obsolete("Please use PlayerCount (updated case for naming).")]
	public int NumberProp112
	{
		get
		{
			return Method00787();
		}
		set
		{
			Method06323(value);
		}
	}

	[Obsolete("Please use IsLocalClientInside (updated case for naming).")]
	public bool FlagProp158
	{
		get
		{
			return Method06325();
		}
		set
		{
			Method06331(value);
		}
	}

	[Obsolete("Please use MaxPlayers (updated case for naming).")]
	public byte byteValueProp3
	{
		get
		{
			return Method00791();
		}
	}

	[Obsolete("Please use IsOpen (updated case for naming).")]
	public bool FlagProp159
	{
		get
		{
			return Method00789();
		}
	}

	[Obsolete("Please use IsVisible (updated case for naming).")]
	public bool FlagProp160
	{
		get
		{
			return Method00783();
		}
	}

	public bool Method00800()
	{
		return flag518;
	}

	public override bool Equals(object value320)
	{
		Class329 class329_43 = value320 as Class329;
		return class329_43 != null && Method00771().Equals(class329_43.text259);
	}

	public bool Method00785()
	{
		return flag519;
	}

	[SpecialName]
	public void Method06317(bool flag1318)
	{
		flag523 = flag1318;
	}

	public override string ToString()
	{
		return string.Format("Room: '{0}' {1},{2} {4}/{3} players.", text259, (!flag519) ? "hidden" : "visible", (!flag518) ? "closed" : "open", byteValue171, Method00798());
	}

	public byte Method00791()
	{
		return Method00777();
	}

	public bool Method06318()
	{
		return flag521;
	}

	[SpecialName]
	protected internal bool Method06319()
	{
		return flag522;
	}

	protected internal bool Method06320()
	{
		return flag522;
	}

	protected internal Class329(string text1677, VlbsProps hashtable37)
	{
		Method00600(hashtable37);
		text259 = text1677;
	}

	internal void Method06321(bool flag1319)
	{
		flag521 = flag1319;
	}

	public VlbsProps Method00608()
	{
		return hashtable6;
	}

	public bool Method06322()
	{
		return flag523;
	}

	public byte Method00777()
	{
		return byteValue171;
	}

	public bool Method00789()
	{
		return Method00800();
	}

	public void Method06323(int number2698)
	{
		Method06324(number2698);
	}

	protected internal void Method00600(VlbsProps hashtable38)
	{
		if (hashtable38 == null || hashtable38.Count == 0 || hashtable6.Equals(hashtable38))
		{
			return;
		}
		if (hashtable38.ContainsKey((byte)251))
		{
			Method06321((bool)hashtable38[(byte)251]);
			if (Method06318())
			{
				return;
			}
		}
		if (hashtable38.ContainsKey(byte.MaxValue))
		{
			byteValue171 = (byte)hashtable38[byte.MaxValue];
		}
		if (hashtable38.ContainsKey((byte)253))
		{
			flag518 = (bool)hashtable38[(byte)253];
		}
		if (hashtable38.ContainsKey((byte)254))
		{
			flag519 = (bool)hashtable38[(byte)254];
		}
		if (hashtable38.ContainsKey((byte)252))
		{
			Method06324((byte)hashtable38[(byte)252]);
		}
		if (hashtable38.ContainsKey((byte)249))
		{
			flag520 = (bool)hashtable38[(byte)249];
		}
		if (hashtable38.ContainsKey((byte)248))
		{
			Method06328(true);
			bool flag = number772 != 0;
			number772 = (int)hashtable38[(byte)248];
			if (flag)
			{
				Class033.class378_1.Method07298();
			}
		}
		if (hashtable38.ContainsKey((byte)247))
		{
			arrayOfText18 = (string[])hashtable38[(byte)247];
		}
		if (hashtable38.ContainsKey((byte)245))
		{
			number770 = (int)hashtable38[(byte)245];
		}
		if (hashtable38.ContainsKey((byte)246))
		{
			number771 = (int)hashtable38[(byte)246];
		}
		hashtable6.Method07082(hashtable38);
		hashtable6.Method07084();
	}

	private void Method06324(int number2699)
	{
		number773 = number2699;
	}

	public bool Method06325()
	{
		return Method06322();
	}

	[SpecialName]
	protected internal bool Method06326()
	{
		return flag522;
	}

	public virtual bool Method00101(object value321)
	{
		Class329 class329_44 = value321 as Class329;
		return class329_44 != null && Method00771().Equals(class329_44.text259);
	}

	public string Method00771()
	{
		return text259;
	}

	public string Method00611()
	{
		return Method00771();
	}

	public string Method00612()
	{
		return string.Format("Room: '{0}' {1},{2} {4}/{3} players.\ncustomProps: {5}", text259, (!flag519) ? "hidden" : "visible", (!flag518) ? "closed" : "open", byteValue171, Method00798(), hashtable6.Method00612());
	}

	public VlbsProps Method00610()
	{
		return Method00608();
	}

	[SpecialName]
	public void Method06327(int number2700)
	{
		Method06324(number2700);
	}

	public int Method00798()
	{
		return number773;
	}

	public int Method00787()
	{
		return Method00798();
	}

	private void Method06328(bool flag1320)
	{
		flag522 = flag1320;
	}

	[SpecialName]
	private void Method06329(bool flag1321)
	{
		flag522 = flag1321;
	}

	public bool Method00783()
	{
		return Method00785();
	}

	public void Method06330(bool flag1322)
	{
		flag523 = flag1322;
	}

	public void Method06331(bool flag1323)
	{
		Method06330(flag1323);
	}

	public override int GetHashCode()
	{
		return text259.GetHashCode();
	}
}
