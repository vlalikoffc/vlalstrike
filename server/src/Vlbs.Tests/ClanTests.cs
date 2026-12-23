using System;
using System.Threading.Tasks;
using Vlbs.Protocol;
using Vlbs.Server.Net;
using Vlbs.Server.Social;
using Xunit;

namespace Vlbs.Tests
{
    public class ClanTests
    {
        [Fact]
        public void ClanCreate_Spends250Gold_CreatesLeaderAndSnapshot()
        {
            using SocialTestContext context = new SocialTestContext(startGold: 250);
            long leader = context.Register("leader", "Лидер");

            SocialDispatchResult dispatch = context.Send(
                leader, VlbsSocialAction.ClanCreate, 10, text: "  vLaL ", extra: " Vlal Team ");
            Assert.True(dispatch.Response.Ok);
            Assert.Equal(0L, context.Accounts.FindById(leader).Gold);
            VlbsClanSnapshot clan = dispatch.Response.Clan;
            Assert.True(clan.InClan);
            Assert.True(clan.ClanId > 0);
            Assert.Equal("VLAL", clan.Tag);
            Assert.Equal("Vlal Team", clan.Name);
            Assert.Equal((int)leader, clan.LeaderId);
            Assert.Single(clan.Members);
            Assert.Equal((int)leader, clan.Members[0].AccountId);
            Assert.Equal("Лидер", clan.Members[0].Name);
            Assert.Empty(clan.Invites);
            Assert.Single(dispatch.Syncs);
            Assert.Equal(leader, dispatch.Syncs[0].AccountId);
            Assert.Equal((byte)VlbsSocialEvent.ClanChanged, dispatch.Syncs[0].Sync.Event);
            Assert.Equal(1, StorageTestSupport.Scalar(
                context.Database.Path, "SELECT COUNT(*) FROM clans"));
            Assert.Equal(1, StorageTestSupport.Scalar(
                context.Database.Path, "SELECT COUNT(*) FROM clan_members"));
            Assert.Equal(1, context.SocialRevision(leader));

            long revision = context.SocialRevision(leader);
            SocialDispatchResult replay = context.Send(
                leader, VlbsSocialAction.ClanCreate, 10, text: "  vLaL ", extra: " Vlal Team ");
            Assert.True(replay.Response.Ok);
            Assert.Empty(replay.Syncs);
            Assert.Equal(0L, context.Accounts.FindById(leader).Gold);
            Assert.Equal(1, StorageTestSupport.Scalar(
                context.Database.Path, "SELECT COUNT(*) FROM clans"));
            Assert.Equal(revision, context.SocialRevision(leader));
        }

        [Fact]
        public void ClanCreate_InsufficientFunds_AndAlreadyInClan()
        {
            using SocialTestContext context = new SocialTestContext(startGold: 249);
            long leader = context.Register("leader", "Лидер");

            VlbsSocialResponse poor = context.Social(
                leader, VlbsSocialAction.ClanCreate, 20, text: "POOR", extra: "Poor");
            Assert.False(poor.Ok);
            Assert.Equal(VlbsErrorCode.InsufficientFunds, poor.Error);
            Assert.False(poor.Clan.InClan);
            Assert.Equal(249L, context.Accounts.FindById(leader).Gold);
            Assert.Equal(0, StorageTestSupport.Scalar(
                context.Database.Path, "SELECT COUNT(*) FROM clans"));

            context.SetGold(leader, 1000);
            Assert.True(context.Social(
                leader, VlbsSocialAction.ClanCreate, 21, text: "FIRST", extra: "First Clan").Ok);
            VlbsSocialResponse second = context.Social(
                leader, VlbsSocialAction.ClanCreate, 22, text: "SECOND", extra: "Second Clan");
            Assert.False(second.Ok);
            Assert.Equal(VlbsErrorCode.AlreadyInClan, second.Error);
            Assert.Equal(750L, context.Accounts.FindById(leader).Gold);
            Assert.Equal(1, StorageTestSupport.Scalar(
                context.Database.Path, "SELECT COUNT(*) FROM clans"));
        }

        [Fact]
        public void ClanCreate_TagTakenInAnotherCase_AndTagFreedAfterDelete()
        {
            using SocialTestContext context = new SocialTestContext();
            long first = context.Register("first", "Первый");
            long second = context.Register("second", "Второй");
            Assert.True(context.Social(
                first, VlbsSocialAction.ClanCreate, 30, text: "VLAL", extra: "First").Ok);

            VlbsSocialResponse taken = context.Social(
                second, VlbsSocialAction.ClanCreate, 31, text: " vlal ", extra: "Second");
            Assert.False(taken.Ok);
            Assert.Equal(VlbsErrorCode.ClanTagTaken, taken.Error);
            Assert.Equal(999999L, context.Accounts.FindById(second).Gold);

            Assert.True(context.Social(first, VlbsSocialAction.ClanDelete, 32).Ok);
            Assert.True(context.Social(
                second, VlbsSocialAction.ClanCreate, 33, text: "vlal", extra: "Second").Ok);
            Assert.Equal(1, StorageTestSupport.Scalar(
                context.Database.Path, "SELECT COUNT(*) FROM clans WHERE tag = 'VLAL'"));
        }

        [Theory]
        [InlineData("", VlbsErrorCode.InvalidTag)]
        [InlineData("   ", VlbsErrorCode.InvalidTag)]
        [InlineData("ABCDEFG", VlbsErrorCode.InvalidTag)]
        [InlineData("AB CD", VlbsErrorCode.InvalidTag)]
        [InlineData("АБВ", VlbsErrorCode.InvalidTag)]
        [InlineData("A-B", VlbsErrorCode.InvalidTag)]
        [InlineData("A_B", VlbsErrorCode.InvalidTag)]
        [InlineData("  abc  ", VlbsErrorCode.None)]
        [InlineData("a1", VlbsErrorCode.None)]
        [InlineData("ABCDEF", VlbsErrorCode.None)]
        [InlineData("0", VlbsErrorCode.None)]
        public void ClanRules_TagValidation(string rawTag, VlbsErrorCode expected)
        {
            VlbsErrorCode actual = ClanRules.ValidateTag(rawTag, out string tag);
            Assert.Equal(expected, actual);
            if (expected == VlbsErrorCode.None)
            {
                Assert.Equal(rawTag.Trim().ToUpperInvariant(), tag);
            }
        }

        [Theory]
        [InlineData("", VlbsErrorCode.InvalidName)]
        [InlineData("   ", VlbsErrorCode.InvalidName)]
        [InlineData("A", VlbsErrorCode.InvalidName)]
        [InlineData("1234567890123456", VlbsErrorCode.InvalidName)]
        [InlineData("Клан", VlbsErrorCode.InvalidName)]
        [InlineData("A_B", VlbsErrorCode.InvalidName)]
        [InlineData("A[B]", VlbsErrorCode.InvalidName)]
        [InlineData("A<B>", VlbsErrorCode.InvalidName)]
        [InlineData("A\u0001B", VlbsErrorCode.InvalidName)]
        [InlineData("AB", VlbsErrorCode.None)]
        [InlineData("Ab-1 2", VlbsErrorCode.None)]
        [InlineData("123456789012345", VlbsErrorCode.None)]
        public void ClanRules_NameValidation(string rawName, VlbsErrorCode expected)
        {
            VlbsErrorCode actual = ClanRules.ValidateName(rawName, out string name);
            Assert.Equal(expected, actual);
            if (expected == VlbsErrorCode.None)
            {
                Assert.Equal(rawName.Trim(), name);
            }
        }

        [Fact]
        public void ClanCreate_InvalidTagOrName_ReturnsRuleError_WithoutSpendingGold()
        {
            using SocialTestContext context = new SocialTestContext(startGold: 1000);
            long leader = context.Register("leader");
            VlbsSocialResponse badTag = context.Social(
                leader, VlbsSocialAction.ClanCreate, 40, text: "КЛАН", extra: "Valid");
            Assert.False(badTag.Ok);
            Assert.Equal(VlbsErrorCode.InvalidTag, badTag.Error);
            VlbsSocialResponse badName = context.Social(
                leader, VlbsSocialAction.ClanCreate, 41, text: "VALID", extra: "Кириллица");
            Assert.False(badName.Ok);
            Assert.Equal(VlbsErrorCode.InvalidName, badName.Error);
            Assert.Equal(1000L, context.Accounts.FindById(leader).Gold);
            Assert.False(context.Social(leader, VlbsSocialAction.GetClan, 42).Clan.InClan);
        }

        [Fact]
        public async Task ConcurrentCreate_SameTag_OnlyOneClanCreated()
        {
            using SocialTestContext context = new SocialTestContext(startGold: 250);
            long first = context.Register("first");
            long second = context.Register("second");

            Task<SocialDispatchResult> firstTask = Task.Run(() =>
                context.Send(first, VlbsSocialAction.ClanCreate, 50, text: "RACE", extra: "First"));
            Task<SocialDispatchResult> secondTask = Task.Run(() =>
                context.Send(second, VlbsSocialAction.ClanCreate, 51, text: "race", extra: "Second"));
            SocialDispatchResult[] results = await Task.WhenAll(firstTask, secondTask);

            int successes = 0;
            foreach (SocialDispatchResult result in results)
            {
                if (result.Response.Ok)
                {
                    successes++;
                }
                else
                {
                    Assert.Equal(VlbsErrorCode.ClanTagTaken, result.Response.Error);
                }
            }
            Assert.Equal(1, successes);
            Assert.Equal(1, StorageTestSupport.Scalar(
                context.Database.Path, "SELECT COUNT(*) FROM clans"));
            Assert.Equal(1, StorageTestSupport.Scalar(
                context.Database.Path, "SELECT COUNT(*) FROM clan_members"));
            long spent = (250 - context.Accounts.FindById(first).Gold)
                + (250 - context.Accounts.FindById(second).Gold);
            Assert.Equal(250L, spent);
        }

        [Fact]
        public async Task ConcurrentCreate_SameAccount_OnlyOneSucceeds()
        {
            using SocialTestContext context = new SocialTestContext(startGold: 1000);
            long leader = context.Register("leader");

            Task<SocialDispatchResult> firstTask = Task.Run(() =>
                context.Send(leader, VlbsSocialAction.ClanCreate, 60, text: "ONE", extra: "One Clan"));
            Task<SocialDispatchResult> secondTask = Task.Run(() =>
                context.Send(leader, VlbsSocialAction.ClanCreate, 61, text: "TWO", extra: "Two Clan"));
            SocialDispatchResult[] results = await Task.WhenAll(firstTask, secondTask);

            int successes = 0;
            foreach (SocialDispatchResult result in results)
            {
                if (result.Response.Ok)
                {
                    successes++;
                }
                else
                {
                    Assert.Equal(VlbsErrorCode.AlreadyInClan, result.Response.Error);
                }
            }
            Assert.Equal(1, successes);
            Assert.Equal(1, StorageTestSupport.Scalar(
                context.Database.Path, "SELECT COUNT(*) FROM clans"));
            Assert.Equal(750L, context.Accounts.FindById(leader).Gold);
        }

        [Fact]
        public void CreateRollback_OnException_DoesNotSpendGold()
        {
            using SocialTestContext context = new SocialTestContext(startGold: 1000);
            long leader = context.Register("leader");
            long nowSeconds = context.Clock.Now().ToUnixTimeSeconds();

            var result = context.Clans.Execute(
                leader,
                70,
                (byte)VlbsSocialAction.ClanCreate,
                nowSeconds,
                tx =>
                {
                    Assert.True(tx.DeductGold(leader, ClanRules.CreationCostGold));
                    throw new InvalidOperationException("сбой после списания");
                });
            Assert.False(result.Receipt.Ok);
            Assert.Equal(VlbsErrorCode.Internal, result.Receipt.Error);
            Assert.Equal(1000L, context.Accounts.FindById(leader).Gold);
            Assert.Equal(0, StorageTestSupport.Scalar(
                context.Database.Path, "SELECT COUNT(*) FROM social_receipts"));
        }

        [Fact]
        public void GetClan_OutsiderSeesNoClan_AndInvitesOnlyForLeader()
        {
            using SocialTestContext context = new SocialTestContext();
            long leader = context.Register("leader", "Лидер");
            long member = context.Register("member", "Участник");
            long outsider = context.Register("outsider", "Чужой");
            Assert.True(context.Social(
                leader, VlbsSocialAction.ClanCreate, 80, text: "OBS", extra: "Observed").Ok);
            long clanId = context.Social(leader, VlbsSocialAction.GetClan, 81).Clan.ClanId;
            Assert.True(context.Social(leader, VlbsSocialAction.ClanInvite, 82, targetId: (int)member).Ok);
            Assert.True(context.Social(leader, VlbsSocialAction.ClanInvite, 83, targetId: (int)outsider).Ok);
            Assert.True(context.Social(
                member, VlbsSocialAction.ClanInviteRespond, 84, targetId: (int)clanId, value: 1).Ok);

            VlbsSocialResponse memberView = context.Social(member, VlbsSocialAction.GetClan, 85);
            Assert.True(memberView.Clan.InClan);
            Assert.Equal("OBS", memberView.Clan.Tag);
            Assert.Empty(memberView.Clan.Invites);
            VlbsSocialResponse leaderView = context.Social(leader, VlbsSocialAction.GetClan, 86);
            Assert.Single(leaderView.Clan.Invites);
            Assert.Equal("OBS", leaderView.Clan.Invites[0].Tag);
            Assert.Equal("Observed", leaderView.Clan.Invites[0].Name);
            Assert.Equal((int)leader, leaderView.Clan.Invites[0].InvitedBy);
            Assert.Equal("Лидер", leaderView.Clan.Invites[0].InviterName);
            Assert.Equal(
                (context.Clock.Now().ToUnixTimeSeconds() + ClanRules.InviteLifetimeSeconds) * 1000,
                leaderView.Clan.Invites[0].ExpiresAt);
            VlbsSocialResponse outsiderView = context.Social(outsider, VlbsSocialAction.GetClan, 87);
            Assert.False(outsiderView.Clan.InClan);
            Assert.Equal(0, outsiderView.Clan.ClanId);
            Assert.Equal("OBS", outsiderView.Clan.Invites[0].Tag);
            Assert.Single(outsiderView.Clan.Invites);

            SocialDispatchResult anonymous = context.Handler.Handle(
                0, SocialUdp.Request(VlbsSocialAction.GetClan, 88));
            Assert.False(anonymous.Response.Ok);
            Assert.Equal(VlbsErrorCode.NotAuthenticated, anonymous.Response.Error);
        }
    }
}
