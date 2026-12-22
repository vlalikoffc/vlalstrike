using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;

public class MonoBehaviour150 : MonoBehaviour
{
	public Vector3 vector3_63;

	public Vector3 vector3_64;

	public float number332 = 1f;

	public UnityEvent value28;

	private bool flag222;

	private void Method02001(Struct016 struct016_31)
	{
		if (flag222)
		{
			value28.Invoke();
		}
	}

	public bool Method01027()
	{
		return flag222;
	}

	public bool Method03352()
	{
		return flag222;
	}

	public bool Method03353()
	{
		return flag222;
	}

	public void Method01023(bool flag924)
	{
		flag222 = flag924;
		Vector3 endValue = ((!flag222) ? vector3_63 : vector3_64);
		base.transform.DOLocalRotate(endValue, number332);
	}

	public void Method00419(Struct016 struct016_32)
	{
		if (!flag222)
		{
			return;
		}
		value28.Invoke();
		if (!flag222)
		{
			return;
		}
		MonoBehaviour123 tutorial = UnityEngine.Object.FindObjectOfType<MonoBehaviour123>();
		if (tutorial == null)
		{
			return;
		}
		if (tutorial.monoBehaviour150_1 == this)
		{
			tutorial.DeactivedTarget(1);
		}
		else if (tutorial.monoBehaviour150_2 == this)
		{
			tutorial.DeactivedTarget(2);
		}
		else if (tutorial.monoBehaviour150_3 == this)
		{
			tutorial.DeactivedTarget(3);
		}
	}

	private void Method03354(Struct016 struct016_33)
	{
		if (flag222)
		{
			value28.Invoke();
		}
	}

	private void Method03355(Struct016 struct016_34)
	{
		if (flag222)
		{
			value28.Invoke();
		}
	}

	public void Method03356(bool flag925)
	{
		flag222 = flag925;
		Vector3 endValue = ((!flag222) ? vector3_63 : vector3_64);
		base.transform.DOLocalRotate(endValue, number332);
	}
}
