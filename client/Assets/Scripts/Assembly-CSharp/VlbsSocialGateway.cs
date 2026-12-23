using System;
using UnityEngine;
using Vlbs.Protocol;

public static class VlbsSocialGateway
{
    public static void GetFriends(Action<VlbsFriendsSnapshot> onSuccess, Action<string> onError)
    {
        Request(VlbsSocialAction.GetFriends, 0, 0, 0, null, null,
            response => Invoke(onSuccess, response.Friends ?? VlbsSocialStore.Friends ?? new VlbsFriendsSnapshot()),
            onError);
    }

    public static void GetSocial(Action onSuccess, Action<string> onError)
    {
        Request(VlbsSocialAction.GetSocial, 0, 0, 0, null, null, response => Invoke(onSuccess), onError);
    }

    public static void GetPlayerInfo(int accountId, Action<VlbsPlayerInfo> onSuccess, Action<string> onError)
    {
        Request(VlbsSocialAction.PlayerInfo, accountId, 0, 0, null, null, response =>
        {
            if (response.PlayerInfo == null)
            {
                Invoke(onError, VlbsErrorText.For(VlbsErrorCode.Internal));
                return;
            }
            Invoke(onSuccess, response.PlayerInfo);
        }, onError);
    }

    public static void SendFriendRequest(int accountId, Action onSuccess, Action<string> onError)
    {
        RequestAction(VlbsSocialAction.FriendRequestSend, accountId, 0, 0, null, null, onSuccess, onError);
    }

    public static void RespondFriendRequest(int fromId, bool accept, Action onSuccess, Action<string> onError)
    {
        RequestAction(VlbsSocialAction.FriendRequestRespond, fromId, accept ? 1 : 0, 0, null, null, onSuccess, onError);
    }

    public static void RemoveFriend(int accountId, Action onSuccess, Action<string> onError)
    {
        RequestAction(VlbsSocialAction.FriendRemove, accountId, 0, 0, null, null, onSuccess, onError);
    }

    public static void GetClan(Action<VlbsClanSnapshot> onSuccess, Action<string> onError)
    {
        Request(VlbsSocialAction.GetClan, 0, 0, 0, null, null,
            response => Invoke(onSuccess, response.Clan ?? VlbsSocialStore.Clan ?? new VlbsClanSnapshot()),
            onError);
    }

    public static void CreateClan(string tag, string name, Action onSuccess, Action<string> onError)
    {
        RequestAction(VlbsSocialAction.ClanCreate, 0, 0, 0, tag, name, onSuccess, onError);
    }

    public static void InviteToClan(int accountId, Action onSuccess, Action<string> onError)
    {
        RequestAction(VlbsSocialAction.ClanInvite, accountId, 0, 0, null, null, onSuccess, onError);
    }

    public static void RespondClanInvite(int clanId, bool accept, Action onSuccess, Action<string> onError)
    {
        RequestAction(VlbsSocialAction.ClanInviteRespond, clanId, accept ? 1 : 0, 0, null, null, onSuccess, onError);
    }

    public static void KickFromClan(int accountId, Action onSuccess, Action<string> onError)
    {
        RequestAction(VlbsSocialAction.ClanKick, accountId, 0, 0, null, null, onSuccess, onError);
    }

    public static void LeaveClan(Action onSuccess, Action<string> onError)
    {
        RequestAction(VlbsSocialAction.ClanLeave, 0, 0, 0, null, null, onSuccess, onError);
    }

    public static void DeleteClan(Action onSuccess, Action<string> onError)
    {
        RequestAction(VlbsSocialAction.ClanDelete, 0, 0, 0, null, null, onSuccess, onError);
    }

    public static void TransferClanLeadership(int accountId, Action onSuccess, Action<string> onError)
    {
        RequestAction(VlbsSocialAction.ClanTransferLeadership, accountId, 0, 0, null, null, onSuccess, onError);
    }

    public static void SendClanChat(string text, Action<VlbsChatMessage> onSuccess, Action<string> onError)
    {
        Request(VlbsSocialAction.ClanChatSend, 0, 0, 0, text, null,
            response => Invoke(onSuccess, response.Message), onError);
    }

    public static void GetClanChatHistory(long cursor, Action<VlbsChatMessage[]> onSuccess, Action<string> onError)
    {
        Request(VlbsSocialAction.ClanChatHistory, 0, 0, cursor, null, null,
            response => Invoke(onSuccess, response.ChatHistory ?? new VlbsChatMessage[0]), onError);
    }

    public static void RefreshAll()
    {
        if (!VlbsClient.Instance.IsReady)
        {
            return;
        }
        Request(VlbsSocialAction.GetSocial, 0, 0, 0, null, null, null, null);
    }

    private static void RequestAction(VlbsSocialAction action, int targetId, int value, long cursor,
        string text, string extra, Action onSuccess, Action<string> onError)
    {
        Request(action, targetId, value, cursor, text, extra, response => Invoke(onSuccess), onError);
    }

    private static void Request(VlbsSocialAction action, int targetId, int value, long cursor,
        string text, string extra, Action<VlbsSocialResponse> onSuccess, Action<string> onError)
    {
        bool sent = VlbsClient.Instance.SendSocialRequest(
            (byte)action, targetId, value, 0UL, cursor, text ?? string.Empty, extra ?? string.Empty,
            response =>
            {
                if (response == null || !response.Ok)
                {
                    VlbsErrorCode code = response == null ? VlbsErrorCode.Internal : response.Error;
                    Invoke(onError, VlbsErrorText.For(code));
                    return;
                }
                Invoke(onSuccess, response);
            },
            error => Invoke(onError, VlbsErrorText.For(error)));
        if (!sent)
        {
            Invoke(onError, VlbsErrorText.NotConnected());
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
