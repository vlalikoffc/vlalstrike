using System.Collections.Generic;
using UnityEngine;
using Vlbs.Protocol;

public class MonoBehaviour107 : MonoBehaviour
{
	private readonly HashSet<int> pendingPopups = new HashSet<int>();

	private bool subscribed;

	private void OnEnable()
	{
		Unsubscribe();
		Subscribe();
		ShowExistingRequests();
	}

	private void OnDisable()
	{
		Unsubscribe();
	}

	private void OnDestroy()
	{
		Unsubscribe();
		pendingPopups.Clear();
	}

	private void Subscribe()
	{
		if (subscribed)
		{
			return;
		}
		VlbsSocialStore.FriendRequestNew += OnFriendRequestNew;
		VlbsSocialStore.FriendsChanged += OnFriendsChanged;
		subscribed = true;
	}

	private void Unsubscribe()
	{
		if (!subscribed)
		{
			return;
		}
		VlbsSocialStore.FriendRequestNew -= OnFriendRequestNew;
		VlbsSocialStore.FriendsChanged -= OnFriendsChanged;
		subscribed = false;
	}

	private void OnFriendRequestNew(int accountId, string name)
	{
		ShowRequest(accountId, name);
	}

	private void OnFriendsChanged()
	{
		ShowExistingRequests();
	}

	private void ShowExistingRequests()
	{
		VlbsFriendsSnapshot snapshot = VlbsSocialStore.Friends;
		if (snapshot == null || snapshot.Incoming == null)
		{
			return;
		}
		for (int i = 0; i < snapshot.Incoming.Length; i++)
		{
			VlbsFriendRequestEntry request = snapshot.Incoming[i];
			if (request == null)
			{
				continue;
			}
			string name = VlbsSocialStore.NameOf(request.AccountId, request.Name);
			ShowRequest(request.AccountId, name);
		}
	}

	private void ShowRequest(int accountId, string name)
	{
		if (accountId <= 0 || !pendingPopups.Add(accountId))
		{
			return;
		}
		string title = VlbsLocalization.Get("social_requests_incoming");
		string message = VlbsLocalization.Get("social_friend_request_received") + ": " + (name ?? string.Empty);
		MonoBehaviour316.Method00212(message, title, accountId, OnRequestAnswered);
	}

	private void OnRequestAnswered(bool accepted, object value)
	{
		int accountId = value is int ? (int)value : 0;
		if (accountId <= 0)
		{
			return;
		}
		VlbsSocialGateway.RespondFriendRequest(accountId, accepted, () => pendingPopups.Remove(accountId),
			error =>
			{
				pendingPopups.Remove(accountId);
				MonoBehaviour067.Method00549(error);
			});
	}
}
