using System;
using Vlbs.Protocol;
using Xunit;

namespace Vlbs.Tests
{
    public class SocialViewsIntegrationTests
    {
        [Fact]
        public void ChangeName_OverUdp_NotifiesFriendAndClanMate_AndUpdatesViews()
        {
            using TestServer server = TestServer.Start(withMenu: true, withSocial: true);
            using TestClient alice = MenuIntegrationSupport.Connect(server.Port);
            using TestClient bob = MenuIntegrationSupport.Connect(server.Port);
            using TestClient carol = MenuIntegrationSupport.Connect(server.Port);

            long aliceId = MenuIntegrationSupport.Register(alice, "alice", "Старое").Profile.AccountId;
            long bobId = MenuIntegrationSupport.Register(bob, "bob", "Борис").Profile.AccountId;
            long carolId = MenuIntegrationSupport.Register(carol, "carol", "Карл").Profile.AccountId;
            Assert.True(SocialUdp.Social(
                alice, VlbsSocialAction.FriendRequestSend, 200, targetId: (int)bobId).Ok);
            SocialUdp.ExpectSync(bob, VlbsSocialEvent.FriendRequestNew);
            Assert.True(SocialUdp.Social(
                bob, VlbsSocialAction.FriendRequestRespond, 201, targetId: (int)aliceId, value: 1).Ok);
            SocialUdp.ExpectSync(alice, VlbsSocialEvent.FriendsChanged);
            Assert.True(SocialUdp.Social(
                alice, VlbsSocialAction.ClanCreate, 202, text: "NM", extra: "Name Clan").Ok);
            Assert.True(SocialUdp.Social(
                alice, VlbsSocialAction.ClanInvite, 203, targetId: (int)carolId).Ok);
            SocialUdp.ExpectSync(carol, VlbsSocialEvent.ClanInviteNew);
            long clanId = SocialUdp.Social(alice, VlbsSocialAction.GetClan, 204).Clan.ClanId;
            Assert.True(SocialUdp.Social(
                carol, VlbsSocialAction.ClanInviteRespond, 205, targetId: (int)clanId, value: 1).Ok);
            SocialUdp.ExpectSync(alice, VlbsSocialEvent.ClanChanged);
            SocialUdp.DrainToPong(alice);
            SocialUdp.DrainToPong(bob);
            SocialUdp.DrainToPong(carol);

            alice.Send(VlbsPacketType.MenuRequest, MenuIntegrationSupport.Request(
                VlbsMenuAction.ChangeName, 300, text: "Новое"), alice.SessionId);
            VlbsMenuResponse changed = alice.Expect(VlbsPacketType.MenuResponse).As<VlbsMenuResponse>();
            Assert.True(changed.Ok);
            VlbsSocialSync bobName = SocialUdp.ExpectSync(bob, VlbsSocialEvent.PlayerNameChanged);
            Assert.Equal((int)aliceId, bobName.AccountId);
            Assert.Equal("Новое", bobName.Name);
            VlbsSocialSync carolName = SocialUdp.ExpectSync(carol, VlbsSocialEvent.PlayerNameChanged);
            Assert.Equal((int)aliceId, carolName.AccountId);
            Assert.Equal("Новое", carolName.Name);
            SocialUdp.Ping(alice);

            VlbsSocialResponse friendView = SocialUdp.Social(bob, VlbsSocialAction.GetFriends, 301);
            Assert.Equal("Новое", friendView.Friends.Friends[0].Name);
            VlbsSocialResponse clanView = SocialUdp.Social(carol, VlbsSocialAction.GetClan, 302);
            Assert.Contains(clanView.Clan.Members, entry => entry.AccountId == (int)aliceId
                && entry.Name == "Новое");
            VlbsSocialResponse info = SocialUdp.Social(
                bob, VlbsSocialAction.PlayerInfo, 303, targetId: (int)aliceId);
            Assert.True(info.Ok);
            Assert.Equal("Новое", info.PlayerInfo.Name);
        }

        [Fact]
        public void SocialRateLimit_OverUdp_Blocks21st_AndSeparateFromChatAndMenu()
        {
            using TestServer server = TestServer.Start(withMenu: true, withSocial: true, withChat: true);
            using TestClient first = MenuIntegrationSupport.Connect(server.Port);
            using TestClient second = MenuIntegrationSupport.Connect(server.Port);
            using TestClient other = MenuIntegrationSupport.Connect(server.Port);
            MenuIntegrationSupport.Register(first, "first", "Первый");
            Assert.True(MenuIntegrationSupport.Login(second, "first").Ok);
            MenuIntegrationSupport.Register(other, "other", "Третий");

            for (ulong id = 1; id <= 20; id++)
            {
                VlbsSocialResponse response = SocialUdp.Social(first, VlbsSocialAction.GetFriends, id);
                Assert.True(response.Ok, "социал-запрос " + id + " должен пройти");
            }
            VlbsSocialResponse blocked = SocialUdp.Social(first, VlbsSocialAction.GetFriends, 21);
            Assert.False(blocked.Ok);
            Assert.Equal(VlbsErrorCode.RateLimited, blocked.Error);
            Assert.Equal(21UL, blocked.RequestId);

            VlbsSocialResponse secondPeer = SocialUdp.Social(second, VlbsSocialAction.GetFriends, 22);
            Assert.False(secondPeer.Ok);
            Assert.Equal(VlbsErrorCode.RateLimited, secondPeer.Error);
            VlbsSocialResponse otherAccount = SocialUdp.Social(other, VlbsSocialAction.GetFriends, 23);
            Assert.True(otherAccount.Ok);

            VlbsChatResult chat = SocialUdp.SendChat(first, 30, "чат отдельно");
            Assert.True(chat.Ok);
            first.Send(VlbsPacketType.MenuRequest, MenuIntegrationSupport.Request(
                VlbsMenuAction.RefreshProfile, 31), first.SessionId);
            VlbsMenuResponse menu = first.Expect(VlbsPacketType.MenuResponse).As<VlbsMenuResponse>();
            Assert.True(menu.Ok);
            Assert.Equal(31UL, menu.RequestId);

            server.Clock.Advance(TimeSpan.FromSeconds(10));
            Assert.True(SocialUdp.Social(first, VlbsSocialAction.GetFriends, 32).Ok);
        }
    }
}
