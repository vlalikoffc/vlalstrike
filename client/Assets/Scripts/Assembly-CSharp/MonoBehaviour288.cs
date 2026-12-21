using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonoBehaviour288 : MonoBehaviour
{
	private sealed class Class265 : IDisposable, IEnumerator, IEnumerator<object>
	{
		internal int number593;

		internal object value44;

		internal MonoBehaviour288 monoBehaviour288_1;

		object IEnumerator<object>.Current
		{
			get
			{
				return System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002Eget_Current();
			}
		}

		object IEnumerator.Current
		{
			get
			{
				return value44;
			}
		}

		public void Reset()
		{
			throw new NotSupportedException();
		}

		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002Eget_Current()
		{
			return value44;
		}

		public void Dispose()
		{
			number593 = -1;
		}

		public bool MoveNext()
		{
			uint uintValue98 = (uint)number593;
			number593 = -1;
			switch (uintValue98)
			{
			case 0u:
				Class198.Method00699();
				MonoBehaviour154.Method03424();
				Screen.sleepTimeout = -1;
				value44 = new WaitForSeconds(0.01f);
				number593 = 1;
				break;
			case 1u:
				monoBehaviour288_1.monoBehaviour419_138.Method03820("0%");
				value44 = new WaitForSeconds(0.01f);
				number593 = 2;
				break;
			case 2u:
				monoBehaviour288_1.monoBehaviour419_138.Method03820("50%");
				value44 = new WaitForSeconds(0.01f);
				number593 = 3;
				break;
			case 3u:
				monoBehaviour288_1.monoBehaviour419_138.Method03820("90%");
				value44 = new WaitForSeconds(0.01f);
				number593 = 4;
				break;
			case 4u:
				monoBehaviour288_1.monoBehaviour419_138.Method03820("100%");
				MonoBehaviour086.Method02270(Class198.flag300);
				Class280.Method05495("GDPR");
				number593 = -1;
				goto default;
			default:
				return false;
			}
			return true;
		}
	}

	public MonoBehaviour419 monoBehaviour419_138;

	private void Start()
	{
		StartCoroutine(Method01577());
	}

	private IEnumerator Method01577()
	{
		Class265 class265_1 = new Class265();
		class265_1.monoBehaviour288_1 = this;
		return class265_1;
	}
}
