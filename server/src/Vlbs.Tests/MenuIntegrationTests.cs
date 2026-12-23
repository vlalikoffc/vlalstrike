using Vlbs.Protocol;
using Vlbs.Server.Menu;
using Vlbs.Server.Storage;
using Xunit;

namespace Vlbs.Tests
{
    public class MenuIntegrationTests
    {
        [Fact]
        public void Register_OverRealUdp_ReturnsStarterProfileAndSession()
        {
            using TestServer server = TestServer.Start(withMenu: true);
            using TestClient client = MenuIntegrationSupport.Connect(server.Port);

            VlbsAuthResult result = MenuIntegrationSupport.Register(client, "starter", "Старт");
            Assert.True(result.Ok);
            VlbsProfile profile = result.Profile;

            Assert.Equal(999999L, profile.Money);
            Assert.Equal(999999L, profile.Gold);
            Assert.True(profile.Revision >= 1);
            Assert.Equal(unchecked((int)(client.SessionId & 0xFFFFFFFFUL)), profile.Session);
            Assert.Equal(12, profile.SelectedRifle);
            Assert.Equal(3, profile.SelectedPistol);
            Assert.Equal(4, profile.SelectedKnife);
            Assert.True(MenuIntegrationSupport.IsOwned(profile, 3));
            Assert.True(MenuIntegrationSupport.IsOwned(profile, 4));
            Assert.True(MenuIntegrationSupport.IsOwned(profile, 12));
            Assert.False(MenuIntegrationSupport.IsOwned(profile, 5));
            Assert.True(server.Registry.IsOnline(profile.AccountId));
            Assert.Single(server.Registry.PeersOf(profile.AccountId));
        }

        [Fact]
        public void BuyWeaponAndOpenCase_OverRealUdp_UpdatesProfileAndReplaysReceipt()
        {
            using TestServer server = TestServer.Start(withMenu: true);
            using TestClient client = MenuIntegrationSupport.Connect(server.Port);
            VlbsProfile start = MenuIntegrationSupport.Register(client, "buyer", "Покупатель").Profile;

            VlbsMenuResponse bought = MenuIntegrationSupport.SendMenu(client, MenuIntegrationSupport.Request(
                VlbsMenuAction.BuyWeapon, 101, itemId: 5));
            Assert.True(bought.Ok);
            Assert.Equal(VlbsErrorCode.None, bought.ErrorCode);
            Assert.Equal(999999L - 5200, bought.Profile.Money);
            Assert.Equal(-5200, bought.Outcome.MoneyDelta);
            Assert.True(MenuIntegrationSupport.IsOwned(bought.Profile, 5));
            Assert.True(bought.Profile.Revision > start.Revision);

            VlbsMenuResponse repeated = MenuIntegrationSupport.SendMenu(client, MenuIntegrationSupport.Request(
                VlbsMenuAction.BuyWeapon, 101, itemId: 5));
            Assert.True(repeated.Ok);
            Assert.Equal(-5200, repeated.Outcome.MoneyDelta);
            Assert.Equal(bought.Profile.Money, repeated.Profile.Money);
            Assert.Equal(bought.Profile.Revision, repeated.Profile.Revision);

            VlbsMenuResponse already = MenuIntegrationSupport.SendMenu(client, MenuIntegrationSupport.Request(
                VlbsMenuAction.BuyWeapon, 102, itemId: 5));
            Assert.False(already.Ok);
            Assert.Equal(VlbsErrorCode.AlreadyOwned, already.ErrorCode);
            Assert.Equal(bought.Profile.Money, already.Profile.Money);

            VlbsMenuResponse opened = MenuIntegrationSupport.SendMenu(client, MenuIntegrationSupport.Request(
                VlbsMenuAction.OpenCase, 103, itemId: 2, kind: 0));
            Assert.True(opened.Ok);
            Assert.Equal(bought.Profile.Money - 3000, opened.Profile.Money);
            Assert.Equal(-3000, opened.Outcome.MoneyDelta);
            Assert.Equal((byte)1, opened.Outcome.PrizeKind);
            Assert.True(opened.Outcome.WeaponId > 0);
            Assert.True(HasOwnedSkin(server.Database.Path, start.AccountId,
                opened.Outcome.WeaponId, opened.Outcome.SkinId));
            Assert.True(opened.Profile.Revision > bought.Profile.Revision);

            VlbsMenuResponse replayed = MenuIntegrationSupport.SendMenu(client, MenuIntegrationSupport.Request(
                VlbsMenuAction.OpenCase, 103, itemId: 2, kind: 0));
            Assert.True(replayed.Ok);
            Assert.Equal(opened.Outcome.WeaponId, replayed.Outcome.WeaponId);
            Assert.Equal(opened.Outcome.SkinId, replayed.Outcome.SkinId);
            Assert.Equal(opened.Profile.Money, replayed.Profile.Money);
            Assert.Equal(opened.Profile.Revision, replayed.Profile.Revision);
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

        [Fact]
        public void RuleErrors_ReturnCodesInMenuResponse_AndKeepConnection()
        {
            using TestServer server = TestServer.Start(withMenu: true, startMoney: 100);
            using TestClient client = MenuIntegrationSupport.Connect(server.Port);
            VlbsProfile start = MenuIntegrationSupport.Register(client, "poor", "Бедный").Profile;
            Assert.Equal(100L, start.Money);

            VlbsMenuResponse noMoney = MenuIntegrationSupport.SendMenu(client, MenuIntegrationSupport.Request(
                VlbsMenuAction.BuyWeapon, 1, itemId: 5));
            Assert.False(noMoney.Ok);
            Assert.Equal(VlbsErrorCode.InsufficientFunds, noMoney.ErrorCode);
            Assert.Equal(100L, noMoney.Profile.Money);
            Assert.False(MenuIntegrationSupport.IsOwned(noMoney.Profile, 5));

            VlbsMenuResponse missing = MenuIntegrationSupport.SendMenu(client, MenuIntegrationSupport.Request(
                VlbsMenuAction.BuyWeapon, 2, itemId: 9999));
            Assert.False(missing.Ok);
            Assert.Equal(VlbsErrorCode.ItemNotFound, missing.ErrorCode);

            VlbsMenuResponse locked = MenuIntegrationSupport.SendMenu(client, MenuIntegrationSupport.Request(
                VlbsMenuAction.BuyWeapon, 3, itemId: 17));
            Assert.False(locked.Ok);
            Assert.Equal(VlbsErrorCode.Locked, locked.ErrorCode);

            // Неизвестное действие кодек отклоняет до сервиса: приходит Error(UnknownAction), соединение живо.
            client.Send(VlbsPacketType.MenuRequest, new VlbsMenuRequest { RequestId = 4, Action = 99 }, client.SessionId);
            VlbsError error = client.Expect(VlbsPacketType.Error).As<VlbsError>();
            Assert.Equal(VlbsErrorCode.UnknownAction, error.Code);

            client.Send(VlbsPacketType.Ping, new VlbsPing { Nonce = 77 }, client.SessionId);
            Assert.Equal(77UL, client.Expect(VlbsPacketType.Pong).As<VlbsPong>().Nonce);

            VlbsMenuResponse refresh = MenuIntegrationSupport.SendMenu(client, MenuIntegrationSupport.Request(
                VlbsMenuAction.RefreshProfile, 5));
            Assert.True(refresh.Ok);
            Assert.Equal(100L, refresh.Profile.Money);
        }

        [Fact]
        public void MenuRequest_WithoutAuth_ReturnsNotAuthenticated()
        {
            using TestServer server = TestServer.Start(withMenu: true);
            using TestClient client = MenuIntegrationSupport.Connect(server.Port);

            VlbsMenuResponse refresh = MenuIntegrationSupport.SendMenu(client, MenuIntegrationSupport.Request(
                VlbsMenuAction.RefreshProfile, 11));
            Assert.False(refresh.Ok);
            Assert.Equal(VlbsErrorCode.NotAuthenticated, refresh.ErrorCode);
            Assert.Equal(11UL, refresh.RequestId);
            Assert.Equal(0L, refresh.Profile.AccountId);

            VlbsMenuResponse buy = MenuIntegrationSupport.SendMenu(client, MenuIntegrationSupport.Request(
                VlbsMenuAction.BuyWeapon, 12, itemId: 5));
            Assert.False(buy.Ok);
            Assert.Equal(VlbsErrorCode.NotAuthenticated, buy.ErrorCode);

            client.Send(VlbsPacketType.Ping, new VlbsPing { Nonce = 5 }, client.SessionId);
            Assert.Equal(5UL, client.Expect(VlbsPacketType.Pong).As<VlbsPong>().Nonce);
        }

        [Fact]
        public void RateLimit_Menu_Blocks21stRequest_ThenResetsAfterWindow()
        {
            using TestServer server = TestServer.Start(withMenu: true);
            using TestClient client = MenuIntegrationSupport.Connect(server.Port);
            Assert.True(MenuIntegrationSupport.Register(client, "limiter", "Лимитер").Ok);

            for (ulong id = 1; id <= 20; id++)
            {
                VlbsMenuResponse response = MenuIntegrationSupport.SendMenu(client, MenuIntegrationSupport.Request(
                    VlbsMenuAction.RefreshProfile, id));
                Assert.True(response.Ok, "запрос " + id + " должен пройти");
            }

            VlbsMenuResponse limited = MenuIntegrationSupport.SendMenu(client, MenuIntegrationSupport.Request(
                VlbsMenuAction.RefreshProfile, 21));
            Assert.False(limited.Ok);
            Assert.Equal(VlbsErrorCode.RateLimited, limited.ErrorCode);
            Assert.Equal(21UL, limited.RequestId);

            using TestClient second = MenuIntegrationSupport.Connect(server.Port);
            Assert.True(MenuIntegrationSupport.Login(second, "limiter").Ok);
            VlbsMenuResponse secondPeer = MenuIntegrationSupport.SendMenu(second, MenuIntegrationSupport.Request(
                VlbsMenuAction.RefreshProfile, 22));
            Assert.False(secondPeer.Ok);
            Assert.Equal(VlbsErrorCode.RateLimited, secondPeer.ErrorCode);

            server.Clock.Advance(System.TimeSpan.FromSeconds(10));
            VlbsMenuResponse afterWindow = MenuIntegrationSupport.SendMenu(client, MenuIntegrationSupport.Request(
                VlbsMenuAction.RefreshProfile, 23));
            Assert.True(afterWindow.Ok);
        }
    }
}
