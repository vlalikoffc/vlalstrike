using UnityEngine;
using Vlbs.Protocol;

public class MonoBehaviour258 : MonoBehaviour
{
    private bool subscribed;

    private void OnEnable()
    {
        Subscribe();
    }

    private void OnDisable()
    {
        Unsubscribe();
    }

    private void OnDestroy()
    {
        Unsubscribe();
    }

    private void Subscribe()
    {
        if (subscribed)
        {
            return;
        }
        subscribed = true;
        VlbsSocialStore.ClanInviteNew += OnClanInviteNew;
        VlbsSocialStore.ClanChanged += OnClanChanged;
    }

    private void Unsubscribe()
    {
        if (!subscribed)
        {
            return;
        }
        subscribed = false;
        VlbsSocialStore.ClanInviteNew -= OnClanInviteNew;
        VlbsSocialStore.ClanChanged -= OnClanChanged;
    }

    private void OnClanChanged()
    {
        Class360.RefreshFromStore();
    }

    private void OnClanInviteNew(VlbsClanInvite invite)
    {
        if (invite == null || invite.ClanId <= 0)
        {
            return;
        }
        VlbsClanSnapshot clan = VlbsSocialStore.Clan;
        if (clan != null && clan.InClan)
        {
            return;
        }
        string title = VlbsLocalization.Get("Clans");
        MonoBehaviour316.Method00212(BuildInviteMessage(invite), title, invite.ClanId, (accepted, value) =>
        {
            RespondInvite(invite.ClanId, accepted);
        });
    }

    private void RespondInvite(int clanId, bool accepted)
    {
        VlbsSocialGateway.RespondClanInvite(clanId, accepted, () =>
        {
            string key = accepted ? "joined the clan" : "declined the request";
            ClanPanelUi.ShowToast(VlbsLocalization.Get(key));
        }, error =>
        {
            ClanPanelUi.ShowToast(error);
        });
    }

    private static string BuildInviteMessage(VlbsClanInvite invite)
    {
        string fallbackName = string.IsNullOrEmpty(invite.InviterName) ? "ID_" + invite.InvitedBy : invite.InviterName;
        string inviter = VlbsSocialStore.NameOf(invite.InvitedBy, fallbackName);
        string clanName = string.IsNullOrEmpty(invite.Tag) ? invite.Name : invite.Tag;
        return string.Format(VlbsLocalization.Get("Your invite {0} to clan {1}. Want to join?"),
            inviter, clanName ?? string.Empty);
    }

    public void AddPlayer()
    {
        if (MonoBehaviour039.class012_2 == null)
        {
            ClanPanelUi.ShowToast(VlbsLocalization.Get("Select a Player"));
            return;
        }
        int targetId = MonoBehaviour039.class012_2.Method05807();
        if (targetId <= 0)
        {
            ClanPanelUi.ShowToast(VlbsLocalization.Get("social_error_invalid_id"));
            return;
        }
        Class360.RefreshFromStore();
        VlbsClanSnapshot clan = VlbsSocialStore.Clan;
        if (clan == null || !clan.InClan)
        {
            ClanPanelUi.ShowToast(VlbsLocalization.Get("social_error_not_in_clan"));
            return;
        }
        if (!Class360.IsLeader(ClanPanelUi.CurrentAccountId()))
        {
            ClanPanelUi.ShowToast(VlbsLocalization.Get("social_error_not_clan_leader"));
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
        VlbsSocialGateway.InviteToClan(targetId, () =>
        {
            ClanPanelUi.ShowToast(VlbsLocalization.Get("Request has been sent"));
        }, error =>
        {
            ClanPanelUi.ShowToast(error);
        });
    }
}
