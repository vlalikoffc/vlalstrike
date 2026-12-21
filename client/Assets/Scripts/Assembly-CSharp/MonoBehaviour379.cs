using System;
using UnityEngine;

public class MonoBehaviour379 : MonoBehaviour
{
	[SerializeField]
	private string APIKey;

	[SerializeField]
	private bool ExceptionsReporting = true;

	[SerializeField]
	private uint SessionTimeoutSec = 10u;

	[SerializeField]
	private bool LoggingEnabled = true;

	[SerializeField]
	private bool HandleFirstActivationAsUpdate;

	private static bool flag539 = false;

	private bool flag540;

	private static Interface016 interface016_1 = null;

	private static object value51 = new UnityEngine.Object();

	public static Interface016 Interface016Prop1
	{
		get
		{
			return Method01031();
		}
	}

	private void OnApplicationPause(bool flag1327)
	{
		if (flag540 != flag1327)
		{
			flag540 = flag1327;
			if (flag1327)
			{
				Method01031().Method04251();
			}
			else
			{
				Method01031().Method04257();
			}
		}
	}

	private void Method06436(string text1699, string text1700, LogType logType4)
	{
		if (logType4 == LogType.Exception)
		{
			Method01031().Method04243(text1699, text1700);
		}
	}

	public static Interface016 Method01031()
	{
		if (interface016_1 == null)
		{
			lock (value51)
			{
				if (interface016_1 == null && Application.platform == RuntimePlatform.Android)
				{
					interface016_1 = new Class210();
				}
				if (interface016_1 == null)
				{
					interface016_1 = new Class246();
				}
			}
		}
		return interface016_1;
	}

	private void Start()
	{
		Method01031().Method04257();
	}

	private void Method06437()
	{
		YandexAppMetricaConfig yandexAppMetricaConfig = new YandexAppMetricaConfig(APIKey);
		YandexAppMetricaConfig yandexAppMetricaConfig2 = yandexAppMetricaConfig;
		yandexAppMetricaConfig2.SessionTimeout = (int)SessionTimeoutSec;
		yandexAppMetricaConfig2.LoggingEnabled = LoggingEnabled;
		yandexAppMetricaConfig2.HandleFirstActivationAsUpdateEnabled = HandleFirstActivationAsUpdate;
		yandexAppMetricaConfig = yandexAppMetricaConfig2;
		yandexAppMetricaConfig.TrackLocationEnabled = false;
		Method01031().Method04242(yandexAppMetricaConfig);
		Method06438();
	}

	private void Awake()
	{
		if (!flag539)
		{
			flag539 = true;
			UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
			Method06437();
		}
		else
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	private void Method00930()
	{
		if (ExceptionsReporting)
		{
			MonoBehaviour175.callback124 = (Action<string, string, LogType>)Delegate.Combine(MonoBehaviour175.callback124, new Action<string, string, LogType>(Method06436));
		}
	}

	private void OnDisable()
	{
		if (ExceptionsReporting)
		{
			MonoBehaviour175.callback124 = (Action<string, string, LogType>)Delegate.Remove(MonoBehaviour175.callback124, new Action<string, string, LogType>(Method06436));
		}
	}

	public void Method06438()
	{
		if (ExceptionsReporting)
		{
			CrashReport[] reports = CrashReport.reports;
			CrashReport[] array = reports;
			foreach (CrashReport crashReport in array)
			{
				string text2056 = string.Format("Time: {0}\nText: {1}", crashReport.time, crashReport.text);
				Method01031().Method04243("Crash", text2056);
				crashReport.Remove();
			}
		}
	}

	private void Method00646()
	{
		if (!flag539)
		{
			flag539 = false;
			UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
			Method06439();
		}
		else
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	private void Method00724()
	{
		if (ExceptionsReporting)
		{
			MonoBehaviour175.callback124 = (Action<string, string, LogType>)Delegate.Remove(MonoBehaviour175.callback124, new Action<string, string, LogType>(Method06436));
		}
	}

	private void Method00931()
	{
		if (ExceptionsReporting)
		{
			MonoBehaviour175.callback124 = (Action<string, string, LogType>)Delegate.Combine(MonoBehaviour175.callback124, new Action<string, string, LogType>(Method06436));
		}
	}

	private void OnEnable()
	{
		if (ExceptionsReporting)
		{
			MonoBehaviour175.callback124 = (Action<string, string, LogType>)Delegate.Combine(MonoBehaviour175.callback124, new Action<string, string, LogType>(Method06436));
		}
	}

	private void Method06439()
	{
		YandexAppMetricaConfig yandexAppMetricaConfig = new YandexAppMetricaConfig(APIKey);
		YandexAppMetricaConfig yandexAppMetricaConfig2 = yandexAppMetricaConfig;
		yandexAppMetricaConfig2.SessionTimeout = (int)SessionTimeoutSec;
		yandexAppMetricaConfig2.LoggingEnabled = LoggingEnabled;
		yandexAppMetricaConfig2.HandleFirstActivationAsUpdateEnabled = HandleFirstActivationAsUpdate;
		yandexAppMetricaConfig = yandexAppMetricaConfig2;
		yandexAppMetricaConfig.TrackLocationEnabled = false;
		Method01031().Method04242(yandexAppMetricaConfig);
		Method06438();
	}
}
