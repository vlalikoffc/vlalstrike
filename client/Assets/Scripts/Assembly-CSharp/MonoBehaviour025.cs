using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DG.Tweening;
using UnityEngine;

public class MonoBehaviour025 : MonoBehaviour
{
	private sealed class Class026
	{
		internal bool flag52;

		internal MonoBehaviour025 monoBehaviour025_1;

		internal void Method00809()
		{
			monoBehaviour025_1.flag56 = !flag52;
		}

		internal void Method00810()
		{
			monoBehaviour025_1.flag56 = !flag52;
		}

		internal void Method00811()
		{
			monoBehaviour025_1.flag56 = flag52;
		}

		internal void Method00812()
		{
			monoBehaviour025_1.flag56 = !flag52;
		}

		internal void Method00813()
		{
			monoBehaviour025_1.flag56 = !flag52;
		}

		internal void Method00814()
		{
			monoBehaviour025_1.flag56 = !flag52;
		}

		internal void Method00815()
		{
			monoBehaviour025_1.flag56 = flag52;
		}
	}

	private sealed class Class027
	{
		internal bool flag53;

		internal MonoBehaviour025 monoBehaviour025_2;

		internal void Method00816()
		{
			monoBehaviour025_2.flag57 = !flag53;
		}

		internal void Method00817()
		{
			monoBehaviour025_2.flag57 = !flag53;
		}

		internal void Method00818()
		{
			monoBehaviour025_2.flag57 = !flag53;
		}

		internal void Method00819()
		{
			monoBehaviour025_2.flag57 = !flag53;
		}

		internal void Method00820()
		{
			monoBehaviour025_2.flag57 = !flag53;
		}

		internal void Method00821()
		{
			monoBehaviour025_2.flag57 = !flag53;
		}

		internal void Method00822()
		{
			monoBehaviour025_2.flag57 = !flag53;
		}
	}

	public static int number61 = -1;

	public CryptoInt3 cryptoInt3_1 = CryptoInt3.Method00074(100);

	public Enum092 enum092_2;

	public CryptoFloat cryptoFloat1 = CryptoFloat.Method00074(0.18f);

	public bool flag54 = true;

	public bool flag55;

	public bool flag56 = true;

	public bool flag57 = true;

	public bool flag58;

	public bool flag59;

	public CryptoInt cryptoInt1 = CryptoInt.Method00074(0);

	public bool flag60;

	public CryptoInt3 cryptoInt3_2 = CryptoInt3.Method00074(100);

	public bool flag61;

	public bool flag62;

	public bool flag63;

	public bool flag64;

	[Header("UFPS")]
	public MonoBehaviour226 monoBehaviour226_1;

	public MonoBehaviour041 monoBehaviour041_1;

	[Header("Player")]
	public Transform transform11;

	public Camera camera4;

	public Camera camera5;

	public MonoBehaviour408 monoBehaviour408_1;

	public MonoBehaviour383 monoBehaviour383_2;

	public AudioClip[] arrayOfAudioClip2;

	[Class063]
	public Vector2 vector2_4;

	[Class063]
	public Vector2 vector2_5;

	[Class063]
	public float number62;

	[Header("Fall Damage")]
	public bool flag65;

	public CryptoFloat cryptoFloat2 = CryptoFloat.Method00074(10f);

	private bool flag66;

	private float number63;

	[Header("AFK")]
	public bool flag67;

	public float number64 = 40f;

	private float number65 = -1f;

	[Header("Bunny Hop")]
	public bool flag68;

	public CryptoFloat cryptoFloat3 = CryptoFloat.Method00074(0.4f);

	public CryptoFloat cryptoFloat4 = CryptoFloat.Method00074(5f);

	public CryptoFloat cryptoFloat5 = CryptoFloat.Method00074(0.5f);

	public CryptoFloat cryptoFloat6 = CryptoFloat.Method00074(0.18f);

	private bool flag69;

	private bool flag70;

	[Header("Surf")]
	public bool flag71;

	public CryptoFloat cryptoFloat7 = CryptoFloat.Method00074(2f);

	public CryptoFloat cryptoFloat8 = CryptoFloat.Method00074(120f);

	private CryptoFloat cryptoFloat9;

	private bool flag72;

	private bool flag73;

	[Header("Others")]
	public AudioSource audioSource2;

	public nTimer nTimer2;

	private bool flag74;

	private TimerData timerData1;

	private TimerData timerData2;

	public static MonoBehaviour025 monoBehaviour025_3;

	[CompilerGenerated]
	private static Dictionary<string, int> dictionary4;

	[CompilerGenerated]
	private static Dictionary<string, int> dictionary5;

	[CompilerGenerated]
	private static Dictionary<string, int> dictionary6;

	public bool FlagProp19
	{
		get
		{
			return Method00844();
		}
	}

	public CharacterController CharacterControllerProp1
	{
		get
		{
			return Method00866();
		}
	}

	public void Method00418()
	{
		if (Class198.flag306)
		{
			AudioClip clip = arrayOfAudioClip2[UnityEngine.Random.Range(MonoBehaviour403.int0, arrayOfAudioClip2.Length)];
			audioSource2.pitch = UnityEngine.Random.Range(1f, 1.5f);
			audioSource2.clip = clip;
			audioSource2.Play();
			clip = null;
		}
	}

	[CompilerGenerated]
	private float Method00823()
	{
		return CryptoFloatFast.Method00074(monoBehaviour226_1.cryptoFloatFast1);
	}

	public void Method00824(bool flag717)
	{
		Method00824(flag717, false);
	}

	private void OnDisable()
	{
		MonoBehaviour041 monoBehaviour041_3 = monoBehaviour041_1;
		monoBehaviour041_3.delegate024_1 = (MonoBehaviour041.Delegate024)Delegate.Remove(monoBehaviour041_3.delegate024_1, new MonoBehaviour041.Delegate024(Method00851));
		MonoBehaviour232.delegate047_1 = (MonoBehaviour232.Delegate047)Delegate.Remove(MonoBehaviour232.delegate047_1, new MonoBehaviour232.Delegate047(Method00462));
		MonoBehaviour232.delegate047_3 = (MonoBehaviour232.Delegate047)Delegate.Remove(MonoBehaviour232.delegate047_3, new MonoBehaviour232.Delegate047(Method00840));
		MonoBehaviour232.delegate048_1 = (MonoBehaviour232.Delegate048)Delegate.Remove(MonoBehaviour232.delegate048_1, new MonoBehaviour232.Delegate048(Method00828));
		vector2_4 = Vector2.zero;
		vector2_5 = Vector2.zero;
		flag70 = false;
		cryptoFloat9 = CryptoFloat.Method00074(MonoBehaviour403.float0);
		flag54 = true;
		flag74 = false;
	}

	public void Method00825(bool flag718, float number1164)
	{
		Class027 class027_1 = new Class027();
		class027_1.flag53 = flag718;
		class027_1.monoBehaviour025_2 = this;
		flag57 = class027_1.flag53;
		TimerManager.Cancel("LookTime");
		TimerManager.In("LookTime", number1164, class027_1.Method00819);
	}

	[CompilerGenerated]
	private float Method00826()
	{
		return CryptoFloatFast.Method00074(monoBehaviour226_1.cryptoFloatFast1);
	}

	public void Method00824(bool flag719, bool flag720)
	{
		flag63 = flag719;
		if (flag63)
		{
			if (flag720)
			{
				monoBehaviour226_1.Method01279();
			}
			monoBehaviour226_1.cryptoFloatFast10 = CryptoFloatFast.Method00074(MonoBehaviour403.float0);
			monoBehaviour226_1.cryptoBool3 = CryptoBool.Method00074(true);
		}
		else
		{
			monoBehaviour226_1.cryptoFloatFast10 = CryptoFloatFast.Method00074(MonoBehaviour403.float02);
			monoBehaviour226_1.cryptoBool3 = CryptoBool.Method00074(false);
		}
	}

	private void Method00827()
	{
		if (!nTimer2.Contains("OnSettings"))
		{
			nTimer2.Create("OnSettings", MonoBehaviour403.float01, () =>
			{
				float num = Class198.number404 * 16f;
				monoBehaviour041_1.vector2_6 = new Vector2(num, num);
				camera5.enabled = Class198.flag309;
				flag61 = Class198.flag314;
			});
		}
		nTimer2.In("OnSettings");
	}

	private void Method00420()
	{
		if (flag56)
		{
			vector2_4 = vector2_4.normalized;
			if (monoBehaviour408_1.flag575 && monoBehaviour408_1.Method06857().Scope2)
			{
				vector2_4 = vector2_4.normalized * MonoBehaviour403.float05;
			}
			else if (flag61 && MonoBehaviour239.flag354)
			{
				vector2_4 = vector2_4.normalized * MonoBehaviour403.float04;
			}
			else
			{
				vector2_4 = vector2_4.normalized;
			}
			monoBehaviour226_1.Method04429(vector2_4);
			if (flag64)
			{
				MonoBehaviour182.Method00415(vector2_4.sqrMagnitude);
			}
		}
	}

	private void Method00828(string text532, float number1165)
	{
		switch (text532)
		{
		case "Horizontal":
			vector2_4.x = number1165;
			break;
		case "Vertical":
			vector2_4.y = number1165;
			break;
		case "Mouse X":
			vector2_5.x = number1165;
			break;
		case "Mouse Y":
			vector2_5.y = number1165;
			break;
		}
	}

	public void Method00415(bool flag721)
	{
		flag56 = flag721;
		if (!flag721)
		{
			vector2_4 = Vector2.zero;
			monoBehaviour226_1.Method04429(vector2_4);
		}
	}

	private void Method00829()
	{
		if (!flag63 && !flag62 && Method00844())
		{
			Method00418();
		}
	}

	public void Method00830(bool flag722)
	{
		flag60 = flag722;
		if (flag722)
		{
			DOTween.To(() => CryptoFloatFast.Method00074(monoBehaviour226_1.cryptoFloatFast2), (float number2658) =>
			{
				monoBehaviour226_1.cryptoFloatFast2 = CryptoFloatFast.Method00074(number2658);
			}, MonoBehaviour403.float002, MonoBehaviour403.float02);
		}
		else
		{
			DOTween.To(() => CryptoFloatFast.Method00074(monoBehaviour226_1.cryptoFloatFast2), (float number2658) =>
			{
				monoBehaviour226_1.cryptoFloatFast2 = CryptoFloatFast.Method00074(number2658);
			}, MonoBehaviour403.float017, MonoBehaviour403.float02);
		}
	}

	private void Method00831(float number1166)
	{
		monoBehaviour226_1.cryptoFloatFast2 = CryptoFloatFast.Method00074(number1166);
	}

	[CompilerGenerated]
	private void Method00832(float number1167)
	{
		monoBehaviour226_1.cryptoFloatFast1 = CryptoFloatFast.Method00074(number1167);
	}

	private void Method00833(float number1168)
	{
		monoBehaviour226_1.cryptoFloatFast2 = CryptoFloatFast.Method00074(number1168);
	}

	public void Method00834(bool flag723)
	{
		flag60 = flag723;
		if (flag723)
		{
			DOTween.To(() => CryptoFloatFast.Method00074(monoBehaviour226_1.cryptoFloatFast2), (float number2658) =>
			{
				monoBehaviour226_1.cryptoFloatFast2 = CryptoFloatFast.Method00074(number2658);
			}, MonoBehaviour403.float002, MonoBehaviour403.float02);
		}
		else
		{
			DOTween.To(() => CryptoFloatFast.Method00074(monoBehaviour226_1.cryptoFloatFast2), Method00833, MonoBehaviour403.float017, MonoBehaviour403.float02);
		}
	}

	public void Method00836(bool flag724)
	{
		flag62 = flag724;
		if (flag62)
		{
			monoBehaviour226_1.Method01279();
			monoBehaviour226_1.cryptoFloatFast10 = CryptoFloatFast.Method00074(MonoBehaviour403.int0);
			monoBehaviour226_1.cryptoBool3 = CryptoBool.Method00074(true);
		}
		else
		{
			monoBehaviour226_1.cryptoFloatFast10 = CryptoFloatFast.Method00074(MonoBehaviour403.float02);
			monoBehaviour226_1.cryptoBool3 = CryptoBool.Method00074(false);
		}
	}

	public void Method00837(bool flag725)
	{
		flag70 = flag725;
	}

	public void Method00825(bool flag726)
	{
		flag57 = flag726;
	}

	[CompilerGenerated]
	private float Method00838()
	{
		return CryptoFloatFast.Method00074(monoBehaviour226_1.cryptoFloatFast2);
	}

	[CompilerGenerated]
	private float Method00839()
	{
		return CryptoFloatFast.Method00074(monoBehaviour226_1.cryptoFloatFast1);
	}

	private void Method00840(string text533)
	{
		switch (text533)
		{
		case "Jump":
			flag74 = false;
			break;
		}
	}

	[CompilerGenerated]
	private void Method00841(float number1169)
	{
		monoBehaviour226_1.cryptoFloatFast2 = CryptoFloatFast.Method00074(number1169);
	}

	private void Method00842()
	{
		if (flag57)
		{
			if (monoBehaviour408_1.flag575)
			{
				vector2_5 *= CryptoFloat.Method00074((!monoBehaviour408_1.Method06857().Scope) ? monoBehaviour408_1.Method06857().Scope2Sensitivity : monoBehaviour408_1.Method06857().ScopeSensitivity);
			}
			monoBehaviour041_1.Method00842(vector2_5);
			number62 = (0f - monoBehaviour041_1.Method01246()) / MonoBehaviour403.float60;
		}
	}

	[CompilerGenerated]
	private void Method00843(float number1170)
	{
		monoBehaviour226_1.cryptoFloatFast2 = CryptoFloatFast.Method00074(number1170);
	}

	public bool Method00844()
	{
		if (flag63 || flag72)
		{
			return false;
		}
		return Method00866().isGrounded;
	}

	public void Method00845(float number1171)
	{
		cryptoFloat1 = CryptoFloat.Method00074(number1171);
		monoBehaviour226_1.cryptoFloatFast1 = CryptoFloatFast.Method00074(CryptoFloat.Method00074(cryptoFloat1));
	}

	private void Method00846()
	{
		if (!flag65)
		{
			return;
		}
		if (Method00844())
		{
			if (flag66)
			{
				flag66 = false;
				if (transform11.position.y < number63 - CryptoFloat.Method00074(cryptoFloat2))
				{
					int number3347 = (int)(number63 - transform11.position.y);
					Struct016 struct016_88 = Struct016.Method00607(number3347, Vector3.zero, Enum092.None, MonoBehaviour403.int0, MonoBehaviour403.int0, -MonoBehaviour403.int1, false);
					Method00419(struct016_88);
				}
			}
		}
		else if (!flag66)
		{
			flag66 = true;
			number63 = transform11.position.y;
		}
	}

	public void Method00847(int number1172)
	{
		cryptoInt3_1 = CryptoInt3.Method00074(number1172);
		cryptoInt3_1 = CryptoInt3.Method00074(Mathf.Clamp(CryptoInt3.Method00074(cryptoInt3_1), MonoBehaviour403.int0, CryptoInt3.Method00074(cryptoInt3_2)));
		MonoBehaviour148.Method00847(CryptoInt3.Method00074(cryptoInt3_1));
		monoBehaviour383_2.Method00847((byte)number1172);
	}

	private void OnEnable()
	{
		number61 = -1;
		MonoBehaviour315.transform116 = camera4.transform;
		MonoBehaviour041 monoBehaviour041_4 = monoBehaviour041_1;
		monoBehaviour041_4.delegate024_1 = (MonoBehaviour041.Delegate024)Delegate.Combine(monoBehaviour041_4.delegate024_1, new MonoBehaviour041.Delegate024(Method00851));
		MonoBehaviour232.delegate047_1 = (MonoBehaviour232.Delegate047)Delegate.Combine(MonoBehaviour232.delegate047_1, new MonoBehaviour232.Delegate047(Method00462));
		MonoBehaviour232.delegate047_3 = (MonoBehaviour232.Delegate047)Delegate.Combine(MonoBehaviour232.delegate047_3, new MonoBehaviour232.Delegate047(Method00840));
		MonoBehaviour232.delegate048_1 = (MonoBehaviour232.Delegate048)Delegate.Combine(MonoBehaviour232.delegate048_1, new MonoBehaviour232.Delegate048(Method00828));
		if (CryptoBool.Method00074(MonoBehaviour309.cryptoBool11))
		{
			Method00862();
		}
		if (flag62)
		{
			Method00836(false);
		}
		if (flag63)
		{
			Method00824(false);
		}
		if (flag60)
		{
			Method00830(false);
		}
		flag54 = false;
		MonoBehaviour214.Method04289();
	}

	[CompilerGenerated]
	private void Method00849(float number1173)
	{
		monoBehaviour226_1.cryptoFloatFast1 = CryptoFloatFast.Method00074(number1173);
	}

	private void Method00850()
	{
		number61 = -1;
		MonoBehaviour315.transform116 = camera4.transform;
		MonoBehaviour041 monoBehaviour041_5 = monoBehaviour041_1;
		monoBehaviour041_5.delegate024_1 = (MonoBehaviour041.Delegate024)Delegate.Combine(monoBehaviour041_5.delegate024_1, new MonoBehaviour041.Delegate024(Method00851));
		MonoBehaviour232.delegate047_1 = (MonoBehaviour232.Delegate047)Delegate.Combine(MonoBehaviour232.delegate047_1, new MonoBehaviour232.Delegate047(Method00462));
		MonoBehaviour232.delegate047_3 = (MonoBehaviour232.Delegate047)Delegate.Combine(MonoBehaviour232.delegate047_3, new MonoBehaviour232.Delegate047(Method00840));
		MonoBehaviour232.delegate048_1 = (MonoBehaviour232.Delegate048)Delegate.Combine(MonoBehaviour232.delegate048_1, new MonoBehaviour232.Delegate048(Method00828));
		if (CryptoBool.Method00119(MonoBehaviour309.cryptoBool11))
		{
			Method00857();
		}
		if (flag62)
		{
			Method00836(true);
		}
		if (flag63)
		{
			Method00824(true);
		}
		if (flag60)
		{
			Method00834(true);
		}
		flag54 = true;
		MonoBehaviour214.Method04289();
	}

	private void Method00851()
	{
		if (!flag63 && !flag62 && Method00844())
		{
			Method00418();
		}
	}

	private void Method00462(string text534)
	{
		switch (text534)
		{
		case "Jump":
			flag74 = true;
			break;
		}
	}

	private void Method00852()
	{
		if (flag70)
		{
			if (Method00844())
			{
				if (monoBehaviour226_1.Method04430())
				{
					monoBehaviour226_1.Method04431();
				}
			}
			else
			{
				monoBehaviour226_1.Method04416();
			}
			return;
		}
		if (flag64 && !monoBehaviour226_1.Method04430())
		{
			MonoBehaviour182.Method00415(1f);
		}
		if (flag74 && !flag62 && !flag63)
		{
			if (monoBehaviour226_1.Method04430())
			{
				monoBehaviour226_1.Method04431();
				if (flag64)
				{
					MonoBehaviour182.Method00415(10f);
				}
			}
		}
		else
		{
			monoBehaviour226_1.Method04416();
		}
	}

	private void Method00853()
	{
		MonoBehaviour309.text204 = "AFK";
		Class033.Method01162();
	}

	[CompilerGenerated]
	private void Method00854()
	{
		flag55 = false;
	}

	public void Method00855(bool flag727, float number1174)
	{
		Class026 class026_1 = new Class026();
		class026_1.flag52 = flag727;
		class026_1.monoBehaviour025_1 = this;
		flag56 = class026_1.flag52;
		TimerManager.Cancel("t");
		TimerManager.In("fOgPIbUPzosjKQ==", number1174, class026_1.Method00813);
	}

	private void Method00856()
	{
		if (Method00866().velocity.y < (float)(-MonoBehaviour403.int100))
		{
			Struct016 struct016_89 = Struct016.Method00607(MonoBehaviour403.int1000, Vector3.zero, Enum092.None, MonoBehaviour403.int0, MonoBehaviour403.int0, -MonoBehaviour403.int1, false);
			Method00419(struct016_89);
		}
	}

	public void Method00857()
	{
		flag55 = true;
		try
		{
			if (!(CryptoFloat.Method00074(MonoBehaviour309.cryptoFloat32) > (float)(-MonoBehaviour403.int0)))
			{
				return;
			}
			if (!nTimer2.Contains("Fire"))
			{
				nTimer2.Create("bP4SO7UBlIYhIg==", CryptoFloat.Method00074(MonoBehaviour309.cryptoFloat32), () =>
				{
					flag55 = false;
				});
			}
			nTimer2.In("WvQKML4WhME5J5dpcMUL4vY=", CryptoFloat.Method00074(MonoBehaviour309.cryptoFloat32));
		}
		catch
		{
			flag55 = true;
		}
	}

	[CompilerGenerated]
	private float Method00858()
	{
		return CryptoFloatFast.Method00074(monoBehaviour226_1.cryptoFloatFast2);
	}

	private void Method00859()
	{
		if (!flag67)
		{
			return;
		}
		if (EditorMouseTouch.touchCount != 0)
		{
			if (EditorMouseTouch.GetTouch(0).phase == TouchPhase.Began)
			{
				Method00860();
			}
			if (EditorMouseTouch.GetTouch(0).phase == TouchPhase.Ended || EditorMouseTouch.GetTouch(0).phase == TouchPhase.Canceled)
			{
				Method00863();
			}
		}
		if (number65 != -1f && MonoBehaviour309.Method05578() == Enum017.PlayRound)
		{
			number65 -= Time.deltaTime;
			if (number65 < 0f)
			{
				Method00853();
			}
		}
	}

	public void Method00860()
	{
		number65 = -1f;
	}

	public void Method00861()
	{
		if (flag72)
		{
			flag73 = true;
		}
	}

	public void Method00419(Struct016 struct016_7)
	{
		if (flag54 || flag55)
		{
			return;
		}
		Method00847(CryptoInt3.Method00074(cryptoInt3_1) - struct016_7.number290);
		if (struct016_7.vector3_59 != Vector3.zero)
		{
			MonoBehaviour092.Method00419(struct016_7.vector3_59, monoBehaviour041_1.Method05069());
			if (CryptoInt.Method00074(cryptoInt1) > MonoBehaviour403.int0)
			{
				float num = (float)MonoBehaviour403.int1 - Vector3.Distance(transform11.position, struct016_7.vector3_59) / (float)MonoBehaviour403.int100;
				Vector3 vector3_468 = (struct016_7.vector3_59 - transform11.position).normalized * num * -CryptoInt.Method00074(cryptoInt1) / MonoBehaviour403.int100;
				vector3_468.y = MonoBehaviour403.float0;
				monoBehaviour226_1.Method01262(vector3_468);
			}
		}
		if (CryptoInt3.Method00074(cryptoInt3_1) <= MonoBehaviour403.int0)
		{
			MonoBehaviour005.Method00376("DeadPlayer", struct016_7);
			monoBehaviour408_1.Method06872();
			return;
		}
		number61 = struct016_7.number293;
		if (flag59)
		{
			monoBehaviour226_1.cryptoFloatFast1 = CryptoFloatFast.Method00074(MonoBehaviour403.float013);
			if (DOTween.IsTweening("DamageSpeed"))
			{
				DOTween.Kill("DamageSpeed");
			}
			DOTween.To(() => CryptoFloatFast.Method00074(monoBehaviour226_1.cryptoFloatFast1), (float number2658) =>
			{
				monoBehaviour226_1.cryptoFloatFast1 = CryptoFloatFast.Method00074(number2658);
			}, MonoBehaviour403.float019, MonoBehaviour403.float15).SetId("DamageSpeed");
		}
		monoBehaviour041_1.Method01247(UnityEngine.Random.Range(-MonoBehaviour403.int2, MonoBehaviour403.int2));
	}

	public void Method00862()
	{
		flag55 = true;
		try
		{
			if (!(CryptoFloat.Method00074(MonoBehaviour309.cryptoFloat32) > (float)(-MonoBehaviour403.int0)))
			{
				return;
			}
			if (!nTimer2.Contains("StartNoDamage"))
			{
				nTimer2.Create("StartNoDamage", CryptoFloat.Method00074(MonoBehaviour309.cryptoFloat32), () =>
				{
					flag55 = false;
				});
			}
			nTimer2.In("StartNoDamage", CryptoFloat.Method00074(MonoBehaviour309.cryptoFloat32));
		}
		catch
		{
			flag55 = false;
		}
	}

	public void Method00863()
	{
		if (flag67)
		{
			number65 = number64;
		}
	}

	[CompilerGenerated]
	private void Method00864(float number1175)
	{
		monoBehaviour226_1.cryptoFloatFast1 = CryptoFloatFast.Method00074(number1175);
	}

	public void Method00865(float number1176)
	{
		monoBehaviour226_1.cryptoFloatFast1 = CryptoFloatFast.Method00074(CryptoFloat.Method00074(cryptoFloat1) - number1176);
	}

	[ContextMenu("Update Value")]
	private void Method00169()
	{
		cryptoInt3_1.Method00169();
		cryptoFloat1.Method00169();
		cryptoInt1.Method00169();
		cryptoInt3_2.Method00169();
		cryptoFloat2.Method00169();
		cryptoFloat3.Method00169();
		cryptoFloat4.Method00169();
		cryptoFloat5.Method00169();
		cryptoFloat6.Method00169();
		cryptoFloat7.Method00169();
		cryptoFloat8.Method00169();
		cryptoFloat9.Method00169();
	}

	public CharacterController Method00866()
	{
		return monoBehaviour226_1.Method00866();
	}

	[CompilerGenerated]
	private void Method00867()
	{
		float num = Class198.number404 * 16f;
		monoBehaviour041_1.vector2_6 = new Vector2(num, num);
		camera5.enabled = Class198.flag309;
		flag61 = Class198.flag314;
	}

	private void Update()
	{
		Method00420();
		Method00842();
		Method00852();
		Method00868();
		Method00869();
		Method00846();
		Method00856();
		Method00859();
	}

	private void Method00868()
	{
		if (!flag68)
		{
			return;
		}
		if (!Method00844() && Method00866().velocity.sqrMagnitude > (float)MonoBehaviour403.int20)
		{
			if (!flag69)
			{
				flag69 = true;
				DOTween.Kill("BunnyHop");
				DOTween.To(() => CryptoFloatFast.Method00074(monoBehaviour226_1.cryptoFloatFast1), (float number2658) =>
				{
					monoBehaviour226_1.cryptoFloatFast1 = CryptoFloatFast.Method00074(number2658);
				}, CryptoFloat.Method00074(cryptoFloat3), CryptoFloat.Method00074(cryptoFloat4)).SetId("BunnyHop");
			}
		}
		else if (flag69)
		{
			flag69 = false;
			DOTween.Kill("BunnyHop");
			DOTween.To(() => CryptoFloatFast.Method00074(monoBehaviour226_1.cryptoFloatFast1), (float number2658) =>
			{
				monoBehaviour226_1.cryptoFloatFast1 = CryptoFloatFast.Method00074(number2658);
			}, CryptoFloat.Method00074(cryptoFloat6), CryptoFloat.Method00074(cryptoFloat5)).SetId("BunnyHop");
		}
	}

	private void Method00869()
	{
		if (!flag71)
		{
			return;
		}
		if (flag73)
		{
			flag72 = false;
			cryptoFloat9 = CryptoFloat.Method00074(MonoBehaviour403.float0);
			monoBehaviour226_1.Method01279();
			flag73 = false;
			return;
		}
		if (monoBehaviour226_1.Method04436() > (float)MonoBehaviour403.int30 && Method00866().isGrounded)
		{
			if (!flag72)
			{
				cryptoFloat9 = CryptoFloat.Method00074(CryptoFloat.Method00074(cryptoFloat9) + (CryptoFloat.Method00074(cryptoFloat7) + Method00866().velocity.magnitude * CryptoFloat.Method00074(cryptoFloat7)));
			}
			else
			{
				cryptoFloat9 = CryptoFloat.Method00074(CryptoFloat.Method00074(cryptoFloat9) + CryptoFloat.Method00074(cryptoFloat7));
			}
			flag72 = true;
		}
		else if (monoBehaviour226_1.Method04436() < (float)MonoBehaviour403.int30 && Method00866().isGrounded)
		{
			flag72 = false;
			cryptoFloat9 = CryptoFloat.Method00074(MonoBehaviour403.float0);
		}
		else if (CryptoFloat.Method00074(cryptoFloat9) > MonoBehaviour403.float0)
		{
			flag72 = false;
			cryptoFloat9 = CryptoFloat.Method00074(CryptoFloat.Method00074(cryptoFloat9) - CryptoFloat.Method00074(cryptoFloat7) / (float)MonoBehaviour403.int3);
		}
		cryptoFloat9 = CryptoFloat.Method00074(Mathf.Clamp(CryptoFloat.Method00074(cryptoFloat9), MonoBehaviour403.float0, CryptoFloat.Method00074(cryptoFloat8)));
		if (CryptoFloat.Method00074(cryptoFloat9) > MonoBehaviour403.float0)
		{
			monoBehaviour226_1.Method01262(monoBehaviour041_1.Method01276() * (CryptoFloat.Method00074(cryptoFloat9) * MonoBehaviour403.float00001 + vector2_4.y / (float)MonoBehaviour403.int100));
		}
	}

	private void Start()
	{
		monoBehaviour025_3 = this;
		monoBehaviour383_2 = base.transform.root.GetComponent<MonoBehaviour383>();
		Method00847(CryptoInt3.Method00074(cryptoInt3_1));
		MonoBehaviour005.Method00372("OnSettings", Method00827);
		Method00827();
		nTimer2.In(MonoBehaviour403.int2, true, Method00169);
	}

	public void Method00415(bool flag728, float number1177)
	{
		Class026 class026_2 = new Class026();
		class026_2.flag52 = flag728;
		class026_2.monoBehaviour025_1 = this;
		flag56 = class026_2.flag52;
		TimerManager.Cancel("MoveTime");
		TimerManager.In("MoveTime", number1177, class026_2.Method00812);
	}
}
