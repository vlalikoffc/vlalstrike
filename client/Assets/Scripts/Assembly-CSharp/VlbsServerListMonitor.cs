using System.Collections.Generic;
using UnityEngine;
using Vlbs.Protocol;

public sealed class VlbsServerListMonitor : MonoBehaviour
{
    private sealed class ServerState
    {
        public string Host;
        public int Port;
        public bool Available;
        public int Players;
        public int MaxPlayers;
        public int PingMs;
        public float UpdatedAt;
        public float NextProbeAt;
        public bool Pending;
    }

    private static VlbsServerListMonitor _instance;

    private readonly Dictionary<string, ServerState> _servers = new Dictionary<string, ServerState>();
    private VlbsClient _client;

    private static float IntervalSeconds
    {
        get { return VlbsConstants.RealtimeSyncIntervalMs / 1000f; }
    }

    private static float StaleSeconds
    {
        get { return VlbsConstants.RealtimeStaleTimeoutMs / 1000f; }
    }

    public static void Register(VlbsServerEntry entry)
    {
        if (entry == null || string.IsNullOrEmpty(entry.Host) || entry.Port < 1 || entry.Port > 65535)
        {
            return;
        }
        VlbsServerListMonitor monitor = EnsureExists();
        if (monitor._servers.ContainsKey(entry.Key))
        {
            return;
        }
        monitor._servers.Add(entry.Key, new ServerState
        {
            Host = entry.Host,
            Port = entry.Port,
            NextProbeAt = Time.unscaledTime
        });
    }

    public static void Unregister(string key)
    {
        if (_instance == null || string.IsNullOrEmpty(key))
        {
            return;
        }
        _instance._servers.Remove(key);
    }

    public static string PlayersText(VlbsServerEntry entry)
    {
        ServerState state = FindFresh(entry);
        if (state == null)
        {
            return VlbsServerListTexts.PlayersUnknown;
        }
        int limit = state.MaxPlayers > 0 ? state.MaxPlayers : VlbsConstants.DefaultMaxPlayers;
        return state.Players + "/" + limit;
    }

    public static string PingText(VlbsServerEntry entry)
    {
        ServerState state = FindFresh(entry);
        return state != null ? VlbsServerListTexts.FormatPing(state.PingMs) : VlbsServerListTexts.PingUnknown;
    }

    private static ServerState FindFresh(VlbsServerEntry entry)
    {
        if (_instance == null || entry == null)
        {
            return null;
        }
        ServerState state;
        if (!_instance._servers.TryGetValue(entry.Key, out state) || state == null || !state.Available)
        {
            return null;
        }
        if (state.UpdatedAt <= 0f || Time.unscaledTime - state.UpdatedAt > StaleSeconds)
        {
            return null;
        }
        return state;
    }

    private static VlbsServerListMonitor EnsureExists()
    {
        if (_instance != null)
        {
            return _instance;
        }
        GameObject host = new GameObject("VlbsServerListMonitor");
        _instance = host.AddComponent<VlbsServerListMonitor>();
        return _instance;
    }

    private void OnDestroy()
    {
        if (_instance == this)
        {
            _instance = null;
        }
    }

    private void Update()
    {
        if (_servers.Count == 0)
        {
            return;
        }
        if (_client == null)
        {
            _client = VlbsClient.EnsureExists();
        }
        float now = Time.unscaledTime;
        foreach (KeyValuePair<string, ServerState> pair in _servers)
        {
            ServerState state = pair.Value;
            if (state.Pending || now < state.NextProbeAt)
            {
                continue;
            }
            StartProbe(pair.Key, state, now);
        }
    }

    private void StartProbe(string key, ServerState state, float now)
    {
        state.Pending = true;
        state.NextProbeAt = now + IntervalSeconds;
        if (_client == null)
        {
            state.Pending = false;
            return;
        }
        string host = state.Host;
        int port = state.Port;
        _client.ProbeList(host, port, result => OnProbeResult(key, result));
    }

    private void OnProbeResult(string key, VlbsClient.VlbsServerProbeResult result)
    {
        ServerState state;
        if (_instance == null || !_instance._servers.TryGetValue(key, out state) || state == null)
        {
            return;
        }
        state.Pending = false;
        state.Available = result.Available;
        state.UpdatedAt = Time.unscaledTime;
        if (!result.Available)
        {
            state.Players = 0;
            state.MaxPlayers = 0;
            state.PingMs = 0;
            return;
        }
        state.Players = result.Players;
        state.MaxPlayers = result.MaxPlayers;
        state.PingMs = result.PingMs;
    }
}
