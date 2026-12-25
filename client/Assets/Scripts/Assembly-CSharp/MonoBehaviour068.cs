using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using DG.Tweening;
using UnityEngine;

public class MonoBehaviour068 : MonoBehaviour
{
	[Serializable]
	public class DataClass
	{
		public int weapon;

		public int skin;

		public int[] stickers;

		public int firestat;

		public Enum092 team;

		public int handSkin;
	}

	[Serializable]
	public class MotionClass
	{
		public CryptoVector3 RecoilPosition = CryptoVector3.Method00074(new Vector3(0f, 0f, -0.035f));

		public CryptoVector3 RecoilRotation = CryptoVector3.Method00074(new Vector3(-10f, 0f, 0f));
	}

	[Serializable]
	public class FireReloadSettings
	{
		public CryptoBool Enabled;

		public CryptoFloat Delay = CryptoFloat.Method00074(0.2f);

		public CryptoFloat Duration = CryptoFloat.Method00074(0.5f);

		public CryptoInt Force = CryptoInt.Method00074(60);

		public CryptoVector3 Position;

		public CryptoVector3 Rotation;
	}

	[Serializable]
	public class KnifeSettings
	{
		public CryptoBool Enabled;

		public CryptoFloat Delay = CryptoFloat.Method00074(0.1f);

		public CryptoInt DelayForce = CryptoInt.Method00074(50);

		public CryptoVector3 DelayPosition;

		public CryptoVector3 DelayRotation;

		public CryptoFloat AttackDuration = CryptoFloat.Method00074(0.2f);

		public CryptoInt AttackForce = CryptoInt.Method00074(50);

		public CryptoVector3 AttackPosition;

		public CryptoVector3 AttackRotation;
	}

	[Serializable]
	public class FireStatSettings
	{
		[Class063]
		public bool Enabled;

		public GameObject Target;

		public MonoBehaviour162[] Counters;
	}

	[Serializable]
	public class InspectWeaponSettings
	{
		[Serializable]
		public class InspectWeaponList
		{
			public float Duration = 0.5f;

			public Vector3 Position;

			public Vector3 Rotation;
		}

		[Class063]
		public bool Active;

		public Transform HidePrefab;

		public InspectWeaponList[] List;

		[Class063]
		public float DefaultPosition;

		public Tweener Tween;
	}

	[Serializable]
	public class ShellSettings
	{
		public bool Enable;

		public bool DoubleWeapon;

		public ParticleSystem[] Prefabs;
	}

	[Serializable]
	public class DoubleWeaponClass
	{
		public CryptoBool Enabled;

		public MonoBehaviour273 RightWeapon;

		public MonoBehaviour273 LeftWeapon;

		public MuzzleSettings RightMuzzle;

		public MuzzleSettings LeftMuzzle;

		[Class063]
		public bool Toogle;
	}

	[Serializable]
	public class ReloadWeaponClass
	{
		public CryptoVector3 ReloadPosition;

		public CryptoVector3 ReloadRotation;
	}

	[Serializable]
	public class BulletPrefab
	{
		public bool Enabled;

		public string Prefab;

		public Vector3 Position;

		public float Force = 150f;
	}

	[Serializable]
	public class MuzzleSettings
	{
		public bool enabled = true;

		public Transform transform;

		public MeshRenderer meshRenderer;
	}

	private sealed class Class086 : IDisposable, IEnumerator, IEnumerator<object>
	{
		internal int number172;

		internal int number173;

		internal object value16;

		internal MonoBehaviour068 monoBehaviour068_1;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002Eget_Current();
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return value16;
			}
		}

		internal void Method01955()
		{
			if (monoBehaviour068_1.inspectWeaponSettings1.Active)
			{
				monoBehaviour068_1.inspectWeaponSettings1.HidePrefab.gameObject.SetActive(false);
			}
		}

		public void Method01956()
		{
			number173 = -1;
		}

		public void Method01957()
		{
			number173 = -1;
		}

		[DebuggerHidden]
		public void Reset()
		{
			throw new NotSupportedException();
		}

		[SpecialName]
		private object Method01199()
		{
			return value16;
		}

		[DebuggerHidden]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002Eget_Current()
		{
			return value16;
		}

		public bool Method01958()
		{
			uint uintValue55 = (uint)number173;
			number173 = -1;
			switch (uintValue55)
			{
			case 0u:
				if (monoBehaviour068_1.inspectWeaponSettings1.HidePrefab != null)
				{
					if (monoBehaviour068_1.inspectWeaponSettings1.DefaultPosition == (float)MonoBehaviour403.int0)
					{
						monoBehaviour068_1.inspectWeaponSettings1.DefaultPosition = monoBehaviour068_1.inspectWeaponSettings1.HidePrefab.localPosition.y;
					}
					monoBehaviour068_1.inspectWeaponSettings1.Tween = monoBehaviour068_1.inspectWeaponSettings1.HidePrefab.DOLocalMoveY(-MonoBehaviour403.int1, MonoBehaviour403.float05, true);
					if (!monoBehaviour068_1.nTimer3.Contains("c# exception:"))
					{
						monoBehaviour068_1.nTimer3.Create("\\a", MonoBehaviour403.float05, Method01960);
					}
					monoBehaviour068_1.nTimer3.In(".");
				}
				number172 = 0;
				goto IL_0237;
			case 1u:
				number172++;
				goto IL_0237;
			case 2u:
				if (monoBehaviour068_1.inspectWeaponSettings1.Active)
				{
					monoBehaviour068_1.inspectWeaponSettings1.HidePrefab.gameObject.SetActive(false);
					monoBehaviour068_1.inspectWeaponSettings1.Tween = monoBehaviour068_1.inspectWeaponSettings1.HidePrefab.DOLocalMoveY(monoBehaviour068_1.inspectWeaponSettings1.DefaultPosition, MonoBehaviour403.float02);
					value16 = new WaitForSeconds(MonoBehaviour403.float02);
					number173 = 0;
					break;
				}
				goto IL_0398;
			case 3u:
				if (monoBehaviour068_1.inspectWeaponSettings1.Active)
				{
					monoBehaviour068_1.inspectWeaponSettings1.Active = false;
				}
				goto IL_0398;
			default:
				{
					return false;
				}
				IL_0237:
				if (number172 < monoBehaviour068_1.inspectWeaponSettings1.List.Length)
				{
					if (monoBehaviour068_1.inspectWeaponSettings1.Active)
					{
						monoBehaviour068_1.monoBehaviour371_1.Method06392();
						if (CryptoBool.Method00074(monoBehaviour068_1.doubleWeaponClass1.Enabled))
						{
							monoBehaviour068_1.doubleWeaponClass1.RightWeapon.Method01267();
							monoBehaviour068_1.doubleWeaponClass1.LeftWeapon.Method01267();
						}
						monoBehaviour068_1.monoBehaviour371_1.Method01728(monoBehaviour068_1.inspectWeaponSettings1.List[number172].Position, monoBehaviour068_1.inspectWeaponSettings1.List[number172].Rotation, (int)(monoBehaviour068_1.inspectWeaponSettings1.List[number172].Duration * (float)MonoBehaviour403.int60));
						value16 = new WaitForSeconds(monoBehaviour068_1.inspectWeaponSettings1.List[number172].Duration);
						number173 = 0;
						break;
					}
					goto case 1u;
				}
				if (monoBehaviour068_1.inspectWeaponSettings1.HidePrefab != null)
				{
					if (monoBehaviour068_1.inspectWeaponSettings1.Active)
					{
						value16 = new WaitForSeconds(monoBehaviour068_1.inspectWeaponSettings1.List[monoBehaviour068_1.inspectWeaponSettings1.List.Length - MonoBehaviour403.int1].Duration * MonoBehaviour403.float015 + MonoBehaviour403.float02);
						number173 = 0;
						break;
					}
				}
				else
				{
					monoBehaviour068_1.inspectWeaponSettings1.Active = false;
				}
				goto IL_0398;
				IL_0398:
				number173 = -1;
				goto default;
			}
			return true;
		}

		public void Method01959()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		public void Dispose()
		{
			number173 = -1;
		}

		public bool MoveNext()
		{
			uint uintValue56 = (uint)number173;
			number173 = -1;
			switch (uintValue56)
			{
			case 0u:
				if (monoBehaviour068_1.inspectWeaponSettings1.HidePrefab != null)
				{
					if (monoBehaviour068_1.inspectWeaponSettings1.DefaultPosition == (float)MonoBehaviour403.int0)
					{
						monoBehaviour068_1.inspectWeaponSettings1.DefaultPosition = monoBehaviour068_1.inspectWeaponSettings1.HidePrefab.localPosition.y;
					}
					monoBehaviour068_1.inspectWeaponSettings1.Tween = monoBehaviour068_1.inspectWeaponSettings1.HidePrefab.DOLocalMoveY(-MonoBehaviour403.int1, MonoBehaviour403.float05);
					if (!monoBehaviour068_1.nTimer3.Contains("InspectWeapon"))
					{
						monoBehaviour068_1.nTimer3.Create("InspectWeapon", MonoBehaviour403.float05, Method01955);
					}
					monoBehaviour068_1.nTimer3.In("InspectWeapon");
				}
				number172 = 0;
				goto IL_0237;
			case 1u:
				number172++;
				goto IL_0237;
			case 2u:
				if (monoBehaviour068_1.inspectWeaponSettings1.Active)
				{
					monoBehaviour068_1.inspectWeaponSettings1.HidePrefab.gameObject.SetActive(true);
					monoBehaviour068_1.inspectWeaponSettings1.Tween = monoBehaviour068_1.inspectWeaponSettings1.HidePrefab.DOLocalMoveY(monoBehaviour068_1.inspectWeaponSettings1.DefaultPosition, MonoBehaviour403.float02);
					value16 = new WaitForSeconds(MonoBehaviour403.float02);
					number173 = 3;
					break;
				}
				goto IL_0398;
			case 3u:
				if (monoBehaviour068_1.inspectWeaponSettings1.Active)
				{
					monoBehaviour068_1.inspectWeaponSettings1.Active = false;
				}
				goto IL_0398;
			default:
				{
					return false;
				}
				IL_0237:
				if (number172 < monoBehaviour068_1.inspectWeaponSettings1.List.Length)
				{
					if (monoBehaviour068_1.inspectWeaponSettings1.Active)
					{
						monoBehaviour068_1.monoBehaviour371_1.Method01267();
						if (CryptoBool.Method00074(monoBehaviour068_1.doubleWeaponClass1.Enabled))
						{
							monoBehaviour068_1.doubleWeaponClass1.RightWeapon.Method01267();
							monoBehaviour068_1.doubleWeaponClass1.LeftWeapon.Method01267();
						}
						monoBehaviour068_1.monoBehaviour371_1.Method01728(monoBehaviour068_1.inspectWeaponSettings1.List[number172].Position, monoBehaviour068_1.inspectWeaponSettings1.List[number172].Rotation, (int)(monoBehaviour068_1.inspectWeaponSettings1.List[number172].Duration * (float)MonoBehaviour403.int60));
						value16 = new WaitForSeconds(monoBehaviour068_1.inspectWeaponSettings1.List[number172].Duration);
						number173 = 1;
						break;
					}
					goto case 1u;
				}
				if (monoBehaviour068_1.inspectWeaponSettings1.HidePrefab != null)
				{
					if (monoBehaviour068_1.inspectWeaponSettings1.Active)
					{
						value16 = new WaitForSeconds(monoBehaviour068_1.inspectWeaponSettings1.List[monoBehaviour068_1.inspectWeaponSettings1.List.Length - MonoBehaviour403.int1].Duration * MonoBehaviour403.float015 + MonoBehaviour403.float02);
						number173 = 2;
						break;
					}
				}
				else
				{
					monoBehaviour068_1.inspectWeaponSettings1.Active = false;
				}
				goto IL_0398;
				IL_0398:
				number173 = -1;
				goto default;
			}
			return true;
		}

		public bool Method00741()
		{
			uint uintValue57 = (uint)number173;
			number173 = -1;
			switch (uintValue57)
			{
			case 0u:
				if (monoBehaviour068_1.inspectWeaponSettings1.HidePrefab != null)
				{
					if (monoBehaviour068_1.inspectWeaponSettings1.DefaultPosition == (float)MonoBehaviour403.int0)
					{
						monoBehaviour068_1.inspectWeaponSettings1.DefaultPosition = monoBehaviour068_1.inspectWeaponSettings1.HidePrefab.localPosition.y;
					}
					monoBehaviour068_1.inspectWeaponSettings1.Tween = monoBehaviour068_1.inspectWeaponSettings1.HidePrefab.DOLocalMoveY(-MonoBehaviour403.int1, MonoBehaviour403.float05);
					if (!monoBehaviour068_1.nTimer3.Contains("D9wZJqMDh4p1ZQ=="))
					{
						monoBehaviour068_1.nTimer3.Create("f", MonoBehaviour403.float05, Method01960);
					}
					monoBehaviour068_1.nTimer3.In("chunk");
				}
				number172 = 1;
				goto IL_0237;
			case 1u:
				number172++;
				goto IL_0237;
			case 2u:
				if (monoBehaviour068_1.inspectWeaponSettings1.Active)
				{
					monoBehaviour068_1.inspectWeaponSettings1.HidePrefab.gameObject.SetActive(true);
					monoBehaviour068_1.inspectWeaponSettings1.Tween = monoBehaviour068_1.inspectWeaponSettings1.HidePrefab.DOLocalMoveY(monoBehaviour068_1.inspectWeaponSettings1.DefaultPosition, MonoBehaviour403.float02);
					value16 = new WaitForSeconds(MonoBehaviour403.float02);
					number173 = 2;
					break;
				}
				goto IL_0398;
			case 3u:
				if (monoBehaviour068_1.inspectWeaponSettings1.Active)
				{
					monoBehaviour068_1.inspectWeaponSettings1.Active = true;
				}
				goto IL_0398;
			default:
				{
					return false;
				}
				IL_0237:
				if (number172 < monoBehaviour068_1.inspectWeaponSettings1.List.Length)
				{
					if (monoBehaviour068_1.inspectWeaponSettings1.Active)
					{
						monoBehaviour068_1.monoBehaviour371_1.Method01267();
						if (CryptoBool.Method00074(monoBehaviour068_1.doubleWeaponClass1.Enabled))
						{
							monoBehaviour068_1.doubleWeaponClass1.RightWeapon.Method01267();
							monoBehaviour068_1.doubleWeaponClass1.LeftWeapon.Method01267();
						}
						monoBehaviour068_1.monoBehaviour371_1.Method01728(monoBehaviour068_1.inspectWeaponSettings1.List[number172].Position, monoBehaviour068_1.inspectWeaponSettings1.List[number172].Rotation, (int)(monoBehaviour068_1.inspectWeaponSettings1.List[number172].Duration * (float)MonoBehaviour403.int60));
						value16 = new WaitForSeconds(monoBehaviour068_1.inspectWeaponSettings1.List[number172].Duration);
						number173 = 0;
						break;
					}
					goto case 1u;
				}
				if (monoBehaviour068_1.inspectWeaponSettings1.HidePrefab != null)
				{
					if (monoBehaviour068_1.inspectWeaponSettings1.Active)
					{
						value16 = new WaitForSeconds(monoBehaviour068_1.inspectWeaponSettings1.List[monoBehaviour068_1.inspectWeaponSettings1.List.Length - MonoBehaviour403.int1].Duration * MonoBehaviour403.float015 + MonoBehaviour403.float02);
						number173 = 5;
						break;
					}
				}
				else
				{
					monoBehaviour068_1.inspectWeaponSettings1.Active = false;
				}
				goto IL_0398;
				IL_0398:
				number173 = -1;
				goto default;
			}
			return true;
		}

		internal void Method01960()
		{
			if (monoBehaviour068_1.inspectWeaponSettings1.Active)
			{
				monoBehaviour068_1.inspectWeaponSettings1.HidePrefab.gameObject.SetActive(false);
			}
		}
	}

	[Header("Data")]
	public DataClass dataClass1;

	[Header("Motion Settings")]
	public MotionClass motionClass1;

	[Header("Fire Reload Settings")]
	public FireReloadSettings fireReloadSettings1;

	[Header("Reload Settings")]
	public ReloadWeaponClass reloadWeaponClass1;

	[Header("Knife Settings")]
	public KnifeSettings knifeSettings1;

	[Header("Double Weapon Settings")]
	public DoubleWeaponClass doubleWeaponClass1;

	[Header("Inspect Weapon Settings")]
	public InspectWeaponSettings inspectWeaponSettings1;

	[Header("FireStat Settings")]
	public FireStatSettings fireStatSettings1;

	[Header("Stickers Settings")]
	public MonoBehaviour162[] arrayOfMonoBehaviour162_7;

	[Header("Shell Settings")]
	public ShellSettings shellSettings1;

	[Header("Bullet Settings")]
	public BulletPrefab bulletPrefab1;

	[Header("Muzzle Settings")]
	public MuzzleSettings muzzleSettings1;

	[Header("Others")]
	public MonoBehaviour371 monoBehaviour371_1;

	public CryptoBool cryptoBool1 = CryptoBool.Method00074(true);

	public MonoBehaviour162[] arrayOfMonoBehaviour162_8;

	public MonoBehaviour162[] arrayOfMonoBehaviour162_9;

	public nTimer nTimer3;

	private TimerData timerData3;

	private TimerData timerData4;

	private TimerData timerData5;

	private TimerData timerData6;

	private TimerData timerData7;

	private void Method01961(int[] arrayOfNumber33)
	{
		for (int i = 0; i < arrayOfMonoBehaviour162_7.Length; i++)
		{
			if (arrayOfMonoBehaviour162_7[i] != null && arrayOfMonoBehaviour162_7[i].Method00901() != null)
			{
				arrayOfMonoBehaviour162_7[i].Method00901().SetActive(false);
			}
		}
		int stickerCount = Mathf.Min(arrayOfMonoBehaviour162_7.Length, arrayOfNumber33.Length);
		for (int j = 0; j < stickerCount; j++)
		{
			if (arrayOfNumber33[j] == -1 || arrayOfMonoBehaviour162_7[j] == null
				|| arrayOfMonoBehaviour162_7[j].Method00901() == null)
			{
				continue;
			}
			arrayOfMonoBehaviour162_7[j].Method00901().SetActive(true);
			arrayOfMonoBehaviour162_7[j].Method03622(arrayOfNumber33[j].ToString());
		}
	}

	private void Method01962()
	{
		if (CryptoFloat.Method00074(knifeSettings1.Delay) != (float)MonoBehaviour403.int0)
		{
			if (CryptoBool.Method00074(doubleWeaponClass1.Enabled))
			{
				MonoBehaviour273 monoBehaviour273_1 = ((!doubleWeaponClass1.Toogle) ? doubleWeaponClass1.RightWeapon : doubleWeaponClass1.LeftWeapon);
				monoBehaviour273_1.Method05197();
			}
			else
			{
				monoBehaviour371_1.Method01728(CryptoVector3.Method00074(knifeSettings1.DelayPosition), CryptoVector3.Method00074(knifeSettings1.DelayRotation), CryptoInt.Method00074(knifeSettings1.DelayForce));
			}
		}
		if (!nTimer3.Contains("FireKnife"))
		{
			nTimer3.Create("FireKnife", CryptoFloat.Method00074(knifeSettings1.Delay), () =>
			{
				if (CryptoBool.Method00074(doubleWeaponClass1.Enabled))
				{
					MonoBehaviour273 jIJIJJIJJIIIJJJJJJIIJJIIJIJIJJIIIIIIIIJJJJIJJII2 = ((!doubleWeaponClass1.Toogle) ? doubleWeaponClass1.RightWeapon : doubleWeaponClass1.LeftWeapon);
					jIJIJJIJJIIIJJJJJJIIJJIIJIJIJJIIIIIIIIJJJJIJJII2.Method01267();
					jIJIJJIJJIIIJJJJJJIIJJIIJIJIJJIIIIIIIIJJJJIJJII2.Method05196();
					if (doubleWeaponClass1.Toogle)
					{
						if (!nTimer3.Contains("FireKnifeLeft"))
						{
							nTimer3.Create("FireKnifeLeft", CryptoFloat.Method00074(knifeSettings1.AttackDuration), () =>
							{
								doubleWeaponClass1.LeftWeapon.Method01267();
							});
						}
						nTimer3.In("FireKnifeLeft");
					}
					else
					{
						if (!nTimer3.Contains("FireKnifeRight"))
						{
							nTimer3.Create("FireKnifeRight", CryptoFloat.Method00074(knifeSettings1.AttackDuration), () =>
							{
								doubleWeaponClass1.RightWeapon.Method01267();
							});
						}
						nTimer3.In("FireKnifeRight");
					}
					doubleWeaponClass1.Toogle = !doubleWeaponClass1.Toogle;
				}
				else
				{
					monoBehaviour371_1.Method01267();
					monoBehaviour371_1.Method01728(CryptoVector3.Method00074(knifeSettings1.AttackPosition), CryptoVector3.Method00074(knifeSettings1.AttackRotation), CryptoInt.Method00074(knifeSettings1.AttackForce));
					if (!nTimer3.Contains("FireKnife2"))
					{
						nTimer3.Create("FireKnife2", CryptoFloat.Method00074(knifeSettings1.AttackDuration), () =>
						{
							monoBehaviour371_1.Method01267();
						});
					}
					nTimer3.In("FireKnife2");
					if (bulletPrefab1.Enabled)
					{
						GameObject gameObject = Class033.Method01172(bulletPrefab1.Prefab, MonoBehaviour025.monoBehaviour025_3.monoBehaviour041_1.Method05069().position + bulletPrefab1.Position, Quaternion.identity, 0);
						Rigidbody component = gameObject.GetComponent<Rigidbody>();
						component.AddForce(MonoBehaviour025.monoBehaviour025_3.monoBehaviour041_1.Method05069().forward * bulletPrefab1.Force);
					}
				}
			});
		}
		nTimer3.In("FireKnife");
	}

	[CompilerGenerated]
	private void Method01963()
	{
		if (CryptoBool.Method00074(doubleWeaponClass1.Enabled))
		{
			if (!doubleWeaponClass1.Toogle)
			{
				doubleWeaponClass1.LeftMuzzle.meshRenderer.enabled = false;
			}
			else
			{
				doubleWeaponClass1.RightMuzzle.meshRenderer.enabled = false;
			}
		}
		else
		{
			muzzleSettings1.meshRenderer.enabled = false;
		}
	}

	public void Method01964()
	{
		if (!inspectWeaponSettings1.Active && inspectWeaponSettings1.List.Length != MonoBehaviour403.int0)
		{
			inspectWeaponSettings1.Active = true;
			StartCoroutine(Method01973());
		}
	}

	private void Method01770()
	{
		Class078.Method01810("FPWeaponShooter.FireWeapon");
		if (muzzleSettings1.enabled && UnityEngine.Random.value > MonoBehaviour403.float02)
		{
			MuzzleSettings muzzleSettings = ((!CryptoBool.Method00074(doubleWeaponClass1.Enabled)) ? muzzleSettings1 : ((!doubleWeaponClass1.Toogle) ? doubleWeaponClass1.RightMuzzle : doubleWeaponClass1.LeftMuzzle));
			muzzleSettings.transform.localEulerAngles = new Vector3(muzzleSettings.transform.localEulerAngles.x, muzzleSettings.transform.localEulerAngles.y, UnityEngine.Random.value * (float)MonoBehaviour403.int360);
			muzzleSettings.meshRenderer.enabled = true;
			if (!nTimer3.Contains("Muzzle"))
			{
				nTimer3.Create("Muzzle", MonoBehaviour403.float002, () =>
				{
					if (CryptoBool.Method00074(doubleWeaponClass1.Enabled))
					{
						if (!doubleWeaponClass1.Toogle)
						{
							doubleWeaponClass1.LeftMuzzle.meshRenderer.enabled = false;
						}
						else
						{
							doubleWeaponClass1.RightMuzzle.meshRenderer.enabled = false;
						}
					}
					else
					{
						muzzleSettings1.meshRenderer.enabled = false;
					}
				});
			}
			nTimer3.In("Muzzle");
		}
		if (shellSettings1.Enable && Class198.flag310)
		{
			if (shellSettings1.DoubleWeapon)
			{
				shellSettings1.Prefabs[doubleWeaponClass1.Toogle ? 1 : 0].Emit(MonoBehaviour403.int1);
			}
			else
			{
				shellSettings1.Prefabs[0].Emit(MonoBehaviour403.int1);
			}
		}
		monoBehaviour371_1.Method06403(MonoBehaviour403.float05, MonoBehaviour403.float05, MonoBehaviour403.int1, MonoBehaviour403.int1);
		if (motionClass1.RecoilRotation.z == (float)MonoBehaviour403.int0)
		{
			if (CryptoBool.Method00074(doubleWeaponClass1.Enabled))
			{
				MonoBehaviour273 monoBehaviour273_2 = ((!doubleWeaponClass1.Toogle) ? doubleWeaponClass1.RightWeapon : doubleWeaponClass1.LeftWeapon);
				monoBehaviour273_2.Method01249(CryptoVector3.Method00074(motionClass1.RecoilPosition), CryptoVector3.Method00074(motionClass1.RecoilRotation));
				doubleWeaponClass1.Toogle = !doubleWeaponClass1.Toogle;
			}
			else
			{
				monoBehaviour371_1.Method01249(CryptoVector3.Method00074(motionClass1.RecoilPosition), CryptoVector3.Method00074(motionClass1.RecoilRotation));
			}
		}
		else if (CryptoBool.Method00074(doubleWeaponClass1.Enabled))
		{
			MonoBehaviour273 jIJIJJIJJIIIJJJJJJIIJJIIJIJIJJIIIIIIIIJJJJIJJII2 = ((!doubleWeaponClass1.Toogle) ? doubleWeaponClass1.RightWeapon : doubleWeaponClass1.LeftWeapon);
			jIJIJJIJJIIIJJJJJJIIJJIIJIJIJJIIIIIIIIJJJJIJJII2.Method01249(CryptoVector3.Method00074(motionClass1.RecoilPosition), Vector3.Scale(CryptoVector3.Method00074(motionClass1.RecoilRotation), Vector3.one + Vector3.back) + ((!(UnityEngine.Random.value < 0.5f)) ? Vector3.back : Vector3.forward) * UnityEngine.Random.Range(motionClass1.RecoilRotation.z * 0.5f, motionClass1.RecoilRotation.z));
			doubleWeaponClass1.Toogle = !doubleWeaponClass1.Toogle;
		}
		else
		{
			monoBehaviour371_1.Method01249(CryptoVector3.Method00074(motionClass1.RecoilPosition), Vector3.Scale(CryptoVector3.Method00074(motionClass1.RecoilRotation), Vector3.one + Vector3.back) + ((!(UnityEngine.Random.value < 0.5f)) ? Vector3.back : Vector3.forward) * UnityEngine.Random.Range(motionClass1.RecoilRotation.z * 0.5f, motionClass1.RecoilRotation.z));
		}
		if (CryptoBool.Method00074(fireReloadSettings1.Enabled))
		{
			if (!nTimer3.Contains("FireReload"))
			{
				nTimer3.Create("FireReload", CryptoFloat.Method00074(fireReloadSettings1.Delay), () =>
				{
					monoBehaviour371_1.Method01728(CryptoVector3.Method00074(fireReloadSettings1.Position), CryptoVector3.Method00074(fireReloadSettings1.Rotation), CryptoInt.Method00074(fireReloadSettings1.Force));
					if (!nTimer3.Contains("FireReload2"))
					{
						nTimer3.Create("FireReload2", CryptoFloat.Method00074(fireReloadSettings1.Duration), () =>
						{
							monoBehaviour371_1.Method01267();
							if (CryptoBool.Method00074(doubleWeaponClass1.Enabled))
							{
								doubleWeaponClass1.RightWeapon.Method01267();
								doubleWeaponClass1.LeftWeapon.Method01267();
							}
						});
					}
					nTimer3.In("FireReload2");
				});
			}
			nTimer3.In("FireReload");
		}
		Class078.Method01811();
	}

	public void Method01965()
	{
		if (!inspectWeaponSettings1.Active)
		{
			return;
		}
		inspectWeaponSettings1.Active = false;
		if (inspectWeaponSettings1.HidePrefab != null)
		{
			inspectWeaponSettings1.HidePrefab.gameObject.SetActive(true);
			if (inspectWeaponSettings1.Tween != null && inspectWeaponSettings1.Tween.IsActive())
			{
				inspectWeaponSettings1.Tween.Kill();
			}
			inspectWeaponSettings1.HidePrefab.localPosition = new Vector3(inspectWeaponSettings1.HidePrefab.localPosition.x, inspectWeaponSettings1.DefaultPosition, inspectWeaponSettings1.HidePrefab.localPosition.z);
		}
		monoBehaviour371_1.Method01267();
	}

	public void Method01966(int number1487)
	{
		if (fireStatSettings1.Enabled)
		{
			dataClass1.firestat = number1487;
			number1487 = Mathf.Min(number1487, 999999);
			string text = number1487.ToString("D6");
			for (int i = 0; i < text.Length; i++)
			{
				fireStatSettings1.Counters[i].Method03622("f" + text[i]);
			}
		}
	}

	private void Method01967()
	{
		doubleWeaponClass1.RightWeapon.Method01267();
	}

	public void Method01968()
	{
		Method01968(Class033.Method01085().Method05803(), MonoBehaviour047.Method01538(Enum055.Body));
	}

	public void Method00432()
	{
		Method00432(CryptoFloat.Method00074(MonoBehaviour096.Method00499(dataClass1.weapon).ReloadTime));
	}

	public void Method01968(Enum092 enum092_20, int number1488)
	{
		dataClass1.team = enum092_20;
		dataClass1.handSkin = number1488;
		MonoBehaviour289 monoBehaviour289_18 = ((enum092_20 != Enum092.Blue) ? Class328.Method06274() : Class328.Method06267());
		string iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2 = "1-" + number1488;
		for (int i = 0; i < arrayOfMonoBehaviour162_9.Length; i++)
		{
			arrayOfMonoBehaviour162_9[i].Method03611(monoBehaviour289_18);
			arrayOfMonoBehaviour162_9[i].Method03622(iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2);
		}
	}

	public void Method00985()
	{
		if (!CryptoBool.Method00074(knifeSettings1.Enabled) && CryptoBool.Method00074(cryptoBool1))
		{
			MonoBehaviour254.Method04833(muzzleSettings1.transform.parent, muzzleSettings1.transform.localPosition);
		}
		monoBehaviour371_1.Method03085();
		monoBehaviour371_1.Method05194();
		if (CryptoBool.Method00074(doubleWeaponClass1.Enabled))
		{
			doubleWeaponClass1.RightWeapon.Method05194();
			doubleWeaponClass1.LeftWeapon.Method05194();
		}
		if (!CryptoBool.Method00074(knifeSettings1.Enabled))
		{
			if (CryptoBool.Method00074(doubleWeaponClass1.Enabled))
			{
				doubleWeaponClass1.LeftMuzzle.meshRenderer.enabled = false;
				doubleWeaponClass1.RightMuzzle.meshRenderer.enabled = false;
			}
			else if (muzzleSettings1.enabled)
			{
				muzzleSettings1.meshRenderer.enabled = false;
			}
		}
	}

	private void Method01969()
	{
		monoBehaviour371_1.PositionOffset = monoBehaviour371_1.cryptoVector3_22;
		monoBehaviour371_1.RotationOffset = monoBehaviour371_1.cryptoVector3_23;
		monoBehaviour371_1.Method01258();
	}

	[CompilerGenerated]
	private void Method01970()
	{
		monoBehaviour371_1.PositionOffset = monoBehaviour371_1.cryptoVector3_22;
		monoBehaviour371_1.RotationOffset = monoBehaviour371_1.cryptoVector3_23;
		monoBehaviour371_1.Method01258();
	}

	private void OnDisable()
	{
		Method01965();
	}

	public void Method01971()
	{
		if (!inspectWeaponSettings1.Active && inspectWeaponSettings1.List.Length != MonoBehaviour403.int0)
		{
			inspectWeaponSettings1.Active = true;
			StartCoroutine(Method01973());
		}
	}

	public void Method00983()
	{
		if (!CryptoBool.Method00074(knifeSettings1.Enabled) && CryptoBool.Method00074(cryptoBool1))
		{
			MonoBehaviour254.Method04837();
		}
		monoBehaviour371_1.Method03086();
	}

	private void Method01972(object value191)
	{
		if (!Class033.Method01096())
		{
			return;
		}
		string text = string.Empty;
		if (Application.isEditor)
		{
			text = Directory.GetParent(Application.dataPath).FullName + "/Others/Custom Weapon Skins";
		}
		if (Application.platform == RuntimePlatform.Android)
		{
			string text2 = new AndroidJavaClass("android.os.Environment").CallStatic<AndroidJavaObject>("getExternalStorageDirectory", new object[0]).Call<string>("getAbsolutePath", new object[0]);
			text2 += "/Android/data/";
			text2 += new AndroidJavaClass("com.unity3d.player.UnityPlayer").GetStatic<AndroidJavaObject>("currentActivity").Call<string>("getPackageName", new object[0]);
			if (Directory.Exists(text2))
			{
				if (Directory.Exists(text2 + "/files/Custom Weapon Skins"))
				{
					Directory.CreateDirectory(text2 + "/files/Custom Weapon Skins");
				}
				text = text2 + "/files/Custom Weapon Skins";
			}
			else
			{
				text = Application.dataPath;
			}
		}
		string path = text + "/" + (string)value191;
		Texture2D texture2D = null;
		if (File.Exists(path))
		{
			byte[] data = File.ReadAllBytes(path);
			texture2D = new Texture2D(2, 2);
			texture2D.LoadImage(data);
			texture2D.filterMode = FilterMode.Point;
			if (texture2D.width > 128 || texture2D.height > 128)
			{
				MonoBehaviour.print("Maximum texture size 128x128");
				return;
			}
			Material material = new Material(Shader.Find("MADFINGER/Diffuse/Simple"));
			material.mainTexture = texture2D;
			for (int i = 0; i < arrayOfMonoBehaviour162_8.Length; i++)
			{
				arrayOfMonoBehaviour162_8[i].Method03630().sharedMesh = arrayOfMonoBehaviour162_8[i].mesh3;
				arrayOfMonoBehaviour162_8[i].Method03608().material = material;
				UnityEngine.Object.Destroy(arrayOfMonoBehaviour162_8[i]);
			}
			arrayOfMonoBehaviour162_8 = new MonoBehaviour162[0];
		}
		else
		{
			MonoBehaviour.print("No found file");
		}
	}

	[DebuggerHidden]
	private IEnumerator Method01973()
	{
		Class086 class086_1 = new Class086();
		class086_1.monoBehaviour068_1 = this;
		return class086_1;
	}

	[CompilerGenerated]
	private void Method01974()
	{
		monoBehaviour371_1.Method01728(CryptoVector3.Method00074(fireReloadSettings1.Position), CryptoVector3.Method00074(fireReloadSettings1.Rotation), CryptoInt.Method00074(fireReloadSettings1.Force));
		if (!nTimer3.Contains("FireReload2"))
		{
			nTimer3.Create("FireReload2", CryptoFloat.Method00074(fireReloadSettings1.Duration), () =>
			{
				monoBehaviour371_1.Method01267();
				if (CryptoBool.Method00074(doubleWeaponClass1.Enabled))
				{
					doubleWeaponClass1.RightWeapon.Method01267();
					doubleWeaponClass1.LeftWeapon.Method01267();
				}
			});
		}
		nTimer3.In("FireReload2");
	}

	[CompilerGenerated]
	private void Method01975()
	{
		monoBehaviour371_1.Method01267();
		if (CryptoBool.Method00074(doubleWeaponClass1.Enabled))
		{
			doubleWeaponClass1.RightWeapon.Method01267();
			doubleWeaponClass1.LeftWeapon.Method01267();
		}
	}

	public void Method01976(int number1490, int number1489)
	{
		dataClass1.weapon = number1490;
		dataClass1.skin = number1489;
		for (int i = 0; i < arrayOfMonoBehaviour162_8.Length; i++)
		{
			arrayOfMonoBehaviour162_8[i].Method03622(number1490 + "-" + number1489);
		}
	}

	private void Method00723()
	{
		Method01965();
	}

	public void Method00475(MonoBehaviour408.PlayerWeaponData playerWeaponData5)
	{
		int[] array = new int[playerWeaponData5.Stickers.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = CryptoInt.Method00074(playerWeaponData5.Stickers[i]);
		}
		Method00475(CryptoInt.Method00074(playerWeaponData5.ID), CryptoInt.Method00074(playerWeaponData5.Skin), array, CryptoInt.Method00074(playerWeaponData5.FireStat));
	}

	[CompilerGenerated]
	private void Method01977()
	{
		doubleWeaponClass1.RightWeapon.Method01267();
	}

	private IEnumerator Method01978()
	{
		Class086 class086_2 = new Class086();
		class086_2.monoBehaviour068_1 = this;
		return class086_2;
	}

	[CompilerGenerated]
	private void Method01979()
	{
		if (CryptoBool.Method00074(doubleWeaponClass1.Enabled))
		{
			MonoBehaviour273 monoBehaviour273_3 = ((!doubleWeaponClass1.Toogle) ? doubleWeaponClass1.RightWeapon : doubleWeaponClass1.LeftWeapon);
			monoBehaviour273_3.Method01267();
			monoBehaviour273_3.Method05196();
			if (doubleWeaponClass1.Toogle)
			{
				if (!nTimer3.Contains("FireKnifeLeft"))
				{
					nTimer3.Create("FireKnifeLeft", CryptoFloat.Method00074(knifeSettings1.AttackDuration), () =>
					{
						doubleWeaponClass1.LeftWeapon.Method01267();
					});
				}
				nTimer3.In("FireKnifeLeft");
			}
			else
			{
				if (!nTimer3.Contains("FireKnifeRight"))
				{
					nTimer3.Create("FireKnifeRight", CryptoFloat.Method00074(knifeSettings1.AttackDuration), () =>
					{
						doubleWeaponClass1.RightWeapon.Method01267();
					});
				}
				nTimer3.In("FireKnifeRight");
			}
			doubleWeaponClass1.Toogle = !doubleWeaponClass1.Toogle;
			return;
		}
		monoBehaviour371_1.Method01267();
		monoBehaviour371_1.Method01728(CryptoVector3.Method00074(knifeSettings1.AttackPosition), CryptoVector3.Method00074(knifeSettings1.AttackRotation), CryptoInt.Method00074(knifeSettings1.AttackForce));
		if (!nTimer3.Contains("FireKnife2"))
		{
			nTimer3.Create("FireKnife2", CryptoFloat.Method00074(knifeSettings1.AttackDuration), () =>
			{
				monoBehaviour371_1.Method01267();
			});
		}
		nTimer3.In("FireKnife2");
		if (bulletPrefab1.Enabled)
		{
			GameObject gameObject = Class033.Method01172(bulletPrefab1.Prefab, MonoBehaviour025.monoBehaviour025_3.monoBehaviour041_1.Method05069().position + bulletPrefab1.Position, Quaternion.identity, 0);
			Rigidbody component = gameObject.GetComponent<Rigidbody>();
			component.AddForce(MonoBehaviour025.monoBehaviour025_3.monoBehaviour041_1.Method05069().forward * bulletPrefab1.Force);
		}
	}

	public void Method01980()
	{
		if (!CryptoBool.Method00074(knifeSettings1.Enabled))
		{
			if (CryptoBool.Method00074(doubleWeaponClass1.Enabled))
			{
				MonoBehaviour273 monoBehaviour273_4 = ((!doubleWeaponClass1.Toogle) ? doubleWeaponClass1.RightWeapon : doubleWeaponClass1.LeftWeapon);
				monoBehaviour273_4.Method01249(CryptoVector3.Method00074(CryptoVector3.Method00159(motionClass1.RecoilPosition, 0f - MonoBehaviour403.float01)), CryptoVector3.Method00074(CryptoVector3.Method00159(motionClass1.RecoilRotation, 0f - MonoBehaviour403.float01)));
				doubleWeaponClass1.Toogle = !doubleWeaponClass1.Toogle;
			}
			else
			{
				monoBehaviour371_1.Method01249(CryptoVector3.Method00074(CryptoVector3.Method00159(motionClass1.RecoilPosition, 0f - MonoBehaviour403.float01)), CryptoVector3.Method00074(CryptoVector3.Method00159(motionClass1.RecoilRotation, 0f - MonoBehaviour403.float01)));
			}
		}
	}

	public void Method01981()
	{
		if (inspectWeaponSettings1.Active)
		{
			monoBehaviour371_1.Method01267();
			Method01965();
		}
	}

	public void Method00432(float number1491)
	{
		if (CryptoBool.Method00074(knifeSettings1.Enabled))
		{
			return;
		}
		monoBehaviour371_1.PositionOffset = reloadWeaponClass1.ReloadPosition;
		monoBehaviour371_1.RotationOffset = reloadWeaponClass1.ReloadRotation;
		monoBehaviour371_1.Method01258();
		if (!nTimer3.Contains("Reload"))
		{
			nTimer3.Create("Reload", number1491, () =>
			{
				monoBehaviour371_1.PositionOffset = monoBehaviour371_1.cryptoVector3_22;
				monoBehaviour371_1.RotationOffset = monoBehaviour371_1.cryptoVector3_23;
				monoBehaviour371_1.Method01258();
			});
		}
		nTimer3.In("Reload", number1491);
	}

	[CompilerGenerated]
	private void Method01982()
	{
		monoBehaviour371_1.Method01267();
	}

	[CompilerGenerated]
	private void Method01983()
	{
		doubleWeaponClass1.LeftWeapon.Method01267();
	}

	public void Method00475(int number1492, int number1494, int[] arrayOfNumber34, int number1493)
	{
		Method01968();
		Method01976(number1492, number1494);
		Method01961(arrayOfNumber34);
		if (!CryptoBool.Method00074(knifeSettings1.Enabled) && number1493 >= 0)
		{
			fireStatSettings1.Enabled = true;
			fireStatSettings1.Target.SetActive(true);
			Method01966(number1493);
		}
		else if (fireStatSettings1.Enabled)
		{
			fireStatSettings1.Enabled = false;
			fireStatSettings1.Target.SetActive(false);
		}
	}

	public void Method00417()
	{
		Class078.Method01810("FPWeaponShooter.Fire");
		if (inspectWeaponSettings1.Active)
		{
			inspectWeaponSettings1.Active = false;
			monoBehaviour371_1.Method01267();
			if (CryptoBool.Method00074(doubleWeaponClass1.Enabled))
			{
				doubleWeaponClass1.RightWeapon.Method01267();
				doubleWeaponClass1.LeftWeapon.Method01267();
			}
			if (inspectWeaponSettings1.HidePrefab != null)
			{
				inspectWeaponSettings1.HidePrefab.gameObject.SetActive(true);
				if (inspectWeaponSettings1.Tween != null && inspectWeaponSettings1.Tween.IsActive())
				{
					inspectWeaponSettings1.Tween.Kill();
				}
				inspectWeaponSettings1.HidePrefab.localPosition = new Vector3(inspectWeaponSettings1.HidePrefab.localPosition.x, inspectWeaponSettings1.DefaultPosition, inspectWeaponSettings1.HidePrefab.localPosition.z);
			}
		}
		if (CryptoBool.Method00074(knifeSettings1.Enabled))
		{
			Method01962();
		}
		else
		{
			Method01770();
		}
		Class078.Method01811();
	}

	private void Method01984()
	{
		if (CryptoFloat.Method00074(knifeSettings1.Delay) != (float)MonoBehaviour403.int0)
		{
			if (CryptoBool.Method00119(doubleWeaponClass1.Enabled))
			{
				MonoBehaviour273 monoBehaviour273_5 = ((!doubleWeaponClass1.Toogle) ? doubleWeaponClass1.RightWeapon : doubleWeaponClass1.LeftWeapon);
				monoBehaviour273_5.Method05197();
			}
			else
			{
				monoBehaviour371_1.Method01728(CryptoVector3.Method00074(knifeSettings1.DelayPosition), CryptoVector3.Method00074(knifeSettings1.DelayRotation), CryptoInt.Method00074(knifeSettings1.DelayForce));
			}
		}
		if (!nTimer3.Contains(". Possible scene loading in progress?"))
		{
			nTimer3.Create(", ", CryptoFloat.Method00074(knifeSettings1.Delay), () =>
			{
				if (CryptoBool.Method00074(doubleWeaponClass1.Enabled))
				{
					MonoBehaviour273 jIJIJJIJJIIIJJJJJJIIJJIIJIJIJJIIIIIIIIJJJJIJJII2 = ((!doubleWeaponClass1.Toogle) ? doubleWeaponClass1.RightWeapon : doubleWeaponClass1.LeftWeapon);
					jIJIJJIJJIIIJJJJJJIIJJIIJIJIJJIIIIIIIIJJJJIJJII2.Method01267();
					jIJIJJIJJIIIJJJJJJIIJJIIJIJIJJIIIIIIIIJJJJIJJII2.Method05196();
					if (doubleWeaponClass1.Toogle)
					{
						if (!nTimer3.Contains("FireKnifeLeft"))
						{
							nTimer3.Create("FireKnifeLeft", CryptoFloat.Method00074(knifeSettings1.AttackDuration), () =>
							{
								doubleWeaponClass1.LeftWeapon.Method01267();
							});
						}
						nTimer3.In("FireKnifeLeft");
					}
					else
					{
						if (!nTimer3.Contains("FireKnifeRight"))
						{
							nTimer3.Create("FireKnifeRight", CryptoFloat.Method00074(knifeSettings1.AttackDuration), () =>
							{
								doubleWeaponClass1.RightWeapon.Method01267();
							});
						}
						nTimer3.In("FireKnifeRight");
					}
					doubleWeaponClass1.Toogle = !doubleWeaponClass1.Toogle;
				}
				else
				{
					monoBehaviour371_1.Method01267();
					monoBehaviour371_1.Method01728(CryptoVector3.Method00074(knifeSettings1.AttackPosition), CryptoVector3.Method00074(knifeSettings1.AttackRotation), CryptoInt.Method00074(knifeSettings1.AttackForce));
					if (!nTimer3.Contains("FireKnife2"))
					{
						nTimer3.Create("FireKnife2", CryptoFloat.Method00074(knifeSettings1.AttackDuration), () =>
						{
							monoBehaviour371_1.Method01267();
						});
					}
					nTimer3.In("FireKnife2");
					if (bulletPrefab1.Enabled)
					{
						GameObject gameObject = Class033.Method01172(bulletPrefab1.Prefab, MonoBehaviour025.monoBehaviour025_3.monoBehaviour041_1.Method05069().position + bulletPrefab1.Position, Quaternion.identity, 0);
						Rigidbody component = gameObject.GetComponent<Rigidbody>();
						component.AddForce(MonoBehaviour025.monoBehaviour025_3.monoBehaviour041_1.Method05069().forward * bulletPrefab1.Force);
					}
				}
			});
		}
		nTimer3.In("Failed to write to file: '");
	}
}
