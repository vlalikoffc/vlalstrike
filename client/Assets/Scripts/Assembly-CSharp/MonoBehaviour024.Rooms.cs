using System.Collections.Generic;
using UnityEngine;
using Vlbs.Protocol;

public partial class MonoBehaviour024
{
    private bool _roomsMode;
    private bool _roomsSubscribed;
    private float _nextRoomsRefreshAt;
    private float _nextRoomStatsAt;
    private string _lastStatsText = string.Empty;
    private int _roomPlayers;
    private int _roomOnline;
    private int _roomCount;

    private void Update()
    {
        if (!_roomsMode)
        {
            return;
        }
        VlbsClient client = VlbsClient.Instance;
        if (client == null || !client.IsConnected)
        {
            return;
        }
        if (!VlbsRoomStore.IsListFresh() && Time.unscaledTime >= _nextRoomsRefreshAt)
        {
            _nextRoomsRefreshAt = Time.unscaledTime + 2f;
            VlbsRoomUi.RequestRoomsRefresh();
        }
        if (Time.unscaledTime >= _nextRoomStatsAt)
        {
            _nextRoomStatsAt = Time.unscaledTime + 0.5f;
            RefreshRoomStats();
        }
    }

    private void OnDisable()
    {
        UnsubscribeRooms();
    }

    private void SubscribeRooms()
    {
        if (_roomsSubscribed)
        {
            return;
        }
        VlbsRoomStore.RoomsChanged += HandleRoomsChanged;
        _roomsSubscribed = true;
    }

    private void UnsubscribeRooms()
    {
        if (!_roomsSubscribed)
        {
            return;
        }
        VlbsRoomStore.RoomsChanged -= HandleRoomsChanged;
        _roomsSubscribed = false;
    }

    private void HandleRoomsChanged()
    {
        if (!_roomsMode || this == null || !gameObject.activeInHierarchy)
        {
            return;
        }
        RefreshRoomList();
    }

    private void RequestRoomsRefresh()
    {
        _nextRoomsRefreshAt = Time.unscaledTime + 1f;
        VlbsRoomUi.RequestRoomsRefresh();
    }

    private void RefreshRoomList()
    {
        if (!_roomsMode)
        {
            return;
        }
        if (gameObject16 != null)
        {
            gameObject16.SetActive(false);
        }
        if (!VlbsRoomStore.HasList)
        {
            if (gameObject17 != null)
            {
                gameObject17.SetActive(true);
            }
            HideSavedRows();
            _roomPlayers = 0;
            _roomOnline = 0;
            _roomCount = 0;
            RefreshRoomStats();
            return;
        }
        if (gameObject17 != null)
        {
            gameObject17.SetActive(false);
        }
        List<VlbsRoomInfo> rooms = FilterRooms();
        int visibleCount = 0;
        for (int i = 0; i < rooms.Count; i++)
        {
            MonoBehaviour057 row = GetOrCreateSavedRow(i);
            if (row == null)
            {
                break;
            }
            row.gameObject.SetActive(true);
            row.transform.localPosition = new Vector3(0f, 148f - 60f * i, 0f);
            row.Method01685(rooms[i]);
            visibleCount = i + 1;
        }
        for (int i = visibleCount; i < _savedRows.Count; i++)
        {
            if (_savedRows[i] != null)
            {
                _savedRows[i].gameObject.SetActive(false);
            }
        }
        CountRooms(rooms);
        RefreshRoomStats();
        if (monoBehaviour095_2 != null)
        {
            monoBehaviour095_2.Method00997();
        }
    }

    private List<VlbsRoomInfo> FilterRooms()
    {
        Class329[] all = VlbsRoomAdapter.BuildRoomInfos();
        string query = monoBehaviour180_3 != null ? (monoBehaviour180_3.Method00578() ?? string.Empty).Trim() : string.Empty;
        string lowered = query.ToLowerInvariant();
        List<VlbsRoomInfo> result = new List<VlbsRoomInfo>();
        for (int i = 0; i < all.Length; i++)
        {
            VlbsRoomInfo info = all[i] as VlbsRoomInfo;
            if (info == null || info.Summary == null)
            {
                continue;
            }
            VlbsRoomSummary summary = info.Summary;
            if (lowered.Length > 0 && !(summary.Name ?? string.Empty).ToLowerInvariant().Contains(lowered))
            {
                continue;
            }
            if (number54 != -1 && number54 != summary.Mode)
            {
                continue;
            }
            if (!flag48 && summary.PlayerCount >= summary.MaxPlayers)
            {
                continue;
            }
            if (!flag49 && summary.HasPassword)
            {
                continue;
            }
            result.Add(info);
        }
        if (flag50)
        {
            result.Sort((left, right) =>
            {
                int byPlayers = right.Summary.PlayerCount.CompareTo(left.Summary.PlayerCount);
                return byPlayers != 0 ? byPlayers : left.Summary.RoomId.CompareTo(right.Summary.RoomId);
            });
        }
        return result;
    }

    private void CountRooms(List<VlbsRoomInfo> rooms)
    {
        _roomPlayers = 0;
        _roomOnline = 0;
        _roomCount = rooms.Count;
        for (int i = 0; i < rooms.Count; i++)
        {
            VlbsRoomSummary summary = rooms[i].Summary;
            _roomPlayers += summary.PlayerCount;
            _roomOnline += summary.OnlineCount;
        }
    }

    private void RefreshRoomStats()
    {
        if (monoBehaviour419_24 == null)
        {
            return;
        }
        string text = BuildRoomStatsText();
        if (text == _lastStatsText)
        {
            return;
        }
        _lastStatsText = text;
        monoBehaviour419_24.Method03820(text);
    }

    private string BuildRoomStatsText()
    {
        string players = Class214.Method00607("Players") + ": " + _roomPlayers;
        if (_roomOnline != _roomPlayers)
        {
            players += " (" + _roomOnline + ")";
        }
        string text = players
            + "\n" + Class214.Method00607("Servers") + ": " + _roomCount
            + "\n" + VlbsClient.Instance.PingText();
        if (VlbsRoomStore.HasList && !VlbsRoomStore.IsListFresh())
        {
            text += "\n" + VlbsLocalization.Get("room_stale");
        }
        return text;
    }
}
