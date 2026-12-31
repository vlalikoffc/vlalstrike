using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Class025 : Class329
{
	private string[] arrayOfText1;

	public new string TextProp9
	{
		get
		{
			return Method00771();
		}
		internal set
		{
			Method00773(value);
		}
	}

	public new bool FlagProp13
	{
		get
		{
			return Method00800();
		}
		set
		{
			Method00806(value);
		}
	}

	public new bool FlagProp14
	{
		get
		{
			return Method00785();
		}
		set
		{
			Method00804(value);
		}
	}

	public string[] ArrayOfTextProp1
	{
		get
		{
			return Method00808();
		}
		private set
		{
			Method00793(value);
		}
	}

	public bool FlagProp15
	{
		get
		{
			return Method00772();
		}
	}

	public new int NumberProp6
	{
		get
		{
			return Method00777();
		}
		set
		{
			Method00802(value);
		}
	}

	public new int NumberProp7
	{
		get
		{
			return Method00798();
		}
	}

	public string[] ArrayOfTextProp2
	{
		get
		{
			return Method00782();
		}
	}

	public int NumberProp8
	{
		get
		{
			return Method00769();
		}
		set
		{
			Method00803(value);
		}
	}

	public int NumberProp9
	{
		get
		{
			return Method00797();
		}
		set
		{
			Method00788(value);
		}
	}

	protected internal int NumberProp10
	{
		get
		{
			return Method00776();
		}
		set
		{
			Method00786(value);
		}
	}

	[Obsolete("Please use Name (updated case for naming).")]
	public new string TextProp10
	{
		get
		{
			return Method00611();
		}
		internal set
		{
			Method00613(value);
		}
	}

	[Obsolete("Please use IsOpen (updated case for naming).")]
	public new bool FlagProp16
	{
		get
		{
			return Method00789();
		}
		set
		{
			Method00790(value);
		}
	}

	[Obsolete("Please use IsVisible (updated case for naming).")]
	public new bool FlagProp17
	{
		get
		{
			return Method00783();
		}
		set
		{
			Method00784(value);
		}
	}

	[Obsolete("Please use PropertiesListedInLobby (updated case for naming).")]
	public string[] ArrayOfTextProp3
	{
		get
		{
			return Method00794();
		}
		private set
		{
			Method00807(value);
		}
	}

	[Obsolete("Please use AutoCleanUp (updated case for naming).")]
	public bool FlagProp18
	{
		get
		{
			return Method00775();
		}
	}

	[Obsolete("Please use MaxPlayers (updated case for naming).")]
	public new int NumberProp11
	{
		get
		{
			return Method00791();
		}
		set
		{
			Method00770(value);
		}
	}

	[Obsolete("Please use PlayerCount (updated case for naming).")]
	public new int NumberProp12
	{
		get
		{
			return Method00787();
		}
	}

	[Obsolete("Please use ExpectedUsers (updated case for naming).")]
	public string[] ArrayOfTextProp4
	{
		get
		{
			return Method00796();
		}
	}

	[Obsolete("Please use MasterClientId (updated case for naming).")]
	protected internal int NumberProp13
	{
		get
		{
			return Method00805();
		}
		set
		{
			Method00781(value);
		}
	}

	public int Method00769()
	{
		return number771;
	}

	public void Method00770(int number1157)
	{
		Method00802(number1157);
	}

	public new string Method00771()
	{
		return text259;
	}

	public bool Method00772()
	{
		return flag520;
	}

	internal void Method00773(string text529)
	{
		text259 = text529;
	}

	[SpecialName]
	public string Method00774()
	{
		return Method00771();
	}

	public bool Method00775()
	{
		return Method00772();
	}

	public override string ToString()
	{
		return string.Format("Room: '{0}' {1},{2} {4}/{3} players.", text259, (!flag519) ? "hidden" : "visible", (!flag518) ? "closed" : "open", byteValue171, Method00798());
	}

	public new string Method00611()
	{
		return Method00771();
	}

	protected internal int Method00776()
	{
		return number772;
	}

	public new int Method00777()
	{
		return byteValue171;
	}

	public void Method00778(string[] arrayOfText39)
	{
		VlbsProps hashtable = new VlbsProps();
		hashtable[(byte)247] = arrayOfText39;
		VlbsProps hashtable2 = new VlbsProps();
		hashtable2[(byte)247] = Method00782();
		Class033.class378_1.Method03579(hashtable, hashtable2);
	}

	public void Method00779(string[] arrayOfText40)
	{
		VlbsProps hashtable = new VlbsProps();
		hashtable[(byte)250] = arrayOfText40;
		Class033.class378_1.Method03579(hashtable);
		Method00793(arrayOfText40);
	}

	[SpecialName]
	public void Method00780(int number1158)
	{
		if (!Equals(Class033.Method01084()))
		{
			Debug.LogWarning("a9QqHJMn");
		}
		if (number1158 != number771 && !Class033.Method01096())
		{
			Class033.class378_1.Method03564(149, number1158);
		}
		number771 = number1158;
	}

	protected internal void Method00781(int number1159)
	{
		Method00786(number1159);
	}

	public string[] Method00782()
	{
		return arrayOfText18;
	}

	public new bool Method00783()
	{
		return Method00785();
	}

	public void Method00784(bool flag711)
	{
		Method00804(flag711);
	}

	internal Class025(string text530, Class321 class321_2)
		: base(text530, null)
	{
		if (class321_2 == null)
		{
			class321_2 = new Class321();
		}
		flag519 = class321_2.Method00785();
		flag518 = class321_2.Method00800();
		byteValue171 = class321_2.byteValue166;
		flag520 = class321_2.Method06144();
		Method00600(class321_2.hashtable5);
		Method00793(class321_2.arrayOfText16);
	}

	public void Method00602(VlbsProps hashtable13, VlbsProps hashtable14 = null, bool flag712 = false)
	{
		if (hashtable13 != null)
		{
			VlbsProps hashtable = hashtable13.Method07083();
			VlbsProps hashtable2 = hashtable14.Method07083();
			bool flag = hashtable2 == null || hashtable2.Count == 0;
			if (Class033.Method01096() || flag)
			{
				Method00608().Method07081(hashtable);
				Method00608().Method07084();
			}
			if (!Class033.Method01096())
			{
				Class033.class378_1.Method03579(hashtable, hashtable2, flag712);
			}
			if (Class033.Method01096() || flag)
			{
				Class378.Method07326(PhotonNetworkingMessage.OnPhotonCustomRoomPropertiesChanged, hashtable);
			}
		}
	}

	public new bool Method00785()
	{
		return flag519;
	}

	protected internal void Method00786(int number1160)
	{
		number772 = number1160;
	}

	public new int Method00787()
	{
		return Method00798();
	}

	public void Method00788(int number1161)
	{
		if (!Equals(Class033.Method01084()))
		{
			Debug.LogWarning("Can't set EmptyRoomTtl when not in a room.");
		}
		if (number1161 != number770 && !Class033.Method01096())
		{
			Class033.class378_1.Method03564(245, number1161);
		}
		number770 = number1161;
	}

	public new bool Method00789()
	{
		return Method00800();
	}

	public new string Method00612()
	{
		return string.Format("Room: '{0}' {1},{2} {4}/{3} players.\ncustomProps: {5}", text259, (!flag519) ? "hidden" : "visible", (!flag518) ? "closed" : "open", byteValue171, Method00798(), Method00608().Method00612());
	}

	public void Method00790(bool flag713)
	{
		Method00806(flag713);
	}

	public new int Method00791()
	{
		return Method00777();
	}

	[SpecialName]
	public bool Method00792()
	{
		return flag518;
	}

	private void Method00793(string[] arrayOfText41)
	{
		arrayOfText1 = arrayOfText41;
	}

	public string[] Method00794()
	{
		return Method00808();
	}

	[SpecialName]
	public string[] Method00795()
	{
		return arrayOfText1;
	}

	public string[] Method00796()
	{
		return Method00782();
	}

	public int Method00797()
	{
		return number770;
	}

	public new int Method00798()
	{
		if (Class033.Method01089() != null)
		{
			return Class033.Method01089().Length;
		}
		return 0;
	}

	public void Method00799(VlbsProps hashtable15, VlbsProps hashtable16 = null, bool flag714 = false)
	{
		if (hashtable15 != null)
		{
			VlbsProps hashtable = hashtable15.Method07083();
			VlbsProps hashtable2 = hashtable16.Method07083();
			bool flag = hashtable2 == null || hashtable2.Count == 0;
			if (Class033.Method01096() || flag)
			{
				Method00608().Method07081(hashtable);
				Method00608().Method07084();
			}
			if (!Class033.Method01096())
			{
				Class033.class378_1.Method03563(hashtable, hashtable2, flag714);
			}
			if (Class033.Method01096() || flag)
			{
				object[] array = new object[0];
				array[1] = hashtable;
				Class378.Method07326((PhotonNetworkingMessage)111, array);
			}
		}
	}

	public new bool Method00800()
	{
		return flag518;
	}

	public void Method00801()
	{
		VlbsProps hashtable = new VlbsProps();
		hashtable[(byte)247] = new string[0];
		VlbsProps hashtable2 = new VlbsProps();
		hashtable2[(byte)247] = Method00782();
		Class033.class378_1.Method03579(hashtable, hashtable2);
	}

	public void Method00802(int number1162)
	{
		if (!Equals(Class033.Method01084()))
		{
			Debug.LogWarning("Can't set MaxPlayers when not in that room.");
		}
		if (number1162 > 255)
		{
			Debug.LogWarning("Can't set Room.MaxPlayers to: " + number1162 + ". Using max value: 255.");
			number1162 = 255;
		}
		if (number1162 != byteValue171 && !Class033.Method01096())
		{
			Class033.class378_1.Method03579(new VlbsProps {
			{
				byte.MaxValue,
				(byte)number1162
			} });
		}
		byteValue171 = (byte)number1162;
	}

	public void Method00803(int number1163)
	{
		if (!Equals(Class033.Method01084()))
		{
			Debug.LogWarning("Can't set PlayerTtl when not in a room.");
		}
		if (number1163 != number771 && !Class033.Method01096())
		{
			Class033.class378_1.Method03564(246, number1163);
		}
		number771 = number1163;
	}

	public void Method00804(bool flag715)
	{
		if (!Equals(Class033.Method01084()))
		{
			Debug.LogWarning("Can't set visible when not in that room.");
		}
		if (flag715 != flag519 && !Class033.Method01096())
		{
			Class033.class378_1.Method03579(new VlbsProps {
			{
				(byte)254,
				flag715
			} });
		}
		flag519 = flag715;
	}

	protected internal int Method00805()
	{
		return Method00776();
	}

	public void Method00806(bool flag716)
	{
		if (!Equals(Class033.Method01084()))
		{
			Debug.LogWarning("Can't set open when not in that room.");
		}
		if (flag716 != flag518 && !Class033.Method01096())
		{
			Class033.class378_1.Method03579(new VlbsProps {
			{
				(byte)253,
				flag716
			} });
		}
		flag518 = flag716;
	}

	private void Method00807(string[] arrayOfText42)
	{
		Method00793(arrayOfText42);
	}

	public string[] Method00808()
	{
		return arrayOfText1;
	}

	internal void Method00613(string text531)
	{
		Method00773(text531);
	}
}
