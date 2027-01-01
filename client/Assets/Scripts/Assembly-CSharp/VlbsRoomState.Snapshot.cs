using System.Collections.Generic;
using UnityEngine;

internal sealed partial class VlbsRoomState
{
    internal void ApplySnapshotState(VlbsMatchSnapshotData snapshot)
    {
        if (snapshot == null)
        {
            return;
        }
        if (!_joined || _roomId == 0 || snapshot.RoomId != _roomId)
        {
            Debug.LogWarning("[VLBS] Snapshot state skipped: snapshotRoom=" + snapshot.RoomId
                + ", room=" + _roomId + ", joined=" + _joined);
            return;
        }
        ApplySnapshotMaster(snapshot.MasterAccountId);
        ApplySnapshotMembers(snapshot.Members);
        ApplySnapshotRoomProps(snapshot);
        int propsApplied = ApplySnapshotActorProps(snapshot.Members);
        Debug.Log("[VLBS] Snapshot state applied: room=" + _roomId + ", seq=" + snapshot.Seq
            + ", master=" + _masterActorId + ", members=" + snapshot.Members.Count
            + ", actorProps=" + propsApplied + ", r=" + snapshot.Round);
    }

    private void ApplySnapshotMaster(int masterAccountId)
    {
        if (masterAccountId == 0)
        {
            return;
        }
        int masterActor = ActorFromAccount(masterAccountId);
        if (masterActor == _masterActorId)
        {
            return;
        }
        _masterActorId = masterActor;
        _peer.VlbsApplyMaster(masterActor);
        Debug.Log("[VLBS] Snapshot master: room=" + _roomId + ", master=" + masterActor);
    }

    private void ApplySnapshotMembers(List<VlbsMatchSnapshotMember> members)
    {
        Dictionary<int, string> previous = new Dictionary<int, string>(_players);
        Dictionary<int, string> current = new Dictionary<int, string>();
        for (int i = 0; i < members.Count; i++)
        {
            VlbsMatchSnapshotMember member = members[i];
            int actorId = ActorFromAccount(member.AccountId);
            current[actorId] = member.Name ?? string.Empty;
            _accounts[actorId] = member.AccountId;
        }
        List<int> removed = new List<int>();
        foreach (int actorId in previous.Keys)
        {
            if (!current.ContainsKey(actorId))
            {
                removed.Add(actorId);
            }
        }
        for (int i = 0; i < removed.Count; i++)
        {
            _players.Remove(removed[i]);
            _peer.VlbsPlayerLeft(removed[i]);
        }
        foreach (KeyValuePair<int, string> pair in current)
        {
            if (_players.ContainsKey(pair.Key))
            {
                _players[pair.Key] = pair.Value;
                continue;
            }
            _players[pair.Key] = pair.Value;
            if (pair.Key != LocalActorId)
            {
                _peer.VlbsPlayerJoined(pair.Key, pair.Value);
            }
        }
    }

    private void ApplySnapshotRoomProps(VlbsMatchSnapshotData snapshot)
    {
        VlbsProps roomProps = BuildSnapshotRoomProps(snapshot);
        string key = VlbsEventCodecKey(roomProps);
        if (key == _lastRoomPropsKey)
        {
            return;
        }
        string changedKeys = DescribeChangedKeys(_lastRoomProps, roomProps);
        _lastRoomPropsKey = key;
        _lastRoomProps = roomProps.Clone();
        _peer.VlbsApplyRoomProps(roomProps);
        Debug.Log("[VLBS] Snapshot room props applied: room=" + _roomId
            + ", changed=" + changedKeys + ", r=" + snapshot.Round);
    }

    private int ApplySnapshotActorProps(List<VlbsMatchSnapshotMember> members)
    {
        int applied = 0;
        for (int i = 0; i < members.Count; i++)
        {
            VlbsMatchSnapshotMember member = members[i];
            if (member.Props == null || member.Props.Count == 0)
            {
                continue;
            }
            int actorId = ActorFromAccount(member.AccountId);
            _peer.VlbsApplyActorProps(actorId, member.Props);
            applied++;
        }
        return applied;
    }

    private static VlbsProps BuildSnapshotRoomProps(VlbsMatchSnapshotData snapshot)
    {
        VlbsProps props = new VlbsProps();
        props["s"] = snapshot.Map ?? string.Empty;
        props["pm"] = snapshot.PreviousMap ?? string.Empty;
        props["ns"] = snapshot.NextMap ?? string.Empty;
        props["of"] = snapshot.Of;
        props["ml"] = snapshot.Ml;
        props["c1"] = snapshot.C1 != null ? (int[])snapshot.C1.Clone() : new int[0];
        props["c2"] = snapshot.C2;
        props["c3"] = snapshot.C3 ?? string.Empty;
        props["g"] = snapshot.Mode;
        props["o"] = (byte)snapshot.OnlyWeaponId;
        props["r"] = snapshot.Round;
        props[byte.MaxValue] = snapshot.MaxPlayers;
        return props;
    }
}
