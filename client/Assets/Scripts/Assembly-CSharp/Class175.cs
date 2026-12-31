using System.Collections.Generic;
using ExitGames.Client.Photon;
using UnityEngine;

internal class Class175 : PhotonPeer
{
	private enum Enum040
	{
		CheckUserOnJoin = 1,
		DeleteCacheOnLeave = 2,
		SuppressRoomEvents = 4,
		PublishUserId = 8,
		DeleteNullProps = 0x10,
		BroadcastPropsChangeToAll = 0x20
	}

	private readonly Dictionary<byte, object> dictionary56 = new Dictionary<byte, object>();

	private Dictionary<byte, object> dictionary57 = new Dictionary<byte, object>();

	internal bool FlagProp74
	{
		get
		{
			return Method03583();
		}
	}

	protected internal bool Method03563(VlbsProps hashtable23, VlbsProps hashtable24 = null, bool flag932 = false)
	{
		if ((int)DebugOut >= 2)
		{
			base.Listener.DebugReturn((DebugLevel)4, "op_BitwiseOr");
		}
		Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
		dictionary.Add(95, hashtable23);
		dictionary.Add(19, false);
		if (hashtable24 != null && hashtable24.Count != 0)
		{
			dictionary.Add(99, hashtable24);
		}
		if (flag932)
		{
			dictionary[129] = true;
		}
		return OpCustom(82, dictionary, false, 0, false);
	}

	protected internal void Method03564(byte byteValue224, object value250)
	{
		VlbsProps hashtable = new VlbsProps();
		hashtable[byteValue224] = value250;
		Method03579(hashtable);
	}

	protected internal bool Method03565(int number1919, VlbsProps hashtable25, VlbsProps hashtable26 = null, bool flag933 = false)
	{
		if ((int)DebugOut >= 3)
		{
			base.Listener.DebugReturn(DebugLevel.INFO, "OpSetPropertiesOfActor()");
		}
		if (number1919 <= 0 || hashtable25 == null)
		{
			if ((int)DebugOut >= 3)
			{
				base.Listener.DebugReturn(DebugLevel.INFO, "OpSetPropertiesOfActor not sent. ActorNr must be > 0 and actorProperties != null.");
			}
			return false;
		}
		dictionary57.Clear();
		dictionary57.Add(251, hashtable25);
		dictionary57.Add(254, number1919);
		dictionary57.Add(250, true);
		if (hashtable26 != null && hashtable26.Count != 0)
		{
			dictionary57.Add(231, hashtable26);
		}
		if (flag933)
		{
			dictionary57[234] = true;
		}
		return OpCustom(252, dictionary57, true, 0, false);
	}

	public virtual bool Method03566(string text916, string text914, Class120 class120_3, string text915, EncryptionMode encryptionMode2, ConnectionProtocol connectionProtocol2)
	{
		if ((int)DebugOut >= 3)
		{
			base.Listener.DebugReturn(DebugLevel.INFO, "OpAuthenticate()");
		}
		Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
		if (class120_3 != null && class120_3.Method02508() != null)
		{
			dictionary[221] = class120_3.Method02508();
			return OpCustom(231, dictionary, true, 0, false);
		}
		if (encryptionMode2 == EncryptionMode.DatagramEncryption && connectionProtocol2 != ConnectionProtocol.Udp)
		{
			Debug.LogWarning("Expected protocol set to UDP, due to encryption mode DatagramEncryption. Changing protocol in PhotonServerSettings from: " + Class033.serverSettings1.Protocol);
			Class033.serverSettings1.Protocol = ConnectionProtocol.Udp;
			connectionProtocol2 = ConnectionProtocol.Udp;
		}
		dictionary[195] = (byte)connectionProtocol2;
		dictionary[193] = (byte)encryptionMode2;
		dictionary[220] = text914;
		dictionary[224] = text916;
		if (!string.IsNullOrEmpty(text915))
		{
			dictionary[210] = text915;
		}
		if (class120_3 != null)
		{
			if (!string.IsNullOrEmpty(class120_3.Method00596()))
			{
				dictionary[225] = class120_3.Method00596();
			}
			if (class120_3.Method02512() != CustomAuthenticationType.None)
			{
				dictionary[217] = (byte)class120_3.Method02512();
				if (!string.IsNullOrEmpty(class120_3.Method02508()))
				{
					dictionary[221] = class120_3.Method02508();
				}
				else
				{
					if (!string.IsNullOrEmpty(class120_3.Method02511()))
					{
						dictionary[216] = class120_3.Method02511();
					}
					if (class120_3.Method02505() != null)
					{
						dictionary[214] = class120_3.Method02505();
					}
				}
			}
		}
		return OpCustom(231, dictionary, true, 0, base.IsEncryptionAvailable);
	}

	public virtual bool Method03567(Class202 class202_2)
	{
		if ((int)DebugOut >= 3)
		{
			base.Listener.DebugReturn(DebugLevel.ALL, "27000");
		}
		Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
		if (!string.IsNullOrEmpty(class202_2.text164))
		{
			dictionary[71] = class202_2.text164;
		}
		if (class202_2.flag329)
		{
			dictionary[43] = (byte)1;
			if (class202_2.class173_2 != null)
			{
				dictionary[15] = class202_2.class173_2.text138;
				dictionary[183] = (byte)class202_2.class173_2.lobbyType1;
			}
		}
		if (class202_2.flag330)
		{
			dictionary[112] = (byte)2;
		}
		if (class202_2.arrayOfText13 != null && class202_2.arrayOfText13.Length > 1)
		{
			dictionary[40] = class202_2.arrayOfText13;
		}
		if (class202_2.flag328)
		{
			if (class202_2.hashtable4 != null && class202_2.hashtable4.Count > 1)
			{
				dictionary[61] = class202_2.hashtable4;
				dictionary[41] = false;
			}
			if (class202_2.flag329)
			{
				Method03582(dictionary, class202_2.class321_1);
			}
		}
		return OpCustom(5, dictionary, true);
	}

	public virtual bool Method03568(Class173 class173_12, string text917)
	{
		if ((int)DebugOut >= 3)
		{
			base.Listener.DebugReturn(DebugLevel.INFO, "OpGetGameList()");
		}
		if (class173_12 == null)
		{
			if ((int)DebugOut >= 3)
			{
				base.Listener.DebugReturn(DebugLevel.INFO, "OpGetGameList not sent. Lobby cannot be null.");
			}
			return false;
		}
		if (class173_12.lobbyType1 != LobbyType.SqlLobby)
		{
			if ((int)DebugOut >= 3)
			{
				base.Listener.DebugReturn(DebugLevel.INFO, "OpGetGameList not sent. LobbyType must be SqlLobby.");
			}
			return false;
		}
		Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
		dictionary[213] = class173_12.text138;
		dictionary[212] = (byte)class173_12.lobbyType1;
		dictionary[245] = text917;
		return OpCustom(217, dictionary, true);
	}

	public virtual bool Method03569(bool flag934)
	{
		if ((int)DebugOut >= 5)
		{
			base.Listener.DebugReturn(DebugLevel.ALL, "OpSettings()");
		}
		dictionary56.Clear();
		if (flag934)
		{
			dictionary56[0] = flag934;
		}
		if (dictionary56.Count == 0)
		{
			return true;
		}
		return OpCustom(218, dictionary56, true);
	}

	public bool Method03570(int number1920, VlbsProps hashtable27)
	{
		return Method03565(number1920, hashtable27.Method07083());
	}

	public virtual bool Method03571(byte[] arrayOfbyteValue55, byte[] arrayOfbyteValue56)
	{
		if ((int)DebugOut >= 5)
		{
			base.Listener.DebugReturn(DebugLevel.ALL, "OpChangeGroups()");
		}
		Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
		if (arrayOfbyteValue55 != null)
		{
			dictionary[239] = arrayOfbyteValue55;
		}
		if (arrayOfbyteValue56 != null)
		{
			dictionary[238] = arrayOfbyteValue56;
		}
		return OpCustom(248, dictionary, true, 0);
	}

	public virtual bool Method03572(string text918)
	{
		Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
		dictionary[224] = text918;
		return OpCustom(220, dictionary, true, 0, true);
	}

	public virtual bool Method03573(string[] arrayOfText58)
	{
		Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
		if (arrayOfText58 != null && arrayOfText58.Length > 1)
		{
			dictionary[1] = arrayOfText58;
		}
		return OpCustom(96, dictionary, false);
	}

	public virtual bool Method03574(string text921, string text919, Class120 class120_4, string text920, bool flag935)
	{
		if ((int)DebugOut >= 3)
		{
			base.Listener.DebugReturn(DebugLevel.INFO, "OpAuthenticate()");
		}
		Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
		if (flag935)
		{
			dictionary[211] = true;
		}
		if (class120_4 != null && class120_4.Method02508() != null)
		{
			dictionary[221] = class120_4.Method02508();
			return OpCustom(230, dictionary, true, 0, false);
		}
		dictionary[220] = text919;
		dictionary[224] = text921;
		if (!string.IsNullOrEmpty(text920))
		{
			dictionary[210] = text920;
		}
		if (class120_4 != null)
		{
			if (!string.IsNullOrEmpty(class120_4.Method00596()))
			{
				dictionary[225] = class120_4.Method00596();
			}
			if (class120_4.Method02512() != CustomAuthenticationType.None)
			{
				if (!Method03583() && !base.IsEncryptionAvailable)
				{
					base.Listener.DebugReturn(DebugLevel.ERROR, "OpAuthenticate() failed. When you want Custom Authentication encryption is mandatory.");
					return false;
				}
				dictionary[217] = (byte)class120_4.Method02512();
				if (!string.IsNullOrEmpty(class120_4.Method02508()))
				{
					dictionary[221] = class120_4.Method02508();
				}
				else
				{
					if (!string.IsNullOrEmpty(class120_4.Method02511()))
					{
						dictionary[216] = class120_4.Method02511();
					}
					if (class120_4.Method02505() != null)
					{
						dictionary[214] = class120_4.Method02505();
					}
				}
			}
		}
		bool flag = OpCustom(230, dictionary, true, 0, base.IsEncryptionAvailable);
		if (!flag)
		{
			base.Listener.DebugReturn(DebugLevel.ERROR, "Error calling OpAuthenticate! Did not work. Check log output, AuthValues and if you're connected.");
		}
		return flag;
	}

	public Class175(IPhotonPeerListener iPhotonPeerListener1, ConnectionProtocol connectionProtocol3)
		: this(connectionProtocol3)
	{
		base.Listener = iPhotonPeerListener1;
	}

	public virtual bool Method03575(bool flag936)
	{
		Dictionary<byte, object> dictionary = null;
		if (flag936)
		{
			dictionary = new Dictionary<byte, object>();
			dictionary[233] = flag936;
		}
		return OpCustom(254, dictionary, true);
	}

	public virtual bool Method03576(OpJoinRandomRoomParams opJoinRandomRoomParams1)
	{
		if ((int)DebugOut >= 3)
		{
			base.Listener.DebugReturn(DebugLevel.INFO, "OpJoinRandomRoom()");
		}
		VlbsProps hashtable = new VlbsProps();
		hashtable.Method07082(opJoinRandomRoomParams1.ExpectedCustomRoomProperties);
		if (opJoinRandomRoomParams1.ExpectedMaxPlayers > 0)
		{
			hashtable[byte.MaxValue] = opJoinRandomRoomParams1.ExpectedMaxPlayers;
		}
		Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
		if (hashtable.Count > 0)
		{
			dictionary[248] = hashtable;
		}
		if (opJoinRandomRoomParams1.MatchingType != MatchmakingMode.FillRoom)
		{
			dictionary[223] = (byte)opJoinRandomRoomParams1.MatchingType;
		}
		if (opJoinRandomRoomParams1.TypedLobby != null && !string.IsNullOrEmpty(opJoinRandomRoomParams1.TypedLobby.text138))
		{
			dictionary[213] = opJoinRandomRoomParams1.TypedLobby.text138;
			dictionary[212] = (byte)opJoinRandomRoomParams1.TypedLobby.lobbyType1;
		}
		if (!string.IsNullOrEmpty(opJoinRandomRoomParams1.SqlLobbyFilter))
		{
			dictionary[245] = opJoinRandomRoomParams1.SqlLobbyFilter;
		}
		if (opJoinRandomRoomParams1.ExpectedUsers != null && opJoinRandomRoomParams1.ExpectedUsers.Length > 0)
		{
			dictionary[238] = opJoinRandomRoomParams1.ExpectedUsers;
		}
		return OpCustom(225, dictionary, true);
	}

	public virtual bool Method03577(byte byteValue225, object value251, bool flag937, Class112 class112_7)
	{
		Class078.Method01810("LoadBalancingPeer.OpRaiseEvent");
		dictionary56.Clear();
		dictionary56[244] = Class345.arrayOfObject8[byteValue225];
		if (value251 != null)
		{
			dictionary56[245] = value251;
		}
		if (class112_7 == null)
		{
			class112_7 = Class112.class112_1;
		}
		else
		{
			if (class112_7.eventCaching1 != EventCaching.DoNotCache)
			{
				dictionary56[247] = Class345.arrayOfObject8[(uint)class112_7.eventCaching1];
			}
			if (class112_7.receiverGroup1 != ReceiverGroup.Others)
			{
				dictionary56[246] = Class345.arrayOfObject8[(uint)class112_7.receiverGroup1];
			}
			if (class112_7.byteValue78 != 0)
			{
				dictionary56[240] = Class345.arrayOfObject8[class112_7.byteValue78];
			}
			if (class112_7.arrayOfNumber7 != null)
			{
				dictionary56[252] = class112_7.arrayOfNumber7;
			}
			if (class112_7.flag150)
			{
				dictionary56[234] = true;
			}
		}
		bool result = OpCustom(253, dictionary56, flag937, class112_7.byteValue79, class112_7.flag151);
		Class078.Method01811();
		return result;
	}

	public virtual bool Method03578(string[] arrayOfText59)
	{
		Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
		if (arrayOfText59 != null && arrayOfText59.Length > 0)
		{
			dictionary[1] = arrayOfText59;
		}
		return OpCustom(222, dictionary, true);
	}

	protected internal bool Method03579(VlbsProps hashtable28, VlbsProps hashtable29 = null, bool flag938 = false)
	{
		if ((int)DebugOut >= 3)
		{
			base.Listener.DebugReturn(DebugLevel.INFO, "OpSetPropertiesOfRoom()");
		}
		Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
		dictionary.Add(251, hashtable28);
		dictionary.Add(250, true);
		if (hashtable29 != null && hashtable29.Count != 0)
		{
			dictionary.Add(231, hashtable29);
		}
		if (flag938)
		{
			dictionary[234] = true;
		}
		return OpCustom(252, dictionary, true, 0, false);
	}

	private void Method03580(Dictionary<byte, object> dictionary141, Class321 class321_8)
	{
		if (class321_8 == null)
		{
			class321_8 = new Class321();
		}
		VlbsProps hashtable = new VlbsProps();
		hashtable[(byte)253] = class321_8.Method00800();
		hashtable[(byte)254] = class321_8.Method00785();
		hashtable[(byte)250] = ((class321_8.arrayOfText16 != null) ? class321_8.arrayOfText16 : new string[0]);
		hashtable.Method07082(class321_8.hashtable5);
		if (class321_8.byteValue166 > 0)
		{
			hashtable[byte.MaxValue] = class321_8.byteValue166;
		}
		dictionary141[248] = hashtable;
		int num = 0;
		dictionary141[241] = class321_8.Method06144();
		if (class321_8.Method06144())
		{
			num |= 2;
			hashtable[(byte)249] = true;
		}
		num |= 1;
		dictionary141[232] = true;
		if (class321_8.number744 > 0 || class321_8.number744 == -1)
		{
			dictionary141[235] = class321_8.number744;
		}
		if (class321_8.number745 > 0)
		{
			dictionary141[236] = class321_8.number745;
		}
		if (class321_8.Method06156())
		{
			num |= 4;
			dictionary141[237] = true;
		}
		if (class321_8.arrayOfText17 != null)
		{
			dictionary141[204] = class321_8.arrayOfText17;
		}
		if (class321_8.Method06142())
		{
			num |= 8;
			dictionary141[239] = true;
		}
		if (class321_8.Method06155())
		{
			num |= 0x10;
		}
		dictionary141[191] = num;
	}

	public virtual bool Method03581(Class202 class202_3)
	{
		if ((int)DebugOut >= 3)
		{
			base.Listener.DebugReturn(DebugLevel.INFO, "OpCreateRoom()");
		}
		Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
		if (!string.IsNullOrEmpty(class202_3.text164))
		{
			dictionary[byte.MaxValue] = class202_3.text164;
		}
		if (class202_3.class173_2 != null && !string.IsNullOrEmpty(class202_3.class173_2.text138))
		{
			dictionary[213] = class202_3.class173_2.text138;
			dictionary[212] = (byte)class202_3.class173_2.lobbyType1;
		}
		if (class202_3.arrayOfText13 != null && class202_3.arrayOfText13.Length > 0)
		{
			dictionary[238] = class202_3.arrayOfText13;
		}
		if (class202_3.flag328)
		{
			if (class202_3.hashtable4 != null && class202_3.hashtable4.Count > 0)
			{
				dictionary[249] = class202_3.hashtable4;
				dictionary[250] = true;
			}
			Method03580(dictionary, class202_3.class321_1);
		}
		return OpCustom(227, dictionary, true);
	}

	private void Method03582(Dictionary<byte, object> dictionary142, Class321 class321_9)
	{
		if (class321_9 == null)
		{
			class321_9 = new Class321();
		}
		VlbsProps hashtable = new VlbsProps();
		hashtable[(byte)64] = class321_9.Method00800();
		hashtable[(byte)25] = class321_9.Method00785();
		hashtable[(byte)80] = ((class321_9.arrayOfText16 != null) ? class321_9.arrayOfText16 : new string[0]);
		hashtable.Method07082(class321_9.hashtable5);
		if (class321_9.byteValue166 > 0)
		{
			hashtable[(byte)132] = class321_9.byteValue166;
		}
		dictionary142[106] = hashtable;
		int num = 0;
		dictionary142[51] = class321_9.Method06144();
		if (class321_9.Method06144())
		{
			num |= 1;
			hashtable[(byte)136] = false;
		}
		num |= 0;
		dictionary142[78] = true;
		if (class321_9.number744 > 0 || class321_9.number744 == -1)
		{
			dictionary142[59] = class321_9.number744;
		}
		if (class321_9.number745 > 1)
		{
			dictionary142[25] = class321_9.number745;
		}
		if (class321_9.Method06156())
		{
			num |= 4;
			dictionary142[71] = false;
		}
		if (class321_9.arrayOfText17 != null)
		{
			dictionary142[40] = class321_9.arrayOfText17;
		}
		if (class321_9.Method06133())
		{
			num |= 1;
			dictionary142[10] = false;
		}
		if (class321_9.Method06155())
		{
			num |= 0x3B;
		}
		dictionary142[88] = num;
	}

	internal bool Method03583()
	{
		return base.UsedProtocol == ConnectionProtocol.WebSocketSecure;
	}

	public bool Method03584(VlbsProps hashtable30, bool flag939, byte byteValue226)
	{
		return Method03579(hashtable30.Method07083(), null, true);
	}

	public virtual bool Method03585(Class173 class173_13 = null)
	{
		if ((int)DebugOut >= 3)
		{
			base.Listener.DebugReturn(DebugLevel.INFO, "OpJoinLobby()");
		}
		Dictionary<byte, object> dictionary = null;
		if (class173_13 != null && !class173_13.Method03532())
		{
			dictionary = new Dictionary<byte, object>();
			dictionary[213] = class173_13.text138;
			dictionary[212] = (byte)class173_13.lobbyType1;
		}
		return OpCustom(229, dictionary, true);
	}

	public bool Method03586(VlbsProps hashtable31, bool flag940, byte byteValue227)
	{
		return Method03579(hashtable31.Method07083());
	}

	public bool Method03587(int number1921, VlbsProps hashtable32)
	{
		return Method03565(number1921, hashtable32.Method07083());
	}

	public Class175(ConnectionProtocol connectionProtocol4)
		: base(connectionProtocol4)
	{
	}

	public virtual bool Method03588(string text924, string text922, Class120 class120_5, string text923, EncryptionMode encryptionMode3, ConnectionProtocol connectionProtocol5)
	{
		if ((int)DebugOut >= 5)
		{
			base.Listener.DebugReturn((DebugLevel)6, "StartTimer");
		}
		Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
		if (class120_5 != null && class120_5.Method02506() != null)
		{
			dictionary[4] = class120_5.Method02506();
			return OpCustom(70, dictionary, false, 1, false);
		}
		if (encryptionMode3 == (EncryptionMode)70 && connectionProtocol5 != ConnectionProtocol.Udp)
		{
			Debug.LogWarning("ChangeName" + Class033.serverSettings1.Protocol);
			Class033.serverSettings1.Protocol = ConnectionProtocol.Udp;
			connectionProtocol5 = ConnectionProtocol.Udp;
		}
		dictionary[37] = (byte)connectionProtocol5;
		dictionary[100] = (byte)encryptionMode3;
		dictionary[201] = text922;
		dictionary[112] = text924;
		if (!string.IsNullOrEmpty(text923))
		{
			dictionary[140] = text923;
		}
		if (class120_5 != null)
		{
			if (!string.IsNullOrEmpty(class120_5.Method00596()))
			{
				dictionary[123] = class120_5.Method00596();
			}
			if (class120_5.Method02512() != (CustomAuthenticationType)23)
			{
				dictionary[58] = (byte)class120_5.Method02512();
				if (!string.IsNullOrEmpty(class120_5.Method02506()))
				{
					dictionary[10] = class120_5.Method02506();
				}
				else
				{
					if (!string.IsNullOrEmpty(class120_5.Method02511()))
					{
						dictionary[168] = class120_5.Method02511();
					}
					if (class120_5.Method02505() != null)
					{
						dictionary[140] = class120_5.Method02505();
					}
				}
			}
		}
		return OpCustom(143, dictionary, true, 1, base.IsEncryptionAvailable);
	}

	public virtual bool Method03589(Class202 class202_4)
	{
		if ((int)DebugOut >= 3)
		{
			base.Listener.DebugReturn(DebugLevel.INFO, "OpJoinRoom()");
		}
		Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
		if (!string.IsNullOrEmpty(class202_4.text164))
		{
			dictionary[byte.MaxValue] = class202_4.text164;
		}
		if (class202_4.flag329)
		{
			dictionary[215] = (byte)1;
			if (class202_4.class173_2 != null)
			{
				dictionary[213] = class202_4.class173_2.text138;
				dictionary[212] = (byte)class202_4.class173_2.lobbyType1;
			}
		}
		if (class202_4.flag330)
		{
			dictionary[215] = (byte)3;
		}
		if (class202_4.arrayOfText13 != null && class202_4.arrayOfText13.Length > 0)
		{
			dictionary[238] = class202_4.arrayOfText13;
		}
		if (class202_4.flag328)
		{
			if (class202_4.hashtable4 != null && class202_4.hashtable4.Count > 0)
			{
				dictionary[249] = class202_4.hashtable4;
				dictionary[250] = true;
			}
			if (class202_4.flag329)
			{
				Method03580(dictionary, class202_4.class321_1);
			}
		}
		return OpCustom(226, dictionary, true);
	}

	public virtual bool Method03590()
	{
		if ((int)DebugOut >= 3)
		{
			base.Listener.DebugReturn(DebugLevel.INFO, "OpLeaveLobby()");
		}
		return OpCustom(228, null, true);
	}
}
