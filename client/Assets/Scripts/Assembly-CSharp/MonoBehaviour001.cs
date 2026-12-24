using System.Collections.Generic;
using UnityEngine;
using Vlbs.Protocol;

public class MonoBehaviour001 : MonoBehaviour
{
	private const int MaxRenderedMessages = 200;

	public MonoBehaviour180 monoBehaviour180_1;

	public MonoBehaviour145 monoBehaviour145_1;

	private bool isOpen;

	private bool subscribed;

	private bool sending;

	private void OnDestroy()
	{
		Unsubscribe();
	}

	private void Update()
	{
		if (!isOpen || MonoBehaviour047.flag119)
		{
			return;
		}
		if (monoBehaviour145_1 != null)
		{
			monoBehaviour145_1.Method00040();
		}
		ShowError(VlbsLocalization.Get("chat_error_not_connected"));
		Close();
	}

	public void Open()
	{
		if (!MonoBehaviour047.flag119)
		{
			ShowError(VlbsLocalization.Get("Connection account"));
			return;
		}
		MonoBehaviour013.Method00549("GlobalChat", true);
		isOpen = true;
		sending = false;
		if (monoBehaviour145_1 != null)
		{
			monoBehaviour145_1.number313 = MaxRenderedMessages;
		}
		Subscribe();
		RebuildList();
		VlbsChatGateway.Open();
	}

	public void Close()
	{
		isOpen = false;
		sending = false;
		Unsubscribe();
	}

	public void OnSubmit()
	{
		if (!isOpen || sending || monoBehaviour180_1 == null)
		{
			return;
		}
		string text = monoBehaviour180_1.TextProp34 ?? string.Empty;
		if (text.Trim().Length == 0)
		{
			ShowError(VlbsLocalization.Get("chat_error_empty"));
			return;
		}
		sending = true;
		VlbsChatGateway.Send(text, OnSendSuccess, OnSendError);
	}

	private void OnSendSuccess()
	{
		sending = false;
		if (monoBehaviour180_1 != null)
		{
			monoBehaviour180_1.TextProp34 = string.Empty;
		}
	}

	private void OnSendError(string error)
	{
		sending = false;
		ShowError(error);
	}

	private void Subscribe()
	{
		if (subscribed)
		{
			return;
		}
		VlbsChatGateway.MessageAdded += OnMessageAdded;
		VlbsChatGateway.HistoryReady += OnHistoryReady;
		subscribed = true;
	}

	private void Unsubscribe()
	{
		if (!subscribed)
		{
			return;
		}
		VlbsChatGateway.MessageAdded -= OnMessageAdded;
		VlbsChatGateway.HistoryReady -= OnHistoryReady;
		subscribed = false;
	}

	private void OnMessageAdded(VlbsChatMessage message)
	{
		if (monoBehaviour145_1 != null)
		{
			monoBehaviour145_1.Method00212(FormatMessage(message));
		}
	}

	private void OnHistoryReady()
	{
		RebuildList();
	}

	private void RebuildList()
	{
		if (monoBehaviour145_1 == null)
		{
			return;
		}
		monoBehaviour145_1.Method00040();
		List<VlbsChatMessage> messages = VlbsChatGateway.Messages;
		for (int i = 0; i < messages.Count; i++)
		{
			monoBehaviour145_1.Method00212(FormatMessage(messages[i]));
		}
	}

	private static string FormatMessage(VlbsChatMessage message)
	{
		if (message == null)
		{
			return string.Empty;
		}
		string name = VlbsSocialStore.NameOf(message.AccountId, message.Name);
		if (string.IsNullOrEmpty(name))
		{
			name = "#" + message.AccountId;
		}
		string text = (message.Text ?? string.Empty).Replace("\n", " ");
		return name + ": " + text;
	}

	private static void ShowError(string error)
	{
		if (!string.IsNullOrEmpty(error))
		{
			MonoBehaviour067.Method00549(error);
		}
	}
}
