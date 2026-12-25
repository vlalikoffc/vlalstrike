using System;
using UnityEngine;

public class MonoBehaviour057 : MonoBehaviour
{
	public MonoBehaviour419 monoBehaviour419_54;

	public MonoBehaviour419 monoBehaviour419_55;

	public MonoBehaviour419 monoBehaviour419_56;

	public GameObject gameObject34;

	public MonoBehaviour183 monoBehaviour183_11;

	private Class329 class329_1;

	public void Method01735(Class329 class329_16)
	{
		ClearSavedBinding();
		class329_1 = class329_16;
		monoBehaviour419_54.Method03820(class329_16.Method00771());
		if (class329_16.Method05811() == (GameMode)(-47))
		{
			monoBehaviour419_55.Method03820(Class214.Method00607(class329_16.Method05811().ToString(), false) + "XPQIBqQQhY4iE5d9PZ5A" + MonoBehaviour096.Method02527(class329_16.Method05813()) + "SuMOOqI=");
		}
		else if (class329_16.Method05819() != 0)
		{
			monoBehaviour419_55.Method03820(Class214.Method00607(class329_16.Method05811().ToString(), false) + "<b>Obscured types:</b>\n<color=\"#75C4EB\">" + class329_16.Method05497());
		}
		else
		{
			monoBehaviour419_55.Method03820(Class214.Method00607(class329_16.Method05811().ToString()) + "NameID_" + class329_16.Method05497());
		}
		UISpriteData uISpriteData = monoBehaviour183_11.Method00439(class329_16.Method05497());
		if (uISpriteData == null)
		{
			monoBehaviour183_11.Method03622("XfQPeqIDl8AsLY1/I8s=");
		}
		else
		{
			monoBehaviour183_11.Method03622(uISpriteData.name);
		}
		monoBehaviour419_56.Method03820(class329_16.Method00798() + "create" + class329_16.Method00777());
		if (string.IsNullOrEmpty(class329_16.Method05817()))
		{
			gameObject34.SetActive(true);
		}
		else
		{
			gameObject34.SetActive(false);
		}
	}

	private void OnDisable()
	{
		MonoBehaviour319.delegate071_1 = (MonoBehaviour319.Delegate071)Delegate.Remove(MonoBehaviour319.delegate071_1, new MonoBehaviour319.Delegate071(Method00728));
	}

	private void OnEnable()
	{
		MonoBehaviour319.delegate071_1 = (MonoBehaviour319.Delegate071)Delegate.Combine(MonoBehaviour319.delegate071_1, new MonoBehaviour319.Delegate071(Method00728));
	}

	private void Method00585()
	{
		MonoBehaviour319.delegate071_1 = (MonoBehaviour319.Delegate071)Delegate.Combine(MonoBehaviour319.delegate071_1, new MonoBehaviour319.Delegate071(Method00728));
	}

	private void Method00723()
	{
		MonoBehaviour319.delegate071_1 = (MonoBehaviour319.Delegate071)Delegate.Remove(MonoBehaviour319.delegate071_1, new MonoBehaviour319.Delegate071(Method00728));
	}

	private void Method00930()
	{
		MonoBehaviour319.delegate071_1 = (MonoBehaviour319.Delegate071)Delegate.Combine(MonoBehaviour319.delegate071_1, new MonoBehaviour319.Delegate071(Method00728));
	}

	private void Method00728(GameObject gameObject178)
	{
		if (gameObject178 != base.gameObject)
		{
			return;
		}
		if (Entry != null)
		{
			VlbsServerFlow.SelectServer(Entry);
			return;
		}
		Class324.class329_3 = class329_1;
		Class324.callback181 = Method01737;
		Class324.Method06236();
	}

	public void Method01685(Class329 class329_17)
	{
		ClearSavedBinding();
		class329_1 = class329_17;
		monoBehaviour419_54.Method03820(class329_17.Method00771());
		if (class329_17.Method05811() == GameMode.Only)
		{
			monoBehaviour419_55.Method03820(Class214.Method00607(class329_17.Method05811().ToString()) + " (" + MonoBehaviour096.Method02527(class329_17.Method05813()) + ")");
		}
		else if (class329_17.Method05819() != 0)
		{
			monoBehaviour419_55.Method03820(Class214.Method00607(class329_17.Method05811().ToString()) + " | Custom Map | " + class329_17.Method05497());
		}
		else
		{
			monoBehaviour419_55.Method03820(Class214.Method00607(class329_17.Method05811().ToString()) + " | " + class329_17.Method05497());
		}
		UISpriteData uISpriteData = monoBehaviour183_11.Method00439(class329_17.Method05497());
		if (uISpriteData == null)
		{
			monoBehaviour183_11.Method03622("CustomMap");
		}
		else
		{
			monoBehaviour183_11.Method03622(uISpriteData.name);
		}
		monoBehaviour419_56.Method03820(class329_17.Method00798() + "/" + class329_17.Method00777());
		if (string.IsNullOrEmpty(class329_17.Method05817()))
		{
			gameObject34.SetActive(false);
		}
		else
		{
			gameObject34.SetActive(true);
		}
	}

	public void Method01736(Class329 class329_18)
	{
		ClearSavedBinding();
		class329_1 = class329_18;
		monoBehaviour419_54.Method03820(class329_18.Method00771());
		if (class329_18.Method05811() == (GameMode)80)
		{
			monoBehaviour419_55.Method03820(Class214.Method00607(class329_18.Method05811().ToString(), false) + "Menu" + MonoBehaviour096.Method02527(class329_18.Method05813()) + "Lerp");
		}
		else if (class329_18.Method05819() != 0)
		{
			monoBehaviour419_55.Method03820(Class214.Method00607(class329_18.Method05811().ToString(), false) + "UnityEngine." + class329_18.Method05497());
		}
		else
		{
			monoBehaviour419_55.Method03820(Class214.Method00607(class329_18.Method05811().ToString(), false) + "c# exception:" + class329_18.Method05497());
		}
		UISpriteData uISpriteData = monoBehaviour183_11.Method00439(class329_18.Method05497());
		if (uISpriteData == null)
		{
			monoBehaviour183_11.Method03622("ToString");
		}
		else
		{
			monoBehaviour183_11.Method03622(uISpriteData.name);
		}
		monoBehaviour419_56.Method03820(class329_18.Method00798() + "CheckPlayers" + class329_18.Method00777());
		if (string.IsNullOrEmpty(class329_18.Method05817()))
		{
			gameObject34.SetActive(true);
		}
		else
		{
			gameObject34.SetActive(true);
		}
	}

	private void Method01737()
	{
		MonoBehaviour003.Method00331("ServerList", false);
	}

	private static MonoBehaviour250 _iconTemplate;

	private MonoBehaviour250 _iconView;
	private GameObject _iconObject;
	private VlbsServerRowView _savedView;

	public VlbsServerEntry Entry { get; private set; }

	public void Bind(VlbsServerEntry entry, string playersText, Texture2D icon)
	{
		Entry = entry;
		if (monoBehaviour419_54 != null)
		{
			monoBehaviour419_54.Method03820(entry != null ? (entry.Name ?? string.Empty) : string.Empty);
		}
		if (monoBehaviour419_55 != null)
		{
			monoBehaviour419_55.Method03820(entry != null ? entry.Host + ":" + entry.Port : string.Empty);
		}
		if (gameObject34 != null)
		{
			gameObject34.SetActive(false);
		}
		ApplyIcon(icon);
		if (Entry != null)
		{
			if (_savedView == null)
			{
				_savedView = GetComponent<VlbsServerRowView>();
				if (_savedView == null)
				{
					_savedView = gameObject.AddComponent<VlbsServerRowView>();
				}
			}
			_savedView.Bind(this, Entry);
		}
		else if (_savedView != null)
		{
			_savedView.Unbind();
		}
		SetPlayers(playersText);
	}

	public void SetPlayers(string playersText)
	{
		if (Entry != null)
		{
			if (_savedView != null)
			{
				_savedView.Refresh();
			}
			return;
		}
		if (monoBehaviour419_56 != null)
		{
			monoBehaviour419_56.Method03820(playersText ?? string.Empty);
		}
	}

	private void ClearSavedBinding()
	{
		if (_savedView != null)
		{
			_savedView.Unbind();
		}
		Entry = null;
		if (_iconObject != null)
		{
			_iconObject.SetActive(false);
		}
		if (monoBehaviour183_11 != null)
		{
			monoBehaviour183_11.gameObject.SetActive(true);
		}
	}

	private void ApplyIcon(Texture2D icon)
	{
		if (icon == null)
		{
			HideCustomIcon();
			return;
		}
		MonoBehaviour250 view = EnsureIconView();
		if (view == null)
		{
			HideCustomIcon();
			return;
		}
		view.Method02411(icon);
		if (_iconObject != null)
		{
			_iconObject.SetActive(true);
		}
		if (monoBehaviour183_11 != null)
		{
			monoBehaviour183_11.gameObject.SetActive(false);
		}
	}

	private void HideCustomIcon()
	{
		if (_iconObject != null)
		{
			_iconObject.SetActive(false);
		}
		if (monoBehaviour183_11 != null)
		{
			monoBehaviour183_11.gameObject.SetActive(true);
		}
	}

	private MonoBehaviour250 EnsureIconView()
	{
		if (_iconObject != null)
		{
			return _iconView;
		}
		MonoBehaviour250 template = FindIconTemplate();
		if (template == null)
		{
			return null;
		}
		GameObject clone = Instantiate(template.gameObject, transform);
		clone.name = "ServerIcon";
		clone.layer = gameObject.layer;
		clone.transform.localRotation = Quaternion.identity;
		clone.transform.localScale = Vector3.one;
		clone.transform.localPosition = monoBehaviour183_11 != null
			? monoBehaviour183_11.transform.localPosition
			: Vector3.zero;
		RemoveComponent<MonoBehaviour121>(clone);
		RemoveComponent<MonoBehaviour108>(clone);
		_iconView = clone.GetComponent<MonoBehaviour250>();
		if (_iconView == null)
		{
			Destroy(clone);
			return null;
		}
		_iconView.NumberProp83 = 60;
		_iconView.NumberProp84 = 36;
		_iconView.Method05455(0);
		_iconObject = clone;
		return _iconView;
	}

	internal static MonoBehaviour250 FindIconTemplate()
	{
		if (_iconTemplate != null)
		{
			return _iconTemplate;
		}
		MonoBehaviour250[] icons = Resources.FindObjectsOfTypeAll<MonoBehaviour250>();
		for (int i = 0; i < icons.Length; i++)
		{
			MonoBehaviour250 icon = icons[i];
			if (icon == null || !icon.gameObject.scene.IsValid() || icon.name != "Icon")
			{
				continue;
			}
			Transform parent = icon.transform.parent;
			if (parent != null && parent.name == "Refresh")
			{
				_iconTemplate = icon;
				return icon;
			}
		}
		return null;
	}

	private static void RemoveComponent<T>(GameObject target) where T : Behaviour
	{
		T component = target.GetComponent<T>();
		if (component == null)
		{
			return;
		}
		component.enabled = false;
		Destroy(component);
	}
}
