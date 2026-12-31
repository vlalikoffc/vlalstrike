using System;
using System.Collections.Generic;
using UnityEngine;
using Vlbs.Protocol;

public static partial class VlbsRoomStore
{
    private static readonly Dictionary<int, RoomEntry> _rooms = new Dictionary<int, RoomEntry>();
    private static int _ownRoomId;
    private static VlbsRoomDetail _ownRoom;
    private static float _ownUpdatedAt;
    private static uint _availableModeMask;
    private static bool _hasList;
    private static float _listUpdatedAt;
    private static ulong _listPushRevision;

    public static event Action RoomsChanged;
    public static event Action OwnRoomChanged;
    public static event Action<int> OwnRoomMasterChanged;

    public static int OwnRoomId { get { return _ownRoomId; } }
    public static VlbsRoomDetail OwnRoom { get { return _ownRoom; } }
    public static int OwnMasterAccountId
    {
        get
        {
            return _ownRoom != null && _ownRoom.Summary != null ? _ownRoom.Summary.MasterAccountId : 0;
        }
    }
    public static uint AvailableModeMask { get { return _availableModeMask; } }
    public static bool HasList { get { return _hasList; } }

    public static bool IsListFresh()
    {
        return _hasList && IsFresh(_listUpdatedAt);
    }

    public static bool IsOwnRoomFresh()
    {
        return _ownRoom != null && IsFresh(_ownUpdatedAt);
    }

    public static bool IsRoomFresh(int roomId)
    {
        RoomEntry entry;
        return _rooms.TryGetValue(roomId, out entry) && IsFresh(entry.UpdatedAt);
    }

    private static bool IsFresh(float updatedAt)
    {
        return updatedAt > 0f && Time.unscaledTime - updatedAt <= VlbsConstants.RealtimeStaleTimeoutMs / 1000f;
    }

    public static VlbsRoomSummary[] GetRooms()
    {
        if (_rooms.Count == 0)
        {
            return new VlbsRoomSummary[0];
        }
        List<int> ids = new List<int>(_rooms.Keys);
        ids.Sort();
        VlbsRoomSummary[] result = new VlbsRoomSummary[ids.Count];
        for (int i = 0; i < ids.Count; i++)
        {
            result[i] = _rooms[ids[i]].Summary;
        }
        return result;
    }

    public static bool TryGetRoom(int roomId, out VlbsRoomSummary summary, out VlbsRoomDetail detail)
    {
        summary = null;
        detail = null;
        RoomEntry entry;
        if (!_rooms.TryGetValue(roomId, out entry))
        {
            return false;
        }
        summary = entry.Summary;
        detail = entry.Detail;
        return true;
    }

    public static void Reset()
    {
        bool hadRooms = _rooms.Count > 0 || _hasList;
        bool hadOwn = _ownRoom != null || _ownRoomId != 0;
        _rooms.Clear();
        _ownRoomId = 0;
        _ownRoom = null;
        _ownUpdatedAt = 0f;
        _availableModeMask = 0;
        _hasList = false;
        _listUpdatedAt = 0f;
        _listPushRevision = 0;
        if (hadRooms)
        {
            Raise(RoomsChanged);
        }
        if (hadOwn)
        {
            Raise(OwnRoomChanged);
        }
    }

    public static void ApplyResponse(VlbsRoomResponse response)
    {
        if (response == null)
        {
            return;
        }
        _availableModeMask = response.AvailableModeMask;
        if (!response.Ok)
        {
            return;
        }
        float now = Time.unscaledTime;
        VlbsRoomAction action = (VlbsRoomAction)response.Action;
        bool roomsChanged = false;
        bool ownChanged = false;
        int previousRoomId = _ownRoomId;
        int previousMaster = OwnMasterAccountId;

        if (action == VlbsRoomAction.List)
        {
            roomsChanged = ReplaceList(response.Rooms, now);
            if (response.Room != null)
            {
                ownChanged = SetOwnRoom(response.Room, now);
                roomsChanged |= UpsertRoom(response.Room, now);
            }
            else
            {
                ownChanged = ClearOwnRoomInternal();
            }
            _hasList = true;
            _listUpdatedAt = now;
        }
        else if (action == VlbsRoomAction.Find)
        {
            roomsChanged = UpsertMany(response.Rooms, now);
            if (response.Room != null)
            {
                ownChanged = SetOwnRoom(response.Room, now);
                roomsChanged |= UpsertRoom(response.Room, now);
            }
            else
            {
                ownChanged = ClearOwnRoomInternal();
            }
        }
        else if (action == VlbsRoomAction.Leave)
        {
            ownChanged = ClearOwnRoomInternal();
        }
        else if (response.Room != null)
        {
            ownChanged = SetOwnRoom(response.Room, now);
            roomsChanged |= UpsertRoom(response.Room, now);
        }
        RaiseMasterChangedIfNeeded(previousRoomId, previousMaster);
        if (roomsChanged)
        {
            Raise(RoomsChanged);
        }
        if (ownChanged)
        {
            Raise(OwnRoomChanged);
        }
    }

    // Возвращает true, только если push реально забрал комнату игрока (кик или закрытие).
    public static bool ApplySync(VlbsRoomSync sync)
    {
        if (sync == null)
        {
            return false;
        }
        VlbsRoomSyncEvent syncEvent = (VlbsRoomSyncEvent)sync.Event;
        if (syncEvent == VlbsRoomSyncEvent.Closed)
        {
            bool removed = _rooms.Remove(sync.RoomId);
            bool ownCleared = _ownRoomId == sync.RoomId && ClearOwnRoomInternal();
            if (removed)
            {
                Raise(RoomsChanged);
            }
            if (ownCleared)
            {
                Raise(OwnRoomChanged);
            }
            return ownCleared;
        }
        if (syncEvent == VlbsRoomSyncEvent.Kicked)
        {
            bool kicked = _ownRoomId == sync.RoomId && ClearOwnRoomInternal();
            if (kicked)
            {
                Raise(OwnRoomChanged);
            }
            return kicked;
        }
        if (sync.Room == null || sync.Room.Summary == null)
        {
            return false;
        }
        float now = Time.unscaledTime;
        int previousRoomId = _ownRoomId;
        int previousMaster = OwnMasterAccountId;
        bool roomsChanged = UpsertRoom(sync.Room, now);
        bool ownChanged = false;
        if (_ownRoomId == sync.Room.Summary.RoomId)
        {
            ownChanged = SetOwnRoom(sync.Room, now);
        }
        RaiseMasterChangedIfNeeded(previousRoomId, previousMaster);
        if (roomsChanged)
        {
            Raise(RoomsChanged);
        }
        if (ownChanged)
        {
            Raise(OwnRoomChanged);
        }
        return false;
    }

    public static void ApplyListPush(VlbsRoomListPush push)
    {
        if (push == null)
        {
            return;
        }
        if (push.Revision != 0 && push.Revision < _listPushRevision)
        {
            return;
        }
        if (push.Revision > _listPushRevision)
        {
            _listPushRevision = push.Revision;
        }
        float now = Time.unscaledTime;
        _listUpdatedAt = now;
        _hasList = true;
        VlbsRoomListChange change = (VlbsRoomListChange)push.Change;
        if (change == VlbsRoomListChange.Upsert)
        {
            if (push.Room != null && UpsertSummary(push.Room, now, null))
            {
                Raise(RoomsChanged);
            }
            return;
        }
        if (change == VlbsRoomListChange.Remove)
        {
            int roomId = push.RoomId != 0 ? push.RoomId : (push.Room != null ? push.Room.RoomId : 0);
            bool removed = _rooms.Remove(roomId);
            bool ownCleared = _ownRoomId == roomId && ClearOwnRoomInternal();
            if (removed)
            {
                Raise(RoomsChanged);
            }
            if (ownCleared)
            {
                Raise(OwnRoomChanged);
            }
        }
    }

    public static Dictionary<string, object> BuildOwnRoomProps()
    {
        Dictionary<string, object> props = new Dictionary<string, object>();
        if (_ownRoom == null || _ownRoom.Summary == null)
        {
            return props;
        }
        VlbsRoomSummary summary = _ownRoom.Summary;
        props["s"] = summary.Map ?? string.Empty;
        props["pm"] = summary.PreviousMap ?? string.Empty;
        props["ns"] = summary.NextMap ?? string.Empty;
        props["of"] = summary.Of;
        props["ml"] = summary.Ml;
        props["c1"] = summary.C1 != null ? (int[])summary.C1.Clone() : new int[0];
        props["c2"] = summary.C2;
        props["c3"] = summary.C3 ?? string.Empty;
        return props;
    }

    private static void RaiseMasterChangedIfNeeded(int previousRoomId, int previousMaster)
    {
        if (previousRoomId == 0 || previousRoomId != _ownRoomId)
        {
            return;
        }
        int currentMaster = OwnMasterAccountId;
        if (previousMaster != 0 && currentMaster != 0 && previousMaster != currentMaster)
        {
            RaiseMasterChanged(currentMaster);
        }
    }

    private static void RaiseMasterChanged(int masterAccountId)
    {
        Action<int> handler = OwnRoomMasterChanged;
        if (handler == null)
        {
            return;
        }
        try
        {
            handler(masterAccountId);
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
        }
    }

    public static void ClearOwnRoom(int roomId)
    {
        if (roomId != 0 && _ownRoomId != roomId)
        {
            return;
        }
        if (ClearOwnRoomInternal())
        {
            Raise(OwnRoomChanged);
        }
    }
}
