using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class Class313
{
	private string text238;

	private int number727;

	private string text239;

	private Dictionary<string, object> dictionary90;

	public string TextProp53
	{
		get
		{
			return Method00771();
		}
		private set
		{
			Method00773(value);
		}
	}

	public int NumberProp98
	{
		get
		{
			return Method05978();
		}
		private set
		{
			Method05989(value);
		}
	}

	public string TextProp54
	{
		get
		{
			return Method05985();
		}
		private set
		{
			Method05980(value);
		}
	}

	public Dictionary<string, object> DictionaryProp4
	{
		get
		{
			return Method05988();
		}
		private set
		{
			Method05987(value);
		}
	}

	public int Method05978()
	{
		return number727;
	}

	[SpecialName]
	private void Method05979(int number2635)
	{
		number727 = number2635;
	}

	private void Method00773(string text1597)
	{
		text238 = text1597;
	}

	private void Method05980(string text1598)
	{
		text239 = text1598;
	}

	[SpecialName]
	public string Method05981()
	{
		return text238;
	}

	public string Method00771()
	{
		return text238;
	}

	[SpecialName]
	public string Method01064()
	{
		return text238;
	}

	[SpecialName]
	public int Method05982()
	{
		return number727;
	}

	public string Method00612()
	{
		return string.Format("{0}={2}: {1} \"{3}\"", Method00771(), VlbsSupport.DictionaryToString(Method05988()), Method05978(), Method05985());
	}

	[SpecialName]
	public int Method05983()
	{
		return number727;
	}

	public Class313(VlbsOperationResponse operationResponse3)
	{
		object value;
		operationResponse3.Parameters.TryGetValue(209, out value);
		Method00773(value as string);
		operationResponse3.Parameters.TryGetValue(207, out value);
		Method05989((value == null) ? (-1) : ((byte)value));
		operationResponse3.Parameters.TryGetValue(208, out value);
		Method05987(value as Dictionary<string, object>);
		operationResponse3.Parameters.TryGetValue(206, out value);
		Method05980(value as string);
	}

	[SpecialName]
	private void Method05984(Dictionary<string, object> dictionary163)
	{
		dictionary90 = dictionary163;
	}

	public string Method05985()
	{
		return text239;
	}

	[SpecialName]
	public string Method05986()
	{
		return text238;
	}

	private void Method05987(Dictionary<string, object> dictionary164)
	{
		dictionary90 = dictionary164;
	}

	public Dictionary<string, object> Method05988()
	{
		return dictionary90;
	}

	private void Method05989(int number2636)
	{
		number727 = number2636;
	}
}
