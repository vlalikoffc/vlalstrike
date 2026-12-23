using System;
using System.Threading.Tasks;
using Vlbs.Protocol;
using Vlbs.Server.Net;
using Vlbs.Server.Storage;
using Xunit;

namespace Vlbs.Tests
{
    public class FriendsFlowTests
    {
        [Fact]
        public void PlayerInfo_AllowsSelfFriendAndClanMate_RejectsStranger()
        {
            using SocialTestContext context = new SocialTestContext();
            long self = context.Register("self", "Себя");
            long friend = context.Register("friend", "Друг");
            long mate = context.Register("mate", "Соклановец");
            long stranger = context.Register("stranger", "Чужой");
            context.MakeFriends(self, friend, 100);
            CreateClanWithMember(context, self, mate, 110);

            VlbsSocialResponse own = context.Social(
                self, VlbsSocialAction.PlayerInfo, 120, targetId: (int)self);
            Assert.True(own.Ok);
            Assert.Equal((int)self, own.PlayerInfo.AccountId);
            Assert.Equal("Себя", own.PlayerInfo.Name);
            Assert.False(own.PlayerInfo.Online);

            Assert.True(context.Social(
                friend, VlbsSocialAction.PlayerInfo, 121, targetId: (int)self).Ok);
            VlbsSocialResponse mateInfo = context.Social(
                mate, VlbsSocialAction.PlayerInfo, 122, targetId: (int)self);
            Assert.True(mateInfo.Ok);
            Assert.Equal("Себя", mateInfo.PlayerInfo.Name);

            VlbsSocialResponse denied = context.Social(
                stranger, VlbsSocialAction.PlayerInfo, 123, targetId: (int)self);
            Assert.False(denied.Ok);
            Assert.Equal(VlbsErrorCode.NotAllowed, denied.Error);
            Assert.Null(denied.PlayerInfo);

            VlbsSocialResponse missing = context.Social(
                self, VlbsSocialAction.PlayerInfo, 124, targetId: 99999);
            Assert.False(missing.Ok);
            Assert.Equal(VlbsErrorCode.PlayerNotFound, missing.Error);
            VlbsSocialResponse zero = context.Social(
                self, VlbsSocialAction.PlayerInfo, 125, targetId: 0);
            Assert.False(zero.Ok);
            Assert.Equal(VlbsErrorCode.PlayerNotFound, zero.Error);

            context.Registry.Attach(friend, 10);
            VlbsSocialResponse online = context.Social(
                self, VlbsSocialAction.PlayerInfo, 126, targetId: (int)friend);
            Assert.True(online.Ok);
            Assert.True(online.PlayerInfo.Online);
        }

        [Fact]
        public void Presence_Transitions_NotifyFriendsOnlyOncePerAccountState()
        {
            using SocialTestContext context = new SocialTestContext();
            long alice = context.Register("alice", "Алиса");
            long bob = context.Register("bob", "Боб");
            long loner = context.Register("loner", "Одинокий");
            context.MakeFriends(alice, bob, 200);

            Assert.True(context.Registry.Attach(alice, 10));
            Assert.False(context.Registry.Attach(alice, 11));
            var online = context.Handler.NotifyOnline(alice);
            var target = Assert.Single(online);
            Assert.Equal(bob, target.AccountId);
            Assert.Equal((byte)VlbsSocialEvent.FriendPresence, target.Sync.Event);
            Assert.Equal((int)alice, target.Sync.AccountId);
            Assert.True(target.Sync.Online);
            Assert.False(target.Sync.Playing);
            Assert.Equal("Алиса", target.Sync.Name);

            Assert.Equal(0, context.Registry.Detach(10));
            Assert.Equal(alice, context.Registry.Detach(11));
            Assert.False(context.Registry.IsOnline(alice));

            var offline = context.Handler.NotifyOffline(alice);
            var offlineTarget = Assert.Single(offline);
            Assert.Equal(bob, offlineTarget.AccountId);
            Assert.Equal((byte)VlbsSocialEvent.FriendPresence, offlineTarget.Sync.Event);
            Assert.False(offlineTarget.Sync.Online);
            long expectedSeen = context.Clock.Now().ToUnixTimeMilliseconds();
            Assert.Equal(expectedSeen, offlineTarget.Sync.LastSeenAt);
            Assert.Equal(expectedSeen, context.Accounts.FindById(alice).LastSeenAt);
            Assert.Equal("Алиса", offlineTarget.Sync.Name);

            Assert.Empty(context.Handler.NotifyOnline(loner));
            Assert.Empty(context.Handler.NotifyOffline(loner));
        }

        [Fact]
        public void ReceiptReplay_ReturnsSameResult_WithoutSecondMutationOrSync()
        {
            using SocialTestContext context = new SocialTestContext();
            long first = context.Register("first", "Первый");
            long second = context.Register("second", "Второй");

            SocialDispatchResult sent = context.Send(
                first, VlbsSocialAction.FriendRequestSend, 300, targetId: (int)second);
            Assert.True(sent.Response.Ok);
            Assert.Equal(2, sent.Syncs.Count);
            long firstRevision = context.SocialRevision(first);
            long secondRevision = context.SocialRevision(second);

            SocialDispatchResult replay = context.Send(
                first, VlbsSocialAction.FriendRequestSend, 300, targetId: (int)first);
            Assert.True(replay.Response.Ok);
            Assert.Equal(300UL, replay.Response.RequestId);
            Assert.Equal((byte)VlbsSocialAction.FriendRequestSend, replay.Response.Action);
            Assert.Single(replay.Response.Friends.Outgoing);
            Assert.Empty(replay.Syncs);
            Assert.Equal(1, StorageTestSupport.Scalar(
                context.Database.Path, "SELECT COUNT(*) FROM friend_requests"));
            Assert.Equal(firstRevision, context.SocialRevision(first));
            Assert.Equal(secondRevision, context.SocialRevision(second));

            SocialDispatchResult accepted = context.Send(
                second, VlbsSocialAction.FriendRequestRespond, 301, targetId: (int)first, value: 1);
            Assert.True(accepted.Response.Ok);
            long afterFirst = context.SocialRevision(first);
            long afterSecond = context.SocialRevision(second);
            SocialDispatchResult acceptedReplay = context.Send(
                second, VlbsSocialAction.FriendRequestRespond, 301, targetId: (int)first, value: 1);
            Assert.True(acceptedReplay.Response.Ok);
            Assert.Empty(acceptedReplay.Syncs);
            Assert.Equal(1, StorageTestSupport.Scalar(
                context.Database.Path, "SELECT COUNT(*) FROM account_friends"));
            Assert.Equal(afterFirst, context.SocialRevision(first));
            Assert.Equal(afterSecond, context.SocialRevision(second));
        }

        [Fact]
        public void Rollback_OnException_LeavesNoRowsOrReceiptOrRevision()
        {
            using SocialTestContext context = new SocialTestContext();
            long first = context.Register("first");
            long second = context.Register("second");
            long firstRevision = context.SocialRevision(first);
            long secondRevision = context.SocialRevision(second);

            SocialExecuteResult failed = context.SocialStore.Execute(
                first,
                400,
                (byte)VlbsSocialAction.FriendRequestSend,
                context.Clock.Now().ToUnixTimeSeconds(),
                tx =>
                {
                    tx.InsertRequest(first, second);
                    tx.BumpSocialRevision(first);
                    throw new InvalidOperationException("boom");
                });
            Assert.False(failed.Replayed);
            Assert.False(failed.Receipt.Ok);
            Assert.Equal(VlbsErrorCode.Internal, failed.Receipt.Error);
            Assert.Equal(0, StorageTestSupport.Scalar(
                context.Database.Path, "SELECT COUNT(*) FROM friend_requests"));
            Assert.Equal(0, StorageTestSupport.Scalar(
                context.Database.Path, "SELECT COUNT(*) FROM social_receipts"));
            Assert.Equal(firstRevision, context.SocialRevision(first));
            Assert.Equal(secondRevision, context.SocialRevision(second));

            SocialDispatchResult retried = context.Send(
                first, VlbsSocialAction.FriendRequestSend, 400, targetId: (int)second);
            Assert.True(retried.Response.Ok);
            Assert.Equal(2, retried.Syncs.Count);
            Assert.Equal(1, StorageTestSupport.Scalar(
                context.Database.Path, "SELECT COUNT(*) FROM friend_requests"));
            Assert.Equal(1, StorageTestSupport.Scalar(
                context.Database.Path, "SELECT COUNT(*) FROM social_receipts"));
            Assert.Equal(firstRevision + 1, context.SocialRevision(first));
            Assert.Equal(secondRevision + 1, context.SocialRevision(second));
        }

        [Fact]
        public void Handler_RateLimit_NotAuthenticated_UnknownAction()
        {
            using SocialTestContext context = new SocialTestContext();
            long first = context.Register("first");
            long second = context.Register("second");
            SocialRequestHandler handler = context.CreateHandler(2);

            SocialDispatchResult anonymous = handler.Handle(0, new VlbsSocialRequest
            {
                RequestId = 77,
                Action = (byte)VlbsSocialAction.GetFriends
            });
            Assert.False(anonymous.Response.Ok);
            Assert.Equal(VlbsErrorCode.NotAuthenticated, anonymous.Response.Error);
            Assert.Equal(77UL, anonymous.Response.RequestId);
            Assert.Equal((byte)VlbsSocialAction.GetFriends, anonymous.Response.Action);
            Assert.Empty(anonymous.Syncs);

            VlbsSocialRequest getFriends = new VlbsSocialRequest
            {
                RequestId = 500,
                Action = (byte)VlbsSocialAction.GetFriends
            };
            Assert.True(handler.Handle(first, getFriends).Response.Ok);
            Assert.True(handler.Handle(first, getFriends).Response.Ok);

            SocialDispatchResult limited = handler.Handle(first, new VlbsSocialRequest
            {
                RequestId = 501,
                Action = (byte)VlbsSocialAction.GetFriends
            });
            Assert.False(limited.Response.Ok);
            Assert.Equal(VlbsErrorCode.RateLimited, limited.Response.Error);
            Assert.Equal(501UL, limited.Response.RequestId);
            Assert.Equal((byte)VlbsSocialAction.GetFriends, limited.Response.Action);
            Assert.True(handler.Handle(second, getFriends).Response.Ok);

            context.Clock.Advance(TimeSpan.FromSeconds(10));
            Assert.True(handler.Handle(first, getFriends).Response.Ok);

            SocialDispatchResult unknown = handler.Handle(first, new VlbsSocialRequest
            {
                RequestId = 777,
                Action = 250
            });
            Assert.False(unknown.Response.Ok);
            Assert.Equal(VlbsErrorCode.UnknownAction, unknown.Response.Error);
            Assert.Equal(777UL, unknown.Response.RequestId);
            Assert.Equal((byte)250, unknown.Response.Action);
        }

        [Fact]
        public void GetSocial_ReturnsFriendsAndClanSnapshot()
        {
            using SocialTestContext context = new SocialTestContext();
            long first = context.Register("first", "Первый");
            long second = context.Register("second", "Второй");
            context.MakeFriends(first, second, 600);
            int clanId = CreateClanWithMember(context, first, second, 610);

            SocialDispatchResult dispatch = context.Send(first, VlbsSocialAction.GetSocial, 620);
            Assert.True(dispatch.Response.Ok);
            Assert.Empty(dispatch.Syncs);
            Assert.Single(dispatch.Response.Friends.Friends);
            Assert.Equal((int)second, dispatch.Response.Friends.Friends[0].AccountId);
            Assert.Equal((ulong)context.SocialRevision(first), dispatch.Response.Friends.Revision);
            VlbsClanSnapshot clan = dispatch.Response.Clan;
            Assert.True(clan.InClan);
            Assert.Equal(clanId, clan.ClanId);
            Assert.Equal("CLAN1", clan.Tag);
            Assert.Equal("Clan", clan.Name);
            Assert.Equal((int)first, clan.LeaderId);
            Assert.Equal(2, clan.Members.Length);
            Assert.Contains(clan.Members, member => member.AccountId == (int)first
                && member.Name == "Первый");
            Assert.Contains(clan.Members, member => member.AccountId == (int)second
                && member.Name == "Второй");
            Assert.Equal((ulong)context.SocialRevision(first), clan.Revision);

            VlbsSocialResponse other = context.Social(second, VlbsSocialAction.GetSocial, 621);
            Assert.True(other.Ok);
            Assert.Single(other.Friends.Friends);
            Assert.Equal((int)first, other.Friends.Friends[0].AccountId);
            Assert.True(other.Clan.InClan);
            Assert.Equal(2, other.Clan.Members.Length);

            long outsider = context.Register("outsider");
            VlbsSocialResponse none = context.Social(outsider, VlbsSocialAction.GetSocial, 622);
            Assert.True(none.Ok);
            Assert.Empty(none.Friends.Friends);
            Assert.False(none.Clan.InClan);
            Assert.Empty(none.Clan.Members);
        }

        [Fact]
        public async Task ConcurrentAcceptAndCrossRequest_OnlyOneMutationWins()
        {
            using SocialTestContext context = new SocialTestContext();
            long first = context.Register("first");
            long second = context.Register("second");
            Assert.True(context.Social(
                first, VlbsSocialAction.FriendRequestSend, 700, targetId: (int)second).Ok);

            Task<SocialDispatchResult> acceptTask = Task.Run(() => context.Send(
                second, VlbsSocialAction.FriendRequestRespond, 701, targetId: (int)first, value: 1));
            Task<SocialDispatchResult> crossTask = Task.Run(() => context.Send(
                second, VlbsSocialAction.FriendRequestSend, 702, targetId: (int)first));
            SocialDispatchResult[] results = await Task.WhenAll(acceptTask, crossTask);

            SocialDispatchResult accept = results[0];
            SocialDispatchResult cross = results[1];
            Assert.NotEqual(accept.Response.Ok, cross.Response.Ok);
            if (accept.Response.Ok)
            {
                Assert.False(cross.Response.Ok);
                Assert.Equal(VlbsErrorCode.AlreadyFriends, cross.Response.Error);
            }
            else
            {
                Assert.Equal(VlbsErrorCode.RequestNotFound, accept.Response.Error);
                Assert.True(cross.Response.Ok);
                Assert.Single(cross.Response.Friends.Friends);
            }
            Assert.Equal(1, StorageTestSupport.Scalar(
                context.Database.Path, "SELECT COUNT(*) FROM account_friends"));
            Assert.Equal(0, StorageTestSupport.Scalar(
                context.Database.Path, "SELECT COUNT(*) FROM friend_requests"));
            Assert.Contains(
                context.Social(first, VlbsSocialAction.GetFriends, 703).Friends.Friends,
                friend => friend.AccountId == (int)second);
            Assert.Contains(
                context.Social(second, VlbsSocialAction.GetFriends, 704).Friends.Friends,
                friend => friend.AccountId == (int)first);
        }

        private static int CreateClanWithMember(
            SocialTestContext context,
            long leader,
            long member,
            ulong requestId)
        {
            SocialDispatchResult created = context.Send(
                leader, VlbsSocialAction.ClanCreate, requestId, text: "Clan1", extra: "Clan");
            Assert.True(created.Response.Ok);
            int clanId = created.Response.Clan.ClanId;
            Assert.True(context.Social(
                leader, VlbsSocialAction.ClanInvite, requestId + 1, targetId: (int)member).Ok);
            Assert.True(context.Social(
                member,
                VlbsSocialAction.ClanInviteRespond,
                requestId + 2,
                targetId: clanId,
                value: 1).Ok);
            return clanId;
        }
    }
}
