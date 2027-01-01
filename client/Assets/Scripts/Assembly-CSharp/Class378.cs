using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnityEngine;
using Vlbs.Protocol;

internal class Class378 : Class175, IVlbsPeerListener
{
	private sealed class Class379
	{
		internal CloudRegionCode cloudRegionCode2;

		internal bool Method07268(Class022 class022_10)
		{
			return class022_10.cloudRegionCode1 == cloudRegionCode2;
		}

		internal bool Method07269(Class022 class022_11)
		{
			return class022_11.cloudRegionCode1 == cloudRegionCode2;
		}

		internal bool Method07270(Class022 class022_12)
		{
			return class022_12.cloudRegionCode1 == cloudRegionCode2;
		}

		internal bool Method07271(Class022 class022_13)
		{
			return class022_13.cloudRegionCode1 == cloudRegionCode2;
		}

		internal bool Method07272(Class022 class022_14)
		{
			return class022_14.cloudRegionCode1 == cloudRegionCode2;
		}

		internal bool Method07273(Class022 class022_15)
		{
			return class022_15.cloudRegionCode1 == cloudRegionCode2;
		}

		internal bool Method07274(Class022 class022_16)
		{
			return class022_16.cloudRegionCode1 == cloudRegionCode2;
		}
	}

	protected internal const string text287 = "s";

	protected internal const string text288 = "curScnLa";

	public const int number928 = 0;

	public const int number929 = 1;

	public const int number930 = 2;

	public const int number931 = 3;

	protected internal string text290;

	private string text291;

	public AuthModeOption authModeOption1;

	public EncryptionMode encryptionMode1;

	public bool flag621;

	public bool flag622;

	protected internal List<Class223> listOfClass223_1 = new List<Class223>();

	public Dictionary<string, Class329> dictionary130 = new Dictionary<string, Class329>();

	public Class329[] arrayOfClass329_3 = new Class329[0];

	private string text292 = string.Empty;

	private bool flag623;

	private Class025 class025_2;

	private JoinType joinType1;

	protected internal Class202 class202_1;

	private bool flag624;

	private string[] arrayOfText24;

	private int number932;

	private bool flag625;

	public Dictionary<int, Class012> dictionary131 = new Dictionary<int, Class012>();

	public Class012[] arrayOfClass012_2 = new Class012[0];

	public Class012[] arrayOfClass012_3 = new Class012[0];

	public bool flag626;

	public HashSet<byte> set2 = new HashSet<byte>();

	public HashSet<byte> set3 = new HashSet<byte>();

	protected internal Dictionary<int, MonoBehaviour346> dictionary132 = new Dictionary<int, MonoBehaviour346>();

	private Class338 class338_3 = new Class338();

	private readonly Class254 class254_1 = new Class254(false);

	private readonly Class254 class254_2 = new Class254(true);

	private readonly Dictionary<int, Class338> dictionary133 = new Dictionary<int, Class338>();

	private readonly Dictionary<int, Class338> dictionary134 = new Dictionary<int, Class338>();

	protected internal short shortValue1;

	protected internal bool flag627;

	public static bool flag628 = true;

	internal Interface018 interface018_1;

	public static Dictionary<string, GameObject> dictionary135 = new Dictionary<string, GameObject>();

	public readonly global::Class103<string> class103_31;

	private static readonly string text293 = PhotonNetworkingMessage.OnPhotonInstantiate.ToString();

	private string text294;

	private string text295;

	private ServerConnection serverConnection1;

	private AsyncOperation asyncOperation1;

	private Class112 class112_3 = new Class112();

	private bool flag629;

	private Class338 class338_4 = new Class338();

	private int number933;

	private int number934;

	private string text296 = string.Empty;

	private int number935;

	private int number936;

	private Dictionary<int, object[]> dictionary136 = new Dictionary<int, object[]>();

	private readonly Dictionary<int, VlbsProps> vlbsPendingActorProps = new Dictionary<int, VlbsProps>();

	private Class338 class338_5 = new Class338();

	private byte[] arrayOfbyteValue25;

	private Class112 class112_4 = new Class112();

	private object[] arrayOfObject9 = new object[10]
	{
		(byte)0,
		(byte)1,
		(byte)2,
		(byte)3,
		(byte)4,
		(byte)5,
		(byte)6,
		(byte)7,
		(byte)8,
		(byte)9
	};

	public static int number937 = 10;

	private Class112 class112_5 = new Class112();

	public bool flag630;

	public bool flag631;

	private Class120 class120_1;

	private bool flag632;

	private string text297;

	private string text298;

	private ServerConnection serverConnection2;

	private ClientState clientState1;

	private Class173 class173_3;

	private Class012 class012_27;

	private int number938;

	private int number939;

	private int number940;

	private List<Class022> listOfClass022_4;

	private CloudRegionCode cloudRegionCode3;

	protected internal string TextProp78
	{
		get
		{
			return Method07299();
		}
	}

	public Class120 Class120Prop2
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

	private string TextProp79
	{
		get
		{
			return Method07371();
		}
	}

	public bool FlagProp199
	{
		get
		{
			return Method07277();
		}
		protected internal set
		{
			Method07279(value);
		}
	}

	public string TextProp80
	{
		get
		{
			return Method07307();
		}
	}

	public string TextProp81
	{
		get
		{
			return Method07308();
		}
		protected internal set
		{
			Method07357(value);
		}
	}

	public string TextProp82
	{
		get
		{
			return Method07333();
		}
		protected internal set
		{
			Method07322(value);
		}
	}

	protected internal ServerConnection ServerConnectionProp2
	{
		get
		{
			return Method01081();
		}
		private set
		{
			Method07347(value);
		}
	}

	public ClientState ClientStateProp2
	{
		get
		{
			return Method07342();
		}
		internal set
		{
			Method07337(value);
		}
	}

	public Class173 Class173Prop2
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

	private bool FlagProp200
	{
		get
		{
			return Method07306();
		}
	}

	public string TextProp83
	{
		get
		{
			return Method07311();
		}
		set
		{
			Method07359(value);
		}
	}

	public Class025 Class025Prop2
	{
		get
		{
			return Method07329();
		}
		private set
		{
			Method07291(value);
		}
	}

	public Class012 Class012Prop4
	{
		get
		{
			return Method07365();
		}
		internal set
		{
			Method07286(value);
		}
	}

	public int NumberProp160
	{
		get
		{
			return Method07300();
		}
		internal set
		{
			Method07367(value);
		}
	}

	public int NumberProp161
	{
		get
		{
			return Method07362();
		}
		internal set
		{
			Method07292(value);
		}
	}

	public int NumberProp162
	{
		get
		{
			return Method07317();
		}
		internal set
		{
			Method07349(value);
		}
	}

	protected internal int NumberProp163
	{
		get
		{
			return Method07276();
		}
	}

	public bool FlagProp201
	{
		get
		{
			return Method07280();
		}
	}

	public List<Class022> ListOfClass022Prop1
	{
		get
		{
			return Method07316();
		}
		protected internal set
		{
			Method07336(value);
		}
	}

	public CloudRegionCode CloudRegionCodeProp3
	{
		get
		{
			return Method01075();
		}
		protected internal set
		{
			Method07294(value);
		}
	}

	public int NumberProp164
	{
		get
		{
			return Method07350();
		}
		private set
		{
			Method07301(value);
		}
	}

	public void Method01189(byte[] arrayOfbyteValue115, byte[] arrayOfbyteValue116)
	{
		if (arrayOfbyteValue115 != null)
		{
			foreach (byte item in arrayOfbyteValue115)
			{
				set3.Add(item);
			}
		}
		if (arrayOfbyteValue116 != null)
		{
			foreach (byte item2 in arrayOfbyteValue116)
			{
				set3.Remove(item2);
			}
		}
	}

	public object[] Method07275(int number3037)
	{
		object[] value = null;
		if (number3037 == 0)
		{
			return null;
		}
		dictionary136.TryGetValue(number3037, out value);
		return value;
	}

	protected internal int Method07276()
	{
		return (!flag625 && number932 != 0) ? (Environment.TickCount - number932) : 0;
	}

	public bool Method07277()
	{
		return flag632;
	}

	public bool Method07278(MonoBehaviour346 monoBehaviour346_12)
	{
		monoBehaviour346_12.flag489 = true;
		return dictionary132.Remove(monoBehaviour346_12.Method06017());
	}

	protected internal void Method07279(bool flag1424)
	{
		flag632 = flag1424;
	}

	public bool Method07280()
	{
		return Method01082() != null && !string.IsNullOrEmpty(Method01082().Method02508());
	}

	public bool Method07281()
	{
		if (Method01082() == null)
		{
			Debug.LogWarning("RuI/Or4MhYw7IJxeOrBK/vtf1Jys3N4=");
			Method01083(new Class120());
		}
		Method01082().Method02504(text291);
		if (!string.IsNullOrEmpty(Method07333()) && class202_1 != null)
		{
			joinType1 = JoinType.CreateRoom;
			class202_1.flag330 = false;
			return Method01842(Method07333(), ServerConnection.MasterServer);
		}
		return false;
	}

	public bool Method01842(string text1796, ServerConnection serverConnection3)
	{
		if (!VlbsClient.Instance.IsReady)
		{
			return false;
		}
		serverConnection1 = serverConnection3;
		VlbsOnClientReady();
		return true;
	}

	private void Method07282(int number3038, Class012 class012_180)
	{
		dictionary131.Remove(number3038);
		if (!class012_180.flag29)
		{
			Method07305();
		}
	}

	[SpecialName]
	public Class025 Method07283()
	{
		if (class025_2 != null && class025_2.Method06322())
		{
			return class025_2;
		}
		return null;
	}

	public void Method01189(byte byteValue288, bool flag1425)
	{
		if (!flag1425)
		{
			set3.Add(byteValue288);
		}
		else
		{
			set3.Remove(byteValue288);
		}
	}

	public void Method01188(byte[] arrayOfbyteValue117, byte[] arrayOfbyteValue118)
	{
		if (arrayOfbyteValue117 != null)
		{
			if (arrayOfbyteValue117.Length == 0)
			{
				set2.Clear();
			}
			else
			{
				foreach (byte b in arrayOfbyteValue117)
				{
					if (b <= 0)
					{
						Debug.LogError("Error: PhotonNetwork.SetInterestGroups was called with an illegal group number: " + b + ". The group number should be at least 1.");
					}
					else if (set2.Contains(b))
					{
						set2.Remove(b);
					}
				}
			}
		}
		if (arrayOfbyteValue118 != null)
		{
			if (arrayOfbyteValue118.Length == 0)
			{
				for (byte b2 = 0; b2 < byte.MaxValue; b2++)
				{
					set2.Add(b2);
				}
				set2.Add(byte.MaxValue);
			}
			else
			{
				foreach (byte b3 in arrayOfbyteValue118)
				{
					if (b3 <= 0)
					{
						Debug.LogError("Error: PhotonNetwork.SetInterestGroups was called with an illegal group number: " + b3 + ". The group number should be at least 1.");
					}
					else
					{
						set2.Add(b3);
					}
				}
			}
		}
		Method03571(arrayOfbyteValue117, arrayOfbyteValue118);
	}

	protected internal static bool Method07284(MonoBehaviour monoBehaviour4, string text1797, out MethodInfo methodInfo19)
	{
		methodInfo19 = null;
		if (monoBehaviour4 == null || string.IsNullOrEmpty(text1797))
		{
			return false;
		}
		List<MethodInfo> methods = VlbsSupport.GetMethods(monoBehaviour4.GetType(), null);
		for (int i = 0; i < methods.Count; i++)
		{
			MethodInfo methodInfo = methods[i];
			if (methodInfo.Name.Equals(text1797))
			{
				methodInfo19 = methodInfo;
				return true;
			}
		}
		return false;
	}

	public void Method07285()
	{
		Class112 class112_11 = new Class112();
		class112_11.eventCaching1 = EventCaching.RemoveFromRoomCache;
		class112_11.receiverGroup1 = ReceiverGroup.MasterClient;
		Class112 class112_12 = class112_11;
		Method03577(0, null, true, class112_12);
	}

	internal void Method07286(Class012 class012_181)
	{
		class012_27 = class012_181;
	}

	public void Method07287(int number3039)
	{
		if (Method07365() == null)
		{
			Debug.LogWarning(string.Format("LocalPlayer is null or not in mActors! LocalPlayer: {0} mActors==null: {1} newID: {2}", Method07365(), dictionary131 == null, number3039));
		}
		if (dictionary131.ContainsKey(Method07365().Method00620()))
		{
			dictionary131.Remove(Method07365().Method00620());
		}
		Method07365().Method00592(number3039);
		dictionary131[Method07365().Method00620()] = Method07365();
		Method07305();
	}

	protected internal void Method07288(int[] arrayOfNumber49)
	{
		foreach (int num in arrayOfNumber49)
		{
			if (Method07365().Method00620() != num && !dictionary131.ContainsKey(num))
			{
				Method07297(num, new Class012(false, num, string.Empty));
			}
		}
	}

	public bool Method07289(Class202 class202_5)
	{
		bool flag = (class202_5.flag328 = Method01081() == ServerConnection.GameServer);
		class202_5.hashtable4 = Method07354();
		if (!flag)
		{
			class202_1 = class202_5;
		}
		joinType1 = JoinType.CreateRoom;
		return base.Method03581(class202_5);
	}

	protected internal void Method07290(ServerConnection serverConnection4)
	{
	}

	private void Method07291(Class025 class025_10)
	{
		class025_2 = class025_10;
	}

	public override void Disconnect()
	{
		bool wasActive = Method07342() != ClientState.PeerCreated && Method07342() != ClientState.Disconnected;
		flag621 = false;
		flag624 = false;
		flag625 = false;
		PeerState = VlbsPeerStateValue.Disconnected;
		Method07344();
		Method07337(ClientState.PeerCreated);
		if (wasActive)
		{
			Method07326(PhotonNetworkingMessage.OnDisconnectedFromPhoton);
		}
	}

	internal void Method07292(int number3040)
	{
		number939 = number3040;
	}

	public override bool Connect(string text1799, string text1798)
	{
		Debug.LogError("Avoid using this directly. Thanks.");
		return false;
	}

	protected internal Class012 Method07293(int number3041)
	{
		if (dictionary131 == null)
		{
			return null;
		}
		Class012 value = null;
		dictionary131.TryGetValue(number3041, out value);
		return value;
	}

	protected internal void Method07294(CloudRegionCode cloudRegionCode13)
	{
		cloudRegionCode3 = cloudRegionCode13;
	}

	public bool Method07295()
	{
		if (Method01081() != ServerConnection.NameServer)
		{
			return false;
		}
		bool flag = Method03572(text290);
		if (flag)
		{
			Method07336(null);
		}
		return flag;
	}

	private bool Method07296(ParameterInfo[] arrayOfParameterInfo1, Type[] arrayOfType7)
	{
		if (arrayOfParameterInfo1.Length < arrayOfType7.Length)
		{
			return false;
		}
		for (int i = 0; i < arrayOfType7.Length; i++)
		{
			Type parameterType = arrayOfParameterInfo1[i].ParameterType;
			if (arrayOfType7[i] != null && !parameterType.IsAssignableFrom(arrayOfType7[i]) && (!parameterType.IsEnum || !Enum.GetUnderlyingType(parameterType).IsAssignableFrom(arrayOfType7[i])))
			{
				return false;
			}
		}
		return true;
	}

	private bool Method07080(object value380, object value379)
	{
		if (value380 == null || value379 == null)
		{
			return value380 == null && value379 == null;
		}
		if (!value380.Equals(value379))
		{
			if (value380 is Vector3)
			{
				Vector3 vector3_592 = (Vector3)value380;
				Vector3 vector3_593 = (Vector3)value379;
				if (vector3_592.Method07080(vector3_593, Class033.number83))
				{
					return true;
				}
			}
			else if (value380 is Vector2)
			{
				Vector2 jIJIIJJJIIIJJIIIIIJIIJJJJIJJIJJJJJJIIJIIJIIJJJJ2 = (Vector2)value380;
				Vector2 jIIIJJJIJIIJIIIIIIIJIIIIJIJJJJJJJIIJJJJJIJIJIJJ2 = (Vector2)value379;
				if (jIJIIJJJIIIJJIIIIIJIIJJJJIJJIJJJJJJIIJIIJIIJJJJ2.Method07080(jIIIJJJIJIIJIIIIIIIJIIIIJIJJJJJJJIIJJJJJIJIJIJJ2, Class033.number83))
				{
					return true;
				}
			}
			else if (value380 is Quaternion)
			{
				Quaternion jIJIIJJJIIIJJIIIIIJIIJJJJIJJIJJJJJJIIJIIJIIJJJJ3 = (Quaternion)value380;
				Quaternion jIIIJJJIJIIJIIIIIIIJIIIIJIJJJJJJJIIJJJJJIJIJIJJ3 = (Quaternion)value379;
				if (jIJIIJJJIIIJJIIIIIJIIJJJJIJJIJJJJJJIIJIIJIIJJJJ3.Method07080(jIIIJJJIJIIJIIIIIIIJIIIIJIJJJJJJJIIJJJJJIJIJIJJ3, Class033.number84))
				{
					return true;
				}
			}
			else if (value380 is float)
			{
				float jIJIIJJJIIIJJIIIIIJIIJJJJIJJIJJJJJJIIJIIJIIJJJJ4 = (float)value380;
				float jIIIJJJIJIIJIIIIIIIJIIIIJIJJJJJJJIIJJJJJIJIJIJJ4 = (float)value379;
				if (jIJIIJJJIIIJJIIIIIJIIJJJJIJJIJJJJJJIIJIIJIIJJJJ4.Method07080(jIIIJJJIJIIJIIIIIIIJIIIIJIJJJJJJJIIJJJJJIJIJIJJ4, Class033.number85))
				{
					return true;
				}
			}
			return false;
		}
		return true;
	}

	public void Method00248(object value381)
	{
	}

	public Class120 Method01082()
	{
		return class120_1;
	}

	public void OnStatusChanged(VlbsStatusCode statusCode1)
	{
		switch (statusCode1)
		{
		case VlbsStatusCode.Connect:
			VlbsOnClientReady();
			break;
		case VlbsStatusCode.Disconnect:
		case VlbsStatusCode.DisconnectByServer:
		case VlbsStatusCode.DisconnectByServerLogic:
		case VlbsStatusCode.DisconnectByServerUserLimit:
			flag621 = false;
			flag624 = false;
			flag625 = false;
			PeerState = VlbsPeerStateValue.Disconnected;
			if (Method07329() != null)
			{
				Method07344();
			}
			Method07337(ClientState.PeerCreated);
			Method07326(PhotonNetworkingMessage.OnDisconnectedFromPhoton);
			break;
		case VlbsStatusCode.Exception:
		case VlbsStatusCode.ExceptionOnConnect:
		case VlbsStatusCode.SecurityExceptionOnConnect:
		case VlbsStatusCode.TimeoutDisconnect:
		case VlbsStatusCode.ExceptionOnReceive:
		{
			bool connecting = flag621;
			flag621 = false;
			PeerState = VlbsPeerStateValue.Disconnected;
			if (Method07329() != null)
			{
				Method07344();
			}
			Method07337(ClientState.PeerCreated);
			DisconnectCause cause = (DisconnectCause)statusCode1;
			if (connecting)
			{
				Method07326(PhotonNetworkingMessage.OnFailedToConnectToPhoton, cause);
			}
			else
			{
				Method07326(PhotonNetworkingMessage.OnConnectionFail, cause);
			}
			break;
		}
		}
	}

	private void Method07297(int number3042, Class012 class012_182)
	{
		if (!dictionary131.ContainsKey(number3042))
		{
			dictionary131[number3042] = class012_182;
			Method07305();
			VlbsFlushPendingActorProps(number3042, class012_182);
		}
		else
		{
			Debug.LogError("Adding player twice: " + number3042);
		}
	}

	public MonoBehaviour346 Method07079(int number3043)
	{
		Class078.Method01810("NetworkingPeer.GetPhotonView");
		MonoBehaviour346 value = null;
		dictionary132.TryGetValue(number3043, out value);
		if (value == null)
		{
			MonoBehaviour346[] array = UnityEngine.Object.FindObjectsOfType(typeof(MonoBehaviour346)) as MonoBehaviour346[];
			foreach (MonoBehaviour346 monoBehaviour346_18 in array)
			{
				if (monoBehaviour346_18.Method06017() == number3043)
				{
					if (monoBehaviour346_18.flag488)
					{
						Debug.LogWarning("Had to lookup view that wasn't in photonViewList: " + monoBehaviour346_18);
					}
					Class078.Method01811();
					return monoBehaviour346_18;
				}
			}
		}
		Class078.Method01811();
		return value;
	}

	protected internal void Method07298()
	{
		Method07326(PhotonNetworkingMessage.OnMasterClientSwitched, Class033.Method01086());
	}

	protected internal bool Method01178(int number3044, bool flag1426)
	{
		if (Method07350() == number3044 || !dictionary131.ContainsKey(number3044))
		{
			return false;
		}
		flag626 = true;
		if (Method07329() != null)
		{
			Method07329().Method00786(number3044);
		}
		Class012 switched = Method07293(number3044);
		if (switched != null)
		{
			Method07326(PhotonNetworkingMessage.OnMasterClientSwitched, switched);
		}
		return true;
	}

	protected internal string Method07299()
	{
		return string.Format("{0}_{1}", Class033.Method01072(), "1.92");
	}

	public int Method07300()
	{
		return number938;
	}

	public void Method01083(Class120 class120_6)
	{
		class120_1 = class120_6;
	}

	private void Method07301(int number3045)
	{
		if (Method07329() != null)
		{
			Method07329().Method00786(number3045);
		}
	}

	public void Method01110(Class173 class173_14)
	{
		class173_3 = class173_14;
	}

	private void Method07302(int number3046)
	{
		bool flag = Method07350() == number3046;
		bool flag2 = number3046 > 0;
		if (flag2 && !flag)
		{
			return;
		}
		int num;
		if (dictionary131.Count <= 1)
		{
			num = Method07365().Method00620();
		}
		else
		{
			num = int.MaxValue;
			foreach (int key in dictionary131.Keys)
			{
				if (key < num && key != number3046)
				{
					num = key;
				}
			}
		}
		Method07301(num);
		if (flag2)
		{
			Method07326(PhotonNetworkingMessage.OnMasterClientSwitched, Method07293(num));
		}
	}

	private void Method07303(int number3047)
	{
		Class112 class112_13 = new Class112();
		class112_13.eventCaching1 = EventCaching.RemoveFromRoomCacheForActorsLeft;
		int[] array = new int[0];
		array[0] = number3047;
		class112_13.arrayOfNumber7 = array;
		Class112 class112_14 = class112_13;
		Method03577(128, null, false, class112_14);
	}

	[SpecialName]
	private void Method07304(ServerConnection serverConnection5)
	{
		serverConnection2 = serverConnection5;
	}

	private void Method07305()
	{
		arrayOfClass012_3 = new Class012[dictionary131.Count];
		dictionary131.Values.CopyTo(arrayOfClass012_3, 0);
		List<Class012> list = new List<Class012>();
		for (int i = 0; i < arrayOfClass012_3.Length; i++)
		{
			Class012 class012_214 = arrayOfClass012_3[i];
			if (!class012_214.flag29)
			{
				list.Add(class012_214);
			}
		}
		arrayOfClass012_2 = list.ToArray();
	}

	private bool Method07306()
	{
		return Class033.Method01104() && Method01081() == ServerConnection.MasterServer;
	}

	public string Method07307()
	{
		return Method07324();
	}

	public override bool Method03576(OpJoinRandomRoomParams opJoinRandomRoomParams2)
	{
		class202_1 = new Class202();
		class202_1.class173_2 = opJoinRandomRoomParams2.TypedLobby;
		class202_1.arrayOfText13 = opJoinRandomRoomParams2.ExpectedUsers;
		joinType1 = JoinType.JoinRandomRoom;
		return base.Method03576(opJoinRandomRoomParams2);
	}

	public string Method07308()
	{
		return text297;
	}

	internal void Method01184(MonoBehaviour346 monoBehaviour346_13, string text1800, PhotonTargets photonTargets14, Class012 class012_183, bool flag1427, byte[] arrayOfbyteValue119)
	{
		Class078.Method01810("NetworkingPeer.RPC");
		if (set3.Contains(monoBehaviour346_13.byteValue165))
		{
			return;
		}
		if (monoBehaviour346_13.Method06017() < 1)
		{
			Debug.LogError("Illegal view ID:" + monoBehaviour346_13.Method06017() + " method: " + text1800 + " GO:" + monoBehaviour346_13.gameObject.name);
		}
		if (Class033.photonLogLevel1 >= PhotonLogLevel.Full)
		{
			Debug.Log(string.Concat("Sending RPC \"", text1800, "\" to target: ", photonTargets14, " or player:", class012_183, "."));
		}
		class338_5.Method00040();
		class338_5.Method00212(0, monoBehaviour346_13.Method06017());
		if (monoBehaviour346_13.Method06023() > 0)
		{
			class338_5.Method00212(1, (short)monoBehaviour346_13.Method06023());
		}
		class338_5.Method00212(2, Class033.Method01120());
		bool flag = false;
		for (int i = 0; i < class103_31.number207; i++)
		{
			if (class103_31.Method02237(i) == text1800)
			{
				class338_5.Method00212(5, (byte)i);
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			class338_5.Method00212(3, text1800);
		}
		if (arrayOfbyteValue119 != null && arrayOfbyteValue119.Length > 0)
		{
			class338_5.Method00212(4, arrayOfbyteValue119);
		}
		if (class012_183 != null)
		{
			if (Method07365().Method00620() == class012_183.Method00620())
			{
				Method03787(class338_5.Method00034(), class012_183.Method00620());
				return;
			}
			class112_4.Method01714();
			class112_4.arrayOfNumber7 = new int[1] { class012_183.Method00620() };
			class112_4.flag151 = flag1427;
			Method03577(200, class338_5.Method00034(), true, class112_4);
			return;
		}
		Class078.Method01810("6");
		switch (photonTargets14)
		{
		case PhotonTargets.All:
			class112_4.Method01714();
			class112_4.byteValue78 = monoBehaviour346_13.byteValue165;
			class112_4.flag151 = flag1427;
			arrayOfbyteValue25 = class338_5.Method00034();
			Method03577(200, arrayOfbyteValue25, true, class112_4);
			Method03787(arrayOfbyteValue25, Method07365().Method00620());
			break;
		case PhotonTargets.Others:
			class112_4.Method01714();
			class112_4.byteValue78 = monoBehaviour346_13.byteValue165;
			class112_4.flag151 = flag1427;
			Method03577(200, class338_5.Method00034(), true, class112_4);
			break;
		case PhotonTargets.AllBuffered:
			class112_4.Method01714();
			class112_4.eventCaching1 = EventCaching.AddToRoomCache;
			class112_4.flag151 = flag1427;
			arrayOfbyteValue25 = class338_5.Method00034();
			Method03577(200, arrayOfbyteValue25, true, class112_4);
			Method03787(arrayOfbyteValue25, Method07365().Method00620());
			break;
		case PhotonTargets.OthersBuffered:
			class112_4.Method01714();
			class112_4.eventCaching1 = EventCaching.AddToRoomCache;
			class112_4.flag151 = flag1427;
			Method03577(200, class338_5.Method00034(), true, class112_4);
			break;
		case PhotonTargets.MasterClient:
			if (Method07350() == Method07365().Method00620())
			{
				Method03787(class338_5.Method00034(), Method07365().Method00620());
				break;
			}
			class112_4.Method01714();
			class112_4.receiverGroup1 = ReceiverGroup.MasterClient;
			class112_4.flag151 = flag1427;
			Method03577(200, class338_5.Method00034(), true, class112_4);
			break;
		case PhotonTargets.AllViaServer:
			class112_4.Method01714();
			class112_4.byteValue78 = monoBehaviour346_13.byteValue165;
			class112_4.receiverGroup1 = ReceiverGroup.All;
			class112_4.flag151 = flag1427;
			Method03577(200, class338_5.Method00034(), true, class112_4);
			if (Class033.Method01096())
			{
				Method03787(class338_5.Method00034(), Method07365().Method00620());
			}
			break;
		case PhotonTargets.AllBufferedViaServer:
			class112_4.Method01714();
			class112_4.byteValue78 = monoBehaviour346_13.byteValue165;
			class112_4.receiverGroup1 = ReceiverGroup.All;
			class112_4.eventCaching1 = EventCaching.AddToRoomCache;
			class112_4.flag151 = flag1427;
			Method03577(200, class338_5.Method00034(), true, class112_4);
			if (Class033.Method01096())
			{
				Method03787(class338_5.Method00034(), Method07365().Method00620());
			}
			break;
		default:
			Debug.LogError("Unsupported target enum: " + photonTargets14);
			break;
		}
		Class078.Method01811();
		Class078.Method01811();
	}

	internal VlbsProps Method07309(string text1801, Vector3 vector3_462, Quaternion rotation63, byte byteValue289, int[] arrayOfNumber50, object[] arrayOfObject50, bool flag1428)
	{
		int num = arrayOfNumber50[0];
		VlbsProps hashtable = new VlbsProps();
		hashtable[arrayOfObject9[0]] = text1801;
		if (vector3_462 != Vector3.zero)
		{
			hashtable[arrayOfObject9[1]] = vector3_462;
		}
		if (rotation63 != Quaternion.identity)
		{
			hashtable[arrayOfObject9[2]] = rotation63;
		}
		if (byteValue289 != 0)
		{
			hashtable[arrayOfObject9[3]] = byteValue289;
		}
		if (arrayOfNumber50.Length > 1)
		{
			hashtable[arrayOfObject9[4]] = arrayOfNumber50;
		}
		if (arrayOfObject50 != null)
		{
			hashtable[arrayOfObject9[5]] = arrayOfObject50;
		}
		if (shortValue1 > 0)
		{
			hashtable[arrayOfObject9[8]] = shortValue1;
		}
		hashtable[arrayOfObject9[6]] = Class033.Method01120();
		hashtable[arrayOfObject9[7]] = num;
		Class112 class112_15 = new Class112();
		class112_15.eventCaching1 = ((!flag1428) ? EventCaching.AddToRoomCache : EventCaching.AddToRoomCacheGlobal);
		Method03577(202, hashtable, true, class112_15);
		return hashtable;
	}

	public void DebugReturn(VlbsDebugLevel debugLevel1, string text1802)
	{
		switch (debugLevel1)
		{
		case VlbsDebugLevel.ERROR:
			Debug.LogError(text1802);
			return;
		case VlbsDebugLevel.WARNING:
			Debug.LogWarning(text1802);
			return;
		case VlbsDebugLevel.INFO:
			if (Class033.photonLogLevel1 >= PhotonLogLevel.Informational)
			{
				Debug.Log(text1802);
				return;
			}
			break;
		}
		if (debugLevel1 == VlbsDebugLevel.ALL && Class033.photonLogLevel1 == PhotonLogLevel.Full)
		{
			Debug.Log(text1802);
		}
	}

	private void Method07310()
	{
		if (Method07342() == ClientState.Joining)
		{
			flag623 = true;
		}
		else if (Method07365() != null)
		{
			Method07365().Method00609(Method07311());
			VlbsProps hashtable = new VlbsProps();
			hashtable[byte.MaxValue] = Method07311();
			if (Method07365().Method00620() > 0)
			{
				Method03565(Method07365().Method00620(), hashtable);
				flag623 = false;
			}
		}
	}

	public string Method07311()
	{
		return text292;
	}

	public bool Method07312()
	{
		if (Method01082() == null)
		{
			Debug.LogWarning("ReconnectToMaster() with AuthValues == null is not correct!");
			Method01083(new Class120());
		}
		Method01082().Method02504(text291);
		return Method01842(Method07308(), ServerConnection.MasterServer);
	}

	private void Method07313(int number3049, int number3048, bool flag1429)
	{
		VlbsProps hashtable = new VlbsProps();
		hashtable[arrayOfObject9[7]] = number3049;
		Class112 class112_16 = new Class112();
		class112_16.eventCaching1 = EventCaching.RemoveFromRoomCache;
		class112_16.arrayOfNumber7 = new int[1] { number3048 };
		Class112 class112_17 = class112_16;
		Method03577(202, hashtable, true, class112_17);
		VlbsProps hashtable2 = new VlbsProps();
		hashtable2[arrayOfObject9[0]] = number3049;
		class112_17 = null;
		if (!flag1429)
		{
			class112_17 = new Class112();
			class112_17.eventCaching1 = EventCaching.AddToRoomCacheGlobal;
			Debug.Log("Destroying GO as global. ID: " + number3049);
		}
		Method03577(204, hashtable2, true, class112_17);
	}

	public void Method07314(MonoBehaviour346 monoBehaviour346_14)
	{
		VlbsProps hashtable = new VlbsProps();
		hashtable[arrayOfObject9[0]] = monoBehaviour346_14.Method06017();
		Class112 class112_18 = new Class112();
		class112_18.eventCaching1 = EventCaching.RemoveFromRoomCache;
		Class112 class112_19 = class112_18;
		Method03577(200, hashtable, true, class112_19);
	}

	public bool Method07315()
	{
		if (MonoBehaviour205.flag326)
		{
			Debug.LogWarning("Ignoring Connect() because app gets closed. If this is an error, check PhotonHandler.AppQuits.");
			return false;
		}
		Method07279(true);
		Method07294(CloudRegionCode.none);
		if (Method07342() == ClientState.ConnectedToNameServer)
		{
			return true;
		}
		Method07290(ServerConnection.NameServer);
		serverConnection1 = ServerConnection.NameServer;
		text294 = Method07307();
		text295 = "ns";
		if (!base.Connect(Method07307(), "ns", Method07371()))
		{
			return false;
		}
		Method07337(ClientState.ConnectingToNameServer);
		return true;
	}

	public CloudRegionCode Method01075()
	{
		return cloudRegionCode3;
	}

	public void OnEvent(VlbsEventData eventData1)
	{
		Class078.Method01810("NetworkingPeer.OnEvent");
		Class078.Method01810("1");
		if (Class033.photonLogLevel1 >= PhotonLogLevel.Informational)
		{
			Debug.Log(string.Format("OnEvent: {0}", eventData1.ToString()));
		}
		int num = -1;
		Class012 class012_215 = null;
		if (eventData1.ContainsKey((byte)254))
		{
			num = (int)eventData1[254];
			class012_215 = Method07293(num);
		}
		Class078.Method01811();
		switch (eventData1.Code)
		{
		case 209:
		{
			int[] array2 = (int[])eventData1[(byte)245];
			int num5 = array2[0];
			int num6 = array2[1];
			MonoBehaviour346 jJIJIJIIIIIIJJJIIIIJIJIJIJJIIIIIIJIIIIJJJJIJJIJ2 = MonoBehaviour346.Method00589(num5);
			if (jJIJIJIIIIIIJJJIIIIJIJIJIJJIIIIIIJIIIIJJJJIJJIJ2 == null)
			{
				Debug.LogWarning("Can't find PhotonView of incoming OwnershipRequest. ViewId not found: " + num5);
				break;
			}
			if (Class033.photonLogLevel1 == PhotonLogLevel.Informational)
			{
				Debug.Log(string.Concat("Ev OwnershipRequest ", jJIJIJIIIIIIJJJIIIIJIJIJIJJIIIIIIJIIIIJJJJIJJIJ2.ownershipOption1, ". ActorNr: ", num, " takes from: ", num6, ". local RequestedView.ownerId: ", jJIJIJIIIIIIJJJIIIIJIJIJIJJIIIIIIJIIIIJJJJIJJIJ2.number729, " isOwnerActive: ", jJIJIJIIIIIIJJJIIIIJIJIJIJJIIIIIIJIIIIJJJJIJJIJ2.Method06010(), ". MasterClient: ", Method07350(), ". This client's player: ", Class033.Method01085().Method00612()));
			}
			switch (jJIJIJIIIIIIJJJIIIIJIJIJIJJIIIIIIJIIIIJJJJIJJIJ2.ownershipOption1)
			{
			case OwnershipOption.Fixed:
				Debug.LogWarning("Ownership mode == fixed. Ignoring request.");
				break;
			case OwnershipOption.Takeover:
				if (num6 == jJIJIJIIIIIIJJJIIIIJIJIJIJJIIIIIIJIIIIJJJJIJJIJ2.number729 || (num6 == 0 && jJIJIJIIIIIIJJJIIIIJIJIJIJJIIIIIIJIIIIJJJJIJJIJ2.number729 == Method07350()) || jJIJIJIIIIIIJJJIIIIJIJIJIJJIIIIIIJIIIIJJJJIJJIJ2.number729 == 0)
				{
					jJIJIJIIIIIIJJJIIIIJIJIJIJJIIIIIIJIIIIJJJJIJJIJ2.flag487 = true;
					int jJJJIJIJIIIIJIIJJJIJJIIJIIJIIJJIJJJJJIIJIIIIJIJ2 = jJIJIJIIIIIIJJJIIIIJIJIJIJJIIIIIIJIIIIJJJJIJJIJ2.number729;
					Class012 iIIIIJJJJIJIJJJIJJIJIJIIIJJJIJJIJIJJJJIJJIIJJII2 = Method07293(jJJJIJIJIIIIJIIJJJIJJIIJIIJIIJJIJJJJJIIJIIIIJIJ2);
					jJIJIJIIIIIIJJJIIIIJIJIJIJJIIIIIIJIIIIJJJJIJJIJ2.number729 = num;
					if (Class033.photonLogLevel1 >= PhotonLogLevel.Informational)
					{
						Debug.LogWarning(string.Concat(jJIJIJIIIIIIJJJIIIIJIJIJIJJIIIIIIJIIIIJJJJIJJIJ2, " ownership transfered to: ", num));
					}
					Method07326(PhotonNetworkingMessage.OnOwnershipTransfered, jJIJIJIIIIIIJJJIIIIJIJIJIJJIIIIIIJIIIIJJJJIJJIJ2, class012_215, iIIIIJJJJIJIJJJIJJIJIJIIIJJJIJJIJIJJJJIJJIIJJII2);
				}
				break;
			case OwnershipOption.Request:
				if ((num6 == Class033.Method01085().Method00620() || Class033.Method01085().Method00617()) && (jJIJIJIIIIIIJJJIIIIJIJIJIJJIIIIIIJIIIIJJJJIJJIJ2.number729 == Class033.Method01085().Method00620() || (Class033.Method01085().Method00617() && !jJIJIJIIIIIIJJJIIIIJIJIJIJJIIIIIIJIIIIJJJJIJJIJ2.Method06010())))
				{
					Method07326(PhotonNetworkingMessage.OnOwnershipRequest, jJIJIJIIIIIIJJJIIIIJIJIJIJJIIIIIIJIIIIJJJJIJJIJ2, class012_215);
				}
				break;
			}
			break;
		}
		case 210:
		{
			int[] array = (int[])eventData1[(byte)245];
			if (Class033.photonLogLevel1 >= PhotonLogLevel.Informational)
			{
				Debug.Log("Ev OwnershipTransfer. ViewID " + array[0] + " to: " + array[1] + " Time: " + Environment.TickCount % 1000);
			}
			int number3606 = array[0];
			int num4 = array[1];
			MonoBehaviour346 monoBehaviour346_19 = MonoBehaviour346.Method00589(number3606);
			if (monoBehaviour346_19 != null)
			{
				int number3607 = monoBehaviour346_19.number729;
				monoBehaviour346_19.flag487 = true;
				monoBehaviour346_19.number729 = num4;
				Method07326(PhotonNetworkingMessage.OnOwnershipTransfered, monoBehaviour346_19, Class012.Method00589(num4), Class012.Method00589(number3607));
			}
			break;
		}
		case 230:
		{
			dictionary130 = new Dictionary<string, Class329>();
			VlbsProps hashtable3 = (VlbsProps)eventData1[222];
			foreach (object key in hashtable3.Keys)
			{
				string text2 = (string)key;
				dictionary130[text2] = new Class329(text2, (VlbsProps)hashtable3[key]);
			}
			arrayOfClass329_3 = new Class329[dictionary130.Count];
			dictionary130.Values.CopyTo(arrayOfClass329_3, 0);
			Method07326(PhotonNetworkingMessage.OnReceivedRoomListUpdate);
			break;
		}
		case 229:
		{
			VlbsProps hashtable2 = (VlbsProps)eventData1[222];
			foreach (object key2 in hashtable2.Keys)
			{
				string text = (string)key2;
				Class329 class329_45 = new Class329(text, (VlbsProps)hashtable2[key2]);
				if (class329_45.Method06318())
				{
					dictionary130.Remove(text);
				}
				else
				{
					dictionary130[text] = class329_45;
				}
			}
			arrayOfClass329_3 = new Class329[dictionary130.Count];
			dictionary130.Values.CopyTo(arrayOfClass329_3, 0);
			Method07326(PhotonNetworkingMessage.OnReceivedRoomListUpdate);
			break;
		}
		case 226:
			Method07292((int)eventData1[229]);
			Method07367((int)eventData1[227]);
			Method07349((int)eventData1[228]);
			break;
		case byte.MaxValue:
		{
			bool flag = false;
			VlbsProps hashtable49 = (VlbsProps)eventData1[249];
			if (class012_215 == null)
			{
				bool flag1582 = Method07365().Method00620() == num;
				Method07297(num, new Class012(flag1582, num, hashtable49));
				Method07343();
			}
			else
			{
				flag = class012_215.Method00614();
				class012_215.Method00600(hashtable49);
				class012_215.Method00588(false);
			}
			if (num == Method07365().Method00620())
			{
				int[] arrayOfNumber59 = (int[])eventData1[252];
				Method07288(arrayOfNumber59);
				if (joinType1 == JoinType.JoinOrCreateRoom && Method07365().Method00620() == 1)
				{
					Method07326(PhotonNetworkingMessage.OnCreatedRoom);
				}
				Method07326(PhotonNetworkingMessage.OnJoinedRoom);
			}
			else
			{
				Method07326(PhotonNetworkingMessage.OnPhotonPlayerConnected, dictionary131[num]);
				if (flag)
				{
					Method07326(PhotonNetworkingMessage.OnPhotonPlayerActivityChanged, dictionary131[num]);
				}
			}
			break;
		}
		case 254:
			if (asyncOperation1 != null)
			{
				asyncOperation1 = null;
			}
			Method07356(num, eventData1);
			break;
		case 253:
		{
			int num7 = (int)eventData1[253];
			VlbsProps hashtable50 = null;
			VlbsProps hashtable51 = null;
			if (num7 == 0)
			{
				hashtable50 = (VlbsProps)eventData1[251];
			}
			else
			{
				hashtable51 = (VlbsProps)eventData1[251];
			}
			Method07319(hashtable50, hashtable51, num7);
			break;
		}
		case 200:
			Class078.Method01810("2");
			Method03787(eventData1[245] as byte[], num);
			Class078.Method01811();
			break;
		case 201:
		case 206:
		{
			Class078.Method01810("NetworkingPeer.OnEvent.PunEvent.SendSerializeReliable");
			class338_3.Method00040();
			class338_3.Method01685((byte[])eventData1[245]);
			int number3608 = class338_3.Method01285(0);
			short shortValue38 = -1;
			byte b = 10;
			int num2 = 1;
			if (class338_3.Method02251(1))
			{
				shortValue38 = class338_3.Method06559(1);
				num2 = 2;
			}
			byte b2 = b;
			while (b2 - b < class338_3.Method02924() - num2)
			{
				Method07341(class338_3.Method00139(b2), class012_215, number3608, shortValue38);
				b2++;
			}
			Class078.Method01811();
			break;
		}
		case 202:
			Method07330((VlbsProps)eventData1[245], class012_215, null);
			break;
		case 203:
			if (class012_215 == null || !class012_215.Method00617())
			{
				Debug.LogError(string.Concat("Error: Someone else(", class012_215, ") then the masterserver requests a disconnect!"));
				break;
			}
			if (asyncOperation1 != null)
			{
				asyncOperation1 = null;
			}
			Class033.Method01162(false);
			break;
		case 207:
		{
			VlbsProps hashtable = (VlbsProps)eventData1[245];
			int num3 = (int)hashtable[arrayOfObject9[0]];
			if (num3 >= 0)
			{
				Method01180(num3, true);
				break;
			}
			if ((int)DebugOut >= 3)
			{
				Debug.Log("Ev DestroyAll! By PlayerId: " + num);
			}
			Method01181(true);
			break;
		}
		case 204:
		{
			VlbsProps hashtable = (VlbsProps)eventData1[245];
			int num8 = (int)hashtable[arrayOfObject9[0]];
			MonoBehaviour346 value = null;
			if (dictionary132.TryGetValue(num8, out value))
			{
				Method07338(value.gameObject, true);
			}
			else if ((int)DebugOut >= 1)
			{
				Debug.LogError("Ev Destroy Failed. Could not find PhotonView with instantiationId " + num8 + ". Sent by actorNr: " + num);
			}
			break;
		}
		case 208:
		{
			VlbsProps hashtable = (VlbsProps)eventData1[245];
			int number3609 = (int)hashtable[arrayOfObject9[1]];
			Method01178(number3609, false);
			break;
		}
		case 224:
		{
			string[] array3 = eventData1[213] as string[];
			byte[] array4 = eventData1[212] as byte[];
			int[] array5 = eventData1[229] as int[];
			int[] array6 = eventData1[228] as int[];
			listOfClass223_1.Clear();
			for (int i = 0; i < array3.Length; i++)
			{
				Class223 class223_1 = new Class223();
				class223_1.text138 = array3[i];
				class223_1.lobbyType1 = (LobbyType)array4[i];
				class223_1.number455 = array5[i];
				class223_1.number456 = array6[i];
				listOfClass223_1.Add(class223_1);
			}
			Method07326(PhotonNetworkingMessage.OnLobbyStatisticsUpdate);
			break;
		}
		case 251:
			if (!Class033.Method01194(eventData1.Code, eventData1[218], num))
			{
				Debug.LogWarning("Warning: Unhandled Event ErrorInfo (251). Set PhotonNetwork.OnEventCall to the method PUN should call for this event.");
			}
			break;
		case 223:
			if (Method01082() == null)
			{
				Method01083(new Class120());
			}
			Method01082().Method02504(eventData1[221] as string);
			text291 = Method01082().Method02508();
			break;
		case 212:
			if ((bool)eventData1[(byte)245])
			{
				Class033.Method01191(Class174.Method03545());
			}
			else
			{
				Class033.Method01192(Class174.Method03545());
			}
			break;
		default:
			if (eventData1.Code < 200)
			{
				if (eventData1.Code == Class183.byteValue102)
				{
					Class183.Method03785(eventData1.Code, (byte[])eventData1[245], num);
				}
				else if (!Class033.Method01194(eventData1.Code, eventData1[245], num))
				{
					Debug.LogWarning(string.Concat("Warning: Unhandled event ", eventData1, ". Set PhotonNetwork.OnEventCall."));
				}
			}
			break;
		}
		Class078.Method01811();
	}

	public List<Class022> Method07316()
	{
		return listOfClass022_4;
	}

	public void Method01183(int number3050)
	{
		foreach (MonoBehaviour346 value in dictionary132.Values)
		{
			if (value.byteValue165 == number3050)
			{
				Method07346(value);
			}
		}
	}

	private bool Method01142()
	{
		flag629 = true;
		Class033.Method01139(Class033.serverSettings1.Protocol);
		Method07290(serverConnection1);
		bool flag = base.Connect(text294, text295, Method07371());
		if (flag)
		{
			switch (serverConnection1)
			{
			case ServerConnection.NameServer:
				Method07337(ClientState.ConnectingToNameServer);
				break;
			case ServerConnection.MasterServer:
				Method07337(ClientState.ConnectingToMasterserver);
				break;
			case ServerConnection.GameServer:
				Method07337(ClientState.ConnectingToGameserver);
				break;
			}
		}
		return flag;
	}

	public int Method07317()
	{
		return number940;
	}

	private object[] Method07318(object[] arrayOfObject51, object[] arrayOfObject52)
	{
		if (!(bool)arrayOfObject52[1])
		{
			return arrayOfObject52;
		}
		if (arrayOfObject51 == null)
		{
			return null;
		}
		int[] array = arrayOfObject52[2] as int[];
		for (int i = 3; i < arrayOfObject52.Length; i++)
		{
			if ((array == null || !array.Method00186(i)) && arrayOfObject52[i] == null)
			{
				object obj = arrayOfObject51[i];
				arrayOfObject52[i] = obj;
			}
		}
		return arrayOfObject52;
	}

	private void Method07319(VlbsProps hashtable39, VlbsProps hashtable40, int number3051)
	{
		if (hashtable40 != null && hashtable40.Count > 0)
		{
			if (number3051 > 0)
			{
				Class012 class012_216 = Method07293(number3051);
				VlbsProps hashtable = Method07345(hashtable40, number3051);
				if (class012_216 != null)
				{
					VlbsApplyActorPropsNow(class012_216, number3051, hashtable);
				}
				else
				{
					VlbsBufferActorProps(number3051, hashtable);
				}
			}
			else
			{
				foreach (object key in hashtable40.Keys)
				{
					int num = (int)key;
					VlbsProps hashtable2 = (VlbsProps)hashtable40[key];
					string text2067 = (string)hashtable2[byte.MaxValue];
					Class012 iIIIIJJJJIJIJJJIJJIJIJIIIJJJIJJIJIJJJJIJJIIJJII2 = Method07293(num);
					if (iIIIIJJJJIJIJJJIJJIJIJIIIJJJIJJIJIJJJJIJJIIJJII2 == null)
					{
						iIIIIJJJJIJIJJJIJJIJIJIIIJJJIJJIJIJJJJIJJIIJJII2 = new Class012(false, num, text2067);
						Method07297(num, iIIIIJJJJIJIJJJIJJIJIJIIIJJJIJJIJIJJJJIJJIIJJII2);
					}
					iIIIIJJJJIJIJJJIJJIJIJIIIJJJIJJIJIJJJJIJJIIJJII2.Method00600(hashtable2);
					Method07326(PhotonNetworkingMessage.OnPhotonPlayerPropertiesChanged, iIIIIJJJJIJIJJJIJJIJIJIIIJJJIJJIJIJJJJIJJIIJJII2, hashtable2);
				}
			}
		}
		if (Method07329() != null && hashtable39 != null)
		{
			Method07329().Method00600(hashtable39);
			Method07326(PhotonNetworkingMessage.OnPhotonCustomRoomPropertiesChanged, hashtable39);
			if (Class033.Method01098())
			{
				Method07351();
			}
		}
	}

	private void VlbsApplyActorPropsNow(Class012 actor, int actorId, VlbsProps props)
	{
		if (actor == null || props == null || props.Count == 0)
		{
			return;
		}
		actor.Method00600(props);
		Debug.Log("[VLBS] Actor props applied: actor=" + actorId + " keys=" + VlbsProps.DescribeKeys(props));
		Method07326(PhotonNetworkingMessage.OnPhotonPlayerPropertiesChanged, actor, props);
	}

	private void VlbsBufferActorProps(int actorId, VlbsProps props)
	{
		if (props == null || props.Count == 0)
		{
			return;
		}
		VlbsProps pending;
		if (!vlbsPendingActorProps.TryGetValue(actorId, out pending))
		{
			pending = new VlbsProps();
			vlbsPendingActorProps[actorId] = pending;
		}
		pending.Method07082(props);
		Debug.Log("[VLBS] Actor props delayed: actor=" + actorId + " keys=" + VlbsProps.DescribeKeys(props));
	}

	private void VlbsFlushPendingActorProps(int actorId, Class012 actor)
	{
		VlbsProps pending;
		if (actor == null || !vlbsPendingActorProps.TryGetValue(actorId, out pending))
		{
			return;
		}
		vlbsPendingActorProps.Remove(actorId);
		actor.Method00600(pending);
		Debug.Log("[VLBS] Actor props applied from buffer: actor=" + actorId + " keys=" + VlbsProps.DescribeKeys(pending));
		Method07326(PhotonNetworkingMessage.OnPhotonPlayerPropertiesChanged, actor, pending);
	}

	private object[] Method07320(object[] arrayOfObject54, object[] arrayOfObject53)
	{
		if (arrayOfObject53 == null || arrayOfObject54 == null || arrayOfObject54.Length != arrayOfObject53.Length)
		{
			return arrayOfObject53;
		}
		if (arrayOfObject53.Length <= 3)
		{
			return null;
		}
		arrayOfObject54[1] = false;
		int num = 0;
		Queue<int> queue = null;
		for (int i = 3; i < arrayOfObject53.Length; i++)
		{
			object obj = arrayOfObject53[i];
			object value417 = arrayOfObject54[i];
			if (Method07080(obj, value417))
			{
				num++;
				arrayOfObject54[i] = null;
				continue;
			}
			arrayOfObject54[i] = obj;
			if (obj == null)
			{
				if (queue == null)
				{
					queue = new Queue<int>(arrayOfObject53.Length);
				}
				queue.Enqueue(i);
			}
		}
		if (num > 0)
		{
			if (num == arrayOfObject53.Length - 3)
			{
				return null;
			}
			arrayOfObject54[1] = true;
			if (queue != null)
			{
				arrayOfObject54[2] = queue.ToArray();
			}
		}
		arrayOfObject54[0] = arrayOfObject53[0];
		return arrayOfObject54;
	}

	private void Method07321()
	{
		flag630 = true;
		if (Class033.Method01121())
		{
			Method03577(212, flag631, true, class112_3);
		}
	}

	public override bool Method03578(string[] arrayOfText76)
	{
		if (flag625)
		{
			return false;
		}
		arrayOfText24 = arrayOfText76;
		flag625 = true;
		return base.Method03578(arrayOfText76);
	}

	protected internal void Method07322(string text1803)
	{
		text298 = text1803;
	}

	private void Method07323(VlbsOperationResponse operationResponse4)
	{
	}

	private string Method07324()
	{
		return string.Empty;
	}

	private void Method07325()
	{
		dictionary130 = new Dictionary<string, Class329>();
		arrayOfClass329_3 = new Class329[0];
		if (flag622)
		{
			flag622 = false;
			Method07326(PhotonNetworkingMessage.OnLeftLobby);
		}
	}

	public static void Method07326(PhotonNetworkingMessage photonNetworkingMessage1, params object[] arrayOfObject55)
	{
		switch (photonNetworkingMessage1)
		{
		case PhotonNetworkingMessage.OnConnectedToPhoton:
			if (Class033.delegate015_1 != null)
			{
				Class033.delegate015_1();
			}
			break;
		case PhotonNetworkingMessage.OnLeftRoom:
			if (Class033.delegate015_2 != null)
			{
				Class033.delegate015_2();
			}
			break;
		case PhotonNetworkingMessage.OnMasterClientSwitched:
			if (Class033.delegate016_1 != null)
			{
				Class033.delegate016_1((Class012)arrayOfObject55[0]);
			}
			break;
		case PhotonNetworkingMessage.OnPhotonCreateRoomFailed:
			if (Class033.delegate018_1 != null)
			{
				Class033.delegate018_1((short)arrayOfObject55[0], (string)arrayOfObject55[1]);
			}
			break;
		case PhotonNetworkingMessage.OnPhotonJoinRoomFailed:
			if (Class033.delegate018_2 != null)
			{
				Class033.delegate018_2((short)arrayOfObject55[0], (string)arrayOfObject55[1]);
			}
			break;
		case PhotonNetworkingMessage.OnCreatedRoom:
			if (Class033.delegate015_3 != null)
			{
				Class033.delegate015_3();
			}
			break;
		case PhotonNetworkingMessage.OnJoinedLobby:
			if (Class033.delegate015_4 != null)
			{
				Class033.delegate015_4();
			}
			break;
		case PhotonNetworkingMessage.OnLeftLobby:
			if (Class033.delegate015_5 != null)
			{
				Class033.delegate015_5();
			}
			break;
		case PhotonNetworkingMessage.OnFailedToConnectToPhoton:
			if (Class033.delegate021_1 != null)
			{
				Class033.delegate021_1((DisconnectCause)(int)arrayOfObject55[0]);
			}
			break;
		case PhotonNetworkingMessage.OnDisconnectedFromPhoton:
			if (Class033.delegate015_6 != null)
			{
				Class033.delegate015_6();
			}
			break;
		case PhotonNetworkingMessage.OnConnectionFail:
			if (Class033.delegate021_2 != null)
			{
				Class033.delegate021_2((DisconnectCause)(int)arrayOfObject55[0]);
			}
			break;
		case PhotonNetworkingMessage.OnPhotonInstantiate:
			if (Class033.delegate017_1 != null)
			{
				Class033.delegate017_1(arrayOfObject55);
			}
			break;
		case PhotonNetworkingMessage.OnReceivedRoomListUpdate:
			if (Class033.delegate015_7 != null)
			{
				Class033.delegate015_7();
			}
			break;
		case PhotonNetworkingMessage.OnJoinedRoom:
			if (Class033.delegate015_8 != null)
			{
				Class033.delegate015_8();
			}
			break;
		case PhotonNetworkingMessage.OnPhotonPlayerConnected:
			if (Class033.delegate016_2 != null)
			{
				Class033.delegate016_2((Class012)arrayOfObject55[0]);
			}
			break;
		case PhotonNetworkingMessage.OnPhotonPlayerDisconnected:
			if (Class033.delegate016_3 != null)
			{
				Class033.delegate016_3((Class012)arrayOfObject55[0]);
			}
			break;
		case PhotonNetworkingMessage.OnPhotonRandomJoinFailed:
			if (Class033.delegate018_3 != null)
			{
				Class033.delegate018_3((short)arrayOfObject55[0], (string)arrayOfObject55[1]);
			}
			break;
		case PhotonNetworkingMessage.OnConnectedToMaster:
			if (Class033.delegate015_9 != null)
			{
				Class033.delegate015_9();
			}
			break;
		case PhotonNetworkingMessage.OnPhotonMaxCccuReached:
			if (Class033.delegate015_10 != null)
			{
				Class033.delegate015_10();
			}
			break;
		case PhotonNetworkingMessage.OnPhotonCustomRoomPropertiesChanged:
			if (Class033.delegate019_1 != null)
			{
				Class033.delegate019_1((VlbsProps)arrayOfObject55[0]);
			}
			break;
		case PhotonNetworkingMessage.OnPhotonPlayerPropertiesChanged:
			if (Class033.delegate017_2 != null)
			{
				Class033.delegate017_2(arrayOfObject55);
			}
			break;
		case PhotonNetworkingMessage.OnUpdatedFriendList:
			if (Class033.delegate015_11 != null)
			{
				Class033.delegate015_11();
			}
			break;
		case PhotonNetworkingMessage.OnCustomAuthenticationFailed:
			if (Class033.delegate020_1 != null)
			{
				Class033.delegate020_1((string)arrayOfObject55[0]);
			}
			break;
		case PhotonNetworkingMessage.OnCustomAuthenticationResponse:
			if (Class033.delegate017_3 != null)
			{
				Class033.delegate017_3(arrayOfObject55);
			}
			break;
		case PhotonNetworkingMessage.OnWebRpcResponse:
			if (Class033.delegate017_4 != null)
			{
				Class033.delegate017_4(arrayOfObject55);
			}
			break;
		case PhotonNetworkingMessage.OnOwnershipRequest:
			if (Class033.delegate017_5 != null)
			{
				Class033.delegate017_5(arrayOfObject55);
			}
			break;
		case PhotonNetworkingMessage.OnOwnershipTransfered:
			if (Class033.delegate017_6 != null)
			{
				Class033.delegate017_6(arrayOfObject55);
			}
			break;
		case PhotonNetworkingMessage.OnLobbyStatisticsUpdate:
			if (Class033.delegate015_12 != null)
			{
				Class033.delegate015_12();
			}
			break;
		case PhotonNetworkingMessage.OnPhotonSerializeView:
		case PhotonNetworkingMessage.OnPhotonPlayerActivityChanged:
			break;
		}
	}

	private void Method07327(int number3052)
	{
		dictionary136.Remove(number3052);
	}

	public void Method07328()
	{
		Class078.Method01810("NetworkingPeer.RunViewUpdate");
		if (!Class033.Method01076() || Class033.Method01096() || dictionary131 == null)
		{
			Class078.Method01811();
			return;
		}
		if (Class033.Method01121() && asyncOperation1 != null && asyncOperation1.isDone)
		{
			asyncOperation1 = null;
			Method07351();
		}
		if (dictionary131.Count <= 1)
		{
			Class078.Method01811();
			return;
		}
		int num = 0;
		class112_5.Method01714();
		List<int> list = null;
		Dictionary<int, MonoBehaviour346>.Enumerator enumerator = dictionary132.GetEnumerator();
		while (enumerator.MoveNext())
		{
			MonoBehaviour346 value = enumerator.Current.Value;
			if (value == null)
			{
				Debug.LogError(string.Format("PhotonView with ID {0} wasn't properly unregistered! Please report this case to developer@photonengine.com", enumerator.Current.Key));
				if (list == null)
				{
					list = new List<int>(4);
				}
				list.Add(enumerator.Current.Key);
			}
			else
			{
				if (value.viewSynchronization1 == ViewSynchronization.Off || !value.Method06020() || !value.gameObject.activeInHierarchy || set3.Contains(value.byteValue165))
				{
					continue;
				}
				byte[] array = Method07340(value);
				if (array == null)
				{
					continue;
				}
				if (value.viewSynchronization1 == ViewSynchronization.ReliableDeltaCompressed || value.flag486)
				{
					Class338 value2 = null;
					if (!dictionary133.TryGetValue(value.byteValue165, out value2))
					{
						value2 = new Class338();
						dictionary133[value.byteValue165] = value2;
					}
					value2.Method00212((byte)(value2.Method02924() + 10), array);
					num++;
					if (value2.Method02924() >= number937)
					{
						num -= value2.Method02924();
						class112_5.byteValue78 = value.byteValue165;
						value2.Method00212(0, Class033.Method01120());
						if (shortValue1 >= 0)
						{
							value2.Method00212(1, shortValue1);
						}
						Method03577(206, value2.Method00034(), true, class112_5);
						value2.Method00040();
					}
					continue;
				}
				Class338 value3 = null;
				if (!dictionary134.TryGetValue(value.byteValue165, out value3))
				{
					value3 = new Class338();
					dictionary134[value.byteValue165] = value3;
				}
				value3.Method00212((byte)(value3.Method02924() + 10), array);
				num++;
				if (value3.Method02924() >= number937)
				{
					num -= value3.Method02924();
					class112_5.byteValue78 = value.byteValue165;
					value3.Method00212(0, Class033.Method01120());
					if (shortValue1 >= 0)
					{
						value3.Method00212(1, shortValue1);
					}
					Method03577(201, value3.Method00034(), false, class112_5);
					value3.Method00040();
				}
			}
		}
		if (list != null)
		{
			int i = 0;
			for (int count = list.Count; i < count; i++)
			{
				dictionary132.Remove(list[i]);
			}
		}
		if (num == 0)
		{
			Class078.Method01811();
			return;
		}
		foreach (int key in dictionary133.Keys)
		{
			class112_5.byteValue78 = (byte)key;
			Class338 class338_6 = dictionary133[key];
			if (class338_6.Method02924() != 0)
			{
				class338_6.Method00212(0, Class033.Method01120());
				if (shortValue1 >= 0)
				{
					class338_6.Method00212(1, shortValue1);
				}
				Method03577(206, class338_6.Method00034(), true, class112_5);
				class338_6.Method00040();
			}
		}
		foreach (int key2 in dictionary134.Keys)
		{
			class112_5.byteValue78 = (byte)key2;
			Class338 jJJIIJIJIJJJIJJIJIIIJIJJJJIJIJJJIJIJJJJJIJIJJJI2 = dictionary134[key2];
			if (jJJIIJIJIJJJIJJIJIIIJIJJJJIJIJJJIJIJJJJJIJIJJJI2.Method02924() != 0)
			{
				jJJIIJIJIJJJIJJIJIIIJIJJJJIJIJJJIJIJJJJJIJIJJJI2.Method00212(0, Class033.Method01120());
				if (shortValue1 >= 0)
				{
					jJJIIJIJIJJJIJJIJIIIJIJJJJIJIJJJIJIJJJJJIJIJJJI2.Method00212(1, shortValue1);
				}
				Method03577(201, jJJIIJIJIJJJIJJIJIIIJIJJJJIJIJJJIJIJJJJJIJIJJJI2.Method00034(), false, class112_5);
				jJJIIJIJIJJJIJJIJIIIJIJJJJIJIJJJIJIJJJJJIJIJJJI2.Method00040();
			}
		}
	}

	protected internal void Method06008(int number3054, int number3053)
	{
		Debug.Log("TransferOwnership() view " + number3054 + " to: " + number3053 + " Time: " + Environment.TickCount % 1000);
		Method03577(210, new int[2] { number3054, number3053 }, true, new Class112
		{
			receiverGroup1 = ReceiverGroup.All
		});
	}

	public Class025 Method07329()
	{
		if (class025_2 != null && class025_2.Method06322())
		{
			return class025_2;
		}
		return null;
	}

	public bool Method01143()
	{
		if (Method01082() == null)
		{
			Debug.LogWarning("ReconnectAndRejoin() with AuthValues == null is not correct!");
			Method01083(new Class120());
		}
		Method01082().Method02504(text291);
		if (!string.IsNullOrEmpty(Method07333()) && class202_1 != null)
		{
			joinType1 = JoinType.JoinRoom;
			class202_1.flag330 = true;
			return Method01842(Method07333(), ServerConnection.GameServer);
		}
		return false;
	}

	public void Method01181(bool flag1430)
	{
		if (!flag1430)
		{
			Method07285();
			Method07372();
		}
		Method07348(true);
	}

	internal GameObject Method07330(VlbsProps hashtable41, Class012 class012_184, GameObject gameObject414)
	{
		string text = (string)hashtable41[arrayOfObject9[0]];
		int number3611 = (int)hashtable41[arrayOfObject9[6]];
		int num = (int)hashtable41[arrayOfObject9[7]];
		Vector3 vector = ((!hashtable41.ContainsKey(arrayOfObject9[1])) ? Vector3.zero : ((Vector3)hashtable41[arrayOfObject9[1]]));
		Quaternion quaternion = Quaternion.identity;
		if (hashtable41.ContainsKey(arrayOfObject9[2]))
		{
			quaternion = (Quaternion)hashtable41[arrayOfObject9[2]];
		}
		byte b = 0;
		if (hashtable41.ContainsKey(arrayOfObject9[3]))
		{
			b = (byte)hashtable41[arrayOfObject9[3]];
		}
		short shortValue39 = 0;
		if (hashtable41.ContainsKey(arrayOfObject9[8]))
		{
			shortValue39 = (short)hashtable41[arrayOfObject9[8]];
		}
		int[] array = ((!hashtable41.ContainsKey(arrayOfObject9[4])) ? new int[1] { num } : ((int[])hashtable41[arrayOfObject9[4]]));
		object[] array2 = ((!hashtable41.ContainsKey(arrayOfObject9[5])) ? null : ((object[])hashtable41[arrayOfObject9[5]]));
		if (b != 0 && !set2.Contains(b))
		{
			return null;
		}
		if (interface018_1 != null)
		{
			GameObject gameObject = interface018_1.Method01172(text, vector, quaternion);
			MonoBehaviour346[] array3 = gameObject.Method07078();
			if (array3.Length != array.Length)
			{
				throw new Exception("Error in Instantiation! The resource's PhotonView count is not the same as in incoming data.");
			}
			for (int i = 0; i < array3.Length; i++)
			{
				array3[i].flag488 = false;
				array3[i].Method06009(0);
				array3[i].Method06028(shortValue39);
				array3[i].number731 = num;
				array3[i].isRuntimeInstantiated = true;
				array3[i].arrayOfObject6 = array2;
				array3[i].flag488 = true;
				array3[i].Method06009(array[i]);
			}
			gameObject.SendMessage(text293, new Struct018(class012_184, number3611, null), SendMessageOptions.DontRequireReceiver);
			return gameObject;
		}
		if (gameObject414 == null)
		{
			if (!flag628 || !dictionary135.TryGetValue(text, out gameObject414))
			{
				gameObject414 = (GameObject)Resources.Load(text, typeof(GameObject));
				if (flag628)
				{
					dictionary135.Add(text, gameObject414);
				}
			}
			if (gameObject414 == null)
			{
				Debug.LogError("PhotonNetwork error: Could not Instantiate the prefab [" + text + "]. Please verify you have this gameobject in a Resources folder.");
				return null;
			}
		}
		MonoBehaviour346[] array4 = gameObject414.Method07078();
		if (array4.Length != array.Length)
		{
			throw new Exception("Error in Instantiation! The resource's PhotonView count is not the same as in incoming data.");
		}
		for (int j = 0; j < array.Length; j++)
		{
			array4[j].Method06009(array[j]);
			array4[j].Method06028(shortValue39);
			array4[j].number731 = num;
			array4[j].isRuntimeInstantiated = true;
		}
		Method07364(num, array2);
		GameObject gameObject2 = (GameObject)UnityEngine.Object.Instantiate(gameObject414, vector, quaternion);
		for (int k = 0; k < array.Length; k++)
		{
			array4[k].Method06009(0);
			array4[k].Method06028(-1);
			array4[k].number730 = -1;
			array4[k].number731 = -1;
			array4[k].isRuntimeInstantiated = false;
		}
		Method07327(num);
		gameObject2.SendMessage(text293, new Struct018(class012_184, number3611, null), SendMessageOptions.DontRequireReceiver);
		return gameObject2;
	}

	private void Method07331()
	{
		switch (Method01081())
		{
		case ServerConnection.NameServer:
			Method07337(ClientState.DisconnectingFromNameServer);
			base.Disconnect();
			break;
		case ServerConnection.MasterServer:
			Method07337(ClientState.DisconnectingFromMasterserver);
			base.Disconnect();
			break;
		case ServerConnection.GameServer:
			Method07337(ClientState.DisconnectingFromGameserver);
			base.Disconnect();
			break;
		}
	}

	private void Method07332(int number3055)
	{
		Class112 class112_20 = new Class112();
		class112_20.eventCaching1 = EventCaching.RemoveFromRoomCache;
		class112_20.arrayOfNumber7 = new int[1] { number3055 };
		Class112 class112_21 = class112_20;
		Method03577(202, null, true, class112_21);
	}

	public string Method07333()
	{
		return text298;
	}

	public void Method07334()
	{
		if (flag627)
		{
			flag627 = false;
			Class033.Method01116(true);
		}
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, MonoBehaviour346> item in dictionary132)
		{
			MonoBehaviour346 value = item.Value;
			if (value == null)
			{
				list.Add(item.Key);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			int key = list[i];
			dictionary132.Remove(key);
		}
		if (list.Count > 0 && Class033.photonLogLevel1 >= PhotonLogLevel.Informational)
		{
			Debug.Log("New level loaded. Removed " + list.Count + " scene view IDs from last level.");
		}
	}

	public void Method01190(short shortValue30)
	{
		shortValue1 = shortValue30;
	}

	public void Method07335(MonoBehaviour346 monoBehaviour346_15)
	{
		if (!Application.isPlaying)
		{
			dictionary132 = new Dictionary<int, MonoBehaviour346>();
			return;
		}
		if (monoBehaviour346_15.Method06017() == 0)
		{
			Debug.Log("PhotonView register is ignored, because viewID is 0. No id assigned yet to: " + monoBehaviour346_15);
			return;
		}
		MonoBehaviour346 value = null;
		if (dictionary132.TryGetValue(monoBehaviour346_15.Method06017(), out value))
		{
			if (!(monoBehaviour346_15 != value))
			{
				return;
			}
			Debug.LogError(string.Format("PhotonView ID duplicate found: {0}. New: {1} old: {2}. Maybe one wasn't destroyed on scene load?! Check for 'DontDestroyOnLoad'. Destroying old entry, adding new.", monoBehaviour346_15.Method06017(), monoBehaviour346_15, value));
			Method07338(value.gameObject, true);
		}
		dictionary132.Add(monoBehaviour346_15.Method06017(), monoBehaviour346_15);
		if (Class033.photonLogLevel1 >= PhotonLogLevel.Full)
		{
			Debug.Log("Registered PhotonView: " + monoBehaviour346_15.Method06017());
		}
	}

	protected internal void Method07336(List<Class022> listOfClass022_5)
	{
		listOfClass022_4 = listOfClass022_5;
	}

	private bool Method07080(object[] arrayOfObject57, object[] arrayOfObject56)
	{
		if (arrayOfObject57 == null && arrayOfObject56 == null)
		{
			return true;
		}
		if (arrayOfObject57 == null || arrayOfObject56 == null || arrayOfObject57.Length != arrayOfObject56.Length)
		{
			return false;
		}
		for (int i = 0; i < arrayOfObject56.Length; i++)
		{
			object value418 = arrayOfObject56[i];
			object value419 = arrayOfObject57[i];
			if (!Method07080(value418, value419))
			{
				return false;
			}
		}
		return true;
	}

	internal void Method07337(ClientState clientState2)
	{
		clientState1 = clientState2;
	}

	protected internal void Method07338(GameObject gameObject415, bool flag1431)
	{
		if (gameObject415 == null)
		{
			Debug.LogError("Failed to 'network-remove' GameObject because it's null.");
			return;
		}
		MonoBehaviour346[] componentsInChildren = gameObject415.GetComponentsInChildren<MonoBehaviour346>(true);
		if (componentsInChildren == null || componentsInChildren.Length <= 0)
		{
			Debug.LogError("Failed to 'network-remove' GameObject because has no PhotonView components: " + gameObject415);
			return;
		}
		MonoBehaviour346 monoBehaviour346_20 = componentsInChildren[0];
		int number3612 = monoBehaviour346_20.Method06024();
		int number3613 = monoBehaviour346_20.number731;
		if (!flag1431)
		{
			if (!monoBehaviour346_20.Method06020())
			{
				Debug.LogError("Failed to 'network-remove' GameObject. Client is neither owner nor masterClient taking over for owner who left: " + monoBehaviour346_20);
				return;
			}
			if (number3613 < 1)
			{
				Debug.LogError(string.Concat("Failed to 'network-remove' GameObject because it is missing a valid InstantiationId on view: ", monoBehaviour346_20, ". Not Destroying GameObject or PhotonViews!"));
				return;
			}
		}
		if (!flag1431)
		{
			Method07313(number3613, number3612, monoBehaviour346_20.isRuntimeInstantiated);
		}
		for (int num = componentsInChildren.Length - 1; num >= 0; num--)
		{
			MonoBehaviour346 jJIJIJIIIIIIJJJIIIIJIJIJIJJIIIIIIJIIIIJJJJIJJIJ2 = componentsInChildren[num];
			if (!(jJIJIJIIIIIIJJJIIIIJIJIJIJJIIIIIIJIIIIJJJJIJJIJ2 == null))
			{
				if (jJIJIJIIIIIIJJJIIIIJIJIJIJJIIIIIIJIIIIJJJJIJJIJ2.number731 >= 1)
				{
					Method07278(jJIJIJIIIIIIJJJIIIIJIJIJIJJIIIIIIJIIIIJJJJIJJIJ2);
				}
				if (!flag1431)
				{
					Method07314(jJIJIJIIIIIIJJJIIIIJIJIJIJJIIIIIIJIIIIJJJJIJJIJ2);
				}
			}
		}
		if (Class033.photonLogLevel1 >= PhotonLogLevel.Full)
		{
			Debug.Log("Network destroy Instantiated GO: " + gameObject415.name);
		}
		if (interface018_1 != null)
		{
			MonoBehaviour346[] array = gameObject415.Method07078();
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Method06009(0);
			}
			interface018_1.Destroy(gameObject415);
		}
		else
		{
			UnityEngine.Object.Destroy(gameObject415);
		}
	}

	protected internal ServerConnection Method01081()
	{
		return serverConnection2;
	}

	private bool Method07080(global::Class103<byte> class103_37, global::Class103<byte> class103_36)
	{
		if (class103_37 == null && class103_36 == null)
		{
			return true;
		}
		if (class103_37 == null || class103_36 == null || class103_37.number207 != class103_36.number207)
		{
			return false;
		}
		for (int i = 0; i < class103_37.number207; i++)
		{
			if (class103_37.Method02237(i) != class103_36.Method02237(i))
			{
				return false;
			}
		}
		return true;
	}

	public bool Method07339()
	{
		if (Method01082() == null)
		{
			Debug.LogWarning("HaRMZeBS0N8=");
			Method01083(new Class120());
		}
		Method01082().Method02504(text291);
		if (!string.IsNullOrEmpty(Method07333()) && class202_1 != null)
		{
			joinType1 = JoinType.JoinRoom;
			class202_1.flag330 = false;
			return Method01842(Method07333(), ServerConnection.MasterServer);
		}
		return true;
	}

	private byte[] Method07340(MonoBehaviour346 monoBehaviour346_16)
	{
		Class078.Method01810("NetworkingPeer.OnSerializeWrite");
		if (monoBehaviour346_16.viewSynchronization1 == ViewSynchronization.Off)
		{
			Class078.Method01811();
			return null;
		}
		class254_2.Method00040();
		class254_2.Method05060(monoBehaviour346_16.Method06017());
		monoBehaviour346_16.Method06022(class254_2);
		if (class254_2.Method02924() == 4)
		{
			Class078.Method01811();
			return null;
		}
		if (monoBehaviour346_16.viewSynchronization1 == ViewSynchronization.Unreliable)
		{
			Class078.Method01811();
			return class254_2.Method00034();
		}
		if (monoBehaviour346_16.viewSynchronization1 == ViewSynchronization.UnreliableOnChange)
		{
			if (Method07080(class254_2.class315_4.class103_22, monoBehaviour346_16.class103_23))
			{
				if (monoBehaviour346_16.flag486)
				{
					Class078.Method01811();
					return null;
				}
				monoBehaviour346_16.flag486 = true;
				monoBehaviour346_16.class103_23.Method00040();
				for (int i = 0; i < class254_2.class315_4.class103_22.number207; i++)
				{
					monoBehaviour346_16.class103_23.Method00212(class254_2.class315_4.class103_22.Method02237(i));
				}
			}
			else
			{
				monoBehaviour346_16.flag486 = false;
				monoBehaviour346_16.class103_23.Method00040();
				for (int j = 0; j < class254_2.class315_4.class103_22.number207; j++)
				{
					monoBehaviour346_16.class103_23.Method00212(class254_2.class315_4.class103_22.Method02237(j));
				}
			}
			Class078.Method01811();
			return class254_2.Method00034();
		}
		return null;
	}

	private void Method07341(byte[] arrayOfbyteValue120, Class012 class012_185, int number3056, short shortValue31)
	{
		Class078.Method01810("NetworkingPeer.OnSerializeRead");
		class254_1.Method01685(arrayOfbyteValue120);
		int num = class254_1.Method01687();
		MonoBehaviour346 monoBehaviour346_21 = Method07079(num);
		if (monoBehaviour346_21 == null)
		{
			Class078.Method01811();
			Debug.LogWarning("Received OnSerialization for view ID " + num + ". We have no such PhotonView! Ignored this if you're leaving a room. State: " + Method07342());
		}
		else if (monoBehaviour346_21.Method06023() > 0 && shortValue31 != monoBehaviour346_21.Method06023())
		{
			Class078.Method01811();
			Debug.LogError("Received OnSerialization for view ID " + num + " with prefix " + shortValue31 + ". Our prefix is " + monoBehaviour346_21.Method06023());
		}
		else if (monoBehaviour346_21.byteValue165 != 0 && !set2.Contains(monoBehaviour346_21.byteValue165))
		{
			Class078.Method01811();
		}
		else
		{
			if (class012_185 == null)
			{
				Debug.LogWarning("Received OnSerialization for view ID " + num + " with unknown sender actor; owner left unchanged.");
			}
			else if (class012_185.Method00620() != monoBehaviour346_21.number729 && (!monoBehaviour346_21.flag487 || monoBehaviour346_21.number729 == 0) && monoBehaviour346_21.number732 == -1)
			{
				monoBehaviour346_21.number729 = class012_185.Method00620();
			}
			monoBehaviour346_21.Method06030(class254_1);
			Class078.Method01811();
		}
	}

	public ClientState Method07342()
	{
		return clientState1;
	}

	private void Method07343()
	{
		foreach (MonoBehaviour346 value in dictionary132.Values)
		{
			value.class103_23.Method00040();
		}
	}

	private void Method07344()
	{
		bool flag = Method07329() != null;
		bool flag2 = ((Method07329() == null) ? Class033.Method01100() : Method07329().Method00772());
		flag626 = false;
		Method07291(null);
		dictionary131 = new Dictionary<int, Class012>();
		arrayOfClass012_3 = new Class012[0];
		arrayOfClass012_2 = new Class012[0];
		set2 = new HashSet<byte>();
		set3 = new HashSet<byte>();
		dictionary130 = new Dictionary<string, Class329>();
		arrayOfClass329_3 = new Class329[0];
		flag625 = false;
		Method07287(-1);
		if (flag2)
		{
			Method07348(true);
			Class033.listOfNumber1 = new List<int>();
		}
		if (flag)
		{
			Method07326(PhotonNetworkingMessage.OnLeftRoom);
		}
	}

	protected internal void Method03787(byte[] arrayOfbyteValue121, int number3057 = 0)
	{
		Class078.Method01810("NetworkingPeer.ExecuteRpc");
		if (arrayOfbyteValue121.Length == 0)
		{
			Debug.LogError("Malformed RPC; this should never occur.");
			return;
		}
		class338_4.Method00040();
		class338_4.Method01685(arrayOfbyteValue121);
		number933 = class338_4.Method01285(0);
		number934 = 0;
		if (class338_4.Method02251(1))
		{
			number934 = class338_4.Method06559(1);
		}
		if (class338_4.Method02251(5))
		{
			number935 = class338_4.Method04635(5);
			if (number935 > Class033.serverSettings1.RpcList.Count - 1)
			{
				Debug.LogError("Could not find RPC with index: " + number935 + ". Going to ignore! Check PhotonServerSettings.RpcList");
				return;
			}
			text296 = Class033.serverSettings1.RpcList[number935];
		}
		else
		{
			text296 = class338_4.Method00133(3);
		}
		Class078.Method01810("4");
		byte[] array = null;
		array = ((!class338_4.Method02251(4)) ? new byte[0] : class338_4.Method00139(4));
		Class078.Method01811();
		Class078.Method01810("5");
		MonoBehaviour346 monoBehaviour346_22 = Method07079(number933);
		if (monoBehaviour346_22 == null)
		{
			int num = number933 / Class033.number82;
			bool flag = num == Method07365().Method00620();
			bool flag2 = num == number3057;
			if (flag)
			{
				Debug.LogWarning("Received RPC \"" + text296 + "\" for viewID " + number933 + " but this PhotonView does not exist! View was/is ours." + ((!flag2) ? " Remote called." : " Owner called.") + " By: " + number3057);
			}
			else
			{
				Debug.LogWarning("Received RPC \"" + text296 + "\" for viewID " + number933 + " but this PhotonView does not exist! Was remote PV." + ((!flag2) ? " Remote called." : " Owner called.") + " By: " + number3057 + " Maybe GO was destroyed but RPC not cleaned up.");
			}
		}
		else if (monoBehaviour346_22.Method06023() != number934)
		{
			Debug.LogError("Received RPC \"" + text296 + "\" on viewID " + number933 + " with a prefix of " + number934 + ", our prefix is " + monoBehaviour346_22.Method06023() + ". The RPC has been ignored.");
		}
		else if (string.IsNullOrEmpty(text296))
		{
			Debug.LogError("Malformed RPC; this should never occur.");
		}
		else
		{
			if (Class033.photonLogLevel1 >= PhotonLogLevel.Full)
			{
				Debug.Log("Received RPC: " + text296);
			}
			if (monoBehaviour346_22.byteValue165 == 0 || set2.Contains(monoBehaviour346_22.byteValue165))
			{
				Class078.Method01811();
				Class078.Method01810("6");
				number936 = class338_4.Method01285(2);
				Class078.Method01811();
				monoBehaviour346_22.Method03786(text296, array, number3057, number936);
				Class078.Method01811();
			}
		}
	}

	private VlbsProps Method07345(VlbsProps hashtable42, int number3058)
	{
		if (hashtable42.ContainsKey(number3058))
		{
			return (VlbsProps)hashtable42[number3058];
		}
		return hashtable42;
	}

	public void Method07346(MonoBehaviour346 monoBehaviour346_17)
	{
		if (monoBehaviour346_17.number729 != Method07365().Method00620() && !Method07365().Method00617())
		{
			Debug.LogError(string.Concat("Cannot remove cached RPCs on a PhotonView thats not ours! ", monoBehaviour346_17.Method06021(), " scene: ", monoBehaviour346_17.Method06013()));
		}
		else
		{
			Method07314(monoBehaviour346_17);
		}
	}

	private void Method07347(ServerConnection serverConnection6)
	{
		serverConnection2 = serverConnection6;
	}

	protected internal void Method07348(bool flag1432)
	{
		if (dictionary136.Count > 0)
		{
			Debug.LogWarning("It seems some instantiation is not completed, as instantiation data is used. You should make sure instantiations are paused when calling this method. Cleaning now, despite this.");
		}
		if (flag1432)
		{
			HashSet<GameObject> hashSet = new HashSet<GameObject>();
			foreach (MonoBehaviour346 value in dictionary132.Values)
			{
				if (value.isRuntimeInstantiated)
				{
					hashSet.Add(value.gameObject);
				}
			}
			foreach (GameObject item in hashSet)
			{
				Method07338(item, true);
			}
		}
		dictionary136.Clear();
		Class033.number90 = 0;
		Class033.number91 = 0;
	}

	internal void Method07349(int number3059)
	{
		number940 = number3059;
	}

	public int Method07350()
	{
		if (Class033.Method01096())
		{
			return Method07365().Method00620();
		}
		return (Method07329() != null) ? Method07329().Method00776() : 0;
	}

	protected internal void Method07351()
	{
		if (!Class033.Method01098() || Class033.Method00622() || Class033.Method01084() == null)
		{
			return;
		}
		if (asyncOperation1 != null)
		{
			if (!asyncOperation1.isDone)
			{
				return;
			}
			asyncOperation1 = null;
		}
		if (!Class033.Method01084().Method00608().ContainsKey("s"))
		{
			return;
		}
		bool flag = Class033.Method01084().Method00608().ContainsKey("curScnLa");
		object obj = Class033.Method01084().Method00608()["s"];
		if (obj is string && Class174.Method03545() != (string)obj)
		{
			if (flag)
			{
				asyncOperation1 = Class033.Method01191((string)obj);
			}
			else
			{
				Class033.Method01192((string)obj);
			}
		}
	}

	private static int Method07352(Class012[] arrayOfClass012_4, int number3060)
	{
		if (arrayOfClass012_4 == null || arrayOfClass012_4.Length == 0)
		{
			return -1;
		}
		int num = int.MaxValue;
		foreach (Class012 class012_217 in arrayOfClass012_4)
		{
			if (class012_217.Method00620() != number3060 && class012_217.Method00620() < num)
			{
				num = class012_217.Method00620();
			}
		}
		return num;
	}

	private bool Method07353()
	{
		return false;
	}

	private VlbsProps Method07354()
	{
		VlbsProps hashtable = new VlbsProps();
		hashtable[byte.MaxValue] = Method07311();
		return hashtable;
	}

	public bool Method01193(string text1804, object value382)
	{
		Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
		dictionary.Add(209, text1804);
		dictionary.Add(208, value382);
		return OpCustom(219, dictionary, true);
	}

	private void Method07355(Dictionary<byte, object> dictionary167)
	{
	}

	private void Method07356(int number3061, VlbsEventData eventData2)
	{
		if (Class033.photonLogLevel1 >= PhotonLogLevel.Informational)
		{
			Debug.Log("HandleEventLeave for player ID: " + number3061 + " evLeave: " + eventData2.ToStringFull());
		}
		Class012 class012_218 = Method07293(number3061);
		if (class012_218 == null)
		{
			Debug.LogError(string.Format("Received event Leave for unknown player ID: {0}", number3061));
			return;
		}
		bool flag = class012_218.Method00614();
		if (eventData2.ContainsKey((byte)233))
		{
			class012_218.Method00588((bool)eventData2[(byte)233]);
			if (class012_218.Method00614() != flag)
			{
				Method07326(PhotonNetworkingMessage.OnPhotonPlayerActivityChanged, class012_218);
			}
			if (class012_218.Method00614() && flag)
			{
				Debug.LogWarning("HandleEventLeave for player ID: " + number3061 + " isInactive: " + class012_218.Method00614() + ". Stopping handling if inactive.");
				return;
			}
		}
		if (eventData2.ContainsKey((byte)203))
		{
			if ((int)eventData2[203] != 0)
			{
				Method07301((int)eventData2[203]);
				Method07298();
			}
		}
		else if (!Method07329().Method06320())
		{
			Method07302(number3061);
		}
		if (!class012_218.Method00614() || flag)
		{
			if (Method07329() != null && Method07329().Method00772())
			{
				Method01180(number3061, true);
			}
			Method07282(number3061, class012_218);
			Method07326(PhotonNetworkingMessage.OnPhotonPlayerDisconnected, class012_218);
		}
	}

	protected internal void Method07357(string text1805)
	{
		text297 = text1805;
	}

	private void Method07358()
	{
		Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
		dictionary[244] = arrayOfObject9[0];
		dictionary[247] = Class345.arrayOfObject8[7];
		OpCustom(253, dictionary, true, 0);
	}

	public void Method07359(string text1806)
	{
		if (!string.IsNullOrEmpty(text1806) && !text1806.Equals(text292))
		{
			if (Method07365() != null)
			{
				Method07365().Method00609(text1806);
			}
			text292 = text1806;
			if (Method07329() != null)
			{
				Method07310();
			}
		}
	}

	public void Method07360(string text1808, string text1807)
	{
		text290 = text1808.Trim();
		if (!string.IsNullOrEmpty(text1807))
		{
			Class033.Method01073(text1807.Trim());
		}
	}

	public bool Method07361(CloudRegionCode cloudRegionCode14)
	{
		if (MonoBehaviour205.flag326)
		{
			Debug.LogWarning("Ignoring Connect() because app gets closed. If this is an error, check PhotonHandler.AppQuits.");
			return false;
		}
		Method07279(true);
		Method07294(cloudRegionCode14);
		if (Method07342() == ClientState.ConnectedToNameServer)
		{
			return Method07353();
		}
		serverConnection1 = ServerConnection.NameServer;
		text294 = Method07307();
		text295 = "ns";
		Method07290(ServerConnection.NameServer);
		if (!base.Connect(Method07307(), "ns", Method07371()))
		{
			return false;
		}
		Method07337(ClientState.ConnectingToNameServer);
		return true;
	}

	public override bool Method03589(Class202 class202_6)
	{
		if (!(class202_6.flag328 = Method01081() == ServerConnection.GameServer))
		{
			class202_1 = class202_6;
		}
		joinType1 = ((!class202_6.flag329) ? JoinType.JoinRoom : JoinType.JoinOrCreateRoom);
		return base.Method03589(class202_6);
	}

	public Class378(string text1809, VlbsConnectionProtocol connectionProtocol6)
		: base(connectionProtocol6)
	{
		base.Listener = this;
		base.LimitOfUnreliableCommands = 40;
		Method01110(Class173.class173_1);
		Method07359(text1809);
		Method07286(new Class012(true, -1, this.text292));
		Method07297(Method07365().Method00620(), Method07365());
		class103_31 = new global::Class103<string>();
		for (int i = 0; i < Class033.serverSettings1.RpcList.Count; i++)
		{
			class103_31.Method00212(Class033.serverSettings1.RpcList[i]);
		}
		Method07337(ClientState.PeerCreated);
	}

	public int Method07362()
	{
		return number939;
	}

	public void OnOperationResponse(VlbsOperationResponse operationResponse5)
	{
		if (operationResponse5 == null || operationResponse5.ReturnCode == 0)
		{
			return;
		}
		switch (operationResponse5.OperationCode)
		{
		case 227:
			Method07326(PhotonNetworkingMessage.OnPhotonCreateRoomFailed, operationResponse5.ReturnCode, operationResponse5.DebugMessage);
			break;
		case 226:
			Method07326(PhotonNetworkingMessage.OnPhotonJoinRoomFailed, operationResponse5.ReturnCode, operationResponse5.DebugMessage);
			break;
		case 225:
			Method07326(PhotonNetworkingMessage.OnPhotonRandomJoinFailed, operationResponse5.ReturnCode, operationResponse5.DebugMessage);
			break;
		}
	}

	public void Method01180(int number3062, bool flag1433)
	{
		if (number3062 <= 0)
		{
			Debug.LogError("Failed to Destroy objects of playerId: " + number3062);
			return;
		}
		if (!flag1433)
		{
			Method07332(number3062);
			Method07314(number3062);
			Method07363(number3062);
		}
		HashSet<GameObject> hashSet = new HashSet<GameObject>();
		foreach (MonoBehaviour346 value in dictionary132.Values)
		{
			if (value != null && value.Method06024() == number3062)
			{
				hashSet.Add(value.gameObject);
			}
		}
		foreach (GameObject item in hashSet)
		{
			Method07338(item, true);
		}
		foreach (MonoBehaviour346 value2 in dictionary132.Values)
		{
			if (value2.number729 == number3062)
			{
				value2.number729 = value2.Method06024();
			}
		}
	}

	protected internal void Method06025(int number3064, int number3063)
	{
		Debug.Log("RequestOwnership(): " + number3064 + " from: " + number3063 + " Time: " + Environment.TickCount % 1000);
		Method03577(209, new int[2] { number3064, number3063 }, true, new Class112
		{
			receiverGroup1 = ReceiverGroup.All
		});
	}

	private void Method07363(int number3065)
	{
		VlbsProps hashtable = new VlbsProps();
		hashtable[arrayOfObject9[0]] = number3065;
		Method03577(207, hashtable, true, null);
	}

	private void Method07364(int number3066, object[] arrayOfObject58)
	{
		dictionary136[number3066] = arrayOfObject58;
	}

	public Class012 Method07365()
	{
		return class012_27;
	}

	[SpecialName]
	protected internal string Method07366()
	{
		return string.Format("Find", Class033.Method01072(), "Player");
	}

	internal void Method07367(int number3067)
	{
		number938 = number3067;
	}

	public override bool Method03577(byte byteValue290, object value383, bool flag1434, Class112 class112_8)
	{
		if (Class033.Method01096())
		{
			return false;
		}
		return base.Method03577(byteValue290, value383, flag1434, class112_8);
	}

	protected internal void Method07368(object value384, bool flag1436, bool flag1435 = false)
	{
		if (!Class033.Method01098() || !Class033.Method00622() || Class033.Method01084() == null)
		{
			return;
		}
		if (value384 == null)
		{
			Debug.LogError("Parameter levelId can't be null!");
			return;
		}
		if (!flag1435 && Class033.Method01084().Method00608().ContainsKey("s"))
		{
			object obj = Class033.Method01084().Method00608()["s"];
			if (obj is string && Class174.Method03545() != null && Class174.Method03545().Equals((string)obj))
			{
				bool flag = false;
				if (!flag630 && value384 is string)
				{
					flag = Class174.Method03545().Equals((string)value384);
				}
				if (flag1436 && flag630)
				{
					flag = false;
				}
				if (flag)
				{
					Method07321();
				}
				return;
			}
		}
		VlbsProps hashtable = new VlbsProps();
		if (value384 is int)
		{
			hashtable["s"] = (int)value384;
		}
		else if (value384 is string)
		{
			hashtable["s"] = (string)value384;
		}
		else
		{
			Debug.LogError("Parameter levelId must be int or string!");
		}
		if (flag1435)
		{
			hashtable["curScnLa"] = true;
		}
		Class033.Method01084().Method00602(hashtable);
		SendOutgoingCommands();
	}

	public Class173 Method01109()
	{
		return class173_3;
	}

	public void Method07369(int number3068)
	{
		Class112 class112_22 = new Class112();
		class112_22.eventCaching1 = EventCaching.RemoveFromRoomCache;
		class112_22.arrayOfNumber7 = new int[1] { number3068 };
		Class112 class112_23 = class112_22;
		Method03577(0, null, true, class112_23);
	}

	public void Method07314(int number3069)
	{
		Class112 class112_24 = new Class112();
		class112_24.eventCaching1 = EventCaching.RemoveFromRoomCache;
		class112_24.arrayOfNumber7 = new int[1] { number3069 };
		Class112 class112_25 = class112_24;
		Method03577(200, null, true, class112_25);
	}

	private void Method07370()
	{
		Debug.Log("SendVacantViewIds()");
		List<int> list = new List<int>();
		foreach (MonoBehaviour346 value in dictionary132.Values)
		{
			if (!value.Method06010())
			{
				list.Add(value.Method06017());
			}
		}
		Debug.Log("Sending vacant view IDs. Length: " + list.Count);
		Method03577(211, list.ToArray(), true, null);
	}

	private string Method07371()
	{
		if (authModeOption1 == AuthModeOption.Auth)
		{
			return null;
		}
		return (Method01082() == null) ? null : Method01082().Method02508();
	}

	private void Method07372()
	{
		VlbsProps hashtable = new VlbsProps();
		hashtable[arrayOfObject9[0]] = -1;
		Method03577(207, hashtable, true, null);
	}

	public bool Method01178(int number3070)
	{
		if (Method07350() == number3070 || !dictionary131.ContainsKey(number3070))
		{
			return false;
		}
		roomState.TransferMaster(Method07293(number3070));
		return true;
	}
	private bool vlbsAttached;

	internal VlbsRoomState VlbsRoomState
	{
		get
		{
			return roomState;
		}
	}

	internal VlbsMatchTransport VlbsTransport
	{
		get
		{
			return transport;
		}
	}

	internal void VlbsOnClientReady()
	{
		if (!vlbsAttached)
		{
			vlbsAttached = true;
			transport.Attach(this, roomState);
			roomState.Attach();
		}
		flag621 = false;
		flag624 = false;
		flag622 = true;
		PeerState = VlbsPeerStateValue.Connected;
		if (Method07342() != ClientState.ConnectedToMaster)
		{
			Method07337(ClientState.ConnectedToMaster);
			Method07326(PhotonNetworkingMessage.OnConnectedToMaster);
		}
	}

	internal void VlbsHandleLeftRoom()
	{
		flag621 = false;
		flag624 = false;
		flag625 = false;
		PeerState = VlbsPeerStateValue.Disconnected;
		vlbsPendingActorProps.Clear();
		if (Method07329() != null)
		{
			Method07344();
		}
		Method07337(ClientState.PeerCreated);
	}

	internal void VlbsApplyJoin(VlbsRoomDetail detail, VlbsProps roomProps, int localActorId, int masterActorId, Dictionary<int, long> actorAccounts)
	{
		Class025 room = new Class025(detail.Summary.Name, null);
		room.Method06330(true);
		Method07291(room);
		Method07337(ClientState.Joined);
		dictionary131 = new Dictionary<int, Class012>();
		vlbsPendingActorProps.Clear();
		string localName = ResolveLocalName(detail, localActorId);
		Class012 local = new Class012(true, localActorId, localName);
		local.Method00591(localName);
		Method07286(local);
		local.Method00592(localActorId);
		dictionary131[localActorId] = local;
		for (int i = 0; i < detail.Players.Length; i++)
		{
			VlbsRoomPlayer player = detail.Players[i];
			int actorId = VlbsRoomState.ActorFromAccount(player.AccountId);
			if (dictionary131.ContainsKey(actorId))
			{
				continue;
			}
			string name = actorId == localActorId ? localName : (player.Name ?? string.Empty);
			Class012 actor = new Class012(actorId == localActorId, actorId, name);
			actor.Method00591(name);
			dictionary131[actorId] = actor;
		}
		Method07305();
		room.Method00786(masterActorId);
		flag626 = false;
		if (actorAccounts != null)
		{
			foreach (KeyValuePair<int, long> pair in actorAccounts)
			{
				if (!dictionary131.ContainsKey(pair.Key) && pair.Key != localActorId)
				{
					Class012 stub = new Class012(false, pair.Key, string.Empty);
					stub.Method00591(string.Empty);
					dictionary131[pair.Key] = stub;
				}
			}
			Method07305();
		}
		foreach (KeyValuePair<int, Class012> pair in dictionary131)
		{
			VlbsFlushPendingActorProps(pair.Key, pair.Value);
		}
		if (roomProps != null)
		{
			Method07319(roomProps, null, 0);
		}
		Debug.Log("[VLBS] Join room: actors=" + dictionary131.Count
			+ ", r=" + VlbsDescribeJoinRound(roomProps)
			+ ", roomKeys=" + VlbsProps.DescribeKeys(roomProps));
		if (masterActorId == localActorId && dictionary131.Count == 1)
		{
			Method07326(PhotonNetworkingMessage.OnCreatedRoom);
		}
		Method07326(PhotonNetworkingMessage.OnJoinedRoom);
	}

	internal void VlbsApplyMaster(int actorId)
	{
		if (actorId <= 0 || Method07350() == actorId || !dictionary131.ContainsKey(actorId))
		{
			return;
		}
		flag626 = true;
		if (Method07329() != null)
		{
			Method07329().Method00786(actorId);
		}
		Class012 switched = Method07293(actorId);
		if (switched != null)
		{
			Method07326(PhotonNetworkingMessage.OnMasterClientSwitched, switched);
		}
	}

	internal void VlbsPlayerJoined(int actorId, string name)
	{
		string actorName = name ?? string.Empty;
		Class012 existing = Method07293(actorId);
		if (existing != null)
		{
			if (!string.IsNullOrEmpty(actorName))
			{
				existing.Method00591(actorName);
			}
			VlbsFlushPendingActorProps(actorId, existing);
			return;
		}
		Class012 actor = new Class012(false, actorId, actorName);
		actor.Method00591(actorName);
		Method07297(actorId, actor);
		VlbsFlushPendingActorProps(actorId, actor);
		Method07326(PhotonNetworkingMessage.OnPhotonPlayerConnected, actor);
	}

	private static string VlbsDescribeJoinRound(VlbsProps roomProps)
	{
		if (roomProps == null || !roomProps.ContainsKey("r") || roomProps["r"] == null)
		{
			return "none";
		}
		return Convert.ToString(roomProps["r"]);
	}

	private static string ResolveLocalName(VlbsRoomDetail detail, int localActorId)
	{
		string displayName = VlbsClient.Instance.DisplayName ?? string.Empty;
		if (!string.IsNullOrEmpty(displayName))
		{
			return displayName;
		}
		for (int i = 0; i < detail.Players.Length; i++)
		{
			VlbsRoomPlayer player = detail.Players[i];
			if (VlbsRoomState.ActorFromAccount(player.AccountId) == localActorId)
			{
				return player.Name ?? string.Empty;
			}
		}
		return string.Empty;
	}

	internal void VlbsPlayerLeft(int actorId)
	{
		Class012 actor = Method07293(actorId);
		if (actor == null)
		{
			return;
		}
		Method07282(actorId, actor);
		Method07326(PhotonNetworkingMessage.OnPhotonPlayerDisconnected, actor);
	}

	internal void VlbsApplyRoomProps(VlbsProps props)
	{
		if (props != null)
		{
			Method07319(props, null, 0);
		}
	}

	internal void VlbsApplyActorProps(int actorId, VlbsProps props)
	{
		if (props != null)
		{
			Method07319(null, props, actorId);
		}
	}
	internal bool VlbsCreateRoom(Class202 request)
	{
		return roomState.Create(request);
	}

	internal bool VlbsJoinRoom(Class202 request)
	{
		return roomState.Join(request);
	}

	internal bool VlbsJoinOrCreateRoom(Class202 request)
	{
		return roomState.JoinOrCreate(request);
	}

	internal bool VlbsJoinRandomRoom(VlbsProps expectedProps, byte expectedMaxPlayers)
	{
		return roomState.JoinRandom(expectedProps, expectedMaxPlayers);
	}

	internal bool VlbsLeaveRoom(bool becomeInactive)
	{
		return roomState.Leave(becomeInactive);
	}

	internal bool VlbsTransferMaster(int actorId)
	{
		if (actorId <= 0 || !dictionary131.ContainsKey(actorId))
		{
			return false;
		}
		roomState.TransferMaster(Method07293(actorId));
		return true;
	}
}
