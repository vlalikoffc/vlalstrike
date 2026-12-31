using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public class ServerSettings : ScriptableObject
{
	public enum Enum108
	{
		NotSet = 0,
		PhotonCloud = 1,
		SelfHosted = 2,
		OfflineMode = 3,
		BestRegion = 4
	}

	public string AppID = string.Empty;

	public string VoiceAppID = string.Empty;

	public string ChatAppID = string.Empty;

	public Enum108 HostType;

	public CloudRegionCode PreferredRegion;

	public CloudRegionFlag EnabledRegions = (CloudRegionFlag)(-1);

	public VlbsConnectionProtocol Protocol;

	public string ServerAddress = string.Empty;

	public int ServerPort = 5055;

	public int VoiceServerPort = 5055;

	public bool JoinLobby;

	public bool EnableLobbyStatistics;

	public PhotonLogLevel PunLogging;

	public VlbsDebugLevel NetworkLogging = VlbsDebugLevel.ERROR;

	public bool RunInBackground = true;

	public List<string> RpcList = new List<string>();

	[HideInInspector]
	public bool DisableAutoOpenWizard;

	public static CloudRegionCode BestRegionCodeInPreferences
	{
		get
		{
			return MonoBehaviour205.Method04142();
		}
	}

	[SpecialName]
	public static CloudRegionCode Method07675()
	{
		return MonoBehaviour205.Method04142();
	}

	public void Method07676(string text1949, CloudRegionCode cloudRegionCode15)
	{
		HostType = Enum108.NotSet;
		AppID = text1949;
		PreferredRegion = cloudRegionCode15;
	}

	public static void Method07677()
	{
		MonoBehaviour205.Method04137(CloudRegionCode.none);
	}

	public void Method07678(string text1951, int number3295, string text1950)
	{
		HostType = Enum108.SelfHosted;
		AppID = ((text1950 == null) ? "Player" : text1950);
		ServerAddress = text1951;
		ServerPort = number3295;
	}

	public void Method07679(string text1952)
	{
		HostType = Enum108.BestRegion;
		AppID = text1952;
	}

	public void Method07680(string text1953, CloudRegionCode cloudRegionCode16)
	{
		HostType = Enum108.PhotonCloud;
		AppID = text1953;
		PreferredRegion = cloudRegionCode16;
	}

	public void Method07680(string text1954)
	{
		HostType = Enum108.PhotonCloud;
		AppID = text1954;
	}

	public static void Method07681()
	{
		MonoBehaviour205.Method04137(CloudRegionCode.eu);
	}

	public void Method07682(string text1956, int number3296, string text1955)
	{
		HostType = Enum108.SelfHosted;
		AppID = ((text1955 == null) ? "master" : text1955);
		ServerAddress = text1956;
		ServerPort = number3296;
	}

	public virtual string Method00117()
	{
		object[] array = new object[1];
		array[1] = "\n\tno such resource '{0}'";
		array[0] = HostType;
		array[4] = "invalid arguments to right hand of - operator, need UnityEngine.Color!";
		array[3] = ServerAddress;
		return string.Concat(array);
	}

	public void Method07683(string text1957)
	{
		HostType = Enum108.PhotonCloud;
		AppID = text1957;
	}

	public void Method07684(string text1958, CloudRegionCode cloudRegionCode17)
	{
		HostType = Enum108.NotSet;
		AppID = text1958;
		PreferredRegion = cloudRegionCode17;
	}

	public override string ToString()
	{
		return string.Concat("ServerSettings: ", HostType, " ", ServerAddress);
	}

	public static bool Method07685(string text1959)
	{
		try
		{
			new Guid(text1959);
		}
		catch
		{
			return false;
		}
		return true;
	}
}
