using System;
using System.Collections.Generic;
using System.Threading;
using Vlbs.Protocol;
using Vlbs.Server.Menu;
using Vlbs.Server.Storage;
using Xunit;

namespace Vlbs.Tests
{
    public class MenuSyncIntegrationTests
    {
        [Fact]
        public void SecondPeer_ReceivesProfileSync_AndRegistryTracksPeers()
        {
            using TestServer server = TestServer.Start(withMenu: true);
            TestClient first = MenuIntegrationSupport.Connect(server.Port);
            TestClient second = MenuIntegrationSupport.Connect(server.Port);
            try
            {
                VlbsProfile start = MenuIntegrationSupport.Register(first, "sync", "Синхрон").Profile;
                long accountId = start.AccountId;
                VlbsAuthResult login = MenuIntegrationSupport.Login(second, "sync");
                Assert.True(login.Ok);
                Assert.Equal(accountId, login.Profile.AccountId);

                Assert.True(server.Registry.IsOnline(accountId));
                IReadOnlyList<int> peers = server.Registry.PeersOf(accountId);
                Assert.Equal(2, peers.Count);
                Assert.NotEqual(peers[0], peers[1]);
                IReadOnlyList<int> others = server.Registry.OnlinePeersExcept(peers[0]);
                Assert.Single(others);
                Assert.Equal(peers[1], others[0]);
                Assert.DoesNotContain(peers[0], others);

                VlbsMenuResponse bought = MenuIntegrationSupport.SendMenu(first, MenuIntegrationSupport.Request(
                    VlbsMenuAction.BuyWeapon, 201, itemId: 5));
                Assert.True(bought.Ok);
                VlbsProfileSync sync = second.Expect(VlbsPacketType.ProfileSync).As<VlbsProfileSync>();
                Assert.Equal(bought.Profile.Revision, sync.Revision);
                Assert.Equal(accountId, sync.Profile.AccountId);
                Assert.Equal(bought.Profile.Money, sync.Profile.Money);
                Assert.True(MenuIntegrationSupport.IsOwned(sync.Profile, 5));

                VlbsMenuResponse failed = MenuIntegrationSupport.SendMenu(first, MenuIntegrationSupport.Request(
                    VlbsMenuAction.BuyWeapon, 202, itemId: 5));
                Assert.False(failed.Ok);
                Assert.Equal(VlbsErrorCode.AlreadyOwned, failed.ErrorCode);

                // Ошибка не шлёт sync: у второго peer'а следующим пакетом идёт только его собственный ответ.
                VlbsMenuResponse refresh = MenuIntegrationSupport.SendMenu(second, MenuIntegrationSupport.Request(
                    VlbsMenuAction.RefreshProfile, 203));
                Assert.True(refresh.Ok);
                Assert.Equal(bought.Profile.Money, refresh.Profile.Money);

                second.Dispose();
                Assert.True(SpinWait.SpinUntil(() => server.Registry.PeersOf(accountId).Count == 1, 3000),
                    "peer не отцепился после отключения");
                Assert.True(server.Registry.IsOnline(accountId));

                first.Dispose();
                Assert.True(SpinWait.SpinUntil(() => !server.Registry.IsOnline(accountId), 3000),
                    "аккаунт остался онлайн после отключения последнего peer'а");
            }
            finally
            {
                first.Dispose();
                second.Dispose();
            }
        }

        [Fact]
        public void Restart_PreservesInventoryMoneyAndRevision_AndResumeWorks()
        {
            using TempDatabase database = new TempDatabase();
            VlbsAuthResult registered;
            VlbsProfile before;
            VlbsMenuOutcome caseOutcome;
            using (TestServer first = TestServer.Start(withMenu: true, database: database))
            using (TestClient client = MenuIntegrationSupport.Connect(first.Port))
            {
                registered = MenuIntegrationSupport.Register(client, "restart", "Рестарт");
                Assert.True(registered.Ok);
                VlbsMenuResponse bought = MenuIntegrationSupport.SendMenu(client, MenuIntegrationSupport.Request(
                    VlbsMenuAction.BuyWeapon, 301, itemId: 5));
                Assert.True(bought.Ok);
                VlbsMenuResponse opened = MenuIntegrationSupport.SendMenu(client, MenuIntegrationSupport.Request(
                    VlbsMenuAction.OpenCase, 302, itemId: 2, kind: 0));
                Assert.True(opened.Ok);
                before = opened.Profile;
                caseOutcome = opened.Outcome;
            }

            using (TestServer second = TestServer.Start(withMenu: true, database: database))
            using (TestClient client = MenuIntegrationSupport.Connect(second.Port))
            {
                VlbsAuthResult resumed = client.Authenticate(
                    VlbsPacketType.AuthResume, new VlbsAuthResume { Token = registered.Token });
                Assert.True(resumed.Ok);
                Assert.Equal(before.AccountId, resumed.Profile.AccountId);
                Assert.Equal(before.Money, resumed.Profile.Money);
                Assert.Equal(before.Gold, resumed.Profile.Gold);
                Assert.Equal(before.Revision, resumed.Profile.Revision);
                Assert.True(MenuIntegrationSupport.IsOwned(resumed.Profile, 5));
                Assert.True(HasOwnedSkin(second.Database.Path, before.AccountId,
                    caseOutcome.WeaponId, caseOutcome.SkinId));

                VlbsMenuResponse after = MenuIntegrationSupport.SendMenu(client, MenuIntegrationSupport.Request(
                    VlbsMenuAction.BuyPlayerSkin, 303, itemId: 0, subItemId: 1));
                Assert.True(after.Ok);
                Assert.Equal(before.Money - 6000, after.Profile.Money);
                Assert.True(after.Profile.Revision > before.Revision);
            }
        }

        private static bool HasOwnedSkin(string databasePath, long accountId, int weaponId, int skinId)
        {
            MenuState state = new InventoryStore(databasePath).LoadState(accountId);
            foreach (MenuWeaponSkin skin in state.OwnedSkins)
            {
                if (skin.WeaponId == weaponId && skin.SkinId == skinId)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
