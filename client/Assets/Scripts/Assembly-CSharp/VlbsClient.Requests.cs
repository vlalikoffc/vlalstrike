using System;
using System.Collections.Generic;
using UnityEngine;
using Vlbs.Protocol;

public sealed partial class VlbsClient
{
    private enum RequestKind
    {
        Menu,
        Social,
        Chat
    }

    private sealed class PendingRequest
    {
        public RequestKind Kind;
        public Action<VlbsMenuResponse> Menu;
        public Action<VlbsClientError> Error;
        public float Deadline;
    }

    private const float RequestTimeout = 10f;

    private readonly Dictionary<ulong, PendingRequest> _pendingRequests = new Dictionary<ulong, PendingRequest>();
    private ulong _nextRequestId;

    private ulong NextRequestId()
    {
        if (_nextRequestId == 0)
        {
            byte[] bytes = new byte[8];
            NonceRandom.NextBytes(bytes);
            _nextRequestId = BitConverter.ToUInt64(bytes, 0);
        }
        _nextRequestId++;
        return _nextRequestId;
    }

    private bool RegisterPending(ulong requestId, RequestKind kind, Action<VlbsMenuResponse> menuCallback, Action<VlbsClientError> errorCallback)
    {
        if (_pendingRequests.ContainsKey(requestId))
        {
            return false;
        }
        PendingRequest request = new PendingRequest
        {
            Kind = kind,
            Menu = menuCallback,
            Error = errorCallback,
            Deadline = Time.time + RequestTimeout
        };
        _pendingRequests.Add(requestId, request);
        return true;
    }

    private PendingRequest TakePending(ulong requestId, RequestKind kind)
    {
        PendingRequest request;
        if (!_pendingRequests.TryGetValue(requestId, out request))
        {
            return null;
        }
        if (request.Kind != kind)
        {
            return null;
        }
        _pendingRequests.Remove(requestId);
        return request;
    }

    private void UpdatePending(float now)
    {
        if (_pendingRequests.Count == 0)
        {
            return;
        }
        List<ulong> expired = null;
        foreach (KeyValuePair<ulong, PendingRequest> pair in _pendingRequests)
        {
            if (now < pair.Value.Deadline)
            {
                continue;
            }
            if (expired == null)
            {
                expired = new List<ulong>();
            }
            expired.Add(pair.Key);
        }
        if (expired == null)
        {
            return;
        }
        for (int i = 0; i < expired.Count; i++)
        {
            PendingRequest request = TakePending(expired[i], _pendingRequests[expired[i]].Kind);
            if (request != null)
            {
                InvokeRequestError(request, VlbsClientError.Timeout);
            }
        }
    }

    private void FailAllPending(VlbsClientError reason)
    {
        if (_pendingRequests.Count == 0)
        {
            return;
        }
        List<PendingRequest> failed = new List<PendingRequest>(_pendingRequests.Values);
        _pendingRequests.Clear();
        for (int i = 0; i < failed.Count; i++)
        {
            InvokeRequestError(failed[i], reason);
        }
    }

    private static void InvokeRequestError(PendingRequest request, VlbsClientError error)
    {
        if (request == null || request.Error == null)
        {
            return;
        }
        try
        {
            request.Error(error);
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
        }
    }

    private static void InvokeMenuCallback(PendingRequest request, VlbsMenuResponse response)
    {
        if (request == null || request.Menu == null)
        {
            return;
        }
        try
        {
            request.Menu(response);
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
        }
    }
}
