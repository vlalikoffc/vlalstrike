using UnityEngine;
using Vlbs.Protocol;

public class MonoBehaviour311 : MonoBehaviour
{
	private static readonly Color OnlineColor = new Color32(79, 181, 82, 255);
	private static readonly Color OfflineColor = new Color32(122, 122, 122, 255);

	public MonoBehaviour197 monoBehaviour197_2;

	public MonoBehaviour301 monoBehaviour301_15;

	public MonoBehaviour419 monoBehaviour419_142;

	public MonoBehaviour183 monoBehaviour183_62;

	public MonoBehaviour419 monoBehaviour419_143;

	private int number665;

	public int NumberProp87
	{
		get
		{
			return Method00620();
		}
	}

	private void OnEnable()
	{
		MonoBehaviour319.delegate071_1 -= Method00728;
		MonoBehaviour319.delegate071_1 += Method00728;
	}

	private void OnDisable()
	{
		MonoBehaviour319.delegate071_1 -= Method00728;
	}

	private void Method00728(GameObject gameObject332)
	{
		if (monoBehaviour197_2 == null || monoBehaviour301_15 == null)
		{
			return;
		}
		if (gameObject332 == monoBehaviour301_15.Method00901())
		{
			monoBehaviour197_2.Method04050(this);
		}
	}

	public int Method00620()
	{
		return number665;
	}

	public void Bind(VlbsFriendEntry friend)
	{
		if (friend == null)
		{
			return;
		}
		number665 = friend.AccountId;
		if (monoBehaviour419_142 != null)
		{
			monoBehaviour419_142.Method03820(VlbsSocialStore.NameOf(friend.AccountId, friend.Name ?? string.Empty));
		}
		if (monoBehaviour419_143 != null)
		{
			monoBehaviour419_143.Method03820(DescribePresence(friend));
		}
		if (monoBehaviour183_62 != null)
		{
			monoBehaviour183_62.Method00901().SetActive(true);
			monoBehaviour183_62.Method02946(friend.Online ? OnlineColor : OfflineColor);
		}
	}

	private static string DescribePresence(VlbsFriendEntry friend)
	{
		if (!friend.Online)
		{
			return VlbsLocalization.Get("Offline");
		}
		if (friend.Playing)
		{
			return VlbsLocalization.Get("Online") + " - " + VlbsLocalization.Get("Play in server");
		}
		return VlbsLocalization.Get("Online");
	}
}
