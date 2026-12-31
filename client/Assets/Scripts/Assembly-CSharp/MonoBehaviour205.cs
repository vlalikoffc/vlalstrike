using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

internal class MonoBehaviour205 : MonoBehaviour
{
	private const int number410 = 8;

	private const string text163 = "Region";

	public static MonoBehaviour205 monoBehaviour205_2;

	public int number411;

	public int number412;

	private int number413;

	private int number414;

	private static bool flag325;

	private static Stopwatch stopwatch3;

	protected internal static bool flag326;

	private byte byteValue108 = 1;

	public static int number415 = 10;

	public static bool flag327;

	internal static CloudRegionCode CloudRegionCodeProp2
	{
		get
		{
			return Method04142();
		}
		set
		{
			Method04137(value);
		}
	}

	protected void Method03465()
	{
		Method04133();
	}

	public static void Method04133()
	{
		flag325 = true;
	}

	public static bool Method04134()
	{
		if (flag325 && !Class033.Method01096() && Class033.class378_1 != null)
		{
			if (stopwatch3 != null && Class033.number89 > 0.1f && (float)stopwatch3.ElapsedMilliseconds > Class033.number89 * 1000f)
			{
				if (Class033.Method01076())
				{
					Class033.Method01152();
				}
				stopwatch3.Stop();
				stopwatch3.Reset();
				return flag325;
			}
			if (!Class033.Method01115() || Class033.class378_1.ConnectionTime - Class033.class378_1.LastSendOutgoingTime > 200)
			{
				Class033.class378_1.SendAcksOnly();
			}
		}
		return flag325;
	}

	protected void OnJoinedRoom()
	{
		Class033.class378_1.Method07351();
	}

	protected void LateUpdate()
	{
		int num = (int)(Time.realtimeSinceStartup * 1000f);
		if (Class033.Method01115() && num > number414)
		{
			Class033.class378_1.Method07328();
			number414 = num + number412 - 8;
			number413 = 0;
		}
		num = (int)(Time.realtimeSinceStartup * 1000f);
		if (flag327 || num > number413)
		{
			flag327 = false;
			bool flag = true;
			int num2 = 0;
			while (Class033.Method01115() && flag && num2 < number415)
			{
				flag = Class033.class378_1.SendOutgoingCommands();
				num2++;
			}
			number413 = num + number411;
		}
	}

	protected void OnApplicationQuit()
	{
		flag326 = true;
		Method04139();
		Class033.Method01152();
	}

	protected void OnDestroy()
	{
		Method04139();
	}

	protected void OnLevelWasLoaded(int number1992)
	{
		Class033.class378_1.Method07334();
		Class033.class378_1.Method07368(Class174.Method03545(), false);
		Class033.class378_1.flag630 = false;
		Class033.class378_1.flag631 = false;
	}

	[SpecialName]
	internal static void Method04135(CloudRegionCode cloudRegionCode11)
	{
		if (cloudRegionCode11 == CloudRegionCode.jp)
		{
			Class236.Method01283("Call to Appodeal.setMrecCallbacks on not supported platform");
		}
		else
		{
			Class236.Method01290("Hs4=", cloudRegionCode11.ToString());
		}
	}

	public static void Method04136()
	{
		if (!flag325)
		{
			flag325 = true;
			VlbsSupport.StartBackgroundCalls(Method04134, 100, string.Empty);
		}
	}

	protected void FixedUpdate()
	{
		if (Class033.class378_1 == null)
		{
			UnityEngine.Debug.LogError("NetworkPeer broke!");
			return;
		}
		bool flag = true;
		byteValue108 = 1;
		while (Class033.Method01115() && flag && byteValue108 <= 5)
		{
			flag = Class033.class378_1.DispatchIncomingCommands();
			byteValue108++;
		}
	}

	internal static void Method04137(CloudRegionCode cloudRegionCode12)
	{
		if (cloudRegionCode12 == CloudRegionCode.none)
		{
			Class236.Method01283("Region");
		}
		else
		{
			Class236.Method01290("Region", cloudRegionCode12.ToString());
		}
	}

	protected void Method04138()
	{
		Class033.class378_1.Method07351();
	}

	public static void Method04139()
	{
		flag325 = false;
	}

	protected internal static void Method04140()
	{
		Class033.Method01152();
	}

	protected void OnCreatedRoom()
	{
		Class033.class378_1.Method07368(Class174.Method03545(), false);
	}

	internal static CloudRegionCode Method04142()
	{
		string text = Class236.Method00133("Region", string.Empty);
		if (!string.IsNullOrEmpty(text))
		{
			return Class022.Method00729(text);
		}
		return CloudRegionCode.none;
	}

	protected void Awake()
	{
		if (monoBehaviour205_2 != null && monoBehaviour205_2 != this && monoBehaviour205_2.gameObject != null)
		{
			UnityEngine.Object.DestroyImmediate(monoBehaviour205_2.gameObject);
		}
		monoBehaviour205_2 = this;
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		number411 = 1000 / Class033.Method01111();
		number412 = 1000 / Class033.Method01113();
		Method04136();
	}

	protected void Method04143()
	{
		flag326 = false;
		Method04139();
		Class033.Method01152();
	}

	protected void OnApplicationPause(bool flag1016)
	{
		if (Class033.number89 > 0.1f)
		{
			if (stopwatch3 == null)
			{
				stopwatch3 = new Stopwatch();
			}
			stopwatch3.Reset();
			if (flag1016)
			{
				stopwatch3.Start();
			}
			else
			{
				stopwatch3.Stop();
			}
		}
	}
}
