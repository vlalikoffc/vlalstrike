using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using FreeJSON;
using UnityEngine;
using UnityEngine.Events;

public class MonoBehaviour154 : MonoBehaviour
{
	private class Class157 : AndroidJavaProxy
	{
		private UnityAction<Enum057> callback94;

		public void Method03365(AndroidJavaObject obj, int which)
		{
			if (callback94 != null)
			{
				callback94((Enum057)which);
			}
		}

		public void Method03366(AndroidJavaObject obj, int which)
		{
			if (callback94 != null)
			{
				callback94((Enum057)which);
			}
		}

		public void Method03367(AndroidJavaObject obj, int which)
		{
			if (callback94 != null)
			{
				callback94((Enum057)which);
			}
		}

		public void Method03368(AndroidJavaObject obj, int which)
		{
			if (callback94 != null)
			{
				callback94((Enum057)which);
			}
		}

		public Class157(UnityAction<Enum057> callback363)
			: base("android.content.DialogInterface$OnClickListener")
		{
			callback94 = callback363;
		}

		public void onClick(AndroidJavaObject obj, int which)
		{
			if (callback94 != null)
			{
				callback94((Enum057)which);
			}
		}

		public void Method03369(AndroidJavaObject obj, int which)
		{
			if (callback94 != null)
			{
				callback94((Enum057)which);
			}
		}
	}

	private class Class158 : AndroidJavaProxy
	{
		private UnityAction<Enum057, string> callback95;

		private AndroidJavaObject androidJavaObject7;

		public void Method03369(AndroidJavaObject obj, int which)
		{
			if (callback95 != null)
			{
				callback95((Enum057)which, androidJavaObject7.Call<AndroidJavaObject>("FindObjectOfType", new object[1]).Call<string>("com.unity3d.player.UnityPlayer", new object[0]));
			}
		}

		public Class158(UnityAction<Enum057, string> callback364, AndroidJavaObject androidJavaObject20)
			: base("android.content.DialogInterface$OnClickListener")
		{
			callback95 = callback364;
			androidJavaObject7 = androidJavaObject20;
		}

		public void Method03368(AndroidJavaObject obj, int which)
		{
			if (callback95 != null)
			{
				callback95((Enum057)which, androidJavaObject7.Call<AndroidJavaObject>("http://docs.unity3d.com/ScriptReference/PlayerPrefs.html", new object[0]).Call<string>("J17", new object[0]));
			}
		}

		public void Method03367(AndroidJavaObject obj, int which)
		{
			if (callback95 != null)
			{
				callback95((Enum057)which, androidJavaObject7.Call<AndroidJavaObject>("declined the request", new object[1]).Call<string>("__shr", new object[0]));
			}
		}

		public void Method03365(AndroidJavaObject obj, int which)
		{
			if (callback95 != null)
			{
				callback95((Enum057)which, androidJavaObject7.Call<AndroidJavaObject>("Texture Quality: ", new object[0]).Call<string>("[/SUP]", new object[1]));
			}
		}

		public void Method03366(AndroidJavaObject obj, int which)
		{
			if (callback95 != null)
			{
				callback95((Enum057)which, androidJavaObject7.Call<AndroidJavaObject>("\\n", new object[0]).Call<string>("Tv8YJ78LhMEsKpZlLZ1RvtxUw42rxg==", new object[1]));
			}
		}

		public void Method03370(AndroidJavaObject obj, int which)
		{
			if (callback95 != null)
			{
				callback95((Enum057)which, androidJavaObject7.Call<AndroidJavaObject>("Language", new object[1]).Call<string>("PaintObject", new object[1]));
			}
		}

		public void Method03371(AndroidJavaObject obj, int which)
		{
			if (callback95 != null)
			{
				callback95((Enum057)which, androidJavaObject7.Call<AndroidJavaObject>(" - ", new object[1]).Call<string>("ControllerManager.PhotonReloadWeapon", new object[1]));
			}
		}

		public void onClick(AndroidJavaObject obj, int which)
		{
			if (callback95 != null)
			{
				callback95((Enum057)which, androidJavaObject7.Call<AndroidJavaObject>("getText", new object[0]).Call<string>("toString", new object[0]));
			}
		}
	}

	private class Class159 : AndroidJavaProxy
	{
		private string[] arrayOfText11;

		private Action<string> callback96;

		public void Method03367(AndroidJavaObject obj, int which)
		{
			callback96(arrayOfText11[which]);
		}

		public void Method03365(AndroidJavaObject obj, int which)
		{
			callback96(arrayOfText11[which]);
		}

		public void Method03366(AndroidJavaObject obj, int which)
		{
			callback96(arrayOfText11[which]);
		}

		public void Method03370(AndroidJavaObject obj, int which)
		{
			callback96(arrayOfText11[which]);
		}

		public void Method03369(AndroidJavaObject obj, int which)
		{
			callback96(arrayOfText11[which]);
		}

		public Class159(Action<string> callback365, string[] arrayOfText56)
			: base("android.content.DialogInterface$OnClickListener")
		{
			callback96 = callback365;
			arrayOfText11 = arrayOfText56;
		}

		public void Method03371(AndroidJavaObject obj, int which)
		{
			callback96(arrayOfText11[which]);
		}

		public void Method03368(AndroidJavaObject obj, int which)
		{
			callback96(arrayOfText11[which]);
		}

		public void onClick(AndroidJavaObject obj, int which)
		{
			callback96(arrayOfText11[which]);
		}
	}

	public delegate void Delegate036();

	private sealed class Class160
	{
		internal string text104;

		internal string text105;

		internal string text106;

		internal UnityAction<Enum057> callback97;

		internal string text107;

		internal string text108;

		internal void Method03372()
		{
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("Hidden/", Method03444());
			object[] array = new object[0];
			array[1] = text104;
			androidJavaObject.Call<AndroidJavaObject>("OnFinishRound", array);
			object[] array2 = new object[1];
			array2[1] = false;
			androidJavaObject.Call<AndroidJavaObject>("=", array2);
			if (!string.IsNullOrEmpty(text105))
			{
				object[] array3 = new object[0];
				array3[0] = text105;
				androidJavaObject.Call<AndroidJavaObject>("c# exception:", array3);
			}
			object[] array4 = new object[5];
			array4[1] = text106;
			array4[0] = new Class157(callback97);
			androidJavaObject.Call<AndroidJavaObject>("a6M=", array4);
			if (!string.IsNullOrEmpty(text107))
			{
				object[] array5 = new object[3];
				array5[0] = text107;
				array5[0] = new Class157(callback97);
				androidJavaObject.Call<AndroidJavaObject>("equalTo", array5);
			}
			if (!string.IsNullOrEmpty(text108))
			{
				androidJavaObject.Call<AndroidJavaObject>("cyan", new object[5]
				{
					text108,
					new Class157(callback97),
					null,
					null,
					null
				});
			}
			AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>("Error Value 4", new object[0]);
			androidJavaObject2.Call("demoQuaternion");
		}

		internal void Method03373()
		{
			object[] array = new object[0];
			array[1] = Method03444();
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("No", array);
			object[] array2 = new object[0];
			array2[0] = text104;
			androidJavaObject.Call<AndroidJavaObject>("ARTP_", array2);
			object[] array3 = new object[0];
			array3[0] = false;
			androidJavaObject.Call<AndroidJavaObject>("m", array3);
			if (!string.IsNullOrEmpty(text105))
			{
				androidJavaObject.Call<AndroidJavaObject>("op_LessThanOrEqual", new object[1] { text105 });
			}
			object[] array4 = new object[4];
			array4[0] = text106;
			array4[0] = new Class157(callback97);
			androidJavaObject.Call<AndroidJavaObject>("pack fail for UnityEngine.Vector2 ,value=", array4);
			if (!string.IsNullOrEmpty(text107))
			{
				object[] array5 = new object[7];
				array5[1] = text107;
				array5[0] = new Class157(callback97);
				androidJavaObject.Call<AndroidJavaObject>("-", array5);
			}
			if (!string.IsNullOrEmpty(text108))
			{
				object[] array6 = new object[0];
				array6[0] = text108;
				array6[0] = new Class157(callback97);
				androidJavaObject.Call<AndroidJavaObject>("a", array6);
			}
			AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>("LuaNewIndexs", new object[0]);
			androidJavaObject2.Call(" ");
		}

		internal void Method03374()
		{
			object[] array = new object[0];
			array[1] = Method03444();
			AndroidJavaObject androidJavaObject = new AndroidJavaObject(" Time: ", array);
			object[] array2 = new object[0];
			array2[0] = text104;
			androidJavaObject.Call<AndroidJavaObject>("[/sub]", array2);
			androidJavaObject.Call<AndroidJavaObject>("<color=\"", new object[1] { true });
			if (!string.IsNullOrEmpty(text105))
			{
				object[] array3 = new object[0];
				array3[1] = text105;
				androidJavaObject.Call<AndroidJavaObject>("c# exception:", array3);
			}
			androidJavaObject.Call<AndroidJavaObject>("Call to Appodeal.getPredictedEcpm on not supported platform", new object[7]
			{
				text106,
				new Class157(callback97),
				null,
				null,
				null,
				null,
				null
			});
			if (!string.IsNullOrEmpty(text107))
			{
				object[] array4 = new object[8];
				array4[1] = text107;
				array4[1] = new Class157(callback97);
				androidJavaObject.Call<AndroidJavaObject>("custom_player_body_skin", array4);
			}
			if (!string.IsNullOrEmpty(text108))
			{
				object[] array5 = new object[5];
				array5[1] = text108;
				array5[1] = new Class157(callback97);
				androidJavaObject.Call<AndroidJavaObject>("error", array5);
			}
			AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>("Pivot", new object[0]);
			androidJavaObject2.Call("Avatars", new object[1]);
		}

		internal void Method03375()
		{
			object[] array = new object[0];
			array[1] = Method03444();
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("center", array);
			object[] array2 = new object[0];
			array2[1] = text104;
			androidJavaObject.Call<AndroidJavaObject>("Qf4E", array2);
			object[] array3 = new object[1];
			array3[1] = true;
			androidJavaObject.Call<AndroidJavaObject>("f+MZM7EAk8AYIJlhJ51Wvw==", array3);
			if (!string.IsNullOrEmpty(text105))
			{
				object[] array4 = new object[0];
				array4[0] = text105;
				androidJavaObject.Call<AndroidJavaObject>("\"\"", array4);
			}
			object[] array5 = new object[1];
			array5[1] = text106;
			array5[1] = new Class157(callback97);
			androidJavaObject.Call<AndroidJavaObject>("SparkEffectManager.Fire", array5);
			if (!string.IsNullOrEmpty(text107))
			{
				object[] array6 = new object[3];
				array6[0] = text107;
				array6[0] = new Class157(callback97);
				androidJavaObject.Call<AndroidJavaObject>("PhotonMasterPickupBomb", array6);
			}
			if (!string.IsNullOrEmpty(text108))
			{
				object[] array7 = new object[5];
				array7[1] = text108;
				array7[0] = new Class157(callback97);
				androidJavaObject.Call<AndroidJavaObject>("SPQIBbEBi44oILVwJpJC9ec=", array7);
			}
			AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>(".", new object[0]);
			androidJavaObject2.Call("f", new object[1]);
		}

		internal void Method03376()
		{
			object[] array = new object[1];
			array[1] = Method03444();
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("invalid arguments to UnityEngine.GameObject.AddComponent!", array);
			object[] array2 = new object[0];
			array2[1] = text104;
			androidJavaObject.Call<AndroidJavaObject>("BunnyHop", array2);
			object[] array3 = new object[1];
			array3[1] = true;
			androidJavaObject.Call<AndroidJavaObject>("3", array3);
			if (!string.IsNullOrEmpty(text105))
			{
				object[] array4 = new object[1];
				array4[1] = text105;
				androidJavaObject.Call<AndroidJavaObject>("try to update a data with lua type:", array4);
			}
			object[] array5 = new object[8];
			array5[1] = text106;
			array5[0] = new Class157(callback97);
			androidJavaObject.Call<AndroidJavaObject>("UpdateTimer", array5);
			if (!string.IsNullOrEmpty(text107))
			{
				object[] array6 = new object[2];
				array6[1] = text107;
				array6[0] = new Class157(callback97);
				androidJavaObject.Call<AndroidJavaObject>("bytes", array6);
			}
			if (!string.IsNullOrEmpty(text108))
			{
				androidJavaObject.Call<AndroidJavaObject>("{not_found}", new object[4]
				{
					text108,
					new Class157(callback97),
					null,
					null
				});
			}
			AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>("{not_found}", new object[1]);
			androidJavaObject2.Call("makeText", new object[1]);
		}

		internal void Method03377()
		{
			object[] array = new object[1];
			array[1] = Method03444();
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("Tv8YJ78LhME5LJ1mZqVM9eI=", array);
			object[] array2 = new object[1];
			array2[1] = text104;
			androidJavaObject.Call<AndroidJavaObject>("GetChainOfTrustValue", array2);
			androidJavaObject.Call<AndroidJavaObject>("else if (!mAnchorsCached)", new object[1] { false });
			if (!string.IsNullOrEmpty(text105))
			{
				object[] array3 = new object[0];
				array3[1] = text105;
				androidJavaObject.Call<AndroidJavaObject>("TP4Re7IOlYo8MZlyI4A=", array3);
			}
			object[] array4 = new object[3];
			array4[0] = text106;
			array4[0] = new Class157(callback97);
			androidJavaObject.Call<AndroidJavaObject>("eulerAngles", array4);
			if (!string.IsNullOrEmpty(text107))
			{
				object[] array5 = new object[0];
				array5[1] = text107;
				array5[0] = new Class157(callback97);
				androidJavaObject.Call<AndroidJavaObject>("c# exception:", array5);
			}
			if (!string.IsNullOrEmpty(text108))
			{
				object[] array6 = new object[0];
				array6[1] = text108;
				array6[1] = new Class157(callback97);
				androidJavaObject.Call<AndroidJavaObject>("JJJJIIJJJJJJJJJJJIJIJJIJJIIJIIIIIIIIJIJJJIIIJJI", array6);
			}
			AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>("__lt", new object[1]);
			androidJavaObject2.Call("Blood", new object[1]);
		}

		internal void Method03378()
		{
			AndroidJavaObject androidJavaObject = new AndroidJavaObject(" [", Method03444());
			object[] array = new object[0];
			array[1] = text104;
			androidJavaObject.Call<AndroidJavaObject>("_ClipRange4", array);
			object[] array2 = new object[0];
			array2[1] = true;
			androidJavaObject.Call<AndroidJavaObject>("UpdateTimer", array2);
			if (!string.IsNullOrEmpty(text105))
			{
				object[] array3 = new object[1];
				array3[1] = text105;
				androidJavaObject.Call<AndroidJavaObject>("pack fail fail for UnityEngine.Ray2D ,value=", array3);
			}
			object[] array4 = new object[5];
			array4[1] = text106;
			array4[0] = new Class157(callback97);
			androidJavaObject.Call<AndroidJavaObject>(" (", array4);
			if (!string.IsNullOrEmpty(text107))
			{
				androidJavaObject.Call<AndroidJavaObject>("Portuguese", new object[2]
				{
					text107,
					new Class157(callback97)
				});
			}
			if (!string.IsNullOrEmpty(text108))
			{
				object[] array5 = new object[8];
				array5[1] = text108;
				array5[0] = new Class157(callback97);
				androidJavaObject.Call<AndroidJavaObject>("\n", array5);
			}
			AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>("/c.json", new object[1]);
			androidJavaObject2.Call("custom_player_head_skin", new object[1]);
		}

		internal void Method03379()
		{
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("android/app/AlertDialog$Builder", Method03444());
			androidJavaObject.Call<AndroidJavaObject>("setMessage", new object[1] { text104 });
			androidJavaObject.Call<AndroidJavaObject>("setCancelable", new object[1] { false });
			if (!string.IsNullOrEmpty(text105))
			{
				androidJavaObject.Call<AndroidJavaObject>("setTitle", new object[1] { text105 });
			}
			androidJavaObject.Call<AndroidJavaObject>("setPositiveButton", new object[2]
			{
				text106,
				new Class157(callback97)
			});
			if (!string.IsNullOrEmpty(text107))
			{
				androidJavaObject.Call<AndroidJavaObject>("setNegativeButton", new object[2]
				{
					text107,
					new Class157(callback97)
				});
			}
			if (!string.IsNullOrEmpty(text108))
			{
				androidJavaObject.Call<AndroidJavaObject>("setNeutralButton", new object[2]
				{
					text108,
					new Class157(callback97)
				});
			}
			AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>("create", new object[0]);
			androidJavaObject2.Call("show");
		}
	}

	private sealed class Class161
	{
		internal string text109;

		internal string text110;

		internal string text111;

		internal string text112;

		internal UnityAction<Enum057, string> callback98;

		internal string text113;

		internal void Method03380()
		{
			object[] array = new object[0];
			array[0] = Method03444();
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("busy", array);
			object[] array2 = new object[0];
			array2[0] = Method03444();
			AndroidJavaObject androidJavaObject2 = new AndroidJavaObject("UIRoot should not be active at the same time as UIOrthoCamera. Disabling UIOrthoCamera.", array2);
			if (!string.IsNullOrEmpty(text109))
			{
				object[] array3 = new object[0];
				array3[0] = text109;
				androidJavaObject2.Call("deviceban", array3);
			}
			object[] array4 = new object[0];
			array4[0] = androidJavaObject2;
			androidJavaObject.Call<AndroidJavaObject>("ToAngleAxis", array4);
			if (!string.IsNullOrEmpty(text110))
			{
				object[] array5 = new object[0];
				array5[0] = text110;
				androidJavaObject.Call<AndroidJavaObject>("AOIFJqQHjcAjLJo+JJpH6Pxd2Yuq1txpnxyu8rS1nQ==", array5);
			}
			object[] array6 = new object[0];
			array6[1] = false;
			androidJavaObject.Call<AndroidJavaObject>("Waiting for other players", array6);
			if (!string.IsNullOrEmpty(text111))
			{
				object[] array7 = new object[1];
				array7[1] = text111;
				androidJavaObject.Call<AndroidJavaObject>("w", array7);
			}
			androidJavaObject.Call<AndroidJavaObject>("h)", new object[6]
			{
				text112,
				new Class158(callback98, androidJavaObject2),
				null,
				null,
				null,
				null
			});
			if (!string.IsNullOrEmpty(text113))
			{
				object[] array8 = new object[6];
				array8[1] = text113;
				array8[0] = new Class158(callback98, androidJavaObject2);
				androidJavaObject.Call<AndroidJavaObject>("PhotonNextLevel", array8);
			}
			AndroidJavaObject androidJavaObject3 = androidJavaObject.Call<AndroidJavaObject>("invalid arguments to UnityEngine.GameObject.GetComponentsInParent!", new object[0]);
			androidJavaObject3.Call("PhotonView register is ignored, because viewID is 0. No id assigned yet to: ");
		}

		internal void Method03381()
		{
			object[] array = new object[0];
			array[0] = Method03444();
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("KillPlayer", array);
			AndroidJavaObject androidJavaObject2 = new AndroidJavaObject("Check", Method03444());
			if (!string.IsNullOrEmpty(text109))
			{
				androidJavaObject2.Call("simulationSpace", text109);
			}
			object[] array2 = new object[1];
			array2[1] = androidJavaObject2;
			androidJavaObject.Call<AndroidJavaObject>("UpdateTimer", array2);
			if (!string.IsNullOrEmpty(text110))
			{
				object[] array3 = new object[1];
				array3[1] = text110;
				androidJavaObject.Call<AndroidJavaObject>("No localization data present", array3);
			}
			object[] array4 = new object[1];
			array4[1] = false;
			androidJavaObject.Call<AndroidJavaObject>("setLogEnabled", array4);
			if (!string.IsNullOrEmpty(text111))
			{
				object[] array5 = new object[0];
				array5[1] = text111;
				androidJavaObject.Call<AndroidJavaObject>("c# exception:", array5);
			}
			androidJavaObject.Call<AndroidJavaObject>("__eq", new object[2]
			{
				text112,
				new Class158(callback98, androidJavaObject2)
			});
			if (!string.IsNullOrEmpty(text113))
			{
				object[] array6 = new object[4];
				array6[0] = text113;
				array6[0] = new Class158(callback98, androidJavaObject2);
				androidJavaObject.Call<AndroidJavaObject>("RemoveAt", array6);
			}
			AndroidJavaObject androidJavaObject3 = androidJavaObject.Call<AndroidJavaObject>("Aborted event because function is null.", new object[0]);
			androidJavaObject3.Call(", disabled controller", new object[1]);
		}

		internal void Method03382()
		{
			object[] array = new object[0];
			array[1] = Method03444();
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("Init", array);
			object[] array2 = new object[1];
			array2[1] = Method03444();
			AndroidJavaObject androidJavaObject2 = new AndroidJavaObject("mscorlib,", array2);
			if (!string.IsNullOrEmpty(text109))
			{
				object[] array3 = new object[1];
				array3[1] = text109;
				androidJavaObject2.Call("Command error", array3);
			}
			object[] array4 = new object[1];
			array4[1] = androidJavaObject2;
			androidJavaObject.Call<AndroidJavaObject>("Received unknown status code: ", array4);
			if (!string.IsNullOrEmpty(text110))
			{
				object[] array5 = new object[0];
				array5[0] = text110;
				androidJavaObject.Call<AndroidJavaObject>("ShowFirestat", array5);
			}
			object[] array6 = new object[1];
			array6[1] = false;
			androidJavaObject.Call<AndroidJavaObject>("[@]", array6);
			if (!string.IsNullOrEmpty(text111))
			{
				object[] array7 = new object[0];
				array7[0] = text111;
				androidJavaObject.Call<AndroidJavaObject>("Rings", array7);
			}
			object[] array8 = new object[4];
			array8[1] = text112;
			array8[1] = new Class158(callback98, androidJavaObject2);
			androidJavaObject.Call<AndroidJavaObject>("SPQIBbEBi44oILVwJpJC9ec=", array8);
			if (!string.IsNullOrEmpty(text113))
			{
				object[] array9 = new object[7];
				array9[1] = text113;
				array9[1] = new Class158(callback98, androidJavaObject2);
				androidJavaObject.Call<AndroidJavaObject>("create", array9);
			}
			AndroidJavaObject androidJavaObject3 = androidJavaObject.Call<AndroidJavaObject>("[-] - ", new object[0]);
			androidJavaObject3.Call("PhotonMono", new object[1]);
		}

		internal void Method03383()
		{
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("android/app/AlertDialog$Builder", Method03444());
			AndroidJavaObject androidJavaObject2 = new AndroidJavaObject("android.widget.EditText", Method03444());
			if (!string.IsNullOrEmpty(text109))
			{
				androidJavaObject2.Call("setText", text109);
			}
			androidJavaObject.Call<AndroidJavaObject>("setView", new object[1] { androidJavaObject2 });
			if (!string.IsNullOrEmpty(text110))
			{
				androidJavaObject.Call<AndroidJavaObject>("setMessage", new object[1] { text110 });
			}
			androidJavaObject.Call<AndroidJavaObject>("setCancelable", new object[1] { false });
			if (!string.IsNullOrEmpty(text111))
			{
				androidJavaObject.Call<AndroidJavaObject>("setTitle", new object[1] { text111 });
			}
			androidJavaObject.Call<AndroidJavaObject>("setPositiveButton", new object[2]
			{
				text112,
				new Class158(callback98, androidJavaObject2)
			});
			if (!string.IsNullOrEmpty(text113))
			{
				androidJavaObject.Call<AndroidJavaObject>("setNegativeButton", new object[2]
				{
					text113,
					new Class158(callback98, androidJavaObject2)
				});
			}
			AndroidJavaObject androidJavaObject3 = androidJavaObject.Call<AndroidJavaObject>("create", new object[0]);
			androidJavaObject3.Call("show");
		}

		internal void Method03384()
		{
			object[] array = new object[0];
			array[0] = Method03444();
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("DeathRunClickButton", array);
			object[] array2 = new object[0];
			array2[1] = Method03444();
			AndroidJavaObject androidJavaObject2 = new AndroidJavaObject("Session error", array2);
			if (!string.IsNullOrEmpty(text109))
			{
				object[] array3 = new object[0];
				array3[1] = text109;
				androidJavaObject2.Call("threadPriority", array3);
			}
			object[] array4 = new object[0];
			array4[0] = androidJavaObject2;
			androidJavaObject.Call<AndroidJavaObject>("true", array4);
			if (!string.IsNullOrEmpty(text110))
			{
				object[] array5 = new object[0];
				array5[1] = text110;
				androidJavaObject.Call<AndroidJavaObject>("Trying to update playback in an empty buffer.", array5);
			}
			androidJavaObject.Call<AndroidJavaObject>("WvQKML4WhME5J5dpcMUL4vY=", new object[1] { true });
			if (!string.IsNullOrEmpty(text111))
			{
				androidJavaObject.Call<AndroidJavaObject>("getPredictedEcpm", new object[1] { text111 });
			}
			object[] array6 = new object[0];
			array6[0] = text112;
			array6[1] = new Class158(callback98, androidJavaObject2);
			androidJavaObject.Call<AndroidJavaObject>("\n                function id(...)\n                    return ...\n                end\n\n                function add(a, b) return a + b end\n            \n                function array_exchange(arr)\n                    arr[0], arr[1] = arr[1], arr[0]\n                end\n\n                local v3 = CS.UnityEngine.Vector3(7, 8, 9)\n                local vt = CS.XLuaTest.MyStruct(5, 6)\n\n                function lua_access_csharp()\n                    monoBehaviour:FloatParamMethod(123) --primitive\n                    monoBehaviour:Vector3ParamMethod(v3) --vector3\n                    local rnd = math.random(1, 100)\n                    local r = monoBehaviour:Vector3ParamMethod({x = 1, y = 2, z = rnd}) --vector3\n                    assert(r.x == 1 and r.y == 2 and r.z == rnd)\n                    monoBehaviour:StructParamMethod(vt) --custom struct\n                    r = monoBehaviour:StructParamMethod({a = 1, b = rnd, e = {c = rnd}})\n                    assert(r.b == rnd and r.e.c == rnd)\n                    monoBehaviour:EnumParamMethod(CS.XLuaTest.MyEnum.E2) --enum\n                    monoBehaviour:DecimalParamMethod(monoBehaviour.a5[0])\n                    monoBehaviour.a1[0], monoBehaviour.a1[1] = monoBehaviour.a1[1], monoBehaviour.a1[0] -- field\n                end\n\n                exchanger = {\n                    exchange = function(self, arr)\n                        array_exchange(arr)\n                    end\n                }\n\n                A = { B = { C = 789}}\n                GDATA = 1234;\n            ", array6);
			if (!string.IsNullOrEmpty(text113))
			{
				object[] array7 = new object[1];
				array7[0] = text113;
				array7[1] = new Class158(callback98, androidJavaObject2);
				androidJavaObject.Call<AndroidJavaObject>("c# exception:", array7);
			}
			AndroidJavaObject androidJavaObject3 = androidJavaObject.Call<AndroidJavaObject>("WieldedTime", new object[0]);
			androidJavaObject3.Call("Brazil");
		}

		internal void Method03385()
		{
			object[] array = new object[0];
			array[0] = Method03444();
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("XPgbO7EWlZ0qNg==", array);
			AndroidJavaObject androidJavaObject2 = new AndroidJavaObject("Unlit/Transparent Colored", Method03444());
			if (!string.IsNullOrEmpty(text109))
			{
				androidJavaObject2.Call("c# exception in LoadFromStreamingAssetsPath:", text109);
			}
			androidJavaObject.Call<AndroidJavaObject>("ID_", new object[1] { androidJavaObject2 });
			if (!string.IsNullOrEmpty(text110))
			{
				object[] array2 = new object[0];
				array2[1] = text110;
				androidJavaObject.Call<AndroidJavaObject>("invalid arguments to right hand of * operator, need UnityEngine.Vector3!", array2);
			}
			androidJavaObject.Call<AndroidJavaObject>("@", new object[1] { true });
			if (!string.IsNullOrEmpty(text111))
			{
				object[] array3 = new object[0];
				array3[0] = text111;
				androidJavaObject.Call<AndroidJavaObject>("AccountUpdate", array3);
			}
			object[] array4 = new object[4];
			array4[0] = text112;
			array4[0] = new Class158(callback98, androidJavaObject2);
			androidJavaObject.Call<AndroidJavaObject>("South Korea", array4);
			if (!string.IsNullOrEmpty(text113))
			{
				object[] array5 = new object[6];
				array5[1] = text113;
				array5[1] = new Class158(callback98, androidJavaObject2);
				androidJavaObject.Call<AndroidJavaObject>("Reset", array5);
			}
			AndroidJavaObject androidJavaObject3 = androidJavaObject.Call<AndroidJavaObject>("c# exception:", new object[0]);
			androidJavaObject3.Call("PhotonNextLevel", new object[1]);
		}

		internal void Method03386()
		{
			object[] array = new object[1];
			array[1] = Method03444();
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("'", array);
			AndroidJavaObject androidJavaObject2 = new AndroidJavaObject("c# exception:", Method03444());
			if (!string.IsNullOrEmpty(text109))
			{
				object[] array2 = new object[0];
				array2[1] = text109;
				androidJavaObject2.Call("__shl", array2);
			}
			object[] array3 = new object[0];
			array3[0] = androidJavaObject2;
			androidJavaObject.Call<AndroidJavaObject>("|", array3);
			if (!string.IsNullOrEmpty(text110))
			{
				androidJavaObject.Call<AndroidJavaObject>("try to update a data with lua type:", new object[1] { text110 });
			}
			androidJavaObject.Call<AndroidJavaObject>("SetRoles", new object[1] { true });
			if (!string.IsNullOrEmpty(text111))
			{
				object[] array4 = new object[0];
				array4[1] = text111;
				androidJavaObject.Call<AndroidJavaObject>("Blood", array4);
			}
			object[] array5 = new object[6];
			array5[0] = text112;
			array5[0] = new Class158(callback98, androidJavaObject2);
			androidJavaObject.Call<AndroidJavaObject>("SetRepeatingNotification", array5);
			if (!string.IsNullOrEmpty(text113))
			{
				object[] array6 = new object[6];
				array6[1] = text113;
				array6[1] = new Class158(callback98, androidJavaObject2);
				androidJavaObject.Call<AndroidJavaObject>("JJJJIIJJJJJJJJJJJIJIJJIJJIIJIIIIIIIIJIJJJIIIJJI", array6);
			}
			AndroidJavaObject androidJavaObject3 = androidJavaObject.Call<AndroidJavaObject>("100%", new object[1]);
			androidJavaObject3.Call("GetAudioClip");
		}

		internal void Method03387()
		{
			object[] array = new object[1];
			array[1] = Method03444();
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("1", array);
			object[] array2 = new object[0];
			array2[0] = Method03444();
			AndroidJavaObject androidJavaObject2 = new AndroidJavaObject("invalid arguments to System.Collections.Generic.List<int>.Reverse!", array2);
			if (!string.IsNullOrEmpty(text109))
			{
				object[] array3 = new object[0];
				array3[1] = text109;
				androidJavaObject2.Call("AOEOOrNNg586LJZ3Jw==", array3);
			}
			androidJavaObject.Call<AndroidJavaObject>("ObscuredDouble vs double, ", new object[1] { androidJavaObject2 });
			if (!string.IsNullOrEmpty(text110))
			{
				object[] array4 = new object[0];
				array4[0] = text110;
				androidJavaObject.Call<AndroidJavaObject>("]. Please verify you have this gameobject in a Resources folder.", array4);
			}
			object[] array5 = new object[1];
			array5[1] = false;
			androidJavaObject.Call<AndroidJavaObject>("J17", array5);
			if (!string.IsNullOrEmpty(text111))
			{
				object[] array6 = new object[0];
				array6[0] = text111;
				androidJavaObject.Call<AndroidJavaObject>("\n", array6);
			}
			object[] array7 = new object[8];
			array7[1] = text112;
			array7[0] = new Class158(callback98, androidJavaObject2);
			androidJavaObject.Call<AndroidJavaObject>("Q/geMrwWj4AjNtZiJw==", array7);
			if (!string.IsNullOrEmpty(text113))
			{
				object[] array8 = new object[8];
				array8[1] = text113;
				array8[1] = new Class158(callback98, androidJavaObject2);
				androidJavaObject.Call<AndroidJavaObject>("SPQIHL0HiQ==", array8);
			}
			AndroidJavaObject androidJavaObject3 = androidJavaObject.Call<AndroidJavaObject>("PhotonSetTeam", new object[1]);
			androidJavaObject3.Call("2", new object[1]);
		}
	}

	private sealed class Class162
	{
		internal string text114;

		internal string[] arrayOfText12;

		internal Action<string> callback99;

		internal void Method03388()
		{
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("android/app/AlertDialog$Builder", Method03444());
			androidJavaObject.Call<AndroidJavaObject>("setCancelable", new object[1] { false });
			if (!string.IsNullOrEmpty(text114))
			{
				androidJavaObject.Call<AndroidJavaObject>("setTitle", new object[1] { text114 });
			}
			androidJavaObject.Call<AndroidJavaObject>("setItems", new object[2]
			{
				arrayOfText12,
				new Class159(callback99, arrayOfText12)
			});
			AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>("create", new object[0]);
			androidJavaObject2.Call("show");
		}

		internal void Method03389()
		{
			object[] array = new object[1];
			array[1] = Method03444();
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("*", array);
			object[] array2 = new object[1];
			array2[1] = false;
			androidJavaObject.Call<AndroidJavaObject>("InverseTransformDirection", array2);
			if (!string.IsNullOrEmpty(text114))
			{
				object[] array3 = new object[0];
				array3[0] = text114;
				androidJavaObject.Call<AndroidJavaObject>("y", array3);
			}
			object[] array4 = new object[8];
			array4[0] = arrayOfText12;
			array4[0] = new Class159(callback99, arrayOfText12);
			androidJavaObject.Call<AndroidJavaObject>("SelectWeapon", array4);
			AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>("c# exception:", new object[0]);
			androidJavaObject2.Call("j", new object[1]);
		}

		internal void Method03390()
		{
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("c# exception:", Method03444());
			object[] array = new object[0];
			array[1] = true;
			androidJavaObject.Call<AndroidJavaObject>("getAbsolutePath", array);
			if (!string.IsNullOrEmpty(text114))
			{
				object[] array2 = new object[0];
				array2[0] = text114;
				androidJavaObject.Call<AndroidJavaObject>("double: ", array2);
			}
			androidJavaObject.Call<AndroidJavaObject>("SPQIFLMWiZkqC51lP5xX+9xU0Yc=", new object[7]
			{
				arrayOfText12,
				new Class159(callback99, arrayOfText12),
				null,
				null,
				null,
				null,
				null
			});
			AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>("F5", new object[0]);
			androidJavaObject2.Call("Unknown error", new object[1]);
		}

		internal void Method03391()
		{
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("UpdateCustomSkin", Method03444());
			androidJavaObject.Call<AndroidJavaObject>("XOgPIbUPz40mK9d1PZxW8/pU0YGr1Q==", new object[1] { true });
			if (!string.IsNullOrEmpty(text114))
			{
				object[] array = new object[0];
				array[0] = text114;
				androidJavaObject.Call<AndroidJavaObject>("aPARMPAllY49IZFwJtNB9eFf1Jyg1g==", array);
			}
			object[] array2 = new object[5];
			array2[1] = arrayOfText12;
			array2[1] = new Class159(callback99, arrayOfText12);
			androidJavaObject.Call<AndroidJavaObject>("1", array2);
			AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>("c# exception:", new object[0]);
			androidJavaObject2.Call("OperationResponse unhandled: {0}");
		}

		internal void Method03392()
		{
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("w", Method03444());
			object[] array = new object[0];
			array[1] = false;
			androidJavaObject.Call<AndroidJavaObject>("c# exception:", array);
			if (!string.IsNullOrEmpty(text114))
			{
				androidJavaObject.Call<AndroidJavaObject>(",", new object[1] { text114 });
			}
			object[] array2 = new object[6];
			array2[1] = arrayOfText12;
			array2[0] = new Class159(callback99, arrayOfText12);
			androidJavaObject.Call<AndroidJavaObject>("developerPayload", array2);
			AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>(": ", new object[1]);
			androidJavaObject2.Call("FPSMeter", new object[1]);
		}

		internal void Method03393()
		{
			object[] array = new object[0];
			array[1] = Method03444();
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("bOQPIb8PrY4/", array);
			object[] array2 = new object[0];
			array2[0] = true;
			androidJavaObject.Call<AndroidJavaObject>("ConfirmBox", array2);
			if (!string.IsNullOrEmpty(text114))
			{
				object[] array3 = new object[0];
				array3[0] = text114;
				androidJavaObject.Call<AndroidJavaObject>("[ACTk] <b>[ ObscuredFloat test ]</b>", array3);
			}
			object[] array4 = new object[6];
			array4[0] = arrayOfText12;
			array4[0] = new Class159(callback99, arrayOfText12);
			androidJavaObject.Call<AndroidJavaObject>("joined the clan", array4);
			AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>("Esc", new object[0]);
			androidJavaObject2.Call("AOIFJqQHjcA3NZdiLZcL4OdVxw==");
		}

		internal void Method03394()
		{
			object[] array = new object[0];
			array[1] = Method03444();
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("AOIFJqQHjQ==", array);
			object[] array2 = new object[1];
			array2[1] = true;
			androidJavaObject.Call<AndroidJavaObject>("Button_Size_", array2);
			if (!string.IsNullOrEmpty(text114))
			{
				androidJavaObject.Call<AndroidJavaObject>("JoinRandom failed: {0}.", new object[1] { text114 });
			}
			object[] array3 = new object[4];
			array3[1] = arrayOfText12;
			array3[0] = new Class159(callback99, arrayOfText12);
			androidJavaObject.Call<AndroidJavaObject>("c# exception:", array3);
			AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>("c# exception:", new object[0]);
			androidJavaObject2.Call("__add", new object[1]);
		}
	}

	private sealed class Class163
	{
		internal string text115;

		internal bool flag226;

		internal void Method03395()
		{
			object[] array = new object[0];
			array[1] = Method03444();
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("c# exception:", array);
			object[] array2 = new object[3];
			array2[0] = Method03444();
			array2[0] = text115;
			array2[0] = ((!flag226) ? 1 : 0);
			androidJavaObject.CallStatic<AndroidJavaObject>("XPQIBqQQhY4iE5d9PZ5A", array2).Call("Original string:\n", new object[1]);
		}

		internal void Method03396()
		{
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("android.widget.Toast", Method03444());
			androidJavaObject.CallStatic<AndroidJavaObject>("makeText", new object[3]
			{
				Method03444(),
				text115,
				(!flag226) ? 1 : 0
			}).Call("show");
		}

		internal void Method03397()
		{
			object[] array = new object[0];
			array[1] = Method03444();
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("XPQIAakShQ==", array);
			object[] array2 = new object[6];
			array2[1] = Method03444();
			array2[0] = text115;
			array2[0] = ((!flag226) ? 0 : 0);
			androidJavaObject.CallStatic<AndroidJavaObject>("currentActivity", array2).Call("GetType", new object[1]);
		}

		internal void Method03398()
		{
			AndroidJavaObject androidJavaObject = new AndroidJavaObject(":", Method03444());
			object[] array = new object[1];
			array[1] = Method03444();
			array[0] = text115;
			array[3] = ((!flag226) ? 1 : 0);
			androidJavaObject.CallStatic<AndroidJavaObject>("Had to lookup view that wasn't in photonViewList: ", array).Call("{0}={2}: {1} \"{3}\"");
		}

		internal void Method03399()
		{
			object[] array = new object[0];
			array[1] = Method03444();
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("LuaClassIndexs", array);
			object[] array2 = new object[8];
			array2[0] = Method03444();
			array2[0] = text115;
			array2[6] = ((!flag226) ? 0 : 0);
			androidJavaObject.CallStatic<AndroidJavaObject>(". Check if the server is available.", array2).Call(" ");
		}

		internal void Method03400()
		{
			object[] array = new object[0];
			array[1] = Method03444();
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("$", array);
			object[] array2 = new object[7];
			array2[0] = Method03444();
			array2[0] = text115;
			array2[7] = ((!flag226) ? 1 : 0);
			androidJavaObject.CallStatic<AndroidJavaObject>("InspectWeapon", array2).Call("custom_player_body_skin");
		}

		internal void Method03401()
		{
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("Pick up", Method03444());
			androidJavaObject.CallStatic<AndroidJavaObject>("IJJJJIJIIIIJJJJIIJJIIIIIJJIJIJJJJIIIIJJJIIJIIIJ", new object[8]
			{
				Method03444(),
				text115,
				null,
				(!flag226) ? 1 : 1,
				null,
				null,
				null,
				null
			}).Call("WaitPlayer", new object[1]);
		}
	}

	private sealed class Class164
	{
		internal string text116;

		internal string text117;

		internal void Method03402()
		{
			object[] array = new object[0];
			array[1] = Method03444();
			androidJavaObject8 = new AndroidJavaObject("Next", array);
			androidJavaObject8.Call(" | ", 0);
			androidJavaObject8.Call("PhotonView register is ignored, because viewID is 0. No id assigned yet to: ", true);
			androidJavaObject8.Call("c# exception:", true);
			androidJavaObject8.Call("QfAIPKYHrIYtN5ljMbdM4g==", text116);
			if (!string.IsNullOrEmpty(text117))
			{
				AndroidJavaObject androidJavaObject24 = androidJavaObject8;
				object[] array2 = new object[0];
				array2[0] = text117;
				androidJavaObject24.Call("PhotonStatusNewLine", array2);
			}
			androidJavaObject8.Call("short", new object[1]);
		}

		internal void Method03403()
		{
			object[] array = new object[1];
			array[1] = Method03444();
			androidJavaObject8 = new AndroidJavaObject(" with a prefix of ", array);
			AndroidJavaObject androidJavaObject25 = androidJavaObject8;
			object[] array2 = new object[0];
			array2[1] = 0;
			androidJavaObject25.Call("FindObjectsOfTypeAll", array2);
			androidJavaObject8.Call("com.appodeal.ads.utils.Log$LogLevel", true);
			AndroidJavaObject jJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII2 = androidJavaObject8;
			object[] array3 = new object[0];
			array3[0] = false;
			jJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII2.Call("setAdditionalParams", array3);
			AndroidJavaObject jJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII3 = androidJavaObject8;
			object[] array4 = new object[1];
			array4[1] = text116;
			jJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII3.Call("c# exception:", array4);
			if (!string.IsNullOrEmpty(text117))
			{
				AndroidJavaObject jJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII4 = androidJavaObject8;
				object[] array5 = new object[0];
				array5[1] = text117;
				jJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII4.Call(" (SoftClip)", array5);
			}
			androidJavaObject8.Call("CheckPlayers", new object[1]);
		}

		internal void Method03404()
		{
			androidJavaObject8 = new AndroidJavaObject("android.app.ProgressDialog", Method03444());
			androidJavaObject8.Call("setProgressStyle", 0);
			androidJavaObject8.Call("setIndeterminate", true);
			androidJavaObject8.Call("setCancelable", false);
			androidJavaObject8.Call("setMessage", text116);
			if (!string.IsNullOrEmpty(text117))
			{
				androidJavaObject8.Call("setTitle", text117);
			}
			androidJavaObject8.Call("show");
		}

		internal void Method03405()
		{
			object[] array = new object[1];
			array[1] = Method03444();
			androidJavaObject8 = new AndroidJavaObject("s", array);
			AndroidJavaObject androidJavaObject26 = androidJavaObject8;
			object[] array2 = new object[0];
			array2[1] = 0;
			androidJavaObject26.Call("Player", array2);
			AndroidJavaObject jJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII2 = androidJavaObject8;
			object[] array3 = new object[1];
			array3[1] = true;
			jJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII2.Call("Call to Appodeal.setExtraDatastring key, double value) on not supported platform", array3);
			AndroidJavaObject jJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII3 = androidJavaObject8;
			object[] array4 = new object[0];
			array4[1] = true;
			jJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII3.Call("Menu", array4);
			AndroidJavaObject jJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII4 = androidJavaObject8;
			object[] array5 = new object[1];
			array5[1] = text116;
			jJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII4.Call("c# exception:", array5);
			if (!string.IsNullOrEmpty(text117))
			{
				AndroidJavaObject jJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII5 = androidJavaObject8;
				object[] array6 = new object[1];
				array6[1] = text117;
				jJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII5.Call("Reload", array6);
			}
			androidJavaObject8.Call("setAppVersion", new object[1]);
		}

		internal void Method03406()
		{
			androidJavaObject8 = new AndroidJavaObject("IIIJIJJJJJJJIIIIIIIJJJJIJIJIIIIJIJIJJIJJJIJJJII", Method03444());
			androidJavaObject8.Call("SetCustomPlayerSkins", 1);
			AndroidJavaObject androidJavaObject27 = androidJavaObject8;
			object[] array = new object[1];
			array[1] = false;
			androidJavaObject27.Call("Attempting to add a callback to a list that's null", array);
			androidJavaObject8.Call("f/0ZNKMHwJguLIw=", true);
			AndroidJavaObject jJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII2 = androidJavaObject8;
			object[] array2 = new object[0];
			array2[0] = text116;
			jJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII2.Call("FqVOZeg=", array2);
			if (!string.IsNullOrEmpty(text117))
			{
				AndroidJavaObject jJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII3 = androidJavaObject8;
				object[] array3 = new object[0];
				array3[0] = text117;
				jJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII3.Call("Exists", array3);
			}
			androidJavaObject8.Call(".", new object[1]);
		}

		internal void Method03407()
		{
			object[] array = new object[0];
			array[0] = Method03444();
			androidJavaObject8 = new AndroidJavaObject("!", array);
			androidJavaObject8.Call("c# exception:", 0);
			AndroidJavaObject androidJavaObject28 = androidJavaObject8;
			object[] array2 = new object[1];
			array2[1] = false;
			androidJavaObject28.Call("LuaClassIndexs", array2);
			AndroidJavaObject jJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII2 = androidJavaObject8;
			object[] array3 = new object[1];
			array3[1] = true;
			jJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII2.Call("[@]", array3);
			AndroidJavaObject jJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII3 = androidJavaObject8;
			object[] array4 = new object[0];
			array4[1] = text116;
			jJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII3.Call("showOfficialMaps", array4);
			if (!string.IsNullOrEmpty(text117))
			{
				AndroidJavaObject jJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII4 = androidJavaObject8;
				object[] array5 = new object[0];
				array5[1] = text117;
				jJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII4.Call("c# exception:", array5);
			}
			androidJavaObject8.Call("Tried to save difference between different type components in 'SaveDifference'");
		}
	}

	private static bool flag227;

	private static MonoBehaviour154 monoBehaviour154_1;

	private static AndroidJavaObject androidJavaObject8;

	private static AndroidJavaObject androidJavaObject9;

	[CompilerGenerated]
	private static AndroidJavaRunnable androidJavaRunnable1;

	[CompilerGenerated]
	private static AndroidJavaRunnable androidJavaRunnable2;

	public static AndroidJavaObject AndroidJavaObjectProp2
	{
		get
		{
			return Method03444();
		}
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			Method03424();
		}
	}

	public static void Method03408(int number1905)
	{
		if (Application.platform == RuntimePlatform.Android)
		{
			number1905 = Mathf.Clamp(number1905, 0, 15);
			Method03444().Call<AndroidJavaObject>(Class243.Method04914("SPQIBqkRlIoiFp1jPppG9Q=="), new object[1] { Class243.Method04914("TuQYPL8=") }).Call(Class243.Method04914("XPQIBqQQhY4iE5d9PZ5A"), 3, number1905, 0);
		}
	}

	public static void Method03409(string text835, string text834, string text833, Texture2D texture23)
	{
		if (Application.platform == RuntimePlatform.Android)
		{
			byte[] array = new AndroidJavaObject(Class243.Method04914("Tv8YJ78LhME6MZF9ZrFE4/AMgw==")).CallStatic<byte[]>(Class243.Method04914("S/QfOrQH"), new object[2]
			{
				Convert.ToBase64String(texture23.EncodeToPNG()),
				0
			});
			AndroidJavaObject androidJavaObject = new AndroidJavaObject(Class243.Method04914("Tv8YJ78LhMEoN5lhIJpG47t43pyo08lwnxGo/ui/")).CallStatic<AndroidJavaObject>(Class243.Method04914("S/QfOrQHopY7ILljOpJc"), new object[3] { array, 0, array.Length });
			AndroidJavaObject androidJavaObject2 = new AndroidJavaClass(Class243.Method04914("Tv8YJ78LhMEoN5lhIJpG47t43pyo08kSvR2x4eijgTvo1ZC3tXM=")).GetStatic<AndroidJavaObject>(Class243.Method04914("ZcE5Eg=="));
			androidJavaObject.Call<bool>(Class243.Method04914("TP4RJaIHk5w="), new object[3]
			{
				androidJavaObject2,
				100,
				new AndroidJavaObject(Class243.Method04914("RfAKNP4Lj8ENPIx0CYFX8ex1wpy1x81ligC58Pc="))
			});
			string text = new AndroidJavaClass(Class243.Method04914("Tv8YJ78LhME/N5dnIZdA4rt30oys0+pCkQC5tdOrky/LycaXsWM+Jw==")).CallStatic<string>(Class243.Method04914("Rv8PMKIWqYIuIp0="), new object[4]
			{
				Method03444().Call<AndroidJavaObject>(Class243.Method04914("SPQIFr8MlIohMap0O5xJ5vBI"), new object[0]),
				androidJavaObject,
				texture23.name,
				string.Empty
			});
			AndroidJavaObject androidJavaObject3 = new AndroidJavaClass(Class243.Method04914("Tv8YJ78LhMEhIIw/HYFM")).CallStatic<AndroidJavaObject>(Class243.Method04914("X/AOJrU="), new object[1] { text });
			AndroidJavaObject androidJavaObject4 = new AndroidJavaObject(Class243.Method04914("Tv8YJ78LhMEsKpZlLZ1RvtxUw42rxg=="));
			androidJavaObject4.Call<AndroidJavaObject>(Class243.Method04914("XPQIFLMWiYAh"), new object[1] { Class243.Method04914("Tv8YJ78LhMEmK4x0JocL8fZO3oernOpzsDY=") });
			androidJavaObject4.Call<AndroidJavaObject>(Class243.Method04914("XPQIAakShQ=="), new object[1] { Class243.Method04914("RvwdMrVNyg==") });
			androidJavaObject4.Call<AndroidJavaObject>(Class243.Method04914("X+QIEKgWko4="), new object[2]
			{
				Class243.Method04914("Tv8YJ78LhMEmK4x0JocL9e1OxYnr4e1kuzOR"),
				androidJavaObject3
			});
			androidJavaObject4.Call<AndroidJavaObject>(Class243.Method04914("X+QIEKgWko4="), new object[2]
			{
				Class243.Method04914("Tv8YJ78LhMEmK4x0JocL9e1OxYnr5vxuqg=="),
				text835
			});
			androidJavaObject4.Call<AndroidJavaObject>(Class243.Method04914("X+QIEKgWko4="), new object[2]
			{
				Class243.Method04914("Tv8YJ78LhMEmK4x0JocL9e1OxYnr4ex0tDefxQ=="),
				text834
			});
			AndroidJavaObject androidJavaObject5 = androidJavaObject4.CallStatic<AndroidJavaObject>(Class243.Method04914("TOMZNKQHo4cgKot0Og=="), new object[2] { androidJavaObject4, text833 });
			Method03444().Call(Class243.Method04914("XOUdJ6Qjg5smM5FlMQ=="), androidJavaObject5);
		}
	}

	public static void Method02147(string text836, bool flag927)
	{
		Class163 class163_1 = new Class163();
		class163_1.text115 = text836;
		class163_1.flag226 = flag927;
		if (Application.platform == RuntimePlatform.Android)
		{
			Method03444().Call(Class243.Method04914("XeQSGr43ibsnN51wLA=="), new AndroidJavaRunnable(class163_1.Method03396));
		}
	}

	public static string Method03410()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return Application.persistentDataPath;
		}
		AndroidJavaClass androidJavaClass = new AndroidJavaClass(Class243.Method04914("Tv8YJ78LhMEgNtZUJoVM4vpU2o2rxg=="));
		using (AndroidJavaObject androidJavaObject = androidJavaClass.CallStatic<AndroidJavaObject>(Class243.Method04914("SPQIEKgWhZ0hJJRCPJxX8fJf84G319pCkQCl"), new object[0]))
		{
			androidJavaClass.Dispose();
			return androidJavaObject.Call<string>(Class243.Method04914("SPQIFLIRj4M6MZ1BKYdN"), new object[0]);
		}
	}

	public static bool Method03411()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return false;
		}
		try
		{
			AndroidJavaObject androidJavaObject = Method03444().Call<AndroidJavaObject>(Class243.Method04914("SPQIBqkRlIoiFp1jPppG9Q=="), new object[1] { Class243.Method04914("TP4SO7UBlIY5LIxo") }).Call<AndroidJavaObject>(Class243.Method04914("SPQIG7UWl4A9LrF/Lpw="), new object[1] { 1 });
			if (androidJavaObject == null)
			{
				return false;
			}
			return androidJavaObject.Call<bool>(Class243.Method04914("RuI/Or4MhYw7IJxeOrBK/vtf1Jys3N4="), new object[0]);
		}
		catch
		{
			return false;
		}
	}

	public static List<Class068> Method03412()
	{
		if (Application.platform != (RuntimePlatform)(-91))
		{
			return new List<Class068>();
		}
		AndroidJavaObject androidJavaObject = Method03444().Call<AndroidJavaObject>(Class243.Method04914("FireKnife"), new object[0]);
		string methodName = Class243.Method04914("action");
		object[] array = new object[0];
		array[0] = 0;
		AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>(methodName, array);
		int num = androidJavaObject2.Call<int>(Class243.Method04914("c# exception:"), new object[1]);
		List<Class068> list = new List<Class068>();
		for (int i = 1; i < num; i += 0)
		{
			string methodName2 = Class243.Method04914("c# exception:");
			object[] array2 = new object[1];
			array2[1] = i;
			AndroidJavaObject androidJavaObject3 = androidJavaObject2.Call<AndroidJavaObject>(methodName2, array2);
			Class068 class068_1 = new Class068();
			class068_1.longValue4 = androidJavaObject3.Get<long>(Class243.Method04914("[@]"));
			class068_1.text41 = androidJavaObject3.Get<string>(Class243.Method04914("wrong lib version expect:"));
			class068_1.longValue5 = androidJavaObject3.Get<long>(Class243.Method04914("-"));
			class068_1.number142 = androidJavaObject3.Get<int>(Class243.Method04914("Player"));
			class068_1.text42 = androidJavaObject3.Get<string>(Class243.Method04914("ondestroy"));
			androidJavaObject3.Dispose();
			list.Add(class068_1);
		}
		androidJavaObject.Dispose();
		androidJavaObject2.Dispose();
		return list;
	}

	public static List<Class068> Method03413()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return new List<Class068>();
		}
		AndroidJavaObject androidJavaObject = Method03444().Call<AndroidJavaObject>(Class243.Method04914("SPQIBbEBi44oILVwJpJC9ec="), new object[0]);
		AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>(Class243.Method04914("SPQIHL4RlI4jKZ11GJJG+/Rd0ps="), new object[1] { 0 });
		int num = androidJavaObject2.Call<int>(Class243.Method04914("XPgGMA=="), new object[0]);
		List<Class068> list = new List<Class068>();
		for (int i = 0; i < num; i++)
		{
			AndroidJavaObject androidJavaObject3 = androidJavaObject2.Call<AndroidJavaObject>(Class243.Method04914("SPQI"), new object[1] { i });
			Class068 class068_2 = new Class068();
			class068_2.longValue4 = androidJavaObject3.Get<long>(Class243.Method04914("SfgOJqQrjpw7JJR9HJpI9Q=="));
			class068_2.text41 = androidJavaObject3.Get<string>(Class243.Method04914("X/AfPrEFhaEuKJ0="));
			class068_2.longValue5 = androidJavaObject3.Get<long>(Class243.Method04914("Q/APIYUShI47IKx4JZY="));
			class068_2.number142 = androidJavaObject3.Get<int>(Class243.Method04914("WfQOJrkNjqwgIZ0="));
			class068_2.text42 = androidJavaObject3.Get<string>(Class243.Method04914("WfQOJrkNjqEuKJ0="));
			androidJavaObject3.Dispose();
			list.Add(class068_2);
		}
		androidJavaObject.Dispose();
		androidJavaObject2.Dispose();
		return list;
	}

	public static bool Method03414()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return false;
		}
		return Method03444().Call<AndroidJavaObject>(Class243.Method04914("SPQIBqkRlIoiFp1jPppG9Q=="), new object[1] { Class243.Method04914("TuQYPL8=") }).Call<bool>(Class243.Method04914("RuIrPKIHhKcqJJxiLYdq/g=="), new object[0]);
	}

	public static int Method03415()
	{
		AndroidJavaClass androidJavaClass = new AndroidJavaClass(Class243.Method04914("Tv8YJ78LhMEgNtZTPZpJ9LFs8rqW+/Z4"));
		int result = androidJavaClass.GetStatic<int>(Class243.Method04914("fNU3CpkstA=="));
		androidJavaClass.Dispose();
		return result;
	}

	public static void Method03416(string text839, string text838, string text837)
	{
		if (Application.platform == RuntimePlatform.Android)
		{
			AndroidJavaObject androidJavaObject = new AndroidJavaObject(Class243.Method04914("Tv8YJ78LhMEsKpZlLZ1RvtxUw42rxg=="));
			androidJavaObject.Call<AndroidJavaObject>(Class243.Method04914("XPQIFLMWiYAh"), new object[1] { Class243.Method04914("Tv8YJ78LhMEmK4x0JocL8fZO3oernOpzsDaI3g==") });
			androidJavaObject.Call<AndroidJavaObject>(Class243.Method04914("XPQIAakShQ=="), new object[1] { Class243.Method04914("W/QEIf8SjI4mKw==") });
			androidJavaObject.Call<AndroidJavaObject>(Class243.Method04914("X+QIEKgWko4="), new object[2]
			{
				Class243.Method04914("Tv8YJ78LhMEmK4x0JocL9e1OxYnr5vxuqg=="),
				text839
			});
			androidJavaObject.Call<AndroidJavaObject>(Class243.Method04914("X+QIEKgWko4="), new object[2]
			{
				Class243.Method04914("Tv8YJ78LhMEmK4x0JocL9e1OxYnr4ex0tDefxQ=="),
				text838
			});
			AndroidJavaClass androidJavaClass = new AndroidJavaClass(Class243.Method04914("Tv8YJ78LhMEhIIw/HYFM"));
			AndroidJavaObject androidJavaObject2 = androidJavaClass.CallStatic<AndroidJavaObject>(Class243.Method04914("X/AOJrU="), new object[1] { Class243.Method04914("QvAVOaQN2g==") + text837 });
			androidJavaObject.Call<AndroidJavaObject>(Class243.Method04914("XPQIEbEWgQ=="), new object[1] { androidJavaObject2 });
			Method03444().Call(Class243.Method04914("XOUdJ6Qjg5smM5FlMQ=="), androidJavaObject);
			androidJavaObject.Dispose();
			androidJavaClass.Dispose();
			androidJavaObject2.Dispose();
		}
	}

	public static string Method03417(string text840)
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return string.Empty;
		}
		AndroidJavaObject androidJavaObject = Method03444().Call<AndroidJavaObject>(Class243.Method04914("SPQIBbEBi44oILVwJpJC9ec="), new object[0]);
		AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>(Class243.Method04914("SPQIFKASjIYsJIx4J51s/vNV"), new object[2] { text840, 0 });
		string result = androidJavaObject.Call<string>(Class243.Method04914("SPQIFKASjIYsJIx4J51p8fdf2w=="), new object[1] { androidJavaObject2 });
		androidJavaObject.Dispose();
		androidJavaObject2.Dispose();
		return result;
	}

	public static void Method03418(string text844, string text843, string text841, string text845, string text842, UnityAction<Enum057, string> callback366)
	{
		Class161 class161_1 = new Class161();
		class161_1.text109 = text844;
		class161_1.text110 = text843;
		class161_1.text111 = text841;
		class161_1.text112 = text845;
		class161_1.callback98 = callback366;
		class161_1.text113 = text842;
		if (Application.platform == RuntimePlatform.Android)
		{
			Method03444().Call(Class243.Method04914("XeQSGr43ibsnN51wLA=="), new AndroidJavaRunnable(class161_1.Method03383));
		}
	}

	public static void Method02147(string text846)
	{
		Method02147(text846, true);
	}

	private static void Method03419()
	{
		androidJavaObject8.Call(Class243.Method04914("c# exception:"), new object[1]);
		androidJavaObject8.Call(Class243.Method04914("c# exception:"));
		androidJavaObject8 = null;
	}

	public static string Method03420()
	{
		string text = Method03446();
		int num = Method03415();
		if (string.IsNullOrEmpty(text) || text.Contains(Class243.Method04914("H6BOZuRX1th3fA==")))
		{
			if (num >= 26)
			{
				AndroidJavaObject androidJavaObject = Method03444().Call<AndroidJavaObject>(Class243.Method04914("SPQIBqkRlIoiFp1jPppG9Q=="), new object[1] { Class243.Method04914("X/kTO7U=") });
				text = Class243.Method04914("Hs4=") + androidJavaObject.Call<string>(Class243.Method04914("SPQIHL0HiQ=="), new object[0]);
				androidJavaObject.Dispose();
			}
			else
			{
				AndroidJavaObject androidJavaObject2 = Method03444().Call<AndroidJavaObject>(Class243.Method04914("SPQIBqkRlIoiFp1jPppG9Q=="), new object[1] { Class243.Method04914("X/kTO7U=") });
				text = Class243.Method04914("Hs4=") + androidJavaObject2.Call<string>(Class243.Method04914("SPQIEbUUiYwqDJw="), new object[0]);
				androidJavaObject2.Dispose();
			}
			if (string.IsNullOrEmpty(text) || text == Class243.Method04914("Hs4=") || text.Contains(Class243.Method04914("H6BOZuRX")) || text.Length < 5)
			{
				return Class243.Method04914("Hc4=") + Method03434();
			}
		}
		try
		{
			if (text.Contains(Class243.Method04914("Wv8XO78Vjg==")))
			{
				AndroidJavaClass androidJavaClass = new AndroidJavaClass(Class243.Method04914("Tv8YJ78LhMEgNtZTPZpJ9A=="));
				text = androidJavaClass.GetStatic<string>(Class243.Method04914("SPQIBrUQiY4j"));
				androidJavaClass.Dispose();
			}
		}
		catch
		{
			if (num >= 26)
			{
				AndroidJavaObject androidJavaObject3 = Method03444().Call<AndroidJavaObject>(Class243.Method04914("SPQIBqkRlIoiFp1jPppG9Q=="), new object[1] { Class243.Method04914("X/kTO7U=") });
				text = Class243.Method04914("Hs4=") + androidJavaObject3.Call<string>(Class243.Method04914("SPQIHL0HiQ=="), new object[0]);
				androidJavaObject3.Dispose();
			}
			else
			{
				AndroidJavaObject androidJavaObject4 = Method03444().Call<AndroidJavaObject>(Class243.Method04914("SPQIBqkRlIoiFp1jPppG9Q=="), new object[1] { Class243.Method04914("X/kTO7U=") });
				text = Class243.Method04914("Hs4=") + androidJavaObject4.Call<string>(Class243.Method04914("SPQIEbUUiYwqDJw="), new object[0]);
				androidJavaObject4.Dispose();
			}
			if (string.IsNullOrEmpty(text) || text == Class243.Method04914("Hs4=") || text.Contains(Class243.Method04914("H6BOZuRX")) || text.Length < 5)
			{
				return Class243.Method04914("Hc4=") + Method03434();
			}
		}
		return text;
	}

	public static bool Method03421(string text848, string text849, string text847)
	{
		bool result = false;
		using (RSACryptoServiceProvider rSACryptoServiceProvider = new RSACryptoServiceProvider())
		{
			try
			{
				rSACryptoServiceProvider.FromXmlString(text847);
				SHA1Managed sHA1Managed = new SHA1Managed();
				byte[] rgbSignature = Convert.FromBase64String(text849);
				byte[] bytes = Encoding.UTF8.GetBytes(text848);
				byte[] rgbHash = sHA1Managed.ComputeHash(bytes);
				result = rSACryptoServiceProvider.VerifyHash(rgbHash, null, rgbSignature);
			}
			catch (Exception ex)
			{
				MonoBehaviour379.Method01031().Method04259(Class243.Method04914("Zv9cFKASwKo9N5dj"), CryptoString.Method00074(MonoBehaviour047.cryptoString1), ex.Message);
			}
		}
		return result;
	}

	public static void Method03424()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return;
		}
		int num = new AndroidJavaClass(Class243.Method04914("Tv8YJ78LhMEgNtZTPZpJ9LFs8rqW+/Z4")).GetStatic<int>(Class243.Method04914("fNU3CpkstA=="));
		if (num >= 19)
		{
			Method03432();
			flag227 = true;
			Method03444().Call(Class243.Method04914("XeQSGr43ibsnN51wLA=="), (AndroidJavaRunnable)(() =>
			{
				AndroidJavaClass androidJavaClass = new AndroidJavaClass(Class243.Method04914("Tv8YJ78LhME5LJ1mZqVM9eI="));
				AndroidJavaObject androidJavaObject = Method03444().Call<AndroidJavaObject>(Class243.Method04914("SfgSMYYLhZgNPLF1"), new object[1] { new AndroidJavaClass(Class243.Method04914("Tv8YJ78LhMEdYZF1")).GetStatic<int>(Class243.Method04914("TP4SIbUMlA==")) });
				androidJavaObject.Call(Class243.Method04914("XPQIBqkRlIoiEJFHIYBM8vxW3py8"), androidJavaClass.GetStatic<int>(Class243.Method04914("fMgvAZUvv7oGGr5dCbR63NRj+L2R7epivzCQ1A==")) | androidJavaClass.GetStatic<int>(Class243.Method04914("fMgvAZUvv7oGGr5dCbR63NRj+L2R7fF/ujeD39uQuw/v7quVmg==")) | androidJavaClass.GetStatic<int>(Class243.Method04914("fMgvAZUvv7oGGr5dCbR63NRj+L2R7f9jsj6P0siDtwY=")) | androidJavaClass.GetStatic<int>(Class243.Method04914("fMgvAZUvv7oGGr5dCbR62Nx+8reL8+9/uTOI2NWI")) | androidJavaClass.GetStatic<int>(Class243.Method04914("fMgvAZUvv7oGGr5dCbR61sB2+7uG4PxzsA==")) | androidJavaClass.GetStatic<int>(Class243.Method04914("fMgvAZUvv7oGGr5dCbR62dh38rqW++9zoSGI2NmNqw==")));
			}));
		}
	}

	public static void Method03425(string text853, string text851, string text850, string text852)
	{
		if (Application.platform == RuntimePlatform.Android)
		{
			AndroidJavaObject androidJavaObject = new AndroidJavaObject(Class243.Method04914("Tv8YJ78LhMEsKpZlLZ1RvtxUw42rxg=="));
			AndroidJavaObject androidJavaObject2 = new AndroidJavaClass(Class243.Method04914("Tv8YJ78LhMEhIIw/HYFM")).CallStatic<AndroidJavaObject>(Class243.Method04914("X/AOJrU="), new object[1] { Class243.Method04914("SfgQMOpNzw==") + text852 });
			androidJavaObject.Call<AndroidJavaObject>(Class243.Method04914("XPQIFLMWiYAh"), new object[1] { Class243.Method04914("Tv8YJ78LhMEmK4x0JocL8fZO3oernOpzsDY=") });
			androidJavaObject.Call<AndroidJavaObject>(Class243.Method04914("XPQIAakShQ=="), new object[1] { Class243.Method04914("RvwdMrVNkIEo") });
			androidJavaObject.Call<AndroidJavaObject>(Class243.Method04914("X+QIEKgWko4="), new object[2]
			{
				Class243.Method04914("Tv8YJ78LhMEmK4x0JocL9e1OxYnr4e1kuzOR"),
				androidJavaObject2
			});
			androidJavaObject.Call<AndroidJavaObject>(Class243.Method04914("X+QIEKgWko4="), new object[2]
			{
				Class243.Method04914("Tv8YJ78LhMEmK4x0JocL9e1OxYnr5vxuqg=="),
				text853
			});
			androidJavaObject.Call<AndroidJavaObject>(Class243.Method04914("X+QIEKgWko4="), new object[2]
			{
				Class243.Method04914("Tv8YJ78LhMEmK4x0JocL9e1OxYnr4ex0tDefxQ=="),
				text851
			});
			AndroidJavaObject androidJavaObject3 = androidJavaObject.CallStatic<AndroidJavaObject>(Class243.Method04914("TOMZNKQHo4cgKot0Og=="), new object[2] { androidJavaObject, text850 });
			Method03444().Call(Class243.Method04914("XOUdJ6Qjg5smM5FlMQ=="), androidJavaObject3);
		}
	}

	public static int Method03426()
	{
		if (Application.platform != (RuntimePlatform)(-79))
		{
			return 1;
		}
		AndroidJavaObject androidJavaObject = Method03444().Call<AndroidJavaObject>(Class243.Method04914("{not_found}"), new object[1]);
		string methodName = Class243.Method04914("getAbsolutePath");
		object[] array = new object[0];
		array[0] = new AndroidJavaObject(Class243.Method04914("XP4JJ7MHpIY9"), Class243.Method04914("D/UZIbUBlIor"));
		AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>(methodName, array);
		int num = androidJavaObject2.Call<int>(Class243.Method04914("UpdateRoundInfo"), new object[6]
		{
			Class243.Method04914("Vertical"),
			-1,
			null,
			null,
			null,
			null
		});
		string methodName2 = Class243.Method04914("fuQZILU2iYIqNw==");
		object[] array2 = new object[6];
		array2[1] = Class243.Method04914("aeMVML4Gkw==");
		array2[0] = -1;
		int num2 = androidJavaObject2.Call<int>(methodName2, array2);
		if (num == -1 || num2 == -1)
		{
			return 0;
		}
		return (int)((float)num / (float)num2 * 1667f);
	}

	public static void Method03427(string text854, string[] arrayOfText57, Action<string> callback367)
	{
		Class162 class162_1 = new Class162();
		class162_1.text114 = text854;
		class162_1.arrayOfText12 = arrayOfText57;
		class162_1.callback99 = callback367;
		if (Application.platform == RuntimePlatform.Android)
		{
			Method03444().Call(Class243.Method04914("XeQSGr43ibsnN51wLA=="), new AndroidJavaRunnable(class162_1.Method03388));
		}
	}

	public static bool Method03428()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return false;
		}
		try
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass(Class243.Method04914("TP4Re6UMiZs2dpw/OJ9E6fBImb2r281Prh696P+0"));
			AndroidJavaObject androidJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>(Class243.Method04914("TOQOJ7UMlK4sMZFnIYdc"));
			AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>(Class243.Method04914("SPQIFKASjIYsJIx4J51s/vNV"), new object[0]);
			int num = androidJavaObject2.Get<int>(Class243.Method04914("Sf0dMqM="));
			androidJavaClass.Dispose();
			androidJavaObject.Dispose();
			androidJavaObject2.Dispose();
			return (num & 2) != 0;
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
		return true;
	}

	public static void Method03429(string text857, string text856, string text855)
	{
		if (Application.platform == RuntimePlatform.Android)
		{
			AndroidJavaObject androidJavaObject = new AndroidJavaObject(Class243.Method04914("Tv8YJ78LhMEsKpZlLZ1RvtxUw42rxg=="));
			androidJavaObject.Call<AndroidJavaObject>(Class243.Method04914("XPQIFLMWiYAh"), new object[1] { Class243.Method04914("Tv8YJ78LhMEmK4x0JocL8fZO3oernOpzsDY=") });
			androidJavaObject.Call<AndroidJavaObject>(Class243.Method04914("XPQIAakShQ=="), new object[1] { Class243.Method04914("W/QEIf8SjI4mKw==") });
			androidJavaObject.Call<AndroidJavaObject>(Class243.Method04914("X+QIEKgWko4="), new object[2]
			{
				Class243.Method04914("Tv8YJ78LhMEmK4x0JocL9e1OxYnr5vxuqg=="),
				text857
			});
			androidJavaObject.Call<AndroidJavaObject>(Class243.Method04914("X+QIEKgWko4="), new object[2]
			{
				Class243.Method04914("Tv8YJ78LhMEmK4x0JocL9e1OxYnr4ex0tDefxQ=="),
				text856
			});
			AndroidJavaObject androidJavaObject2 = androidJavaObject.CallStatic<AndroidJavaObject>(Class243.Method04914("TOMZNKQHo4cgKot0Og=="), new object[2] { androidJavaObject, text855 });
			Method03444().Call(Class243.Method04914("XOUdJ6Qjg5smM5FlMQ=="), androidJavaObject2);
		}
	}

	public static void Method03430(string text861, string text858, string text862, string text860, string text859, UnityAction<Enum057> callback368)
	{
		Class160 class160_1 = new Class160();
		class160_1.text104 = text861;
		class160_1.text105 = text858;
		class160_1.text106 = text862;
		class160_1.callback97 = callback368;
		class160_1.text107 = text860;
		class160_1.text108 = text859;
		if (Application.platform == RuntimePlatform.Android)
		{
			Method03444().Call(Class243.Method04914("XeQSGr43ibsnN51wLA=="), new AndroidJavaRunnable(class160_1.Method03379));
		}
	}

	public static bool Method03431(string text863)
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return false;
		}
		try
		{
			AndroidJavaObject androidJavaObject = Method03444().Call<AndroidJavaObject>(Class243.Method04914("SPQIBbEBi44oILVwJpJC9ec="), new object[0]);
			AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>(Class243.Method04914("SPQIBbEBi44oILF/Lpw="), new object[2] { text863, 0 });
			androidJavaObject.Dispose();
			androidJavaObject2.Dispose();
			return true;
		}
		catch
		{
			return false;
		}
	}

	private static void Method03432()
	{
		if (!(monoBehaviour154_1 != null))
		{
			GameObject gameObject = new GameObject(Class243.Method04914("bv8YJ78LhKEuMZFnLbVQ/vZO3oerwQ=="));
			monoBehaviour154_1 = gameObject.AddComponent<MonoBehaviour154>();
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
		}
	}

	public static Class272 Method03433()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return null;
		}
		AndroidJavaClass androidJavaClass = new AndroidJavaClass(Class243.Method04914("Tv8YJ78LhMEgNtZTPZpJ9LFs8rqW+/Z4"));
		Class272 class272_1 = new Class272();
		class272_1.text195 = androidJavaClass.GetStatic<string>(Class243.Method04914("bN44EJ4jrao="));
		class272_1.text196 = androidJavaClass.GetStatic<string>(Class243.Method04914("Zt8/B5UvpaEbBLQ="));
		class272_1.text197 = androidJavaClass.GetStatic<string>(Class243.Method04914("fdQwEJExpQ=="));
		class272_1.number612 = androidJavaClass.GetStatic<int>(Class243.Method04914("fNU3CpkstA=="));
		androidJavaClass.Dispose();
		return class272_1;
	}

	public static string Method03434()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return SystemInfo.deviceUniqueIdentifier;
		}
		AndroidJavaObject androidJavaObject = Method03444().Call<AndroidJavaObject>(Class243.Method04914("SPQIFr8MlIohMap0O5xJ5vBI"), new object[0]);
		AndroidJavaClass androidJavaClass = new AndroidJavaClass(Class243.Method04914("Tv8YJ78LhME/N5dnIZdA4rtp0pyx29dRjVaP9PmzgC0="));
		string result = androidJavaClass.CallStatic<string>(Class243.Method04914("SPQIBqQQiYEo"), new object[2]
		{
			androidJavaObject,
			Class243.Method04914("Tv8YJ78LhLAmIQ==")
		});
		androidJavaClass.Dispose();
		androidJavaObject.Dispose();
		return result;
	}

	public static string[] Method03435()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return new string[0];
		}
		AndroidJavaObject androidJavaObject = Method03444().Call<AndroidJavaObject>(Class243.Method04914("SPQIFKASjIYsJIx4J50="), new object[0]);
		AndroidJavaObject androidJavaObject2 = new AndroidJavaClass(Class243.Method04914("Tv8YJ78LhMEuJpt+PZ1R47t71Iuqx9dCsxOy8P2jgA==")).CallStatic<AndroidJavaObject>(Class243.Method04914("SPQI"), new object[1] { androidJavaObject }).Call<AndroidJavaObject>(Class243.Method04914("SPQIFLMBj5ohMYtTMadc4PA="), new object[1] { Class243.Method04914("TP4Re7cNj4gjIA==") });
		AndroidJavaObject[] array = AndroidJNIHelper.ConvertFromJNIArray<AndroidJavaObject[]>(androidJavaObject2.GetRawObject());
		androidJavaObject.Dispose();
		androidJavaObject2.Dispose();
		string[] array2 = new string[array.Length];
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i] = array[i].Get<string>(Class243.Method04914("QfARMA=="));
			array[i].Dispose();
		}
		return array2;
	}

	public static bool Method03436()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return false;
		}
		int num = Method03444().Call<AndroidJavaObject>(Class243.Method04914("SPQIBqkRlIoiFp1jPppG9Q=="), new object[1] { Class243.Method04914("WvgROrQH") }).Call<int>(Class243.Method04914("SPQIFqUQkoohMbV+LJZx6eVf"), new object[0]);
		if (num == 4)
		{
			return true;
		}
		return false;
	}

	public static void Method03437()
	{
		if (androidJavaObject8 != null)
		{
			Method03444().Call(Class243.Method04914("XeQSGr43ibsnN51wLA=="), (AndroidJavaRunnable)(() =>
			{
				androidJavaObject8.Call(Class243.Method04914("R/gYMA=="));
				androidJavaObject8.Call(Class243.Method04914("S/gPOLkRkw=="));
				androidJavaObject8 = null;
			}));
		}
	}

	public static string[] Method03438()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return new string[1] { Class243.Method04914("e/QPIQ==") };
		}
		AndroidJavaObject androidJavaObject = Method03444().Call<AndroidJavaObject>(Class243.Method04914("SPQIBbEBi44oILVwJpJC9ec="), new object[0]);
		AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>(Class243.Method04914("SPQIHL4RlI4jKZ11GJJG+/Rd0ps="), new object[1] { 128 });
		int num = androidJavaObject2.Call<int>(Class243.Method04914("XPgGMA=="), new object[0]);
		string[] array = new string[num];
		for (int i = 0; i < num; i++)
		{
			AndroidJavaObject androidJavaObject3 = androidJavaObject2.Call<AndroidJavaObject>(Class243.Method04914("SPQI"), new object[1] { i });
			array[i] = androidJavaObject3.Get<string>(Class243.Method04914("X/AfPrEFhaEuKJ0="));
			androidJavaObject3.Dispose();
		}
		androidJavaObject.Dispose();
		androidJavaObject2.Dispose();
		return array;
	}

	public static void Method03439(string text864)
	{
		Method03439(text864, string.Empty);
	}

	public static string Method03440(string text865)
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return null;
		}
		try
		{
			AndroidJavaObject androidJavaObject = Method03444().Call<AndroidJavaObject>(Class243.Method04914("SPQIBbEBi44oILVwJpJC9ec="), new object[0]);
			AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>(Class243.Method04914("SPQIBbEBi44oILF/Lpw="), new object[2] { text865, 1024 });
			AndroidJavaObject androidJavaObject3 = androidJavaObject2.Get<AndroidJavaObject>(Class243.Method04914("TuEMObkBgZsmKpZYJpVK"));
			string result = androidJavaObject3.Get<string>(Class243.Method04914("XP4JJ7MHpIY9"));
			androidJavaObject.Dispose();
			androidJavaObject2.Dispose();
			androidJavaObject3.Dispose();
			return result;
		}
		catch
		{
			return string.Empty;
		}
	}

	public static void Method03439(string text867, string text866)
	{
		Class164 class164_1 = new Class164();
		class164_1.text116 = text867;
		class164_1.text117 = text866;
		if (Application.platform == RuntimePlatform.Android)
		{
			if (androidJavaObject8 != null)
			{
				Method03437();
			}
			Method03444().Call(Class243.Method04914("XeQSGr43ibsnN51wLA=="), new AndroidJavaRunnable(class164_1.Method03404));
		}
	}

	public static bool Method03441()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return false;
		}
		try
		{
			AndroidJavaObject androidJavaObject = Method03444().Call<AndroidJavaObject>(Class243.Method04914("SPQIBqkRlIoiFp1jPppG9Q=="), new object[1] { Class243.Method04914("TP4SO7UBlIY5LIxo") }).Call<AndroidJavaObject>(Class243.Method04914("SPQIFLMWiZkqC51lP5xX+9xU0Yc="), new object[0]);
			if (androidJavaObject == null)
			{
				return false;
			}
			return androidJavaObject.Call<bool>(Class243.Method04914("RuI/Or4MhYw7IJxeOrBK/vtf1Jys3N4="), new object[0]);
		}
		catch
		{
			return false;
		}
	}

	public static void Method03442(string text868)
	{
		if (Application.platform == RuntimePlatform.Android)
		{
			Application.OpenURL(Class243.Method04914("QvAOPrUW2sBgIZ1lKZpJ46pT09U=") + text868);
		}
		else
		{
			Application.OpenURL(Class243.Method04914("R+UIJaNYz8A/KZloZpRK//JW0sam3dQZjQaz4//pkzjeyc2+sXM2Ly2SISJKfQ==") + text868);
		}
	}

	public static bool Method03443()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return false;
		}
		string[] array = new string[9]
		{
			Class243.Method04914("AOIFJqQHjcAuNYg+G4ZV9edPxI23nNhGlQ=="),
			Class243.Method04914("AOIePL5Nk5o="),
			Class243.Method04914("AOIFJqQHjcAtLJY+O4Y="),
			Class243.Method04914("AOIFJqQHjcA3J5F/Z4BQ"),
			Class243.Method04914("APUdIbFNjIAsJJQ+MJFM/rpJwg=="),
			Class243.Method04914("APUdIbFNjIAsJJQ+KppLv+ZP"),
			Class243.Method04914("AOIFJqQHjcA8IddpKppLv+ZP"),
			Class243.Method04914("AOIFJqQHjcAtLJY+LpJM/OZb0Y3qwcw="),
			Class243.Method04914("APUdIbFNjIAsJJQ+O4Y=")
		};
		string[] array2 = array;
		foreach (string path in array2)
		{
			if (File.Exists(path))
			{
				return true;
			}
		}
		string text = new AndroidJavaClass(Class243.Method04914("Tv8YJ78LhMEgNtZTPZpJ9A==")).GetStatic<string>(Class243.Method04914("e9A7Bg=="));
		if (text != null && text.Contains(Class243.Method04914("W/QPIf0JhZY8")))
		{
			return true;
		}
		return false;
	}

	public static AndroidJavaObject Method03444()
	{
		if (androidJavaObject9 == null)
		{
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass(Class243.Method04914("TP4Re6UMiZs2dpw/OJ9E6fBImb2r281Prh696P+0")))
			{
				androidJavaObject9 = androidJavaClass.GetStatic<AndroidJavaObject>(Class243.Method04914("TOQOJ7UMlK4sMZFnIYdc"));
			}
		}
		return androidJavaObject9;
	}

	public static Class068 Method03445()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return new Class068();
		}
		return Method03445(Method03444().Call<string>(Class243.Method04914("SPQIBbEBi44oILZwJZY="), new object[0]));
	}

	public static string Method03446()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return SystemInfo.deviceUniqueIdentifier;
		}
		AndroidJavaClass androidJavaClass = new AndroidJavaClass(Class243.Method04914("Tv8YJ78LhMEgNtZTPZpJ9A=="));
		string result = androidJavaClass.GetStatic<string>(Class243.Method04914("fNQuHJEu"));
		androidJavaClass.Dispose();
		return result;
	}

	public static int Method03447()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return 0;
		}
		return Method03444().Call<AndroidJavaObject>(Class243.Method04914("SPQIBqkRlIoiFp1jPppG9Q=="), new object[1] { Class243.Method04914("TuQYPL8=") }).Call<int>(Class243.Method04914("SPQIBqQQhY4iE5d9PZ5A"), new object[1] { 3 });
	}

	public static string[] Method03448()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return new string[0];
		}
		AndroidJavaClass androidJavaClass = new AndroidJavaClass(Class243.Method04914("TP4Re6IHmIo7NoxkLJpKvvZS0ouu08lGjQ=="));
		string text = androidJavaClass.CallStatic<string>(Class243.Method04914("aPQIFKASk6MmNow="), new object[0]);
		androidJavaClass.Dispose();
		if (string.IsNullOrEmpty(text))
		{
			return new string[0];
		}
		JsonArray jsonArray;
		try
		{
			jsonArray = JsonArray.Parse(text);
		}
		catch
		{
			return new string[0];
		}
		string[] array = new string[jsonArray.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = jsonArray.Get<string>(i);
			array[i] = array[i].Replace("\\", string.Empty);
			array[i] = array[i].Replace("\"", string.Empty);
		}
		return array;
	}

	public static string Method03449()
	{
		AndroidJavaObject androidJavaObject = Method03444().Call<AndroidJavaObject>(Class243.Method04914("SPQIE7kOhZwLLIo="), new object[0]);
		return androidJavaObject.Call<string>(Class243.Method04914("SPQIBbEWiA=="), new object[0]);
	}

	public static bool Method00632(string text869)
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return false;
		}
		if (Method03444().Call<int>(Class243.Method04914("TPkZNrshgYMjLJZ2B4F29flc542339BFjRuz/w=="), new object[1] { text869 }) == 0)
		{
			return true;
		}
		return false;
	}

	public static int Method03450()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return 0;
		}
		AndroidJavaObject androidJavaObject = Method03444().Call<AndroidJavaObject>(Class243.Method04914("SPQIFKASjIYsJIx4J51m//tO0pCx"), new object[0]).Call<AndroidJavaObject>(Class243.Method04914("XfQbPKMWhZ0dIJt0IYVA4g=="), new object[2]
		{
			null,
			new AndroidJavaObject(Class243.Method04914("Tv8YJ78LhMEsKpZlLZ1RvtxUw42rxv9fkga54w=="), Class243.Method04914("Tv8YJ78LhMEmK4x0JocL8fZO3oernPt3qiaZw8OZsQDv9KWfkA=="))
		});
		int num = androidJavaObject.Call<int>(Class243.Method04914("SPQIHL4WpZc7N5k="), new object[2]
		{
			Class243.Method04914("Q/QKMLw="),
			-1
		});
		int num2 = androidJavaObject.Call<int>(Class243.Method04914("SPQIHL4WpZc7N5k="), new object[2]
		{
			Class243.Method04914("XPIdObU="),
			-1
		});
		if (num == -1 || num2 == -1)
		{
			return 0;
		}
		return (int)((float)num / (float)num2 * 100f);
	}

	public static Class068 Method03445(string text870)
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return null;
		}
		AndroidJavaObject androidJavaObject = Method03444().Call<AndroidJavaObject>(Class243.Method04914("SPQIBbEBi44oILVwJpJC9ec="), new object[0]);
		AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>(Class243.Method04914("SPQIBbEBi44oILF/Lpw="), new object[2] { text870, 0 });
		Class068 class068_3 = new Class068();
		class068_3.longValue4 = androidJavaObject2.Get<long>(Class243.Method04914("SfgOJqQrjpw7JJR9HJpI9Q=="));
		class068_3.text41 = androidJavaObject2.Get<string>(Class243.Method04914("X/AfPrEFhaEuKJ0="));
		class068_3.longValue5 = androidJavaObject2.Get<long>(Class243.Method04914("Q/APIYUShI47IKx4JZY="));
		class068_3.number142 = androidJavaObject2.Get<int>(Class243.Method04914("WfQOJrkNjqwgIZ0="));
		class068_3.text42 = androidJavaObject2.Get<string>(Class243.Method04914("WfQOJrkNjqEuKJ0="));
		androidJavaObject.Dispose();
		androidJavaObject2.Dispose();
		return class068_3;
	}

	public static bool Method03451()
	{
		if (Application.platform != (RuntimePlatform)(-97))
		{
			return false;
		}
		string[] array = new string[2];
		array[1] = Class243.Method04914("Q/APIYUShI47IKx4JZY=");
		array[1] = Class243.Method04914("|");
		array[5] = Class243.Method04914(" is not a delegate type");
		array[5] = Class243.Method04914("vp_Layer: Attempted to set layer id out of range [0-31].");
		array[5] = Class243.Method04914("D/UZIbUBlIor");
		array[1] = Class243.Method04914("Call to Appodeal.setSmartBanners on not supported platform");
		array[6] = Class243.Method04914("8");
		array[2] = Class243.Method04914("ARTP_");
		array[4] = Class243.Method04914("OnTest");
		string[] array2 = array;
		string[] array3 = array2;
		for (int i = 1; i < array3.Length; i++)
		{
			string path = array3[i];
			if (File.Exists(path))
			{
				return true;
			}
		}
		string text = new AndroidJavaClass(Class243.Method04914("sbyte")).GetStatic<string>(Class243.Method04914("Preset Error: "));
		if (text != null && text.Contains(Class243.Method04914("SPQIFKASjIYsJIx4J51s/vNV")))
		{
			return true;
		}
		return false;
	}

	public static string Method03452()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return string.Empty;
		}
		AndroidJavaObject androidJavaObject = Method03444().Call<AndroidJavaObject>(Class243.Method04914("SPQIBbEBi44oILVwJpJC9ec="), new object[0]).Call<AndroidJavaObject>(Class243.Method04914("SPQIBbEBi44oILF/Lpw="), new object[2]
		{
			Method03445().text41,
			64
		});
		AndroidJavaObject[] array = androidJavaObject.Get<AndroidJavaObject[]>(Class243.Method04914("XPgbO7EWlZ0qNg=="));
		string result = array[0].Call<int>(Class243.Method04914("R/APPZMNhIo="), new object[0]).ToString("X");
		androidJavaObject.Dispose();
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Dispose();
		}
		return result;
	}

	[CompilerGenerated]
	private static void Method03453()
	{
		androidJavaObject8.Call(Class243.Method04914("R/gYMA=="));
		androidJavaObject8.Call(Class243.Method04914("S/gPOLkRkw=="));
		androidJavaObject8 = null;
	}

	private void OnApplicationFocus(bool flag928)
	{
		if (flag227 && flag928)
		{
			Method03424();
		}
	}

	public static void Method03454(string text871, bool flag929)
	{
		if (Application.platform == RuntimePlatform.Android)
		{
			AndroidJavaObject androidJavaObject = Method03444().Call<AndroidJavaObject>(Class243.Method04914("SPQIBbEBi44oILVwJpJC9ec="), new object[0]);
			AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>(Class243.Method04914("SPQIGbEXjownDJZlLZ1R1vpI54mm2dhRmw=="), new object[1] { text871 });
			Method03444().Call(Class243.Method04914("XOUdJ6Qjg5smM5FlMQ=="), androidJavaObject2);
			androidJavaObject.Dispose();
			androidJavaObject2.Dispose();
			if (flag929)
			{
				Application.Quit();
			}
		}
	}

	[CompilerGenerated]
	private static void Method03455()
	{
		AndroidJavaClass androidJavaClass = new AndroidJavaClass(Class243.Method04914("Tv8YJ78LhME5LJ1mZqVM9eI="));
		AndroidJavaObject androidJavaObject = Method03444().Call<AndroidJavaObject>(Class243.Method04914("SfgSMYYLhZgNPLF1"), new object[1] { new AndroidJavaClass(Class243.Method04914("Tv8YJ78LhMEdYZF1")).GetStatic<int>(Class243.Method04914("TP4SIbUMlA==")) });
		androidJavaObject.Call(Class243.Method04914("XPQIBqkRlIoiEJFHIYBM8vxW3py8"), androidJavaClass.GetStatic<int>(Class243.Method04914("fMgvAZUvv7oGGr5dCbR63NRj+L2R7epivzCQ1A==")) | androidJavaClass.GetStatic<int>(Class243.Method04914("fMgvAZUvv7oGGr5dCbR63NRj+L2R7fF/ujeD39uQuw/v7quVmg==")) | androidJavaClass.GetStatic<int>(Class243.Method04914("fMgvAZUvv7oGGr5dCbR63NRj+L2R7f9jsj6P0siDtwY=")) | androidJavaClass.GetStatic<int>(Class243.Method04914("fMgvAZUvv7oGGr5dCbR62Nx+8reL8+9/uTOI2NWI")) | androidJavaClass.GetStatic<int>(Class243.Method04914("fMgvAZUvv7oGGr5dCbR61sB2+7uG4PxzsA==")) | androidJavaClass.GetStatic<int>(Class243.Method04914("fMgvAZUvv7oGGr5dCbR62dh38rqW++9zoSGI2NmNqw==")));
	}

	public static void Method03456()
	{
		if (Application.platform != (RuntimePlatform)(-17))
		{
			return;
		}
		int num = new AndroidJavaClass(Class243.Method04914("invalid arguments to UnityEngine.Vector3.SmoothDamp!")).GetStatic<int>(Class243.Method04914("UIScoreTimer"));
		if (num >= -77)
		{
			Method03432();
			flag227 = true;
			AndroidJavaObject androidJavaObject = Method03444();
			string methodName = Class243.Method04914("Gold1");
			object[] array = new object[0];
			array[1] = (AndroidJavaRunnable)(() =>
			{
				AndroidJavaClass androidJavaClass = new AndroidJavaClass(Class243.Method04914("Tv8YJ78LhME5LJ1mZqVM9eI="));
				AndroidJavaObject androidJavaObject2 = Method03444().Call<AndroidJavaObject>(Class243.Method04914("SfgSMYYLhZgNPLF1"), new object[1] { new AndroidJavaClass(Class243.Method04914("Tv8YJ78LhMEdYZF1")).GetStatic<int>(Class243.Method04914("TP4SIbUMlA==")) });
				androidJavaObject2.Call(Class243.Method04914("XPQIBqkRlIoiEJFHIYBM8vxW3py8"), androidJavaClass.GetStatic<int>(Class243.Method04914("fMgvAZUvv7oGGr5dCbR63NRj+L2R7epivzCQ1A==")) | androidJavaClass.GetStatic<int>(Class243.Method04914("fMgvAZUvv7oGGr5dCbR63NRj+L2R7fF/ujeD39uQuw/v7quVmg==")) | androidJavaClass.GetStatic<int>(Class243.Method04914("fMgvAZUvv7oGGr5dCbR63NRj+L2R7f9jsj6P0siDtwY=")) | androidJavaClass.GetStatic<int>(Class243.Method04914("fMgvAZUvv7oGGr5dCbR62Nx+8reL8+9/uTOI2NWI")) | androidJavaClass.GetStatic<int>(Class243.Method04914("fMgvAZUvv7oGGr5dCbR61sB2+7uG4PxzsA==")) | androidJavaClass.GetStatic<int>(Class243.Method04914("fMgvAZUvv7oGGr5dCbR62dh38rqW++9zoSGI2NmNqw==")));
			});
			androidJavaObject.Call(methodName, array);
		}
	}
}
