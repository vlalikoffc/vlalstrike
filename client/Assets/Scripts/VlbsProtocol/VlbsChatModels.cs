namespace Vlbs.Protocol
{
    public sealed class VlbsChatMessage
    {
        public long Id { get; set; }
        public int AccountId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;
        public long SentAt { get; set; }
    }

    public sealed class VlbsChatSend
    {
        public ulong RequestId { get; set; }
        public string Text { get; set; } = string.Empty;
    }

    public sealed class VlbsChatResult
    {
        public ulong RequestId { get; set; }
        public bool Ok { get; set; }
        public VlbsErrorCode ErrorCode { get; set; }
        public VlbsChatMessage Message { get; set; } = new VlbsChatMessage();
    }

    public sealed class VlbsChatHistory
    {
        public int Limit { get; set; }
    }

    public sealed class VlbsChatHistoryResult
    {
        public VlbsChatMessage[] Messages { get; set; } = new VlbsChatMessage[0];
    }

    public sealed class VlbsChatPush
    {
        public VlbsChatMessage Message { get; set; } = new VlbsChatMessage();
    }
}
