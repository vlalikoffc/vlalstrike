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
        Chat,
        ChatHistory,
        Rooms
    }

    private sealed class PendingRequest
    {
        public RequestKind Kind;
        public Action<VlbsMenuResponse> Menu;
        public Action<VlbsSocialResponse> Social;
        public Action<VlbsChatResult> Chat;
        public Action<VlbsChatHistoryResult> ChatHistory;
        public Action<VlbsRoomResponse> Rooms;
        public Action<VlbsClientError> Error;
        public float Deadline;
    }

    private const float RequestTimeout = 10f;

    private readonly Dictionary<ulong, PendingRequest> _pendingRequests = new Dictionary<ulong, PendingRequest>();
    private PendingRequest _pendingChatHistory;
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

    private bool RegisterPending(ulong requestId, PendingRequest request)
    {
        if (request == null || _pendingRequests.ContainsKey(requestId))
        {
            return false;
        }
        request.Deadline = Time.time + RequestTimeout;
        _pendingRequests.Add(requestId, request);
        return true;
    }

    private bool RegisterPending(ulong requestId, RequestKind kind, Action<VlbsMenuResponse> menuCallback, Action<VlbsClientError> errorCallback)
    {
        return RegisterPending(requestId, new PendingRequest
        {
            Kind = kind,
            Menu = menuCallback,
            Error = errorCallback
        });
    }

    private bool RegisterPending(ulong requestId, RequestKind kind, Action<VlbsSocialResponse> socialCallback, Action<VlbsClientError> errorCallback)
    {
        return RegisterPending(requestId, new PendingRequest
        {
            Kind = kind,
            Social = socialCallback,
            Error = errorCallback
        });
    }

    private bool RegisterPending(ulong requestId, RequestKind kind, Action<VlbsChatResult> chatCallback, Action<VlbsClientError> errorCallback)
    {
        return RegisterPending(requestId, new PendingRequest
        {
            Kind = kind,
            Chat = chatCallback,
            Error = errorCallback
        });
    }

    private bool RegisterPending(ulong requestId, RequestKind kind, Action<VlbsRoomResponse> roomCallback, Action<VlbsClientError> errorCallback)
    {
        return RegisterPending(requestId, new PendingRequest
        {
            Kind = kind,
            Rooms = roomCallback,
            Error = errorCallback
        });
    }

    private bool RegisterChatHistoryPending(Action<VlbsChatHistoryResult> historyCallback, Action<VlbsClientError> errorCallback)
    {
        if (_pendingChatHistory != null)
        {
            return false;
        }
        _pendingChatHistory = new PendingRequest
        {
            Kind = RequestKind.ChatHistory,
            ChatHistory = historyCallback,
            Error = errorCallback,
            Deadline = Time.time + RequestTimeout
        };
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

    private PendingRequest TakeChatHistoryPending()
    {
        PendingRequest request = _pendingChatHistory;
        if (request == null || request.Kind != RequestKind.ChatHistory)
        {
            return null;
        }
        _pendingChatHistory = null;
        return request;
    }

    private void UpdatePending(float now)
    {
        if (_pendingRequests.Count > 0)
        {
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
            if (expired != null)
            {
                for (int i = 0; i < expired.Count; i++)
                {
                    PendingRequest request = TakePending(expired[i], _pendingRequests[expired[i]].Kind);
                    if (request != null)
                    {
                        InvokeRequestError(request, VlbsClientError.Timeout);
                    }
                }
            }
        }
        if (_pendingChatHistory != null && now >= _pendingChatHistory.Deadline)
        {
            PendingRequest expiredHistory = TakeChatHistoryPending();
            InvokeRequestError(expiredHistory, VlbsClientError.Timeout);
        }
    }

    private void FailAllPending(VlbsClientError reason)
    {
        if (_pendingRequests.Count > 0)
        {
            List<PendingRequest> failed = new List<PendingRequest>(_pendingRequests.Values);
            _pendingRequests.Clear();
            for (int i = 0; i < failed.Count; i++)
            {
                InvokeRequestError(failed[i], reason);
            }
        }
        PendingRequest pendingHistory = TakeChatHistoryPending();
        InvokeRequestError(pendingHistory, reason);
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

    private static void InvokePendingCallback<T>(Action<T> callback, T value)
    {
        if (callback == null)
        {
            return;
        }
        try
        {
            callback(value);
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
        }
    }

    private static void InvokeMenuCallback(PendingRequest request, VlbsMenuResponse response)
    {
        if (request == null)
        {
            return;
        }
        InvokePendingCallback(request.Menu, response);
    }
}
