using System;
using Vlbs.Protocol;
using Vlbs.Server.Auth;
using Vlbs.Server.Menu;
using Vlbs.Server.Storage;
using Xunit;

namespace Vlbs.Tests
{
    public class NameChangeTests
    {
        [Fact]
        public void ChangeName_ValidCyrillic_IsFreeEvenWithZeroGold_AndPersists()
        {
            using MenuTestContext context = new MenuTestContext(startGold: 0);
            long now = context.Clock.Now().ToUnixTimeSeconds();
            long beforeRevision = context.Inventory.LoadState(context.AccountId).Revision;

            VlbsMenuResponse response = context.Send(VlbsMenuAction.ChangeName, 1, text: "  Игрок 🚀  ");

            Assert.True(response.Ok);
            Assert.Equal("Игрок 🚀", response.Profile.DisplayName);
            Assert.Equal(0, response.Outcome.GoldDelta);
            Assert.Equal(0, response.Outcome.MoneyDelta);
            MenuState state = context.Inventory.LoadState(context.AccountId);
            Assert.Equal(0, state.Gold);
            Assert.Equal("Игрок 🚀", state.DisplayName);
            Assert.Equal(now, state.LastNameChangeAt);
            Assert.Equal(beforeRevision + 1, state.Revision);
            Assert.Equal(now, StorageTestSupport.Scalar(context.Database.Path,
                "SELECT last_name_change_at FROM accounts WHERE id = $id",
                command => command.Parameters.AddWithValue("$id", context.AccountId)));

            context.Restart();
            AuthService auth = new AuthService(context.Accounts, context.Hasher, context.Clock.Now, context.Inventory);
            AuthOutcome login = auth.Login("player", "secret1");
            Assert.True(login.Ok);
            Assert.Equal("Игрок 🚀", login.Profile.DisplayName);
            Assert.Equal((ulong)(beforeRevision + 1), login.Profile.Revision);
        }

        [Fact]
        public void ChangeName_Cooldown_3599Blocked_3600Allowed()
        {
            using MenuTestContext context = new MenuTestContext();
            long now = context.Clock.Now().ToUnixTimeSeconds();
            Assert.True(context.Send(VlbsMenuAction.ChangeName, 1, text: "Первый").Ok);
            long afterFirstRevision = context.Inventory.LoadState(context.AccountId).Revision;

            context.Clock.Advance(TimeSpan.FromSeconds(3599));
            VlbsMenuResponse blocked = context.Send(VlbsMenuAction.ChangeName, 2, text: "Второй");

            Assert.False(blocked.Ok);
            Assert.Equal(VlbsErrorCode.Cooldown, blocked.ErrorCode);
            MenuState blockedState = context.Inventory.LoadState(context.AccountId);
            Assert.Equal("Первый", blockedState.DisplayName);
            Assert.Equal(now, blockedState.LastNameChangeAt);
            Assert.Equal(afterFirstRevision, blockedState.Revision);

            context.Clock.Advance(TimeSpan.FromSeconds(1));
            VlbsMenuResponse allowed = context.Send(VlbsMenuAction.ChangeName, 3, text: "Второй");

            Assert.True(allowed.Ok);
            Assert.Equal("Второй", allowed.Profile.DisplayName);
            MenuState allowedState = context.Inventory.LoadState(context.AccountId);
            Assert.Equal(now + 3600, allowedState.LastNameChangeAt);
            Assert.Equal(afterFirstRevision + 1, allowedState.Revision);
        }

        [Fact]
        public void ChangeName_Cooldown_PersistsInDatabaseAcrossRestart()
        {
            using MenuTestContext context = new MenuTestContext();
            Assert.True(context.Send(VlbsMenuAction.ChangeName, 1, text: "Первый").Ok);

            context.Restart();
            VlbsMenuResponse blocked = context.Send(VlbsMenuAction.ChangeName, 2, text: "Второй");

            Assert.False(blocked.Ok);
            Assert.Equal(VlbsErrorCode.Cooldown, blocked.ErrorCode);
            Assert.Equal("Первый", context.Inventory.LoadState(context.AccountId).DisplayName);

            context.Clock.Advance(TimeSpan.FromSeconds(3600));
            Assert.True(context.Send(VlbsMenuAction.ChangeName, 3, text: "Второй").Ok);
            Assert.Equal("Второй", context.Inventory.LoadState(context.AccountId).DisplayName);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("a")]
        [InlineData("bad\nname")]
        [InlineData("a\tb")]
        [InlineData("Имя: текст")]
        [InlineData("a[b")]
        [InlineData("a]b")]
        [InlineData("a<b")]
        [InlineData("a>b")]
        public void ChangeName_InvalidName_IsRejectedWithoutChanges(string name)
        {
            using MenuTestContext context = new MenuTestContext();
            long beforeRevision = context.Inventory.LoadState(context.AccountId).Revision;

            VlbsMenuResponse response = context.Send(VlbsMenuAction.ChangeName, 1, text: name);

            Assert.False(response.Ok);
            Assert.Equal(VlbsErrorCode.InvalidName, response.ErrorCode);
            MenuState state = context.Inventory.LoadState(context.AccountId);
            Assert.Equal("Player", state.DisplayName);
            Assert.Equal(0, state.LastNameChangeAt);
            Assert.Equal(beforeRevision, state.Revision);
        }

        [Fact]
        public void ChangeName_TooLong_IsRejected()
        {
            using MenuTestContext context = new MenuTestContext();

            Assert.Equal(VlbsErrorCode.InvalidName,
                context.Send(VlbsMenuAction.ChangeName, 1, text: new string('a', 33)).ErrorCode);
            Assert.Equal(VlbsErrorCode.InvalidName,
                context.Send(VlbsMenuAction.ChangeName, 2, text: new string('ы', 33)).ErrorCode);
            Assert.Equal("Player", context.Inventory.LoadState(context.AccountId).DisplayName);
        }

        [Theory]
        [InlineData("bad:name")]
        [InlineData("bad[name")]
        [InlineData("bad]name")]
        [InlineData("bad<name")]
        [InlineData("bad>name")]
        [InlineData("bad\tname")]
        [InlineData("a")]
        [InlineData("abcdefghijklmnopqrstuvwxyz1234567")]
        public void Register_RejectsDisplayNamesWithForbiddenCharacters(string displayName)
        {
            using MenuTestContext context = new MenuTestContext();
            AuthService auth = new AuthService(context.Accounts, context.Hasher, context.Clock.Now, context.Inventory);

            AuthOutcome outcome = auth.Register("newplayer", "secret1", displayName);

            Assert.False(outcome.Ok);
            Assert.Equal(VlbsErrorCode.InvalidLogin, outcome.Error);
            Assert.Equal(0, StorageTestSupport.Scalar(context.Database.Path,
                "SELECT COUNT(*) FROM accounts WHERE login = 'newplayer'"));
        }

        [Fact]
        public void Register_AcceptsCyrillicDisplayName()
        {
            using MenuTestContext context = new MenuTestContext();
            AuthService auth = new AuthService(context.Accounts, context.Hasher, context.Clock.Now, context.Inventory);

            AuthOutcome outcome = auth.Register("newplayer", "secret1", "Игрок 🚀");

            Assert.True(outcome.Ok);
            Assert.Equal("Игрок 🚀", outcome.Profile.DisplayName);
        }

        [Fact]
        public void ChangeName_RepeatRequestId_DoesNotChangeAgainOrResetCooldown()
        {
            using MenuTestContext context = new MenuTestContext();
            long now = context.Clock.Now().ToUnixTimeSeconds();
            Assert.True(context.Send(VlbsMenuAction.ChangeName, 20, text: "Первый").Ok);

            context.Clock.Advance(TimeSpan.FromSeconds(3600));
            VlbsMenuResponse repeated = context.Send(VlbsMenuAction.ChangeName, 20, text: "Второй");

            Assert.True(repeated.Ok);
            MenuState afterRepeat = context.Inventory.LoadState(context.AccountId);
            Assert.Equal("Первый", afterRepeat.DisplayName);
            Assert.Equal(now, afterRepeat.LastNameChangeAt);

            VlbsMenuResponse next = context.Send(VlbsMenuAction.ChangeName, 21, text: "Второй");
            Assert.True(next.Ok);
            Assert.Equal("Второй", context.Inventory.LoadState(context.AccountId).DisplayName);
        }

        [Fact]
        public void Profile_ContainsClanFriendsAndRevision()
        {
            using MenuTestContext context = new MenuTestContext();
            long friendId = context.RegisterAccount("friend", "Friend");
            long mateId = context.RegisterAccount("mate", "Mate");
            StorageTestSupport.Execute(context.Database.Path,
                "INSERT INTO clans (tag, name, leader_id, created_at) VALUES ('VLAL', 'Vlal Squad', $id, 100);",
                command => command.Parameters.AddWithValue("$id", context.AccountId));
            StorageTestSupport.Execute(context.Database.Path, @"
INSERT INTO clan_members (clan_id, account_id, joined_at)
SELECT id, $id, 100 FROM clans WHERE tag = 'VLAL';
INSERT INTO clan_members (clan_id, account_id, joined_at)
SELECT id, $mate, 100 FROM clans WHERE tag = 'VLAL';
INSERT INTO account_friends (account_id, friend_id, created_at)
VALUES (MIN($id, $friend), MAX($id, $friend), 100);",
                command =>
                {
                    command.Parameters.AddWithValue("$id", context.AccountId);
                    command.Parameters.AddWithValue("$mate", mateId);
                    command.Parameters.AddWithValue("$friend", friendId);
                });
            MenuState state = context.Inventory.LoadState(context.AccountId);

            VlbsMenuResponse profileResponse = context.Send(VlbsMenuAction.RefreshProfile, 1);
            VlbsProfile profile = profileResponse.Profile;

            Assert.Equal("VLAL", profile.Clan);
            Assert.Equal(new[] { (int)friendId }, profile.Friends);
            Assert.Equal((ulong)state.Revision, profile.Revision);

            VlbsMenuResponse friendProfile = context.Service.Handle(friendId,
                MenuTestSupport.Request(VlbsMenuAction.RefreshProfile, 2));
            Assert.Equal("", friendProfile.Profile.Clan);
            Assert.Equal(new[] { (int)context.AccountId }, friendProfile.Profile.Friends);

            AuthService auth = new AuthService(context.Accounts, context.Hasher, context.Clock.Now, context.Inventory);
            AuthOutcome login = auth.Login("player", "secret1");
            Assert.True(login.Ok);
            Assert.Equal("VLAL", login.Profile.Clan);
            Assert.Equal(new[] { (int)friendId }, login.Profile.Friends);
            Assert.Equal((ulong)state.Revision, login.Profile.Revision);
        }

        [Fact]
        public void Profile_Session_ComesFromLow32BitsOfSessionId()
        {
            using MenuTestContext context = new MenuTestContext();
            Account account = context.Accounts.FindById(context.AccountId);
            MenuState state = context.Inventory.LoadState(context.AccountId);

            VlbsProfile built = ProfileBuilder.Build(account, state, "", new int[0], 0x0000000100000005UL);

            Assert.Equal(5, built.Session);
            AuthService auth = new AuthService(context.Accounts, context.Hasher, context.Clock.Now, context.Inventory);
            AuthOutcome login = auth.Login("player", "secret1", 0x0000000200000007UL);
            Assert.True(login.Ok);
            Assert.Equal(7, login.Profile.Session);
        }
    }
}
