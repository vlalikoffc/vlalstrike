using System.Collections.Generic;
using UnityEngine;
using Vlbs.Protocol;

public sealed partial class VlbsServerFlow
{
    private sealed class ProbeInfo
    {
        public bool Available;
        public int Players;
        public int MaxPlayers;
    }

    private readonly Dictionary<string, ProbeInfo> _probes = new Dictionary<string, ProbeInfo>();
    private readonly HashSet<string> _noIcon = new HashSet<string>();

    public static string PlayersText(VlbsServerEntry entry)
    {
        if (entry == null || _instance == null)
        {
            return "\u2013/\u2013";
        }
        ProbeInfo info;
        if (!_instance._probes.TryGetValue(entry.Key, out info) || info == null || !info.Available)
        {
            return "\u2013/\u2013";
        }
        int limit = info.MaxPlayers > 0 ? info.MaxPlayers : VlbsConstants.DefaultMaxPlayers;
        return info.Players + "/" + limit;
    }

    public static Texture2D IconFor(VlbsServerEntry entry)
    {
        return VlbsServerIconCache.GetTexture(entry);
    }

    public static void RefreshProbes()
    {
        VlbsServerFlow flow = EnsureExists();
        List<VlbsServerEntry> servers = VlbsServerStore.Load();
        VlbsClient client = flow.Client();
        if (client == null)
        {
            return;
        }
        for (int i = 0; i < servers.Count; i++)
        {
            VlbsServerEntry entry = servers[i];
            string key = entry.Key;
            client.Probe(entry.Host, entry.Port, result => flow.OnProbeResult(key, result));
        }
    }

    private void RefreshList()
    {
        if (!_regionListMode)
        {
            return;
        }
        MonoBehaviour024 controller = FindServerListController();
        if (controller != null)
        {
            controller.ShowSavedServers();
        }
        else
        {
            RefreshProbes();
        }
    }

    private void RefreshCurrentRows()
    {
        if (!_regionListMode)
        {
            return;
        }
        MonoBehaviour024 controller = FindServerListController();
        if (controller != null)
        {
            controller.RefreshRows();
        }
    }

    private void RefreshCurrentPlayers()
    {
        if (!_regionListMode)
        {
            return;
        }
        MonoBehaviour024 controller = FindServerListController();
        if (controller != null)
        {
            controller.RefreshPlayers();
        }
    }

    private void OnProbeResult(string key, VlbsClient.VlbsServerProbeResult result)
    {
        _probes[key] = new ProbeInfo
        {
            Available = result.Available,
            Players = result.Players,
            MaxPlayers = result.MaxPlayers
        };
        RefreshCurrentPlayers();
    }

    private void RequestIconIfNeeded(VlbsServerEntry entry)
    {
        if (entry == null || _noIcon.Contains(entry.Key))
        {
            return;
        }
        if (VlbsServerIconCache.GetTexture(entry) != null)
        {
            return;
        }
        VlbsClient client = Client();
        if (client == null)
        {
            return;
        }
        string key = entry.Key;
        client.RequestIcon(
            data => OnIconSuccess(entry, data),
            error => _noIcon.Add(key));
    }

    private void OnIconSuccess(VlbsServerEntry entry, byte[] data)
    {
        if (entry == null)
        {
            return;
        }
        if (data == null || data.Length == 0)
        {
            _noIcon.Add(entry.Key);
            return;
        }
        if (VlbsServerIconCache.Store(entry, data) == null)
        {
            _noIcon.Add(entry.Key);
            return;
        }
        RefreshCurrentRows();
    }

    private static MonoBehaviour024 FindServerListController()
    {
        MonoBehaviour024[] controllers = Resources.FindObjectsOfTypeAll<MonoBehaviour024>();
        for (int i = 0; i < controllers.Length; i++)
        {
            MonoBehaviour024 controller = controllers[i];
            if (controller != null && controller.gameObject.scene.IsValid())
            {
                return controller;
            }
        }
        return null;
    }
}
