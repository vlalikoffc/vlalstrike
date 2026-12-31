using System;
using System.Collections.Generic;
using UnityEngine;
using Vlbs.Protocol;

public static partial class VlbsRoomStore
{
    private sealed class RoomEntry
    {
        public VlbsRoomSummary Summary;
        public VlbsRoomDetail Detail;
        public float UpdatedAt;
    }

    private static bool ReplaceList(VlbsRoomSummary[] summaries, float now)
    {
        summaries = summaries ?? new VlbsRoomSummary[0];
        HashSet<int> seen = new HashSet<int>();
        bool changed = false;
        for (int i = 0; i < summaries.Length; i++)
        {
            VlbsRoomSummary summary = summaries[i];
            if (summary == null || summary.RoomId <= 0)
            {
                continue;
            }
            seen.Add(summary.RoomId);
            changed |= UpsertSummary(summary, now, null);
        }
        List<int> removed = null;
        foreach (KeyValuePair<int, RoomEntry> pair in _rooms)
        {
            if (seen.Contains(pair.Key) || pair.Key == _ownRoomId)
            {
                continue;
            }
            if (removed == null)
            {
                removed = new List<int>();
            }
            removed.Add(pair.Key);
        }
        if (removed != null)
        {
            for (int i = 0; i < removed.Count; i++)
            {
                _rooms.Remove(removed[i]);
                changed = true;
            }
        }
        return changed;
    }

    private static bool UpsertMany(VlbsRoomSummary[] summaries, float now)
    {
        if (summaries == null)
        {
            return false;
        }
        bool changed = false;
        for (int i = 0; i < summaries.Length; i++)
        {
            if (summaries[i] != null)
            {
                changed |= UpsertSummary(summaries[i], now, null);
            }
        }
        return changed;
    }

    private static bool UpsertSummary(VlbsRoomSummary summary, float now, VlbsRoomDetail detail)
    {
        if (summary == null || summary.RoomId <= 0)
        {
            return false;
        }
        RoomEntry entry;
        if (_rooms.TryGetValue(summary.RoomId, out entry))
        {
            if (summary.Revision < entry.Summary.Revision)
            {
                return false;
            }
            bool changed = summary.Revision > entry.Summary.Revision
                || !SummaryEquals(entry.Summary, summary)
                || (detail != null && !DetailEquals(entry.Detail, detail));
            entry.Summary = summary;
            if (detail != null)
            {
                entry.Detail = detail;
            }
            entry.UpdatedAt = now;
            UpdateOwnSummary(summary);
            return changed;
        }
        _rooms.Add(summary.RoomId, new RoomEntry
        {
            Summary = summary,
            Detail = detail,
            UpdatedAt = now
        });
        UpdateOwnSummary(summary);
        return true;
    }

    private static bool UpsertRoom(VlbsRoomDetail detail, float now)
    {
        if (detail == null || detail.Summary == null || detail.Summary.RoomId <= 0)
        {
            return false;
        }
        VlbsRoomSummary summary = detail.Summary;
        RoomEntry entry;
        if (_rooms.TryGetValue(summary.RoomId, out entry))
        {
            if (summary.Revision < entry.Summary.Revision)
            {
                return false;
            }
            bool changed = summary.Revision > entry.Summary.Revision
                || !SummaryEquals(entry.Summary, summary)
                || !DetailEquals(entry.Detail, detail);
            entry.Summary = summary;
            entry.Detail = detail;
            entry.UpdatedAt = now;
            UpdateOwnSummary(summary);
            return changed;
        }
        _rooms.Add(summary.RoomId, new RoomEntry
        {
            Summary = summary,
            Detail = detail,
            UpdatedAt = now
        });
        UpdateOwnSummary(summary);
        return true;
    }

    private static bool SetOwnRoom(VlbsRoomDetail detail, float now)
    {
        if (detail == null || detail.Summary == null || detail.Summary.RoomId <= 0)
        {
            return false;
        }
        if (_ownRoom != null && _ownRoom.Summary != null
            && _ownRoom.Summary.RoomId == detail.Summary.RoomId
            && detail.Summary.Revision < _ownRoom.Summary.Revision)
        {
            return false;
        }
        bool changed = _ownRoom == null || _ownRoom.Summary == null
            || _ownRoom.Summary.RoomId != detail.Summary.RoomId
            || detail.Summary.Revision > _ownRoom.Summary.Revision
            || !DetailEquals(_ownRoom, detail);
        _ownRoom = detail;
        _ownRoomId = detail.Summary.RoomId;
        _ownUpdatedAt = now;
        return changed;
    }

    private static bool ClearOwnRoomInternal()
    {
        if (_ownRoom == null && _ownRoomId == 0)
        {
            return false;
        }
        _ownRoom = null;
        _ownRoomId = 0;
        _ownUpdatedAt = 0f;
        return true;
    }

    private static void UpdateOwnSummary(VlbsRoomSummary summary)
    {
        if (_ownRoom != null && _ownRoom.Summary != null && _ownRoom.Summary.RoomId == summary.RoomId
            && summary.Revision >= _ownRoom.Summary.Revision)
        {
            _ownRoom.Summary = summary;
        }
    }

    private static bool SummaryEquals(VlbsRoomSummary left, VlbsRoomSummary right)
    {
        if (left == right)
        {
            return true;
        }
        if (left == null || right == null)
        {
            return false;
        }
        return left.RoomId == right.RoomId
            && left.Mode == right.Mode
            && left.MaxPlayers == right.MaxPlayers
            && left.PlayerCount == right.PlayerCount
            && left.OnlineCount == right.OnlineCount
            && left.IsOpen == right.IsOpen
            && left.HasPassword == right.HasPassword
            && left.InMatch == right.InMatch
            && left.Bomb2 == right.Bomb2
            && left.OnlyWeaponId == right.OnlyWeaponId
            && left.MasterAccountId == right.MasterAccountId
            && left.Revision == right.Revision
            && left.Name == right.Name
            && left.Map == right.Map
            && left.PreviousMap == right.PreviousMap
            && left.NextMap == right.NextMap
            && left.Of == right.Of
            && left.Ml == right.Ml
            && IntArrayEquals(left.C1, right.C1)
            && left.C2 == right.C2
            && left.C3 == right.C3;
    }

    private static bool IntArrayEquals(int[] left, int[] right)
    {
        if (ReferenceEquals(left, right))
        {
            return true;
        }
        if (left == null || right == null || left.Length != right.Length)
        {
            return false;
        }
        for (int i = 0; i < left.Length; i++)
        {
            if (left[i] != right[i])
            {
                return false;
            }
        }
        return true;
    }

    private static bool DetailEquals(VlbsRoomDetail left, VlbsRoomDetail right)
    {
        if (left == right)
        {
            return true;
        }
        if (left == null || right == null)
        {
            return false;
        }
        if (!SummaryEquals(left.Summary, right.Summary))
        {
            return false;
        }
        VlbsRoomPlayer[] leftPlayers = left.Players ?? new VlbsRoomPlayer[0];
        VlbsRoomPlayer[] rightPlayers = right.Players ?? new VlbsRoomPlayer[0];
        if (leftPlayers.Length != rightPlayers.Length)
        {
            return false;
        }
        for (int i = 0; i < leftPlayers.Length; i++)
        {
            VlbsRoomPlayer leftPlayer = leftPlayers[i];
            VlbsRoomPlayer rightPlayer = rightPlayers[i];
            if (leftPlayer == rightPlayer)
            {
                continue;
            }
            if (leftPlayer == null || rightPlayer == null)
            {
                return false;
            }
            if (leftPlayer.AccountId != rightPlayer.AccountId
                || leftPlayer.IsMaster != rightPlayer.IsMaster
                || leftPlayer.Online != rightPlayer.Online
                || leftPlayer.Name != rightPlayer.Name)
            {
                return false;
            }
        }
        return true;
    }

    private static void Raise(Action handler)
    {
        if (handler == null)
        {
            return;
        }
        try
        {
            handler();
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
        }
    }
}
