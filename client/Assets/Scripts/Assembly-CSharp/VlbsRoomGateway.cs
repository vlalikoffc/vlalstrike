using System;
using Vlbs.Protocol;

public static class VlbsRoomGateway
{
    public static void Preload()
    {
        Refresh(null);
    }

    public static void Refresh(Action<string> onError)
    {
        Send(VlbsRoomAction.List, 0, 0, false, string.Empty, null, null, null, onError);
    }

    public static void Find(VlbsRoomFilter filter, Action<VlbsRoomDetail> onFound, Action<string> onError)
    {
        Send(VlbsRoomAction.Find, 0, 0, false, string.Empty, filter, null, response =>
        {
            if (onFound != null)
            {
                onFound(response.Room);
            }
        }, onError);
    }

    public static void Create(VlbsRoomSettings settings, Action<VlbsRoomDetail> onCreated, Action<string> onError)
    {
        Send(VlbsRoomAction.Create, 0, 0, false, string.Empty, null, settings, response =>
        {
            if (onCreated != null)
            {
                onCreated(response.Room);
            }
        }, onError);
    }

    public static void JoinByName(string roomName, string password, Action<VlbsRoomDetail> onJoined, Action<string> onError)
    {
        Send(VlbsRoomAction.Join, 0, 0, false, password ?? string.Empty, null, null, response =>
        {
            if (onJoined != null)
            {
                onJoined(response.Room);
            }
        }, onError, (roomName ?? string.Empty).Trim());
    }

    public static void QuickJoin(VlbsRoomFilter filter, Action<VlbsRoomDetail> onJoined, Action<bool, string> onDenied)
    {
        VlbsClient client = VlbsClient.Instance;
        bool sent = client.SendRoomRequest(VlbsRoomAction.QuickJoin, 0, 0, false, string.Empty, filter, null,
            response =>
            {
                if (response.Ok)
                {
                    if (onJoined != null)
                    {
                        onJoined(response.Room);
                    }
                    return;
                }
                if (onDenied != null)
                {
                    onDenied(response.SuggestCreate, VlbsErrorText.For(response.ErrorCode));
                }
            },
            error =>
            {
                if (onDenied != null)
                {
                    onDenied(false, VlbsErrorText.For(error));
                }
            });
        if (!sent && onDenied != null)
        {
            onDenied(false, VlbsErrorText.NotConnected());
        }
    }

    public static void Leave(int roomId, Action onLeft, Action<string> onError)
    {
        Send(VlbsRoomAction.Leave, roomId, 0, false, string.Empty, null, null, response =>
        {
            VlbsRoomStore.ClearOwnRoom(roomId);
            if (onLeft != null)
            {
                onLeft();
            }
        }, onError);
    }

    public static void Kick(int roomId, int targetAccountId, Action onOk, Action<string> onError)
    {
        Send(VlbsRoomAction.Kick, roomId, targetAccountId, false, string.Empty, null, null, response =>
        {
            if (onOk != null)
            {
                onOk();
            }
        }, onError);
    }

    public static void SetSettings(int roomId, VlbsRoomSettings settings, Action<VlbsRoomDetail> onOk, Action<string> onError)
    {
        Send(VlbsRoomAction.SetSettings, roomId, 0, false, string.Empty, null, settings, response =>
        {
            if (onOk != null)
            {
                onOk(response.Room);
            }
        }, onError);
    }

    public static void SetOpen(int roomId, bool open, Action<VlbsRoomDetail> onOk, Action<string> onError)
    {
        Send(VlbsRoomAction.SetOpen, roomId, 0, open, string.Empty, null, null, response =>
        {
            if (onOk != null)
            {
                onOk(response.Room);
            }
        }, onError);
    }

    public static void Resync(int roomId, Action onOk, Action<string> onError)
    {
        VlbsClient client = VlbsClient.Instance;
        client.RequestResync(roomId, response =>
        {
            if (response.Ok)
            {
                if (onOk != null)
                {
                    onOk();
                }
                return;
            }
            if (onError != null)
            {
                onError(VlbsErrorText.For(response.ErrorCode));
            }
        }, error =>
        {
            if (onError != null)
            {
                onError(VlbsErrorText.For(error));
            }
        });
    }

    public static void SetMap(int roomId, VlbsRoomSettings settings, Action<VlbsRoomDetail> onOk, Action<string> onError)
    {
        Send(VlbsRoomAction.SetMap, roomId, 0, false, string.Empty, null, settings, response =>
        {
            if (onOk != null)
            {
                onOk(response.Room);
            }
        }, onError);
    }

    public static void TransferMaster(int roomId, int targetAccountId, Action<VlbsRoomDetail> onOk, Action<string> onError)
    {
        Send(VlbsRoomAction.TransferMaster, roomId, targetAccountId, false, string.Empty, null, null, response =>
        {
            if (onOk != null)
            {
                onOk(response.Room);
            }
        }, onError);
    }

    private static void Send(VlbsRoomAction action, int roomId, int targetAccountId, bool open,
        string password, VlbsRoomFilter filter, VlbsRoomSettings settings,
        Action<VlbsRoomResponse> onOk, Action<string> onError, string roomName = null)
    {
        VlbsClient client = VlbsClient.Instance;
        bool sent = client.SendRoomRequest(action, roomId, targetAccountId, open, password, filter, settings,
            response =>
            {
                if (response.Ok)
                {
                    if (onOk != null)
                    {
                        onOk(response);
                    }
                    return;
                }
                if (onError != null)
                {
                    onError(VlbsErrorText.For(response.ErrorCode));
                }
            },
            error =>
            {
                if (onError != null)
                {
                    onError(VlbsErrorText.For(error));
                }
            }, roomName);
        if (!sent && onError != null)
        {
            onError(VlbsErrorText.NotConnected());
        }
    }
}
