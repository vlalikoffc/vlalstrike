namespace Vlbs.Protocol
{
    public sealed class VlbsMenuRequest
    {
        public ulong RequestId { get; set; }
        public byte Action { get; set; }
        public int ItemId { get; set; }
        public int SubItemId { get; set; }
        public int Slot { get; set; }
        public int Extra { get; set; }
        public byte Kind { get; set; }
        public string Text { get; set; } = string.Empty;
    }

    public sealed class VlbsMenuOutcome
    {
        public byte PrizeKind { get; set; }
        public int WeaponId { get; set; }
        public int SkinId { get; set; }
        public int StickerId { get; set; }
        public bool Firestat { get; set; }
        public int GoldDelta { get; set; }
        public int MoneyDelta { get; set; }
    }

    public sealed class VlbsMenuResponse
    {
        public ulong RequestId { get; set; }
        public byte Action { get; set; }
        public bool Ok { get; set; }
        public VlbsErrorCode ErrorCode { get; set; }
        public VlbsMenuOutcome Outcome { get; set; } = new VlbsMenuOutcome();
        public VlbsProfile Profile { get; set; } = new VlbsProfile();
    }

    public sealed class VlbsProfileSync
    {
        public ulong Revision { get; set; }
        public VlbsProfile Profile { get; set; } = new VlbsProfile();
    }
}
