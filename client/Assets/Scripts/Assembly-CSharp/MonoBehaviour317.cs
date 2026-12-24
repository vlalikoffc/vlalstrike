using UnityEngine;
using Vlbs.Protocol;

public class MonoBehaviour317 : MonoBehaviour
{
    public mClanCreate mClanCreate1;
    public mClanChat mClanChat1;
    public mClanPlayers mClanPlayers1;

    private bool opened;
    private bool subscribed;
    private bool openRequestInFlight;
    private int currentClanId;
    private VlbsClient subscribedClient;

    private void Awake()
    {
        PreparePanels();
    }

    private void OnDestroy()
    {
        Unsubscribe();
        if (mClanChat1 != null)
        {
            mClanChat1.Close();
        }
    }

    public void Open()
    {
        if (!VlbsClient.Instance.IsReady)
        {
            ClanPanelUi.ShowToast(VlbsLocalization.Get("Connection account"));
            return;
        }
        MonoBehaviour013.Method00549("Clan", true);
        opened = true;
        Subscribe();
        PreparePanels();
        Class360.RefreshFromStore();
        currentClanId = CurrentClanId();
        ApplyView(false);
        openRequestInFlight = true;
        VlbsSocialGateway.GetClan(snapshot =>
        {
            openRequestInFlight = false;
            Class360.RefreshFromStore();
            currentClanId = CurrentClanId();
            ApplyView(PlayersViewActive());
            if (mClanChat1 != null)
            {
                mClanChat1.RenderHistory();
            }
        }, error =>
        {
            openRequestInFlight = false;
            if (opened)
            {
                ClanPanelUi.ShowToast(error);
            }
        });
    }

    public void Close()
    {
        opened = false;
        openRequestInFlight = false;
        Unsubscribe();
        if (mClanChat1 != null)
        {
            mClanChat1.Close();
        }
        if (mClanPlayers1 != null)
        {
            mClanPlayers1.HideStats();
        }
    }

    public void OnCreateClan()
    {
        if (mClanCreate1 != null)
        {
            mClanCreate1.OnSubmit(HandleCreateClan);
        }
    }

    public void OpenPlayers()
    {
        if (!VlbsClient.Instance.IsReady)
        {
            ClanPanelUi.ShowToast(VlbsLocalization.Get("Connection account"));
            return;
        }
        Class360.RefreshFromStore();
        if (!Class360.InClan)
        {
            return;
        }
        opened = true;
        Subscribe();
        ApplyView(true);
    }

    public void DeletePlayer()
    {
        if (mClanPlayers1 != null)
        {
            mClanPlayers1.RequestKickSelected();
        }
    }

    public void DeleteClan()
    {
        if (mClanPlayers1 != null)
        {
            mClanPlayers1.RequestDeleteClan();
        }
    }

    public void LeaveClan()
    {
        if (mClanPlayers1 != null)
        {
            mClanPlayers1.RequestLeaveClan();
        }
    }

    public void Method04050(MonoBehaviour116 row)
    {
        if (mClanPlayers1 != null)
        {
            mClanPlayers1.SelectPlayer(row);
        }
    }

    public void OnSubmit()
    {
        if (mClanCreate1 != null && mClanCreate1.panel != null && mClanCreate1.panel.activeInHierarchy)
        {
            mClanCreate1.OnSubmit(HandleCreateClan);
            return;
        }
        if (mClanChat1 != null && mClanChat1.panel != null && mClanChat1.panel.activeInHierarchy)
        {
            mClanChat1.OnSubmit();
        }
    }

    private void HandleCreateClan(string tag, string name)
    {
        VlbsSocialGateway.CreateClan(tag, name, () =>
        {
            if (mClanCreate1 != null)
            {
                mClanCreate1.Finish();
                mClanCreate1.ClearInputs();
            }
            Class360.RefreshFromStore();
            ApplyView(false);
            if (mClanChat1 != null)
            {
                mClanChat1.RenderHistory();
            }
        }, error =>
        {
            if (mClanCreate1 != null)
            {
                mClanCreate1.Finish();
            }
            ClanPanelUi.ShowToast(error);
        });
    }

    private void OnClanChanged()
    {
        Class360.RefreshFromStore();
        int clanId = CurrentClanId();
        bool entered = clanId != 0 && clanId != currentClanId;
        currentClanId = clanId;
        ApplyView(PlayersViewActive());
        if (entered && !openRequestInFlight)
        {
            RequestHistory();
        }
    }

    private void OnClanChatMessage(VlbsChatMessage message)
    {
        if (mClanChat1 != null)
        {
            mClanChat1.HandleMessage(message);
        }
    }

    private void OnConnectionLost(VlbsClientError error)
    {
        openRequestInFlight = false;
        currentClanId = 0;
        Class360.RefreshFromStore();
        if (mClanChat1 != null)
        {
            mClanChat1.OnConnectionLost();
        }
        if (mClanPlayers1 != null)
        {
            mClanPlayers1.HideStats();
        }
        ApplyView(false);
    }

    private void RequestHistory()
    {
        VlbsSocialGateway.GetClanChatHistory(0, history =>
        {
            if (opened && mClanChat1 != null)
            {
                mClanChat1.RenderHistory();
            }
        }, error =>
        {
            if (opened && Class360.InClan)
            {
                ClanPanelUi.ShowToast(error);
            }
        });
    }

    private void ApplyView(bool showPlayers)
    {
        if (mClanCreate1 == null || mClanChat1 == null || mClanPlayers1 == null)
        {
            return;
        }
        if (!Class360.InClan)
        {
            SetPanel(mClanCreate1.panel, true);
            mClanChat1.Hide();
            SetPanel(mClanPlayers1.panel, false);
            mClanPlayers1.HideStats();
            return;
        }
        SetPanel(mClanCreate1.panel, false);
        if (showPlayers)
        {
            mClanChat1.Hide();
            SetPanel(mClanPlayers1.panel, true);
            mClanPlayers1.Prepare();
            mClanPlayers1.RefreshList();
            return;
        }
        SetPanel(mClanPlayers1.panel, false);
        mClanPlayers1.HideStats();
        mClanChat1.Show();
    }

    private void PreparePanels()
    {
        if (mClanCreate1 != null)
        {
            mClanCreate1.Prepare();
        }
        if (mClanChat1 != null)
        {
            mClanChat1.Prepare();
        }
        if (mClanPlayers1 != null)
        {
            mClanPlayers1.Prepare();
        }
    }

    private bool PlayersViewActive()
    {
        return mClanPlayers1 != null && mClanPlayers1.panel != null && mClanPlayers1.panel.activeSelf;
    }

    private void Subscribe()
    {
        if (subscribed)
        {
            return;
        }
        subscribed = true;
        VlbsSocialStore.ClanChanged += OnClanChanged;
        VlbsSocialStore.ClanChatMessage += OnClanChatMessage;
        subscribedClient = VlbsClient.Instance;
        if (subscribedClient != null)
        {
            subscribedClient.ConnectionLost += OnConnectionLost;
        }
    }

    private void Unsubscribe()
    {
        if (!subscribed)
        {
            return;
        }
        subscribed = false;
        VlbsSocialStore.ClanChanged -= OnClanChanged;
        VlbsSocialStore.ClanChatMessage -= OnClanChatMessage;
        if (subscribedClient != null)
        {
            subscribedClient.ConnectionLost -= OnConnectionLost;
            subscribedClient = null;
        }
    }

    private static int CurrentClanId()
    {
        VlbsClanSnapshot clan = VlbsSocialStore.Clan;
        return clan != null && clan.InClan ? clan.ClanId : 0;
    }

    private static void SetPanel(GameObject panel, bool active)
    {
        if (panel != null)
        {
            panel.SetActive(active);
        }
    }
}
