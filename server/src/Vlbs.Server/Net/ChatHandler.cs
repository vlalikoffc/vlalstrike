using Vlbs.Protocol;
using Vlbs.Server.Chat;

namespace Vlbs.Server.Net
{
    public sealed class ChatHandler
    {
        private readonly ChatService _service;

        public ChatHandler(ChatService service)
        {
            _service = service ?? throw new System.ArgumentNullException(nameof(service));
        }

        public VlbsChatResult Send(long accountId, ulong requestId, string text)
        {
            if (accountId == 0)
            {
                return new VlbsChatResult
                {
                    RequestId = requestId,
                    Ok = false,
                    ErrorCode = VlbsErrorCode.NotAuthenticated,
                    Message = new VlbsChatMessage()
                };
            }
            return _service.Send(accountId, requestId, text);
        }

        public VlbsChatHistoryResult History(int limit)
        {
            return _service.History(limit);
        }
    }
}
