using System;
using Vlbs.Protocol;
using Xunit;

namespace Vlbs.Tests
{
    public class SocialIntegrationTests
    {
        [Fact]
        public void FriendsOverUdp_RequestAcceptPresenceAndOffline()
        {
            using TestServer server = TestServer.Start(withSocial: true);
            using TestClient alice = MenuIntegrationSupport.Connect(server.Port);
            TestClient bob = MenuIntegrationSupport.Connect(server.Port);
            try
            {
                long aliceId = MenuIntegrationSupport.Register(alice, "alice", "Алиса").Profile.AccountId;
                long bobId = MenuIntegrationSupport.Register(bob, "bob", "Борис").Profile.AccountId;

                VlbsSocialResponse sent = SocialUdp.Social(
                    alice, VlbsSocialAction.FriendRequestSend, 10, targetId: (int)bobId);
                Assert.True(sent.Ok);
                Assert.Equal(10UL, sent.RequestId);
                Assert.Equal((byte)VlbsSocialAction.FriendRequestSend, sent.Action);
                Assert.Single(sent.Friends.Outgoing);
                Assert.Equal((int)bobId, sent.Friends.Outgoing[0].AccountId);
                VlbsSocialSync requestSync = SocialUdp.ExpectSync(bob, VlbsSocialEvent.FriendRequestNew);
                Assert.Equal((int)aliceId, requestSync.AccountId);
                Assert.Equal("Алиса", requestSync.Name);

                VlbsSocialResponse accepted = SocialUdp.Social(
                    bob, VlbsSocialAction.FriendRequestRespond, 11, targetId: (int)aliceId, value: 1);
                Assert.True(accepted.Ok);
                Assert.Single(accepted.Friends.Friends);
                Assert.Equal((int)aliceId, accepted.Friends.Friends[0].AccountId);
                Assert.True(accepted.Friends.Friends[0].Online);
                VlbsSocialSync changed = SocialUdp.ExpectSync(alice, VlbsSocialEvent.FriendsChanged);
                Assert.Equal((int)aliceId, changed.AccountId);
                Assert.Single(changed.Friends.Friends);
                Assert.Equal((int)bobId, changed.Friends.Friends[0].AccountId);
                Assert.True(changed.Friends.Friends[0].Online);

                VlbsSocialResponse bobFriends = SocialUdp.Social(bob, VlbsSocialAction.GetFriends, 12);
                Assert.True(bobFriends.Ok);
                Assert.Equal("Алиса", bobFriends.Friends.Friends[0].Name);
                Assert.True(bobFriends.Friends.Friends[0].Online);

                bob.Dispose();
                VlbsSocialSync offline = SocialUdp.ExpectSync(alice, VlbsSocialEvent.FriendPresence);
                Assert.Equal((int)bobId, offline.AccountId);
                Assert.False(offline.Online);
                Assert.False(offline.Playing);
                Assert.Equal("Борис", offline.Name);
                long expectedSeen = server.Clock.Now().ToUnixTimeMilliseconds();
                Assert.Equal(expectedSeen, offline.LastSeenAt);
                Assert.Equal(expectedSeen, server.Store.FindById(bobId).LastSeenAt);
                SocialUdp.Ping(alice);
            }
            finally
            {
                bob.Dispose();
            }
        }

        [Fact]
        public void Presence_SecondPeerDoesNotDuplicate_LastPeerDisconnectGoesOffline()
        {
            using TestServer server = TestServer.Start(withSocial: true);
            using TestClient alice = MenuIntegrationSupport.Connect(server.Port);
            long bobId;
            using (TestClient bob = MenuIntegrationSupport.Connect(server.Port))
            {
                long aliceId = MenuIntegrationSupport.Register(alice, "alice", "Алиса").Profile.AccountId;
                bobId = MenuIntegrationSupport.Register(bob, "bob", "Борис").Profile.AccountId;
                Assert.True(SocialUdp.Social(
                    alice, VlbsSocialAction.FriendRequestSend, 20, targetId: (int)bobId).Ok);
                SocialUdp.ExpectSync(bob, VlbsSocialEvent.FriendRequestNew);
                Assert.True(SocialUdp.Social(
                    bob, VlbsSocialAction.FriendRequestRespond, 21, targetId: (int)aliceId, value: 1).Ok);
                SocialUdp.ExpectSync(alice, VlbsSocialEvent.FriendsChanged);
                bob.Dispose();
                VlbsSocialSync offline = SocialUdp.ExpectSync(alice, VlbsSocialEvent.FriendPresence);
                Assert.False(offline.Online);
                SocialUdp.DrainToPong(alice);
            }

            using TestClient first = MenuIntegrationSupport.Connect(server.Port);
            Assert.True(MenuIntegrationSupport.Login(first, "bob").Ok);
            VlbsSocialSync online = SocialUdp.ExpectSync(alice, VlbsSocialEvent.FriendPresence);
            Assert.Equal((int)bobId, online.AccountId);
            Assert.True(online.Online);
            Assert.False(online.Playing);
            Assert.Equal("Борис", online.Name);

            using TestClient second = MenuIntegrationSupport.Connect(server.Port);
            Assert.True(MenuIntegrationSupport.Login(second, "bob").Ok);
            SocialUdp.Ping(alice);
            Assert.Equal(2, server.Registry.PeersOf(bobId).Count);

            first.Dispose();
            SocialUdp.WaitUntil(
                () => server.Registry.PeersOf(bobId).Count == 1,
                "первый peer не отцепился");
            SocialUdp.Ping(alice);
            Assert.True(server.Registry.IsOnline(bobId));

            second.Dispose();
            VlbsSocialSync finalOffline = SocialUdp.ExpectSync(alice, VlbsSocialEvent.FriendPresence);
            Assert.False(finalOffline.Online);
            Assert.False(finalOffline.Playing);
            Assert.Equal(server.Clock.Now().ToUnixTimeMilliseconds(), finalOffline.LastSeenAt);
            Assert.False(server.Registry.IsOnline(bobId));
        }

        [Fact]
        public void ClanOverUdp_CreateInviteAcceptChatTransfer_SyncsOtherPeer()
        {
            using TestServer server = TestServer.Start(withSocial: true);
            using TestClient leader = MenuIntegrationSupport.Connect(server.Port);
            using TestClient leaderSecond = MenuIntegrationSupport.Connect(server.Port);
            using TestClient member = MenuIntegrationSupport.Connect(server.Port);
            using TestClient outsider = MenuIntegrationSupport.Connect(server.Port);

            long leaderId = MenuIntegrationSupport.Register(leader, "leader", "Лидер").Profile.AccountId;
            Assert.Equal(leaderId, MenuIntegrationSupport.Login(leaderSecond, "leader").Profile.AccountId);
            long memberId = MenuIntegrationSupport.Register(member, "member", "Участник").Profile.AccountId;
            MenuIntegrationSupport.Register(outsider, "outsider", "Чужой");

            VlbsSocialResponse created = SocialUdp.Social(
                leader, VlbsSocialAction.ClanCreate, 100, text: "tc", extra: "Test Clan");
            Assert.True(created.Ok);
            Assert.True(created.Clan.InClan);
            Assert.Equal("TC", created.Clan.Tag);
            Assert.Equal("Test Clan", created.Clan.Name);
            Assert.Equal((int)leaderId, created.Clan.LeaderId);
            int clanId = created.Clan.ClanId;
            VlbsSocialSync clanSync = SocialUdp.ExpectSync(leaderSecond, VlbsSocialEvent.ClanChanged);
            Assert.Equal("TC", clanSync.Clan.Tag);
            Assert.True(clanSync.Clan.InClan);

            VlbsSocialResponse invited = SocialUdp.Social(
                leader, VlbsSocialAction.ClanInvite, 101, targetId: (int)memberId);
            Assert.True(invited.Ok);
            VlbsSocialSync inviteOnSecond = SocialUdp.ExpectSync(leaderSecond, VlbsSocialEvent.ClanChanged);
            Assert.Single(inviteOnSecond.Clan.Invites);
            VlbsSocialSync inviteSync = SocialUdp.ExpectSync(member, VlbsSocialEvent.ClanInviteNew);
            Assert.Equal(clanId, inviteSync.Invite.ClanId);
            Assert.Equal("TC", inviteSync.Invite.Tag);
            Assert.Equal((int)leaderId, inviteSync.Invite.InvitedBy);
            Assert.Equal("Лидер", inviteSync.Invite.InviterName);
            Assert.Equal(
                (server.Clock.Now().ToUnixTimeSeconds() + 24 * 60 * 60) * 1000,
                inviteSync.Invite.ExpiresAt);

            VlbsSocialResponse memberBefore = SocialUdp.Social(member, VlbsSocialAction.GetClan, 102);
            Assert.False(memberBefore.Clan.InClan);
            Assert.Single(memberBefore.Clan.Invites);

            VlbsSocialResponse accepted = SocialUdp.Social(
                member, VlbsSocialAction.ClanInviteRespond, 103, targetId: clanId, value: 1);
            Assert.True(accepted.Ok);
            Assert.True(accepted.Clan.InClan);
            Assert.Equal(2, accepted.Clan.Members.Length);
            Assert.Equal(2, SocialUdp.ExpectSync(leader, VlbsSocialEvent.ClanChanged).Clan.Members.Length);
            Assert.Equal(2, SocialUdp.ExpectSync(leaderSecond, VlbsSocialEvent.ClanChanged).Clan.Members.Length);

            VlbsSocialResponse chatSent = SocialUdp.Social(
                member, VlbsSocialAction.ClanChatSend, 104,
                text: " [b]привет[/b] ", clientMessageId: 900);
            Assert.True(chatSent.Ok);
            Assert.Equal("привет", chatSent.Message.Text);
            Assert.Equal((int)memberId, chatSent.Message.AccountId);
            Assert.Equal("Участник", chatSent.Message.Name);
            VlbsSocialSync leaderChat = SocialUdp.ExpectSync(leader, VlbsSocialEvent.ClanChatMessage);
            Assert.Equal(chatSent.Message.Id, leaderChat.Chat.Id);
            Assert.Equal("привет", leaderChat.Chat.Text);
            VlbsSocialSync secondChat = SocialUdp.ExpectSync(leaderSecond, VlbsSocialEvent.ClanChatMessage);
            Assert.Equal(chatSent.Message.Id, secondChat.Chat.Id);
            SocialUdp.Ping(member);
            VlbsSocialResponse memberClan = SocialUdp.Social(member, VlbsSocialAction.GetClan, 105);
            Assert.Single(memberClan.ChatHistory);
            Assert.Equal("привет", memberClan.ChatHistory[0].Text);

            VlbsSocialResponse transferred = SocialUdp.Social(
                leader, VlbsSocialAction.ClanTransferLeadership, 106, targetId: (int)memberId);
            Assert.True(transferred.Ok);
            Assert.Equal((int)memberId, transferred.Clan.LeaderId);
            VlbsSocialSync transferOnSecond = SocialUdp.ExpectSync(leaderSecond, VlbsSocialEvent.ClanChanged);
            Assert.Equal((int)memberId, transferOnSecond.Clan.LeaderId);
            VlbsSocialSync transferOnMember = SocialUdp.ExpectSync(member, VlbsSocialEvent.ClanChanged);
            Assert.Equal((int)memberId, transferOnMember.Clan.LeaderId);

            VlbsSocialResponse outsiderView = SocialUdp.Social(outsider, VlbsSocialAction.GetClan, 107);
            Assert.True(outsiderView.Ok);
            Assert.False(outsiderView.Clan.InClan);
            Assert.Equal(0, outsiderView.Clan.ClanId);
            Assert.Empty(outsiderView.Clan.Members);
            Assert.Empty(outsiderView.Clan.Invites);
        }

        [Fact]
        public void SocialRequest_WithoutAuth_NotAuthenticated_AndUnavailable()
        {
            using (TestServer server = TestServer.Start(withSocial: true))
            using (TestClient client = MenuIntegrationSupport.Connect(server.Port))
            {
                VlbsSocialResponse anonymous = SocialUdp.Social(
                    client, VlbsSocialAction.GetFriends, 50);
                Assert.False(anonymous.Ok);
                Assert.Equal(VlbsErrorCode.NotAuthenticated, anonymous.Error);
                Assert.Equal(50UL, anonymous.RequestId);
                Assert.Equal((byte)VlbsSocialAction.GetFriends, anonymous.Action);
                SocialUdp.Ping(client);
            }

            using (TestServer server = TestServer.Start())
            using (TestClient client = MenuIntegrationSupport.Connect(server.Port))
            {
                client.Send(VlbsPacketType.SocialRequest, SocialUdp.Request(
                    VlbsSocialAction.GetFriends, 51), client.SessionId);
                VlbsError error = client.Expect(VlbsPacketType.Error).As<VlbsError>();
                Assert.Equal(VlbsErrorCode.NotAvailable, error.Code);
                SocialUdp.Ping(client);
            }
        }

        [Fact]
        public void Restart_PreservesFriendsClanAndClanChat_OverUdp()
        {
            using TempDatabase database = new TempDatabase();
            long aliceId;
            string token;
            long messageId;
            using (TestServer server = TestServer.Start(withSocial: true, database: database))
            using (TestClient alice = MenuIntegrationSupport.Connect(server.Port))
            using (TestClient bob = MenuIntegrationSupport.Connect(server.Port))
            {
                VlbsAuthResult aliceAuth = MenuIntegrationSupport.Register(alice, "alice", "Алиса");
                aliceId = aliceAuth.Profile.AccountId;
                token = aliceAuth.Token;
                long bobId = MenuIntegrationSupport.Register(bob, "bob", "Борис").Profile.AccountId;
                Assert.True(SocialUdp.Social(
                    alice, VlbsSocialAction.FriendRequestSend, 400, targetId: (int)bobId).Ok);
                SocialUdp.ExpectSync(bob, VlbsSocialEvent.FriendRequestNew);
                Assert.True(SocialUdp.Social(
                    bob, VlbsSocialAction.FriendRequestRespond, 401, targetId: (int)aliceId, value: 1).Ok);
                SocialUdp.ExpectSync(alice, VlbsSocialEvent.FriendsChanged);
                Assert.True(SocialUdp.Social(
                    alice, VlbsSocialAction.ClanCreate, 402, text: "RST", extra: "Restart Clan").Ok);
                Assert.True(SocialUdp.Social(
                    alice, VlbsSocialAction.ClanInvite, 403, targetId: (int)bobId).Ok);
                VlbsSocialSync invite = SocialUdp.ExpectSync(bob, VlbsSocialEvent.ClanInviteNew);
                Assert.True(SocialUdp.Social(
                    bob, VlbsSocialAction.ClanInviteRespond, 404,
                    targetId: invite.Invite.ClanId, value: 1).Ok);
                SocialUdp.ExpectSync(alice, VlbsSocialEvent.ClanChanged);
                VlbsSocialResponse sent = SocialUdp.Social(
                    bob, VlbsSocialAction.ClanChatSend, 405,
                    text: "сохранится", clientMessageId: 700);
                Assert.True(sent.Ok);
                messageId = sent.Message.Id;
            }

            using (TestServer server = TestServer.Start(withSocial: true, database: database))
            using (TestClient client = MenuIntegrationSupport.Connect(server.Port))
            {
                VlbsAuthResult resumed = client.Authenticate(
                    VlbsPacketType.AuthResume, new VlbsAuthResume { Token = token });
                Assert.True(resumed.Ok);
                Assert.Equal(aliceId, resumed.Profile.AccountId);
                VlbsSocialResponse friends = SocialUdp.Social(client, VlbsSocialAction.GetFriends, 410);
                Assert.True(friends.Ok);
                Assert.Single(friends.Friends.Friends);
                Assert.Equal("Борис", friends.Friends.Friends[0].Name);
                VlbsSocialResponse clan = SocialUdp.Social(client, VlbsSocialAction.GetClan, 411);
                Assert.True(clan.Ok);
                Assert.True(clan.Clan.InClan);
                Assert.Equal("RST", clan.Clan.Tag);
                Assert.Single(clan.ChatHistory);
                Assert.Equal(messageId, clan.ChatHistory[0].Id);
                Assert.Equal("сохранится", clan.ChatHistory[0].Text);
                VlbsSocialResponse after = SocialUdp.Social(
                    client, VlbsSocialAction.ClanChatSend, 412, text: "после", clientMessageId: 701);
                Assert.True(after.Ok);
                Assert.True(after.Message.Id > messageId);
            }
        }

        [Fact]
        public void ClanInviteExpiry_OverUdp_HidesInviteAndRejectsAccept()
        {
            using TestServer server = TestServer.Start(withSocial: true);
            using TestClient leader = MenuIntegrationSupport.Connect(server.Port);
            using TestClient member = MenuIntegrationSupport.Connect(server.Port);
            MenuIntegrationSupport.Register(leader, "leader", "Лидер");
            long memberId = MenuIntegrationSupport.Register(member, "member", "Участник").Profile.AccountId;
            VlbsSocialResponse created = SocialUdp.Social(
                leader, VlbsSocialAction.ClanCreate, 500, text: "EXP", extra: "Expiry Clan");
            int clanId = created.Clan.ClanId;
            Assert.True(SocialUdp.Social(
                leader, VlbsSocialAction.ClanInvite, 501, targetId: (int)memberId).Ok);
            SocialUdp.ExpectSync(member, VlbsSocialEvent.ClanInviteNew);
            Assert.Single(SocialUdp.Social(member, VlbsSocialAction.GetClan, 502).Clan.Invites);

            server.Clock.Advance(TimeSpan.FromSeconds(24 * 60 * 60));
            Assert.Empty(SocialUdp.Social(member, VlbsSocialAction.GetClan, 503).Clan.Invites);
            VlbsSocialResponse expired = SocialUdp.Social(
                member, VlbsSocialAction.ClanInviteRespond, 504, targetId: clanId, value: 1);
            Assert.False(expired.Ok);
            Assert.Equal(VlbsErrorCode.InviteNotFound, expired.Error);
        }
    }
}
