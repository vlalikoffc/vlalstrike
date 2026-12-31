using UnityEngine;
using Vlbs.Protocol;

public sealed partial class VlbsServerFlow : MonoBehaviour
{
    private static VlbsServerFlow _instance;

    private VlbsClient _client;
    private int _attempt;
    private VlbsServerEntry _selected;
    private bool _connecting;
    private bool _authenticating;
    private bool _connected;
    private bool _regionListMode;

    public static bool IsRegionListMode
    {
        get { return _instance != null && _instance._regionListMode; }
    }

    public static bool BlocksLeavingServerList
    {
        get { return _instance != null && _instance._regionListMode && !_instance._connected; }
    }

    public static bool BlocksExit
    {
        get { return _instance == null || (_instance._regionListMode && !_instance._connected); }
    }

    private static VlbsServerFlow EnsureExists()
    {
        if (_instance != null)
        {
            return _instance;
        }
        GameObject host = new GameObject("VlbsServerFlow");
        DontDestroyOnLoad(host);
        _instance = host.AddComponent<VlbsServerFlow>();
        return _instance;
    }

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        DontDestroyOnLoad(gameObject);
        _client = VlbsClient.EnsureExists();
        _client.ConnectionLost += HandleConnectionLost;
    }

    private void OnDestroy()
    {
        if (_client != null)
        {
            _client.ConnectionLost -= HandleConnectionLost;
        }
        if (_instance == this)
        {
            _instance = null;
        }
    }

    private void Update()
    {
        if (!_connecting || _selected == null)
        {
            return;
        }
        VlbsClient client = Client();
        if (client == null || !client.IsConnected)
        {
            return;
        }
        _connecting = false;
        _authenticating = true;
        MonoBehaviour003.Method00330(false, string.Empty);
        AuthPanel.Show(_selected, _attempt);
    }

    public static void OnMenuSceneStart()
    {
        VlbsServerFlow flow = EnsureExists();
        flow.ResetState();
        flow._regionListMode = true;
        VlbsClient client = flow.Client();
        if (client != null)
        {
            client.Disconnect();
        }
        AuthPanel.Hide();
        AddServerPanel.Hide();
        MonoBehaviour003.Method00330(false, string.Empty);
        MonoBehaviour013.Method00549("ServerList", false);
        flow.RefreshList();
    }

    public static void OpenServerList()
    {
        VlbsServerFlow flow = EnsureExists();
        flow._regionListMode = true;
        MonoBehaviour013.Method00549("ServerList", false);
        flow.RefreshList();
    }

    public static void OpenAddServer()
    {
        EnsureExists();
        AddServerPanel.Show();
    }

    public static void OnServerAdded()
    {
        VlbsServerFlow flow = EnsureExists();
        flow._regionListMode = true;
        flow.RefreshList();
    }

    public static void OnCommunityOpened()
    {
        if (_instance != null)
        {
            _instance._regionListMode = false;
        }
    }

    public static void OnOfficialOpened()
    {
        if (_instance != null)
        {
            _instance._regionListMode = false;
        }
    }

    public static void OnCreateOpened()
    {
        if (_instance != null)
        {
            _instance._regionListMode = false;
        }
    }

    public static void SelectServer(VlbsServerEntry entry)
    {
        if (entry == null)
        {
            return;
        }
        VlbsServerFlow flow = EnsureExists();
        flow._regionListMode = true;
        if (flow._connecting || flow._authenticating)
        {
            return;
        }
        if (flow._connected && flow._selected != null && flow._selected.Key == entry.Key)
        {
            return;
        }
        flow._attempt++;
        flow._selected = entry;
        flow._connected = false;
        flow._connecting = true;
        flow._authenticating = false;
        AuthPanel.Hide();
        AddServerPanel.Hide();
        VlbsClient client = flow.Client();
        if (client == null)
        {
            flow.DoReturnToList();
            return;
        }
        client.Disconnect();
        if (!client.ConnectDirect(entry.Host, entry.Port))
        {
            flow.DoReturnToList();
            return;
        }
        MonoBehaviour003.Method00330(true, VlbsLocalization.Get("server_connecting"));
    }

    public static bool IsCurrentAttempt(int attempt)
    {
        return _instance != null && _instance._attempt == attempt && _instance._selected != null;
    }

    public static void CompleteAuthentication(VlbsServerEntry entry, int attempt, VlbsAuthResult result)
    {
        VlbsServerFlow flow = _instance;
        if (flow == null || entry == null || result == null || result.Profile == null)
        {
            return;
        }
        if (attempt != flow._attempt || !flow._authenticating || flow._selected == null
            || flow._selected.Key != entry.Key)
        {
            return;
        }
        flow._authenticating = false;
        flow._connected = true;
        VlbsAccountMapper.Apply(result.Profile);
        MonoBehaviour005.Method00376("AccountConnected");
        MonoBehaviour005.Method00376("AccountUpdate");
        VlbsSocialGateway.RefreshAll();
        if (!Class033.Method01140(string.Empty))
        {
            Debug.LogError("[VLBS] Room attach failed after authentication");
        }
        MonoBehaviour096.Method00006();
        AuthPanel.Hide();
        AddServerPanel.Hide();
        MonoBehaviour003.Method00330(false, string.Empty);
        MonoBehaviour003.Method00331("Menu");
        flow.RequestIconIfNeeded(entry);
        flow.RefreshCurrentRows();
        flow.RefreshCurrentPlayers();
    }

    public static void OnAuthNetworkError(int attempt, VlbsClientError error)
    {
        VlbsServerFlow flow = _instance;
        if (flow == null || attempt != flow._attempt)
        {
            return;
        }
        flow.DoReturnToList();
    }

    private void ResetState()
    {
        _attempt++;
        _selected = null;
        _connecting = false;
        _authenticating = false;
        _connected = false;
        _probes.Clear();
    }

    private VlbsClient Client()
    {
        if (_client == null)
        {
            _client = VlbsClient.EnsureExists();
            _client.ConnectionLost += HandleConnectionLost;
        }
        return _client;
    }

    private void HandleConnectionLost(VlbsClientError error)
    {
        if (_selected == null && !_connecting && !_authenticating && !_connected)
        {
            return;
        }
        DoReturnToList();
    }

    private void DoReturnToList()
    {
        if (_selected == null && !_connecting && !_authenticating && !_connected)
        {
            return;
        }
        _attempt++;
        _selected = null;
        _connecting = false;
        _authenticating = false;
        _connected = false;
        AuthPanel.Hide();
        AddServerPanel.Hide();
        MonoBehaviour003.Method00330(false, string.Empty);
        VlbsClient client = Client();
        if (client != null)
        {
            client.Disconnect();
        }
        MonoBehaviour067.Method00549(VlbsLocalization.Get("server_disconnected"), 3f);
        _regionListMode = true;
        MonoBehaviour013.Method00549("ServerList", false);
        RefreshList();
    }
}
