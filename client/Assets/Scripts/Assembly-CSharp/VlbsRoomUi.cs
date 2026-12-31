using System;
using BSCM;
using UnityEngine;
using Vlbs.Protocol;

public static class VlbsRoomUi
{
    private static bool _joinPending;
    private static bool _createPending;

    public static bool IsConnected
    {
        get
        {
            VlbsClient client = VlbsClient.Instance;
            return client != null && client.IsConnected;
        }
    }

    public static void Toast(string text)
    {
        if (!string.IsNullOrEmpty(text))
        {
            MonoBehaviour067.Method00549(text);
        }
    }

    public static void ShowNotConnected()
    {
        Toast(VlbsErrorText.NotConnected());
    }

    public static bool EnsureConnected()
    {
        if (IsConnected)
        {
            return true;
        }
        ShowNotConnected();
        return false;
    }

    public static void RequestRoomsRefresh()
    {
        if (IsConnected)
        {
            VlbsRoomGateway.Refresh(null);
        }
    }

    public static bool TryJoinRoom(Class329 room)
    {
        VlbsRoomSummary summary;
        if (!VlbsRoomAdapter.TryGetSummary(room, out summary))
        {
            return false;
        }
        OpenJoin(summary);
        return true;
    }

    public static void OpenJoin(VlbsRoomSummary summary)
    {
        if (summary == null || !EnsureConnected() || _joinPending)
        {
            return;
        }
        if (summary.HasPassword)
        {
            int maxLength = VlbsConstants.MaxRoomPasswordLength;
            MonoBehaviour003.Method00340(
                string.Empty,
                VlbsLocalization.Get("room_password_prompt"),
                maxLength,
                MonoBehaviour180.Enum045.Default,
                null,
                null,
                VlbsLocalization.Get("room_ok"),
                () => Join(summary, MonoBehaviour003.Method00337()),
                VlbsLocalization.Get("Cancel"),
                null);
            return;
        }
        Join(summary, string.Empty);
    }

    private static void Join(VlbsRoomSummary summary, string password)
    {
        if (summary == null || !EnsureConnected() || _joinPending)
        {
            return;
        }
        _joinPending = true;
        VlbsRoomGateway.JoinByName(
            summary.Name,
            password ?? string.Empty,
            detail =>
            {
                _joinPending = false;
                Toast(VlbsLocalization.Get("room_joined"));
            },
            error =>
            {
                _joinPending = false;
                Toast(error);
            });
    }

    public static void QuickJoin(int mode, string map)
    {
        if (!EnsureConnected() || _joinPending)
        {
            return;
        }
        VlbsRoomFilter filter = new VlbsRoomFilter
        {
            ModeMask = mode >= 0 && mode < 32 ? (1u << mode) : 0u,
            Map = map ?? string.Empty,
            JoinableOnly = true
        };
        _joinPending = true;
        VlbsRoomGateway.QuickJoin(
            filter,
            detail =>
            {
                _joinPending = false;
                Toast(VlbsLocalization.Get("room_joined"));
            },
            (suggestCreate, error) =>
            {
                _joinPending = false;
                if (suggestCreate)
                {
                    ConfirmCreate();
                    return;
                }
                Toast(error);
            });
    }

    private static void ConfirmCreate()
    {
        MonoBehaviour003.Method00338(
            VlbsLocalization.Get("room_none_title"),
            VlbsLocalization.Get("room_none_message"),
            VlbsLocalization.Get("Yes"),
            OpenCreatePanel,
            VlbsLocalization.Get("No"),
            null);
    }

    private static void OpenCreatePanel()
    {
        MonoBehaviour349.Method02148();
        MonoBehaviour003.Method00331("CreateServer");
    }

    public static void CreateRoom(string name, string map, byte mode, string password, int maxPlayers, bool customMap)
    {
        if (!EnsureConnected() || _createPending)
        {
            return;
        }
        string roomName = (name ?? string.Empty).Trim();
        if (roomName.Length == 0)
        {
            Toast(VlbsErrorText.For(VlbsErrorCode.InvalidRoomSettings));
            return;
        }
        int upper = mode == (byte)GameMode.Only ? VlbsConstants.MaxRoomPlayers : VlbsConstants.StandardRoomPlayers;
        int players = Mathf.Clamp(maxPlayers, VlbsConstants.MinRoomPlayers, upper);
        VlbsRoomSettings settings = BuildCreateSettings(roomName, map, mode, password, players, customMap);
        _createPending = true;
        VlbsRoomGateway.Create(
            settings,
            detail =>
            {
                _createPending = false;
                Toast(VlbsLocalization.Get("room_created"));
            },
            error =>
            {
                _createPending = false;
                Toast(error);
            });
    }

    private static VlbsRoomSettings BuildCreateSettings(string roomName, string map, byte mode, string password,
        int players, bool customMap)
    {
        VlbsRoomSettings settings = new VlbsRoomSettings
        {
            Name = roomName,
            Mode = mode,
            Map = (map ?? string.Empty).Trim(),
            MaxPlayers = (byte)players,
            Password = password ?? string.Empty,
            Closed = false,
            OnlyWeaponId = mode == (byte)GameMode.Only ? MonoBehaviour352.Method05813() : 0,
            Bomb2 = mode == (byte)GameMode.Bomb2,
            Of = false,
            Ml = 0
        };
        if (customMap)
        {
            settings.C1 = BuildCustomModes();
            settings.C2 = Manager.hash;
            settings.C3 = Manager.bundleUrl ?? string.Empty;
        }
        return settings;
    }

    private static int[] BuildCustomModes()
    {
        GameMode[] modes = Manager.modes;
        if (modes == null)
        {
            return new int[0];
        }
        int[] result = new int[modes.Length];
        for (int i = 0; i < modes.Length; i++)
        {
            result[i] = (int)modes[i];
        }
        return result;
    }
}
