using System;
using System.Threading.Tasks;
using Vlbs.Protocol;
using Vlbs.Server.Net;
using Vlbs.Server.Social;
using Vlbs.Server.Storage;
using Xunit;

namespace Vlbs.Tests
{
    public class FriendsTests
    {
        [Fact]
        public void RequestSend_CreatesIncomingAndOutgoing_AndNotifiesTarget()
        {
            using SocialTestContext context = new SocialTestContext();
            long first = context.Register("first", "Первый");
            long second = context.Register("second", "Второй");

            SocialDispatchResult dispatch = context.Send(
                first, VlbsSocialAction.FriendRequestSend, 10, targetId: (int)second);
            Assert.True(dispatch.Response.Ok);
            Assert.Equal(10UL, dispatch.Response.RequestId);
            Assert.Equal((byte)VlbsSocialAction.FriendRequestSend, dispatch.Response.Action);
            Assert.Single(dispatch.Response.Friends.Outgoing);
            Assert.Equal((int)second, dispatch.Response.Friends.Outgoing[0].AccountId);
            Assert.Equal("Второй", dispatch.Response.Friends.Outgoing[0].Name);
            Assert.Equal(2, dispatch.Syncs.Count);
            Assert.Contains(dispatch.Syncs, target => target.AccountId == second
                && target.Sync.Event == (byte)VlbsSocialEvent.FriendRequestNew
                && target.Sync.Name == "Первый");
            Assert.Contains(dispatch.Syncs, target => target.AccountId == first
                && target.Sync.Event == (byte)VlbsSocialEvent.FriendsChanged);
            Assert.Equal(1, context.SocialRevision(first));
            Assert.Equal(1, context.SocialRevision(second));

            VlbsSocialResponse incoming = context.Social(second, VlbsSocialAction.GetFriends, 11);
            Assert.Single(incoming.Friends.Incoming);
            Assert.Equal((int)first, incoming.Friends.Incoming[0].AccountId);
            Assert.Equal("Первый", incoming.Friends.Incoming[0].Name);
            Assert.Empty(incoming.Friends.Friends);
            long rows = StorageTestSupport.Scalar(context.Database.Path, "SELECT COUNT(*) FROM friend_requests");
            Assert.Equal(1, rows);
        }

        [Fact]
        public void RespondAccept_CreatesCanonicalPair_AndPushesBoth()
        {
            using SocialTestContext context = new SocialTestContext();
            long high = context.Register("high", "Старший");
            long low = context.Register("low", "Младший");
            Assert.True(context.Social(high, VlbsSocialAction.FriendRequestSend, 20, targetId: (int)low).Ok);
            long beforeLow = context.SocialRevision(low);
            long beforeHigh = context.SocialRevision(high);

            SocialDispatchResult dispatch = context.Send(
                low, VlbsSocialAction.FriendRequestRespond, 21, targetId: (int)high, value: 1);
            Assert.True(dispatch.Response.Ok);
            Assert.Single(dispatch.Response.Friends.Friends);
            Assert.Equal((int)high, dispatch.Response.Friends.Friends[0].AccountId);
            Assert.Equal(2, dispatch.Syncs.Count);
            Assert.Contains(dispatch.Syncs, target => target.AccountId == low
                && target.Sync.Event == (byte)VlbsSocialEvent.FriendsChanged);
            Assert.Contains(dispatch.Syncs, target => target.AccountId == high
                && target.Sync.Event == (byte)VlbsSocialEvent.FriendsChanged);

            long lowId = Math.Min(low, high);
            long highId = Math.Max(low, high);
            Assert.Equal(1, StorageTestSupport.Scalar(
                context.Database.Path,
                "SELECT COUNT(*) FROM account_friends WHERE account_id = $low AND friend_id = $high",
                command =>
                {
                    command.Parameters.AddWithValue("$low", lowId);
                    command.Parameters.AddWithValue("$high", highId);
                }));
            Assert.Equal(0, StorageTestSupport.Scalar(
                context.Database.Path, "SELECT COUNT(*) FROM friend_requests"));
            Assert.Equal(beforeLow + 1, context.SocialRevision(low));
            Assert.Equal(beforeHigh + 1, context.SocialRevision(high));

            VlbsSocialResponse other = context.Social(high, VlbsSocialAction.GetFriends, 22);
            Assert.Single(other.Friends.Friends);
            Assert.Equal((int)low, other.Friends.Friends[0].AccountId);
            Assert.Equal("Младший", other.Friends.Friends[0].Name);
        }

        [Fact]
        public void RespondDecline_DeletesRequest_WithoutFriendship()
        {
            using SocialTestContext context = new SocialTestContext();
            long first = context.Register("first");
            long second = context.Register("second");
            Assert.True(context.Social(first, VlbsSocialAction.FriendRequestSend, 30, targetId: (int)second).Ok);

            SocialDispatchResult dispatch = context.Send(
                second, VlbsSocialAction.FriendRequestRespond, 31, targetId: (int)first, value: 0);
            Assert.True(dispatch.Response.Ok);
            Assert.Empty(dispatch.Response.Friends.Friends);
            Assert.Empty(dispatch.Response.Friends.Incoming);
            Assert.Equal(2, dispatch.Syncs.Count);
            Assert.Contains(dispatch.Syncs, target => target.AccountId == first);
            Assert.Equal(0, StorageTestSupport.Scalar(
                context.Database.Path, "SELECT COUNT(*) FROM account_friends"));
            Assert.Equal(0, StorageTestSupport.Scalar(
                context.Database.Path, "SELECT COUNT(*) FROM friend_requests"));
            Assert.Empty(context.Social(first, VlbsSocialAction.GetFriends, 32).Friends.Outgoing);
        }

        [Fact]
        public void CrossRequest_AutoAccepts_WithoutDuplicateRows()
        {
            using SocialTestContext context = new SocialTestContext();
            long first = context.Register("first");
            long second = context.Register("second");
            Assert.True(context.Social(first, VlbsSocialAction.FriendRequestSend, 40, targetId: (int)second).Ok);

            SocialDispatchResult dispatch = context.Send(
                second, VlbsSocialAction.FriendRequestSend, 41, targetId: (int)first);
            Assert.True(dispatch.Response.Ok);
            Assert.Single(dispatch.Response.Friends.Friends);
            Assert.Equal((int)first, dispatch.Response.Friends.Friends[0].AccountId);
            Assert.Equal(2, dispatch.Syncs.Count);
            Assert.All(dispatch.Syncs, target =>
                Assert.Equal((byte)VlbsSocialEvent.FriendsChanged, target.Sync.Event));
            Assert.Equal(1, StorageTestSupport.Scalar(
                context.Database.Path, "SELECT COUNT(*) FROM account_friends"));
            Assert.Equal(0, StorageTestSupport.Scalar(
                context.Database.Path, "SELECT COUNT(*) FROM friend_requests"));

            VlbsSocialResponse again = context.Social(
                second, VlbsSocialAction.FriendRequestSend, 42, targetId: (int)first);
            Assert.False(again.Ok);
            Assert.Equal(VlbsErrorCode.AlreadyFriends, again.Error);
        }

        [Fact]
        public void Remove_DeletesPair_PushesBoth_AndRepeatIsSafe()
        {
            using SocialTestContext context = new SocialTestContext();
            long first = context.Register("first");
            long second = context.Register("second");
            context.MakeFriends(first, second, 50);

            SocialDispatchResult dispatch = context.Send(
                first, VlbsSocialAction.FriendRemove, 52, targetId: (int)second);
            Assert.True(dispatch.Response.Ok);
            Assert.Empty(dispatch.Response.Friends.Friends);
            Assert.Equal(2, dispatch.Syncs.Count);
            Assert.Contains(dispatch.Syncs, target => target.AccountId == second
                && target.Sync.Event == (byte)VlbsSocialEvent.FriendsChanged);
            Assert.Equal(0, StorageTestSupport.Scalar(
                context.Database.Path, "SELECT COUNT(*) FROM account_friends"));

            SocialDispatchResult repeated = context.Send(
                first, VlbsSocialAction.FriendRemove, 53, targetId: (int)second);
            Assert.True(repeated.Response.Ok);
            Assert.Empty(repeated.Syncs);
            Assert.Empty(context.Social(second, VlbsSocialAction.GetFriends, 54).Friends.Friends);
        }

        [Fact]
        public void RequestErrors_SelfMissingAndDuplicates()
        {
            using SocialTestContext context = new SocialTestContext();
            long first = context.Register("first");
            long second = context.Register("second");

            Assert.Equal(VlbsErrorCode.BadState, context.Social(
                first, VlbsSocialAction.FriendRequestSend, 60, targetId: (int)first).Error);
            Assert.Equal(VlbsErrorCode.PlayerNotFound, context.Social(
                first, VlbsSocialAction.FriendRequestSend, 61, targetId: 9999).Error);
            Assert.Equal(VlbsErrorCode.PlayerNotFound, context.Social(
                first, VlbsSocialAction.FriendRequestSend, 62, targetId: 0).Error);
            Assert.True(context.Social(
                first, VlbsSocialAction.FriendRequestSend, 63, targetId: (int)second).Ok);
            Assert.Equal(VlbsErrorCode.AlreadyRequested, context.Social(
                first, VlbsSocialAction.FriendRequestSend, 64, targetId: (int)second).Error);
            Assert.Equal(VlbsErrorCode.RequestNotFound, context.Social(
                second, VlbsSocialAction.FriendRequestRespond, 66, targetId: 9999).Error);
            Assert.Equal(VlbsErrorCode.BadState, context.Social(
                second, VlbsSocialAction.FriendRequestRespond, 67, targetId: (int)second).Error);
            Assert.Equal(VlbsErrorCode.BadState, context.Social(
                first, VlbsSocialAction.FriendRemove, 68, targetId: (int)first).Error);
            Assert.Equal(VlbsErrorCode.PlayerNotFound, context.Social(
                first, VlbsSocialAction.FriendRemove, 69, targetId: 9999).Error);
            Assert.Equal(1, StorageTestSupport.Scalar(
                context.Database.Path, "SELECT COUNT(*) FROM friend_requests"));
        }

        [Fact]
        public void FriendLimit20_AcceptsTwentieth_RejectsTwentyFirst()
        {
            using SocialTestContext context = new SocialTestContext();
            long owner = context.Register("owner");
            long[] targets = ClanMembershipTests.RegisterBulk(context, "limit", 22);
            for (int i = 0; i < 19; i++)
            {
                InsertFriendship(context.Database.Path, owner, targets[i]);
            }

            Assert.True(context.Social(
                targets[19], VlbsSocialAction.FriendRequestSend, 70, targetId: (int)owner).Ok);
            VlbsSocialResponse twentieth = context.Social(
                owner, VlbsSocialAction.FriendRequestRespond, 71, targetId: (int)targets[19], value: 1);
            Assert.True(twentieth.Ok);
            Assert.Equal(20, twentieth.Friends.Friends.Length);

            VlbsSocialResponse requestByOwner = context.Social(
                owner, VlbsSocialAction.FriendRequestSend, 72, targetId: (int)targets[20]);
            Assert.False(requestByOwner.Ok);
            Assert.Equal(VlbsErrorCode.FriendListFull, requestByOwner.Error);
            VlbsSocialResponse requestToOwner = context.Social(
                targets[20], VlbsSocialAction.FriendRequestSend, 73, targetId: (int)owner);
            Assert.False(requestToOwner.Ok);
            Assert.Equal(VlbsErrorCode.FriendListFull, requestToOwner.Error);

            StorageTestSupport.Execute(
                context.Database.Path,
                "INSERT INTO friend_requests (from_id, to_id, created_at) VALUES ($from, $to, 100)",
                command =>
                {
                    command.Parameters.AddWithValue("$from", targets[20]);
                    command.Parameters.AddWithValue("$to", owner);
                });
            VlbsSocialResponse cross = context.Social(
                owner, VlbsSocialAction.FriendRequestSend, 74, targetId: (int)targets[20]);
            Assert.False(cross.Ok);
            Assert.Equal(VlbsErrorCode.FriendListFull, cross.Error);
            Assert.Equal(20, StorageTestSupport.Scalar(
                context.Database.Path, "SELECT COUNT(*) FROM account_friends"));
            Assert.Equal(1, StorageTestSupport.Scalar(
                context.Database.Path, "SELECT COUNT(*) FROM friend_requests"));
        }

        [Fact]
        public void OutgoingLimit50_RejectsFiftyFirst()
        {
            using SocialTestContext context = new SocialTestContext();
            long owner = context.Register("owner");
            long[] targets = ClanMembershipTests.RegisterBulk(context, "outgoing", 51);
            for (int i = 0; i < 50; i++)
            {
                StorageTestSupport.Execute(
                    context.Database.Path,
                    "INSERT INTO friend_requests (from_id, to_id, created_at) VALUES ($from, $to, 100)",
                    command =>
                    {
                        command.Parameters.AddWithValue("$from", owner);
                        command.Parameters.AddWithValue("$to", targets[i]);
                    });
            }

            VlbsSocialResponse result = context.Social(
                owner, VlbsSocialAction.FriendRequestSend, 80, targetId: (int)targets[50]);
            Assert.False(result.Ok);
            Assert.Equal(VlbsErrorCode.BadState, result.Error);
            Assert.Equal(50, StorageTestSupport.Scalar(
                context.Database.Path, "SELECT COUNT(*) FROM friend_requests"));
        }

        private static void InsertFriendship(string databasePath, long firstId, long secondId)
        {
            StorageTestSupport.Execute(
                databasePath,
                "INSERT INTO account_friends (account_id, friend_id, created_at) VALUES ($low, $high, 100)",
                command =>
                {
                    command.Parameters.AddWithValue("$low", Math.Min(firstId, secondId));
                    command.Parameters.AddWithValue("$high", Math.Max(firstId, secondId));
                });
        }
    }
}
