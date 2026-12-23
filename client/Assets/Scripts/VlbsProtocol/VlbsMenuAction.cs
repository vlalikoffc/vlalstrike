namespace Vlbs.Protocol
{
    public enum VlbsMenuAction : byte
    {
        BuyWeapon = 1,
        BuyPlayerSkin = 2,
        SelectWeapon = 3,
        SelectWeaponSkin = 4,
        SelectPlayerSkin = 5,
        AttachSticker = 6,
        RemoveSticker = 7,
        OpenCase = 8,
        ChangeName = 9,
        RewardAd = 10,
        RefreshProfile = 11
    }

    public static class VlbsMenuActions
    {
        public static bool IsKnown(byte action)
        {
            return action >= (byte)VlbsMenuAction.BuyWeapon
                && action <= (byte)VlbsMenuAction.RefreshProfile;
        }
    }
}
