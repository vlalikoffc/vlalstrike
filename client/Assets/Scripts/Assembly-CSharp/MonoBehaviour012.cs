using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour012 : MonoBehaviour109
{
	public MonoBehaviour105[] arrayOfMonoBehaviour105_1;

	public Color32[] arrayOfColor1;

	public int number36;

	public MeshFilter meshFilter1;

	private System.Random random2 = new System.Random(5);

	private int[] arrayOfNumber2 = new int[2];

	private float number37 = 5f;

	[CompilerGenerated]
	private static TimerManager.Callback callback12;

	[Attribute012]
	private void Method00508(Class067 class067_8)
	{
		Method00508();
	}

	private void Method00350(Struct016 struct016_6)
	{
		if (MonoBehaviour309.Method05578() == Enum017.PlayRound)
		{
			if (struct016_6.number293 != -MonoBehaviour403.int1)
			{
				return;
			}
			Class033.Method01085().Method01795();
			Class075.Method01795();
			MonoBehaviour256.Method00212(struct016_6);
			Vector3 vector = Class243.Method04907(MonoBehaviour309.Method01085().transform11.position, struct016_6.vector3_59);
			MonoBehaviour282.Method05246(Enum097.Dead, MonoBehaviour309.Method01085().monoBehaviour041_1.Method05069().position, MonoBehaviour309.Method01085().monoBehaviour041_1.Method05069().eulerAngles, vector * MonoBehaviour403.int100);
			MonoBehaviour309.monoBehaviour383_6.Method06569(vector, struct016_6.flag197);
			Method02695().Method01184("CheckPlayers", PhotonTargets.MasterClient);
			TimerManager.In(MonoBehaviour403.int3, () =>
			{
				if (MonoBehaviour309.Method01085().flag54)
				{
					MonoBehaviour282.Method05246(Enum097.Spectate);
				}
			});
		}
		else
		{
			Method00508();
		}
	}

	private void Method00509()
	{
		for (byte b = 0; b < arrayOfMonoBehaviour105_1.Length; b++)
		{
			if (arrayOfMonoBehaviour105_1[b].Method00901().name != number36.ToString())
			{
				arrayOfMonoBehaviour105_1[b].Method00901().SetActive(false);
			}
		}
		arrayOfNumber2[MonoBehaviour403.int1] = TimerManager.In(MonoBehaviour403.int2, Method00517);
	}

	private void Method00508()
	{
		if (Class033.Method01085().Method05803() != Enum092.None)
		{
			MonoBehaviour096.Method02528(Enum104.Pistol, MonoBehaviour403.int0);
			MonoBehaviour096.Method02528(Enum104.Rifle, MonoBehaviour403.int0);
			MonoBehaviour025 monoBehaviour025_14 = MonoBehaviour309.Method01085();
			monoBehaviour025_14.Method00847(MonoBehaviour403.int100);
			MonoBehaviour282.Method05246(Enum097.None);
			MonoBehaviour251 monoBehaviour251_6 = MonoBehaviour044.Method01368(Enum092.Blue);
			MonoBehaviour309.monoBehaviour383_6.Method06596(monoBehaviour251_6.Method04809(), new Vector3(MonoBehaviour403.int0, UnityEngine.Random.Range(MonoBehaviour403.int0, MonoBehaviour403.int360), MonoBehaviour403.int0));
			monoBehaviour025_14.monoBehaviour408_1.Method06855(Enum104.Knife);
		}
	}

	private void Start()
	{
		Method02695().Method03784("OnCreatePlayer", Method00508);
		Method02695().Method03784("PhotonStartRound", Method00526);
		Method02695().Method03784("OnFinishRound", Method00522);
		Method02695().Method03784("CheckPlayers", Method00513);
		Method02695().Method03784("OnWinPlayer", Method00516);
		MonoBehaviour417.Method06972(false);
		MonoBehaviour309.cryptoFloat32 = CryptoFloat.Method00074(MonoBehaviour403.float02);
		MonoBehaviour019.Method00713("Display");
		MonoBehaviour282.Method05246(Enum097.Static);
		MonoBehaviour039.flag109 = true;
		MonoBehaviour309.flag426 = false;
		MonoBehaviour096.Method02528(Enum104.Pistol, MonoBehaviour403.int0);
		MonoBehaviour096.Method02528(Enum104.Rifle, MonoBehaviour403.int0);
		MonoBehaviour282.Method05249().transform104.GetComponent<Camera>().renderingPath = RenderingPath.Forward;
		TimerManager.In(MonoBehaviour403.float05, () =>
		{
			MonoBehaviour025.monoBehaviour025_3.camera4.renderingPath = RenderingPath.Forward;
			MonoBehaviour025.monoBehaviour025_3.flag67 = true;
			MonoBehaviour025.monoBehaviour025_3.number64 = 15f;
			MonoBehaviour025.monoBehaviour025_3.Method00863();
			MonoBehaviour309.Method05570(Enum092.Blue);
			if (Class033.Method00622())
			{
				Method00520();
			}
			else if (MonoBehaviour309.Method01085().flag54)
			{
				MonoBehaviour282.Method05246(Enum097.Spectate);
			}
		});
		MonoBehaviour005.Method00372<Struct016>("DeadPlayer", Method00350);
	}

	private void Method00510()
	{
		if (Class033.Method01085().Method05803() != Enum092.None)
		{
			MonoBehaviour096.Method02528((Enum104)0, MonoBehaviour403.int0);
			MonoBehaviour096.Method02528(Enum104.Rifle, MonoBehaviour403.int0);
			MonoBehaviour025 monoBehaviour025_15 = MonoBehaviour309.Method01085();
			monoBehaviour025_15.Method00847(MonoBehaviour403.int100);
			MonoBehaviour282.Method05241(Enum097.Dead, new object[0]);
			MonoBehaviour251 monoBehaviour251_7 = MonoBehaviour044.Method01376(Enum092.None);
			MonoBehaviour309.monoBehaviour383_6.Method06596(monoBehaviour251_7.Method04812(), new Vector3(MonoBehaviour403.int0, UnityEngine.Random.Range(MonoBehaviour403.int0, MonoBehaviour403.int360), MonoBehaviour403.int0));
			monoBehaviour025_15.monoBehaviour408_1.Method06855(Enum104.Knife);
		}
	}

	private void Method00511()
	{
		for (int i = MonoBehaviour403.int0; i < arrayOfMonoBehaviour105_1.Length; i++)
		{
			arrayOfMonoBehaviour105_1[i].Method00901().SetActive(true);
		}
	}

	private void Method00512()
	{
		MonoBehaviour256.Method00212(Class214.Method00607("first", false), true);
		TimerManager.In(MonoBehaviour403.int4, () =>
		{
			if (MonoBehaviour309.Method05578() == Enum017.WaitPlayer)
			{
				if (Class033.Method01089().Length <= MonoBehaviour403.int1)
				{
					Method00530();
				}
				else
				{
					TimerManager.In(MonoBehaviour403.int4, () =>
					{
						Method00523();
					});
				}
			}
		});
	}

	private void Method00513()
	{
		if (!Class033.Method00622() || MonoBehaviour309.Method05578() == Enum017.EndRound)
		{
			return;
		}
		Class012[] array = Class033.Method01089();
		Class012 class012_186 = null;
		for (int i = MonoBehaviour403.int0; i < array.Length; i++)
		{
			if (!array[i].Method03917())
			{
				if (class012_186 != null)
				{
					return;
				}
				class012_186 = array[i];
			}
		}
		if (class012_186 != null)
		{
			MonoBehaviour365.Method00212(class012_186.Method00596() + " [@]", false, MonoBehaviour403.int5, "Win");
			Method02695().Method01184("OnFinishRound", PhotonTargets.All);
			Method02695().Method01184("OnWinPlayer", class012_186);
		}
	}

	private void OnPhotonPlayerDisconnected(Class012 class012_31)
	{
		if (Class033.Method00622())
		{
			Method00513();
		}
	}

	[CompilerGenerated]
	private void Method00514()
	{
		MonoBehaviour025.monoBehaviour025_3.camera4.renderingPath = RenderingPath.Forward;
		MonoBehaviour025.monoBehaviour025_3.flag67 = true;
		MonoBehaviour025.monoBehaviour025_3.number64 = 15f;
		MonoBehaviour025.monoBehaviour025_3.Method00863();
		MonoBehaviour309.Method05570(Enum092.Blue);
		if (Class033.Method00622())
		{
			Method00520();
		}
		else if (MonoBehaviour309.Method01085().flag54)
		{
			MonoBehaviour282.Method05246(Enum097.Spectate);
		}
	}

	[Attribute012]
	private void Method00513(Class067 class067_9)
	{
		Method00513();
	}

	[CompilerGenerated]
	private void Method00515()
	{
		if (MonoBehaviour309.Method05578() != Enum017.WaitPlayer)
		{
			return;
		}
		if (Class033.Method01089().Length <= MonoBehaviour403.int1)
		{
			Method00530();
			return;
		}
		TimerManager.In(MonoBehaviour403.int4, () =>
		{
			Method00523();
		});
	}

	private void OnDisable()
	{
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Remove(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
		Class033.delegate016_3 = (Class033.Delegate016)Delegate.Remove(Class033.delegate016_3, new Class033.Delegate016(OnPhotonPlayerDisconnected));
	}

	private void Method00516()
	{
		Class033.Method01085().Method01792();
		Class075.Method01784(MonoBehaviour403.int12);
		Class075.Method01796(MonoBehaviour403.int10);
	}

	private void Method00517()
	{
		Method00511();
		Method00518();
		number36 = random2.Next(MonoBehaviour403.int0, arrayOfColor1.Length);
		Method00524();
		number37 -= MonoBehaviour403.float01;
		number37 = Mathf.Clamp(number37, 2f, 5f);
		arrayOfNumber2[MonoBehaviour403.int0] = TimerManager.In(number37, Method00509);
		MonoBehaviour350.Method06071().Method02946(new Color32((byte)(arrayOfColor1[number36].r - 40), (byte)(arrayOfColor1[number36].g - 40), (byte)(arrayOfColor1[number36].b - 40), byte.MaxValue));
		MonoBehaviour350.Method06058(number37);
	}

	private void OnPhotonPlayerConnected(Class012 class012_32)
	{
		if (Class033.Method00622())
		{
			MonoBehaviour309.Method05567(class012_32);
		}
	}

	private void Method00518()
	{
		Color32[] array = new Color32[arrayOfMonoBehaviour105_1[MonoBehaviour403.int0].Method02655().mesh.vertices.Length];
		for (int i = MonoBehaviour403.int0; i < arrayOfMonoBehaviour105_1.Length; i++)
		{
			int num = random2.Next(MonoBehaviour403.int0, arrayOfColor1.Length);
			for (int j = MonoBehaviour403.int0; j < array.Length; j++)
			{
				array[j] = arrayOfColor1[num];
			}
			arrayOfMonoBehaviour105_1[i].Method02655().mesh.colors32 = array;
			arrayOfMonoBehaviour105_1[i].Method00901().name = num.ToString();
		}
	}

	private void OnEnable()
	{
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Combine(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
		Class033.delegate016_3 = (Class033.Delegate016)Delegate.Combine(Class033.delegate016_3, new Class033.Delegate016(OnPhotonPlayerDisconnected));
	}

	[CompilerGenerated]
	private void Method00519()
	{
		Method00523();
	}

	private void Method00520()
	{
		MonoBehaviour005.Method00376("WaitPlayer");
		MonoBehaviour309.Method05568(Enum017.WaitPlayer);
		Method00530();
		Method00508();
	}

	[CompilerGenerated]
	private static void Method00521()
	{
		if (MonoBehaviour309.Method01085().flag54)
		{
			MonoBehaviour282.Method05246(Enum097.Spectate);
		}
	}

	[Attribute012]
	private void Method00522(Class067 class067_10)
	{
		MonoBehaviour309.Method05568(Enum017.EndRound);
		MonoBehaviour350.Method06068();
		TimerManager.Cancel(arrayOfNumber2);
		float delay = (float)MonoBehaviour403.int8 - (float)(Class033.Method01119() - class067_10.Method01684());
		TimerManager.In(delay, () =>
		{
			Method00523();
		});
	}

	private void Method00523()
	{
		if (Class033.Method01089().Length <= MonoBehaviour403.int1)
		{
			Method00520();
		}
		else if (Class033.Method00622())
		{
			MonoBehaviour309.Method05568(Enum017.PlayRound);
			Class315 class315_15 = Method02695().Method03553();
			class315_15.Method05060(UnityEngine.Random.Range(0, 100000));
			Method02695().Method01184("PhotonStartRound", PhotonTargets.All, class315_15);
		}
	}

	private void Method00524()
	{
		Color32[] array = new Color32[meshFilter1.mesh.vertices.Length];
		for (int i = MonoBehaviour403.int0; i < array.Length; i++)
		{
			array[i] = arrayOfColor1[number36];
		}
		meshFilter1.mesh.colors32 = array;
	}

	private void Method00525(Class067 class067_11)
	{
		Method00513();
	}

	[Attribute012]
	private void Method00526(Class067 class067_12)
	{
		int seed = class067_12.Method01687();
		random2 = new System.Random(seed);
		number37 = MonoBehaviour403.int5;
		Method00508();
		Method00517();
	}

	[CompilerGenerated]
	private void Method00527()
	{
		Method00523();
	}

	private void Method00528()
	{
		MonoBehaviour005.Method00376("NameID_");
		MonoBehaviour309.Method05568(Enum017.WaitPlayer);
		Method00530();
		Method00508();
	}

	private void Method00529(Class067 class067_13)
	{
		int seed = class067_13.Method01687();
		random2 = new System.Random(seed);
		number37 = MonoBehaviour403.int5;
		Method00508();
		Method00517();
	}

	private void Method00530()
	{
		MonoBehaviour256.Method00212(Class214.Method00607("Waiting for other players"), true);
		TimerManager.In(MonoBehaviour403.int4, () =>
		{
			if (MonoBehaviour309.Method05578() == Enum017.WaitPlayer)
			{
				if (Class033.Method01089().Length <= MonoBehaviour403.int1)
				{
					Method00530();
				}
				else
				{
					TimerManager.In(MonoBehaviour403.int4, () =>
					{
						Method00523();
					});
				}
			}
		});
	}

	[Attribute012]
	private void Method00516(Class067 class067_14)
	{
		Method00516();
	}
}
