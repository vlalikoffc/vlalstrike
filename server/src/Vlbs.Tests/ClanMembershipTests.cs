using System;
using Vlbs.Protocol;
using Vlbs.Server.Net;
using Vlbs.Server.Social;
using Xunit;

namespace Vlbs.Tests
{
    public class ClanMembershipTests
    {
        [Fact]
        public void Invite_LeaderOnly_TargetChecks_SyncsAndSnapshot()
        {
            using SocialTestContext context = new SocialTestContext();
            long leader = context.Register("leader", "Лидер");
            long member = context.Register("member", "Участник");
            long target = context.Register("target", "Цель");
            long clanId = CreateClan(context, leader, "INVT", "Invite Clan");

            Assert.True(context.Social(leader, VlbsSocialAction.ClanInvite, 20, targetId: (int)member).Ok);
            Assert.True(context.Social(
                member, VlbsSocialAction.ClanInviteRespond, 21, targetId: (int)clanId, value: 1).Ok);
            VlbsSocialResponse notLeader = context.Social(
                member, VlbsSocialAction.ClanInvite, 22, targetId: (int)target);
            Assert.False(notLeader.Ok);
            Assert.Equal(VlbsErrorCode.NotClanLeader, notLeader.Error);

            SocialDispatchResult dispatch = context.Send(
                leader, VlbsSocialAction.ClanInvite, 23, targetId: (int)target);
            Assert.True(dispatch.Response.Ok);
            Assert.Equal(2, dispatch.Syncs.Count);
            Assert.Contains(dispatch.Syncs, sync => sync.AccountId == leader
                && sync.Sync.Event == (byte)VlbsSocialEvent.ClanChanged
                && sync.Sync.Clan.Invites.Length == 1);
            Assert.Contains(dispatch.Syncs, sync => sync.AccountId == target
                && sync.Sync.Event == (byte)VlbsSocialEvent.ClanInviteNew
                && sync.Sync.Invite.Tag == "INVT"
                && sync.Sync.Invite.ClanId == (int)clanId
                && sync.Sync.Invite.InvitedBy == (int)leader
                && sync.Sync.Invite.InviterName == "Лидер"
                && sync.Sync.Invite.ExpiresAt ==
                    (context.Clock.Now().ToUnixTimeSeconds() + ClanRules.InviteLifetimeSeconds) * 1000);

            VlbsSocialResponse targetView = context.Social(target, VlbsSocialAction.GetClan, 24);
            Assert.False(targetView.Clan.InClan);
            Assert.Single(targetView.Clan.Invites);
            Assert.Equal("INVT", targetView.Clan.Invites[0].Tag);
            Assert.Equal("Invite Clan", targetView.Clan.Invites[0].Name);

            Assert.Equal(VlbsErrorCode.PlayerNotFound, context.Social(
                leader, VlbsSocialAction.ClanInvite, 25, targetId: 99999).Error);
            Assert.Equal(VlbsErrorCode.PlayerNotFound, context.Social(
                leader, VlbsSocialAction.ClanInvite, 26, targetId: 0).Error);
            Assert.Equal(VlbsErrorCode.AlreadyInClan, context.Social(
                leader, VlbsSocialAction.ClanInvite, 27, targetId: (int)leader).Error);
            Assert.Equal(VlbsErrorCode.AlreadyInClan, context.Social(
                leader, VlbsSocialAction.ClanInvite, 28, targetId: (int)member).Error);
            Assert.Equal(VlbsErrorCode.BadState, context.Social(
                leader, VlbsSocialAction.ClanInvite, 29, targetId: (int)target).Error);
        }

        [Fact]
        public void Invite_Limit20_ExpiryFreesSlot_AndFullClanRejected()
        {
            using SocialTestContext context = new SocialTestContext();
            long leader = context.Register("leader");
            long clanId = CreateClan(context, leader, "LIM", "Limit Clan");
            long[] targets = RegisterBulk(context, "invite", 22);
            for (int i = 0; i < 20; i++)
            {
                Assert.True(context.Social(
                    leader, VlbsSocialAction.ClanInvite, (ulong)(100 + i), targetId: (int)targets[i]).Ok);
            }
            VlbsSocialResponse fullInvites = context.Social(
                leader, VlbsSocialAction.ClanInvite, 130, targetId: (int)targets[20]);
            Assert.False(fullInvites.Ok);
            Assert.Equal(VlbsErrorCode.BadState, fullInvites.Error);
            Assert.Equal(20, StorageTestSupport.Scalar(
                context.Database.Path, "SELECT COUNT(*) FROM clan_invites"));

            context.Clock.Advance(TimeSpan.FromSeconds(ClanRules.InviteLifetimeSeconds));
            VlbsSocialResponse renewed = context.Social(
                leader, VlbsSocialAction.ClanInvite, 131, targetId: (int)targets[20]);
            Assert.True(renewed.Ok);
            Assert.Equal(1, StorageTestSupport.Scalar(
                context.Database.Path, "SELECT COUNT(*) FROM clan_invites WHERE expires_at > $now",
                command => command.Parameters.AddWithValue("$now", context.Clock.Now().ToUnixTimeSeconds())));

            long[] members = RegisterBulk(context, "member", 19);
            long extra = context.Register("extra");
            Assert.True(context.Social(
                leader, VlbsSocialAction.ClanInvite, 132, targetId: (int)targets[21]).Ok);
            for (int i = 0; i < members.Length; i++)
            {
                StorageTestSupport.Execute(
                    context.Database.Path,
                    "INSERT INTO clan_members (clan_id, account_id, joined_at) VALUES ($clan, $account, 100)",
                    command =>
                    {
                        command.Parameters.AddWithValue("$clan", clanId);
                        command.Parameters.AddWithValue("$account", members[i]);
                    });
            }
            Assert.Equal(20, StorageTestSupport.Scalar(
                context.Database.Path, "SELECT COUNT(*) FROM clan_members"));
            VlbsSocialResponse inviteFull = context.Social(
                leader, VlbsSocialAction.ClanInvite, 133, targetId: (int)extra);
            Assert.False(inviteFull.Ok);
            Assert.Equal(VlbsErrorCode.ClanFull, inviteFull.Error);
            VlbsSocialResponse respondFull = context.Social(
                targets[21], VlbsSocialAction.ClanInviteRespond, 134, targetId: (int)clanId, value: 1);
            Assert.False(respondFull.Ok);
            Assert.Equal(VlbsErrorCode.ClanFull, respondFull.Error);
            Assert.Equal(20, StorageTestSupport.Scalar(
                context.Database.Path, "SELECT COUNT(*) FROM clan_members"));
        }

        [Fact]
        public void InviteRespond_AcceptDecline_Expired_Stranger()
        {
            using SocialTestContext context = new SocialTestContext();
            long leader = context.Register("leader", "Лидер");
            long first = context.Register("first", "Первый");
            long second = context.Register("second", "Второй");
            long stranger = context.Register("stranger", "Чужой");
            long clanId = CreateClan(context, leader, "RSP", "Respond Clan");

            Assert.True(context.Social(leader, VlbsSocialAction.ClanInvite, 30, targetId: (int)first).Ok);
            Assert.True(context.Social(leader, VlbsSocialAction.ClanInvite, 31, targetId: (int)second).Ok);
            VlbsSocialResponse alien = context.Social(
                stranger, VlbsSocialAction.ClanInviteRespond, 32, targetId: (int)clanId, value: 1);
            Assert.False(alien.Ok);
            Assert.Equal(VlbsErrorCode.InviteNotFound, alien.Error);
            Assert.Equal(VlbsErrorCode.InviteNotFound, context.Social(
                first, VlbsSocialAction.ClanInviteRespond, 33, targetId: 99999, value: 1).Error);

            SocialDispatchResult declined = context.Send(
                first, VlbsSocialAction.ClanInviteRespond, 34, targetId: (int)clanId, value: 0);
            Assert.True(declined.Response.Ok);
            Assert.False(declined.Response.Clan.InClan);
            Assert.Equal(2, declined.Syncs.Count);
            Assert.Contains(declined.Syncs, sync => sync.AccountId == leader
                && sync.Sync.Clan.Invites.Length == 1);
            Assert.Equal(0, StorageTestSupport.Scalar(
                context.Database.Path, "SELECT COUNT(*) FROM clan_members WHERE account_id = $account",
                command => command.Parameters.AddWithValue("$account", first)));

            long leaderRevision = context.SocialRevision(leader);
            long secondRevision = context.SocialRevision(second);
            SocialDispatchResult accepted = context.Send(
                second, VlbsSocialAction.ClanInviteRespond, 35, targetId: (int)clanId, value: 1);
            Assert.True(accepted.Response.Ok);
            Assert.True(accepted.Response.Clan.InClan);
            Assert.Equal("RSP", accepted.Response.Clan.Tag);
            Assert.Equal(2, accepted.Response.Clan.Members.Length);
            Assert.Equal(2, accepted.Syncs.Count);
            Assert.Contains(accepted.Syncs, sync => sync.AccountId == leader
                && sync.Sync.Event == (byte)VlbsSocialEvent.ClanChanged);
            Assert.Contains(accepted.Syncs, sync => sync.AccountId == second
                && sync.Sync.Clan.InClan && sync.Sync.Clan.Members.Length == 2);
            Assert.Equal(leaderRevision + 1, context.SocialRevision(leader));
            Assert.Equal(secondRevision + 1, context.SocialRevision(second));
            Assert.Equal(0, StorageTestSupport.Scalar(
                context.Database.Path, "SELECT COUNT(*) FROM clan_invites"));

            Assert.True(context.Social(leader, VlbsSocialAction.ClanInvite, 36, targetId: (int)first).Ok);
            context.Clock.Advance(TimeSpan.FromSeconds(ClanRules.InviteLifetimeSeconds));
            VlbsSocialResponse expiredView = context.Social(first, VlbsSocialAction.GetClan, 37);
            Assert.Empty(expiredView.Clan.Invites);
            VlbsSocialResponse expiredRespond = context.Social(
                first, VlbsSocialAction.ClanInviteRespond, 38, targetId: (int)clanId, value: 1);
            Assert.False(expiredRespond.Ok);
            Assert.Equal(VlbsErrorCode.InviteNotFound, expiredRespond.Error);
            Assert.Equal(1, context.Clans.PurgeExpiredInvites(context.Clock.Now().ToUnixTimeSeconds()));
            Assert.Equal(0, StorageTestSupport.Scalar(
                context.Database.Path, "SELECT COUNT(*) FROM clan_invites"));
        }

        [Fact]
        public void ClanKick_LeaderOnly_AndSyncsRemovedMember()
        {
            using SocialTestContext context = new SocialTestContext();
            long leader = context.Register("leader", "Лидер");
            long member = context.Register("member", "Участник");
            long stranger = context.Register("stranger", "Чужой");
            long clanId = CreateClan(context, leader, "KCK", "Kick Clan");
            AddMember(context, leader, member, clanId, 40);

            Assert.Equal(VlbsErrorCode.NotClanLeader, context.Social(
                member, VlbsSocialAction.ClanKick, 43, targetId: (int)leader).Error);
            Assert.Equal(VlbsErrorCode.BadState, context.Social(
                leader, VlbsSocialAction.ClanKick, 44, targetId: (int)leader).Error);
            Assert.Equal(VlbsErrorCode.PlayerNotFound, context.Social(
                leader, VlbsSocialAction.ClanKick, 45, targetId: 99999).Error);
            Assert.Equal(VlbsErrorCode.NotInClan, context.Social(
                leader, VlbsSocialAction.ClanKick, 46, targetId: (int)stranger).Error);

            SocialDispatchResult kicked = context.Send(
                leader, VlbsSocialAction.ClanKick, 47, targetId: (int)member);
            Assert.True(kicked.Response.Ok);
            Assert.Single(kicked.Response.Clan.Members);
            Assert.Equal(2, kicked.Syncs.Count);
            Assert.Contains(kicked.Syncs, sync => sync.AccountId == member
                && sync.Sync.Event == (byte)VlbsSocialEvent.ClanChanged
                && !sync.Sync.Clan.InClan);
            Assert.Contains(kicked.Syncs, sync => sync.AccountId == leader
                && sync.Sync.Clan.Members.Length == 1);
            Assert.False(context.Social(member, VlbsSocialAction.GetClan, 48).Clan.InClan);
            Assert.Equal(0, StorageTestSupport.Scalar(
                context.Database.Path, "SELECT COUNT(*) FROM clan_members WHERE account_id = $account",
                command => command.Parameters.AddWithValue("$account", member)));
        }

        [Fact]
        public void ClanLeave_MemberLeaves_LeaderCannotLeave()
        {
            using SocialTestContext context = new SocialTestContext();
            long leader = context.Register("leader", "Лидер");
            long member = context.Register("member", "Участник");
            long clanId = CreateClan(context, leader, "LEV", "Leave Clan");
            AddMember(context, leader, member, clanId, 50);

            Assert.Equal(VlbsErrorCode.LeaderCannotLeave, context.Social(
                leader, VlbsSocialAction.ClanLeave, 53).Error);
            SocialDispatchResult left = context.Send(member, VlbsSocialAction.ClanLeave, 54);
            Assert.True(left.Response.Ok);
            Assert.False(left.Response.Clan.InClan);
            Assert.Equal(2, left.Syncs.Count);
            Assert.Contains(left.Syncs, sync => sync.AccountId == member && !sync.Sync.Clan.InClan);
            Assert.Contains(left.Syncs, sync => sync.AccountId == leader
                && sync.Sync.Clan.Members.Length == 1);
            Assert.Equal(VlbsErrorCode.NotInClan, context.Social(
                member, VlbsSocialAction.ClanLeave, 55).Error);
            Assert.True(context.Social(leader, VlbsSocialAction.GetClan, 56).Clan.InClan);
        }

        [Fact]
        public void ClanDelete_LeaderOnly_DeletesAllAndFreesTag()
        {
            using SocialTestContext context = new SocialTestContext();
            long leader = context.Register("leader", "Лидер");
            long member = context.Register("member", "Участник");
            long outsider = context.Register("outsider", "Чужой");
            long clanId = CreateClan(context, leader, "DEL", "Delete Clan");
            AddMember(context, leader, member, clanId, 60);
            Assert.True(context.Social(leader, VlbsSocialAction.ClanInvite, 63, targetId: (int)outsider).Ok);
            Assert.True(context.ClansService.ClanChatSend(leader, "сообщение", 1, 64).Response.Ok);

            Assert.Equal(VlbsErrorCode.NotClanLeader, context.Social(
                member, VlbsSocialAction.ClanDelete, 65).Error);
            SocialDispatchResult deleted = context.Send(leader, VlbsSocialAction.ClanDelete, 66);
            Assert.True(deleted.Response.Ok);
            Assert.False(deleted.Response.Clan.InClan);
            Assert.Equal(2, deleted.Syncs.Count);
            Assert.Contains(deleted.Syncs, sync => sync.AccountId == leader && !sync.Sync.Clan.InClan);
            Assert.Contains(deleted.Syncs, sync => sync.AccountId == member && !sync.Sync.Clan.InClan);
            Assert.Equal(0, StorageTestSupport.Scalar(context.Database.Path, "SELECT COUNT(*) FROM clans"));
            Assert.Equal(0, StorageTestSupport.Scalar(context.Database.Path, "SELECT COUNT(*) FROM clan_members"));
            Assert.Equal(0, StorageTestSupport.Scalar(context.Database.Path, "SELECT COUNT(*) FROM clan_invites"));
            Assert.Equal(0, StorageTestSupport.Scalar(context.Database.Path, "SELECT COUNT(*) FROM clan_messages"));

            SocialDispatchResult replay = context.Send(leader, VlbsSocialAction.ClanDelete, 66);
            Assert.True(replay.Response.Ok);
            Assert.Empty(replay.Syncs);
            Assert.True(context.Social(
                outsider, VlbsSocialAction.ClanCreate, 67, text: "DEL", extra: "Reuse Tag").Ok);
        }

        [Fact]
        public void Replay_InviteRespondKickLeave_DoesNotMutateOrSyncAgain()
        {
            using SocialTestContext context = new SocialTestContext();
            long leader = context.Register("leader");
            long first = context.Register("first");
            long second = context.Register("second");
            long clanId = CreateClan(context, leader, "RPL", "Replay Clan");

            SocialDispatchResult invite = context.Send(leader, VlbsSocialAction.ClanInvite, 70, targetId: (int)first);
            Assert.True(invite.Response.Ok);
            Assert.NotEmpty(invite.Syncs);
            SocialDispatchResult inviteReplay = context.Send(leader, VlbsSocialAction.ClanInvite, 70, targetId: (int)first);
            Assert.True(inviteReplay.Response.Ok);
            Assert.Empty(inviteReplay.Syncs);
            Assert.Equal(1, StorageTestSupport.Scalar(context.Database.Path, "SELECT COUNT(*) FROM clan_invites"));

            SocialDispatchResult accept = context.Send(
                first, VlbsSocialAction.ClanInviteRespond, 71, targetId: (int)clanId, value: 1);
            Assert.NotEmpty(accept.Syncs);
            SocialDispatchResult acceptReplay = context.Send(
                first, VlbsSocialAction.ClanInviteRespond, 71, targetId: (int)clanId, value: 1);
            Assert.True(acceptReplay.Response.Ok);
            Assert.Empty(acceptReplay.Syncs);
            Assert.Equal(2, StorageTestSupport.Scalar(context.Database.Path, "SELECT COUNT(*) FROM clan_members"));

            SocialDispatchResult kick = context.Send(leader, VlbsSocialAction.ClanKick, 72, targetId: (int)first);
            Assert.NotEmpty(kick.Syncs);
            SocialDispatchResult kickReplay = context.Send(leader, VlbsSocialAction.ClanKick, 72, targetId: (int)first);
            Assert.True(kickReplay.Response.Ok);
            Assert.Empty(kickReplay.Syncs);
            Assert.Equal(1, StorageTestSupport.Scalar(context.Database.Path, "SELECT COUNT(*) FROM clan_members"));

            AddMember(context, leader, second, clanId, 73);
            SocialDispatchResult leave = context.Send(second, VlbsSocialAction.ClanLeave, 76);
            Assert.NotEmpty(leave.Syncs);
            SocialDispatchResult leaveReplay = context.Send(second, VlbsSocialAction.ClanLeave, 76);
            Assert.True(leaveReplay.Response.Ok);
            Assert.Empty(leaveReplay.Syncs);
            Assert.Equal(1, StorageTestSupport.Scalar(context.Database.Path, "SELECT COUNT(*) FROM clan_members"));
        }

        internal static long CreateClan(SocialTestContext context, long leader, string tag, string name, ulong requestId = 1)
        {
            VlbsSocialResponse response = context.Social(
                leader, VlbsSocialAction.ClanCreate, requestId, text: tag, extra: name);
            if (!response.Ok)
            {
                throw new InvalidOperationException("Клан не создан: " + response.Error);
            }
            return response.Clan.ClanId;
        }

        internal static void AddMember(
            SocialTestContext context, long leader, long member, long clanId, ulong requestId)
        {
            VlbsSocialResponse invited = context.Social(
                leader, VlbsSocialAction.ClanInvite, requestId, targetId: (int)member);
            if (!invited.Ok)
            {
                throw new InvalidOperationException("Приглашение не отправлено: " + invited.Error);
            }
            VlbsSocialResponse accepted = context.Social(
                member, VlbsSocialAction.ClanInviteRespond, requestId + 1, targetId: (int)clanId, value: 1);
            if (!accepted.Ok)
            {
                throw new InvalidOperationException("Приглашение не принято: " + accepted.Error);
            }
        }

        internal static long[] RegisterBulk(SocialTestContext context, string prefix, int count)
        {
            long[] ids = new long[count];
            for (int i = 0; i < count; i++)
            {
                ids[i] = StorageTestSupport.InsertAccount(
                    context.Database.Path, prefix + "-" + i, 0, 0, starterGranted: false);
            }
            return ids;
        }
    }
}
