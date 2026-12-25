using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using UnityEngine;
using Vlbs.Protocol;

public sealed partial class VlbsClient
{
    public struct VlbsServerProbeResult
    {
        public bool Available;
        public int Players;
        public int MaxPlayers;
        public int PingMs;
    }

    private sealed class ProbeState
    {
        public string Key;
        public ulong Nonce;
        public IPEndPoint EndPoint;
        public Action<VlbsServerProbeResult> Callback;
        public float NextSendTime;
        public float Deadline;
        public float LastSendTime;
        public int AttemptsSent;
    }

    private const int ProbeMaxAttempts = 3;
    private const float ProbeRetryInterval = 0.8f;
    private const float ProbeTimeout = 2.5f;
    private const string FlowProbeChannel = "flow";
    private const string ListProbeChannel = "list";

    private readonly Dictionary<string, ProbeState> _probes = new Dictionary<string, ProbeState>();

    public void Probe(string host, int port, Action<VlbsServerProbeResult> callback)
    {
        ProbeInternal(FlowProbeChannel, host, port, callback);
    }

    public void ProbeList(string host, int port, Action<VlbsServerProbeResult> callback)
    {
        ProbeInternal(ListProbeChannel, host, port, callback);
    }

    private void ProbeInternal(string channel, string host, int port, Action<VlbsServerProbeResult> callback)
    {
        IPAddress address;
        if (_net == null || _startFailed || port < 1 || port > 65535
            || string.IsNullOrEmpty(host)
            || !IPAddress.TryParse(host, out address)
            || address.AddressFamily != AddressFamily.InterNetwork)
        {
            InvokeProbe(callback, new VlbsServerProbeResult());
            return;
        }
        string key = channel + "|" + host + ":" + port;
        ProbeState state;
        if (!_probes.TryGetValue(key, out state))
        {
            state = new ProbeState
            {
                Key = key,
                Nonce = NextNonce(),
                EndPoint = new IPEndPoint(address, port),
                Deadline = Time.unscaledTime + ProbeTimeout
            };
            _probes.Add(key, state);
        }
        state.Callback = callback;
        if (state.AttemptsSent == 0 && Time.unscaledTime >= state.NextSendTime)
        {
            SendProbe(state);
        }
    }

    private void SendProbe(ProbeState state)
    {
        state.AttemptsSent++;
        state.Nonce = NextNonce();
        state.LastSendTime = Time.unscaledTime;
        state.NextSendTime = state.LastSendTime + ProbeRetryInterval;
        VlbsDiscover discover = new VlbsDiscover { Nonce = state.Nonce };
        byte[] datagram = VlbsMessageCodec.EncodeDatagram(VlbsPacketType.Discover, discover);
        _net.SendUnconnectedMessage(datagram, state.EndPoint);
    }

    private void UpdateProbes()
    {
        if (_probes.Count == 0)
        {
            return;
        }
        float now = Time.unscaledTime;
        List<ProbeState> expired = null;
        foreach (KeyValuePair<string, ProbeState> pair in _probes)
        {
            ProbeState state = pair.Value;
            if (now >= state.Deadline)
            {
                if (expired == null)
                {
                    expired = new List<ProbeState>();
                }
                expired.Add(state);
                continue;
            }
            if (state.AttemptsSent < ProbeMaxAttempts && now >= state.NextSendTime)
            {
                SendProbe(state);
            }
        }
        if (expired == null)
        {
            return;
        }
        for (int i = 0; i < expired.Count; i++)
        {
            ProbeState state = expired[i];
            _probes.Remove(state.Key);
            InvokeProbe(state.Callback, new VlbsServerProbeResult());
        }
    }

    private void HandleUnconnectedPacket(IPEndPoint remoteEndPoint, VlbsPacket packet)
    {
        if (packet.Type != VlbsPacketType.ServerInfo || _probes.Count == 0)
        {
            return;
        }
        VlbsServerInfo info;
        try
        {
            info = VlbsMessages.ParseServerInfo(packet.Payload);
        }
        catch (VlbsProtocolException)
        {
            return;
        }
        ProbeState matched = null;
        foreach (KeyValuePair<string, ProbeState> pair in _probes)
        {
            ProbeState state = pair.Value;
            if (state.Nonce == info.Nonce && state.EndPoint.Equals(remoteEndPoint))
            {
                matched = state;
                break;
            }
        }
        if (matched == null)
        {
            return;
        }
        _probes.Remove(matched.Key);
        VlbsServerProbeResult result = new VlbsServerProbeResult();
        if (info.ProtocolVersion == VlbsConstants.ProtocolVersion)
        {
            result.Available = true;
            result.Players = info.Players;
            result.MaxPlayers = info.MaxPlayers;
            result.PingMs = Mathf.Max(0, Mathf.RoundToInt((Time.unscaledTime - matched.LastSendTime) * 1000f));
        }
        InvokeProbe(matched.Callback, result);
    }

    private static void InvokeProbe(Action<VlbsServerProbeResult> callback, VlbsServerProbeResult result)
    {
        if (callback == null)
        {
            return;
        }
        try
        {
            callback(result);
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
        }
    }
}
