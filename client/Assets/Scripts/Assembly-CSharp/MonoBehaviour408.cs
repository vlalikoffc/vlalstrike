using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DG.Tweening;
using UnityEngine;

public class MonoBehaviour408 : MonoBehaviour
{
	[Serializable]
	public class PlayerWeaponData
	{
		public bool Enabled;

		public bool CustomData;

		public CryptoInt ID;

		public bool CanFire;

		public bool FireUp;

		public CryptoString Name;

		public CryptoInt FaceDamage;

		public CryptoInt BodyDamage;

		public CryptoInt HandDamage;

		public CryptoInt LegDamage;

		public CryptoFloat FireRate;

		public CryptoFloat Accuracy;

		public CryptoFloat FireAccuracy;

		public CryptoInt FireBullets;

		public CryptoFloat ReloadTime;

		public CryptoInt ReloadWarning;

		public CryptoFloat Distance;

		public CryptoFloat Mass;

		public bool Scope;

		public CryptoInt ScopeSize;

		public CryptoFloat ScopeSensitivity;

		public CryptoFloat ScopeRecoil;

		public CryptoFloat ScopeAccuracy;

		public bool Scope2;

		public CryptoInt Scope2Size;

		public CryptoFloat Scope2Sensitivity;

		public Enum049 FireSound;

		public Enum049 ReloadSound;

		public CryptoInt Ammo;

		public CryptoInt AmmoTotal;

		public CryptoInt AmmoMax;

		public CryptoInt Skin;

		public CryptoInt FireStat;

		public CryptoInt[] Stickers;

		public float LastFire;

		public MonoBehaviour068 Script;
	}

	private sealed class Class355
	{
		internal Enum104 enum104_7;

		internal MonoBehaviour408 monoBehaviour408_3;

		internal void Method06816()
		{
			monoBehaviour408_3.Method00434(enum104_7, false);
			monoBehaviour408_3.flag580 = true;
			monoBehaviour408_3.camera27.cullingMask = -4;
		}

		internal void Method06817()
		{
			monoBehaviour408_3.Method00434(enum104_7, false);
			monoBehaviour408_3.flag580 = false;
			monoBehaviour408_3.camera27.cullingMask = -20;
		}

		internal void Method06818()
		{
			monoBehaviour408_3.Method00434(enum104_7, false);
			monoBehaviour408_3.flag580 = false;
			monoBehaviour408_3.camera27.cullingMask = -90;
		}

		internal void Method06819()
		{
			monoBehaviour408_3.Method00434(enum104_7, false);
			monoBehaviour408_3.flag580 = false;
			monoBehaviour408_3.camera27.cullingMask = 176;
		}

		internal void Method06820()
		{
			monoBehaviour408_3.Method00434(enum104_7, true);
			monoBehaviour408_3.flag580 = true;
			monoBehaviour408_3.camera27.cullingMask = -198;
		}

		internal void Method06821()
		{
			monoBehaviour408_3.Method00434(enum104_7, false);
			monoBehaviour408_3.flag580 = false;
			monoBehaviour408_3.camera27.cullingMask = int.MinValue;
		}

		internal void Method06822()
		{
			monoBehaviour408_3.Method00434(enum104_7, false);
			monoBehaviour408_3.flag580 = true;
			monoBehaviour408_3.camera27.cullingMask = 10;
		}

		internal void Method06823()
		{
			monoBehaviour408_3.Method00434(enum104_7, false);
			monoBehaviour408_3.flag580 = true;
			monoBehaviour408_3.camera27.cullingMask = 183;
		}
	}

	private sealed class Class356
	{
		internal Enum104 enum104_8;

		internal MonoBehaviour408 monoBehaviour408_4;

		internal void Method06824()
		{
			monoBehaviour408_4.Method00434(enum104_8, true);
			monoBehaviour408_4.flag580 = false;
			monoBehaviour408_4.camera27.cullingMask = -7;
		}

		internal void Method06825()
		{
			monoBehaviour408_4.Method00434(enum104_8, true);
			monoBehaviour408_4.flag580 = false;
			monoBehaviour408_4.camera27.cullingMask = -57;
		}

		internal void Method06826()
		{
			monoBehaviour408_4.Method00434(enum104_8, true);
			monoBehaviour408_4.flag580 = false;
			monoBehaviour408_4.camera27.cullingMask = 71;
		}

		internal void Method06827()
		{
			monoBehaviour408_4.Method00434(enum104_8, false);
			monoBehaviour408_4.flag580 = false;
			monoBehaviour408_4.camera27.cullingMask = 104;
		}

		internal void Method06828()
		{
			monoBehaviour408_4.Method00434(enum104_8, false);
			monoBehaviour408_4.flag580 = false;
			monoBehaviour408_4.camera27.cullingMask = int.MinValue;
		}

		internal void Method06829()
		{
			monoBehaviour408_4.Method00434(enum104_8, true);
			monoBehaviour408_4.flag580 = false;
			monoBehaviour408_4.camera27.cullingMask = -25;
		}

		internal void Method06830()
		{
			monoBehaviour408_4.Method00434(enum104_8, true);
			monoBehaviour408_4.flag580 = true;
			monoBehaviour408_4.camera27.cullingMask = 128;
		}

		internal void Method06831()
		{
			monoBehaviour408_4.Method00434(enum104_8, true);
			monoBehaviour408_4.flag580 = false;
			monoBehaviour408_4.camera27.cullingMask = -134;
		}
	}

	private sealed class Class357
	{
		internal Enum104 enum104_9;

		internal int number877;

		internal WeaponCustomData weaponCustomData6;

		internal bool flag570;

		internal MonoBehaviour408 monoBehaviour408_5;

		internal void Method06832()
		{
			monoBehaviour408_5.flag580 = false;
			monoBehaviour408_5.Method04046();
			MonoBehaviour096.Method02528(enum104_9, number877);
			monoBehaviour408_5.Method00475(enum104_9, weaponCustomData6);
			TimerManager.In(MonoBehaviour403.float005, Method06839);
			monoBehaviour408_5.Method06856();
		}

		internal void Method06833()
		{
			if (flag570)
			{
				monoBehaviour408_5.Method00434(enum104_9, false);
			}
			else
			{
				monoBehaviour408_5.Method00434(monoBehaviour408_5.enum104_10, false);
			}
			monoBehaviour408_5.flag580 = false;
		}

		internal void Method06834()
		{
			monoBehaviour408_5.flag580 = false;
			monoBehaviour408_5.Method04046();
			MonoBehaviour096.Method02528(enum104_9, number877);
			monoBehaviour408_5.Method00475(enum104_9, weaponCustomData6);
			TimerManager.In(MonoBehaviour403.float005, Method06833);
			monoBehaviour408_5.Method06856();
		}

		internal void Method06835()
		{
			monoBehaviour408_5.flag580 = true;
			monoBehaviour408_5.Method04046();
			MonoBehaviour096.Method02528(enum104_9, number877);
			monoBehaviour408_5.Method00475(enum104_9, weaponCustomData6);
			TimerManager.In(MonoBehaviour403.float005, Method06833);
			monoBehaviour408_5.Method06856();
		}

		internal void Method06836()
		{
			if (flag570)
			{
				monoBehaviour408_5.Method00434(enum104_9, true);
			}
			else
			{
				monoBehaviour408_5.Method00434(monoBehaviour408_5.enum104_10, true);
			}
			monoBehaviour408_5.flag580 = false;
		}

		internal void Method06837()
		{
			monoBehaviour408_5.flag580 = false;
			monoBehaviour408_5.Method04046();
			MonoBehaviour096.Method02528(enum104_9, number877);
			monoBehaviour408_5.Method00475(enum104_9, weaponCustomData6);
			TimerManager.In(MonoBehaviour403.float005, Method06833);
			monoBehaviour408_5.Method06856();
		}

		internal void Method06838()
		{
			monoBehaviour408_5.flag580 = true;
			monoBehaviour408_5.Method04046();
			MonoBehaviour096.Method02528(enum104_9, number877);
			monoBehaviour408_5.Method00475(enum104_9, weaponCustomData6);
			TimerManager.In(MonoBehaviour403.float005, Method06833);
			monoBehaviour408_5.Method06856();
		}

		internal void Method06839()
		{
			if (flag570)
			{
				monoBehaviour408_5.Method00434(enum104_9, false);
			}
			else
			{
				monoBehaviour408_5.Method00434(monoBehaviour408_5.enum104_10, true);
			}
			monoBehaviour408_5.flag580 = false;
		}
	}

	private sealed class Class358
	{
		internal int number878;

		internal WeaponCustomData weaponCustomData7;

		internal bool flag571;

		internal MonoBehaviour408 monoBehaviour408_6;

		internal void Method06840()
		{
			monoBehaviour408_6.flag580 = true;
			monoBehaviour408_6.Method04046();
			monoBehaviour408_6.Method00475(number878, weaponCustomData7);
			TimerManager.In(MonoBehaviour403.float005, Method06842);
			monoBehaviour408_6.Method06856();
		}

		internal void Method06841()
		{
			if (flag571)
			{
				monoBehaviour408_6.Method00434(MonoBehaviour096.Method02524(number878).Type, false);
			}
			else
			{
				monoBehaviour408_6.Method00434(monoBehaviour408_6.enum104_10, true);
			}
			monoBehaviour408_6.flag580 = true;
		}

		internal void Method06842()
		{
			if (flag571)
			{
				monoBehaviour408_6.Method00434(MonoBehaviour096.Method02524(number878).Type, false);
			}
			else
			{
				monoBehaviour408_6.Method00434(monoBehaviour408_6.enum104_10, true);
			}
			monoBehaviour408_6.flag580 = false;
		}

		internal void Method06843()
		{
			monoBehaviour408_6.flag580 = true;
			monoBehaviour408_6.Method04046();
			monoBehaviour408_6.Method00475(number878, weaponCustomData7);
			TimerManager.In(MonoBehaviour403.float005, Method06847);
			monoBehaviour408_6.Method06856();
		}

		internal void Method06844()
		{
			monoBehaviour408_6.flag580 = false;
			monoBehaviour408_6.Method04046();
			monoBehaviour408_6.Method00475(number878, weaponCustomData7);
			TimerManager.In(MonoBehaviour403.float005, Method06841);
			monoBehaviour408_6.Method06856();
		}

		internal void Method06845()
		{
			monoBehaviour408_6.flag580 = false;
			monoBehaviour408_6.Method04046();
			monoBehaviour408_6.Method00475(number878, weaponCustomData7);
			TimerManager.In(MonoBehaviour403.float005, Method06842);
			monoBehaviour408_6.Method06856();
		}

		internal void Method06846()
		{
			if (flag571)
			{
				monoBehaviour408_6.Method00434(MonoBehaviour096.Method02524(number878).Type, true);
			}
			else
			{
				monoBehaviour408_6.Method00434(monoBehaviour408_6.enum104_10, false);
			}
			monoBehaviour408_6.flag580 = true;
		}

		internal void Method06847()
		{
			if (flag571)
			{
				monoBehaviour408_6.Method00434(MonoBehaviour096.Method00499(number878).Type, false);
			}
			else
			{
				monoBehaviour408_6.Method00434(monoBehaviour408_6.enum104_10, false);
			}
			monoBehaviour408_6.flag580 = false;
		}
	}

	private sealed class Class359
	{
		internal PlayerWeaponData playerWeaponData1;

		internal MonoBehaviour408 monoBehaviour408_7;

		internal void Method06848()
		{
			monoBehaviour408_7.Method06871(playerWeaponData1);
		}

		internal void Method06849()
		{
			monoBehaviour408_7.Method06871(playerWeaponData1);
		}

		internal void Method06850()
		{
			monoBehaviour408_7.Method06871(playerWeaponData1);
		}

		internal void Method06851()
		{
			monoBehaviour408_7.Method06871(playerWeaponData1);
		}

		internal void Method06852()
		{
			monoBehaviour408_7.Method06871(playerWeaponData1);
		}

		internal void Method06853()
		{
			monoBehaviour408_7.Method06871(playerWeaponData1);
		}
	}

	public Enum104 enum104_10;

	public bool flag572 = true;

	public bool flag573;

	[Class063]
	public bool flag574;

	[Class063]
	public bool flag575;

	[Class063]
	public bool flag576;

	[Class063]
	public bool flag577;

	private float number879 = -1f;

	public bool flag578;

	private bool flag579;

	private CryptoVector2 cryptoVector2_3;

	private Ray ray6;

	private RaycastHit raycastHit10;

	private Transform transform131;

	private Struct016 struct016_2 = default(Struct016);

	[Header("Weapons Data")]
	public PlayerWeaponData playerWeaponData2 = new PlayerWeaponData();

	public PlayerWeaponData playerWeaponData3 = new PlayerWeaponData();

	public PlayerWeaponData playerWeaponData4 = new PlayerWeaponData();

	private bool flag580;

	[Header("RigidBody")]
	public bool flag581;

	public float number880 = 1000f;

	[Header("Sounds")]
	public MonoBehaviour284 monoBehaviour284_3;

	[Header("Others")]
	public LayerMask layerMask2;

	public Camera camera26;

	public Camera camera27;

	public nTimer nTimer7;

	private Dictionary<string, GameObject> dictionary111 = new Dictionary<string, GameObject>();

	[CompilerGenerated]
	private static Dictionary<string, int> dictionary112;

	[CompilerGenerated]
	private static Dictionary<string, int> dictionary113;

	public void Method00482(int number2889, bool flag1359, WeaponCustomData weaponCustomData8)
	{
		Class358 class358_1 = new Class358();
		class358_1.number878 = number2889;
		class358_1.weaponCustomData7 = weaponCustomData8;
		class358_1.flag571 = flag1359;
		class358_1.monoBehaviour408_6 = this;
		TimerManager.In(MonoBehaviour403.float005, class358_1.Method06843);
	}

	private void OnEnable()
	{
		MonoBehaviour182.Method03846(true);
		MonoBehaviour232.delegate047_1 = (MonoBehaviour232.Delegate047)Delegate.Combine(MonoBehaviour232.delegate047_1, new MonoBehaviour232.Delegate047(Method00462));
		MonoBehaviour232.delegate047_3 = (MonoBehaviour232.Delegate047)Delegate.Combine(MonoBehaviour232.delegate047_3, new MonoBehaviour232.Delegate047(Method00840));
	}

	public void Method06854()
	{
		if (flag575)
		{
			Method06874(true);
		}
		if (MonoBehaviour309.Method01085().flag54)
		{
			MonoBehaviour182.Method03846(true);
		}
	}

	public void Method06855(Enum104 enum104_20)
	{
		Method06855(enum104_20, null, null, null);
	}

	private void Method06856()
	{
		int num = MonoBehaviour403.int0;
		if (playerWeaponData2.Enabled)
		{
			num++;
		}
		if (playerWeaponData3.Enabled)
		{
			num++;
		}
		if (playerWeaponData4.Enabled)
		{
			num++;
		}
		if (num >= MonoBehaviour403.int2)
		{
			MonoBehaviour217.Method04311().Method00901().SetActive(true);
		}
		else
		{
			MonoBehaviour217.Method04311().Method00901().SetActive(false);
		}
	}

	public PlayerWeaponData Method06857()
	{
		return Method00499(enum104_10);
	}

	private void Method00462(string text1750)
	{
		switch (text1750)
		{
		case "Fire":
		case "FireSniper":
			flag574 = true;
			break;
		case "Aim":
			Method06874(true);
			break;
		case "Reload":
			Method06571();
			break;
		case "Pause":
		case "Statistics":
			Method06872();
			break;
		case "SelectWeapon":
			if (MonoBehaviour122.Method02829())
			{
				number879 = 0f;
			}
			else
			{
				Method06865();
			}
			break;
		}
	}

	public void Method05055(bool flag1360)
	{
		Method05055(enum104_10, flag1360);
	}

	public void Method06858()
	{
		Method06868(Enum104.Pistol);
		Method06868(Enum104.Rifle);
		PlayerWeaponData playerWeaponData = Method06857();
		MonoBehaviour302.Method00488(CryptoInt.Method00074(playerWeaponData.Ammo), CryptoInt.Method00074(playerWeaponData.AmmoMax), flag578, CryptoInt.Method00074(playerWeaponData.ReloadWarning));
	}

	private void Start()
	{
		MonoBehaviour005.Method00372<Struct016>("KillPlayer", Method06862);
		nTimer7.In(MonoBehaviour403.int2, true, Method00169);
	}

	public void Method06571()
	{
		if (flag576)
		{
			return;
		}
		switch (enum104_10)
		{
		case Enum104.Knife:
			if (playerWeaponData2.Script != null)
			{
				playerWeaponData2.Script.Method01964();
			}
			break;
		case Enum104.Pistol:
			Method00432(playerWeaponData3);
			break;
		case Enum104.Rifle:
			Method00432(playerWeaponData4);
			break;
		}
	}

	public int[] Method06859(CryptoInt[] arrayOfCryptoInt4)
	{
		if (arrayOfCryptoInt4 == null)
		{
			return new int[0];
		}
		int[] array = new int[arrayOfCryptoInt4.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = CryptoInt.Method00074(arrayOfCryptoInt4[i]);
		}
		return array;
	}

	public byte[] Method06860()
	{
		byte[] array = new byte[6]
		{
			(byte)CryptoInt.Method00074(Method06857().ID),
			(byte)CryptoInt.Method00074(Method06857().Skin),
			0,
			0,
			0,
			0
		};
		byte b = 2;
		if (enum104_10 != Enum104.Rifle)
		{
			array[b] = (byte)CryptoInt.Method00074(playerWeaponData4.ID);
			array[b + 1] = (byte)CryptoInt.Method00074(playerWeaponData4.Skin);
			b += 2;
		}
		if (enum104_10 != Enum104.Pistol)
		{
			array[b] = (byte)CryptoInt.Method00074(playerWeaponData3.ID);
			array[b + 1] = (byte)CryptoInt.Method00074(playerWeaponData3.Skin);
			b += 2;
		}
		if (enum104_10 != Enum104.Knife)
		{
			array[b] = (byte)CryptoInt.Method00074(playerWeaponData2.ID);
			array[b + 1] = (byte)CryptoInt.Method00074(playerWeaponData2.Skin);
		}
		for (int i = 0; i < array.Length; i++)
		{
			MonoBehaviour.print(array[i]);
		}
		return array;
	}

	public void Method00482(Enum104 enum104_21, bool flag1361, WeaponCustomData weaponCustomData9)
	{
		Class357 class357_1 = new Class357();
		class357_1.enum104_9 = enum104_21;
		class357_1.weaponCustomData6 = weaponCustomData9;
		class357_1.flag570 = flag1361;
		class357_1.monoBehaviour408_5 = this;
		class357_1.number877 = MonoBehaviour096.Method02519(class357_1.enum104_9);
		TimerManager.In(MonoBehaviour403.float005, class357_1.Method06838);
	}

	public PlayerWeaponData Method00499(Enum104 enum104_22)
	{
		switch (enum104_22)
		{
		case Enum104.Knife:
			return playerWeaponData2;
		case Enum104.Pistol:
			return playerWeaponData3;
		case Enum104.Rifle:
			return playerWeaponData4;
		default:
			return null;
		}
	}

	public void Method06861()
	{
		Method06855(MonoBehaviour096.enum104_2);
	}

	private void Method00475(Enum104 enum104_23)
	{
		Method00475(enum104_23, null);
	}

	public void Method00482(int number2890, bool flag1362)
	{
		Method00482(number2890, flag1362, null);
	}

	private void Method00840(string text1751)
	{
		switch (text1751)
		{
		case "Fire":
		case "FireSniper":
			flag574 = false;
			flag579 = false;
			break;
		case "SelectWeapon":
			if (MonoBehaviour122.Method02829() && number879 >= 0f)
			{
				Method06865();
				number879 = -1f;
			}
			break;
		}
	}

	private void Method06862(Struct016 struct016_85)
	{
		if (!Class280.flag418)
		{
			PlayerWeaponData playerWeaponData = null;
			if (playerWeaponData3.Enabled && CryptoInt.Method00074(playerWeaponData3.ID) == struct016_85.number291 && playerWeaponData3.Script.fireStatSettings1.Enabled)
			{
				playerWeaponData = playerWeaponData3;
			}
			else if (playerWeaponData4.Enabled && CryptoInt.Method00074(playerWeaponData4.ID) == struct016_85.number291 && playerWeaponData4.Script.fireStatSettings1.Enabled)
			{
				playerWeaponData = playerWeaponData4;
			}
			if (playerWeaponData != null && !playerWeaponData.CustomData)
			{
				int num = MonoBehaviour047.Method01524(struct016_85.number291, struct016_85.number292) + MonoBehaviour403.int1;
				playerWeaponData.Script.Method01966(num);
				Class075.Method01793(struct016_85.number291, struct016_85.number292);
				MonoBehaviour047.Method01536(struct016_85.number291, struct016_85.number292, num);
				MonoBehaviour309.monoBehaviour383_6.Method06582(CryptoInt.Method00074(playerWeaponData.ID));
			}
		}
	}

	private void Update()
	{
		if (flag574)
		{
			Method01770();
		}
		if (MonoBehaviour122.Method02829() && number879 >= 0f)
		{
			if (number879 >= 0.5f)
			{
				Method05055(true);
				number879 = -1f;
			}
			number879 += Time.deltaTime;
		}
	}

	[CompilerGenerated]
	private void Method06863()
	{
		flag577 = false;
	}

	private void Method00475(Enum104 enum104_24, WeaponCustomData weaponCustomData10)
	{
		WeaponData weaponData10 = null;
		switch (enum104_24)
		{
		case Enum104.Knife:
			if (MonoBehaviour096.Method02531(Enum104.Knife))
			{
				weaponData10 = MonoBehaviour096.Method02532(Enum104.Knife);
			}
			break;
		case Enum104.Pistol:
			if (MonoBehaviour096.Method02531(Enum104.Pistol))
			{
				weaponData10 = MonoBehaviour096.Method02532(Enum104.Pistol);
			}
			break;
		case Enum104.Rifle:
			if (MonoBehaviour096.Method02531(Enum104.Rifle))
			{
				weaponData10 = MonoBehaviour096.Method02532(Enum104.Rifle);
			}
			break;
		}
		Method00475(enum104_24, weaponData10, true, weaponCustomData10);
	}

	public void Method00482(Enum104 enum104_25, bool flag1363)
	{
		Method00482(enum104_25, flag1363, null);
	}

	private void Method06864()
	{
		PlayerWeaponData playerWeaponData = Method06857();
		flag576 = true;
		if (flag578)
		{
			playerWeaponData.Ammo = playerWeaponData.AmmoTotal;
		}
		else if (CryptoInt.Method00074(playerWeaponData.AmmoMax) > CryptoInt.Method00074(playerWeaponData.AmmoTotal))
		{
			playerWeaponData.AmmoMax = CryptoInt.Method00074(CryptoInt.Method00074(playerWeaponData.AmmoMax) - (CryptoInt.Method00074(playerWeaponData.AmmoTotal) - CryptoInt.Method00074(playerWeaponData.Ammo)));
			playerWeaponData.Ammo = playerWeaponData.AmmoTotal;
		}
		else
		{
			int num = CryptoInt.Method00074(playerWeaponData.Ammo);
			playerWeaponData.Ammo = CryptoInt.Method00074(CryptoInt.Method00074(playerWeaponData.Ammo) + CryptoInt.Method00074(playerWeaponData.AmmoMax));
			playerWeaponData.Ammo = CryptoInt.Method00074(Mathf.Min(CryptoInt.Method00074(playerWeaponData.AmmoTotal), CryptoInt.Method00074(playerWeaponData.Ammo)));
			playerWeaponData.AmmoMax = CryptoInt.Method00074(CryptoInt.Method00074(playerWeaponData.AmmoMax) - (CryptoInt.Method00074(playerWeaponData.Ammo) - num));
			playerWeaponData.AmmoMax = CryptoInt.Method00074(Mathf.Max(MonoBehaviour403.int0, CryptoInt.Method00074(playerWeaponData.AmmoMax)));
		}
		MonoBehaviour302.Method05482(CryptoInt.Method00074(playerWeaponData.Ammo), CryptoInt.Method00074(playerWeaponData.AmmoMax), flag578, CryptoInt.Method00074(playerWeaponData.ReloadWarning));
	}

	public CryptoInt[] Method06859(int[] arrayOfNumber46)
	{
		if (arrayOfNumber46 == null)
		{
			return new CryptoInt[0];
		}
		CryptoInt[] array = new CryptoInt[arrayOfNumber46.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = CryptoInt.Method00074(arrayOfNumber46[i]);
		}
		return array;
	}

	private void Method00475(int number2891)
	{
		Method00475(number2891, null);
	}

	private void Method04046()
	{
		if (playerWeaponData2.Script != null)
		{
			playerWeaponData2.Script.Method00983();
		}
		if (playerWeaponData3.Script != null)
		{
			playerWeaponData3.Script.Method00983();
		}
		if (playerWeaponData4.Script != null)
		{
			playerWeaponData4.Script.Method00983();
		}
	}

	private void Method06865()
	{
		if (enum104_10 == Enum104.Knife)
		{
			if (playerWeaponData4.Enabled)
			{
				Method00434(Enum104.Rifle);
			}
			else if (playerWeaponData3.Enabled)
			{
				Method00434(Enum104.Pistol);
			}
		}
		else if (enum104_10 == Enum104.Pistol)
		{
			if (playerWeaponData2.Enabled)
			{
				Method00434(Enum104.Knife);
			}
			else if (playerWeaponData4.Enabled)
			{
				Method00434(Enum104.Rifle);
			}
		}
		else if (enum104_10 == Enum104.Rifle)
		{
			if (playerWeaponData3.Enabled)
			{
				Method00434(Enum104.Pistol);
			}
			else if (playerWeaponData2.Enabled)
			{
				Method00434(Enum104.Knife);
			}
		}
	}

	private void Method00417(PlayerWeaponData playerWeaponData8)
	{
		Class359 class359_1 = new Class359();
		class359_1.playerWeaponData1 = playerWeaponData8;
		class359_1.monoBehaviour408_7 = this;
		Class078.Method01810("PlayerWeapons.Fire");
		if (flag577 || (class359_1.playerWeaponData1.FireUp && flag574) || class359_1.playerWeaponData1.LastFire > Time.time || flag580 || !class359_1.playerWeaponData1.CanFire)
		{
			return;
		}
		if (CryptoBool.Method00074(class359_1.playerWeaponData1.Script.knifeSettings1.Enabled))
		{
			class359_1.playerWeaponData1.LastFire = Time.time + CryptoFloat.Method00074(class359_1.playerWeaponData1.FireRate);
			monoBehaviour284_3.Method01657(class359_1.playerWeaponData1.FireSound);
			class359_1.playerWeaponData1.Script.Method00417();
			TimerManager.In(CryptoFloat.Method00074(class359_1.playerWeaponData1.Script.knifeSettings1.Delay), class359_1.Method06851);
		}
		else if (CryptoInt.Method00074(class359_1.playerWeaponData1.Ammo) > 0)
		{
			PlayerWeaponData playerWeaponData14 = class359_1.playerWeaponData1;
			playerWeaponData14.Ammo = CryptoInt.Method00094(playerWeaponData14.Ammo);
			class359_1.playerWeaponData1.LastFire = Time.time + CryptoFloat.Method00074(class359_1.playerWeaponData1.FireRate);
			monoBehaviour284_3.Method01657(class359_1.playerWeaponData1.FireSound);
			class359_1.playerWeaponData1.Script.Method00417();
			Method06871(class359_1.playerWeaponData1);
			if (flag575 && class359_1.playerWeaponData1.Scope && CryptoFloat.Method00074(class359_1.playerWeaponData1.ScopeRecoil) != (float)MonoBehaviour403.int0)
			{
				MonoBehaviour041 monoBehaviour041_6 = MonoBehaviour309.Method01085().monoBehaviour041_1;
				monoBehaviour041_6.Method01271(monoBehaviour041_6.Method01246() - CryptoFloat.Method00074(class359_1.playerWeaponData1.ScopeRecoil));
				float num = CryptoFloat.Method00074(class359_1.playerWeaponData1.ScopeRecoil) / (float)MonoBehaviour403.int2;
				MonoBehaviour041 iIIIJJIJJJIIJJIIIIJJJJIJIJJJJIIJIJIJIJIJJIJIJJI2 = MonoBehaviour309.Method01085().monoBehaviour041_1;
				iIIIJJIJJJIIJJIIIIJJJJIJIJJJJIIJIJIJIJIJJIJIJJI2.Method01260(iIIIJJIJJJIIJJIIIIJJJJIJIJJJJIIJIJIJIJIJJIJIJJI2.Method01275() + UnityEngine.Random.Range(0f - num, num));
			}
		}
		else if (CryptoInt.Method00074(class359_1.playerWeaponData1.AmmoMax) == 0)
		{
			Method01980(class359_1.playerWeaponData1);
		}
		else
		{
			Method00432(class359_1.playerWeaponData1);
		}
		Class078.Method01811();
	}

	public CryptoInt[] Method06866(int[] arrayOfNumber47)
	{
		if (arrayOfNumber47 == null)
		{
			return new CryptoInt[1];
		}
		CryptoInt[] array = new CryptoInt[arrayOfNumber47.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = CryptoInt.Method00074(arrayOfNumber47[i]);
		}
		return array;
	}

	public void Method06855()
	{
		Method06855(MonoBehaviour096.enum104_2);
	}

	private void Method01042()
	{
		if (flag574)
		{
			Method01770();
		}
		if (MonoBehaviour122.Method02829() && number879 >= 1844f)
		{
			if (number879 >= 1575f)
			{
				Method05055(true);
				number879 = 1363f;
			}
			number879 += Time.deltaTime;
		}
	}

	public void Method06867()
	{
		if (flag575)
		{
			Method06874(true);
		}
		if (MonoBehaviour309.Method01085().flag54)
		{
			MonoBehaviour182.Method03846(false);
		}
	}

	public void Method00434(Enum104 enum104_26)
	{
		Method00434(enum104_26, true);
	}

	public void Method01770()
	{
		Class078.Method01810("PlayerWeapons.FireWeapon");
		if (flag572 && !flag576 && MonoBehaviour309.Method05578() != Enum017.EndRound)
		{
			switch (enum104_10)
			{
			case Enum104.Knife:
				Method00417(playerWeaponData2);
				break;
			case Enum104.Pistol:
				Method00417(playerWeaponData3);
				break;
			case Enum104.Rifle:
				Method00417(playerWeaponData4);
				break;
			}
			Class078.Method01811();
		}
	}

	public void Method06868(Enum104 enum104_27)
	{
		if (enum104_27 != Enum104.Knife)
		{
			PlayerWeaponData playerWeaponData = Method00499(enum104_27);
			if (playerWeaponData.Enabled)
			{
				WeaponData weaponData = MonoBehaviour096.Method00499(CryptoInt.Method00074(playerWeaponData.ID));
				playerWeaponData.Ammo = CryptoInt.Method00074(CryptoInt.Method00074(weaponData.Ammo));
				playerWeaponData.AmmoTotal = CryptoInt.Method00074(CryptoInt.Method00074(weaponData.Ammo));
				playerWeaponData.AmmoMax = CryptoInt.Method00074(CryptoInt.Method00074(weaponData.MaxAmmo));
			}
		}
	}

	private void Method00475(int number2892, WeaponCustomData weaponCustomData11)
	{
		WeaponData weaponData = MonoBehaviour096.Method00499(number2892);
		Method00475(weaponData.Type, weaponData, true, weaponCustomData11);
	}

	private byte[] Method06869(CryptoInt[] arrayOfCryptoInt5)
	{
		byte[] array = new byte[arrayOfCryptoInt5.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = (byte)CryptoInt.Method00074(arrayOfCryptoInt5[i]);
		}
		return array;
	}

	private void Method06870(PlayerWeaponData playerWeaponData9)
	{
		playerWeaponData9.ID.Method00169();
		playerWeaponData9.FaceDamage.Method00169();
		playerWeaponData9.BodyDamage.Method00169();
		playerWeaponData9.HandDamage.Method00169();
		playerWeaponData9.LegDamage.Method00169();
		playerWeaponData9.FireRate.Method00169();
		playerWeaponData9.Accuracy.Method00169();
		playerWeaponData9.FireAccuracy.Method00169();
		playerWeaponData9.FireBullets.Method00169();
		playerWeaponData9.ReloadTime.Method00169();
		playerWeaponData9.Distance.Method00169();
		playerWeaponData9.Mass.Method00169();
		playerWeaponData9.ScopeSize.Method00169();
		playerWeaponData9.ScopeSensitivity.Method00169();
		playerWeaponData9.ScopeRecoil.Method00169();
		playerWeaponData9.ScopeAccuracy.Method00169();
		playerWeaponData9.Scope2Size.Method00169();
		playerWeaponData9.Scope2Sensitivity.Method00169();
		playerWeaponData9.Ammo.Method00169();
		playerWeaponData9.AmmoTotal.Method00169();
		playerWeaponData9.AmmoMax.Method00169();
		playerWeaponData9.Skin.Method00169();
		playerWeaponData9.FireStat.Method00169();
	}

	private void Method06871(PlayerWeaponData playerWeaponData10)
	{
		Class078.Method01810("PlayerWeapons.FireData");
		MonoBehaviour302.Method00488(CryptoInt.Method00074(playerWeaponData10.Ammo), CryptoInt.Method00074(playerWeaponData10.AmmoMax), flag578, CryptoInt.Method00074(playerWeaponData10.ReloadWarning));
		Class303 class303_10 = Class303.Method00607();
		if (enum104_10 == Enum104.Knife)
		{
			class303_10.flag472 = true;
		}
		for (int i = MonoBehaviour403.int0; i < CryptoInt.Method00074(playerWeaponData10.FireBullets); i++)
		{
			if (flag575 && playerWeaponData10.Scope)
			{
				cryptoVector2_3 = CryptoVector2.Method00074(MonoBehaviour182.Method00417(CryptoFloat.Method00074(playerWeaponData10.ScopeAccuracy)));
			}
			else
			{
				cryptoVector2_3 = CryptoVector2.Method00074(MonoBehaviour182.Method00417(CryptoFloat.Method00074(playerWeaponData10.FireAccuracy)));
			}
			cryptoVector2_3.x = UnityEngine.Random.Range(0f - cryptoVector2_3.x, cryptoVector2_3.x);
			cryptoVector2_3.y = UnityEngine.Random.Range(0f - cryptoVector2_3.y, cryptoVector2_3.y);
			ray6 = camera26.ViewportPointToRay(new Vector3(MonoBehaviour403.float05 + cryptoVector2_3.x, MonoBehaviour403.float05 + cryptoVector2_3.y, MonoBehaviour403.int0));
			if (Class226.Method04557(ray6, CryptoFloat.Method00074(playerWeaponData10.Distance), layerMask2))
			{
				Class078.Method01810("nRaycast.RaycastFire => True");
				Class078.Method01810("1");
				if (class303_10.byteValue160 == MonoBehaviour403.int200)
				{
					class303_10.byteValue160 = (byte)class303_10.class103_20.number207;
					class303_10.class103_20.Method00212(Class226.vector3_108);
					class303_10.class103_21.Method00212(Vector3.zero);
				}
				Class078.Method01811();
				Class078.Method01810("2");
				struct016_2.Method00210(CryptoInt.Method00074(playerWeaponData10.BodyDamage), MonoBehaviour309.Method01085().transform11.position, MonoBehaviour309.Method01085().enum092_2, CryptoInt.Method00074(playerWeaponData10.ID), CryptoInt.Method00074(playerWeaponData10.Skin), Class033.Method01085().Method00620(), false);
				Class078.Method01811();
				Class078.Method01810("3");
				Class226.monoBehaviour159_1.monoBehaviour071_1.Method00419(struct016_2);
				Class078.Method01811();
				Class078.Method01810("SparkEffectManager.Fire");
				if (!flag575)
				{
					MonoBehaviour254.Method00417(Class226.vector3_108, Class226.number464);
				}
				Class078.Method01811();
			}
			else
			{
				if (!Physics.Raycast(ray6, out raycastHit10, CryptoFloat.Method00074(playerWeaponData10.Distance), layerMask2))
				{
					continue;
				}
				transform131 = raycastHit10.transform;
				if (transform131.CompareTag("IgnoreDecal") || transform131.CompareTag("PlayerSkin"))
				{
					continue;
				}
				if (transform131.CompareTag("RigidbodyObject") && flag581)
				{
					raycastHit10.transform.GetComponent<MonoBehaviour079>().Method02168(camera26.transform.forward * number880);
					continue;
				}
				MonoBehaviour150 tutorialTarget = raycastHit10.transform.GetComponent<MonoBehaviour150>();
				MonoBehaviour325 rangeTarget = raycastHit10.transform.GetComponent<MonoBehaviour325>();
				if (tutorialTarget != null || rangeTarget != null)
				{
					struct016_2 = Struct016.Method00607(CryptoInt.Method00074(playerWeaponData10.BodyDamage), MonoBehaviour309.Method01085().transform11.position, MonoBehaviour309.Method01085().enum092_2, CryptoInt.Method00074(playerWeaponData10.ID), CryptoInt.Method00074(playerWeaponData10.Skin), Class033.Method01085().Method00620(), false);
					if (tutorialTarget != null)
					{
						tutorialTarget.Method00419(struct016_2);
					}
					else
					{
						rangeTarget.Method00419(struct016_2);
					}
					continue;
				}
				if (transform131.CompareTag("DamageObject"))
				{
					struct016_2 = Struct016.Method00607(CryptoInt.Method00074(playerWeaponData10.BodyDamage), MonoBehaviour309.Method01085().transform11.position, MonoBehaviour309.Method01085().enum092_2, CryptoInt.Method00074(playerWeaponData10.ID), CryptoInt.Method00074(playerWeaponData10.Skin), Class033.Method01085().Method00620(), false);
					raycastHit10.transform.SendMessage("Method00419", struct016_2, SendMessageOptions.DontRequireReceiver);
					continue;
				}
				class303_10.class103_20.Method00212(raycastHit10.point);
				class303_10.class103_21.Method00212(raycastHit10.normal);
				if (!flag575)
				{
					MonoBehaviour254.Method00417(raycastHit10.point, raycastHit10.distance);
				}
			}
		}
		MonoBehaviour309.monoBehaviour383_6.Method01770(class303_10);
		Class078.Method01811();
	}

	public void Method05055()
	{
		Method05055(enum104_10, false);
	}

	public void Method06872()
	{
		if (flag575)
		{
			Method06874(false);
		}
		if (MonoBehaviour309.Method01085().flag54)
		{
			MonoBehaviour182.Method03846(false);
		}
	}

	private void OnDisable()
	{
		MonoBehaviour182.Method03846(false);
		MonoBehaviour232.delegate047_1 = (MonoBehaviour232.Delegate047)Delegate.Remove(MonoBehaviour232.delegate047_1, new MonoBehaviour232.Delegate047(Method00462));
		MonoBehaviour232.delegate047_3 = (MonoBehaviour232.Delegate047)Delegate.Remove(MonoBehaviour232.delegate047_3, new MonoBehaviour232.Delegate047(Method00840));
		flag576 = false;
		flag574 = false;
		nTimer7.Cancel("ReloadTime");
		nTimer7.Cancel("WieldedTime");
	}

	[CompilerGenerated]
	private void Method06873()
	{
		PlayerWeaponData playerWeaponData = Method06857();
		flag576 = false;
		if (flag578)
		{
			playerWeaponData.Ammo = playerWeaponData.AmmoTotal;
		}
		else if (CryptoInt.Method00074(playerWeaponData.AmmoMax) > CryptoInt.Method00074(playerWeaponData.AmmoTotal))
		{
			playerWeaponData.AmmoMax = CryptoInt.Method00074(CryptoInt.Method00074(playerWeaponData.AmmoMax) - (CryptoInt.Method00074(playerWeaponData.AmmoTotal) - CryptoInt.Method00074(playerWeaponData.Ammo)));
			playerWeaponData.Ammo = playerWeaponData.AmmoTotal;
		}
		else
		{
			int num = CryptoInt.Method00074(playerWeaponData.Ammo);
			playerWeaponData.Ammo = CryptoInt.Method00074(CryptoInt.Method00074(playerWeaponData.Ammo) + CryptoInt.Method00074(playerWeaponData.AmmoMax));
			playerWeaponData.Ammo = CryptoInt.Method00074(Mathf.Min(CryptoInt.Method00074(playerWeaponData.AmmoTotal), CryptoInt.Method00074(playerWeaponData.Ammo)));
			playerWeaponData.AmmoMax = CryptoInt.Method00074(CryptoInt.Method00074(playerWeaponData.AmmoMax) - (CryptoInt.Method00074(playerWeaponData.Ammo) - num));
			playerWeaponData.AmmoMax = CryptoInt.Method00074(Mathf.Max(MonoBehaviour403.int0, CryptoInt.Method00074(playerWeaponData.AmmoMax)));
		}
		MonoBehaviour302.Method00488(CryptoInt.Method00074(playerWeaponData.Ammo), CryptoInt.Method00074(playerWeaponData.AmmoMax), flag578, CryptoInt.Method00074(playerWeaponData.ReloadWarning));
	}

	private void Method01980(PlayerWeaponData playerWeaponData11)
	{
		if (!flag579)
		{
			flag579 = true;
			playerWeaponData11.Script.Method01980();
			monoBehaviour284_3.Method01657(Enum049.AmmoEmpty);
		}
	}

	private void Method00475(Enum104 enum104_28, WeaponData weaponData7, bool flag1364, WeaponCustomData weaponCustomData12)
	{
		PlayerWeaponData playerWeaponData = new PlayerWeaponData();
		if (weaponData7 != null && !dictionary111.ContainsKey(CryptoString.Method00074(weaponData7.Name)) && weaponData7.FpsPrefab != null)
		{
			GameObject fpsPrefab = weaponData7.FpsPrefab;
			fpsPrefab = Class243.Method00992(fpsPrefab, MonoBehaviour309.Method01085().monoBehaviour041_1.transform);
			dictionary111.Add(CryptoString.Method00074(weaponData7.Name), fpsPrefab);
			fpsPrefab.SetActive(true);
		}
		if (weaponData7 != null)
		{
			playerWeaponData.Enabled = true;
			playerWeaponData.CustomData = false;
			playerWeaponData.ID = CryptoInt.Method00074(CryptoInt.Method00074(weaponData7.ID));
			playerWeaponData.CanFire = CryptoBool.Method00074(weaponData7.CanFire);
			playerWeaponData.Name = CryptoString.Method00074(CryptoString.Method00074(weaponData7.Name));
			playerWeaponData.FaceDamage = CryptoInt.Method00074(CryptoInt.Method00074(weaponData7.FaceDamage));
			playerWeaponData.BodyDamage = CryptoInt.Method00074(CryptoInt.Method00074(weaponData7.BodyDamage));
			playerWeaponData.HandDamage = CryptoInt.Method00074(CryptoInt.Method00074(weaponData7.HandDamage));
			playerWeaponData.LegDamage = CryptoInt.Method00074(CryptoInt.Method00074(weaponData7.LegDamage));
			playerWeaponData.FireRate = CryptoFloat.Method00074(CryptoFloat.Method00074(weaponData7.FireRate));
			playerWeaponData.Accuracy = CryptoFloat.Method00074(CryptoFloat.Method00074(weaponData7.Accuracy));
			playerWeaponData.FireAccuracy = CryptoFloat.Method00074(CryptoFloat.Method00074(weaponData7.FireAccuracy));
			playerWeaponData.Ammo = CryptoInt.Method00074(CryptoInt.Method00074(weaponData7.Ammo));
			playerWeaponData.AmmoTotal = CryptoInt.Method00074(CryptoInt.Method00074(weaponData7.Ammo));
			playerWeaponData.AmmoMax = CryptoInt.Method00074(CryptoInt.Method00074(weaponData7.MaxAmmo));
			playerWeaponData.Mass = CryptoFloat.Method00074(CryptoFloat.Method00074(weaponData7.Mass));
			playerWeaponData.FireBullets = CryptoInt.Method00074(CryptoInt.Method00074(weaponData7.FireBullets));
			playerWeaponData.ReloadTime = CryptoFloat.Method00074(CryptoFloat.Method00074(weaponData7.ReloadTime));
			playerWeaponData.ReloadWarning = CryptoInt.Method00074(CryptoInt.Method00074(weaponData7.ReloadWarning));
			playerWeaponData.Distance = CryptoFloat.Method00074(CryptoFloat.Method00074(weaponData7.Distance));
			playerWeaponData.Scope = CryptoBool.Method00074(weaponData7.Scope);
			playerWeaponData.ScopeSize = CryptoInt.Method00074(CryptoInt.Method00074(weaponData7.ScopeSize));
			playerWeaponData.ScopeSensitivity = CryptoFloat.Method00074(CryptoFloat.Method00074(weaponData7.ScopeSensitivity));
			playerWeaponData.ScopeRecoil = CryptoFloat.Method00074(CryptoFloat.Method00074(weaponData7.ScopeRecoil));
			playerWeaponData.ScopeAccuracy = CryptoFloat.Method00074(CryptoFloat.Method00074(weaponData7.ScopeAccuracy));
			playerWeaponData.Scope2 = CryptoBool.Method00074(weaponData7.Scope2);
			playerWeaponData.Scope2Size = CryptoInt.Method00074(CryptoInt.Method00074(weaponData7.Scope2Size));
			playerWeaponData.Scope2Sensitivity = CryptoFloat.Method00074(CryptoFloat.Method00074(weaponData7.Scope2Sensitivity));
			playerWeaponData.FireSound = weaponData7.FireSound;
			playerWeaponData.ReloadSound = weaponData7.ReloadSound;
			playerWeaponData.Skin = CryptoInt.Method00074(MonoBehaviour047.Method01519(CryptoInt.Method00074(playerWeaponData.ID)));
			playerWeaponData.FireStat = CryptoInt.Method00074(MonoBehaviour047.Method01524(CryptoInt.Method00074(playerWeaponData.ID), CryptoInt.Method00074(playerWeaponData.Skin)));
			playerWeaponData.Stickers = Method06859(MonoBehaviour047.Method01534(CryptoInt.Method00074(playerWeaponData.ID), CryptoInt.Method00074(playerWeaponData.Skin)).Method00034());
			playerWeaponData.LastFire = 0f;
			playerWeaponData.Script = dictionary111[CryptoString.Method00074(weaponData7.Name)].GetComponent<MonoBehaviour068>();
			if (weaponCustomData12 != null)
			{
				playerWeaponData.CustomData = weaponCustomData12.CustomData;
				if (CryptoInt.Method00074(weaponCustomData12.FaceDamage) != -MonoBehaviour403.int1)
				{
					playerWeaponData.FaceDamage = CryptoInt.Method00074(CryptoInt.Method00074(weaponCustomData12.FaceDamage));
				}
				if (CryptoInt.Method00074(weaponCustomData12.BodyDamage) != -MonoBehaviour403.int1)
				{
					playerWeaponData.BodyDamage = CryptoInt.Method00074(CryptoInt.Method00074(weaponCustomData12.BodyDamage));
				}
				if (CryptoInt.Method00074(weaponCustomData12.HandDamage) != -MonoBehaviour403.int1)
				{
					playerWeaponData.HandDamage = CryptoInt.Method00074(CryptoInt.Method00074(weaponCustomData12.HandDamage));
				}
				if (CryptoInt.Method00074(weaponCustomData12.LegDamage) != -MonoBehaviour403.int1)
				{
					playerWeaponData.LegDamage = CryptoInt.Method00074(CryptoInt.Method00074(weaponCustomData12.LegDamage));
				}
				if (CryptoInt.Method00074(weaponCustomData12.Ammo) != -MonoBehaviour403.int1)
				{
					playerWeaponData.Ammo = CryptoInt.Method00074(CryptoInt.Method00074(weaponCustomData12.Ammo));
				}
				if (CryptoInt.Method00074(weaponCustomData12.AmmoMax) != -MonoBehaviour403.int1)
				{
					playerWeaponData.AmmoMax = CryptoInt.Method00074(CryptoInt.Method00074(weaponCustomData12.AmmoMax));
				}
				if (CryptoInt.Method00074(weaponCustomData12.AmmoTotal) != -MonoBehaviour403.int1)
				{
					playerWeaponData.AmmoTotal = CryptoInt.Method00074(CryptoInt.Method00074(weaponCustomData12.AmmoTotal));
				}
				if (weaponCustomData12.Mass != 0f - MonoBehaviour403.float1)
				{
					playerWeaponData.Mass = CryptoFloat.Method00074(weaponCustomData12.Mass);
				}
				if (CryptoInt.Method00074(weaponCustomData12.Skin) != -MonoBehaviour403.int1)
				{
					playerWeaponData.Skin = CryptoInt.Method00074(CryptoInt.Method00074(weaponCustomData12.Skin));
				}
				if (CryptoInt.Method00074(weaponCustomData12.FireStatCounter) >= 0)
				{
					playerWeaponData.FireStat = CryptoInt.Method00074(CryptoInt.Method00074(weaponCustomData12.FireStatCounter));
				}
				else if (playerWeaponData.CustomData)
				{
					playerWeaponData.FireStat = CryptoInt.Method00074(-1);
				}
				if (weaponCustomData12.Stickers != null && weaponCustomData12.Stickers.Length > 0)
				{
					playerWeaponData.Stickers = weaponCustomData12.Stickers;
				}
				else if (playerWeaponData.CustomData)
				{
					playerWeaponData.Stickers = new CryptoInt[0];
				}
			}
			try
			{
				playerWeaponData.Script.Method00475(playerWeaponData);
			}
			catch
			{
				// Префаб уже добавлен в dictionary111 и активирован, поэтому при сбое прячем его,
				// чтобы он не остался видимым без записи в playerWeaponData2/3/4.
				if (playerWeaponData.Script != null)
				{
					playerWeaponData.Script.gameObject.SetActive(false);
				}
				throw;
			}
		}
		else
		{
			playerWeaponData.Enabled = false;
		}
		switch (enum104_28)
		{
		case Enum104.Knife:
			playerWeaponData2 = playerWeaponData;
			break;
		case Enum104.Pistol:
			playerWeaponData3 = playerWeaponData;
			break;
		case Enum104.Rifle:
			playerWeaponData4 = playerWeaponData;
			break;
		}
	}

	public void Method06855(Enum104 enum104_29, int number2893, int number2895, int number2894, WeaponCustomData weaponCustomData14, WeaponCustomData weaponCustomData15, WeaponCustomData weaponCustomData13)
	{
		Class356 class356_1 = new Class356();
		class356_1.enum104_8 = enum104_29;
		class356_1.monoBehaviour408_4 = this;
		flag580 = true;
		camera27.cullingMask = 0;
		Method06872();
		Method04046();
		try
		{
			Method00475(number2893, weaponCustomData14);
			Method00475(number2895, weaponCustomData15);
			Method00475(number2894, weaponCustomData13);
			TimerManager.In(MonoBehaviour403.float005, class356_1.Method06828);
			Method06856();
		}
		catch (Exception exception)
		{
			RecoverWeaponLoad(exception);
		}
	}

	public void Method05055(Enum104 enum104_30)
	{
		Method05055(enum104_30, false);
	}

	public void Method06855(Enum104 enum104_31, WeaponCustomData weaponCustomData17, WeaponCustomData weaponCustomData18, WeaponCustomData weaponCustomData16)
	{
		Class355 class355_1 = new Class355();
		class355_1.enum104_7 = enum104_31;
		class355_1.monoBehaviour408_3 = this;
		flag580 = true;
		camera27.cullingMask = 0;
		Method06872();
		Method04046();
		try
		{
			Method00475(Enum104.Knife, weaponCustomData17);
			Method00475(Enum104.Pistol, weaponCustomData18);
			Method00475(Enum104.Rifle, weaponCustomData16);
			TimerManager.In(MonoBehaviour403.float005, class355_1.Method06821);
			Method06856();
		}
		catch (Exception exception)
		{
			RecoverWeaponLoad(exception);
		}
	}

	private void RecoverWeaponLoad(Exception exception)
	{
		Debug.LogException(exception);
		flag580 = false;
		camera27.cullingMask = int.MinValue;
		Method06856();
	}

	private void Method06874(bool flag1365)
	{
		if ((flag1365 && flag576) || (!Method06857().Scope && !Method06857().Scope2 && flag1365))
		{
			return;
		}
		flag575 = !flag575;
		MonoBehaviour315.flag443 = flag575;
		DOTween.Kill("Scope");
		DOTween.Kill("Scope2");
		if (flag575)
		{
			if (Method06857().Scope)
			{
				camera26.DOFieldOfView(CryptoInt.Method00074(Method06857().ScopeSize), MonoBehaviour403.float02).id = "Scope";
				camera27.fieldOfView = MonoBehaviour403.int1;
				MonoBehaviour182.Method03856(true);
			}
			else if (Method06857().Scope2)
			{
				camera26.DOFieldOfView(CryptoInt.Method00074(Method06857().Scope2Size), MonoBehaviour403.float02).id = "Scope";
				camera27.DOFieldOfView(CryptoInt.Method00074(Method06857().Scope2Size), MonoBehaviour403.float02).id = "Scope2";
			}
		}
		else
		{
			DOTween.Kill("Scope");
			DOTween.Kill("Scope2");
			camera26.DOFieldOfView(MonoBehaviour403.float60, MonoBehaviour403.float02).id = "Scope";
			if (Method06857().Scope2)
			{
				camera27.DOFieldOfView(MonoBehaviour403.float60, MonoBehaviour403.float02).id = "Scope2";
			}
			else
			{
				camera27.fieldOfView = MonoBehaviour403.float60;
			}
			MonoBehaviour182.Method03856(false);
		}
		Method06857().Script.Method01981();
	}

	public void Method00434(Enum104 enum104_32, bool flag1366)
	{
		if ((flag1366 && enum104_10 == enum104_32) || !Method00499(enum104_32).Enabled)
		{
			return;
		}
		Method06872();
		Method04046();
		enum104_10 = enum104_32;
		PlayerWeaponData playerWeaponData = Method06857();
		MonoBehaviour182.Method00473(CryptoFloat.Method00074(playerWeaponData.Accuracy));
		MonoBehaviour302.Method00488(CryptoInt.Method00074(playerWeaponData.Ammo), CryptoInt.Method00074(playerWeaponData.AmmoMax), flag578, CryptoInt.Method00074(playerWeaponData.ReloadWarning));
		MonoBehaviour217.Method04315().Method00901().SetActive(playerWeaponData.Scope || playerWeaponData.Scope2);
		MonoBehaviour309.Method01085().Method00865(CryptoFloat.Method00074(playerWeaponData.Mass));
		nTimer7.Cancel("ReloadTime");
		flag576 = false;
		monoBehaviour284_3.Method01279();
		nTimer7.Cancel("WieldedTime");
		flag577 = true;
		if (!nTimer7.Contains("WieldedTime"))
		{
			nTimer7.Create("WieldedTime", MonoBehaviour403.float05, () =>
			{
				flag577 = false;
			});
		}
		nTimer7.In("WieldedTime");
		switch (enum104_32)
		{
		case Enum104.Knife:
			playerWeaponData2.Script.Method00985();
			MonoBehaviour309.monoBehaviour383_6.Method00434(playerWeaponData2);
			break;
		case Enum104.Pistol:
			playerWeaponData3.Script.Method00985();
			MonoBehaviour309.monoBehaviour383_6.Method00434(playerWeaponData3);
			break;
		case Enum104.Rifle:
			playerWeaponData4.Script.Method00985();
			MonoBehaviour309.monoBehaviour383_6.Method00434(playerWeaponData4);
			break;
		}
	}

	private void Method00432(PlayerWeaponData playerWeaponData12)
	{
		if (!playerWeaponData12.Enabled || flag577)
		{
			return;
		}
		if (flag575)
		{
			Method06872();
		}
		if (CryptoInt.Method00074(playerWeaponData12.Ammo) == CryptoInt.Method00074(playerWeaponData12.AmmoTotal) || CryptoInt.Method00074(playerWeaponData12.AmmoMax) == MonoBehaviour403.int0)
		{
			playerWeaponData12.Script.Method01964();
			return;
		}
		flag576 = true;
		monoBehaviour284_3.Method01657(playerWeaponData12.ReloadSound);
		playerWeaponData12.Script.Method00432(CryptoFloat.Method00074(playerWeaponData12.ReloadTime));
		MonoBehaviour309.monoBehaviour383_6.Method06571();
		if (!nTimer7.Contains("ReloadTime"))
		{
			nTimer7.Create("ReloadTime", CryptoFloat.Method00074(playerWeaponData12.ReloadTime) + MonoBehaviour403.float05, () =>
			{
				PlayerWeaponData playerWeaponData = Method06857();
				flag576 = false;
				if (flag578)
				{
					playerWeaponData.Ammo = playerWeaponData.AmmoTotal;
				}
				else if (CryptoInt.Method00074(playerWeaponData.AmmoMax) > CryptoInt.Method00074(playerWeaponData.AmmoTotal))
				{
					playerWeaponData.AmmoMax = CryptoInt.Method00074(CryptoInt.Method00074(playerWeaponData.AmmoMax) - (CryptoInt.Method00074(playerWeaponData.AmmoTotal) - CryptoInt.Method00074(playerWeaponData.Ammo)));
					playerWeaponData.Ammo = playerWeaponData.AmmoTotal;
				}
				else
				{
					int num = CryptoInt.Method00074(playerWeaponData.Ammo);
					playerWeaponData.Ammo = CryptoInt.Method00074(CryptoInt.Method00074(playerWeaponData.Ammo) + CryptoInt.Method00074(playerWeaponData.AmmoMax));
					playerWeaponData.Ammo = CryptoInt.Method00074(Mathf.Min(CryptoInt.Method00074(playerWeaponData.AmmoTotal), CryptoInt.Method00074(playerWeaponData.Ammo)));
					playerWeaponData.AmmoMax = CryptoInt.Method00074(CryptoInt.Method00074(playerWeaponData.AmmoMax) - (CryptoInt.Method00074(playerWeaponData.Ammo) - num));
					playerWeaponData.AmmoMax = CryptoInt.Method00074(Mathf.Max(MonoBehaviour403.int0, CryptoInt.Method00074(playerWeaponData.AmmoMax)));
				}
				MonoBehaviour302.Method00488(CryptoInt.Method00074(playerWeaponData.Ammo), CryptoInt.Method00074(playerWeaponData.AmmoMax), flag578, CryptoInt.Method00074(playerWeaponData.ReloadWarning));
			});
		}
		nTimer7.In("ReloadTime", CryptoFloat.Method00074(playerWeaponData12.ReloadTime) + MonoBehaviour403.float05);
	}

	[ContextMenu("UpdateValue")]
	private void Method00169()
	{
		cryptoVector2_3.Method00169();
		Method06870(Method06857());
	}

	public PlayerWeaponData Method00499(int number2896)
	{
		if (CryptoInt.Method00074(playerWeaponData2.ID) == number2896)
		{
			return playerWeaponData2;
		}
		if (CryptoInt.Method00074(playerWeaponData3.ID) == number2896)
		{
			return playerWeaponData3;
		}
		if (CryptoInt.Method00074(playerWeaponData4.ID) == number2896)
		{
			return playerWeaponData4;
		}
		return null;
	}

	public void Method05055(Enum104 enum104_33, bool flag1367)
	{
		if (enum104_33 == Enum104.Knife)
		{
			return;
		}
		PlayerWeaponData playerWeaponData = Method00499(enum104_33);
		if (playerWeaponData.Enabled)
		{
			bool flag = MonoBehaviour122.Method02825(false, (byte)CryptoInt.Method00074(playerWeaponData.ID), (byte)CryptoInt.Method00074(playerWeaponData.Skin), true, MonoBehaviour309.Method01085().transform11.position, MonoBehaviour309.Method01085().transform11.eulerAngles, Method06869(playerWeaponData.Stickers), CryptoInt.Method00074(playerWeaponData.FireStat), CryptoInt.Method00074(playerWeaponData.Ammo), CryptoInt.Method00074(playerWeaponData.AmmoMax));
			if (flag1367 && flag)
			{
				playerWeaponData.Enabled = false;
				Method06865();
			}
		}
	}

	private void Method06875(PlayerWeaponData playerWeaponData13)
	{
		playerWeaponData13.ID.Method00180();
		playerWeaponData13.FaceDamage.Method00169();
		playerWeaponData13.BodyDamage.Method00180();
		playerWeaponData13.HandDamage.Method00180();
		playerWeaponData13.LegDamage.Method00169();
		playerWeaponData13.FireRate.Method00169();
		playerWeaponData13.Accuracy.Method00169();
		playerWeaponData13.FireAccuracy.Method00169();
		playerWeaponData13.FireBullets.Method00169();
		playerWeaponData13.ReloadTime.Method00169();
		playerWeaponData13.Distance.Method00169();
		playerWeaponData13.Mass.Method00174();
		playerWeaponData13.ScopeSize.Method00169();
		playerWeaponData13.ScopeSensitivity.Method00174();
		playerWeaponData13.ScopeRecoil.Method00169();
		playerWeaponData13.ScopeAccuracy.Method00169();
		playerWeaponData13.Scope2Size.Method00180();
		playerWeaponData13.Scope2Sensitivity.Method00174();
		playerWeaponData13.Ammo.Method00169();
		playerWeaponData13.AmmoTotal.Method00169();
		playerWeaponData13.AmmoMax.Method00169();
		playerWeaponData13.Skin.Method00180();
		playerWeaponData13.FireStat.Method00180();
	}
}
