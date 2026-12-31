using UnityEngine;

public class MonoBehaviour318 : MonoBehaviour
{
	private bool flag445;

	private Camera camera21;

	private float number669;

	private static MonoBehaviour318 monoBehaviour318_1;

	private void Method05666()
	{
		if (flag445)
		{
			GL.SetRevertBackfacing(false);
		}
	}

	private void OnPreRender()
	{
		if (flag445)
		{
			GL.SetRevertBackfacing(true);
		}
	}

	[ContextMenu("Flip")]
	public static void Method05667(bool flag1190)
	{
		if (!(monoBehaviour318_1 == null) && monoBehaviour318_1.gameObject.activeSelf && monoBehaviour318_1.flag445 != flag1190)
		{
			monoBehaviour318_1.flag445 = flag1190;
			if (!monoBehaviour318_1.flag445)
			{
				monoBehaviour318_1.camera21.ResetProjectionMatrix();
				GL.SetRevertBackfacing(false);
			}
			else
			{
				monoBehaviour318_1.camera21.projectionMatrix = monoBehaviour318_1.camera21.projectionMatrix * Matrix4x4.Scale(new Vector3(-1f, 1f, 1f));
			}
		}
	}

	private void Start()
	{
		monoBehaviour318_1 = this;
		camera21 = (Camera)base.GetComponent<Camera>();
		number669 = 60f;
		flag445 = VlbsPrefs.Method00699("weapon_left_hand", false);
		if (flag445)
		{
			camera21.projectionMatrix *= Matrix4x4.Scale(new Vector3(-1f, 1f, 1f));
		}
	}

	public static void Method05668(bool flag1191)
	{
		if (!(monoBehaviour318_1 == null) && monoBehaviour318_1.gameObject.activeSelf && monoBehaviour318_1.flag445 != flag1191)
		{
			monoBehaviour318_1.flag445 = flag1191;
			if (!monoBehaviour318_1.flag445)
			{
				monoBehaviour318_1.camera21.ResetProjectionMatrix();
				GL.SetRevertBackfacing(true);
			}
			else
			{
				monoBehaviour318_1.camera21.projectionMatrix = monoBehaviour318_1.camera21.projectionMatrix * Matrix4x4.Scale(new Vector3(1996f, 1577f, 1309f));
			}
		}
	}

	private void Method00460()
	{
		if (camera21.fieldOfView != number669 && flag445)
		{
			number669 = camera21.fieldOfView;
			camera21.ResetProjectionMatrix();
			GL.SetRevertBackfacing(true);
			camera21.projectionMatrix *= Matrix4x4.Scale(new Vector3(1508f, 993f, 974f));
		}
	}

	private void Update()
	{
		if (camera21.fieldOfView != number669 && flag445)
		{
			number669 = camera21.fieldOfView;
			camera21.ResetProjectionMatrix();
			GL.SetRevertBackfacing(false);
			camera21.projectionMatrix *= Matrix4x4.Scale(new Vector3(-1f, 1f, 1f));
		}
	}

	private void Method05669()
	{
		if (flag445)
		{
			GL.SetRevertBackfacing(false);
		}
	}

	private void OnPostRender()
	{
		if (flag445)
		{
			GL.SetRevertBackfacing(false);
		}
	}

	private void Method05670()
	{
		if (flag445)
		{
			GL.SetRevertBackfacing(true);
		}
	}
}
