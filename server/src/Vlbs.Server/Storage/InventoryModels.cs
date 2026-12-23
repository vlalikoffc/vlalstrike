using System.Collections.Generic;
using Vlbs.Server.Catalog;

namespace Vlbs.Server.Storage
{
    public sealed class AccountWeaponRow
    {
        public long AccountId { get; set; }
        public int WeaponId { get; set; }
        public bool Owned { get; set; }
        public int SelectedSkin { get; set; }
        public int LastSkin { get; set; }
    }

    public sealed class AccountWeaponSkinRow
    {
        public long AccountId { get; set; }
        public int WeaponId { get; set; }
        public int SkinId { get; set; }
        public int Firestat { get; set; }
        public long AcquiredAt { get; set; }
    }

    public sealed class AccountWeaponStickerRow
    {
        public long AccountId { get; set; }
        public int WeaponId { get; set; }
        public int SkinId { get; set; }
        public int Slot { get; set; }
        public int StickerId { get; set; }
    }

    public sealed class AccountStickerRow
    {
        public long AccountId { get; set; }
        public int StickerId { get; set; }
        public int Count { get; set; }
    }

    public sealed class AccountPlayerSkinRow
    {
        public long AccountId { get; set; }
        public int Part { get; set; }
        public int SkinId { get; set; }
    }

    public sealed class AccountSelectionsRow
    {
        public long AccountId { get; set; }
        public int Rifle { get; set; }
        public int Pistol { get; set; }
        public int Knife { get; set; }
        public int Head { get; set; }
        public int Body { get; set; }
        public int Legs { get; set; }
    }

    public sealed class AccountMenuMetaRow
    {
        public long AccountId { get; set; }
        public string DisplayName { get; set; }
        public long Money { get; set; }
        public long Gold { get; set; }
        public long Xp { get; set; }
        public int Level { get; set; }
        public long Revision { get; set; }
        public long LastNameChangeAt { get; set; }
    }

    public sealed class AccountRewardRow
    {
        public long AccountId { get; set; }
        public long LastAdAt { get; set; }
    }

    public static class StarterDefaults
    {
        public static StarterLoadout Create()
        {
            return new StarterLoadout
            {
                Weapons = new List<int> { 3, 4, 12 },
                Head = new List<int> { 0, 8 },
                Body = new List<int> { 0 },
                Legs = new List<int> { 0 }
            };
        }
    }
}
