using System;
using System.Collections.Generic;
using UnityEngine;
using Vlbs.Protocol;

[Serializable]
public class mClanPlayers
{
    public GameObject panel;
    public MonoBehaviour033 grid;
    public GameObject leavePlayerButton;
    public GameObject deleteClanButton;
    public MonoBehaviour416 statsPanel;
    public MonoBehaviour419 playerStatsNameLabel;
    public MonoBehaviour419 playerStatsIDLabel;
    public MonoBehaviour419 playerStatsLevelLabel;
    public MonoBehaviour419 playerStatsXPLabel;
    public MonoBehaviour419 playerStatsDeathsLabel;
    public MonoBehaviour419 playerStatsKillsLabel;
    public MonoBehaviour419 playerStatsHeadshotLabel;
    public MonoBehaviour419 playerStatsTimeLabel;
    public MonoBehaviour419 playerStatsLastLoginLabel;
    public MonoBehaviour116 container;

    private readonly List<MonoBehaviour116> activeContainers = new List<MonoBehaviour116>();
    private readonly List<MonoBehaviour116> deactiveContainers = new List<MonoBehaviour116>();
    private ClanPlayerBarView playerBar;
    private bool prepared;
    private bool busy;
    private int selectedAccountId;
    private int statsRequestId;
    private ClanPlayerStatsPanel statsView;

    public void Prepare()
    {
        if (prepared || panel == null)
        {
            return;
        }
        playerBar = ClanPanelUi.BuildPlayerBar(panel.transform);
        if (playerBar == null)
        {
            return;
        }
        if (playerBar.InviteClick != null)
        {
            playerBar.InviteClick.value37.AddListener(OnInviteClicked);
        }
        if (playerBar.TransferClick != null)
        {
            playerBar.TransferClick.value37.AddListener(RequestTransferSelected);
        }
        prepared = true;
    }

    public void RefreshList()
    {
        if (grid == null || container == null)
        {
            return;
        }
        if (!prepared)
        {
            Prepare();
        }
        Class360.RefreshFromStore();
        RecycleRows();
        VlbsClanSnapshot clan = VlbsSocialStore.Clan;
        bool inClan = clan != null && clan.InClan;
        int myId = ClanPanelUi.CurrentAccountId();
        bool isLeader = inClan && clan.LeaderId == myId;
        SetActive(leavePlayerButton, inClan && !isLeader);
        SetActive(deleteClanButton, inClan && isLeader);
        if (playerBar != null && playerBar.Root != null)
        {
            playerBar.Root.SetActive(inClan && isLeader);
        }
        if (!inClan)
        {
            HideStats();
            return;
        }
        VlbsClanMember[] members = clan.Members ?? new VlbsClanMember[0];
        bool selectedStillMember = false;
        for (int i = 0; i < members.Length; i++)
        {
            VlbsClanMember member = members[i];
            if (member == null)
            {
                continue;
            }
            MonoBehaviour116 row = TakeRow();
            if (row == null)
            {
                continue;
            }
            row.Method01685(member.AccountId);
            string fallbackName = string.IsNullOrEmpty(member.Name) ? "ID_" + member.AccountId : member.Name;
            string displayName = VlbsSocialStore.NameOf(member.AccountId, fallbackName);
            if (row.monoBehaviour419_82 != null)
            {
                row.monoBehaviour419_82.Method03820(displayName);
            }
            if (member.AccountId == selectedAccountId)
            {
                selectedStillMember = true;
            }
        }
        grid.Method00994(true);
        if (!selectedStillMember)
        {
            HideStats();
        }
    }

    public void SelectPlayer(MonoBehaviour116 row)
    {
        if (row == null)
        {
            return;
        }
        int accountId = row.Method00620();
        selectedAccountId = accountId;
        int requestId = ++statsRequestId;
        string rowName = row.monoBehaviour419_82 != null ? row.monoBehaviour419_82.Method03808() : string.Empty;
        Stats().ShowLoading(accountId, rowName);
        VlbsSocialGateway.GetPlayerInfo(
            accountId,
            info =>
            {
                if (requestId == statsRequestId && selectedAccountId == accountId)
                {
                    Stats().Apply(info);
                }
            },
            error =>
            {
                if (requestId == statsRequestId && selectedAccountId == accountId)
                {
                    ClanPanelUi.ShowToast(error);
                }
            });
    }

    public void HideStats()
    {
        selectedAccountId = 0;
        statsRequestId++;
        Stats().Hide();
    }

    public void OnInviteClicked()
    {
        if (busy || playerBar == null || playerBar.Input == null)
        {
            return;
        }
        VlbsClanSnapshot clan = VlbsSocialStore.Clan;
        if (clan == null || !clan.InClan)
        {
            ClanPanelUi.ShowToast(VlbsLocalization.Get("social_error_not_in_clan"));
            return;
        }
        if (clan.LeaderId != ClanPanelUi.CurrentAccountId())
        {
            ClanPanelUi.ShowToast(VlbsLocalization.Get("social_error_not_clan_leader"));
            return;
        }
        string rawText = playerBar.Input.Method00578();
        int targetId;
        if (string.IsNullOrEmpty(rawText) || !int.TryParse(rawText.Trim(), out targetId) || targetId <= 0)
        {
            ClanPanelUi.ShowToast(VlbsLocalization.Get("social_error_invalid_id"));
            return;
        }
        if (Class360.IsMember(targetId))
        {
            ClanPanelUi.ShowToast(VlbsLocalization.Get("Player is already in clan"));
            return;
        }
        if (Class360.MemberCount() >= Class360.MaxMembers)
        {
            ClanPanelUi.ShowToast(VlbsLocalization.Get("The maximum number of players in the clan"));
            return;
        }
        BeginRequest();
        VlbsSocialGateway.InviteToClan(targetId, () =>
        {
            EndRequest();
            if (playerBar != null && playerBar.Input != null)
            {
                playerBar.Input.Method00577(string.Empty);
            }
            ClanPanelUi.ShowToast(VlbsLocalization.Get("Request has been sent"));
        }, error =>
        {
            EndRequest();
            ClanPanelUi.ShowToast(error);
        });
    }

    public void RequestKickSelected()
    {
        if (busy)
        {
            return;
        }
        if (selectedAccountId == 0)
        {
            ClanPanelUi.ShowToast(VlbsLocalization.Get("Select a Player"));
            return;
        }
        int targetId = selectedAccountId;
        if (targetId == ClanPanelUi.CurrentAccountId())
        {
            ClanPanelUi.ShowToast(VlbsLocalization.Get("social_error_not_allowed"));
            return;
        }
        ClanPanelUi.Confirm("social_confirm_kick", () => ExecuteKick(targetId));
    }

    public void RequestTransferSelected()
    {
        if (busy)
        {
            return;
        }
        if (selectedAccountId == 0)
        {
            ClanPanelUi.ShowToast(VlbsLocalization.Get("Select a Player"));
            return;
        }
        VlbsClanSnapshot clan = VlbsSocialStore.Clan;
        int myId = ClanPanelUi.CurrentAccountId();
        if (clan == null || !clan.InClan)
        {
            ClanPanelUi.ShowToast(VlbsLocalization.Get("social_error_not_in_clan"));
            return;
        }
        if (clan.LeaderId != myId)
        {
            ClanPanelUi.ShowToast(VlbsLocalization.Get("social_error_not_clan_leader"));
            return;
        }
        int targetId = selectedAccountId;
        if (targetId == myId)
        {
            ClanPanelUi.ShowToast(VlbsLocalization.Get("social_error_not_allowed"));
            return;
        }
        ClanPanelUi.Confirm("social_confirm_transfer", () => ExecuteTransfer(targetId));
    }

    public void RequestLeaveClan()
    {
        if (busy)
        {
            return;
        }
        ClanPanelUi.Confirm("social_confirm_leave", ExecuteLeave);
    }

    public void RequestDeleteClan()
    {
        if (busy)
        {
            return;
        }
        ClanPanelUi.Confirm("social_confirm_delete_clan", ExecuteDelete);
    }

    private void ExecuteKick(int targetId)
    {
        BeginRequest();
        VlbsSocialGateway.KickFromClan(targetId, () =>
        {
            EndRequest();
            HideStats();
        }, error =>
        {
            EndRequest();
            ClanPanelUi.ShowToast(error);
        });
    }

    private void ExecuteTransfer(int targetId)
    {
        BeginRequest();
        VlbsSocialGateway.TransferClanLeadership(targetId, () => EndRequest(), error =>
        {
            EndRequest();
            ClanPanelUi.ShowToast(error);
        });
    }

    private void ExecuteLeave()
    {
        BeginRequest();
        VlbsSocialGateway.LeaveClan(() =>
        {
            EndRequest();
            HideStats();
        }, error =>
        {
            EndRequest();
            ClanPanelUi.ShowToast(error);
        });
    }

    private void ExecuteDelete()
    {
        BeginRequest();
        VlbsSocialGateway.DeleteClan(() =>
        {
            EndRequest();
            HideStats();
        }, error =>
        {
            EndRequest();
            ClanPanelUi.ShowToast(error);
        });
    }

    private void BeginRequest()
    {
        busy = true;
        MonoBehaviour003.Method00336(true, VlbsLocalization.Get("Please wait"));
    }

    private void EndRequest()
    {
        if (!busy)
        {
            return;
        }
        busy = false;
        MonoBehaviour003.Method00336(false);
    }

    private ClanPlayerStatsPanel Stats()
    {
        if (statsView == null)
        {
            statsView = new ClanPlayerStatsPanel(statsPanel, playerStatsNameLabel, playerStatsIDLabel,
                playerStatsLevelLabel, playerStatsXPLabel, playerStatsDeathsLabel, playerStatsKillsLabel,
                playerStatsHeadshotLabel, playerStatsTimeLabel, playerStatsLastLoginLabel);
        }
        return statsView;
    }

    private MonoBehaviour116 TakeRow()
    {
        while (deactiveContainers.Count > 0)
        {
            MonoBehaviour116 row = deactiveContainers[0];
            deactiveContainers.RemoveAt(0);
            if (row == null || row.monoBehaviour301_7 == null)
            {
                continue;
            }
            row.monoBehaviour301_7.Method00901().SetActive(true);
            activeContainers.Add(row);
            return row;
        }
        GameObject rowObject = grid.gameObject.Method00992(container.monoBehaviour301_7.Method00901());
        if (rowObject == null)
        {
            return null;
        }
        rowObject.SetActive(true);
        MonoBehaviour116 created = rowObject.GetComponent<MonoBehaviour116>();
        if (created != null)
        {
            activeContainers.Add(created);
        }
        return created;
    }

    private void RecycleRows()
    {
        for (int i = 0; i < activeContainers.Count; i++)
        {
            MonoBehaviour116 row = activeContainers[i];
            if (row != null && row.monoBehaviour301_7 != null)
            {
                row.monoBehaviour301_7.Method00901().SetActive(false);
                deactiveContainers.Add(row);
            }
        }
        activeContainers.Clear();
    }

    private static void SetActive(GameObject target, bool active)
    {
        if (target != null)
        {
            target.SetActive(active);
        }
    }
}
