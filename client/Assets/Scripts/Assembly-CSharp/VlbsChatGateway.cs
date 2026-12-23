using System;
using System.Collections.Generic;
using UnityEngine;
using Vlbs.Protocol;

public static class VlbsChatGateway
{
    private const int MaxMessages = 200;
    private const int HistoryLimit = 100;

    private static readonly List<VlbsChatMessage> _messages = new List<VlbsChatMessage>();
    private static bool _historyPending;

    public static event Action<VlbsChatMessage> MessageAdded;
    public static event Action HistoryReady;

    public static List<VlbsChatMessage> Messages { get { return _messages; } }
    public static List<VlbsChatMessage> History { get { return _messages; } }

    public static void Open()
    {
        if (_historyPending)
        {
            return;
        }
        bool sent = VlbsClient.Instance.SendChatHistoryRequest(
            HistoryLimit,
            result =>
            {
                _historyPending = false;
                MergeHistory(result);
                Invoke(HistoryReady);
            },
            error => _historyPending = false);
        _historyPending = sent;
    }

    public static void Send(string text, Action onSuccess, Action<string> onError)
    {
        if (text == null || text.Trim().Length == 0)
        {
            Invoke(onError, VlbsLocalization.Get("chat_error_empty"));
            return;
        }
        bool sent = VlbsClient.Instance.SendChatRequest(
            text,
            result =>
            {
                if (result == null || !result.Ok)
                {
                    VlbsErrorCode code = result == null ? VlbsErrorCode.Internal : result.ErrorCode;
                    Invoke(onError, ErrorKey(code));
                    return;
                }
                HandleResult(result);
                Invoke(onSuccess);
            },
            error => Invoke(onError, VlbsErrorText.For(error)));
        if (!sent)
        {
            Invoke(onError, VlbsErrorText.NotConnected());
        }
    }

    public static void HandlePush(VlbsChatMessage message)
    {
        AddMessage(message, true);
    }

    public static void HandleResult(VlbsChatResult result)
    {
        if (result != null && result.Ok)
        {
            AddMessage(result.Message, true);
        }
    }

    public static string ErrorKey(VlbsErrorCode code)
    {
        switch (code)
        {
            case VlbsErrorCode.MessageTooLong: return VlbsLocalization.Get("chat_error_too_long");
            case VlbsErrorCode.InvalidText: return VlbsLocalization.Get("chat_error_invalid");
            case VlbsErrorCode.RateLimited: return VlbsLocalization.Get("chat_error_rate_limit");
            case VlbsErrorCode.NotAuthenticated: return VlbsLocalization.Get("chat_error_not_connected");
            default: return VlbsErrorText.For(code);
        }
    }

    public static void Clear()
    {
        _messages.Clear();
        _historyPending = false;
    }

    private static void MergeHistory(VlbsChatHistoryResult result)
    {
        if (result == null || result.Messages == null)
        {
            return;
        }
        for (int i = 0; i < result.Messages.Length; i++)
        {
            AddMessage(result.Messages[i], false);
        }
    }

    private static void AddMessage(VlbsChatMessage message, bool notify)
    {
        if (message == null)
        {
            return;
        }
        for (int i = 0; i < _messages.Count; i++)
        {
            if (_messages[i].Id == message.Id)
            {
                return;
            }
        }
        int index = _messages.Count;
        while (index > 0 && _messages[index - 1].Id > message.Id)
        {
            index--;
        }
        _messages.Insert(index, message);
        while (_messages.Count > MaxMessages)
        {
            _messages.RemoveAt(0);
        }
        if (notify)
        {
            Invoke(MessageAdded, message);
        }
    }

    private static void Invoke(Action callback)
    {
        if (callback == null)
        {
            return;
        }
        try
        {
            callback();
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
        }
    }

    private static void Invoke<T>(Action<T> callback, T value)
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
}
