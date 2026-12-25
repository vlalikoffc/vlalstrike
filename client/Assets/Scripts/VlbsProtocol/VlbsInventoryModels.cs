namespace Vlbs.Protocol
{
    public sealed class VlbsPlayerSkin
    {
        public int[] Head { get; set; } = new int[0];
        public int[] Body { get; set; } = new int[0];
        public int[] Legs { get; set; } = new int[0];
        public int SelectHead { get; set; }
        public int SelectBody { get; set; }
        public int SelectLegs { get; set; }
    }

    public sealed class VlbsWeaponState
    {
        public int Id { get; set; }
        public bool Owned { get; set; }
        public int Skin { get; set; }
        public int LastSkin { get; set; }
        public int[] OwnedSkins { get; set; } = new int[0];
        public int[] FireStats { get; set; } = new int[0];
    }

    public sealed class VlbsWeaponSticker
    {
        public int WeaponId { get; set; }
        public int SkinId { get; set; }
        public VlbsStickerSlot[] Slots { get; set; } = new VlbsStickerSlot[0];
    }

    public sealed class VlbsStickerSlot
    {
        public int Slot { get; set; }
        public int StickerId { get; set; }
    }

    public sealed class VlbsStickerCount
    {
        public int Id { get; set; }
        public int Count { get; set; }
    }
}
