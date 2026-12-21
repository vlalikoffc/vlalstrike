using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour226 : MonoBehaviour270
{
	public class Class219
	{
		public Vector3 vector3_87;

		public Vector3 vector3_88;

		public Transform transform79;

		public GameObject gameObject97;
	}

	public MonoBehaviour041 monoBehaviour041_2;

	public Action<float> callback148;

	public CharacterController characterController1;

	protected Vector3 vector3_89 = Vector3.zero;

	protected Vector3 vector3_90 = Vector3.zero;

	protected bool flag342;

	public RaycastHit raycastHit3;

	protected RaycastHit raycastHit4;

	protected RaycastHit raycastHit5;

	protected float number437;

	public CryptoFloatFast cryptoFloatFast1 = CryptoFloatFast.Method00074(0.18f);

	public CryptoFloatFast cryptoFloatFast2 = CryptoFloatFast.Method00074(0.17f);

	public CryptoFloatFast cryptoFloatFast3 = CryptoFloatFast.Method00074(0.65f);

	public CryptoFloatFast cryptoFloatFast4 = CryptoFloatFast.Method00074(0.35f);

	public CryptoFloatFast cryptoFloatFast5 = CryptoFloatFast.Method00074(1f);

	public CryptoFloatFast cryptoFloatFast6 = CryptoFloatFast.Method00074(1f);

	public CryptoBool cryptoBool3;

	protected Vector3 vector3_91;

	protected float number438 = MonoBehaviour403.float1;

	protected Vector3 vector3_92;

	protected float number439 = MonoBehaviour403.float1;

	protected float number440;

	protected Vector2 vector2_24;

	public CryptoFloatFast cryptoFloatFast7 = CryptoFloatFast.Method00074(0.18f);

	public CryptoFloatFast cryptoFloatFast8 = CryptoFloatFast.Method00074(1.08f);

	protected CryptoBool cryptoBool4 = CryptoBool.Method00074(true);

	public CryptoBool cryptoBool5 = CryptoBool.Method00074(false);

	private CryptoBool cryptoBool6 = CryptoBool.Method00074(false);

	private CryptoBool cryptoBool7 = CryptoBool.Method00074(false);

	private CryptoBool cryptoBool8 = CryptoBool.Method00074(false);

	protected float number441;

	protected float number442;

	protected float number443;

	public CryptoFloatFast cryptoFloatFast9 = CryptoFloatFast.Method00074(1.05f);

	public CryptoFloatFast cryptoFloatFast10;

	public CryptoFloatFast cryptoFloatFast11 = CryptoFloatFast.Method00074(30f);

	public CryptoFloatFast cryptoFloatFast12 = CryptoFloatFast.Method00074(0.15f);

	public CryptoFloatFast cryptoFloatFast13 = CryptoFloatFast.Method00074(0f);

	public CryptoFloatFast cryptoFloatFast14 = CryptoFloatFast.Method00074(0f);

	public bool flag343 = true;

	protected GameObject gameObject98;

	protected Vector3 vector3_93 = Vector3.zero;

	protected Vector3[] arrayOfVector3_12 = new Vector3[120];

	protected bool flag344;

	protected bool flag345;

	protected float number444;

	protected float number445;

	protected float number446;

	protected Vector3 vector3_94 = Vector3.zero;

	protected Vector3 vector3_95 = Vector3.zero;

	protected Vector3 vector3_96 = Vector3.zero;

	protected Vector3 vector3_97 = Vector3.zero;

	protected CryptoFloatFast cryptoFloatFast15 = CryptoFloatFast.Method00074(0f);

	protected float number447;

	protected Vector3 vector3_98 = Vector3.zero;

	protected Vector3 vector3_99 = Vector3.zero;

	protected Transform transform80;

	protected Vector3 vector3_100 = Vector3.zero;

	protected float number448;

	protected Vector3 vector3_101 = Vector3.zero;

	private Ray ray3 = new Ray(Vector3.zero, Vector3.down);

	public CharacterController CharacterControllerProp2
	{
		get
		{
			return Method00866();
		}
	}

	public Vector3 Vector3Prop14
	{
		get
		{
			return Method04428();
		}
	}

	public bool FlagProp101
	{
		get
		{
			return Method00844();
		}
	}

	public Vector3 Vector3Prop15
	{
		get
		{
			return Method04433();
		}
	}

	public float NumberProp68
	{
		get
		{
			return Method04436();
		}
	}

	public Transform TransformProp16
	{
		get
		{
			return Method04417();
		}
	}

	public Vector2 Vector2Prop4
	{
		get
		{
			return Method04441();
		}
		set
		{
			Method04429(value);
		}
	}

	protected override void LateUpdate()
	{
		base.LateUpdate();
	}

	protected override void FixedUpdate()
	{
		Method04424();
		Method00852();
		Method04426();
		Method04427();
		Method04439();
		Method04437();
		Method04420();
		vector3_95 = Method05069().position;
	}

	public CharacterController Method00866()
	{
		if (characterController1 == null)
		{
			characterController1 = base.gameObject.GetComponent<CharacterController>();
		}
		return characterController1;
	}

	public virtual void Method00427(Vector3 vector3_307)
	{
		Method05069().position = vector3_307;
		vector3_95 = vector3_307;
		vector3_90 = vector3_307;
		transform80 = null;
	}

	public virtual void Method01262(float number2060, float number2061, float number2059)
	{
		Method01262(new Vector3(number2060, number2061, number2059));
	}

	protected virtual void Method00852()
	{
		vector3_92.y /= cryptoFloatFast8.Method00170();
	}

	public virtual void Method04415()
	{
		if (Method04436() > cryptoFloatFast11.Method00170())
		{
			number446 = number437 * MonoBehaviour403.float025;
		}
		if (Method04436() > 85f)
		{
			vector3_92 += Class037.Method01239(Method04433() * number437);
			flag342 = false;
		}
	}

	public void Method04416()
	{
		cryptoBool4 = CryptoBool.Method00074(true);
		if (CryptoBool.Method00074(cryptoBool5) && CryptoBool.Method00074(cryptoBool6))
		{
			cryptoBool7 = CryptoBool.Method00074(true);
		}
	}

	public virtual void Method01262(Vector3 vector3_308)
	{
		Method01733(vector3_308);
	}

	protected override void Start()
	{
		base.Start();
		Method00427(Method05069().position);
		if (flag343)
		{
			gameObject98 = new GameObject("Trigger");
			gameObject98.transform.parent = transform97;
			CapsuleCollider capsuleCollider = gameObject98.AddComponent<CapsuleCollider>();
			capsuleCollider.isTrigger = true;
			capsuleCollider.radius = Method00866().radius + MonoBehaviour403.float008;
			capsuleCollider.height = Method00866().height + MonoBehaviour403.float008 * 2f;
			capsuleCollider.center = Method00866().center;
			gameObject98.layer = 30;
			gameObject98.transform.localPosition = Vector3.zero;
		}
	}

	public Transform Method04417()
	{
		return raycastHit3.transform;
	}

	protected virtual void Method04418()
	{
		if (!flag342)
		{
			number438 = MonoBehaviour403.float1;
			return;
		}
		number438 = MonoBehaviour403.float1 + (MonoBehaviour403.float1 - Vector3.Angle(raycastHit3.normal, vector3_92) / (float)MonoBehaviour403.int90);
		if (Mathf.Abs(MonoBehaviour403.float1 - number438) < MonoBehaviour403.float001)
		{
			number438 = MonoBehaviour403.float1;
			return;
		}
		if (number438 > MonoBehaviour403.float1)
		{
			if (cryptoFloatFast6.Method00170() == MonoBehaviour403.float1)
			{
				number438 = MonoBehaviour403.float1 / number438;
				number438 *= MonoBehaviour403.float12;
			}
			else
			{
				number438 *= cryptoFloatFast6.Method00170();
			}
			return;
		}
		if (cryptoFloatFast5.Method00170() == MonoBehaviour403.float1)
		{
			number438 *= MonoBehaviour403.float12;
		}
		else
		{
			number438 *= cryptoFloatFast5.Method00170();
		}
		if (Method04436() > Method00866().slopeLimit)
		{
			number438 = MonoBehaviour403.float0;
		}
	}

	[SpecialName]
	public CharacterController Method04419()
	{
		if (characterController1 == null)
		{
			characterController1 = base.gameObject.GetComponent<CharacterController>();
		}
		return characterController1;
	}

	protected virtual void Method04420()
	{
		if (!(transform80 == null))
		{
			vector3_100 = transform80.InverseTransformPoint(transform97.position);
			monoBehaviour041_2.Method01248(new Vector2(monoBehaviour041_2.Method01278().x, monoBehaviour041_2.Method01278().y - Mathf.DeltaAngle(transform80.eulerAngles.y, number448)));
			number448 = transform80.eulerAngles.y;
			vector3_101 = transform80.position;
			vector3_90 = Method05069().position;
		}
	}

	protected virtual void Method04421()
	{
		vector3_92 += vector2_24.y * Method05069().TransformDirection(Method05069().InverseTransformDirection(monoBehaviour041_2.Method01276()) * (cryptoFloatFast1.Method00170() * MonoBehaviour403.float01));
		vector3_92 += vector2_24.x * Method05069().TransformDirection(Vector3.right * (cryptoFloatFast1.Method00170() * MonoBehaviour403.float01));
		vector3_92.x /= MonoBehaviour403.float1 + cryptoFloatFast2.Method00170();
		vector3_92.z /= MonoBehaviour403.float1 + cryptoFloatFast2.Method00170();
	}

	protected virtual void Method04422()
	{
		Method04418();
		if (flag342)
		{
			number439 = MonoBehaviour403.float1;
		}
		else
		{
			number439 = cryptoFloatFast4.Method00170();
		}
		vector3_92 += vector2_24.y * (Method05069().TransformDirection(Vector3.forward * (cryptoFloatFast1.Method00170() * MonoBehaviour403.float01) * number439) * number438);
		vector3_92 += vector2_24.x * (Method05069().TransformDirection(Vector3.right * (cryptoFloatFast1.Method00170() * MonoBehaviour403.float01) * number439) * number438);
		vector3_92.x /= MonoBehaviour403.float1 + cryptoFloatFast2.Method00170() * number439;
		vector3_92.z /= MonoBehaviour403.float1 + cryptoFloatFast2.Method00170() * number439;
	}

	public virtual void Method04423()
	{
		Method00866().Move(Vector2.zero);
		vector3_92 = Vector3.zero;
		vector3_93 = Vector2.zero;
		Method01724();
		vector2_24 = Vector2.zero;
		number441 = MonoBehaviour403.float0;
		number442 = MonoBehaviour403.float0;
		number443 = MonoBehaviour403.float0;
		vector3_90 = Method05069().position;
	}

	protected virtual void Method04424()
	{
		if (!CryptoBool.Method00074(cryptoBool3))
		{
			Method04422();
		}
		else
		{
			Method04421();
		}
		vector3_92 = Class015.Method00655(vector3_92);
	}

	protected override void Awake()
	{
		base.Awake();
		Method00866().center = new Vector3(MonoBehaviour403.float0, Method00866().height * MonoBehaviour403.float05, MonoBehaviour403.float0);
		Method00866().radius = MonoBehaviour403.float0375;
	}

	protected override void OnEnable()
	{
		base.OnEnable();
	}

	protected virtual void Method04425()
	{
		vector3_94.y = Method05069().position.y;
		vector3_95.y = Method05069().position.y;
		vector3_96 = (vector3_94 - vector3_95).normalized;
		vector3_98 = vector3_95 + Vector3.up * Method00866().radius;
		vector3_99 = vector3_98 + Vector3.up * (Method00866().height - Method00866().radius * 2f);
		if (Physics.CapsuleCast(vector3_98, vector3_99, Method00866().radius, vector3_96, out raycastHit5, Vector3.Distance(vector3_95, vector3_94), -1749041173))
		{
			vector3_97 = Vector3.Cross(raycastHit5.normal, Vector3.up).normalized;
			if (Vector3.Dot(Vector3.Cross(raycastHit5.point - Method05069().position, vector3_95 - Method05069().position), Vector3.up) > MonoBehaviour403.float0)
			{
				vector3_97 = -vector3_97;
			}
			number447 = Mathf.Abs(Vector3.Dot(vector3_96, vector3_97)) * (MonoBehaviour403.float1 - cryptoFloatFast14.Method00170());
			if (cryptoFloatFast13.Method00170() > MonoBehaviour403.float0)
			{
				vector3_97 = Vector3.Lerp(vector3_97, Vector3.Reflect(vector3_96, raycastHit5.normal), cryptoFloatFast13.Method00170());
				number447 = Mathf.Lerp(number447, MonoBehaviour403.float1, cryptoFloatFast13.Method00170() * (MonoBehaviour403.float1 - cryptoFloatFast14.Method00170()));
			}
			cryptoFloatFast15 = CryptoFloatFast.Method00074(MonoBehaviour403.float0);
			float y = vector3_93.y;
			vector3_93.y = MonoBehaviour403.float0;
			cryptoFloatFast15 = CryptoFloatFast.Method00074(vector3_93.magnitude);
			vector3_93 = vector3_97 * vector3_93.magnitude * number447;
			cryptoFloatFast15 = CryptoFloatFast.Method00074(CryptoFloatFast.Method00074(cryptoFloatFast15) - vector3_93.magnitude);
			for (int i = 0; i < 120 && !(arrayOfVector3_12[i] == Vector3.zero); i++)
			{
				arrayOfVector3_12[i] = arrayOfVector3_12[i].magnitude * vector3_97 * number447;
			}
			vector3_93.y = y;
		}
	}

	public virtual void Method01279()
	{
		Method00866().Move(Vector2.zero);
		vector3_92 = Vector3.zero;
		vector3_93 = Vector2.zero;
		Method01724();
		vector2_24 = Vector2.zero;
		number441 = MonoBehaviour403.float0;
		number442 = MonoBehaviour403.float0;
		number443 = MonoBehaviour403.float0;
		vector3_90 = Method05069().position;
	}

	public bool Method00844()
	{
		return flag342;
	}

	protected virtual void Method04426()
	{
		if (flag342 && number441 <= MonoBehaviour403.float0)
		{
			number441 = MonoBehaviour403.gravity * (cryptoFloatFast10.Method00170() * MonoBehaviour403.float0002);
		}
		else
		{
			number441 += MonoBehaviour403.gravity * (cryptoFloatFast10.Method00170() * MonoBehaviour403.float0002);
		}
		if (number441 < number442)
		{
			number443 = number441;
		}
		number442 = number441;
		if (arrayOfVector3_12[0] != Vector3.zero)
		{
			Method01733(arrayOfVector3_12[0]);
			for (int i = 0; i < 120; i++)
			{
				arrayOfVector3_12[i] = ((i >= 119) ? Vector3.zero : arrayOfVector3_12[i + 1]);
				if (arrayOfVector3_12[i] == Vector3.zero)
				{
					break;
				}
			}
		}
		vector3_93 /= cryptoFloatFast9.Method00170();
	}

	protected virtual void Method04427()
	{
		bool flag1510 = flag345;
		flag344 = false;
		if (!flag342)
		{
			number445 = MonoBehaviour403.float0;
			flag345 = false;
		}
		else if (Method04436() > cryptoFloatFast11.Method00170())
		{
			flag344 = true;
			if (Method04436() <= 45f)
			{
				number446 = Mathf.Max(number446, cryptoFloatFast12.Method00170() * MonoBehaviour403.float001);
				number445 = MonoBehaviour403.float0;
				flag345 = false;
				number446 = ((!(Mathf.Abs(number446) < MonoBehaviour403.float00001)) ? (number446 / 1.05f) : MonoBehaviour403.float0);
			}
			else
			{
				if (number446 > MonoBehaviour403.float001)
				{
					flag345 = true;
				}
				if (number445 == MonoBehaviour403.float0)
				{
					number445 = Time.time;
				}
				number446 += cryptoFloatFast12.Method00170() * MonoBehaviour403.float001 * ((Time.time - number445) * MonoBehaviour403.float0125);
				number446 = Mathf.Max(cryptoFloatFast12.Method00170() * MonoBehaviour403.float001, number446);
			}
			Method01262(Vector3.Cross(Vector3.Cross(Method04433(), Vector3.down), Method04433()) * number446);
		}
		else
		{
			number445 = MonoBehaviour403.float0;
			flag345 = false;
			number446 = MonoBehaviour403.float0;
		}
		if (vector3_92 != Vector3.zero)
		{
			flag344 = false;
		}
		if (flag345)
		{
			number444 = Method05069().position.y;
		}
		else if (flag1510 && !Method00844())
		{
			number441 = Method05069().position.y - number444;
			number441 = Mathf.Clamp(number441, MonoBehaviour403.float0, MonoBehaviour403.float001);
		}
	}

	public void Method01257()
	{
		Method00852();
		Method04426();
		Method04427();
	}

	public Vector3 Method04428()
	{
		return vector3_90;
	}

	public void Method04429(Vector2 vector2_141)
	{
		vector2_24 = ((!(vector2_141.y < 0f)) ? vector2_141 : (vector2_141 * cryptoFloatFast3.Method00170()));
	}

	public bool Method04430()
	{
		if (CryptoBool.Method00074(cryptoBool5))
		{
			if (!CryptoBool.Method00074(cryptoBool6))
			{
				return true;
			}
			if (CryptoBool.Method00074(cryptoBool6) && !CryptoBool.Method00074(cryptoBool7))
			{
				return false;
			}
			if (CryptoBool.Method00074(cryptoBool6) && CryptoBool.Method00074(cryptoBool7) && !CryptoBool.Method00074(cryptoBool8))
			{
				return true;
			}
			if (CryptoBool.Method00074(cryptoBool6) && CryptoBool.Method00074(cryptoBool8))
			{
				return false;
			}
		}
		if (CryptoBool.Method00074(cryptoBool3))
		{
			return true;
		}
		if (!flag342)
		{
			return false;
		}
		if (!CryptoBool.Method00074(cryptoBool4))
		{
			return false;
		}
		if (Method04436() > Method00866().slopeLimit)
		{
			return false;
		}
		return true;
	}

	public void Method04431()
	{
		cryptoBool4 = CryptoBool.Method00074(false);
		if (CryptoBool.Method00074(cryptoBool5))
		{
			if (!CryptoBool.Method00074(cryptoBool6))
			{
				cryptoBool6 = CryptoBool.Method00074(true);
			}
			else
			{
				number441 = MonoBehaviour403.float0;
				number442 = MonoBehaviour403.float0;
				number443 = MonoBehaviour403.float0;
				cryptoBool8 = CryptoBool.Method00074(true);
			}
		}
		if (!CryptoBool.Method00074(cryptoBool3) || Method00844())
		{
			vector3_92.y = cryptoFloatFast7.Method00170();
			vector3_90.y = Method05069().position.y;
		}
	}

	public virtual void Method01728(Vector3 vector3_309, float number2062)
	{
		number2062 = Mathf.Clamp(number2062, MonoBehaviour403.float1, 120f);
		Method01733(vector3_309 / number2062);
		for (int i = 0; i < Mathf.RoundToInt(number2062) - MonoBehaviour403.int1; i++)
		{
			arrayOfVector3_12[i] += vector3_309 / number2062;
		}
	}

	[SpecialName]
	public CharacterController Method04432()
	{
		if (characterController1 == null)
		{
			characterController1 = base.gameObject.GetComponent<CharacterController>();
		}
		return characterController1;
	}

	public Vector3 Method04433()
	{
		return raycastHit3.normal;
	}

	[SpecialName]
	public Transform Method04434()
	{
		return raycastHit3.transform;
	}

	protected virtual void Method04435()
	{
		bool flag1511 = flag345;
		flag344 = true;
		if (!flag342)
		{
			number445 = MonoBehaviour403.float0;
			flag345 = true;
		}
		else if (Method04436() > cryptoFloatFast11.Method00170())
		{
			flag344 = true;
			if (Method04436() <= 845f)
			{
				number446 = Mathf.Max(number446, cryptoFloatFast12.Method00170() * MonoBehaviour403.float001);
				number445 = MonoBehaviour403.float0;
				flag345 = false;
				number446 = ((!(Mathf.Abs(number446) < MonoBehaviour403.float00001)) ? (number446 / 1318f) : MonoBehaviour403.float0);
			}
			else
			{
				if (number446 > MonoBehaviour403.float001)
				{
					flag345 = true;
				}
				if (number445 == MonoBehaviour403.float0)
				{
					number445 = Time.time;
				}
				number446 += cryptoFloatFast12.Method00170() * MonoBehaviour403.float001 * ((Time.time - number445) * MonoBehaviour403.float0125);
				number446 = Mathf.Max(cryptoFloatFast12.Method00170() * MonoBehaviour403.float001, number446);
			}
			Method01262(Vector3.Cross(Vector3.Cross(Method04440(), Vector3.down), Method04438()) * number446);
		}
		else
		{
			number445 = MonoBehaviour403.float0;
			flag345 = true;
			number446 = MonoBehaviour403.float0;
		}
		if (vector3_92 != Vector3.zero)
		{
			flag344 = true;
		}
		if (flag345)
		{
			number444 = Method05069().position.y;
		}
		else if (flag1511 && !Method00844())
		{
			number441 = Method05069().position.y - number444;
			number441 = Mathf.Clamp(number441, MonoBehaviour403.float0, MonoBehaviour403.float001);
		}
	}

	protected override void Update()
	{
		base.Update();
	}

	public float Method04436()
	{
		return Vector3.Angle(raycastHit3.normal, Vector3.up);
	}

	public virtual void Method01724()
	{
		for (int i = 0; i < 120 && !(arrayOfVector3_12[i] == Vector3.zero); i++)
		{
			arrayOfVector3_12[i] = Vector3.zero;
		}
	}

	protected virtual void Method04437()
	{
		if (raycastHit3.transform != null && raycastHit3.transform != raycastHit4.transform)
		{
			if (!CryptoBool.Method00074(cryptoBool3))
			{
				number437 = 0f - number443;
			}
			else
			{
				number437 = 0f - Method00866().velocity.y * MonoBehaviour403.float001;
			}
			vector3_90.y = Method05069().position.y;
			Method04415();
			number443 = MonoBehaviour403.float0;
			if (callback148 != null)
			{
				callback148(number437);
			}
			vector3_92.y = MonoBehaviour403.float0;
			if (raycastHit3.collider.gameObject.layer == 28)
			{
				transform80 = raycastHit3.transform;
				number448 = transform80.eulerAngles.y;
			}
			else
			{
				transform80 = null;
			}
		}
		else
		{
			number437 = MonoBehaviour403.float0;
		}
		raycastHit4 = raycastHit3;
		if (vector3_94.x != Method05069().position.x || (vector3_94.z != Method05069().position.z && vector3_93 != Vector3.zero))
		{
			Method04425();
		}
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		transform80 = null;
	}

	[SpecialName]
	public Vector3 Method04438()
	{
		return raycastHit3.normal;
	}

	protected virtual void Method01733(Vector3 vector3_310)
	{
		vector3_93 += vector3_310;
	}

	protected virtual void Method04439()
	{
		vector3_91 = Vector3.zero;
		vector3_91 += vector3_93;
		vector3_91 += vector3_92;
		vector3_91.y += number441;
		if (CryptoBool.Method00074(cryptoBool5) && CryptoBool.Method00074(cryptoBool6) && Method00844())
		{
			cryptoBool6 = CryptoBool.Method00074(false);
			cryptoBool7 = CryptoBool.Method00074(false);
			cryptoBool8 = CryptoBool.Method00074(false);
		}
		number440 = MonoBehaviour403.float0;
		if (flag342 && vector3_92.y <= MonoBehaviour403.float0001)
		{
			number440 = Mathf.Max(Method00866().stepOffset, Vector3.Scale(vector3_91, Vector3.one - Vector3.up).magnitude);
			vector3_91 += number440 * Vector3.down;
		}
		vector3_94 = Method05069().position + vector3_91 * Method05094();
		if (transform80 != null && vector3_100 != Vector3.zero)
		{
			Method00866().Move(transform80.TransformPoint(vector3_100) - transform97.position);
		}
		Method00866().Move(vector3_91 * Method05094());
		ray3.origin = Method05069().position + Vector3.up * Method00866().radius;
		Physics.SphereCast(ray3, Method00866().radius, out raycastHit3, MonoBehaviour403.float008 + MonoBehaviour403.float0001, -1749041173);
		flag342 = raycastHit3.collider != null;
		if (raycastHit3.transform == null && raycastHit4.transform != null)
		{
			if (transform80 != null && vector3_100 != Vector3.zero)
			{
				Method01262(transform80.position - vector3_101);
				transform80 = null;
			}
			if (number440 != MonoBehaviour403.float0)
			{
				Method00866().Move(number440 * Vector3.up * Method05094());
				vector3_94 += number440 * Vector3.up * Method05094();
				vector3_91 += number440 * Vector3.up;
			}
		}
	}

	[SpecialName]
	public Vector3 Method04440()
	{
		return raycastHit3.normal;
	}

	public Vector2 Method04441()
	{
		return vector2_24;
	}
}
