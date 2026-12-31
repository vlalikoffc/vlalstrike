using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using ExitGames.Client.Photon;
using UnityEngine;

public static class Class033
{
	public delegate void Delegate015();

	public delegate void Delegate016(Class012 class012_40);

	public delegate void Delegate017(object[] arrayOfObject17);

	public delegate void Delegate018(short shortValue12, string text551);

	public delegate void Delegate019(VlbsProps hashtable17);

	public delegate void Delegate020(string text552);

	public delegate void Delegate021(DisconnectCause disconnectCause1);

	public delegate void Delegate022(byte byteValue203, object value123, int number1255);

	public const string text36 = "1.92";

	internal const string text37 = "PhotonServerSettings";

	internal static readonly MonoBehaviour205 monoBehaviour205_1;

	internal static Class378 class378_1;

	public static readonly int number82;

	public static ServerSettings serverSettings1;

	public static Delegate015 delegate015_1;

	public static Delegate015 delegate015_2;

	public static Delegate016 delegate016_1;

	public static Delegate018 delegate018_1;

	public static Delegate018 delegate018_2;

	public static Delegate015 delegate015_3;

	public static Delegate015 delegate015_4;

	public static Delegate015 delegate015_5;

	public static Delegate021 delegate021_1;

	public static Delegate015 delegate015_6;

	public static Delegate021 delegate021_2;

	public static Delegate017 delegate017_1;

	public static Delegate015 delegate015_7;

	public static Delegate015 delegate015_8;

	public static Delegate016 delegate016_2;

	public static Delegate016 delegate016_3;

	public static Delegate018 delegate018_3;

	public static Delegate015 delegate015_9;

	public static Delegate015 delegate015_10;

	public static Delegate019 delegate019_1;

	public static Delegate017 delegate017_2;

	public static Delegate015 delegate015_11;

	public static Delegate020 delegate020_1;

	public static Delegate017 delegate017_3;

	public static Delegate017 delegate017_4;

	public static Delegate017 delegate017_5;

	public static Delegate017 delegate017_6;

	public static Delegate015 delegate015_12;

	public static bool flag99;

	public static PhotonLogLevel photonLogLevel1;

	public static float number83;

	public static float number84;

	public static float number85;

	public static bool flag100;

	public static bool flag101;

	public static Dictionary<string, GameObject> dictionary7;

	public static HashSet<GameObject> set1;

	public static Type type5;

	public static bool flag102;

	private static bool flag103;

	private static Class025 class025_1;

	[Obsolete("Used for compatibility with Unity networking only.")]
	public static int number86;

	private static bool flag104;

	private static bool flag105;

	private static int number87;

	private static int number88;

	private static bool flag106;

	private static Stopwatch stopwatch1;

	public static float number89;

	internal static int number90;

	internal static int number91;

	internal static List<int> listOfNumber1;

	public static bool flag107;

	private static Delegate022 delegate022_1;

	private static string text38;

	private static List<Class032> listOfClass032_1;

	private static bool flag108;

	[CompilerGenerated]
	private static SupportClass.IntegerMillisecondsDelegate integerMillisecondsDelegate1;

	public static string TextProp14
	{
		get
		{
			return Method01072();
		}
		set
		{
			Method01073(value);
		}
	}

	public static string TextProp15
	{
		get
		{
			return Method01074();
		}
	}

	public static CloudRegionCode CloudRegionCodeProp1
	{
		get
		{
			return Method01075();
		}
	}

	public static bool FlagProp28
	{
		get
		{
			return Method01076();
		}
	}

	public static bool FlagProp29
	{
		get
		{
			return Method01077();
		}
	}

	public static bool FlagProp30
	{
		get
		{
			return Method01078();
		}
	}

	public static ConnectionState ConnectionStateProp1
	{
		get
		{
			return Method01079();
		}
	}

	public static ClientState ClientStateProp1
	{
		get
		{
			return Method01080();
		}
	}

	public static ServerConnection ServerConnectionProp1
	{
		get
		{
			return Method01081();
		}
	}

	public static Class120 Class120Prop1
	{
		get
		{
			return Method01082();
		}
		set
		{
			Method01083(value);
		}
	}

	public static Class025 Class025Prop1
	{
		get
		{
			return Method01084();
		}
	}

	public static Class012 Class012Prop1
	{
		get
		{
			return Method01085();
		}
	}

	public static Class012 Class012Prop2
	{
		get
		{
			return Method01086();
		}
	}

	public static string TextProp16
	{
		get
		{
			return Method01087();
		}
		set
		{
			Method01088(value);
		}
	}

	public static Class012[] ArrayOfClass012Prop1
	{
		get
		{
			return Method01089();
		}
	}

	public static Class012[] ArrayOfClass012Prop2
	{
		get
		{
			return Method01090();
		}
	}

	public static List<Class032> ListOfClass032Prop1
	{
		get
		{
			return Method01091();
		}
		internal set
		{
			Method01092(value);
		}
	}

	public static int NumberProp16
	{
		get
		{
			return Method01093();
		}
	}

	public static Interface018 Interface018Prop1
	{
		get
		{
			return Method01094();
		}
		set
		{
			Method01095(value);
		}
	}

	public static bool FlagProp31
	{
		get
		{
			return Method01096();
		}
		set
		{
			Method01097(value);
		}
	}

	public static bool FlagProp32
	{
		get
		{
			return Method01098();
		}
		set
		{
			Method01099(value);
		}
	}

	public static bool FlagProp33
	{
		get
		{
			return Method01100();
		}
		set
		{
			Method01101(value);
		}
	}

	public static bool FlagProp34
	{
		get
		{
			return Method01102();
		}
		set
		{
			Method01103(value);
		}
	}

	public static bool FlagProp35
	{
		get
		{
			return Method01104();
		}
		set
		{
			Method01105(value);
		}
	}

	public static List<Class223> ListOfClass223Prop1
	{
		get
		{
			return Method01106();
		}
		private set
		{
			Method01107(value);
		}
	}

	public static bool FlagProp36
	{
		get
		{
			return Method01108();
		}
	}

	public static Class173 Class173Prop1
	{
		get
		{
			return Method01109();
		}
		set
		{
			Method01110(value);
		}
	}

	public static int NumberProp17
	{
		get
		{
			return Method01111();
		}
		set
		{
			Method01112(value);
		}
	}

	public static int NumberProp18
	{
		get
		{
			return Method01113();
		}
		set
		{
			Method01114(value);
		}
	}

	public static bool FlagProp37
	{
		get
		{
			return Method01115();
		}
		set
		{
			Method01116(value);
		}
	}

	public static int NumberProp19
	{
		get
		{
			return Method01117();
		}
		set
		{
			Method01118(value);
		}
	}

	public static double doubleValueProp1
	{
		get
		{
			return Method01119();
		}
	}

	public static int NumberProp20
	{
		get
		{
			return Method01120();
		}
	}

	public static bool FlagProp38
	{
		get
		{
			return Method00622();
		}
	}

	public static bool FlagProp39
	{
		get
		{
			return Method01121();
		}
	}

	public static bool FlagProp40
	{
		get
		{
			return Method01122();
		}
	}

	public static int NumberProp21
	{
		get
		{
			return Method01123();
		}
	}

	public static int NumberProp22
	{
		get
		{
			return Method01124();
		}
	}

	public static int NumberProp23
	{
		get
		{
			return Method01125();
		}
	}

	public static int NumberProp24
	{
		get
		{
			return Method01126();
		}
	}

	public static bool FlagProp41
	{
		get
		{
			return Method01127();
		}
		set
		{
			Method01128(value);
		}
	}

	public static int NumberProp25
	{
		get
		{
			return Method01129();
		}
	}

	public static bool FlagProp42
	{
		get
		{
			return Method01130();
		}
		set
		{
			Method01131(value);
		}
	}

	public static int NumberProp26
	{
		get
		{
			return Method01132();
		}
	}

	public static int NumberProp27
	{
		get
		{
			return Method01133();
		}
		set
		{
			Method01134(value);
		}
	}

	public static int NumberProp28
	{
		get
		{
			return Method01135();
		}
		set
		{
			Method01136(value);
		}
	}

	public static bool FlagProp43
	{
		get
		{
			return Method01137();
		}
		set
		{
			Method01138(value);
		}
	}

	public static event Delegate022 Event002
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			Method01070(value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			Method01071(value);
		}
	}

	static Class033()
	{
		number82 = 100;
		serverSettings1 = (ServerSettings)Resources.Load("PhotonServerSettings", typeof(ServerSettings));
		flag99 = true;
		photonLogLevel1 = PhotonLogLevel.ErrorsOnly;
		number83 = 9.9E-05f;
		number84 = 1f;
		number85 = 0.01f;
		flag101 = true;
		dictionary7 = new Dictionary<string, GameObject>();
		type5 = typeof(MonoBehaviour);
		flag102 = true;
		flag103 = false;
		class025_1 = null;
		flag104 = false;
		flag105 = true;
		number87 = 50;
		number88 = 100;
		flag106 = true;
		number89 = 60f;
		number90 = 0;
		number91 = 0;
		listOfNumber1 = new List<int>();
		flag107 = false;
		if (serverSettings1 != null)
		{
			Application.runInBackground = serverSettings1.RunInBackground;
		}
		GameObject gameObject = new GameObject();
		monoBehaviour205_1 = gameObject.AddComponent<MonoBehaviour205>();
		gameObject.name = "PhotonMono";
		gameObject.hideFlags = HideFlags.HideInHierarchy;
		ConnectionProtocol protocol = serverSettings1.Protocol;
		class378_1 = new Class378(string.Empty, protocol);
		class378_1.QuickResendAttempts = 2;
		class378_1.SentCountAllowance = 7;
		stopwatch1 = new Stopwatch();
		stopwatch1.Start();
		class378_1.LocalMsTimestampDelegate = () => (int)stopwatch1.ElapsedMilliseconds;
	}

	[MethodImpl(MethodImplOptions.Synchronized)]
	public static void Method01070(Delegate022 delegate022_2)
	{
		Class033.delegate022_1 = (Delegate022)Delegate.Combine(Class033.delegate022_1, delegate022_2);
	}

	[MethodImpl(MethodImplOptions.Synchronized)]
	public static void Method01071(Delegate022 delegate022_3)
	{
		Class033.delegate022_1 = (Delegate022)Delegate.Remove(Class033.delegate022_1, delegate022_3);
	}

	public static string Method01072()
	{
		return text38;
	}

	public static void Method01073(string text553)
	{
		text38 = text553;
	}

	public static string Method01074()
	{
		return (class378_1 == null) ? "<not connected>" : class378_1.ServerAddress;
	}

	public static CloudRegionCode Method01075()
	{
		return (class378_1 == null || !Method01076() || Method01081() == ServerConnection.NameServer) ? CloudRegionCode.none : class378_1.Method01075();
	}

	public static bool Method01076()
	{
		if (Method01096())
		{
			return true;
		}
		if (class378_1 == null)
		{
			return false;
		}
		return !class378_1.flag621 && class378_1.Method07342() != ClientState.PeerCreated && class378_1.Method07342() != ClientState.Disconnected && class378_1.Method07342() != ClientState.Disconnecting && class378_1.Method07342() != ClientState.ConnectingToNameServer;
	}

	public static bool Method01077()
	{
		return class378_1.flag621 && !Method01096();
	}

	public static bool Method01078()
	{
		if (!Method01076())
		{
			return false;
		}
		if (Method01096())
		{
			return true;
		}
		switch (Method01080())
		{
		case ClientState.PeerCreated:
		case ClientState.ConnectingToGameserver:
		case ClientState.Joining:
		case ClientState.ConnectingToMasterserver:
		case ClientState.Disconnecting:
		case ClientState.Disconnected:
		case ClientState.ConnectingToNameServer:
		case ClientState.Authenticating:
			return false;
		default:
			return true;
		}
	}

	public static ConnectionState Method01079()
	{
		if (Method01096())
		{
			return ConnectionState.Connected;
		}
		if (class378_1 == null)
		{
			return ConnectionState.Disconnected;
		}
		switch (class378_1.PeerState)
		{
		case PeerStateValue.Disconnected:
			return ConnectionState.Disconnected;
		case PeerStateValue.Connecting:
			return ConnectionState.Connecting;
		case PeerStateValue.Connected:
			return ConnectionState.Connected;
		case PeerStateValue.Disconnecting:
			return ConnectionState.Disconnecting;
		case PeerStateValue.InitializingApplication:
			return ConnectionState.InitializingApplication;
		default:
			return ConnectionState.Disconnected;
		}
	}

	public static ClientState Method01080()
	{
		if (Method01096())
		{
			return (class025_1 == null) ? ClientState.ConnectedToMaster : ClientState.Joined;
		}
		if (class378_1 == null)
		{
			return ClientState.Disconnected;
		}
		return class378_1.Method07342();
	}

	public static ServerConnection Method01081()
	{
		return (class378_1 == null) ? ServerConnection.NameServer : class378_1.Method01081();
	}

	public static Class120 Method01082()
	{
		return (class378_1 == null) ? null : class378_1.Method01082();
	}

	public static void Method01083(Class120 class120_2)
	{
		if (class378_1 != null)
		{
			class378_1.Method01083(class120_2);
		}
	}

	public static Class025 Method01084()
	{
		if (flag103)
		{
			return class025_1;
		}
		return class378_1.Method07329();
	}

	public static Class012 Method01085()
	{
		if (class378_1 == null)
		{
			return null;
		}
		return class378_1.Method07365();
	}

	public static Class012 Method01086()
	{
		if (Method01096())
		{
			return Method01085();
		}
		if (class378_1 == null)
		{
			return null;
		}
		return class378_1.Method07293(class378_1.Method07350());
	}

	public static string Method01087()
	{
		return class378_1.Method07311();
	}

	public static void Method01088(string text554)
	{
		class378_1.Method07359(text554);
	}

	public static Class012[] Method01089()
	{
		if (class378_1 == null)
		{
			return new Class012[0];
		}
		return class378_1.arrayOfClass012_3;
	}

	public static Class012[] Method01090()
	{
		if (class378_1 == null)
		{
			return new Class012[0];
		}
		return class378_1.arrayOfClass012_2;
	}

	public static List<Class032> Method01091()
	{
		return listOfClass032_1;
	}

	internal static void Method01092(List<Class032> listOfClass032_2)
	{
		listOfClass032_1 = listOfClass032_2;
	}

	public static int Method01093()
	{
		return (class378_1 != null) ? class378_1.Method07276() : 0;
	}

	public static Interface018 Method01094()
	{
		return class378_1.interface018_1;
	}

	public static void Method01095(Interface018 interface018_2)
	{
		class378_1.interface018_1 = interface018_2;
	}

	public static bool Method01096()
	{
		return flag103;
	}

	public static void Method01097(bool flag735)
	{
		if (flag735 == flag103)
		{
			return;
		}
		if (flag735 && Method01076())
		{
			UnityEngine.Debug.LogError("Can't start OFFLINE mode while connected!");
			return;
		}
		if (class378_1.PeerState != PeerStateValue.Disconnected)
		{
			class378_1.Disconnect();
		}
		flag103 = flag735;
		if (flag103)
		{
			class378_1.Method07287(-1);
			Class378.Method07326(PhotonNetworkingMessage.OnConnectedToMaster);
		}
		else
		{
			class025_1 = null;
			class378_1.Method07287(-1);
		}
	}

	public static bool Method01098()
	{
		return flag104;
	}

	public static void Method01099(bool flag736)
	{
		flag104 = flag736;
		if (flag104 && Method01084() != null)
		{
			class378_1.Method07351();
		}
	}

	public static bool Method01100()
	{
		return flag105;
	}

	public static void Method01101(bool flag737)
	{
		if (Method01084() != null)
		{
			UnityEngine.Debug.LogError("Setting autoCleanUpPlayerObjects while in a room is not supported.");
		}
		else
		{
			flag105 = flag737;
		}
	}

	public static bool Method01102()
	{
		return serverSettings1.JoinLobby;
	}

	public static void Method01103(bool flag738)
	{
		serverSettings1.JoinLobby = flag738;
	}

	public static bool Method01104()
	{
		return serverSettings1.EnableLobbyStatistics;
	}

	public static void Method01105(bool flag739)
	{
		serverSettings1.EnableLobbyStatistics = flag739;
	}

	public static List<Class223> Method01106()
	{
		return class378_1.listOfClass223_1;
	}

	private static void Method01107(List<Class223> listOfClass223_2)
	{
		class378_1.listOfClass223_1 = listOfClass223_2;
	}

	public static bool Method01108()
	{
		return class378_1.flag622;
	}

	public static Class173 Method01109()
	{
		return class378_1.Method01109();
	}

	public static void Method01110(Class173 class173_4)
	{
		class378_1.Method01110(class173_4);
	}

	public static int Method01111()
	{
		return 1000 / number87;
	}

	public static void Method01112(int number1256)
	{
		number87 = 1000 / number1256;
		if (monoBehaviour205_1 != null)
		{
			monoBehaviour205_1.number411 = number87;
		}
		if (number1256 < Method01113())
		{
			Method01114(number1256);
		}
	}

	public static int Method01113()
	{
		return 1000 / number88;
	}

	public static void Method01114(int number1257)
	{
		if (number1257 > Method01111())
		{
			UnityEngine.Debug.LogError("Error: Can not set the OnSerialize rate higher than the overall SendRate.");
			number1257 = Method01111();
		}
		number88 = 1000 / number1257;
		if (monoBehaviour205_1 != null)
		{
			monoBehaviour205_1.number412 = number88;
		}
	}

	public static bool Method01115()
	{
		return flag106;
	}

	public static void Method01116(bool flag740)
	{
		if (flag740)
		{
			MonoBehaviour205.Method04136();
		}
		class378_1.IsSendingOnlyAcks = !flag740;
		flag106 = flag740;
	}

	public static int Method01117()
	{
		return class378_1.LimitOfUnreliableCommands;
	}

	public static void Method01118(int number1258)
	{
		class378_1.LimitOfUnreliableCommands = number1258;
	}

	public static double Method01119()
	{
		uint num = (uint)Method01120();
		double num2 = num;
		return num2 / 1000.0;
	}

	public static int Method01120()
	{
		if (Method01096())
		{
			return (int)stopwatch1.ElapsedMilliseconds;
		}
		return class378_1.ServerTimeInMilliSeconds;
	}

	public static bool Method00622()
	{
		if (Method01096())
		{
			return true;
		}
		return class378_1.Method07350() == Method01085().Method00620();
	}

	public static bool Method01121()
	{
		return Method01080() == ClientState.Joined;
	}

	public static bool Method01122()
	{
		return !Method00622() && Method01084() != null;
	}

	public static int Method01123()
	{
		return class378_1.Method07300();
	}

	public static int Method01124()
	{
		return class378_1.Method07362();
	}

	public static int Method01125()
	{
		return class378_1.Method07362() + class378_1.Method07300();
	}

	public static int Method01126()
	{
		return class378_1.Method07317();
	}

	public static bool Method01127()
	{
		return class378_1.TrafficStatsEnabled;
	}

	public static void Method01128(bool flag741)
	{
		class378_1.TrafficStatsEnabled = flag741;
	}

	public static int Method01129()
	{
		return class378_1.ResentReliableCommands;
	}

	public static bool Method01130()
	{
		return class378_1.CrcEnabled;
	}

	public static void Method01131(bool flag742)
	{
		if (!Method01076() && !Method01077())
		{
			class378_1.CrcEnabled = flag742;
		}
		else
		{
			UnityEngine.Debug.Log("Can't change CrcCheckEnabled while being connected. CrcCheckEnabled stays " + class378_1.CrcEnabled);
		}
	}

	public static int Method01132()
	{
		return class378_1.PacketLossByCrc;
	}

	public static int Method01133()
	{
		return class378_1.SentCountAllowance;
	}

	public static void Method01134(int number1259)
	{
		if (number1259 < 3)
		{
			number1259 = 3;
		}
		if (number1259 > 10)
		{
			number1259 = 10;
		}
		class378_1.SentCountAllowance = number1259;
	}

	public static int Method01135()
	{
		return class378_1.QuickResendAttempts;
	}

	public static void Method01136(int number1260)
	{
		if (number1260 < 0)
		{
			number1260 = 0;
		}
		if (number1260 > 3)
		{
			number1260 = 3;
		}
		class378_1.QuickResendAttempts = (byte)number1260;
	}

	public static bool Method01137()
	{
		return flag108;
	}

	public static void Method01138(bool flag743)
	{
		flag108 = flag743;
	}

	public static void Method01139(ConnectionProtocol connectionProtocol1)
	{
		class378_1.TransportProtocol = connectionProtocol1;
	}

	public static bool Method01140(string text555)
	{
		if (class378_1.PeerState != PeerStateValue.Disconnected)
		{
			UnityEngine.Debug.LogWarning("ConnectUsingSettings() failed. Can only connect while in state 'Disconnected'. Current state: " + class378_1.PeerState);
			return false;
		}
		if (serverSettings1 == null)
		{
			UnityEngine.Debug.LogError("Can't connect: Loading settings failed. ServerSettings asset must be in any 'Resources' folder as: PhotonServerSettings");
			return false;
		}
		if (serverSettings1.HostType == ServerSettings.Enum108.NotSet)
		{
			UnityEngine.Debug.LogError("You did not select a Hosting Type in your PhotonServerSettings. Please set it up or don't use ConnectUsingSettings().");
			return false;
		}
		if (photonLogLevel1 == PhotonLogLevel.ErrorsOnly)
		{
			photonLogLevel1 = serverSettings1.PunLogging;
		}
		if (class378_1.DebugOut == DebugLevel.ERROR)
		{
			class378_1.DebugOut = serverSettings1.NetworkLogging;
		}
		Method01139(serverSettings1.Protocol);
		class378_1.Method07360(serverSettings1.AppID, text555);
		if (serverSettings1.HostType == ServerSettings.Enum108.OfflineMode)
		{
			Method01097(true);
			return true;
		}
		if (Method01096())
		{
			UnityEngine.Debug.LogWarning("ConnectUsingSettings() disabled the offline mode. No longer offline.");
		}
		Method01097(false);
		Method01116(true);
		class378_1.flag621 = true;
		if (serverSettings1.HostType == ServerSettings.Enum108.SelfHosted)
		{
			class378_1.Method07279(false);
			class378_1.Method07357((serverSettings1.ServerPort != 0) ? (serverSettings1.ServerAddress + ":" + serverSettings1.ServerPort) : serverSettings1.ServerAddress);
			return class378_1.Method01842(class378_1.Method07308(), ServerConnection.MasterServer);
		}
		if (serverSettings1.HostType == ServerSettings.Enum108.BestRegion)
		{
			return Method01144(text555);
		}
		return class378_1.Method07361(serverSettings1.PreferredRegion);
	}

	public static bool Method01141(string text557, int number1261, string text556, string text558)
	{
		if (class378_1.PeerState != PeerStateValue.Disconnected)
		{
			UnityEngine.Debug.LogWarning("ConnectToMaster() failed. Can only connect while in state 'Disconnected'. Current state: " + class378_1.PeerState);
			return false;
		}
		if (Method01096())
		{
			Method01097(false);
			UnityEngine.Debug.LogWarning("ConnectToMaster() disabled the offline mode. No longer offline.");
		}
		if (!Method01115())
		{
			Method01116(true);
			UnityEngine.Debug.LogWarning("ConnectToMaster() enabled isMessageQueueRunning. Needs to be able to dispatch incoming messages.");
		}
		class378_1.Method07360(text556, text558);
		class378_1.Method07279(false);
		class378_1.flag621 = true;
		class378_1.Method07357((number1261 != 0) ? (text557 + ":" + number1261) : text557);
		return class378_1.Method01842(class378_1.Method07308(), ServerConnection.MasterServer);
	}

	public static bool Method01142()
	{
		if (string.IsNullOrEmpty(class378_1.Method07308()))
		{
			UnityEngine.Debug.LogWarning("Reconnect() failed. It seems the client wasn't connected before?! Current state: " + class378_1.PeerState);
			return false;
		}
		if (class378_1.PeerState != PeerStateValue.Disconnected)
		{
			UnityEngine.Debug.LogWarning("Reconnect() failed. Can only connect while in state 'Disconnected'. Current state: " + class378_1.PeerState);
			return false;
		}
		if (Method01096())
		{
			Method01097(false);
			UnityEngine.Debug.LogWarning("Reconnect() disabled the offline mode. No longer offline.");
		}
		if (!Method01115())
		{
			Method01116(true);
			UnityEngine.Debug.LogWarning("Reconnect() enabled isMessageQueueRunning. Needs to be able to dispatch incoming messages.");
		}
		class378_1.Method07279(false);
		class378_1.flag621 = false;
		return class378_1.Method07312();
	}

	public static bool Method01143()
	{
		if (class378_1.PeerState != PeerStateValue.Disconnected)
		{
			UnityEngine.Debug.LogWarning("ReconnectAndRejoin() failed. Can only connect while in state 'Disconnected'. Current state: " + class378_1.PeerState);
			return false;
		}
		if (Method01096())
		{
			Method01097(false);
			UnityEngine.Debug.LogWarning("ReconnectAndRejoin() disabled the offline mode. No longer offline.");
		}
		if (string.IsNullOrEmpty(class378_1.Method07333()))
		{
			UnityEngine.Debug.LogWarning("ReconnectAndRejoin() failed. It seems the client wasn't connected to a game server before (no address).");
			return false;
		}
		if (class378_1.class202_1 == null)
		{
			UnityEngine.Debug.LogWarning("ReconnectAndRejoin() failed. It seems the client doesn't have any previous room to re-join.");
			return false;
		}
		if (!Method01115())
		{
			Method01116(true);
			UnityEngine.Debug.LogWarning("ReconnectAndRejoin() enabled isMessageQueueRunning. Needs to be able to dispatch incoming messages.");
		}
		class378_1.Method07279(false);
		class378_1.flag621 = false;
		return class378_1.Method01143();
	}

	public static bool Method01144(string text559)
	{
		return Method01144(text559, serverSettings1.AppID);
	}

	public static bool Method01144(string text561, string text560)
	{
		if (class378_1.PeerState != PeerStateValue.Disconnected)
		{
			UnityEngine.Debug.LogWarning("ConnectToBestCloudServer() failed. Can only connect while in state 'Disconnected'. Current state: " + class378_1.PeerState);
			return false;
		}
		if (serverSettings1 == null)
		{
			UnityEngine.Debug.LogError("Can't connect: Loading settings failed. ServerSettings asset must be in any 'Resources' folder as: PhotonServerSettings");
			return false;
		}
		if (serverSettings1.HostType == ServerSettings.Enum108.OfflineMode)
		{
			return Method01140(text561);
		}
		class378_1.flag621 = true;
		class378_1.Method07360(text560, text561);
		return class378_1.Method07315();
	}

	public static bool Method01145(CloudRegionCode cloudRegionCode9, string text563, string text562)
	{
		if (class378_1.PeerState != PeerStateValue.Disconnected)
		{
			UnityEngine.Debug.LogWarning("ConnectToRegion() failed. Can only connect while in state 'Disconnected'. Current state: " + class378_1.PeerState);
			return false;
		}
		if (serverSettings1 == null)
		{
			UnityEngine.Debug.LogError("Can't connect: ServerSettings asset must be in any 'Resources' folder as: PhotonServerSettings");
			return false;
		}
		if (serverSettings1.HostType == ServerSettings.Enum108.OfflineMode)
		{
			return Method01140(text563);
		}
		class378_1.flag621 = true;
		class378_1.Method07360(text562, text563);
		if (cloudRegionCode9 != CloudRegionCode.none)
		{
			return class378_1.Method07361(cloudRegionCode9);
		}
		return false;
	}

	public static void Method01146(CloudRegionCode cloudRegionCode10)
	{
		MonoBehaviour205.Method04137(cloudRegionCode10);
	}

	public static void Method01147()
	{
		throw new NotImplementedException("not available at the moment");
	}

	public static void Method01148()
	{
		class378_1.TrafficStatsReset();
	}

	public static string Method01149()
	{
		if (class378_1 == null || Method01096())
		{
			return "Offline or in OfflineMode. No VitalStats available.";
		}
		return class378_1.VitalStatsToString(false);
	}

	[Obsolete("Used for compatibility with Unity networking only. Encryption is automatically initialized while connecting.")]
	public static void Method01150()
	{
	}

	private static bool Method01151()
	{
		if (Method01076())
		{
			return true;
		}
		UnityEngine.Debug.LogError("Cannot send messages when not connected. Either connect to Photon OR use offline mode!");
		return false;
	}

	public static void Method01152()
	{
		if (Method01096())
		{
			Method01097(false);
			class025_1 = null;
			class378_1.Method07337(ClientState.Disconnecting);
			class378_1.OnStatusChanged(StatusCode.Disconnect);
		}
		else if (class378_1 != null)
		{
			class378_1.Disconnect();
		}
	}

	public static bool Method01153(string[] arrayOfText43)
	{
		if (class378_1 == null || flag103)
		{
			return false;
		}
		return class378_1.Method03578(arrayOfText43);
	}

	public static bool Method01154(string text564)
	{
		return Method01154(text564, null, null, null);
	}

	public static bool Method01154(string text565, Class321 class321_3, Class173 class173_5)
	{
		return Method01154(text565, class321_3, class173_5, null);
	}

	public static bool Method01154(string text566, Class321 class321_4, Class173 class173_6, string[] arrayOfText44)
	{
		if (Method01096())
		{
			if (class025_1 != null)
			{
				UnityEngine.Debug.LogError("CreateRoom failed. In offline mode you still have to leave a room to enter another.");
				return false;
			}
			Method01159(text566, class321_4, true);
			return true;
		}
		if (class378_1.Method01081() != ServerConnection.MasterServer || !Method01078())
		{
			UnityEngine.Debug.LogError("CreateRoom failed. Client is not on Master Server or not yet ready to call operations. Wait for callback: OnJoinedLobby or OnConnectedToMaster.");
			return false;
		}
		class173_6 = class173_6 ?? ((!class378_1.flag622) ? null : class378_1.Method01109());
		Class202 class202_7 = new Class202();
		class202_7.text164 = text566;
		class202_7.class321_1 = class321_4;
		class202_7.class173_2 = class173_6;
		class202_7.arrayOfText13 = arrayOfText44;
		return class378_1.Method07289(class202_7);
	}

	public static bool Method01155(string text567)
	{
		return Method01155(text567, null);
	}

	public static bool Method01155(string text568, string[] arrayOfText45)
	{
		if (Method01096())
		{
			if (class025_1 != null)
			{
				UnityEngine.Debug.LogError("JoinRoom failed. In offline mode you still have to leave a room to enter another.");
				return false;
			}
			Method01159(text568, null, true);
			return true;
		}
		if (class378_1.Method01081() != ServerConnection.MasterServer || !Method01078())
		{
			UnityEngine.Debug.LogError("JoinRoom failed. Client is not on Master Server or not yet ready to call operations. Wait for callback: OnJoinedLobby or OnConnectedToMaster.");
			return false;
		}
		if (string.IsNullOrEmpty(text568))
		{
			UnityEngine.Debug.LogError("JoinRoom failed. A roomname is required. If you don't know one, how will you join?");
			return false;
		}
		Class202 class202_8 = new Class202();
		class202_8.text164 = text568;
		class202_8.arrayOfText13 = arrayOfText45;
		return class378_1.Method03589(class202_8);
	}

	public static bool Method01156(string text569, Class321 class321_5, Class173 class173_7)
	{
		return Method01156(text569, class321_5, class173_7, null);
	}

	public static bool Method01156(string text570, Class321 class321_6, Class173 class173_8, string[] arrayOfText46)
	{
		if (Method01096())
		{
			if (class025_1 != null)
			{
				UnityEngine.Debug.LogError("JoinOrCreateRoom failed. In offline mode you still have to leave a room to enter another.");
				return false;
			}
			Method01159(text570, class321_6, true);
			return true;
		}
		if (class378_1.Method01081() != ServerConnection.MasterServer || !Method01078())
		{
			UnityEngine.Debug.LogError("JoinOrCreateRoom failed. Client is not on Master Server or not yet ready to call operations. Wait for callback: OnJoinedLobby or OnConnectedToMaster.");
			return false;
		}
		if (string.IsNullOrEmpty(text570))
		{
			UnityEngine.Debug.LogError("JoinOrCreateRoom failed. A roomname is required. If you don't know one, how will you join?");
			return false;
		}
		class173_8 = class173_8 ?? ((!class378_1.flag622) ? null : class378_1.Method01109());
		Class202 class202_9 = new Class202();
		class202_9.text164 = text570;
		class202_9.class321_1 = class321_6;
		class202_9.class173_2 = class173_8;
		class202_9.flag329 = true;
		class202_9.hashtable4 = Method01085().Method00608();
		class202_9.arrayOfText13 = arrayOfText46;
		return class378_1.Method03589(class202_9);
	}

	public static bool Method01157()
	{
		return Method01157(null, 0, MatchmakingMode.FillRoom, null, null);
	}

	public static bool Method01157(VlbsProps hashtable18, byte byteValue204)
	{
		return Method01157(hashtable18, byteValue204, MatchmakingMode.FillRoom, null, null);
	}

	public static bool Method01157(VlbsProps hashtable19, byte byteValue205, MatchmakingMode matchmakingMode1, Class173 class173_9, string text571, string[] arrayOfText47 = null)
	{
		if (Method01096())
		{
			if (class025_1 != null)
			{
				UnityEngine.Debug.LogError("JoinRandomRoom failed. In offline mode you still have to leave a room to enter another.");
				return false;
			}
			Method01159("offline room", null, true);
			return true;
		}
		if (class378_1.Method01081() != ServerConnection.MasterServer || !Method01078())
		{
			UnityEngine.Debug.LogError("JoinRandomRoom failed. Client is not on Master Server or not yet ready to call operations. Wait for callback: OnJoinedLobby or OnConnectedToMaster.");
			return false;
		}
		class173_9 = class173_9 ?? ((!class378_1.flag622) ? null : class378_1.Method01109());
		OpJoinRandomRoomParams opJoinRandomRoomParams = new OpJoinRandomRoomParams();
		opJoinRandomRoomParams.ExpectedCustomRoomProperties = hashtable19;
		opJoinRandomRoomParams.ExpectedMaxPlayers = byteValue205;
		opJoinRandomRoomParams.MatchingType = matchmakingMode1;
		opJoinRandomRoomParams.TypedLobby = class173_9;
		opJoinRandomRoomParams.SqlLobbyFilter = text571;
		opJoinRandomRoomParams.ExpectedUsers = arrayOfText47;
		return class378_1.Method03576(opJoinRandomRoomParams);
	}

	public static bool Method01158(string text572)
	{
		if (Method01096())
		{
			UnityEngine.Debug.LogError("ReJoinRoom failed due to offline mode.");
			return false;
		}
		if (class378_1.Method01081() != ServerConnection.MasterServer || !Method01078())
		{
			UnityEngine.Debug.LogError("ReJoinRoom failed. Client is not on Master Server or not yet ready to call operations. Wait for callback: OnJoinedLobby or OnConnectedToMaster.");
			return false;
		}
		if (string.IsNullOrEmpty(text572))
		{
			UnityEngine.Debug.LogError("ReJoinRoom failed. A roomname is required. If you don't know one, how will you join?");
			return false;
		}
		Class202 class202_10 = new Class202();
		class202_10.text164 = text572;
		class202_10.flag330 = true;
		class202_10.hashtable4 = Method01085().Method00608();
		return class378_1.Method03589(class202_10);
	}

	private static void Method01159(string text573, Class321 class321_7, bool flag744)
	{
		class025_1 = new Class025(text573, class321_7);
		class378_1.Method07287(1);
		class378_1.Method07337(ClientState.ConnectingToGameserver);
		class378_1.OnStatusChanged(StatusCode.Connect);
		class025_1.Method00786(1);
		if (flag744)
		{
			Class378.Method07326(PhotonNetworkingMessage.OnCreatedRoom);
		}
		Class378.Method07326(PhotonNetworkingMessage.OnJoinedRoom);
	}

	public static bool Method01160()
	{
		return Method01160(null);
	}

	public static bool Method01160(Class173 class173_10)
	{
		if (Method01076() && Method01081() == ServerConnection.MasterServer)
		{
			if (class173_10 == null)
			{
				class173_10 = Class173.class173_1;
			}
			bool flag = class378_1.Method03585(class173_10);
			if (flag)
			{
				class378_1.Method01110(class173_10);
			}
			return flag;
		}
		return false;
	}

	public static bool Method01161()
	{
		if (Method01076() && Method01081() == ServerConnection.MasterServer)
		{
			return class378_1.Method03590();
		}
		return false;
	}

	public static bool Method01162(bool flag745 = true)
	{
		flag107 = true;
		if (Method01096())
		{
			class025_1 = null;
			class378_1.Method07337(ClientState.PeerCreated);
			Class378.Method07326(PhotonNetworkingMessage.OnLeftRoom);
			return true;
		}
		if (Method01084() == null)
		{
			UnityEngine.Debug.LogWarning("PhotonNetwork.room is null. You don't have to call LeaveRoom() when you're not in one. State: " + Method01080());
		}
		else
		{
			flag745 = flag745 && Method01084().Method00769() != 0;
		}
		return class378_1.Method03575(flag745);
	}

	public static bool Method01163(Class173 class173_11, string text574)
	{
		return class378_1.Method03568(class173_11, text574);
	}

	public static Class329[] Method01164()
	{
		if (Method01096() || class378_1 == null)
		{
			return new Class329[0];
		}
		return class378_1.arrayOfClass329_3;
	}

	public static void Method01165(VlbsProps hashtable20)
	{
		if (hashtable20 == null)
		{
			hashtable20 = new VlbsProps();
			foreach (object key in Method01085().Method00608().Keys)
			{
				hashtable20[(string)key] = null;
			}
		}
		if (Method01084() != null && Method01084().Method06322())
		{
			Method01085().Method00602(hashtable20);
		}
		else
		{
			Method01085().Method00600(hashtable20);
		}
	}

	public static void Method01166(string[] arrayOfText48)
	{
		if (arrayOfText48 == null || arrayOfText48.Length == 0 || Method01085().Method00608() == null)
		{
			Method01085().Method00595(new VlbsProps());
			return;
		}
		foreach (string key in arrayOfText48)
		{
			if (Method01085().Method00608().ContainsKey(key))
			{
				Method01085().Method00608().Remove(key);
			}
		}
	}

	public static bool Method01167(byte byteValue206, object value124, bool flag746, Class112 class112_6)
	{
		if (!Method01121() || byteValue206 >= 200)
		{
			UnityEngine.Debug.LogWarning("RaiseEvent() failed. Your event is not being sent! Check if your are in a Room and the eventCode must be less than 200 (0..199).");
			return false;
		}
		return class378_1.Method03577(byteValue206, value124, flag746, class112_6);
	}

	public static int Method01168()
	{
		int num = Method01168(Method01085().Method00620());
		listOfNumber1.Add(num);
		return num;
	}

	public static int Method01169()
	{
		if (!Method00622())
		{
			UnityEngine.Debug.LogError("Only the Master Client can AllocateSceneViewID(). Check PhotonNetwork.isMasterClient!");
			return -1;
		}
		int num = Method01168(0);
		listOfNumber1.Add(num);
		return num;
	}

	private static int Method01168(int number1262)
	{
		if (number1262 == 0)
		{
			int num = number91;
			int num2 = number1262 * number82;
			for (int i = 1; i < number82; i++)
			{
				num = (num + 1) % number82;
				if (num != 0)
				{
					int num3 = num + num2;
					if (!class378_1.dictionary132.ContainsKey(num3))
					{
						number91 = num;
						return num3;
					}
				}
			}
			throw new Exception(string.Format("AllocateViewID() failed. Room (user {0}) is out of 'scene' viewIDs. It seems all available are in use.", number1262));
		}
		int num4 = number90;
		int num5 = number1262 * number82;
		for (int j = 1; j < number82; j++)
		{
			num4 = (num4 + 1) % number82;
			if (num4 != 0)
			{
				int num6 = num4 + num5;
				if (!class378_1.dictionary132.ContainsKey(num6) && !listOfNumber1.Contains(num6))
				{
					number90 = num4;
					return num6;
				}
			}
		}
		throw new Exception(string.Format("AllocateViewID() failed. User {0} is out of subIds, as all viewIDs are used.", number1262));
	}

	private static int[] Method01170(int number1263)
	{
		int[] array = new int[number1263];
		for (int i = 0; i < number1263; i++)
		{
			array[i] = Method01168(0);
		}
		return array;
	}

	public static void Method01171(int number1264)
	{
		listOfNumber1.Remove(number1264);
		if (class378_1.dictionary132.ContainsKey(number1264))
		{
			UnityEngine.Debug.LogWarning(string.Format("UnAllocateViewID() should be called after the PhotonView was destroyed (GameObject.Destroy()). ViewID: {0} still found in: {1}", number1264, class378_1.dictionary132[number1264]));
		}
	}

	public static GameObject Method01172(string text575, Vector3 vector3_213, Quaternion rotation22, byte byteValue207)
	{
		return Method01172(text575, vector3_213, rotation22, byteValue207, null);
	}

	public static GameObject Method01172(string text576, Vector3 vector3_214, Quaternion rotation23, byte byteValue208, object[] arrayOfObject18)
	{
		if (!Method01076() || (flag99 && !Method01121()))
		{
			UnityEngine.Debug.LogError("Failed to Instantiate prefab: " + text576 + ". Client should be in a room. Current connectionStateDetailed: " + Method01080());
			return null;
		}
		GameObject value;
		if (!flag101 || !dictionary7.TryGetValue(text576, out value))
		{
			value = (GameObject)Resources.Load(text576, typeof(GameObject));
			if (flag101)
			{
				dictionary7.Add(text576, value);
			}
		}
		if (value == null)
		{
			UnityEngine.Debug.LogError("Failed to Instantiate prefab: " + text576 + ". Verify the Prefab is in a Resources folder (and not in a subfolder)");
			return null;
		}
		if (value.GetComponent<MonoBehaviour346>() == null)
		{
			UnityEngine.Debug.LogError("Failed to Instantiate prefab:" + text576 + ". Prefab must have a PhotonView component.");
			return null;
		}
		Component[] array = value.Method07078();
		int[] array2 = new int[array.Length];
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i] = Method01168(Method01085().Method00620());
		}
		VlbsProps hashtable43 = class378_1.Method07309(text576, vector3_214, rotation23, byteValue208, array2, arrayOfObject18, false);
		return class378_1.Method07330(hashtable43, class378_1.Method07365(), value);
	}

	public static GameObject Method01173(string text577, Vector3 vector3_215, Quaternion rotation24, byte byteValue209, object[] arrayOfObject19)
	{
		if (!Method01076() || (flag99 && !Method01121()))
		{
			UnityEngine.Debug.LogError("Failed to InstantiateSceneObject prefab: " + text577 + ". Client should be in a room. Current connectionStateDetailed: " + Method01080());
			return null;
		}
		if (!Method00622())
		{
			UnityEngine.Debug.LogError("Failed to InstantiateSceneObject prefab: " + text577 + ". Client is not the MasterClient in this room.");
			return null;
		}
		GameObject value;
		if (!flag101 || !dictionary7.TryGetValue(text577, out value))
		{
			value = (GameObject)Resources.Load(text577, typeof(GameObject));
			if (flag101)
			{
				dictionary7.Add(text577, value);
			}
		}
		if (value == null)
		{
			UnityEngine.Debug.LogError("Failed to InstantiateSceneObject prefab: " + text577 + ". Verify the Prefab is in a Resources folder (and not in a subfolder)");
			return null;
		}
		if (value.GetComponent<MonoBehaviour346>() == null)
		{
			UnityEngine.Debug.LogError("Failed to InstantiateSceneObject prefab:" + text577 + ". Prefab must have a PhotonView component.");
			return null;
		}
		Component[] array = value.Method07078();
		int[] array2 = Method01170(array.Length);
		if (array2 == null)
		{
			UnityEngine.Debug.LogError("Failed to InstantiateSceneObject prefab: " + text577 + ". No ViewIDs are free to use. Max is: " + number82);
			return null;
		}
		VlbsProps hashtable44 = class378_1.Method07309(text577, vector3_215, rotation24, byteValue209, array2, arrayOfObject19, true);
		return class378_1.Method07330(hashtable44, class378_1.Method07365(), value);
	}

	public static int Method01174()
	{
		return class378_1.RoundTripTime;
	}

	public static void Method01175()
	{
		if (class378_1 != null)
		{
			class378_1.FetchServerTimestamp();
		}
	}

	public static void Method01176()
	{
		if (Method01151())
		{
			while (class378_1.SendOutgoingCommands())
			{
			}
		}
	}

	public static bool Method01177(Class012 class012_41)
	{
		if (!Method01151())
		{
			return false;
		}
		if (!Method01085().Method00617())
		{
			UnityEngine.Debug.LogError("CloseConnection: Only the masterclient can kick another player.");
			return false;
		}
		if (class012_41 == null)
		{
			UnityEngine.Debug.LogError("CloseConnection: No such player connected!");
			return false;
		}
		Class112 class112_9 = new Class112();
		class112_9.arrayOfNumber7 = new int[1] { class012_41.Method00620() };
		Class112 class112_10 = class112_9;
		return class378_1.Method03577(203, null, true, class112_10);
	}

	public static bool Method01178(Class012 class012_42)
	{
		if (!Method01121() || !Method01151() || Method01096())
		{
			if (photonLogLevel1 == PhotonLogLevel.Informational)
			{
				UnityEngine.Debug.Log("Can not SetMasterClient(). Not in room or in offlineMode.");
			}
			return false;
		}
		if (Method01084().Method06320())
		{
			VlbsProps hashtable = new VlbsProps();
			hashtable.Add((byte)248, class012_42.Method00620());
			VlbsProps hashtable45 = hashtable;
			hashtable = new VlbsProps();
			hashtable.Add((byte)248, class378_1.Method07350());
			VlbsProps hashtable46 = hashtable;
			return class378_1.Method03579(hashtable45, hashtable46);
		}
		if (!Method00622())
		{
			return false;
		}
		return class378_1.Method01178(class012_42.Method00620(), true);
	}

	public static void Method01179(MonoBehaviour346 monoBehaviour346_7)
	{
		if (monoBehaviour346_7 != null)
		{
			class378_1.Method07338(monoBehaviour346_7.gameObject, !Method01121());
		}
		else
		{
			UnityEngine.Debug.LogError("Destroy(targetPhotonView) failed, cause targetPhotonView is null.");
		}
	}

	public static void Method01179(GameObject gameObject176)
	{
		class378_1.Method07338(gameObject176, !Method01121());
	}

	public static void Method01180(Class012 class012_43)
	{
		if (Method01085() == null)
		{
			UnityEngine.Debug.LogError("DestroyPlayerObjects() failed, cause parameter 'targetPlayer' was null.");
		}
		Method01180(class012_43.Method00620());
	}

	public static void Method01180(int number1265)
	{
		if (Method01151())
		{
			if (Method01085().Method00617() || number1265 == Method01085().Method00620())
			{
				class378_1.Method01180(number1265, false);
			}
			else
			{
				UnityEngine.Debug.LogError("DestroyPlayerObjects() failed, cause players can only destroy their own GameObjects. A Master Client can destroy anyone's. This is master: " + Method00622());
			}
		}
	}

	public static void Method01181()
	{
		if (Method00622())
		{
			class378_1.Method01181(false);
		}
		else
		{
			UnityEngine.Debug.LogError("Couldn't call DestroyAll() as only the master client is allowed to call this.");
		}
	}

	public static void Method01182(Class012 class012_44)
	{
		if (Method01151())
		{
			if (!class012_44.flag29 && !Method00622())
			{
				UnityEngine.Debug.LogError("Error; Only the MasterClient can call RemoveRPCs for other players.");
			}
			else
			{
				class378_1.Method07314(class012_44.Method00620());
			}
		}
	}

	public static void Method01182(MonoBehaviour346 monoBehaviour346_8)
	{
		if (Method01151())
		{
			class378_1.Method07346(monoBehaviour346_8);
		}
	}

	public static void Method01183(int number1266)
	{
		if (Method01151())
		{
			class378_1.Method01183(number1266);
		}
	}

	internal static void Method01184(MonoBehaviour346 monoBehaviour346_9, string text578, PhotonTargets photonTargets1, bool flag747, byte[] arrayOfbyteValue38)
	{
		if (!Method01151())
		{
			return;
		}
		if (Method01084() == null)
		{
			UnityEngine.Debug.LogWarning("RPCs can only be sent in rooms. Call of \"" + text578 + "\" gets executed locally only, if at all.");
		}
		else if (class378_1 != null)
		{
			if (Method01084().Method06320())
			{
				class378_1.Method01184(monoBehaviour346_9, text578, photonTargets1, null, flag747, arrayOfbyteValue38);
			}
			else if (class378_1.flag626 && photonTargets1 == PhotonTargets.MasterClient)
			{
				class378_1.Method01184(monoBehaviour346_9, text578, PhotonTargets.Others, Method01086(), flag747, arrayOfbyteValue38);
			}
			else
			{
				class378_1.Method01184(monoBehaviour346_9, text578, photonTargets1, null, flag747, arrayOfbyteValue38);
			}
		}
		else
		{
			UnityEngine.Debug.LogWarning("Could not execute RPC " + text578 + ". Possible scene loading in progress?");
		}
	}

	internal static void Method01184(MonoBehaviour346 monoBehaviour346_10, string text579, Class012 class012_45, bool flag748, byte[] arrayOfbyteValue39)
	{
		if (!Method01151())
		{
			return;
		}
		if (Method01084() == null)
		{
			UnityEngine.Debug.LogWarning("RPCs can only be sent in rooms. Call of \"" + text579 + "\" gets executed locally only, if at all.");
			return;
		}
		if (Method01085() == null)
		{
			UnityEngine.Debug.LogError("RPC can't be sent to target PhotonPlayer being null! Did not send \"" + text579 + "\" call.");
		}
		if (class378_1 != null)
		{
			class378_1.Method01184(monoBehaviour346_10, text579, PhotonTargets.Others, class012_45, flag748, arrayOfbyteValue39);
		}
		else
		{
			UnityEngine.Debug.LogWarning("Could not execute RPC " + text579 + ". Possible scene loading in progress?");
		}
	}

	public static void Method01185(Type type27)
	{
		if (type27 == null)
		{
			type27 = type5;
		}
		set1 = Method01186(type27);
	}

	public static HashSet<GameObject> Method01186(Type type28)
	{
		HashSet<GameObject> hashSet = new HashSet<GameObject>();
		Component[] array = (Component[])UnityEngine.Object.FindObjectsOfType(type28);
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] != null)
			{
				hashSet.Add(array[i].gameObject);
			}
		}
		return hashSet;
	}

	[Obsolete("Use SetInterestGroups(byte group, bool enabled) instead.")]
	public static void Method01187(int number1267, bool flag749)
	{
		if (Method01151())
		{
			Method01188((byte)number1267, flag749);
		}
	}

	public static void Method01188(byte byteValue210, bool flag750)
	{
		if (Method01151())
		{
			if (flag750)
			{
				byte[] arrayOfbyteValue171 = new byte[1] { byteValue210 };
				class378_1.Method01188(null, arrayOfbyteValue171);
			}
			else
			{
				byte[] arrayOfbyteValue172 = new byte[1] { byteValue210 };
				class378_1.Method01188(arrayOfbyteValue172, null);
			}
		}
	}

	[Obsolete("Use SetInterestGroups(byte[] disableGroups, byte[] enableGroups) instead. Mind the parameter order!")]
	public static void Method01187(int[] arrayOfNumber29, int[] arrayOfNumber28)
	{
		if (Method01151())
		{
			byte[] array = null;
			byte[] array2 = null;
			if (arrayOfNumber29 != null)
			{
				array2 = new byte[arrayOfNumber29.Length];
				Array.Copy(arrayOfNumber29, array2, arrayOfNumber29.Length);
			}
			if (arrayOfNumber28 != null)
			{
				array = new byte[arrayOfNumber28.Length];
				Array.Copy(arrayOfNumber28, array, arrayOfNumber28.Length);
			}
			class378_1.Method01188(array, array2);
		}
	}

	public static void Method01188(byte[] arrayOfbyteValue40, byte[] arrayOfbyteValue41)
	{
		if (Method01151())
		{
			class378_1.Method01188(arrayOfbyteValue40, arrayOfbyteValue41);
		}
	}

	[Obsolete("Use SetSendingEnabled(byte group, bool enabled). Interest Groups have a byte-typed ID. Mind the parameter order.")]
	public static void Method01189(int number1268, bool flag751)
	{
		Method01189((byte)number1268, flag751);
	}

	public static void Method01189(byte byteValue211, bool flag752)
	{
		if (Method01151())
		{
			class378_1.Method01189(byteValue211, flag752);
		}
	}

	[Obsolete("Use SetSendingEnabled(byte group, bool enabled). Interest Groups have a byte-typed ID. Mind the parameter order.")]
	public static void Method01189(int[] arrayOfNumber31, int[] arrayOfNumber30)
	{
		byte[] array = null;
		byte[] array2 = null;
		if (arrayOfNumber31 != null)
		{
			array2 = new byte[arrayOfNumber31.Length];
			Array.Copy(arrayOfNumber31, array2, arrayOfNumber31.Length);
		}
		if (arrayOfNumber30 != null)
		{
			array = new byte[arrayOfNumber30.Length];
			Array.Copy(arrayOfNumber30, array, arrayOfNumber30.Length);
		}
		Method01189(array, array2);
	}

	public static void Method01189(byte[] arrayOfbyteValue42, byte[] arrayOfbyteValue43)
	{
		if (Method01151())
		{
			class378_1.Method01189(arrayOfbyteValue42, arrayOfbyteValue43);
		}
	}

	public static void Method01190(short shortValue13)
	{
		if (Method01151())
		{
			class378_1.Method01190(shortValue13);
		}
	}

	public static AsyncOperation Method01191(int number1269)
	{
		class378_1.flag631 = true;
		if (Method01098())
		{
			class378_1.Method07368(number1269, true);
		}
		Method01116(false);
		class378_1.flag627 = true;
		return Class319.Method06078(number1269);
	}

	public static void Method01192(string text580)
	{
		class378_1.flag631 = false;
		if (Method01098())
		{
			class378_1.Method07368(text580, true);
		}
		Method01116(false);
		class378_1.flag627 = true;
		Class280.Method05495(text580);
	}

	public static AsyncOperation Method01191(string text581)
	{
		class378_1.flag631 = true;
		if (Method01098())
		{
			class378_1.Method07368(text581, true);
		}
		Method01116(false);
		class378_1.flag627 = true;
		return Class319.Method06078(text581);
	}

	public static bool Method01193(string text582, object value125)
	{
		return class378_1.Method01193(text582, value125);
	}

	public static bool Method01194(byte byteValue212, object value126, int number1270)
	{
		if (Class033.delegate022_1 != null)
		{
			Class033.delegate022_1(byteValue212, value126, number1270);
			return true;
		}
		return false;
	}

	[CompilerGenerated]
	private static int Method01195()
	{
		return (int)stopwatch1.ElapsedMilliseconds;
	}
}
