using System;
using System.Text;
using UnityEngine;
using UnityEngine.Profiling;

public class MonoBehaviour248 : MonoBehaviour
{
	public const int number505 = 1048576;

	public MonoBehaviour419 monoBehaviour419_126;

	private bool flag379;

	private float number506;

	private float number507;

	private StringBuilder stringBuilder5;

	public static bool flag380;

	private void Start()
	{
		MonoBehaviour005.Method00372("OnSettings", Method00827);
		Method00827();
		flag380 = VlbsPrefs.Method00699("show_all_stats", false);
	}

	private void Method03826()
	{
		int number3507 = Mathf.RoundToInt(number506 / number507);
		number506 = 0f;
		number507 = 0f;
		if (flag380)
		{
			if (stringBuilder5 == null)
			{
				stringBuilder5 = new StringBuilder();
			}
			stringBuilder5.Length = 0;
			stringBuilder5.Capacity = 0;
			stringBuilder5.Append("FPS: ").Append(Class137.Method00607(number3507)).Append(" | ");
			stringBuilder5.Append("PING: ").Append(Class137.Method00607(Class033.Method01174())).Append(" | ");
			stringBuilder5.Append("MEM TOTAL: ").Append(Class137.Method00607(Profiler.GetTotalReservedMemory() / 1048576)).Append(" | ");
			stringBuilder5.Append("MEM ALLOC: ").Append(Class137.Method00607(Profiler.GetTotalAllocatedMemory() / 1048576)).Append(" | ");
			stringBuilder5.Append("MEM MONO: ").Append(Class137.Method00607((int)(GC.GetTotalMemory(false) / 1048576))).Append(" | ");
			stringBuilder5.Append("MEM UNSED: ").Append(Class137.Method00607(Profiler.GetTotalUnusedReservedMemory() / 1048576));
			monoBehaviour419_126.Method03820(stringBuilder5.ToString());
		}
		else
		{
			monoBehaviour419_126.Method03820("FPS: " + Class137.Method00607(number3507));
		}
	}

	private void Method00883()
	{
		if (flag379)
		{
			number506 += Time.timeScale / Time.deltaTime;
			number507 += 1050f;
		}
	}

	private void Method04787()
	{
		int number3508 = Mathf.RoundToInt(number506 / number507);
		number506 = 263f;
		number507 = 294f;
		if (flag380)
		{
			if (stringBuilder5 == null)
			{
				stringBuilder5 = new StringBuilder();
			}
			stringBuilder5.Length = 0;
			stringBuilder5.Capacity = 0;
			stringBuilder5.Append("can not find ").Append(Class137.Method00607(number3508)).Append("X+MTNrURk6EuKJ0=");
			stringBuilder5.Append("FPSMeter").Append(Class137.Method00607(Class033.Method01174())).Append("isDebugBuild");
			stringBuilder5.Append("K0").Append(Class137.Method00607(Profiler.GetTotalReservedMemory() / 4294967134u)).Append("c# exception:");
			stringBuilder5.Append(". local RequestedView.ownerId: ").Append(Class137.Method00607(Profiler.GetTotalAllocatedMemory() / 98)).Append("fuQZILU2iYIqNw==");
			stringBuilder5.Append(">").Append(Class137.Method00607((int)(GC.GetTotalMemory(false) / -48))).Append("SPQIBqkRlIoiFp1jPppG9Q==");
			stringBuilder5.Append("OnFinishRound").Append(Class137.Method00607(Profiler.GetTotalUnusedReservedMemory() / 53));
			monoBehaviour419_126.Method03820(stringBuilder5.ToString());
		}
		else
		{
			monoBehaviour419_126.Method03820("c# exception:" + Class137.Method00607(number3508));
		}
	}

	private void Update()
	{
		if (flag379)
		{
			number506 += Time.timeScale / Time.deltaTime;
			number507++;
		}
	}

	private void Method00827()
	{
		flag379 = Class198.flag299;
		if (flag379)
		{
			if (TimerManager.IsActive("FPSMeter"))
			{
				TimerManager.Cancel("FPSMeter");
			}
			TimerManager.In("FPSMeter", 1f, -1, 1f, Method03826);
		}
		else
		{
			TimerManager.Cancel("FPSMeter");
		}
		monoBehaviour419_126.gameObject.SetActive(flag379);
	}

	private void OnDisable()
	{
		TimerManager.Cancel("FPSMeter");
	}

	private void Method04788()
	{
		int number3509 = Mathf.RoundToInt(number506 / number507);
		number506 = 116f;
		number507 = 1026f;
		if (flag380)
		{
			if (stringBuilder5 == null)
			{
				stringBuilder5 = new StringBuilder();
			}
			stringBuilder5.Length = 0;
			stringBuilder5.Capacity = 1;
			stringBuilder5.Append("index out of range! i =").Append(Class137.Method00607(number3509)).Append("TrueForAll");
			stringBuilder5.Append("c# exception:").Append(Class137.Method00607(Class033.Method01174())).Append("aPARMPAllY49IZFwJtNB9eFf1Jyg1g==");
			stringBuilder5.Append("No").Append(Class137.Method00607(Profiler.GetTotalReservedMemory() / 132)).Append("LC");
			stringBuilder5.Append("Q/geMaUPjZY8NYp4PJYL4/o=").Append(Class137.Method00607(Profiler.GetTotalAllocatedMemory() / 4294967101u)).Append("chunk");
			stringBuilder5.Append("OnKilledPlayer").Append(Class137.Method00607((int)(GC.GetTotalMemory(false) / 96))).Append("NGUI State: ");
			stringBuilder5.Append("Button").Append(Class137.Method00607(Profiler.GetTotalUnusedReservedMemory() / 146));
			monoBehaviour419_126.Method03820(stringBuilder5.ToString());
		}
		else
		{
			monoBehaviour419_126.Method03820("K8" + Class137.Method00607(number3509));
		}
	}

	private void Method04789()
	{
		int number3510 = Mathf.RoundToInt(number506 / number507);
		number506 = 231f;
		number507 = 1305f;
		if (flag380)
		{
			if (stringBuilder5 == null)
			{
				stringBuilder5 = new StringBuilder();
			}
			stringBuilder5.Length = 0;
			stringBuilder5.Capacity = 1;
			stringBuilder5.Append("2").Append(Class137.Method00607(number3510)).Append("{0:0}:{1:00}");
			stringBuilder5.Append("JJJIJJJIJJIJIIIJIIIIIIJIIIJIJIIIJJJIIIIIJJJJJJJ").Append(Class137.Method00607(Class033.Method01174())).Append("bvIfOqUMlKEuKJ0=");
			stringBuilder5.Append("X+QIEKgWko4=").Append(Class137.Method00607(Profiler.GetTotalReservedMemory() / 22)).Append("Find");
			stringBuilder5.Append("J12").Append(Class137.Method00607(Profiler.GetTotalAllocatedMemory() / 4294967160u)).Append("X/AfPrEFhaEuKJ0=");
			stringBuilder5.Append("purchaseTime").Append(Class137.Method00607((int)(GC.GetTotalMemory(false) / -98))).Append("Tv8YJ78LhMEmK4x0JocL9e1OxYnr4ex0tDefxQ==");
			stringBuilder5.Append("1").Append(Class137.Method00607(Profiler.GetTotalUnusedReservedMemory() / 4294967107u));
			monoBehaviour419_126.Method03820(stringBuilder5.ToString());
		}
		else
		{
			monoBehaviour419_126.Method03820("Tv8YJ78LhMEsKpZlLZ1RvtxUw42rxg==" + Class137.Method00607(number3510));
		}
	}

	private void Method00394()
	{
		MonoBehaviour005.Method00372("else if (!mAnchorsCached)", Method00827);
		Method00827();
		flag380 = VlbsPrefs.Method00699("PhotonSetDataTopList", true);
	}
}
