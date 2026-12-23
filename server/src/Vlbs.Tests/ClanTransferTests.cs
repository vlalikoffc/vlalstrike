using System.Threading.Tasks;
using Vlbs.Protocol;
using Vlbs.Server.Net;
using Vlbs.Server.Social;
using Xunit;

namespace Vlbs.Tests
{
    public class ClanTransferTests
    {
        [Fact]
        public void TransferLeadership_Success_UpdatesRolesRevisionsAndSyncs()
        {
            using SocialTestContext context = new SocialTestContext();
            long leader = context.Register("leader", "Лидер");
            long first = context.Register("first", "Первый");
            long second = context.Register("second", "Второй");
            long clanId = ClanMembershipTests.CreateClan(context, leader, "TRN", "Transfer Clan");
            ClanMembershipTests.AddMember(context, leader, first, clanId, 10);
            ClanMembershipTests.AddMember(context, leader, second, clanId, 12);
            long leaderRevision = context.Accounts.FindById(leader).Revision;
            long firstRevision = context.Accounts.FindById(first).Revision;
            long secondRevision = context.Accounts.FindById(second).Revision;
            long leaderSocial = context.SocialRevision(leader);
            long firstSocial = context.SocialRevision(first);

            SocialDispatchResult dispatch = context.Send(
                leader, VlbsSocialAction.ClanTransferLeadership, 20, targetId: (int)first);
            Assert.True(dispatch.Response.Ok);
            Assert.Equal((int)first, dispatch.Response.Clan.LeaderId);
            Assert.Equal(3, dispatch.Response.Clan.Members.Length);
            Assert.Equal(3, dispatch.Syncs.Count);
            foreach (long member in new[] { leader, first, second })
            {
                Assert.Contains(dispatch.Syncs, sync => sync.AccountId == member
                    && sync.Sync.Event == (byte)VlbsSocialEvent.ClanChanged
                    && sync.Sync.Clan.LeaderId == (int)first);
            }
            Assert.Equal(leaderRevision + 1, context.Accounts.FindById(leader).Revision);
            Assert.Equal(firstRevision + 1, context.Accounts.FindById(first).Revision);
            Assert.Equal(secondRevision, context.Accounts.FindById(second).Revision);
            Assert.True(context.SocialRevision(leader) > leaderSocial);
            Assert.True(context.SocialRevision(first) > firstSocial);
            Assert.Equal(first, StorageTestSupport.Scalar(
                context.Database.Path, "SELECT leader_id FROM clans WHERE id = $id",
                command => command.Parameters.AddWithValue("$id", clanId)));
            Assert.Equal(3, StorageTestSupport.Scalar(
                context.Database.Path, "SELECT COUNT(*) FROM clan_members WHERE clan_id = $id",
                command => command.Parameters.AddWithValue("$id", clanId)));

            SocialDispatchResult replay = context.Send(
                leader, VlbsSocialAction.ClanTransferLeadership, 20, targetId: (int)first);
            Assert.True(replay.Response.Ok);
            Assert.Empty(replay.Syncs);
            Assert.Equal(first, StorageTestSupport.Scalar(
                context.Database.Path, "SELECT leader_id FROM clans WHERE id = $id",
                command => command.Parameters.AddWithValue("$id", clanId)));

            VlbsSocialResponse formerLeader = context.Social(
                leader, VlbsSocialAction.ClanTransferLeadership, 21, targetId: (int)second);
            Assert.False(formerLeader.Ok);
            Assert.Equal(VlbsErrorCode.NotClanLeader, formerLeader.Error);

            context.Restart();
            VlbsClanSnapshot leaderView = context.Social(first, VlbsSocialAction.GetClan, 22).Clan;
            Assert.True(leaderView.InClan);
            Assert.Equal((int)first, leaderView.LeaderId);
            Assert.Equal(3, leaderView.Members.Length);
            VlbsClanSnapshot memberView = context.Social(leader, VlbsSocialAction.GetClan, 23).Clan;
            Assert.Equal((int)first, memberView.LeaderId);
        }

        [Fact]
        public void TransferLeadership_Errors_DoNotChangeState()
        {
            using SocialTestContext context = new SocialTestContext();
            long leader = context.Register("leader", "Лидер");
            long member = context.Register("member", "Участник");
            long stranger = context.Register("stranger", "Чужой");
            long otherLeader = context.Register("otherLeader", "Другой");
            long otherMember = context.Register("otherMember", "Другой-участник");
            long clanId = ClanMembershipTests.CreateClan(context, leader, "ERR", "Errors Clan");
            ClanMembershipTests.AddMember(context, leader, member, clanId, 30);
            long otherClanId = ClanMembershipTests.CreateClan(context, otherLeader, "OTH", "Other Clan", 32);
            ClanMembershipTests.AddMember(context, otherLeader, otherMember, otherClanId, 34);
            long leaderRevision = context.Accounts.FindById(leader).Revision;
            long memberRevision = context.Accounts.FindById(member).Revision;

            Assert.Equal(VlbsErrorCode.NotClanLeader, context.Social(
                member, VlbsSocialAction.ClanTransferLeadership, 40, targetId: (int)leader).Error);
            Assert.Equal(VlbsErrorCode.BadState, context.Social(
                leader, VlbsSocialAction.ClanTransferLeadership, 41, targetId: (int)leader).Error);
            Assert.Equal(VlbsErrorCode.PlayerNotFound, context.Social(
                leader, VlbsSocialAction.ClanTransferLeadership, 42, targetId: 99999).Error);
            Assert.Equal(VlbsErrorCode.NotInClan, context.Social(
                leader, VlbsSocialAction.ClanTransferLeadership, 43, targetId: (int)stranger).Error);
            Assert.Equal(VlbsErrorCode.NotInClan, context.Social(
                leader, VlbsSocialAction.ClanTransferLeadership, 44, targetId: (int)otherMember).Error);
            SocialDispatchResult anonymous = context.Handler.Handle(
                0, SocialUdp.Request(VlbsSocialAction.ClanTransferLeadership, 45, targetId: (int)member));
            Assert.False(anonymous.Response.Ok);
            Assert.Equal(VlbsErrorCode.NotAuthenticated, anonymous.Response.Error);

            Assert.Equal(leader, StorageTestSupport.Scalar(
                context.Database.Path, "SELECT leader_id FROM clans WHERE id = $id",
                command => command.Parameters.AddWithValue("$id", clanId)));
            Assert.Equal(leaderRevision, context.Accounts.FindById(leader).Revision);
            Assert.Equal(memberRevision, context.Accounts.FindById(member).Revision);
        }

        [Fact]
        public async Task TransferLeadership_RaceBetweenTwoTargets_OnlyOneWins()
        {
            using SocialTestContext context = new SocialTestContext();
            long leader = context.Register("leader");
            long first = context.Register("first");
            long second = context.Register("second");
            long clanId = ClanMembershipTests.CreateClan(context, leader, "RAC", "Race Clan");
            ClanMembershipTests.AddMember(context, leader, first, clanId, 50);
            ClanMembershipTests.AddMember(context, leader, second, clanId, 52);

            Task<SocialDispatchResult> firstTask = Task.Run(() => context.Send(
                leader, VlbsSocialAction.ClanTransferLeadership, 60, targetId: (int)first));
            Task<SocialDispatchResult> secondTask = Task.Run(() => context.Send(
                leader, VlbsSocialAction.ClanTransferLeadership, 61, targetId: (int)second));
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
                    Assert.Equal(VlbsErrorCode.NotClanLeader, result.Response.Error);
                }
            }
            Assert.Equal(1, successes);
            long newLeader = StorageTestSupport.Scalar(
                context.Database.Path, "SELECT leader_id FROM clans WHERE id = $id",
                command => command.Parameters.AddWithValue("$id", clanId));
            Assert.True(newLeader == first || newLeader == second);
            Assert.Equal(3, StorageTestSupport.Scalar(
                context.Database.Path, "SELECT COUNT(*) FROM clan_members WHERE clan_id = $id",
                command => command.Parameters.AddWithValue("$id", clanId)));
            Assert.Equal(1, StorageTestSupport.Scalar(
                context.Database.Path,
                "SELECT COUNT(*) FROM clan_members WHERE clan_id = $id AND account_id = $leader",
                command =>
                {
                    command.Parameters.AddWithValue("$id", clanId);
                    command.Parameters.AddWithValue("$leader", leader);
                }));
        }

        [Fact]
        public async Task TransferLeadership_RaceWithDelete_LeavesConsistentState()
        {
            using SocialTestContext context = new SocialTestContext();
            long leader = context.Register("leader");
            long member = context.Register("member");
            long clanId = ClanMembershipTests.CreateClan(context, leader, "RCD", "Race Delete");
            ClanMembershipTests.AddMember(context, leader, member, clanId, 70);

            Task<SocialDispatchResult> transferTask = Task.Run(() => context.Send(
                leader, VlbsSocialAction.ClanTransferLeadership, 80, targetId: (int)member));
            Task<SocialDispatchResult> deleteTask = Task.Run(() => context.Send(
                leader, VlbsSocialAction.ClanDelete, 81));
            SocialDispatchResult[] results = await Task.WhenAll(transferTask, deleteTask);

            int successes = (results[0].Response.Ok ? 1 : 0) + (results[1].Response.Ok ? 1 : 0);
            Assert.Equal(1, successes);
            long clans = StorageTestSupport.Scalar(context.Database.Path, "SELECT COUNT(*) FROM clans");
            if (clans == 0)
            {
                Assert.True(results[1].Response.Ok);
                Assert.Equal(0, StorageTestSupport.Scalar(
                    context.Database.Path, "SELECT COUNT(*) FROM clan_members"));
            }
            else
            {
                Assert.True(results[0].Response.Ok);
                long newLeader = StorageTestSupport.Scalar(
                    context.Database.Path, "SELECT leader_id FROM clans WHERE id = $id",
                    command => command.Parameters.AddWithValue("$id", clanId));
                Assert.Equal(member, newLeader);
                Assert.Equal(1, StorageTestSupport.Scalar(
                    context.Database.Path,
                    "SELECT COUNT(*) FROM clan_members WHERE clan_id = $id AND account_id = $leader",
                    command =>
                    {
                        command.Parameters.AddWithValue("$id", clanId);
                        command.Parameters.AddWithValue("$leader", newLeader);
                    }));
            }
        }
    }
}
