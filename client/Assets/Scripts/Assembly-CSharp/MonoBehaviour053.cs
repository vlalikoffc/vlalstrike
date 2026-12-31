using System.Collections;
using UnityEngine;

public class MonoBehaviour053 : MonoBehaviour
{
	public MonoBehaviour419[] arrayOfMonoBehaviour419_1;

	public bool flag123;

	public void Method01666()
	{
		RefreshRegions();
	}

	public void Method01577()
	{
		RefreshRegions();
	}

	public void Method01670()
	{
		RefreshRegions();
	}

	private void RefreshRegions()
	{
		if (flag123)
		{
			return;
		}
		flag123 = true;
		StartCoroutine(RefreshRoutine());
	}

	private IEnumerator RefreshRoutine()
	{
		yield return null;
		flag123 = false;
	}
}
