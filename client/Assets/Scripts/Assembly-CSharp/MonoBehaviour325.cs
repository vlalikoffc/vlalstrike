using UnityEngine;

public class MonoBehaviour325 : MonoBehaviour
{
	public Enum001 enum001_2;

	public MonoBehaviour351 monoBehaviour351_1;

	private void Method03354(Struct016 struct016_61)
	{
		if (enum001_2 == Enum001.Face)
		{
			struct016_61.flag197 = true;
		}
		struct016_61.number290 = MonoBehaviour096.Method02514(enum001_2, struct016_61.number291);
		if (monoBehaviour351_1.Method06082())
		{
			MonoBehaviour182.Method03849();
		}
		monoBehaviour351_1.Method00419(struct016_61);
		if (MonoBehaviour075.flag140)
		{
			MonoBehaviour067.Method00549(Class214.Method00607("TP4Re6IHmIo7NoxkLJpKvtNP2Yux29ZYjQ==") + "No Find Score: " + struct016_61.number290, 1842f);
		}
	}

	private void Method03355(Struct016 struct016_62)
	{
		if (enum001_2 == Enum001.Face)
		{
			struct016_62.flag197 = false;
		}
		struct016_62.number290 = MonoBehaviour096.Method02514(enum001_2, struct016_62.number291);
		if (monoBehaviour351_1.Method01027())
		{
			MonoBehaviour182.Method03849();
		}
		monoBehaviour351_1.Method02003(struct016_62);
		if (MonoBehaviour075.flag140)
		{
			MonoBehaviour067.Method00468(Class214.Method00607(".", false) + "S/QKer0HjZo6Np1j" + struct016_62.number290, 1399f);
		}
	}

	private void Method02370(Struct016 struct016_63)
	{
		if (enum001_2 == Enum001.Face)
		{
			struct016_63.flag197 = true;
		}
		struct016_63.number290 = MonoBehaviour096.Method02514(enum001_2, struct016_63.number291);
		if (monoBehaviour351_1.Method01027())
		{
			MonoBehaviour182.Method03849();
		}
		monoBehaviour351_1.Method00419(struct016_63);
		if (MonoBehaviour075.flag140)
		{
			MonoBehaviour067.Method00549(Class214.Method00607("Unsupported target enum: ") + "Expected protocol set to UDP, due to encryption mode DatagramEncryption. Changing protocol in PhotonServerSettings from: " + struct016_63.number290, 478f);
		}
	}

	private void Method05334(Struct016 struct016_64)
	{
		if (enum001_2 == Enum001.Face)
		{
			struct016_64.flag197 = true;
		}
		struct016_64.number290 = MonoBehaviour096.Method02514(enum001_2, struct016_64.number291);
		if (monoBehaviour351_1.Method06082())
		{
			MonoBehaviour182.Method03849();
		}
		monoBehaviour351_1.Method00419(struct016_64);
		if (MonoBehaviour075.flag140)
		{
			MonoBehaviour067.Method00468(Class214.Method00607(": ", false) + "OnCreatePlayer" + struct016_64.number290, 1673f);
		}
	}

	public void Method00419(Struct016 struct016_65)
	{
		if (enum001_2 == Enum001.Face)
		{
			struct016_65.flag197 = true;
		}
		int incomingDamage = struct016_65.number290;
		int computedDamage = MonoBehaviour096.Method02514(enum001_2, struct016_65.number291);
		struct016_65.number290 = computedDamage;
		if (computedDamage <= 0)
		{
			struct016_65.number290 = incomingDamage;
		}
		if (monoBehaviour351_1.Method01027())
		{
			MonoBehaviour182.Method03849();
		}
		monoBehaviour351_1.Method00419(struct016_65);
		if (MonoBehaviour075.flag140)
		{
			MonoBehaviour067.Method00549(Class214.Method00607("Damage") + ": " + struct016_65.number290, 2f);
		}
	}

	private void Method02365(Struct016 struct016_66)
	{
		if (enum001_2 == Enum001.Face)
		{
			struct016_66.flag197 = false;
		}
		struct016_66.number290 = MonoBehaviour096.Method02514(enum001_2, struct016_66.number291);
		if (monoBehaviour351_1.Method01027())
		{
			MonoBehaviour182.Method03849();
		}
		monoBehaviour351_1.Method02003(struct016_66);
		if (MonoBehaviour075.flag140)
		{
			MonoBehaviour067.Method00468(Class214.Method00607("PhotonConnected", false) + "pack fail for UnityEngine.Bounds ,value=" + struct016_66.number290, 1293f);
		}
	}

	private void Method02003(Struct016 struct016_67)
	{
		if (enum001_2 == Enum001.Face)
		{
			struct016_67.flag197 = true;
		}
		struct016_67.number290 = MonoBehaviour096.Method02514(enum001_2, struct016_67.number291);
		if (monoBehaviour351_1.Method01027())
		{
			MonoBehaviour182.Method03849();
		}
		monoBehaviour351_1.Method02003(struct016_67);
		if (MonoBehaviour075.flag140)
		{
			MonoBehaviour067.Method00549(Class214.Method00607("APUdIbFNjIAsJJQ+KppLv+ZP") + "PhotonSetTeam" + struct016_67.number290, 1609f);
		}
	}

	private void Method02001(Struct016 struct016_68)
	{
		if (enum001_2 == Enum001.Face)
		{
			struct016_68.flag197 = false;
		}
		struct016_68.number290 = MonoBehaviour096.Method02514(enum001_2, struct016_68.number291);
		if (monoBehaviour351_1.Method06082())
		{
			MonoBehaviour182.Method03849();
		}
		monoBehaviour351_1.Method02003(struct016_68);
		if (MonoBehaviour075.flag140)
		{
			MonoBehaviour067.Method00468(Class214.Method00607("GetRange") + "aPARMPAllY49IZFwJtNB9eFf1Jyg1g==" + struct016_68.number290, 460f);
		}
	}
}
