using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(AudioListener))]
[RequireComponent(typeof(Camera))]
public class MonoBehaviour041 : MonoBehaviour270
{
	public delegate void Delegate024();

	public bool flag111;

	public MonoBehaviour226 monoBehaviour226_2;

	public Vector2 vector2_6 = new Vector2(5f, 5f);

	public int number102 = 10;

	public float number103 = 0.5f;

	public bool flag112;

	public float number104 = 0.4f;

	protected Vector2 vector2_7 = Vector2.zero;

	protected List<Vector2> listOfVector2_1 = new List<Vector2>();

	public CryptoFloat cryptoFloat14 = CryptoFloat.Method00074(60f);

	public CryptoFloat cryptoFloat15 = CryptoFloat.Method00074(0.2f);

	protected float number105;

	public CryptoVector3 cryptoVector3_1;

	public CryptoFloat cryptoFloat16 = CryptoFloat.Method00074(0.1f);

	public CryptoFloat cryptoFloat17 = CryptoFloat.Method00074(0.01f);

	public CryptoFloat cryptoFloat18 = CryptoFloat.Method00074(0.25f);

	public CryptoFloat cryptoFloat19 = CryptoFloat.Method00074(0.95f);

	public CryptoFloat cryptoFloat20 = CryptoFloat.Method00074(0.25f);

	public CryptoFloat cryptoFloat21 = CryptoFloat.Method00074(0.025f);

	public CryptoInt cryptoInt4 = CryptoInt.Method00074(1);

	public CryptoFloat cryptoFloat22 = CryptoFloat.Method00074(1f);

	protected Class344 class344_1;

	protected Class344 class344_2;

	protected bool flag113;

	public Vector2 vector2_8 = new Vector2(90f, -90f);

	public Vector2 vector2_9 = new Vector2(-360f, 360f);

	public CryptoFloat cryptoFloat23 = CryptoFloat.Method00074(0.01f);

	public CryptoFloat cryptoFloat24 = CryptoFloat.Method00074(0.25f);

	public CryptoFloat cryptoFloat25 = CryptoFloat.Method00074(0.025f);

	public CryptoInt cryptoInt5 = CryptoInt.Method00074(1);

	public CryptoFloat cryptoFloat26 = CryptoFloat.Method00074(0.01f);

	public CryptoFloat cryptoFloat27 = CryptoFloat.Method00074(0f);

	protected float number106;

	protected float number107;

	protected Class344 class344_3;

	protected Vector2 vector2_10 = Vector2.zero;

	public float number108;

	public Vector3 vector3_7 = new Vector3(10f, 10f, 0f);

	protected Vector3 vector3_8 = Vector3.zero;

	public Vector4 vector4_1 = new Vector4(0f, 1.4f, 0f, 0.7f);

	public Vector4 vector4_2 = new Vector4(0f, 0.25f, 0f, 0.5f);

	public float number109 = 1f;

	public float number110 = 100f;

	public bool flag114 = true;

	protected float number111;

	protected Vector4 vector4_3 = Vector4.zero;

	protected Vector4 vector4_4 = Vector4.zero;

	protected float number112;

	public Delegate024 delegate024_1;

	public float number113 = 10f;

	protected float number114;

	protected bool flag115;

	protected Vector3 vector3_9 = Vector3.zero;

	protected Vector3 vector3_10 = Vector3.zero;

	protected RaycastHit raycastHit1;

	private bool flag116;

	private Vector3 vector3_11;

	private float number115;

	public bool FlagProp44
	{
		get
		{
			return Method01274();
		}
		set
		{
			Method01266(value);
		}
	}

	public Vector2 Vector2Prop1
	{
		get
		{
			return Method01278();
		}
		set
		{
			Method01248(value);
		}
	}

	public Vector3 Vector3Prop1
	{
		get
		{
			return Method01276();
		}
	}

	public float NumberProp29
	{
		get
		{
			return Method01246();
		}
		set
		{
			Method01271(value);
		}
	}

	public float NumberProp30
	{
		get
		{
			return Method01275();
		}
		set
		{
			Method01260(value);
		}
	}

	protected virtual void Method01245(Vector2 vector2_91)
	{
		vector2_7.x = vector2_91.x;
		vector2_7.y = vector2_91.y;
		number102 = Mathf.Clamp(number102, MonoBehaviour403.int1, MonoBehaviour403.int20);
		number103 = Mathf.Clamp01(number103);
		while (listOfVector2_1.Count > number102)
		{
			listOfVector2_1.RemoveAt(0);
		}
		listOfVector2_1.Add(vector2_7);
		float num = MonoBehaviour403.int1;
		Vector2 zero = Vector2.zero;
		float num2 = MonoBehaviour403.int0;
		for (int num3 = listOfVector2_1.Count - 1; num3 > 0; num3--)
		{
			zero += listOfVector2_1[num3] * num;
			num2 += (float)MonoBehaviour403.int1 * num;
			num *= number103 / Method05094();
		}
		num2 = Mathf.Max(MonoBehaviour403.int1, num2);
		Vector2 vector = Class015.Method00652(zero / num2);
		float num4 = MonoBehaviour403.int0;
		float num5 = Mathf.Abs(vector.x);
		float num6 = Mathf.Abs(vector.y);
		if (flag112)
		{
			num4 = Mathf.Sqrt(num5 * num5 + num6 * num6) / Method05094();
			num4 = ((!(num4 <= number104)) ? num4 : ((float)MonoBehaviour403.int0));
		}
		number107 += vector.x * (vector2_6.x + num4);
		number106 -= vector.y * (vector2_6.y + num4);
		number107 = ((!(number107 < (float)(-MonoBehaviour403.int360))) ? number107 : (number107 += MonoBehaviour403.int360));
		number107 = ((!(number107 > (float)MonoBehaviour403.int360)) ? number107 : (number107 -= MonoBehaviour403.int360));
		number107 = Mathf.Clamp(number107, vector2_9.x, vector2_9.y);
		number106 = ((!(number106 < (float)(-MonoBehaviour403.int360))) ? number106 : (number106 += MonoBehaviour403.int360));
		number106 = ((!(number106 > (float)MonoBehaviour403.int360)) ? number106 : (number106 -= MonoBehaviour403.int360));
		number106 = Mathf.Clamp(number106, 0f - vector2_8.x, 0f - vector2_8.y);
	}

	public float Method01246()
	{
		return number106;
	}

	public virtual void Method01247(float number1284)
	{
		class344_3.Method01262(Vector3.forward * number1284);
	}

	public void Method01248(Vector2 vector2_92)
	{
		Method01271(vector2_92.x);
		Method01260(vector2_92.y);
	}

	public virtual void Method01249(Vector3 vector3_227)
	{
		class344_2.Method01262(vector3_227);
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		MonoBehaviour226 monoBehaviour226_8 = monoBehaviour226_2;
		monoBehaviour226_8.callback148 = (Action<float>)Delegate.Combine(monoBehaviour226_8.callback148, new Action<float>(Method01250));
	}

	public void Method01250(float number1285)
	{
		number1285 = Mathf.Abs(number1285 * 55f);
		float t = number1285 * CryptoFloat.Method00074(cryptoFloat21);
		float t2 = number1285 * CryptoFloat.Method00074(cryptoFloat25);
		t = Mathf.SmoothStep(MonoBehaviour403.int0, MonoBehaviour403.int1, t);
		t2 = Mathf.SmoothStep(MonoBehaviour403.int0, MonoBehaviour403.int1, t2);
		t2 = Mathf.SmoothStep(MonoBehaviour403.int0, MonoBehaviour403.int1, t2);
		if (class344_1 != null)
		{
			class344_1.Method01728(Vector3.down * t, CryptoInt.Method00074(cryptoInt4));
		}
		if (class344_3 != null)
		{
			float num = ((!(UnityEngine.Random.value > MonoBehaviour403.float05)) ? (0f - t2 * (float)MonoBehaviour403.int2) : (t2 * (float)MonoBehaviour403.int2));
			class344_3.Method01728(Vector3.forward * num, CryptoInt.Method00074(cryptoInt5));
		}
	}

	protected override void Update()
	{
		base.Update();
		flag116 = monoBehaviour226_2.Method00844();
		vector3_11 = monoBehaviour226_2.Method00866().velocity;
		Method01265(number112, vector4_4.y);
		Method01251();
		Method01257();
	}

	public void Method01251()
	{
		Method01254();
		Method01273();
	}

	protected override void Awake()
	{
		base.Awake();
		if (monoBehaviour226_2 == null)
		{
			monoBehaviour226_2 = Method05087().GetComponent<MonoBehaviour226>();
		}
		vector2_10 = new Vector2(Method05069().eulerAngles.y, Method05069().eulerAngles.x);
		Method05092().gameObject.layer = 30;
		foreach (Transform item in Method05092())
		{
			item.gameObject.layer = 30;
		}
		GetComponent<Camera>().cullingMask &= ~((MonoBehaviour403.int1 << 30) | (MonoBehaviour403.int1 << 31));
		GetComponent<Camera>().depth = MonoBehaviour403.int0;
		Camera camera = null;
		foreach (Transform item2 in Method05069())
		{
			camera = (Camera)item2.GetComponent(typeof(Camera));
			if (camera != null)
			{
				camera.transform.localPosition = Vector3.zero;
				camera.transform.localEulerAngles = Vector3.zero;
				camera.clearFlags = CameraClearFlags.Depth;
				camera.cullingMask = MonoBehaviour403.int1 << 31;
				camera.depth = MonoBehaviour403.int1;
				camera.farClipPlane = MonoBehaviour403.int100;
				camera.nearClipPlane = MonoBehaviour403.float001;
				camera.fieldOfView = MonoBehaviour403.int60;
				break;
			}
		}
		class344_1 = new Class344();
		class344_1.number853 = MonoBehaviour403.float000001;
		class344_1.vector3_159 = CryptoVector3.Method00074(cryptoVector3_1);
		class344_2 = new Class344();
		class344_2.number853 = MonoBehaviour403.float000001;
		class344_3 = new Class344();
		class344_3.number853 = MonoBehaviour403.float000001;
		number102 = VlbsPrefs.Method00699("cam_smooth_steps", 10);
		number103 = VlbsPrefs.Method00699("cam_smooth_weight", 0.5f);
	}

	protected virtual void Method01252()
	{
		if (!(number105 <= Time.time))
		{
			cryptoFloat15 = CryptoFloat.Method00074(Mathf.Max(CryptoFloat.Method00074(cryptoFloat15), MonoBehaviour403.float001));
			float t = (float)MonoBehaviour403.int1 - (number105 - Time.time) / CryptoFloat.Method00074(cryptoFloat15);
			base.gameObject.GetComponent<Camera>().fieldOfView = Mathf.SmoothStep(base.gameObject.GetComponent<Camera>().fieldOfView, CryptoFloat.Method00074(cryptoFloat14), t);
		}
	}

	public virtual void Method01253()
	{
		number105 = Time.time + CryptoFloat.Method00074(cryptoFloat15);
	}

	protected virtual void Method01254()
	{
		if (!(vector4_2 == Vector4.zero) && !(vector4_1 == Vector4.zero))
		{
			number112 = ((!flag114 || flag116) ? vector3_11.sqrMagnitude : MonoBehaviour403.float0);
			number112 = Mathf.Min(number112 * number109, number110);
			number112 = Mathf.Round(number112 * (float)MonoBehaviour403.int1000) / (float)MonoBehaviour403.int1000;
			if (number112 == (float)MonoBehaviour403.int0)
			{
				number112 = Mathf.Min(number111 * 0.93f, number110);
			}
			number115 += Time.deltaTime;
			vector4_3.y = number112 * (vector4_2.y * (0f - MonoBehaviour403.float00001));
			vector4_4.y = Mathf.Cos(number115 * (vector4_1.y * (float)MonoBehaviour403.int10)) * vector4_3.y;
			vector4_3.w = number112 * (vector4_2.w * MonoBehaviour403.float00001);
			vector4_4.w = Mathf.Cos(number115 * (vector4_1.w * (float)MonoBehaviour403.int10)) * vector4_3.w;
			class344_1.Method01262(vector4_4);
			Method01247(vector4_4.w);
			number111 = number112;
		}
	}

	public void Method01249(float number1287, float number1288, float number1286)
	{
		Method01249(new Vector3(number1287, number1288, number1286));
	}

	public virtual void Method01255()
	{
		base.gameObject.GetComponent<Camera>().fieldOfView = CryptoFloat.Method00074(cryptoFloat14);
	}

	public virtual void Method00412(Vector2 vector2_93, bool flag754 = true, bool flag753 = true)
	{
		Method01248(vector2_93);
		if (flag754)
		{
			Method01279();
		}
		if (flag753)
		{
			vector2_10 = Vector2.zero;
		}
	}

	protected virtual void Method01256()
	{
		if (!(number105 <= Time.time))
		{
			cryptoFloat15 = CryptoFloat.Method00074(Mathf.Max(CryptoFloat.Method00074(cryptoFloat15), MonoBehaviour403.float001));
			float t = (float)MonoBehaviour403.int1 - (number105 - Time.time) / CryptoFloat.Method00074(cryptoFloat15);
			base.gameObject.GetComponent<Camera>().fieldOfView = Mathf.SmoothStep(base.gameObject.GetComponent<Camera>().fieldOfView, CryptoFloat.Method00074(cryptoFloat14), t);
		}
	}

	private void Method01257()
	{
		class344_1.Method01727();
		class344_2.Method01727();
		class344_3.Method01727();
	}

	public override void Method01258()
	{
		if (Application.isPlaying)
		{
			if (class344_1 != null)
			{
				class344_1.vector3_160 = new Vector3(CryptoFloat.Method00074(cryptoFloat17), CryptoFloat.Method00074(cryptoFloat17), CryptoFloat.Method00074(cryptoFloat17));
				class344_1.vector3_161 = Vector3.one - new Vector3(CryptoFloat.Method00074(cryptoFloat18), CryptoFloat.Method00074(cryptoFloat18), CryptoFloat.Method00074(cryptoFloat18));
				class344_1.vector3_163.y = CryptoFloat.Method00074(cryptoFloat16);
				class344_1.vector3_159 = CryptoVector3.Method00074(cryptoVector3_1);
			}
			if (class344_2 != null)
			{
				class344_2.vector3_160 = new Vector3(CryptoFloat.Method00074(cryptoFloat19), CryptoFloat.Method00074(cryptoFloat19), CryptoFloat.Method00074(cryptoFloat19));
				class344_2.vector3_161 = Vector3.one - new Vector3(CryptoFloat.Method00074(cryptoFloat20), CryptoFloat.Method00074(cryptoFloat20), CryptoFloat.Method00074(cryptoFloat20));
				class344_2.vector3_163.y = 0f - cryptoVector3_1.y + CryptoFloat.Method00074(cryptoFloat16);
			}
			if (class344_3 != null)
			{
				class344_3.vector3_160 = new Vector3(CryptoFloat.Method00074(cryptoFloat23), CryptoFloat.Method00074(cryptoFloat23), CryptoFloat.Method00074(cryptoFloat23));
				class344_3.vector3_161 = Vector3.one - new Vector3(CryptoFloat.Method00074(cryptoFloat24), CryptoFloat.Method00074(cryptoFloat24), CryptoFloat.Method00074(cryptoFloat24));
			}
			Method01253();
		}
	}

	protected virtual void Method01259()
	{
		if (flag111)
		{
			vector3_9 = monoBehaviour226_2.Method05069().TransformPoint(MonoBehaviour403.int0, cryptoVector3_1.y, MonoBehaviour403.int0);
			vector3_10 = Method05069().position + (Method05069().position - vector3_9).normalized * monoBehaviour226_2.Method00866().radius;
			if (Physics.Linecast(vector3_9, vector3_10, out raycastHit1, -1749041173) && !raycastHit1.collider.isTrigger)
			{
				Method05069().position = raycastHit1.point - (raycastHit1.point - vector3_9).normalized * monoBehaviour226_2.Method00866().radius;
			}
			if (Method05069().localPosition.y < CryptoFloat.Method00074(cryptoFloat16))
			{
				Method05069().localPosition = new Vector3(Method05069().localPosition.x, CryptoFloat.Method00074(cryptoFloat16), Method05069().localPosition.z);
			}
		}
	}

	public void Method01260(float number1289)
	{
		vector2_10 = Vector2.zero;
		number107 = number1289;
	}

	protected virtual void Method01261()
	{
		class344_1.Method01727();
		class344_2.Method01727();
		class344_3.Method01727();
	}

	public virtual void Method01262(Vector3 vector3_228)
	{
		class344_1.Method01262(vector3_228);
	}

	public virtual void Method01263(Vector3 vector3_229)
	{
		class344_3.Method01262(vector3_229);
	}

	public void Method01263(float number1291, float number1292, float number1290)
	{
		Method01263(new Vector3(number1291, number1292, number1290));
	}

	protected virtual void Method01264()
	{
		base.Awake();
		if (monoBehaviour226_2 == null)
		{
			monoBehaviour226_2 = Method05087().GetComponent<MonoBehaviour226>();
		}
		vector2_10 = new Vector2(Method05069().eulerAngles.y, Method05069().eulerAngles.x);
		Method05092().gameObject.layer = -56;
		foreach (Transform item in Method05092())
		{
			item.gameObject.layer = 19;
		}
		GetComponent<Camera>().cullingMask &= ~((MonoBehaviour403.int1 << 90) | (MonoBehaviour403.int1 << -114));
		GetComponent<Camera>().depth = MonoBehaviour403.int0;
		Camera camera = null;
		foreach (Transform item2 in Method05069())
		{
			camera = (Camera)item2.GetComponent(typeof(Camera));
			if (camera != null)
			{
				camera.transform.localPosition = Vector3.zero;
				camera.transform.localEulerAngles = Vector3.zero;
				camera.clearFlags = (CameraClearFlags)5;
				camera.cullingMask = MonoBehaviour403.int1 << -78;
				camera.depth = MonoBehaviour403.int1;
				camera.farClipPlane = MonoBehaviour403.int100;
				camera.nearClipPlane = MonoBehaviour403.float001;
				camera.fieldOfView = MonoBehaviour403.int60;
				break;
			}
		}
		class344_1 = new Class344();
		class344_1.number853 = MonoBehaviour403.float000001;
		class344_1.vector3_159 = CryptoVector3.Method00074(cryptoVector3_1);
		class344_2 = new Class344();
		class344_2.number853 = MonoBehaviour403.float000001;
		class344_3 = new Class344();
		class344_3.number853 = MonoBehaviour403.float000001;
		number102 = VlbsPrefs.Method00699("first", 58);
		number103 = VlbsPrefs.Method00699("UpdateTimer", 1373f);
	}

	protected virtual void Method01265(float number1294, float number1293)
	{
		if (delegate024_1 != null && !(number1294 < number113))
		{
			bool flag = ((number114 < number1293) ? true : false);
			number114 = number1293;
			if (flag && !flag115)
			{
				delegate024_1();
			}
			flag115 = flag;
		}
	}

	protected override void LateUpdate()
	{
		base.LateUpdate();
		transform97.localPosition = class344_1.vector3_157 + class344_2.vector3_157;
		Method01259();
		Quaternion quaternion = Quaternion.AngleAxis(number107 + vector2_10.x, Vector3.up);
		Quaternion quaternion2 = Quaternion.AngleAxis(MonoBehaviour403.int0, Vector3.left);
		Method05092().rotation = Class015.Method00654(quaternion * quaternion2, Method05092().rotation);
		MonoBehaviour165.Method03661().rotation = Method05092().rotation;
		quaternion2 = Quaternion.AngleAxis(0f - number106 - vector2_10.y, Vector3.left);
		Method05069().rotation = Class015.Method00654(quaternion * quaternion2, Method05069().rotation);
		Method05069().localEulerAngles += Class015.Method00653(Vector3.forward * class344_3.vector3_157.z);
		MonoBehaviour165.Method03662().rotation = Method05069().rotation;
	}

	public void Method01266(bool flag755)
	{
		flag113 = flag755;
	}

	public virtual void Method01267()
	{
		if (class344_1 != null)
		{
			class344_1.Method01279(true);
		}
		if (class344_2 != null)
		{
			class344_2.Method01279(true);
		}
		if (class344_3 != null)
		{
			class344_3.Method01279(true);
		}
		number112 = MonoBehaviour403.float0;
		number111 = MonoBehaviour403.float0;
	}

	public void Method01268(float number1296, float number1297, float number1295)
	{
		Method01249(new Vector3(number1296, number1297, number1295));
	}

	protected virtual void Method01269()
	{
		Method01247(Method05069().InverseTransformDirection(monoBehaviour226_2.Method00866().velocity * 0.016f).x * CryptoFloat.Method00074(cryptoFloat26));
	}

	public virtual void Method01270(Vector3 vector3_230, float number1299, float number1298)
	{
		Method01249(vector3_230);
		float num = UnityEngine.Random.Range(number1299, number1298);
		if (UnityEngine.Random.value > MonoBehaviour403.float05)
		{
			num = 0f - num;
		}
		Method01247(num);
	}

	public void Method01271(float number1300)
	{
		if (number1300 > (float)MonoBehaviour403.int90)
		{
			number1300 -= (float)MonoBehaviour403.int360;
		}
		number106 = number1300;
	}

	protected override void Method00385()
	{
		base.Method00385();
	}

	public virtual void Method01272()
	{
		if (class344_1 != null)
		{
			class344_1.vector3_159 = CryptoVector3.Method00074(cryptoVector3_1);
			class344_1.vector3_157 = CryptoVector3.Method00074(cryptoVector3_1);
			class344_1.Method01279(true);
		}
		if (class344_2 != null)
		{
			class344_2.vector3_159 = Vector3.zero;
			class344_2.vector3_157 = Vector3.zero;
			class344_2.Method01279(true);
		}
		if (class344_3 != null)
		{
			class344_3.vector3_159 = Vector3.zero;
			class344_3.vector3_157 = Vector3.zero;
			class344_3.Method01279(true);
		}
	}

	protected virtual void Method01273()
	{
		if (number108 != MonoBehaviour403.float0)
		{
			number107 -= vector3_8.y;
			number106 -= vector3_8.x;
			vector3_8 = Vector3.Scale(Class212.Method04274(number108), vector3_7);
			number107 += vector3_8.y;
			number106 += vector3_8.x;
			class344_3.Method01262(Vector3.forward * vector3_8.z);
		}
	}

	public bool Method01274()
	{
		return flag113;
	}

	public float Method01275()
	{
		return number107;
	}

	public Vector3 Method01276()
	{
		return transform97.forward;
	}

	protected virtual void Method01277(Vector2 vector2_94)
	{
		vector2_7.x = vector2_94.x;
		vector2_7.y = vector2_94.y;
		number102 = Mathf.Clamp(number102, MonoBehaviour403.int1, MonoBehaviour403.int20);
		number103 = Mathf.Clamp01(number103);
		while (listOfVector2_1.Count > number102)
		{
			listOfVector2_1.RemoveAt(0);
		}
		listOfVector2_1.Add(vector2_7);
		float num = MonoBehaviour403.int1;
		Vector2 zero = Vector2.zero;
		float num2 = MonoBehaviour403.int0;
		for (int num3 = listOfVector2_1.Count - 1; num3 > 0; num3 -= 0)
		{
			zero += listOfVector2_1[num3] * num;
			num2 += (float)MonoBehaviour403.int1 * num;
			num *= number103 / Method05094();
		}
		num2 = Mathf.Max(MonoBehaviour403.int1, num2);
		Vector2 vector = Class015.Method00652(zero / num2);
		float num4 = MonoBehaviour403.int0;
		float num5 = Mathf.Abs(vector.x);
		float num6 = Mathf.Abs(vector.y);
		if (flag112)
		{
			num4 = Mathf.Sqrt(num5 * num5 + num6 * num6) / Method05094();
			num4 = ((!(num4 <= number104)) ? num4 : ((float)MonoBehaviour403.int0));
		}
		number107 += vector.x * (vector2_6.x + num4);
		number106 -= vector.y * (vector2_6.y + num4);
		number107 = ((!(number107 < (float)(-MonoBehaviour403.int360))) ? number107 : (number107 += MonoBehaviour403.int360));
		number107 = ((!(number107 > (float)MonoBehaviour403.int360)) ? number107 : (number107 -= MonoBehaviour403.int360));
		number107 = Mathf.Clamp(number107, vector2_9.x, vector2_9.y);
		number106 = ((!(number106 < (float)(-MonoBehaviour403.int360))) ? number106 : (number106 += MonoBehaviour403.int360));
		number106 = ((!(number106 > (float)MonoBehaviour403.int360)) ? number106 : (number106 -= MonoBehaviour403.int360));
		number106 = Mathf.Clamp(number106, 0f - vector2_8.x, 0f - vector2_8.y);
	}

	protected override void Start()
	{
		base.Start();
		Method01258();
		Method01272();
		Method01255();
	}

	public virtual void Method01262(float number1302, float number1303, float number1301)
	{
		Method01262(new Vector3(number1302, number1303, number1301));
	}

	public void Method00842(Vector2 vector2_95)
	{
		Method01245(vector2_95);
	}

	public Vector2 Method01278()
	{
		return new Vector2(number106, number107);
	}

	public virtual void Method01279()
	{
		Method01272();
		Method01255();
		Method01258();
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		MonoBehaviour226 monoBehaviour226_9 = monoBehaviour226_2;
		monoBehaviour226_9.callback148 = (Action<float>)Delegate.Remove(monoBehaviour226_9.callback148, new Action<float>(Method01250));
	}

	protected virtual void Method01280()
	{
		if (!(number105 <= Time.time))
		{
			cryptoFloat15 = CryptoFloat.Method00074(Mathf.Max(CryptoFloat.Method00074(cryptoFloat15), MonoBehaviour403.float001));
			float t = (float)MonoBehaviour403.int1 - (number105 - Time.time) / CryptoFloat.Method00074(cryptoFloat15);
			base.gameObject.GetComponent<Camera>().fieldOfView = Mathf.SmoothStep(base.gameObject.GetComponent<Camera>().fieldOfView, CryptoFloat.Method00074(cryptoFloat14), t);
		}
	}

	public virtual void Method01281()
	{
		base.gameObject.GetComponent<Camera>().fieldOfView = CryptoFloat.Method00074(cryptoFloat14);
	}
}
