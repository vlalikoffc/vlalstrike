using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour371 : MonoBehaviour270
{
	private static bool flag529 = false;

	public static float number788 = 0f;

	public static bool flag530 = true;

	public static Vector3 vector3_146 = Vector3.zero;

	public bool flag531;

	public float number789;

	public GameObject gameObject145;

	protected GameObject gameObject146;

	public CharacterController characterController2;

	public CryptoFloat cryptoFloat33 = CryptoFloat.Method00074(0.5f);

	protected float number790 = MonoBehaviour403.float0;

	public CryptoFloat cryptoFloat34 = CryptoFloat.Method00074(35f);

	public CryptoVector2 cryptoVector2_1 = CryptoVector2.Method00074(new Vector2(0.01f, 10f));

	public CryptoFloat cryptoFloat35 = CryptoFloat.Method00074(1f);

	public CryptoVector3 PositionOffset = CryptoVector3.Method00074(new Vector3(0.15f, -0.15f, -0.15f));

	public CryptoFloat cryptoFloat36 = CryptoFloat.Method00074(0.01f);

	public CryptoFloat cryptoFloat37 = CryptoFloat.Method00074(0.25f);

	public CryptoFloat cryptoFloat38 = CryptoFloat.Method00074(1f);

	public CryptoFloat cryptoFloat39 = CryptoFloat.Method00074(0.01f);

	public CryptoFloat cryptoFloat40 = CryptoFloat.Method00074(0.25f);

	public CryptoFloat cryptoFloat41 = CryptoFloat.Method00074(0.95f);

	public CryptoFloat cryptoFloat42 = CryptoFloat.Method00074(0.25f);

	public CryptoFloat cryptoFloat43 = CryptoFloat.Method00074(0.06f);

	public CryptoInt cryptoInt27 = CryptoInt.Method00074(1);

	public CryptoVector3 cryptoVector3_11 = CryptoVector3.Method00074(new Vector3(0.5f, 0.75f, 0.5f));

	public CryptoVector3 cryptoVector3_12 = CryptoVector3.Method00074(Vector3.zero);

	public CryptoVector3 cryptoVector3_13 = CryptoVector3.Method00074(Vector3.zero);

	public CryptoFloat cryptoFloat44 = CryptoFloat.Method00074(1f);

	public CryptoFloat cryptoFloat45 = CryptoFloat.Method00074(25f);

	protected Class344 class344_4;

	protected Class344 class344_5;

	protected Class344 class344_6;

	protected Class344 class344_7;

	protected GameObject gameObject147;

	protected GameObject gameObject148;

	protected GameObject gameObject149;

	protected GameObject gameObject150;

	protected Transform transform126;

	public CryptoVector3 RotationOffset = CryptoVector3.Method00074(Vector3.zero);

	public CryptoFloat cryptoFloat46 = CryptoFloat.Method00074(0.01f);

	public CryptoFloat cryptoFloat47 = CryptoFloat.Method00074(0.25f);

	public CryptoFloat cryptoFloat48 = CryptoFloat.Method00074(0.01f);

	public CryptoFloat cryptoFloat49 = CryptoFloat.Method00074(0.25f);

	public CryptoFloat cryptoFloat50 = CryptoFloat.Method00074(0.95f);

	public CryptoFloat cryptoFloat51 = CryptoFloat.Method00074(0.25f);

	public CryptoFloat cryptoFloat52 = CryptoFloat.Method00074(0f);

	public CryptoInt cryptoInt28 = CryptoInt.Method00074(1);

	public CryptoVector3 cryptoVector3_14 = CryptoVector3.Method00074(new Vector3(1f, 0.7f, 0f));

	public CryptoVector3 cryptoVector3_15 = CryptoVector3.Method00074(new Vector3(0.3f, 1f, 1.5f));

	public CryptoVector3 cryptoVector3_16 = CryptoVector3.Method00074(new Vector3(1f, -0.5f, -3f));

	public CryptoFloat cryptoFloat53 = CryptoFloat.Method00074(0.5f);

	public CryptoFloat cryptoFloat54 = CryptoFloat.Method00074(1f);

	public CryptoFloat cryptoFloat55 = CryptoFloat.Method00074(15f);

	protected Class344 class344_8;

	protected Class344 class344_9;

	protected Vector3 vector3_147 = Vector3.zero;

	protected Vector3 vector3_148 = Vector3.zero;

	public CryptoFloat cryptoFloat56 = CryptoFloat.Method00074(0f);

	public CryptoVector2 cryptoVector2_2 = CryptoVector2.Method00074(new Vector2(0f, 0f));

	public CryptoFloat cryptoFloat57 = CryptoFloat.Method00074(0.25f);

	public CryptoFloat cryptoFloat58 = CryptoFloat.Method00074(0.05f);

	public CryptoVector3 cryptoVector3_17 = CryptoVector3.Method00074(new Vector3(0.25f, 0f, 2f));

	protected Vector3 vector3_149 = Vector3.zero;

	public CryptoVector4 cryptoVector4_1 = CryptoVector4.Method00074(new Vector4(0.9f, 0.45f, 0f, 0f));

	public CryptoVector4 cryptoVector4_2 = CryptoVector4.Method00074(new Vector4(0.35f, 0.5f, 0f, 0f));

	protected float number791;

	protected Vector4 vector4_7 = Vector4.zero;

	protected Vector4 vector4_8 = Vector4.zero;

	protected float number792;

	public CryptoVector3 cryptoVector3_18 = CryptoVector3.Method00074(new Vector3(0f, -0.0012f, -0.0012f));

	public CryptoVector3 cryptoVector3_19 = CryptoVector3.Method00074(new Vector3(0f, 0f, 0f));

	public CryptoInt cryptoInt29 = CryptoInt.Method00074(4);

	public CryptoFloat cryptoFloat59 = CryptoFloat.Method00074(0f);

	public CryptoFloat cryptoFloat60 = CryptoFloat.Method00074(0f);

	public CryptoFloat cryptoFloat61 = CryptoFloat.Method00074(0f);

	public CryptoFloat cryptoFloat62 = CryptoFloat.Method00074(1f);

	protected float number793;

	protected bool flag532;

	protected Vector3 vector3_150 = Vector3.zero;

	protected Vector3 vector3_151 = Vector3.zero;

	public List<UnityEngine.Object> listOfObject2 = new List<UnityEngine.Object>();

	protected List<bool> listOfFlag1 = new List<bool>();

	public Vector2 vector2_54 = new Vector2(2.5f, 7.5f);

	protected int number794;

	protected int number795;

	public CryptoVector3 cryptoVector3_20 = CryptoVector3.Method00074(new Vector3(0f, -1f, 0f));

	public CryptoVector3 cryptoVector3_21 = CryptoVector3.Method00074(new Vector3(40f, 0f, 0f));

	protected bool flag533 = true;

	public CryptoVector3 cryptoVector3_22;

	public CryptoVector3 cryptoVector3_23;

	protected Vector2 vector2_55 = Vector2.zero;

	private Vector3 vector3_152;

	private bool flag534;

	private Vector3 vector3_153;

	private float number796;

	private Vector2 vector2_56;

	[CompilerGenerated]
	private static Dictionary<string, int> dictionary95;

	public bool FlagProp163
	{
		get
		{
			return Method06400();
		}
	}

	public GameObject GameObjectProp19
	{
		get
		{
			return Method06391();
		}
	}

	public GameObject GameObjectProp20
	{
		get
		{
			return Method06405();
		}
	}

	public GameObject Method06391()
	{
		return gameObject147;
	}

	public virtual void Method06392()
	{
		if (class344_4 != null)
		{
			class344_4.Method01279(true);
		}
		if (class344_6 != null)
		{
			class344_6.Method01279(true);
		}
		if (class344_5 != null)
		{
			class344_5.Method01279();
		}
		if (class344_8 != null)
		{
			class344_8.Method01279(true);
		}
		if (class344_7 != null)
		{
			class344_7.Method01279();
		}
		if (class344_9 != null)
		{
			class344_9.Method01279();
		}
	}

	public virtual void Method06393()
	{
		if (class344_4 != null)
		{
			class344_4.vector3_159 = CryptoVector3.Method00074(CryptoVector3.Method00163(CryptoVector3.Method00165(PositionOffset, vector3_146), cryptoVector3_12));
			class344_4.vector3_157 = CryptoVector3.Method00074(CryptoVector3.Method00163(CryptoVector3.Method00165(PositionOffset, vector3_146), cryptoVector3_12));
		}
		if (gameObject149 != null)
		{
			transform126.localPosition = CryptoVector3.Method00074(CryptoVector3.Method00163(CryptoVector3.Method00165(PositionOffset, vector3_146), cryptoVector3_12));
		}
		if (class344_6 != null)
		{
			class344_6.vector3_159 = CryptoVector3.Method00074(cryptoVector3_12);
			class344_6.vector3_157 = CryptoVector3.Method00074(cryptoVector3_12);
		}
		if (class344_7 != null)
		{
			class344_7.vector3_159 = CryptoVector3.Method00074(cryptoVector3_13);
			class344_7.vector3_157 = CryptoVector3.Method00074(cryptoVector3_13);
		}
		Method05069().localPosition = CryptoVector3.Method00074(cryptoVector3_12);
		Method05069().localEulerAngles = CryptoVector3.Method00074(cryptoVector3_13);
	}

	protected virtual void Method01273()
	{
		if (CryptoFloat.Method00074(cryptoFloat58) != 0f)
		{
			vector3_149 = Vector3.Scale(Class212.Method04274(CryptoFloat.Method00074(cryptoFloat58)), CryptoVector3.Method00074(cryptoVector3_17));
			class344_8.Method01262(vector3_149);
		}
	}

	protected override void FixedUpdate()
	{
		base.FixedUpdate();
		vector3_152 = characterController2.velocity;
		flag534 = characterController2.isGrounded;
		vector3_153 = Method05069().InverseTransformDirection(vector3_147 / 60f);
		Method01257();
	}

	protected virtual void Method01254()
	{
		if (flag530 && !CryptoVector4.Method00141(cryptoVector4_2, Vector4.zero) && !CryptoVector4.Method00141(cryptoVector4_1, Vector4.zero))
		{
			if (flag531)
			{
				number792 = number789;
			}
			else
			{
				number792 = (flag534 ? vector3_152.sqrMagnitude : 0f);
			}
			if (number792 > 100f)
			{
				number792 = 100f;
			}
			number792 = Mathf.Round(number792 * 1000f) / 1000f;
			if (number792 == 0f)
			{
				number792 = number791 * 0.93f;
			}
			number796 += 0.02f;
			vector4_7.x = number792 * (cryptoVector4_2.x * -0.0001f);
			vector4_8.x = Mathf.Cos(number796 * (cryptoVector4_1.x * 10f)) * vector4_7.x;
			vector4_7.y = number792 * (cryptoVector4_2.y * 0.0001f);
			vector4_8.y = Mathf.Cos(number796 * (cryptoVector4_1.y * 10f)) * vector4_7.y;
			class344_4.Method01262(vector4_8);
			number791 = number792;
		}
	}

	private void Method00828(string text1687, float number2717)
	{
		if (!flag531)
		{
			switch (text1687)
			{
			case "Mouse X":
				vector2_56.x = number2717;
				break;
			case "Mouse Y":
				vector2_56.y = number2717;
				break;
			}
		}
	}

	protected virtual void Method01245()
	{
		vector2_55.x = vector2_56.x / (Time.deltaTime * 60f);
		vector2_55.y = vector2_56.y / (Time.deltaTime * 60f);
		vector2_55 *= CryptoFloat.Method00074(cryptoFloat54);
		vector2_55 = Vector3.Min(vector2_55, Vector3.one * CryptoFloat.Method00074(cryptoFloat55));
		vector2_55 = Vector3.Max(vector2_55, Vector3.one * (0f - CryptoFloat.Method00074(cryptoFloat55)));
	}

	public virtual void Method06394()
	{
		if (Method06391() != null && Class221.Method03089(Method06391()))
		{
			Method06391().GetComponent<Camera>().fieldOfView = CryptoFloat.Method00074(cryptoFloat34) + number788;
		}
	}

	public virtual void Method06395(float number2719, float number2720, float number2718)
	{
		Method01262(new Vector3(number2719, number2720, number2718));
	}

	protected virtual void Method01261()
	{
		class344_4.Method01727();
		class344_6.Method01727();
		class344_7.Method01727();
		class344_5.Method01727();
		class344_8.Method01727();
		class344_9.Method01727();
	}

	public virtual void Method01262(Vector3 vector3_400)
	{
		class344_4.Method01262(vector3_400);
	}

	public virtual void Method06396()
	{
		if (gameObject145 != null)
		{
			if (gameObject146 != null && gameObject146 != base.gameObject)
			{
				UnityEngine.Object.Destroy(gameObject146);
			}
			gameObject146 = (GameObject)UnityEngine.Object.Instantiate(gameObject145);
			gameObject146.transform.parent = base.transform;
			gameObject146.transform.localPosition = Vector3.zero;
			gameObject146.transform.localScale = new Vector3(1f, 1f, CryptoFloat.Method00074(cryptoFloat35));
			gameObject146.transform.localEulerAngles = Vector3.zero;
			if (Method06391() != null && Class221.Method03089(Method06391()))
			{
				Class268.Method00210(gameObject146, 31, true);
			}
		}
		else
		{
			gameObject146 = base.gameObject;
		}
		Method05084();
	}

	protected virtual void Method06397()
	{
		if (CryptoFloat.Method00074(cryptoFloat59) <= 0f || !characterController2.isGrounded || characterController2.velocity.sqrMagnitude < CryptoFloat.Method00074(cryptoFloat59))
		{
			return;
		}
		bool flag = ((number793 < vector4_8.x) ? true : false);
		number793 = vector4_8.x;
		if (flag && !flag532)
		{
			if (Mathf.Cos(Time.time * (cryptoVector4_1.x * 5f)) > 0f)
			{
				vector3_150 = CryptoVector3.Method00074(CryptoVector3.Method00163(cryptoVector3_18, CryptoVector3.Method00159(cryptoVector3_18, CryptoFloat.Method00074(cryptoFloat60))));
				vector3_151 = CryptoVector3.Method00074(CryptoVector3.Method00163(cryptoVector3_19, CryptoVector3.Method00159(cryptoVector3_18, CryptoFloat.Method00074(cryptoFloat61))));
			}
			else
			{
				vector3_150 = CryptoVector3.Method00074(CryptoVector3.Method00165(cryptoVector3_18, CryptoVector3.Method00159(cryptoVector3_18, CryptoFloat.Method00074(cryptoFloat60))));
				vector3_151 = Vector3.Scale(CryptoVector3.Method00074(CryptoVector3.Method00163(cryptoVector3_19, CryptoVector3.Method00159(cryptoVector3_18, CryptoFloat.Method00074(cryptoFloat61)))), -Vector3.one + Vector3.right * 2f);
			}
			Method01728(vector3_150 * CryptoFloat.Method00074(cryptoFloat62), vector3_151 * CryptoFloat.Method00074(cryptoFloat62), CryptoInt.Method00074(cryptoInt29));
		}
		flag532 = flag;
	}

	public virtual void Method01728(Vector3 vector3_401, int number2721)
	{
		class344_4.Method01728(vector3_401, number2721);
	}

	protected virtual void Method06398(bool flag1324 = true)
	{
		if (CryptoFloat.Method00074(cryptoFloat56) != 0f)
		{
			Vector3 vector = Method06405().transform.TransformPoint(new Vector3(cryptoVector2_2.x, cryptoVector2_2.y, 0f));
			Vector3 end = vector + Method06405().transform.forward * CryptoFloat.Method00074(cryptoFloat56);
			RaycastHit hitInfo;
			if (Physics.Linecast(vector, end, out hitInfo, -1749041173) && !hitInfo.collider.isTrigger)
			{
				Method06405().transform.position = hitInfo.point - (hitInfo.point - vector).normalized * (CryptoFloat.Method00074(cryptoFloat56) * 0.99f);
				Method06405().transform.localPosition = Vector3.forward * Mathf.Min(Method06405().transform.localPosition.z, 0f);
			}
			else if (flag1324 && Method06405().transform.localPosition != Vector3.zero && Method06405() != base.gameObject)
			{
				Method06405().transform.localPosition = Vector3.forward * Mathf.SmoothStep(Method06405().transform.localPosition.z, 0f, CryptoFloat.Method00074(cryptoFloat57));
				Method06398(false);
			}
		}
	}

	public virtual void Method06399(bool flag1325)
	{
		if (!(gameObject150 == null))
		{
			Class221.Method03085(gameObject150.gameObject, flag1325);
		}
	}

	protected override void Method00385()
	{
		base.Method00385();
		Method06402();
	}

	public bool Method06400()
	{
		return flag533 && Method05086();
	}

	public virtual void Method05194(bool flag1326 = true)
	{
		if (flag1326)
		{
			Method06406();
		}
		if (flag1326)
		{
			PositionOffset = cryptoVector3_22;
			RotationOffset = cryptoVector3_23;
		}
		else
		{
			PositionOffset = cryptoVector3_20;
			RotationOffset = cryptoVector3_21;
		}
		flag533 = flag1326;
		Method01258();
		Method05090().Method01867();
	}

	protected virtual void Method01256()
	{
		if (!(number790 <= Time.time) && flag533)
		{
			cryptoFloat33 = CryptoFloat.Method00074(Mathf.Max(CryptoFloat.Method00074(cryptoFloat33), MonoBehaviour403.float001));
			float t = MonoBehaviour403.float1 - (number790 - Time.time) / CryptoFloat.Method00074(cryptoFloat33);
			if (Method06391() != null && Class221.Method03089(Method06391()))
			{
				Method06391().GetComponent<Camera>().fieldOfView = Mathf.SmoothStep(Method06391().GetComponent<Camera>().fieldOfView, CryptoFloat.Method00074(cryptoFloat34) + number788, t);
			}
		}
	}

	public override void Method01258()
	{
		if (!Application.isPlaying)
		{
			return;
		}
		if (class344_4 != null)
		{
			class344_4.vector3_160 = new Vector3(CryptoFloat.Method00074(cryptoFloat36), CryptoFloat.Method00074(cryptoFloat36), CryptoFloat.Method00074(cryptoFloat36));
			class344_4.vector3_161 = Vector3.one - new Vector3(CryptoFloat.Method00074(cryptoFloat37), CryptoFloat.Method00074(cryptoFloat37), CryptoFloat.Method00074(cryptoFloat37));
			class344_4.vector3_159 = CryptoVector3.Method00074(CryptoVector3.Method00163(CryptoVector3.Method00165(PositionOffset, vector3_146), cryptoVector3_12));
		}
		if (class344_6 != null)
		{
			class344_6.vector3_160 = new Vector3(CryptoFloat.Method00074(cryptoFloat39), CryptoFloat.Method00074(cryptoFloat39), CryptoFloat.Method00074(cryptoFloat39));
			class344_6.vector3_161 = Vector3.one - new Vector3(CryptoFloat.Method00074(cryptoFloat40), CryptoFloat.Method00074(cryptoFloat40), CryptoFloat.Method00074(cryptoFloat40));
			class344_6.vector3_159 = CryptoVector3.Method00074(cryptoVector3_12);
		}
		if (class344_7 != null)
		{
			class344_7.vector3_160 = new Vector3(CryptoFloat.Method00074(cryptoFloat48), CryptoFloat.Method00074(cryptoFloat48), CryptoFloat.Method00074(cryptoFloat48));
			class344_7.vector3_161 = Vector3.one - new Vector3(CryptoFloat.Method00074(cryptoFloat49), CryptoFloat.Method00074(cryptoFloat49), CryptoFloat.Method00074(cryptoFloat49));
			class344_7.vector3_159 = CryptoVector3.Method00074(cryptoVector3_13);
		}
		if (class344_5 != null)
		{
			class344_5.vector3_160 = new Vector3(CryptoFloat.Method00074(cryptoFloat41), CryptoFloat.Method00074(cryptoFloat41), CryptoFloat.Method00074(cryptoFloat41));
			class344_5.vector3_161 = Vector3.one - new Vector3(CryptoFloat.Method00074(cryptoFloat42), CryptoFloat.Method00074(cryptoFloat42), CryptoFloat.Method00074(cryptoFloat42));
			class344_5.vector3_159 = Vector3.zero;
		}
		if (class344_8 != null)
		{
			class344_8.vector3_160 = new Vector3(CryptoFloat.Method00074(cryptoFloat46), CryptoFloat.Method00074(cryptoFloat46), CryptoFloat.Method00074(cryptoFloat46));
			class344_8.vector3_161 = Vector3.one - new Vector3(CryptoFloat.Method00074(cryptoFloat47), CryptoFloat.Method00074(cryptoFloat47), CryptoFloat.Method00074(cryptoFloat47));
			class344_8.vector3_159 = CryptoVector3.Method00074(RotationOffset);
		}
		if (class344_9 != null)
		{
			class344_9.vector3_160 = new Vector3(CryptoFloat.Method00074(cryptoFloat50), CryptoFloat.Method00074(cryptoFloat50), CryptoFloat.Method00074(cryptoFloat50));
			class344_9.vector3_161 = Vector3.one - new Vector3(CryptoFloat.Method00074(cryptoFloat51), CryptoFloat.Method00074(cryptoFloat51), CryptoFloat.Method00074(cryptoFloat51));
			class344_9.vector3_159 = Vector3.zero;
		}
		if (Method05086())
		{
			if (Method06391() != null && Class221.Method03089(Method06391()))
			{
				Method06391().GetComponent<Camera>().nearClipPlane = cryptoVector2_1.x;
				Method06391().GetComponent<Camera>().farClipPlane = cryptoVector2_1.y;
			}
			Method01253();
		}
	}

	public virtual void Method01249(Vector3 vector3_403, Vector3 vector3_402)
	{
		class344_5.Method01262(vector3_403);
		class344_9.Method01262(vector3_402);
	}

	public virtual void Method01728(float number2727, float number2722, float number2724, float number2726, float number2725, float number2728, int number2723)
	{
		Method01728(new Vector3(number2727, number2722, number2724), new Vector3(number2726, number2725, number2728), number2723);
	}

	private void Method01250(float number2729)
	{
		if (!flag531)
		{
			if (class344_4 != null)
			{
				class344_4.Method01728(Vector3.down * number2729 * CryptoFloat.Method00074(cryptoFloat43), CryptoInt.Method00074(cryptoInt27));
			}
			if (class344_8 != null)
			{
				class344_8.Method01728(Vector3.right * number2729 * CryptoFloat.Method00074(cryptoFloat52), CryptoInt.Method00074(cryptoInt28));
			}
		}
	}

	public override void Method03085()
	{
		flag533 = true;
		Method05073(true);
		TimerManager.Cancel(number563);
		Method01255();
		if (gameObject149 != null && !Class221.Method03089(gameObject149))
		{
			Class221.Method03085(gameObject149);
		}
		Method06399(false);
	}

	[CompilerGenerated]
	private void Method06401()
	{
		if (Class221.Method03089(base.gameObject))
		{
			number794 = UnityEngine.Random.Range(0, listOfObject2.Count);
			if (listOfObject2[number794] != null)
			{
				gameObject146.GetComponent<Animation>().CrossFadeQueued(listOfObject2[number794].name);
				Method06402();
			}
		}
	}

	private void Method04447(string text1688, float number2730)
	{
		if (!flag531)
		{
			switch (text1688)
			{
			case "invalid arguments to UnityEngine.MonoBehaviour.CancelInvoke!":
				vector2_56.x = number2730;
				break;
			case "AllocateViewID() failed. Room (user {0}) is out of 'scene' viewIDs. It seems all available are in use.":
				vector2_56.y = number2730;
				break;
			}
		}
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		MonoBehaviour232.delegate048_1 = (MonoBehaviour232.Delegate048)Delegate.Remove(MonoBehaviour232.delegate048_1, new MonoBehaviour232.Delegate048(Method00828));
		MonoBehaviour226 monoBehaviour226_10 = MonoBehaviour025.monoBehaviour025_3.monoBehaviour226_1;
		monoBehaviour226_10.callback148 = (Action<float>)Delegate.Remove(monoBehaviour226_10.callback148, new Action<float>(Method01250));
		vector2_56 = Vector2.zero;
	}

	protected virtual void Method01269()
	{
		vector3_147 = vector3_152 * CryptoFloat.Method00074(cryptoFloat44);
		vector3_147 = Vector3.Min(vector3_147, Vector3.one * CryptoFloat.Method00074(cryptoFloat45));
		vector3_147 = Vector3.Max(vector3_147, Vector3.one * (0f - CryptoFloat.Method00074(cryptoFloat45)));
		class344_8.Method01262(new Vector3(vector2_55.y * (cryptoVector3_14.x * MonoBehaviour403.float0025), vector2_55.x * (cryptoVector3_14.y * (0f - MonoBehaviour403.float0025)), vector2_55.x * (cryptoVector3_14.z * (0f - MonoBehaviour403.float0025))));
		vector3_148 = CryptoVector3.Method00074(CryptoVector3.Method00159(cryptoVector3_16, vector3_147.y * 0.005f));
		if (flag534)
		{
			vector3_148 *= CryptoFloat.Method00074(cryptoFloat53);
		}
		vector3_148.z = Mathf.Max(0f, vector3_148.z);
		class344_8.Method01262(vector3_148);
		class344_4.Method01262(Vector3.forward * (0f - Mathf.Abs(vector3_147.y * (CryptoFloat.Method00074(cryptoFloat38) * 2.5E-05f))));
		class344_4.Method01262(new Vector3(vector3_153.x * (cryptoVector3_11.x * MonoBehaviour403.float00016), 0f - Mathf.Abs(vector3_153.x * (cryptoVector3_11.y * MonoBehaviour403.float00016)), (0f - vector3_153.z) * (cryptoVector3_11.z * MonoBehaviour403.float00016)));
		class344_8.Method01262(new Vector3(0f - Mathf.Abs(vector3_153.x * (cryptoVector3_15.x * MonoBehaviour403.float016)), 0f - vector3_153.x * (cryptoVector3_15.y * MonoBehaviour403.float016), vector3_153.x * (cryptoVector3_15.z * MonoBehaviour403.float016)));
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		MonoBehaviour232.delegate048_1 = (MonoBehaviour232.Delegate048)Delegate.Combine(MonoBehaviour232.delegate048_1, new MonoBehaviour232.Delegate048(Method00828));
		MonoBehaviour226 monoBehaviour226_11 = MonoBehaviour025.monoBehaviour025_3.monoBehaviour226_1;
		monoBehaviour226_11.callback148 = (Action<float>)Delegate.Combine(monoBehaviour226_11.callback148, new Action<float>(Method01250));
	}

	public override void Method03086()
	{
		flag533 = false;
		if (gameObject149 != null && Class221.Method03089(gameObject149))
		{
			Class221.Method03085(gameObject149, false);
		}
	}

	public virtual void Method01255()
	{
		if (Method06391() != null && Class221.Method03089(Method06391()))
		{
			Method06391().GetComponent<Camera>().fieldOfView = CryptoFloat.Method00074(cryptoFloat34) + number788;
		}
	}

	public virtual void Method06402()
	{
		if (listOfObject2.Count == 0 || !Class221.Method03089(base.gameObject))
		{
			return;
		}
		number795 = TimerManager.In(UnityEngine.Random.Range(vector2_54.x, vector2_54.y), () =>
		{
			if (Class221.Method03089(base.gameObject))
			{
				number794 = UnityEngine.Random.Range(0, listOfObject2.Count);
				if (listOfObject2[number794] != null)
				{
					gameObject146.GetComponent<Animation>().CrossFadeQueued(listOfObject2[number794].name);
					Method06402();
				}
			}
		});
	}

	public virtual void Method01728(Vector3 vector3_405, Vector3 vector3_404, int number2731)
	{
		class344_4.Method01728(vector3_405, number2731);
		class344_8.Method01728(vector3_404, number2731);
	}

	public virtual void Method01262(float number2736, float number2732, float number2733, float number2735, float number2734, float number2737)
	{
		Method01262(new Vector3(number2736, number2732, number2733), new Vector3(number2735, number2734, number2737));
	}

	public virtual void Method01267()
	{
		if (class344_4 != null)
		{
			class344_4.Method01279(true);
		}
		if (class344_6 != null)
		{
			class344_6.Method01279(true);
		}
		if (class344_5 != null)
		{
			class344_5.Method01279(true);
		}
		if (class344_8 != null)
		{
			class344_8.Method01279(true);
		}
		if (class344_7 != null)
		{
			class344_7.Method01279(true);
		}
		if (class344_9 != null)
		{
			class344_9.Method01279(true);
		}
	}

	public virtual void Method06403(float number2741, float number2738, float number2740 = 0f, float number2739 = 0f)
	{
		class344_4.vector3_157 = Vector3.Lerp(class344_4.vector3_157, class344_4.vector3_159, number2741);
		class344_8.vector3_157 = Vector3.Lerp(class344_8.vector3_157, class344_8.vector3_159, number2738);
		class344_6.vector3_157 = Vector3.Lerp(class344_6.vector3_157, class344_6.vector3_159, number2741);
		class344_7.vector3_157 = Vector3.Lerp(class344_7.vector3_157, class344_7.vector3_159, number2738);
		if (number2740 != 0f)
		{
			class344_4.Method01720(number2740);
		}
		if (number2739 != 0f)
		{
			class344_8.Method01720(number2739);
		}
		if (number2740 != 0f)
		{
			class344_6.Method01720(number2740);
		}
		if (number2739 != 0f)
		{
			class344_7.Method01720(number2739);
		}
	}

	public virtual void Method01249(float number2746, float number2742, float number2743, float number2745, float number2744, float number2747)
	{
		Method01249(new Vector3(number2746, number2742, number2743), new Vector3(number2745, number2744, number2747));
	}

	public void Method01257()
	{
		Method01269();
		Method01254();
		class344_4.Method01727();
		class344_6.Method01727();
		class344_7.Method01727();
		class344_5.Method01727();
		class344_8.Method01727();
		class344_9.Method01727();
	}

	protected override void Start()
	{
		base.Start();
		Method06396();
		gameObject149 = new GameObject(base.name + "Transform");
		transform126 = gameObject149.transform;
		transform126.parent = Method05069().parent;
		transform126.localPosition = CryptoVector3.Method00074(CryptoVector3.Method00165(PositionOffset, vector3_146));
		Class268.Method00210(gameObject149, 31);
		Method05069().parent = transform126;
		Method05069().localPosition = Vector3.zero;
		transform126.localEulerAngles = CryptoVector3.Method00074(RotationOffset);
		if (Method06391() != null && Class221.Method03089(Method06391()))
		{
			Class268.Method00210(base.gameObject, 31, true);
		}
		gameObject150 = new GameObject("Pivot");
		gameObject150.gameObject.transform.localScale = new Vector3(MonoBehaviour403.float01, MonoBehaviour403.float01, MonoBehaviour403.float01);
		gameObject150.transform.parent = transform126;
		gameObject150.transform.localPosition = Vector3.zero;
		gameObject150.layer = 31;
		Class221.Method03085(gameObject150.gameObject, false);
		class344_4 = new Class344();
		class344_4.vector3_159 = CryptoVector3.Method00074(CryptoVector3.Method00165(PositionOffset, vector3_146));
		class344_6 = new Class344();
		class344_6.vector3_159 = CryptoVector3.Method00074(cryptoVector3_12);
		class344_5 = new Class344();
		class344_5.number853 = MonoBehaviour403.float000001;
		class344_8 = new Class344();
		class344_8.vector3_159 = CryptoVector3.Method00074(RotationOffset);
		class344_7 = new Class344();
		class344_7.vector3_159 = CryptoVector3.Method00074(cryptoVector3_13);
		class344_9 = new Class344();
		class344_9.number853 = MonoBehaviour403.float000001;
		Method01272();
		Method01258();
	}

	public virtual void Method01728(float number2750, float number2751, float number2749, int number2748)
	{
		Method01728(new Vector3(number2750, number2751, number2749), number2748);
	}

	public virtual void Method06404(Vector3 vector3_407, Vector3 vector3_406)
	{
		class344_5.Method01262(vector3_407);
		class344_9.Method01262(vector3_406);
	}

	protected override void Update()
	{
		base.Update();
		Method01251();
		if (transform126.localPosition != class344_4.vector3_157)
		{
			transform126.localPosition = class344_4.vector3_157;
		}
		transform126.localEulerAngles = class344_8.vector3_157 + class344_9.vector3_157;
		Method05069().localPosition = class344_6.vector3_157 + class344_5.vector3_157;
		if (Method05069().localEulerAngles != class344_7.vector3_157)
		{
			Method05069().localEulerAngles = class344_7.vector3_157;
		}
	}

	public virtual void Method01262(float number2753, float number2754, float number2752)
	{
		Method01262(new Vector3(number2753, number2754, number2752));
	}

	public GameObject Method06405()
	{
		return gameObject146;
	}

	public virtual void Method01272()
	{
		if (class344_4 != null)
		{
			class344_4.vector3_159 = CryptoVector3.Method00074(CryptoVector3.Method00163(CryptoVector3.Method00165(PositionOffset, vector3_146), cryptoVector3_12));
			class344_4.vector3_157 = CryptoVector3.Method00074(CryptoVector3.Method00163(CryptoVector3.Method00165(PositionOffset, vector3_146), cryptoVector3_12));
			class344_4.Method01279(true);
		}
		if (gameObject149 != null)
		{
			transform126.localPosition = CryptoVector3.Method00074(CryptoVector3.Method00163(CryptoVector3.Method00165(PositionOffset, vector3_146), cryptoVector3_12));
		}
		if (class344_6 != null)
		{
			class344_6.vector3_159 = CryptoVector3.Method00074(cryptoVector3_12);
			class344_6.vector3_157 = CryptoVector3.Method00074(cryptoVector3_12);
			class344_6.Method01279(true);
		}
		Method05069().localPosition = CryptoVector3.Method00074(cryptoVector3_12);
		if (class344_5 != null)
		{
			class344_5.vector3_159 = Vector3.zero;
			class344_5.vector3_157 = Vector3.zero;
			class344_5.Method01279(true);
		}
		if (class344_7 != null)
		{
			class344_7.vector3_159 = CryptoVector3.Method00074(cryptoVector3_13);
			class344_7.vector3_157 = CryptoVector3.Method00074(cryptoVector3_13);
			class344_7.Method01279(true);
		}
		Method05069().localEulerAngles = CryptoVector3.Method00074(cryptoVector3_13);
		if (class344_8 != null)
		{
			class344_8.vector3_159 = CryptoVector3.Method00074(RotationOffset);
			class344_8.vector3_157 = CryptoVector3.Method00074(RotationOffset);
			class344_8.Method01279(true);
		}
		if (class344_9 != null)
		{
			class344_9.vector3_159 = Vector3.zero;
			class344_9.vector3_157 = Vector3.zero;
			class344_9.Method01279(true);
		}
	}

	public virtual void Method01253()
	{
		number790 = Time.time + CryptoFloat.Method00074(cryptoFloat33);
	}

	public virtual void Method06406()
	{
		RotationOffset = cryptoVector3_21;
		PositionOffset = cryptoVector3_20;
		Method01272();
		Method06393();
	}

	public void Method01251()
	{
		Method01245();
	}

	public virtual void Method01262(Vector3 vector3_409, Vector3 vector3_408)
	{
		class344_4.Method01262(vector3_409);
		class344_8.Method01262(vector3_408);
	}

	protected override void Awake()
	{
		base.Awake();
		if (base.transform.parent == null)
		{
			Debug.LogError(string.Concat("Error (", this, ") Must not be placed in scene root. Disabling self."));
			Class221.Method03085(base.gameObject, false);
			return;
		}
		if (MonoBehaviour025.monoBehaviour025_3 != null)
		{
			characterController2 = MonoBehaviour025.monoBehaviour025_3.Method00866();
		}
		else
		{
			characterController2 = Method05069().root.GetComponent<CharacterController>();
		}
		if (characterController2 == null)
		{
			Debug.LogError(string.Concat("Error (", this, ") Could not find CharacterController. Disabling self."));
			Class221.Method03085(base.gameObject, false);
			return;
		}
		Method05069().eulerAngles = Vector3.zero;
		Camera camera = null;
		foreach (Transform item in Method05069().parent)
		{
			camera = (Camera)item.GetComponent(typeof(Camera));
			if (camera != null)
			{
				gameObject147 = camera.gameObject;
				break;
			}
		}
		if (GetComponent<Collider>() != null)
		{
			GetComponent<Collider>().enabled = false;
		}
		if (!flag529)
		{
			number788 = VlbsPrefs.Method00699("weapon_fov", 0f);
			flag530 = VlbsPrefs.Method00699("weapon_bobup", true);
			flag529 = true;
		}
	}
}
