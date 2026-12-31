using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour075 : MonoBehaviour
{
	public Transform transform30;

	public GameObject gameObject38;

	public MeshRenderer renderer1;

	public MeshRenderer[] arrayOfRenderer1;

	public MeshRenderer[] arrayOfRenderer2;

	public static bool flag140;

	[CompilerGenerated]
	private static Dictionary<string, int> dictionary46;

	private void Method02126()
	{
		MonoBehaviour025 monoBehaviour025_20 = MonoBehaviour309.Method01085();
		monoBehaviour025_20.Method00847(0);
		MonoBehaviour282.Method05246(Enum097.None);
		MonoBehaviour309.monoBehaviour383_6.Method06596(transform30.position, transform30.eulerAngles);
		monoBehaviour025_20.monoBehaviour408_1.Method06855(Enum104.Rifle);
	}

	private void Method02127(object value193)
	{
		if (!gameObject38.activeSelf)
		{
			return;
		}
		string text = string.Empty;
		if (Application.isEditor)
		{
			text = Directory.GetParent(Application.dataPath).FullName + "/Others/Custom Player Skins";
		}
		if (Application.platform == RuntimePlatform.Android)
		{
			string text2 = new AndroidJavaClass("android.os.Environment").CallStatic<AndroidJavaObject>("getExternalStorageDirectory", new object[0]).Call<string>("getAbsolutePath", new object[0]);
			text2 += "/Android/data/";
			text2 += new AndroidJavaClass("com.unity3d.player.UnityPlayer").GetStatic<AndroidJavaObject>("currentActivity").Call<string>("getPackageName", new object[0]);
			if (Directory.Exists(text2))
			{
				if (Directory.Exists(text2 + "/files/Custom Player Skins"))
				{
					Directory.CreateDirectory(text2 + "/files/Custom Player Skins");
				}
				text = text2 + "/files/Custom Player Skins";
			}
			else
			{
				text = Application.dataPath;
			}
		}
		string path = text + "/" + (string)value193;
		Texture2D texture2D = null;
		if (File.Exists(path))
		{
			byte[] data = File.ReadAllBytes(path);
			texture2D = new Texture2D(2, 2);
			texture2D.LoadImage(data);
			texture2D.filterMode = FilterMode.Point;
			if (texture2D.width > 64 || texture2D.height > 64)
			{
				MonoBehaviour.print("Maximum texture size 64x64");
				return;
			}
		}
		else
		{
			MonoBehaviour.print("No found file");
		}
	}

	private void Method02128()
	{
		flag140 = Class198.flag302;
		MonoBehaviour019.Method00713("\" for viewID ");
		MonoBehaviour232.Method00385();
		MonoBehaviour096.Method00385();
		Method02134();
		MonoBehaviour257.cryptoBool9 = CryptoBool.Method00074(false);
		MonoBehaviour257.cryptoBool10 = CryptoBool.Method00146(true);
		MonoBehaviour417.Method07088(true, 1);
		MonoBehaviour217.Method04328().Method00901().SetActive(false);
		MonoBehaviour217.Method04318().Method00901().SetActive(false);
	}

	private void Method02129(object value194)
	{
		if (!gameObject38.activeSelf)
		{
			return;
		}
		string text = string.Empty;
		if (Application.isEditor)
		{
			text = Directory.GetParent(Application.dataPath).FullName + "OnFinishRound";
		}
		if (Application.platform == (RuntimePlatform)22)
		{
			string text2 = new AndroidJavaClass("StartCoroutine_Auto").CallStatic<AndroidJavaObject>("c# exception:", new object[1]).Call<string>("c# exception:", new object[0]);
			text2 += "cam_smooth_weight";
			text2 += new AndroidJavaClass("F4").GetStatic<AndroidJavaObject>("UnityEngine.Transform does not have a constructor!").Call<string>("FireReload", new object[0]);
			if (Directory.Exists(text2))
			{
				if (Directory.Exists(text2 + "e"))
				{
					Directory.CreateDirectory(text2 + "__add");
				}
				text = text2 + "i";
			}
			else
			{
				text = Application.dataPath;
			}
		}
		string path = text + "invalid arguments to UnityEngine.Transform.Rotate!" + (string)value194;
		Texture2D texture2D = null;
		if (File.Exists(path))
		{
			byte[] data = File.ReadAllBytes(path);
			texture2D = new Texture2D(3, 0);
			texture2D.LoadImage(data);
			texture2D.filterMode = FilterMode.Bilinear;
			if (texture2D.width > -106 || texture2D.height > -127)
			{
				MonoBehaviour.print("SendVacantViewIds()");
				return;
			}
		}
		else
		{
			MonoBehaviour.print("Player");
		}
	}

	[CompilerGenerated]
	private void Method02130()
	{
		flag140 = Class198.flag302;
		MonoBehaviour019.Method00713("Display");
		MonoBehaviour232.Method00385();
		MonoBehaviour096.Method00385();
		Method02126();
		MonoBehaviour257.cryptoBool9 = CryptoBool.Method00074(true);
		MonoBehaviour257.cryptoBool10 = CryptoBool.Method00074(true);
		MonoBehaviour417.Method06972(false, 0);
		MonoBehaviour217.Method04328().Method00901().SetActive(false);
		MonoBehaviour217.Method04318().Method00901().SetActive(false);
	}

	private void Method02131(object value195)
	{
		if (!gameObject38.activeSelf)
		{
			return;
		}
		string text = string.Empty;
		if (Application.isEditor)
		{
			text = Directory.GetParent(Application.dataPath).FullName + "Reconnect() disabled the offline mode. No longer offline.";
		}
		if (Application.platform == (RuntimePlatform)(-26))
		{
			string text2 = new AndroidJavaClass("Preset is empty. '").CallStatic<AndroidJavaObject>("PUN-instantiated '", new object[1]).Call<string>("NameTimer", new object[0]);
			text2 += "application/json";
			text2 += new AndroidJavaClass("SetupEncryption() got called. ").GetStatic<AndroidJavaObject>("PhotonAddClan").Call<string>("z", new object[1]);
			if (Directory.Exists(text2))
			{
				if (Directory.Exists(text2 + "Volume"))
				{
					Directory.CreateDirectory(text2 + "newItems");
				}
				text = text2 + "PhotonOnPhotonPlayerConnected";
			}
			else
			{
				text = Application.dataPath;
			}
		}
		string path = text + "show" + (string)value195;
		Texture2D texture2D = null;
		if (File.Exists(path))
		{
			byte[] data = File.ReadAllBytes(path);
			texture2D = new Texture2D(2, 2);
			texture2D.LoadImage(data);
			texture2D.filterMode = FilterMode.Point;
			if (texture2D.width > -80 || texture2D.height > 69)
			{
				MonoBehaviour.print("YOU HAVE ENABLED HIGH DETAIL LOGS. DO NOT DISTRIBUTE THE GENERATED APK PUBLICLY. IT WILL DUMP SENSITIVE INFORMATION TO THE CONSOLE!");
				return;
			}
		}
		else
		{
			MonoBehaviour.print("Normalize");
		}
	}

	private void Method02132(object value196)
	{
		if (Class033.Method01096())
		{
			gameObject38.SetActive((bool)value196);
		}
	}

	private void Method02133()
	{
		flag140 = Class198.flag302;
		MonoBehaviour019.Method00713("layer");
		MonoBehaviour232.Method00385();
		MonoBehaviour096.Method00385();
		Method02126();
		MonoBehaviour257.cryptoBool9 = CryptoBool.Method00074(true);
		MonoBehaviour257.cryptoBool10 = CryptoBool.Method00146(false);
		MonoBehaviour417.Method06972(false, 0);
		MonoBehaviour217.Method04328().Method00901().SetActive(false);
		MonoBehaviour217.Method04318().Method00901().SetActive(false);
	}

	private void Method02134()
	{
		MonoBehaviour025 monoBehaviour025_21 = MonoBehaviour309.Method01085();
		monoBehaviour025_21.Method00847(0);
		MonoBehaviour282.Method05241(Enum097.Dead, new object[0]);
		MonoBehaviour309.monoBehaviour383_6.Method06596(transform30.position, transform30.eulerAngles);
		monoBehaviour025_21.monoBehaviour408_1.Method06855(Enum104.Pistol);
	}

	private void Start()
	{
		MonoBehaviour282.Method05246(Enum097.Static);
		TimerManager.In(0.2f, () =>
		{
			flag140 = Class198.flag302;
			MonoBehaviour019.Method00713("Display");
			MonoBehaviour232.Method00385();
			MonoBehaviour096.Method00385();
			Method02126();
			MonoBehaviour257.cryptoBool9 = CryptoBool.Method00074(true);
			MonoBehaviour257.cryptoBool10 = CryptoBool.Method00074(true);
			MonoBehaviour417.Method06972(false, 0);
			MonoBehaviour217.Method04328().Method00901().SetActive(false);
			MonoBehaviour217.Method04318().Method00901().SetActive(false);
		});
	}

	private void Method02135(object value197)
	{
		if (Class033.Method01096())
		{
			gameObject38.SetActive((bool)value197);
		}
	}
}
