using System;
using LiteNetLib;
using UnityEngine;
using Vlbs.Protocol;

public sealed partial class VlbsClient
{
    private bool _authenticated;
    private ulong _revision;

    public bool IsReady
    {
        get { return _state == ClientState.Ready && _authenticated && _peer != null; }
    }

    internal bool SendMenuRequest(byte action, int itemId, int subItemId, int slot, int extra, byte kind, string text,
        Action<VlbsMenuResponse> onResponse, Action<VlbsClientError> onError)
    {
        if (!IsReady || _peer == null || _net == null)
        {
            return false;
        }
        ulong requestId = NextRequestId();
        if (!RegisterPending(requestId, RequestKind.Menu, onResponse, onError))
        {
            return false;
        }
        VlbsMenuRequest request = new VlbsMenuRequest
        {
            RequestId = requestId,
            Action = action,
            ItemId = itemId,
            SubItemId = subItemId,
            Slot = slot,
            Extra = extra,
            Kind = kind,
            Text = text ?? string.Empty
        };
        byte[] datagram = VlbsMessageCodec.EncodeDatagram(
            VlbsPacketType.MenuRequest,
            request,
            _sessionId,
            ++_sequence);
        _peer.Send(datagram, 0, DeliveryMethod.ReliableOrdered);
        return true;
    }

    private void HandleMenuResponse(VlbsMenuResponse response)
    {
        PendingRequest pending = TakePending(response.RequestId, RequestKind.Menu);
        if (pending == null)
        {
            return;
        }
        if (response.Ok)
        {
            ApplyProfile(response.Profile);
        }
        InvokeMenuCallback(pending, response);
    }

    private void HandleProfileSync(VlbsProfileSync sync)
    {
        if (sync == null || sync.Profile == null)
        {
            return;
        }
        if (sync.Profile.Revision < _revision)
        {
            return;
        }
        ApplyProfile(sync.Profile);
        MonoBehaviour005.Method00376("AccountUpdate");
    }

    private void ApplyProfile(VlbsProfile profile)
    {
        if (profile == null)
        {
            return;
        }
        if (profile.Revision < _revision)
        {
            return;
        }
        _revision = profile.Revision;
        ApplyIdentity(profile);
        VlbsAccountMapper.Apply(profile);
    }

    private void ApplyIdentity(VlbsProfile profile)
    {
        if (profile == null)
        {
            return;
        }
        AccountId = profile.AccountId;
        DisplayName = profile.DisplayName ?? string.Empty;
    }
}
