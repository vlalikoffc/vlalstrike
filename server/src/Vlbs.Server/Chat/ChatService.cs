using System;
using System.Collections.Generic;
using Vlbs.Protocol;
using Vlbs.Server.Security;
using Vlbs.Server.Storage;

namespace Vlbs.Server.Chat
{
    public sealed class ChatService
    {
        private readonly ChatStore _store;
        private readonly AccountStore _accounts;
        private readonly RateLimiter _limiter;
        private readonly IReadOnlyList<string> _badWords;
        private readonly Func<DateTimeOffset> _clock;
        private readonly Action<string> _log;

        public ChatService(
            ChatStore store,
            AccountStore accounts,
            RateLimiter limiter,
            IReadOnlyList<string> badWords,
            Func<DateTimeOffset> clock,
            Action<string> log = null)
        {
            _store = store ?? throw new ArgumentNullException(nameof(store));
            _accounts = accounts ?? throw new ArgumentNullException(nameof(accounts));
            _limiter = limiter ?? throw new ArgumentNullException(nameof(limiter));
            _badWords = badWords ?? Array.Empty<string>();
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
            _log = log ?? (_ => { });
        }

        public VlbsChatResult Send(long accountId, ulong requestId, string text)
        {
            VlbsChatResult result = new VlbsChatResult
            {
                RequestId = requestId,
                Ok = false,
                ErrorCode = VlbsErrorCode.Internal,
                Message = new VlbsChatMessage()
            };
            try
            {
                DateTimeOffset now = _clock();
                if (!_limiter.Allow("chat:" + accountId, now))
                {
                    result.ErrorCode = VlbsErrorCode.RateLimited;
                    return result;
                }
                ChatValidation validation = ChatRules.ValidateGlobal(text, _badWords);
                if (!validation.Ok)
                {
                    result.ErrorCode = validation.Error;
                    return result;
                }
                Account account = _accounts.FindById(accountId);
                if (account == null)
                {
                    result.ErrorCode = VlbsErrorCode.NotAuthenticated;
                    return result;
                }
                VlbsChatMessage message = _store.Insert(
                    accountId,
                    account.DisplayName,
                    validation.Clean,
                    now.ToUnixTimeSeconds());
                result.Ok = true;
                result.ErrorCode = VlbsErrorCode.None;
                result.Message = message;
                return result;
            }
            catch (Exception exception)
            {
                _log("chat send failed (account " + accountId + "): "
                    + exception.GetType().Name + ": " + exception.Message);
                result.Ok = false;
                result.ErrorCode = VlbsErrorCode.Internal;
                result.Message = new VlbsChatMessage();
                return result;
            }
        }

        public VlbsChatHistoryResult History(int limit)
        {
            int clamped = limit <= 0 || limit > VlbsConstants.MaxChatHistory
                ? VlbsConstants.MaxChatHistory
                : limit;
            try
            {
                IReadOnlyList<VlbsChatMessage> messages = _store.LoadRecent(clamped);
                VlbsChatMessage[] array = new VlbsChatMessage[messages.Count];
                for (int i = 0; i < messages.Count; i++)
                {
                    array[i] = messages[i];
                }
                return new VlbsChatHistoryResult { Messages = array };
            }
            catch (Exception exception)
            {
                _log("chat history failed: " + exception.GetType().Name + ": " + exception.Message);
                return new VlbsChatHistoryResult { Messages = Array.Empty<VlbsChatMessage>() };
            }
        }
    }
}
