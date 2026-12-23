using System;
using System.Collections.Generic;
using UnityEngine;
using Vlbs.Protocol;

public static class VlbsSocialStore
{
    private const int MaxClanChatMessages = 200;

    private static readonly Dictionary<int, VlbsFriendEntry> _friendEntries = new Dictionary<int, VlbsFriendEntry>();
    private static readonly Dictionary<int, string> _names = new Dictionary<int, string>();
    private static readonly List<VlbsChatMessage> _clanChat = new List<VlbsChatMessage>();

    private static VlbsFriendsSnapshot _friends;
    private static VlbsClanSnapshot _clan;
    private static ulong _friendsRevision;
    private static ulong _clanRevision;
    private static bool _hasFriends;
    private static bool _hasClan;
    private static int _clanChatClanId;

    public static event Action FriendsChanged;
    public static event Action ClanChanged;
    public static event Action<int, string> FriendRequestNew;
    public static event Action<VlbsFriendEntry> FriendPresence;
    public static event Action<int, string> PlayerNameChanged;
    public static event Action<VlbsClanInvite> ClanInviteNew;
    public static event Action<VlbsChatMessage> ClanChatMessage;

    public static VlbsFriendsSnapshot Friends { get { return _friends; } }
    public static VlbsClanSnapshot Clan { get { return _clan; } }
    public static IReadOnlyList<VlbsChatMessage> ClanChat { get { return _clanChat; } }
    public static ulong FriendsRevision { get { return _friendsRevision; } }
    public static ulong ClanRevision { get { return _clanRevision; } }
    public static bool HasFriends { get { return _hasFriends; } }
    public static bool HasClan { get { return _hasClan; } }
    public static string ClanTag { get { return _clan != null && _clan.InClan ? (_clan.Tag ?? string.Empty) : string.Empty; } }

    public static string NameOf(int accountId, string fallback)
    {
        string name;
        if (_names.TryGetValue(accountId, out name) && !string.IsNullOrEmpty(name)) return name;
        return fallback ?? string.Empty;
    }

    public static void ApplyFriends(VlbsFriendsSnapshot snapshot)
    {
        if (snapshot == null || (_hasFriends && snapshot.Revision < _friendsRevision)) return;
        _friends = snapshot;
        _friendsRevision = snapshot.Revision;
        _hasFriends = true;
        _friendEntries.Clear();
        VlbsFriendEntry[] entries = snapshot.Friends ?? new VlbsFriendEntry[0];
        for (int i = 0; i < entries.Length; i++)
        {
            VlbsFriendEntry entry = entries[i];
            if (entry == null) continue;
            _friendEntries[entry.AccountId] = entry;
            RememberName(entry.AccountId, entry.Name);
        }
        RememberRequestNames(snapshot.Incoming);
        RememberRequestNames(snapshot.Outgoing);
        WriteAccountFriends(CurrentAccountData());
        Raise(FriendsChanged);
    }

    public static void ApplyClan(VlbsClanSnapshot snapshot)
    {
        if (snapshot == null || (_hasClan && snapshot.Revision < _clanRevision)) return;
        _clan = snapshot;
        _clanRevision = snapshot.Revision;
        _hasClan = true;
        if (!snapshot.InClan || snapshot.ClanId != _clanChatClanId)
        {
            _clanChat.Clear();
            _clanChatClanId = snapshot.InClan ? snapshot.ClanId : 0;
        }
        VlbsClanMember[] members = snapshot.Members ?? new VlbsClanMember[0];
        for (int i = 0; i < members.Length; i++)
        {
            if (members[i] != null) RememberName(members[i].AccountId, members[i].Name);
        }
        WriteAccountClan(CurrentAccountData());
        Raise(ClanChanged);
    }

    public static void ApplySync(VlbsSocialSync sync)
    {
        if (sync == null) return;
        switch ((VlbsSocialEvent)sync.Event)
        {
            case VlbsSocialEvent.FriendsChanged:
                if (sync.Friends != null) ApplyFriends(sync.Friends);
                break;
            case VlbsSocialEvent.FriendRequestNew:
                RememberName(sync.AccountId, sync.Name);
                InvokeTwo(FriendRequestNew, sync.AccountId, sync.Name ?? string.Empty);
                break;
            case VlbsSocialEvent.FriendPresence:
                ApplyPresence(sync);
                break;
            case VlbsSocialEvent.PlayerNameChanged:
                ApplyNameChanged(sync);
                break;
            case VlbsSocialEvent.ClanChanged:
                if (sync.Clan != null) ApplyClan(sync.Clan);
                break;
            case VlbsSocialEvent.ClanInviteNew:
                if (sync.Invite != null)
                {
                    AddClanInvite(sync.Invite);
                    InvokeOne(ClanInviteNew, sync.Invite);
                }
                break;
            case VlbsSocialEvent.ClanChatMessage:
                if (sync.Chat != null) AddClanChatMessage(sync.Chat);
                break;
        }
    }

    public static void AddClanChatMessage(VlbsChatMessage message)
    {
        if (InsertClanChat(message)) InvokeOne(ClanChatMessage, message);
    }

    public static void ApplyClanChatHistory(VlbsChatMessage[] history)
    {
        if (history == null) return;
        for (int i = 0; i < history.Length; i++) InsertClanChat(history[i]);
    }

    public static void WriteAccountFriends(AccountData data)
    {
        if (data == null) return;
        if (data.Friends == null) data.Friends = new List<int>();
        data.Friends.Clear();
        if (_friends == null || _friends.Friends == null) return;
        for (int i = 0; i < _friends.Friends.Length; i++)
        {
            if (_friends.Friends[i] != null) data.Friends.Add(_friends.Friends[i].AccountId);
        }
    }

    public static void WriteAccountClan(AccountData data)
    {
        if (data != null) data.Clan = CryptoString.Method00074(ClanTag);
    }

    public static void Reset()
    {
        _friends = null;
        _clan = null;
        _friendsRevision = 0;
        _clanRevision = 0;
        _hasFriends = false;
        _hasClan = false;
        _clanChatClanId = 0;
        _friendEntries.Clear();
        _names.Clear();
        _clanChat.Clear();
    }

    private static void ApplyPresence(VlbsSocialSync sync)
    {
        RememberName(sync.AccountId, sync.Name);
        VlbsFriendEntry entry;
        if (!_friendEntries.TryGetValue(sync.AccountId, out entry) || entry == null)
        {
            entry = new VlbsFriendEntry { AccountId = sync.AccountId };
        }
        entry.Online = sync.Online;
        entry.Playing = sync.Playing;
        entry.LastSeenAt = sync.LastSeenAt;
        if (!string.IsNullOrEmpty(sync.Name)) entry.Name = sync.Name;
        InvokeOne(FriendPresence, entry);
    }

    private static void ApplyNameChanged(VlbsSocialSync sync)
    {
        string name = sync.Name ?? string.Empty;
        RememberName(sync.AccountId, name);
        VlbsFriendEntry friend;
        if (_friendEntries.TryGetValue(sync.AccountId, out friend) && friend != null) friend.Name = name;
        RenameRequests(_friends == null ? null : _friends.Incoming, sync.AccountId, name);
        RenameRequests(_friends == null ? null : _friends.Outgoing, sync.AccountId, name);
        RenameClanMembers(sync.AccountId, name);
        InvokeTwo(PlayerNameChanged, sync.AccountId, name);
    }

    private static void RenameRequests(VlbsFriendRequestEntry[] requests, int accountId, string name)
    {
        if (requests == null) return;
        for (int i = 0; i < requests.Length; i++)
        {
            if (requests[i] != null && requests[i].AccountId == accountId) requests[i].Name = name;
        }
    }

    private static void RenameClanMembers(int accountId, string name)
    {
        if (_clan == null || _clan.Members == null) return;
        for (int i = 0; i < _clan.Members.Length; i++)
        {
            VlbsClanMember member = _clan.Members[i];
            if (member != null && member.AccountId == accountId) member.Name = name;
        }
    }

    private static void AddClanInvite(VlbsClanInvite invite)
    {
        if (_clan == null || _clan.InClan) return;
        VlbsClanInvite[] invites = _clan.Invites ?? new VlbsClanInvite[0];
        for (int i = 0; i < invites.Length; i++)
        {
            if (invites[i] != null && invites[i].ClanId == invite.ClanId)
            {
                invites[i] = invite;
                return;
            }
        }
        VlbsClanInvite[] updated = new VlbsClanInvite[invites.Length + 1];
        Array.Copy(invites, updated, invites.Length);
        updated[invites.Length] = invite;
        _clan.Invites = updated;
    }

    private static bool InsertClanChat(VlbsChatMessage message)
    {
        if (message == null) return false;
        for (int i = 0; i < _clanChat.Count; i++)
        {
            if (_clanChat[i].Id == message.Id) return false;
        }
        int index = _clanChat.Count;
        while (index > 0 && _clanChat[index - 1].Id > message.Id) index--;
        _clanChat.Insert(index, message);
        while (_clanChat.Count > MaxClanChatMessages) _clanChat.RemoveAt(0);
        return true;
    }

    private static void RememberRequestNames(VlbsFriendRequestEntry[] requests)
    {
        if (requests == null) return;
        for (int i = 0; i < requests.Length; i++)
        {
            if (requests[i] != null) RememberName(requests[i].AccountId, requests[i].Name);
        }
    }

    private static void RememberName(int accountId, string name)
    {
        if (accountId != 0 && !string.IsNullOrEmpty(name)) _names[accountId] = name;
    }

    private static AccountData CurrentAccountData()
    {
        MonoBehaviour047 holder = MonoBehaviour047.monoBehaviour047_1;
        return holder == null ? null : holder.accountData1;
    }

    private static void InvokeOne<T>(Action<T> handler, T value)
    {
        if (handler == null) return;
        try
        {
            handler(value);
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
        }
    }

    private static void InvokeTwo<TFirst, TSecond>(Action<TFirst, TSecond> handler, TFirst first, TSecond second)
    {
        if (handler == null) return;
        try
        {
            handler(first, second);
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
        }
    }

    private static void Raise(Action handler)
    {
        if (handler == null) return;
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
