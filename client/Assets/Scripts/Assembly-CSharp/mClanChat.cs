using System;
using System.Collections.Generic;
using UnityEngine;
using Vlbs.Protocol;

[Serializable]
public class mClanChat
{
    private const int MaxMessageLength = 200;

    public GameObject panel;
    public MonoBehaviour419 nameLabel;
    public MonoBehaviour180 input;
    public MonoBehaviour145 textList;

    private bool prepared;
    private bool sending;
    private bool shown;
    private int generation;

    public void Prepare()
    {
        if (prepared)
        {
            return;
        }
        prepared = true;
        ClanPanelUi.ConfigureInput(input, "social_chat_placeholder", MaxMessageLength, false);
    }

    public void Show()
    {
        if (!prepared)
        {
            Prepare();
        }
        shown = true;
        if (panel != null)
        {
            panel.SetActive(true);
        }
        if (nameLabel != null)
        {
            nameLabel.Method03820(Class360.DisplayTitle(VlbsSocialStore.Clan));
        }
        RenderHistory();
    }

    public void Hide()
    {
        ClearInput();
        if (panel != null)
        {
            panel.SetActive(false);
        }
    }

    public void Close()
    {
        generation++;
        shown = false;
        CancelSend();
        ClearInput();
        if (textList != null)
        {
            textList.Method00040();
        }
        if (panel != null)
        {
            panel.SetActive(false);
        }
    }

    public void OnConnectionLost()
    {
        generation++;
        shown = false;
        CancelSend();
        ClearInput();
        if (textList != null)
        {
            textList.Method00040();
        }
    }

    public void OnSubmit()
    {
        if (input == null || panel == null || !panel.activeInHierarchy)
        {
            return;
        }
        if (MonoBehaviour180.monoBehaviour180_6 != input || sending)
        {
            return;
        }
        if (!VlbsClient.Instance.IsReady)
        {
            ClanPanelUi.ShowToast(VlbsLocalization.Get("chat_error_not_connected"));
            return;
        }
        string message = input.Method00578();
        if (string.IsNullOrEmpty(message) || message.Trim().Length == 0)
        {
            ClanPanelUi.ShowToast(VlbsLocalization.Get("chat_error_empty"));
            return;
        }
        message = message.Trim();
        int requestGeneration = generation;
        sending = true;
        input.Method00577(string.Empty);
        MonoBehaviour003.Method00336(true, VlbsLocalization.Get("Please wait"));
        VlbsSocialGateway.SendClanChat(
            message,
            sent => FinishSend(requestGeneration, null),
            error => FinishSend(requestGeneration, error));
    }

    public void HandleMessage(VlbsChatMessage message)
    {
        if (message == null || !shown || textList == null)
        {
            return;
        }
        AppendMessage(message);
    }

    public void RenderHistory()
    {
        if (textList == null)
        {
            return;
        }
        textList.Method00040();
        IReadOnlyList<VlbsChatMessage> history = VlbsSocialStore.ClanChat;
        if (history == null)
        {
            return;
        }
        for (int i = 0; i < history.Count; i++)
        {
            AppendMessage(history[i]);
        }
    }

    public void ClearInput()
    {
        if (input != null)
        {
            input.Method00577(string.Empty);
        }
    }

    private void FinishSend(int requestGeneration, string error)
    {
        if (requestGeneration != generation)
        {
            return;
        }
        sending = false;
        MonoBehaviour003.Method00336(false);
        if (string.IsNullOrEmpty(error))
        {
            return;
        }
        if (panel != null && panel.activeInHierarchy)
        {
            ClanPanelUi.ShowToast(error);
        }
    }

    private void CancelSend()
    {
        if (!sending)
        {
            return;
        }
        sending = false;
        MonoBehaviour003.Method00336(false);
    }

    private void AppendMessage(VlbsChatMessage message)
    {
        if (message == null || textList == null)
        {
            return;
        }
        string fallbackName = string.IsNullOrEmpty(message.Name) ? "ID_" + message.AccountId : message.Name;
        string playerName = VlbsSocialStore.NameOf(message.AccountId, fallbackName);
        string time = ClanPanelUi.FormatTimestamp(message.SentAt);
        textList.Method00212(playerName + " (" + time + "): " + (message.Text ?? string.Empty));
    }
}
