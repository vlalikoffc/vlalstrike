using System.Collections.Generic;

namespace Vlbs.Server.Menu
{
    public sealed class MenuState
    {
        public string DisplayName { get; set; }
        public long Money { get; set; }
        public long Gold { get; set; }
        public long Xp { get; set; }
        public int Level { get; set; }
        public long Revision { get; set; }
        public long LastAdAt { get; set; }
        public long LastNameChangeAt { get; set; }
        public List<MenuWeapon> Weapons { get; set; } = new List<MenuWeapon>();
        public List<MenuWeaponSkin> OwnedSkins { get; set; } = new List<MenuWeaponSkin>();
        public List<MenuWeaponSticker> WeaponStickers { get; set; } = new List<MenuWeaponSticker>();
        public List<MenuSticker> Stickers { get; set; } = new List<MenuSticker>();
        public Dictionary<int, List<int>> PlayerSkins { get; set; } = new Dictionary<int, List<int>>();
        public MenuSelections Selections { get; set; } = new MenuSelections();

        public MenuState()
        {
            PlayerSkins[0] = new List<int>();
            PlayerSkins[1] = new List<int>();
            PlayerSkins[2] = new List<int>();
        }
    }

    public sealed class MenuWeapon
    {
        public int Id { get; set; }
        public bool Owned { get; set; }
        public int SelectedSkin { get; set; }
        public int LastSkin { get; set; }
    }

    public sealed class MenuWeaponSkin
    {
        public int WeaponId { get; set; }
        public int SkinId { get; set; }
        public int Firestat { get; set; }
        public long AcquiredAt { get; set; }
    }

    public sealed class MenuWeaponSticker
    {
        public int WeaponId { get; set; }
        public int SkinId { get; set; }
        public int Slot { get; set; }
        public int StickerId { get; set; }
    }

    public sealed class MenuSticker
    {
        public int Id { get; set; }
        public int Count { get; set; }
    }

    public sealed class MenuSelections
    {
        public int Rifle { get; set; } = 12;
        public int Pistol { get; set; } = 3;
        public int Knife { get; set; } = 4;
        public int Head { get; set; }
        public int Body { get; set; }
        public int Legs { get; set; }
    }
}
