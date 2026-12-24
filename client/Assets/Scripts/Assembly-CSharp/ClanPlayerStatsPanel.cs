using UnityEngine;
using Vlbs.Protocol;

public sealed class ClanPlayerStatsPanel
{
    private readonly MonoBehaviour416 statsPanel;
    private readonly MonoBehaviour419 nameLabel;
    private readonly MonoBehaviour419 idLabel;
    private readonly MonoBehaviour419 levelLabel;
    private readonly MonoBehaviour419 xpLabel;
    private readonly MonoBehaviour419 deathsLabel;
    private readonly MonoBehaviour419 killsLabel;
    private readonly MonoBehaviour419 headshotLabel;
    private readonly MonoBehaviour419 timeLabel;
    private readonly MonoBehaviour419 lastLoginLabel;

    public ClanPlayerStatsPanel(MonoBehaviour416 statsPanel, MonoBehaviour419 nameLabel, MonoBehaviour419 idLabel,
        MonoBehaviour419 levelLabel, MonoBehaviour419 xpLabel, MonoBehaviour419 deathsLabel, MonoBehaviour419 killsLabel,
        MonoBehaviour419 headshotLabel, MonoBehaviour419 timeLabel, MonoBehaviour419 lastLoginLabel)
    {
        this.statsPanel = statsPanel;
        this.nameLabel = nameLabel;
        this.idLabel = idLabel;
        this.levelLabel = levelLabel;
        this.xpLabel = xpLabel;
        this.deathsLabel = deathsLabel;
        this.killsLabel = killsLabel;
        this.headshotLabel = headshotLabel;
        this.timeLabel = timeLabel;
        this.lastLoginLabel = lastLoginLabel;
    }

    public void ShowLoading(int accountId, string rowName)
    {
        Show();
        SetLabel(nameLabel, VlbsSocialStore.NameOf(accountId, rowName));
        SetLabel(idLabel, accountId.ToString());
        SetLabel(levelLabel, string.Empty);
        SetLabel(xpLabel, string.Empty);
        SetLabel(deathsLabel, string.Empty);
        SetLabel(killsLabel, string.Empty);
        SetLabel(headshotLabel, string.Empty);
        SetLabel(timeLabel, string.Empty);
        SetLabel(lastLoginLabel, string.Empty);
    }

    public void Apply(VlbsPlayerInfo info)
    {
        if (info == null)
        {
            return;
        }
        string fallbackName = string.IsNullOrEmpty(info.Name) ? "ID_" + info.AccountId : info.Name;
        SetLabel(nameLabel, VlbsSocialStore.NameOf(info.AccountId, fallbackName));
        SetLabel(idLabel, info.AccountId.ToString());
        SetLabel(levelLabel, info.Level.ToString());
        SetLabel(xpLabel, info.Xp.ToString());
        SetLabel(deathsLabel, info.Deaths.ToString());
        SetLabel(killsLabel, info.Kills.ToString());
        SetLabel(headshotLabel, info.Headshots.ToString());
        SetLabel(timeLabel, ClanPanelUi.FormatDuration(info.PlaySeconds));
        SetLabel(lastLoginLabel, ClanPanelUi.FormatDate(info.LastSeenAt));
    }

    public void Hide()
    {
        if (statsPanel != null)
        {
            statsPanel.Method00901().SetActive(false);
        }
    }

    private void Show()
    {
        if (statsPanel != null)
        {
            MonoBehaviour013.Method00545(statsPanel.Method00901());
        }
    }

    private static void SetLabel(MonoBehaviour419 label, string text)
    {
        if (label != null)
        {
            label.Method03820(text ?? string.Empty);
        }
    }
}
