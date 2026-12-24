using System;
using System.Collections.Generic;
using UnityEngine;
using Vlbs.Protocol;

public class MonoBehaviour197 : MonoBehaviour
{
	private const int MaxFriends = 20;

	public GameObject gameObject85;

	public MonoBehaviour033 monoBehaviour033_5;

	public MonoBehaviour033 monoBehaviour033_6;

	public MonoBehaviour416 monoBehaviour416_16;

	public GameObject gameObject86;

	public MonoBehaviour183 monoBehaviour183_37;

	public MonoBehaviour419 monoBehaviour419_99;

	public MonoBehaviour419 monoBehaviour419_100;

	public MonoBehaviour419 monoBehaviour419_101;

	public MonoBehaviour419 monoBehaviour419_102;

	public MonoBehaviour419 monoBehaviour419_103;

	public MonoBehaviour419 monoBehaviour419_104;

	public MonoBehaviour419 monoBehaviour419_105;

	public MonoBehaviour419 monoBehaviour419_106;

	public MonoBehaviour419 monoBehaviour419_107;

	public GameObject gameObject87;

	public MonoBehaviour419 monoBehaviour419_108;

	public MonoBehaviour419 monoBehaviour419_109;

	public MonoBehaviour419 monoBehaviour419_110;

	public MonoBehaviour419 monoBehaviour419_111;

	public MonoBehaviour419 monoBehaviour419_112;

	public MonoBehaviour419 monoBehaviour419_113;

	public MonoBehaviour419 monoBehaviour419_114;

	public MonoBehaviour311 monoBehaviour311_2;

	public Color color25;
	public Color color26;

	private MonoBehaviour311 monoBehaviour311_3;

	private List<MonoBehaviour311> listOfMonoBehaviour311_1 = new List<MonoBehaviour311>();
	private List<MonoBehaviour311> listOfMonoBehaviour311_2 = new List<MonoBehaviour311>();

	private FriendsAddByIdView addByIdView;

	private int selectedAccountId;

	private void OnEnable()
	{
		Unsubscribe();
		VlbsSocialStore.FriendsChanged += OnFriendsChanged;
		VlbsSocialStore.FriendRequestNew += OnFriendRequestNew;
		VlbsSocialStore.FriendPresence += OnFriendPresence;
		VlbsSocialStore.PlayerNameChanged += OnPlayerNameChanged;
	}

	private void OnDisable()
	{
		Unsubscribe();
	}

	private void OnDestroy()
	{
		Unsubscribe();
	}

	private void Unsubscribe()
	{
		VlbsSocialStore.FriendsChanged -= OnFriendsChanged;
		VlbsSocialStore.FriendRequestNew -= OnFriendRequestNew;
		VlbsSocialStore.FriendPresence -= OnFriendPresence;
		VlbsSocialStore.PlayerNameChanged -= OnPlayerNameChanged;
	}

	private void OnFriendsChanged()
	{
		UpdateList();
		if (selectedAccountId == 0)
		{
			return;
		}
		VlbsFriendEntry entry = FindFriend(selectedAccountId);
		if (entry == null)
		{
			HideStats();
			return;
		}
		UpdateSelectedPresence(entry);
	}

	private void OnFriendRequestNew(int accountId, string name)
	{
		UpdateList();
	}

	private void OnFriendPresence(VlbsFriendEntry entry)
	{
		UpdateList();
		if (entry != null && entry.AccountId == selectedAccountId)
		{
			UpdateSelectedPresence(entry);
		}
	}

	private void OnPlayerNameChanged(int accountId, string name)
	{
		UpdateList();
		if (selectedAccountId == accountId)
		{
			FriendsUiFormat.SetText(monoBehaviour419_99, name);
		}
	}

	public void Open()
	{
		if (!MonoBehaviour047.flag119)
		{
			FriendsUiFormat.ShowError(VlbsLocalization.Get("Connection account"));
			return;
		}
		MonoBehaviour013.Method00549("Friends", true);
		EnsureAddByIdPanel();
		UpdateList();
		VlbsSocialGateway.GetFriends(snapshot => UpdateList(), FriendsUiFormat.ShowError);
	}

	public void Refresh()
	{
		EnsureAddByIdPanel();
		UpdateList();
		VlbsSocialGateway.GetFriends(snapshot => UpdateList(), FriendsUiFormat.ShowError);
	}

	public void DeletePlayer()
	{
		if (selectedAccountId <= 0)
		{
			return;
		}
		int accountId = selectedAccountId;
		string name = VlbsSocialStore.NameOf(accountId, accountId.ToString());
		MonoBehaviour003.Method00338(
			VlbsLocalization.Get("Do you want to remove") + ": " + name,
			VlbsLocalization.Get("Delete"),
			VlbsLocalization.Get("Yes"),
			() => ConfirmRemoveFriend(accountId),
			VlbsLocalization.Get("No"),
			() => MonoBehaviour003.Method00331());
	}

	private void ConfirmRemoveFriend(int accountId)
	{
		MonoBehaviour003.Method00331();
		VlbsSocialGateway.RemoveFriend(accountId, () =>
		{
			HideStats();
			MonoBehaviour067.Method00549(VlbsLocalization.Get("social_friend_removed"));
		}, FriendsUiFormat.ShowError);
	}

	public void Method04050(MonoBehaviour311 monoBehaviour311_4)
	{
		if (monoBehaviour311_4 == null)
		{
			return;
		}
		monoBehaviour311_3 = monoBehaviour311_4;
		selectedAccountId = monoBehaviour311_4.Method00620();
		VlbsFriendEntry friend = FindFriend(selectedAccountId);
		if (monoBehaviour416_16 != null)
		{
			MonoBehaviour013.Method00545(monoBehaviour416_16.Method00901());
		}
		if (gameObject87 != null)
		{
			gameObject87.SetActive(false);
		}
		UpdateSelectedPresence(friend);
		FriendsUiFormat.SetText(monoBehaviour419_99, VlbsSocialStore.NameOf(selectedAccountId, friend != null ? friend.Name : selectedAccountId.ToString()));
		FriendsUiFormat.SetText(monoBehaviour419_100, selectedAccountId.ToString());
		ClearDetailLabels();
		VlbsSocialGateway.GetPlayerInfo(selectedAccountId, ApplyPlayerInfo, FriendsUiFormat.ShowError);
		if (monoBehaviour033_6 != null)
		{
			monoBehaviour033_6.Method00994(true);
		}
	}

	private void ApplyPlayerInfo(VlbsPlayerInfo info)
	{
		if (info == null || info.AccountId != selectedAccountId)
		{
			return;
		}
		FriendsUiFormat.SetText(monoBehaviour419_99, info.Name);
		FriendsUiFormat.SetText(monoBehaviour419_100, info.AccountId.ToString());
		FriendsUiFormat.SetText(monoBehaviour419_101, info.Level.ToString());
		FriendsUiFormat.SetText(monoBehaviour419_102, info.Xp.ToString());
		FriendsUiFormat.SetText(monoBehaviour419_103, info.Deaths.ToString());
		FriendsUiFormat.SetText(monoBehaviour419_104, info.Kills.ToString());
		FriendsUiFormat.SetText(monoBehaviour419_105, info.Headshots.ToString());
		FriendsUiFormat.SetText(monoBehaviour419_106, FriendsUiFormat.PlayTime(info.PlaySeconds));
		FriendsUiFormat.SetText(monoBehaviour419_107, FriendsUiFormat.LastSeen(info.LastSeenAt));
	}

	private void UpdateSelectedPresence(VlbsFriendEntry friend)
	{
		if (monoBehaviour183_37 != null)
		{
			monoBehaviour183_37.Method02946(friend != null && friend.Online ? color25 : color26);
		}
	}

	private void ClearDetailLabels()
	{
		FriendsUiFormat.SetText(monoBehaviour419_101, string.Empty);
		FriendsUiFormat.SetText(monoBehaviour419_102, string.Empty);
		FriendsUiFormat.SetText(monoBehaviour419_103, string.Empty);
		FriendsUiFormat.SetText(monoBehaviour419_104, string.Empty);
		FriendsUiFormat.SetText(monoBehaviour419_105, string.Empty);
		FriendsUiFormat.SetText(monoBehaviour419_106, string.Empty);
		FriendsUiFormat.SetText(monoBehaviour419_107, string.Empty);
	}

	private void HideStats()
	{
		selectedAccountId = 0;
		monoBehaviour311_3 = null;
		if (monoBehaviour416_16 != null)
		{
			monoBehaviour416_16.Method00901().SetActive(false);
		}
	}

	private void EnsureAddByIdPanel()
	{
		if (addByIdView != null)
		{
			return;
		}
		Transform parent = gameObject85 != null ? gameObject85.transform : transform;
		addByIdView = FriendsAddByIdLayout.Build(parent);
		if (addByIdView != null && addByIdView.SubmitClick != null && addByIdView.SubmitClick.value37 != null)
		{
			addByIdView.SubmitClick.value37.AddListener(addByIdView.Submit);
		}
	}

	public void UpdateList()
	{
		if (monoBehaviour033_5 == null || monoBehaviour311_2 == null)
		{
			return;
		}
		Method04046();
		VlbsFriendEntry[] friends = GetFriends();
		for (int i = 0; i < friends.Length; i++)
		{
			if (friends[i] == null)
			{
				continue;
			}
			MonoBehaviour311 row = Method04041();
			if (row != null)
			{
				row.Bind(friends[i]);
			}
		}
		monoBehaviour033_5.Method00994(true);
		UpdateSummary(friends);
	}

	private void UpdateSummary(VlbsFriendEntry[] friends)
	{
		if (monoBehaviour419_114 == null)
		{
			return;
		}
		if (!MonoBehaviour047.flag119)
		{
			monoBehaviour419_114.Method03820(VlbsLocalization.Get("Connection account"));
			return;
		}
		int online = 0;
		int playing = 0;
		for (int i = 0; i < friends.Length; i++)
		{
			if (friends[i] == null)
			{
				continue;
			}
			if (friends[i].Online)
			{
				online++;
			}
			if (friends[i].Playing)
			{
				playing++;
			}
		}
		string text = VlbsLocalization.Get("Friends") + ": " + friends.Length + "/" + MaxFriends;
		text += "\n" + VlbsLocalization.Get("Online") + ": " + online + "/" + friends.Length;
		text += "\n" + VlbsLocalization.Get("Play in server") + ": " + playing + "/" + online;
		VlbsFriendsSnapshot snapshot = VlbsSocialStore.Friends;
		int incoming = snapshot != null && snapshot.Incoming != null ? snapshot.Incoming.Length : 0;
		if (incoming > 0)
		{
			text += "\n" + VlbsLocalization.Get("social_requests_incoming") + ": " + incoming;
		}
		monoBehaviour419_114.Method03820(text);
	}

	private VlbsFriendEntry[] GetFriends()
	{
		VlbsFriendsSnapshot snapshot = VlbsSocialStore.Friends;
		if (snapshot == null || snapshot.Friends == null)
		{
			return new VlbsFriendEntry[0];
		}
		return snapshot.Friends;
	}

	private VlbsFriendEntry FindFriend(int accountId)
	{
		VlbsFriendEntry[] friends = GetFriends();
		for (int i = 0; i < friends.Length; i++)
		{
			if (friends[i] != null && friends[i].AccountId == accountId)
			{
				return friends[i];
			}
		}
		return null;
	}

	private MonoBehaviour311 Method04041()
	{
		if (listOfMonoBehaviour311_2.Count != 0)
		{
			MonoBehaviour311 pooled = listOfMonoBehaviour311_2[0];
			listOfMonoBehaviour311_2.RemoveAt(0);
			pooled.monoBehaviour301_15.Method00901().SetActive(true);
			listOfMonoBehaviour311_1.Add(pooled);
			return pooled;
		}
		if (monoBehaviour311_2.monoBehaviour301_15 == null)
		{
			return null;
		}
		GameObject clone = monoBehaviour033_5.gameObject.Method00992(monoBehaviour311_2.monoBehaviour301_15.Method00901());
		if (clone == null)
		{
			return null;
		}
		clone.SetActive(true);
		MonoBehaviour311 row = clone.GetComponent<MonoBehaviour311>();
		if (row != null)
		{
			listOfMonoBehaviour311_1.Add(row);
		}
		return row;
	}

	private void Method04046()
	{
		for (int i = 0; i < listOfMonoBehaviour311_1.Count; i++)
		{
			MonoBehaviour311 row = listOfMonoBehaviour311_1[i];
			if (row == null || row.monoBehaviour301_15 == null)
			{
				continue;
			}
			row.monoBehaviour301_15.Method00901().SetActive(false);
			listOfMonoBehaviour311_2.Add(row);
		}
		listOfMonoBehaviour311_1.Clear();
	}
}
