using System;
using System.Collections.Generic;
using Vlbs.Protocol;
using Vlbs.Server.Auth;
using Vlbs.Server.Chat;
using Vlbs.Server.Net;
using Vlbs.Server.Security;
using Vlbs.Server.Social;
using Vlbs.Server.Storage;

namespace Vlbs.Tests
{
    internal sealed class SocialTestContext : IDisposable
    {
        private readonly int _startMoney;
        private readonly int _startGold;
        private readonly IReadOnlyList<string> _badWords;

        public TempDatabase Database { get; } = new TempDatabase();
        public ManualClock Clock { get; } = new ManualClock();
        public PasswordHasher Hasher { get; } = new PasswordHasher(1000);
        public AccountStore Accounts { get; private set; }
        public InventoryStore Inventory { get; private set; }
        public SocialStore SocialStore { get; private set; }
        public ClanStore Clans { get; private set; }
        public ChatStore ChatStore { get; private set; }
        public SessionRegistry Registry { get; private set; }
        public SocialSnapshots Snapshots { get; private set; }
        public SocialNotifications Notifications { get; private set; }
        public FriendsService Friends { get; private set; }
        public ClanService ClansService { get; private set; }
        public ChatService ChatService { get; private set; }
        public SocialRequestHandler Handler { get; private set; }
        public ChatHandler ChatHandler { get; private set; }

        public SocialTestContext(
            int startMoney = 999999,
            int startGold = 999999,
            IReadOnlyList<string> badWords = null)
        {
            _startMoney = startMoney;
            _startGold = startGold;
            _badWords = badWords ?? MenuTestSupport.LoadBadWords();
            Build();
        }

        public long Register(string login, string displayName = null)
        {
            AuthService auth = new AuthService(Accounts, Hasher, Clock.Now, Inventory);
            string name = displayName ?? login;
            AuthOutcome outcome = auth.Register(login, "secret1", name);
            if (!outcome.Ok)
            {
                throw new InvalidOperationException("Регистрация не удалась: " + outcome.Error);
            }
            return outcome.Profile.AccountId;
        }

        public void Restart()
        {
            Build();
        }

        public void SetGold(long accountId, long gold)
        {
            StorageTestSupport.Execute(
                Database.Path,
                "UPDATE accounts SET gold = $gold WHERE id = $accountId",
                command =>
                {
                    command.Parameters.AddWithValue("$gold", gold);
                    command.Parameters.AddWithValue("$accountId", accountId);
                });
        }

        public SocialDispatchResult Send(
            long accountId,
            VlbsSocialAction action,
            ulong requestId,
            int targetId = 0,
            int value = 0,
            string text = "",
            string extra = "",
            ulong clientMessageId = 0,
            long cursor = 0)
        {
            return Handler.Handle(accountId, new VlbsSocialRequest
            {
                RequestId = requestId,
                Action = (byte)action,
                TargetId = targetId,
                Value = value,
                Text = text,
                Extra = extra,
                ClientMessageId = clientMessageId,
                Cursor = cursor
            });
        }

        public VlbsSocialResponse Social(
            long accountId,
            VlbsSocialAction action,
            ulong requestId,
            int targetId = 0,
            int value = 0,
            string text = "",
            string extra = "",
            ulong clientMessageId = 0,
            long cursor = 0)
        {
            return Send(accountId, action, requestId, targetId, value, text, extra, clientMessageId, cursor).Response;
        }

        public SocialRequestHandler CreateHandler(int socialLimit, int windowSeconds = 10)
        {
            return new SocialRequestHandler(
                Friends,
                ClansService,
                Notifications,
                new RateLimiter(socialLimit, TimeSpan.FromSeconds(windowSeconds)),
                new ClanChatRateLimiter(),
                Clock.Now);
        }

        public VlbsChatResult SendChat(long accountId, ulong requestId, string text)
        {
            return ChatHandler.Send(accountId, requestId, text);
        }

        public long SocialRevision(long accountId)
        {
            return Accounts.FindById(accountId).SocialRevision;
        }

        public void MakeFriends(long firstId, long secondId, ulong requestId)
        {
            VlbsSocialResponse sent = Social(firstId, VlbsSocialAction.FriendRequestSend, requestId, targetId: (int)secondId);
            if (!sent.Ok)
            {
                throw new InvalidOperationException("Заявка не отправлена: " + sent.Error);
            }
            VlbsSocialResponse accepted = Social(
                secondId, VlbsSocialAction.FriendRequestRespond, requestId + 1, targetId: (int)firstId, value: 1);
            if (!accepted.Ok)
            {
                throw new InvalidOperationException("Заявка не принята: " + accepted.Error);
            }
        }

        public void Dispose()
        {
            Database.Dispose();
        }

        private void Build()
        {
            Accounts = new AccountStore(Database.Path, null, _startMoney, _startGold);
            Accounts.Initialize();
            Inventory = new InventoryStore(Database.Path);
            SocialStore = new SocialStore(Database.Path);
            Clans = new ClanStore(Database.Path);
            ChatStore = new ChatStore(Database.Path);
            Registry = new SessionRegistry();
            Snapshots = new SocialSnapshots(SocialStore, Clans, Registry);
            Notifications = new SocialNotifications(SocialStore, Clans, Accounts);
            Friends = new FriendsService(SocialStore, Accounts, Snapshots, Clock.Now);
            ClansService = new ClanService(Clans, Snapshots, _badWords, Clock.Now);
            ChatService = new ChatService(
                ChatStore, Accounts, new RateLimiter(5, TimeSpan.FromSeconds(10)), _badWords, Clock.Now);
            ChatHandler = new ChatHandler(ChatService);
            Handler = CreateHandler(1000);
        }
    }
}
