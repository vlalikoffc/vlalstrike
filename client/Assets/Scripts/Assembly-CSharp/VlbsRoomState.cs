using System;
using System.Collections.Generic;
using UnityEngine;
using Vlbs.Protocol;

internal sealed partial class VlbsRoomState
{
    private const int MasterAccountMask = 0xFFFFF;

    private readonly Class378 _peer;
    private readonly VlbsMatchTransport _transport;
    private bool _subscribed;
    private bool _joined;
    private int _roomId;
    private int _masterActorId;
    private string _lastRoomPropsKey = string.Empty;
    private VlbsProps _lastRoomProps;
    private readonly Dictionary<int, string> _players = new Dictionary<int, string>();
    private readonly Dictionary<int, long> _accounts = new Dictionary<int, long>();

    public VlbsRoomState(Class378 peer, VlbsMatchTransport transport)
    {
        _peer = peer;
        _transport = transport;
    }

    public int RoomId { get { return _roomId; } }

    public bool Joined { get { return _joined; } }

    public int LocalActorId
    {
        get { return ActorFromAccount(VlbsClient.Instance.AccountId); }
    }

    public static int ActorFromAccount(long accountId)
    {
        return 1 + (int)(accountId & MasterAccountMask);
    }

    public int AccountIdForActor(int actorId)
    {
        long accountId;
        if (_accounts.TryGetValue(actorId, out accountId))
        {
            return (int)accountId;
        }
        return 0;
    }

    public void Attach()
    {
        if (_subscribed)
        {
            return;
        }
        VlbsRoomStore.OwnRoomChanged += OnOwnRoomChanged;
        VlbsRoomStore.OwnRoomMasterChanged += OnOwnRoomMasterChanged;
        VlbsClient.Instance.ConnectionLost += OnConnectionLost;
        _subscribed = true;
    }

    public void Detach()
    {
        if (!_subscribed)
        {
            return;
        }
        VlbsRoomStore.OwnRoomChanged -= OnOwnRoomChanged;
        VlbsRoomStore.OwnRoomMasterChanged -= OnOwnRoomMasterChanged;
        VlbsClient.Instance.ConnectionLost -= OnConnectionLost;
        _subscribed = false;
    }

    public void HandleConnectionLost()
    {
        if (!_joined && _roomId == 0)
        {
            return;
        }
        ResetLocalRoom();
        _peer.VlbsHandleLeftRoom();
        _peer.OnStatusChanged(VlbsStatusCode.Disconnect);
    }

    private void OnConnectionLost(VlbsClientError error)
    {
        HandleConnectionLost();
    }

    private void OnOwnRoomMasterChanged(int masterAccountId)
    {
        if (!_joined || _roomId == 0)
        {
            return;
        }
        int actorId = ActorFromAccount(masterAccountId);
        if (actorId != _masterActorId)
        {
            _masterActorId = actorId;
            _peer.VlbsApplyMaster(actorId);
        }
    }

    private void OnOwnRoomChanged()
    {
        VlbsRoomDetail detail = VlbsRoomStore.OwnRoom;
        if (detail == null || detail.Summary == null)
        {
            if (_joined || _roomId != 0)
            {
                ResetLocalRoom();
                _peer.VlbsHandleLeftRoom();
            }
            return;
        }
        if (!_joined || detail.Summary.RoomId != _roomId)
        {
            if (_joined)
            {
                ResetLocalRoom();
                _peer.VlbsHandleLeftRoom();
            }
            ApplyJoin(detail);
            return;
        }
        SyncDetail(detail);
    }

    private void ApplyJoin(VlbsRoomDetail detail)
    {
        VlbsRoomSummary summary = detail.Summary;
        _joined = true;
        _roomId = summary.RoomId;
        _transport.SetRoom(_roomId);
        _players.Clear();
        _accounts.Clear();
        _accounts[LocalActorId] = VlbsClient.Instance.AccountId;
        int masterActor = MasterActorOf(detail);
        _masterActorId = masterActor;
        for (int i = 0; i < detail.Players.Length; i++)
        {
            VlbsRoomPlayer player = detail.Players[i];
            int actorId = ActorFromAccount(player.AccountId);
            _accounts[actorId] = player.AccountId;
            _players[actorId] = player.Name ?? string.Empty;
        }
        VlbsClient.Instance.ResetMatchSnapshotRoom(_roomId);
        VlbsProps roomProps = BuildRoomProps(summary, null);
        _lastRoomPropsKey = VlbsEventCodecKey(roomProps);
        _lastRoomProps = roomProps.Clone();
        Debug.Log("[VLBS] ApplyJoin: room=" + _roomId + ", localActor=" + LocalActorId
            + ", master=" + masterActor + ", players=" + detail.Players.Length
            + ", r=" + summary.Round + ", keys=" + VlbsProps.DescribeKeys(roomProps));
        _peer.VlbsApplyJoin(detail, roomProps, LocalActorId, masterActor, _accounts);
    }

    private void SyncDetail(VlbsRoomDetail detail)
    {
        VlbsRoomSummary summary = detail.Summary;
        int masterActor = MasterActorOf(detail);
        if (masterActor != 0 && masterActor != _masterActorId)
        {
            _masterActorId = masterActor;
            _peer.VlbsApplyMaster(masterActor);
        }
        Dictionary<int, string> currentPlayers = new Dictionary<int, string>();
        for (int i = 0; i < detail.Players.Length; i++)
        {
            VlbsRoomPlayer player = detail.Players[i];
            int actorId = ActorFromAccount(player.AccountId);
            currentPlayers[actorId] = player.Name ?? string.Empty;
            _accounts[actorId] = player.AccountId;
        }
        List<int> removed = new List<int>();
        foreach (KeyValuePair<int, string> pair in _players)
        {
            if (!currentPlayers.ContainsKey(pair.Key))
            {
                removed.Add(pair.Key);
            }
        }
        for (int i = 0; i < removed.Count; i++)
        {
            _players.Remove(removed[i]);
            _peer.VlbsPlayerLeft(removed[i]);
        }
        foreach (KeyValuePair<int, string> pair in currentPlayers)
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
        VlbsProps roomProps = BuildRoomProps(summary, null);
        string key = VlbsEventCodecKey(roomProps);
        if (key != _lastRoomPropsKey)
        {
            string changedKeys = DescribeChangedKeys(_lastRoomProps, roomProps);
            _lastRoomPropsKey = key;
            _lastRoomProps = roomProps.Clone();
            _peer.VlbsApplyRoomProps(roomProps);
            Debug.Log("[VLBS] SyncDetail props changed: room=" + _roomId + ", changed=" + changedKeys
                + ", keys=" + VlbsProps.DescribeKeys(roomProps));
        }
    }

    private int MasterActorOf(VlbsRoomDetail detail)
    {
        if (detail.Summary.MasterAccountId != 0)
        {
            return ActorFromAccount(detail.Summary.MasterAccountId);
        }
        for (int i = 0; i < detail.Players.Length; i++)
        {
            if (detail.Players[i].IsMaster)
            {
                return ActorFromAccount(detail.Players[i].AccountId);
            }
        }
        return LocalActorId;
    }

    private void ResetLocalRoom()
    {
        _joined = false;
        _roomId = 0;
        _masterActorId = 0;
        _lastRoomPropsKey = string.Empty;
        _lastRoomProps = null;
        _players.Clear();
        _accounts.Clear();
        _transport.SetRoom(0);
    }

    public VlbsProps BuildRoomProps(VlbsRoomSummary summary, VlbsProps extra)
    {
        VlbsProps props = new VlbsProps();
        props["s"] = summary.Map ?? string.Empty;
        props["pm"] = summary.PreviousMap ?? string.Empty;
        props["ns"] = summary.NextMap ?? string.Empty;
        props["of"] = summary.Of;
        props["ml"] = summary.Ml;
        props["c1"] = summary.C1 != null ? (int[])summary.C1.Clone() : new int[0];
        props["c2"] = summary.C2;
        props["c3"] = summary.C3 ?? string.Empty;
        props["g"] = summary.Mode;
        props["o"] = (byte)summary.OnlyWeaponId;
        props["r"] = summary.Round;
        props[byte.MaxValue] = summary.MaxPlayers;
        if (extra != null)
        {
            foreach (KeyValuePair<object, object> pair in extra)
            {
                props[pair.Key] = pair.Value;
            }
        }
        return props;
    }

    private static string VlbsEventCodecKey(VlbsProps props)
    {
        byte[] bytes = VlbsEventCodec.Encode(props);
        return Convert.ToBase64String(bytes);
    }

    public void SetRoomProps(VlbsProps props)
    {
        if (props == null || props.Count == 0)
        {
            return;
        }
        VlbsProps echo = props.Clone();
        DeliverRoomProps(echo);
        if (!IsLocalMaster())
        {
            Debug.Log("[VLBS] SetRoomProps ignored (not master): room=" + _roomId
                + ", keys=" + VlbsProps.DescribeKeys(props));
            return;
        }
        VlbsProps serverProps = new VlbsProps();
        VlbsProps extraProps = new VlbsProps();
        foreach (KeyValuePair<object, object> pair in props)
        {
            if (IsServerRoomKey(pair.Key))
            {
                serverProps[pair.Key] = pair.Value;
            }
            else
            {
                extraProps[pair.Key] = pair.Value;
            }
        }
        Debug.Log("[VLBS] SetRoomProps: room=" + _roomId + ", master=" + IsLocalMaster()
            + ", keys=" + VlbsProps.DescribeKeys(props) + ", server=" + VlbsProps.DescribeKeys(serverProps)
            + ", extra=" + VlbsProps.DescribeKeys(extraProps));
        if (serverProps.Count > 0)
        {
            SendServerRoomProps(serverProps);
        }
        if (extraProps.Count > 0)
        {
            VlbsProps envelope = new VlbsProps();
            envelope[(byte)253] = 0;
            envelope[(byte)251] = extraProps;
            _transport.SendInternal(envelope);
        }
    }

    private void DeliverRoomProps(VlbsProps props)
    {
        VlbsProps parameters = new VlbsProps();
        parameters[(byte)253] = 0;
        parameters[(byte)251] = props;
        _peer.OnEvent(new VlbsEventData { Code = 253, Parameters = parameters });
    }

    private static bool IsServerRoomKey(object key)
    {
        string name = key as string;
        if (name == null)
        {
            return false;
        }
        switch (name)
        {
            case "s":
            case "pm":
            case "ns":
            case "of":
            case "ml":
            case "c1":
            case "c2":
            case "c3":
            case "g":
            case "o":
            case "r":
                return true;
            default:
                return false;
        }
    }

    private bool IsLocalMaster()
    {
        return _joined && _masterActorId == LocalActorId;
    }

    private void SendServerRoomProps(VlbsProps changed)
    {
        VlbsRoomDetail own = VlbsRoomStore.OwnRoom;
        if (own == null || own.Summary == null)
        {
            return;
        }
        VlbsRoomSettings settings = SettingsFromSummary(own.Summary);
        bool mapChanged = false;
        bool settingsChanged = false;
        foreach (KeyValuePair<object, object> pair in changed)
        {
            string name = pair.Key as string;
            if (name == "s")
            {
                settings.Map = Convert.ToString(pair.Value);
                mapChanged = true;
            }
            else if (name == "pm")
            {
                settings.PreviousMap = Convert.ToString(pair.Value);
                mapChanged = true;
            }
            else if (name == "ns")
            {
                settings.NextMap = Convert.ToString(pair.Value);
                mapChanged = true;
            }
            else if (name == "of")
            {
                settings.Of = Convert.ToBoolean(pair.Value);
                settingsChanged = true;
            }
            else if (name == "ml")
            {
                settings.Ml = Convert.ToByte(pair.Value);
                settingsChanged = true;
            }
            else if (name == "c1")
            {
                settings.C1 = pair.Value as int[] ?? new int[0];
                settingsChanged = true;
            }
            else if (name == "c2")
            {
                settings.C2 = Convert.ToInt32(pair.Value);
                settingsChanged = true;
            }
            else if (name == "c3")
            {
                settings.C3 = Convert.ToString(pair.Value);
                settingsChanged = true;
            }
            else if (name == "g")
            {
                settings.Mode = Convert.ToByte(pair.Value);
                settingsChanged = true;
            }
            else if (name == "o")
            {
                settings.OnlyWeaponId = Convert.ToInt32(pair.Value);
                settingsChanged = true;
            }
            else if (name == "r")
            {
                settings.Round = Convert.ToByte(pair.Value);
                settingsChanged = true;
            }
        }
        if (mapChanged)
        {
            VlbsRoomGateway.SetMap(_roomId, settings, null, LogRoomError);
        }
        if (settingsChanged)
        {
            VlbsRoomGateway.SetSettings(_roomId, settings, null, LogRoomError);
        }
    }

    private static void LogRoomError(string error)
    {
        Debug.LogWarning("[VLBS] Room update failed: " + error);
    }

    public void SetActorProps(int actorId, VlbsProps props)
    {
        if (actorId <= 0 || props == null)
        {
            return;
        }
        Debug.Log("[VLBS] SetActorProps: room=" + _roomId + ", actor=" + actorId
            + ", keys=" + VlbsProps.DescribeKeys(props));
        _peer.VlbsApplyActorProps(actorId, props);
        VlbsProps envelope = new VlbsProps();
        envelope[(byte)253] = actorId;
        envelope[(byte)251] = props;
        _transport.SendInternal(envelope);
    }

    public bool Create(Class202 request)
    {
        VlbsRoomSettings settings = SettingsFromRequest(request);
        return SendRoom(VlbsRoomAction.Create, settings, null, request != null ? request.text164 : string.Empty,
            227, null);
    }

    public bool Join(Class202 request)
    {
        string roomName = request != null ? (request.text164 ?? string.Empty) : string.Empty;
        string password = GetString(request != null ? request.hashtable4 : null, "p", string.Empty);
        return SendRoom(VlbsRoomAction.Join, null, null, roomName, 226, password);
    }

    public bool JoinOrCreate(Class202 request)
    {
        string roomName = request != null ? (request.text164 ?? string.Empty) : string.Empty;
        string password = GetString(request != null ? request.hashtable4 : null, "p", string.Empty);
        return SendRoom(VlbsRoomAction.Join, null, null, roomName, 226, password,
            errorCode => errorCode == VlbsErrorCode.RoomNotFound, () => Create(request));
    }

    public bool JoinRandom(VlbsProps expectedProps, byte expectedMaxPlayers)
    {
        VlbsRoomFilter filter = new VlbsRoomFilter();
        filter.MaxPlayers = expectedMaxPlayers;
        if (expectedProps != null)
        {
            if (expectedProps.ContainsKey("g"))
            {
                byte mode = Convert.ToByte(expectedProps["g"]);
                if (mode < 32)
                {
                    filter.ModeMask = 1u << mode;
                }
            }
            filter.Map = Convert.ToString(expectedProps["s"] ?? string.Empty);
        }
        return SendRoom(VlbsRoomAction.QuickJoin, null, filter, string.Empty, 225, null);
    }

    public void TransferMaster(Class012 target)
    {
        if (target == null || !IsLocalMaster())
        {
            return;
        }
        int accountId = AccountIdForActor(target.Method00620());
        if (accountId == 0)
        {
            return;
        }
        VlbsRoomGateway.TransferMaster(_roomId, accountId, null, LogRoomError);
    }

    public bool Leave(bool becomeInactive)
    {
        if (_roomId == 0)
        {
            return false;
        }
        int roomId = _roomId;
        bool sent = VlbsClient.Instance.SendRoomRequest(VlbsRoomAction.Leave, roomId, 0, false, string.Empty, null, null,
            delegate
            {
                VlbsRoomStore.ClearOwnRoom(roomId);
            },
            delegate
            {
                VlbsRoomStore.ClearOwnRoom(roomId);
            });
        if (!sent)
        {
            VlbsRoomStore.ClearOwnRoom(roomId);
        }
        return true;
    }

    private bool SendRoom(VlbsRoomAction action, VlbsRoomSettings settings, VlbsRoomFilter filter,
        string roomName, byte opcode, string password, Func<VlbsErrorCode, bool> fallbackTest = null, Func<bool> fallback = null)
    {
        bool sent = VlbsClient.Instance.SendRoomRequest(action, 0, 0, false, password ?? string.Empty, filter, settings,
            delegate(VlbsRoomResponse response)
            {
                if (response.Ok)
                {
                    return;
                }
                if (fallbackTest != null && fallback != null && fallbackTest(response.ErrorCode))
                {
                    fallback();
                    return;
                }
                DeliverFailure(opcode, response.ErrorCode);
            },
            delegate(VlbsClientError error)
            {
                DeliverFailure(opcode, error == VlbsClientError.Timeout ? VlbsErrorCode.RateLimited : VlbsErrorCode.NotAvailable);
            },
            roomName ?? string.Empty);
        if (!sent)
        {
            DeliverFailure(opcode, VlbsErrorCode.NotAvailable);
        }
        return sent;
    }

    private void DeliverFailure(byte opcode, VlbsErrorCode code)
    {
        VlbsOperationResponse response = new VlbsOperationResponse
        {
            OperationCode = opcode,
            ReturnCode = (short)(30000 + (int)code),
            DebugMessage = VlbsErrorText.For(code)
        };
        _peer.OnOperationResponse(response);
    }

    private static VlbsRoomSettings SettingsFromRequest(Class202 request)
    {
        VlbsRoomSettings settings = new VlbsRoomSettings();
        if (request == null)
        {
            return settings;
        }
        settings.Name = request.text164 ?? string.Empty;
        VlbsProps props = request.hashtable4;
        if (request.class321_1 != null && request.class321_1.hashtable5 != null)
        {
            props = MergeProps(request.class321_1.hashtable5, props);
        }
        if (props != null)
        {
            settings.Map = GetString(props, "s", string.Empty);
            settings.Mode = GetByte(props, "g", 0);
            settings.OnlyWeaponId = GetByte(props, "o", 0);
            settings.Password = GetString(props, "p", string.Empty);
            settings.Of = Convert.ToBoolean(props["of"] ?? false);
            settings.Ml = GetByte(props, "ml", 0);
            settings.C1 = props["c1"] as int[] ?? new int[0];
            settings.C2 = Convert.ToInt32(props["c2"] ?? 0);
            settings.C3 = GetString(props, "c3", string.Empty);
        }
        if (request.class321_1 != null && request.class321_1.byteValue166 > 0)
        {
            settings.MaxPlayers = request.class321_1.byteValue166;
        }
        if (settings.MaxPlayers == 0)
        {
            settings.MaxPlayers = VlbsConstants.StandardRoomPlayers;
        }
        return settings;
    }

    private static VlbsProps MergeProps(VlbsProps first, VlbsProps second)
    {
        VlbsProps merged = new VlbsProps();
        if (first != null)
        {
            foreach (KeyValuePair<object, object> pair in first)
            {
                merged[pair.Key] = pair.Value;
            }
        }
        if (second != null)
        {
            foreach (KeyValuePair<object, object> pair in second)
            {
                merged[pair.Key] = pair.Value;
            }
        }
        return merged;
    }

    private static VlbsRoomSettings SettingsFromSummary(VlbsRoomSummary summary)
    {
        return new VlbsRoomSettings
        {
            Name = summary.Name ?? string.Empty,
            Mode = summary.Mode,
            Map = summary.Map ?? string.Empty,
            MaxPlayers = summary.MaxPlayers,
            OnlyWeaponId = summary.OnlyWeaponId,
            PreviousMap = summary.PreviousMap ?? string.Empty,
            NextMap = summary.NextMap ?? string.Empty,
            Of = summary.Of,
            Ml = summary.Ml,
            C1 = summary.C1 != null ? (int[])summary.C1.Clone() : new int[0],
            C2 = summary.C2,
            C3 = summary.C3 ?? string.Empty,
            Round = summary.Round
        };
    }

    private static string DescribeChangedKeys(VlbsProps previous, VlbsProps current)
    {
        if (current == null)
        {
            return "-";
        }
        List<string> changed = new List<string>();
        foreach (KeyValuePair<object, object> pair in current)
        {
            object oldValue;
            if (previous == null || !previous.TryGetValue(pair.Key, out oldValue)
                || !RoomPropValuesEqual(oldValue, pair.Value))
            {
                changed.Add(Convert.ToString(pair.Key));
            }
        }
        if (previous != null)
        {
            foreach (object key in previous.Keys)
            {
                if (!current.ContainsKey(key))
                {
                    changed.Add("-" + Convert.ToString(key));
                }
            }
        }
        return changed.Count == 0 ? "-" : string.Join(",", changed.ToArray());
    }

    private static bool RoomPropValuesEqual(object oldValue, object newValue)
    {
        if (Equals(oldValue, newValue))
        {
            return true;
        }
        int[] oldArray = oldValue as int[];
        int[] newArray = newValue as int[];
        if (oldArray == null || newArray == null || oldArray.Length != newArray.Length)
        {
            return false;
        }
        for (int i = 0; i < oldArray.Length; i++)
        {
            if (oldArray[i] != newArray[i])
            {
                return false;
            }
        }
        return true;
    }

    private static string GetString(VlbsProps props, string key, string fallback)
    {
        if (props == null || !props.ContainsKey(key) || props[key] == null)
        {
            return fallback;
        }
        return Convert.ToString(props[key]);
    }

    private static byte GetByte(VlbsProps props, string key, byte fallback)
    {
        if (props == null || !props.ContainsKey(key) || props[key] == null)
        {
            return fallback;
        }
        return Convert.ToByte(props[key]);
    }
}
