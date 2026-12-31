using System.Runtime.CompilerServices;
using UnityEngine;

internal class MonoBehaviour185 : MonoBehaviour
{
	public Rect rect9 = new Rect(0f, 100f, 120f, 100f);

	public int number380 = 101;

	public bool flag276 = true;

	private Class175 photonPeer1;

	public Class175 PhotonPeerProp1
	{
		get
		{
			return Method03887();
		}
		set
		{
			Method03883(value);
		}
	}

	private void Method03881(int number1965)
	{
		GUILayout.Label(string.Format("Rtt:{0,4} +/-{1,3}", Method03887().RoundTripTime, Method03887().RoundTripTimeVariance));
		GUI.DragWindow();
	}

	[SpecialName]
	public void Method03882(Class175 photonPeer2)
	{
		photonPeer1 = photonPeer2;
	}

	public void Method03883(Class175 photonPeer3)
	{
		photonPeer1 = photonPeer3;
	}

	[SpecialName]
	public void Method03884(Class175 photonPeer4)
	{
		photonPeer1 = photonPeer4;
	}

	public void Method00394()
	{
		Method03884(Class033.class378_1);
	}

	[SpecialName]
	public Class175 Method03885()
	{
		return photonPeer1;
	}

	[SpecialName]
	public Class175 Method03886()
	{
		return photonPeer1;
	}

	public Class175 Method03887()
	{
		return photonPeer1;
	}

	private void Method03888(int number1966)
	{
		GUILayout.Label("No peer to communicate with. ");
	}

	[SpecialName]
	public void Method03889(Class175 photonPeer5)
	{
		photonPeer1 = photonPeer5;
	}

	public void Start()
	{
		Method03883(Class033.class378_1);
	}

	public void OnGUI()
	{
		if (flag276)
		{
			if (Method03887() == null)
			{
				rect9 = GUILayout.Window(number380, rect9, Method03888, "Netw. Sim.");
			}
			else
			{
				rect9 = GUILayout.Window(number380, rect9, Method03881, "Netw. Sim.");
			}
		}
	}
}
