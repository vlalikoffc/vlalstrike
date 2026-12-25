using UnityEngine;
using UnityEngine.Events;

public sealed class VlbsServerRowView : MonoBehaviour
{
    private const float PlayersX = 215f;
    private const float PingY = -15f;
    private const float EditX = 314f;
    private const float DeleteX = 362f;
    private const int ActionIconSize = 26;
    private const float ActionHitSize = 44f;
    private const float RefreshInterval = 0.25f;

    private MonoBehaviour057 _row;
    private VlbsServerEntry _entry;
    private MonoBehaviour419 _pingLabel;
    private Transform _editButton;
    private Transform _deleteButton;
    private Vector3 _originalPlayersPosition;
    private int _originalPlayersWidth;
    private int _originalPlayersHeight;
    private int _originalPlayersFontSize;
    private bool _built;
    private bool _layoutApplied;
    private float _nextRefreshAt;
    private string _lastPlayersText;
    private string _lastPingText;

    public void Bind(MonoBehaviour057 row, VlbsServerEntry entry)
    {
        if (_row != row)
        {
            UnregisterMonitor();
            _row = row;
        }
        if (_entry != null && (entry == null || _entry.Key != entry.Key))
        {
            UnregisterMonitor();
        }
        _entry = entry;
        _lastPlayersText = null;
        _lastPingText = null;
        if (_row == null || _entry == null)
        {
            RestoreOriginalLayout();
            return;
        }
        EnsureBuilt();
        ApplySavedLayout();
        if (isActiveAndEnabled)
        {
            VlbsServerListMonitor.Register(_entry);
        }
        Refresh();
    }

    public void Unbind()
    {
        UnregisterMonitor();
        _entry = null;
        _lastPlayersText = null;
        _lastPingText = null;
        RestoreOriginalLayout();
    }

    private void OnEnable()
    {
        if (_built && _entry != null)
        {
            ApplySavedLayout();
            VlbsServerListMonitor.Register(_entry);
            Refresh();
        }
    }

    private void OnDisable()
    {
        UnregisterMonitor();
    }

    private void OnDestroy()
    {
        UnregisterMonitor();
    }

    private void Update()
    {
        if (!_built || _entry == null || Time.unscaledTime < _nextRefreshAt)
        {
            return;
        }
        Refresh();
    }

    public void Refresh()
    {
        _nextRefreshAt = Time.unscaledTime + RefreshInterval;
        if (_entry == null || _row == null)
        {
            return;
        }
        if (_row.monoBehaviour419_56 != null)
        {
            string playersText = VlbsServerListMonitor.PlayersText(_entry);
            if (playersText != _lastPlayersText)
            {
                _lastPlayersText = playersText;
                _row.monoBehaviour419_56.Method03820(playersText);
            }
        }
        if (_pingLabel != null)
        {
            string pingText = VlbsServerListMonitor.PingText(_entry);
            if (pingText != _lastPingText)
            {
                _lastPingText = pingText;
                _pingLabel.Method03820(pingText);
            }
        }
    }

    private void UnregisterMonitor()
    {
        if (_entry != null)
        {
            VlbsServerListMonitor.Unregister(_entry.Key);
        }
    }

    private void EnsureBuilt()
    {
        if (_built)
        {
            return;
        }
        MonoBehaviour419 players = _row.monoBehaviour419_56;
        if (players != null)
        {
            _originalPlayersPosition = players.transform.localPosition;
            _originalPlayersWidth = players.NumberProp83;
            _originalPlayersHeight = players.NumberProp84;
            _originalPlayersFontSize = players.NumberProp145;
        }
        _pingLabel = CreatePingLabel();
        _editButton = CreateActionButton("EditServerButton", VlbsServerRowIcons.Edit,
            new Color(1f, 0.86f, 0.45f, 1f), EditX, OnEditClicked);
        _deleteButton = CreateActionButton("DeleteServerButton", VlbsServerRowIcons.Delete,
            new Color(1f, 0.42f, 0.42f, 1f), DeleteX, OnDeleteClicked);
        _built = true;
    }

    private MonoBehaviour419 CreatePingLabel()
    {
        if (_row.monoBehaviour419_54 == null)
        {
            return null;
        }
        GameObject labelObject = Instantiate(_row.monoBehaviour419_54.gameObject, transform);
        labelObject.name = "Ping";
        labelObject.transform.localPosition = new Vector3(PlayersX, PingY, -0.02f);
        labelObject.transform.localRotation = Quaternion.identity;
        labelObject.transform.localScale = Vector3.one;
        MonoBehaviour419 label = labelObject.GetComponent<MonoBehaviour419>();
        if (label == null)
        {
            Destroy(labelObject);
            return null;
        }
        SetLabelStyle(label, 12, 160, 14);
        label.Enum067Prop1 = Class232.Enum067.Center;
        label.Enum074Prop2 = MonoBehaviour301.Enum074.Center;
        label.ColorProp9 = new Color(0.82f, 0.88f, 0.98f, 1f);
        label.TextProp75 = VlbsServerListTexts.PingUnknown;
        return label;
    }

    private Transform CreateActionButton(string objectName, Texture2D texture, Color color,
        float x, UnityAction onClick)
    {
        MonoBehaviour250 template = MonoBehaviour057.FindIconTemplate();
        if (template == null)
        {
            return null;
        }
        GameObject clone = Instantiate(template.gameObject, transform);
        clone.name = objectName;
        clone.layer = gameObject.layer;
        clone.transform.localRotation = Quaternion.identity;
        clone.transform.localScale = Vector3.one;
        clone.transform.localPosition = new Vector3(x, 0f, -0.03f);
        RemoveComponent<MonoBehaviour121>(clone);
        RemoveComponent<MonoBehaviour108>(clone);
        MonoBehaviour250 view = clone.GetComponent<MonoBehaviour250>();
        if (view == null)
        {
            Destroy(clone);
            return null;
        }
        view.NumberProp83 = ActionIconSize;
        view.NumberProp84 = ActionIconSize;
        view.NumberProp85 = 4;
        view.Method02411(texture);
        view.ColorProp9 = color;
        BoxCollider collider = clone.GetComponent<BoxCollider>();
        if (collider == null)
        {
            collider = clone.AddComponent<BoxCollider>();
        }
        collider.center = Vector3.zero;
        collider.size = new Vector3(ActionHitSize, ActionHitSize, 0.1f);
        MonoBehaviour208 click = clone.GetComponent<MonoBehaviour208>();
        if (click == null)
        {
            click = clone.AddComponent<MonoBehaviour208>();
        }
        click.value37 = new UnityEvent();
        click.value37.AddListener(onClick);
        return clone.transform;
    }

    private void ApplySavedLayout()
    {
        if (_row == null)
        {
            return;
        }
        MonoBehaviour419 players = _row.monoBehaviour419_56;
        if (players != null && !_layoutApplied)
        {
            players.transform.localPosition = new Vector3(PlayersX, 0f, _originalPlayersPosition.z);
            SetLabelStyle(players, _originalPlayersFontSize, 140, _originalPlayersHeight);
        }
        SetActive(_pingLabel != null ? _pingLabel.gameObject : null, true);
        SetActive(_editButton != null ? _editButton.gameObject : null, true);
        SetActive(_deleteButton != null ? _deleteButton.gameObject : null, true);
        _layoutApplied = true;
    }

    private void RestoreOriginalLayout()
    {
        if (_layoutApplied && _row != null && _row.monoBehaviour419_56 != null)
        {
            MonoBehaviour419 players = _row.monoBehaviour419_56;
            players.transform.localPosition = _originalPlayersPosition;
            SetLabelStyle(players, _originalPlayersFontSize, _originalPlayersWidth, _originalPlayersHeight);
        }
        SetActive(_pingLabel != null ? _pingLabel.gameObject : null, false);
        SetActive(_editButton != null ? _editButton.gameObject : null, false);
        SetActive(_deleteButton != null ? _deleteButton.gameObject : null, false);
        _layoutApplied = false;
    }

    private static void SetActive(GameObject target, bool active)
    {
        if (target != null && target.activeSelf != active)
        {
            target.SetActive(active);
        }
    }

    private static void SetLabelStyle(MonoBehaviour419 label, int fontSize, int width, int height)
    {
        label.NumberProp145 = fontSize;
        label.NumberProp83 = width;
        label.NumberProp84 = height;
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

    private void OnEditClicked()
    {
        if (_entry != null)
        {
            AddServerPanel.ShowEdit(_entry);
        }
    }

    private void OnDeleteClicked()
    {
        if (_entry == null)
        {
            return;
        }
        string serverName = string.IsNullOrEmpty(_entry.Name) ? _entry.Key : _entry.Name;
        ServerConfirmPanel.Show(
            VlbsServerListTexts.DeleteTitle,
            VlbsServerListTexts.DeleteMessage(serverName),
            VlbsServerListTexts.DeleteConfirm,
            DeleteEntry);
    }

    private void DeleteEntry()
    {
        if (_entry == null)
        {
            return;
        }
        VlbsServerEntry entry = _entry;
        VlbsServerStore.Delete(entry);
        VlbsServerFlow.OnServerAdded();
    }
}
