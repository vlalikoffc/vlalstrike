namespace Vlbs.Protocol
{
    public static class VlbsProfileCodec
    {
        public static void Write(VlbsWriter writer, VlbsProfile profile)
        {
            if (profile == null)
            {
                profile = new VlbsProfile();
            }
            writer.WriteInt64(profile.AccountId);
            writer.WriteString(profile.Login ?? string.Empty);
            writer.WriteString(profile.DisplayName ?? string.Empty);
            writer.WriteInt64(profile.Money);
            writer.WriteInt64(profile.Gold);
            writer.WriteInt64(profile.Xp);
            writer.WriteInt32(profile.Level);
            writer.WriteInt32(profile.Kills);
            writer.WriteInt32(profile.Deaths);
            writer.WriteInt32(profile.Headshots);
            writer.WriteInt64(profile.PlayTime);
            writer.WriteUInt64(profile.Revision);
            writer.WriteInt32(profile.SelectedRifle);
            writer.WriteInt32(profile.SelectedPistol);
            writer.WriteInt32(profile.SelectedKnife);
            writer.WriteInt32(profile.Session);
            writer.WriteString(profile.Clan ?? string.Empty);
            WritePlayerSkin(writer, profile.PlayerSkin);
            WriteWeapons(writer, profile.Weapons);
            WriteWeaponStickers(writer, profile.WeaponStickers);
            WriteStickerCounts(writer, profile.Stickers);
            VlbsCodecIO.WriteIntArray(writer, profile.Friends, VlbsConstants.MaxProfileFriends, "friends");
        }

        public static VlbsProfile Read(VlbsReader reader)
        {
            VlbsProfile profile = new VlbsProfile
            {
                AccountId = reader.ReadInt64(),
                Login = reader.ReadString(),
                DisplayName = reader.ReadString(),
                Money = reader.ReadInt64(),
                Gold = reader.ReadInt64(),
                Xp = reader.ReadInt64(),
                Level = reader.ReadInt32(),
                Kills = reader.ReadInt32(),
                Deaths = reader.ReadInt32(),
                Headshots = reader.ReadInt32(),
                PlayTime = reader.ReadInt64(),
                Revision = reader.ReadUInt64(),
                SelectedRifle = reader.ReadInt32(),
                SelectedPistol = reader.ReadInt32(),
                SelectedKnife = reader.ReadInt32(),
                Session = reader.ReadInt32(),
                Clan = reader.ReadString()
            };
            profile.PlayerSkin = ReadPlayerSkin(reader);
            profile.Weapons = ReadWeapons(reader);
            profile.WeaponStickers = ReadWeaponStickers(reader);
            profile.Stickers = ReadStickerCounts(reader);
            profile.Friends = VlbsCodecIO.ReadIntArray(reader, VlbsConstants.MaxProfileFriends, "friends");
            return profile;
        }

        private static void WritePlayerSkin(VlbsWriter writer, VlbsPlayerSkin skin)
        {
            if (skin == null)
            {
                skin = new VlbsPlayerSkin();
            }
            VlbsCodecIO.WriteIntArray(writer, skin.Head, VlbsConstants.MaxPlayerSkins, "head skins");
            VlbsCodecIO.WriteIntArray(writer, skin.Body, VlbsConstants.MaxPlayerSkins, "body skins");
            VlbsCodecIO.WriteIntArray(writer, skin.Legs, VlbsConstants.MaxPlayerSkins, "legs skins");
            writer.WriteInt32(skin.SelectHead);
            writer.WriteInt32(skin.SelectBody);
            writer.WriteInt32(skin.SelectLegs);
        }

        private static VlbsPlayerSkin ReadPlayerSkin(VlbsReader reader)
        {
            VlbsPlayerSkin skin = new VlbsPlayerSkin();
            skin.Head = VlbsCodecIO.ReadIntArray(reader, VlbsConstants.MaxPlayerSkins, "head skins");
            skin.Body = VlbsCodecIO.ReadIntArray(reader, VlbsConstants.MaxPlayerSkins, "body skins");
            skin.Legs = VlbsCodecIO.ReadIntArray(reader, VlbsConstants.MaxPlayerSkins, "legs skins");
            skin.SelectHead = reader.ReadInt32();
            skin.SelectBody = reader.ReadInt32();
            skin.SelectLegs = reader.ReadInt32();
            return skin;
        }

        private static void WriteWeapons(VlbsWriter writer, VlbsWeaponState[] weapons)
        {
            int count = weapons == null ? 0 : weapons.Length;
            VlbsCodecIO.WriteCount(writer, count, VlbsConstants.MaxProfileWeapons, "weapons");
            for (int i = 0; i < count; i++)
            {
                VlbsWeaponState weapon = weapons[i] ?? new VlbsWeaponState();
                writer.WriteInt32(weapon.Id);
                writer.WriteBool(weapon.Owned);
                writer.WriteInt32(weapon.Skin);
                writer.WriteInt32(weapon.LastSkin);
                VlbsCodecIO.WriteIntArray(writer, weapon.OwnedSkins, VlbsConstants.MaxOwnedSkins, "owned skins");
                VlbsCodecIO.WriteIntArray(writer, weapon.FireStats, VlbsConstants.MaxFireStats, "fire stats");
            }
        }

        private static VlbsWeaponState[] ReadWeapons(VlbsReader reader)
        {
            int count = VlbsCodecIO.ReadCount(reader, VlbsConstants.MaxProfileWeapons, "weapons");
            VlbsWeaponState[] weapons = new VlbsWeaponState[count];
            for (int i = 0; i < count; i++)
            {
                VlbsWeaponState weapon = new VlbsWeaponState();
                weapon.Id = reader.ReadInt32();
                weapon.Owned = reader.ReadBool();
                weapon.Skin = reader.ReadInt32();
                weapon.LastSkin = reader.ReadInt32();
                weapon.OwnedSkins = VlbsCodecIO.ReadIntArray(reader, VlbsConstants.MaxOwnedSkins, "owned skins");
                weapon.FireStats = VlbsCodecIO.ReadIntArray(reader, VlbsConstants.MaxFireStats, "fire stats");
                weapons[i] = weapon;
            }
            return weapons;
        }

        private static void WriteWeaponStickers(VlbsWriter writer, VlbsWeaponSticker[] layouts)
        {
            int count = layouts == null ? 0 : layouts.Length;
            VlbsCodecIO.WriteCount(writer, count, VlbsConstants.MaxWeaponStickers, "weapon stickers");
            for (int i = 0; i < count; i++)
            {
                VlbsWeaponSticker layout = layouts[i] ?? new VlbsWeaponSticker();
                writer.WriteInt32(layout.WeaponId);
                writer.WriteInt32(layout.SkinId);
                VlbsStickerSlot[] slots = layout.Slots ?? new VlbsStickerSlot[0];
                VlbsCodecIO.WriteCount(writer, slots.Length, VlbsConstants.MaxStickerSlots, "sticker slots");
                for (int j = 0; j < slots.Length; j++)
                {
                    VlbsStickerSlot slot = slots[j] ?? new VlbsStickerSlot();
                    WriteSmallInt(writer, slot.Slot, "sticker slot");
                    WriteSmallInt(writer, slot.StickerId, "sticker id");
                }
            }
        }

        private static VlbsWeaponSticker[] ReadWeaponStickers(VlbsReader reader)
        {
            int count = VlbsCodecIO.ReadCount(reader, VlbsConstants.MaxWeaponStickers, "weapon stickers");
            VlbsWeaponSticker[] layouts = new VlbsWeaponSticker[count];
            for (int i = 0; i < count; i++)
            {
                VlbsWeaponSticker layout = new VlbsWeaponSticker();
                layout.WeaponId = reader.ReadInt32();
                layout.SkinId = reader.ReadInt32();
                int slotCount = VlbsCodecIO.ReadCount(reader, VlbsConstants.MaxStickerSlots, "sticker slots");
                VlbsStickerSlot[] slots = new VlbsStickerSlot[slotCount];
                for (int j = 0; j < slotCount; j++)
                {
                    VlbsStickerSlot slot = new VlbsStickerSlot();
                    slot.Slot = reader.ReadByte();
                    slot.StickerId = reader.ReadByte();
                    slots[j] = slot;
                }
                layout.Slots = slots;
                layouts[i] = layout;
            }
            return layouts;
        }

        private static void WriteStickerCounts(VlbsWriter writer, VlbsStickerCount[] stickers)
        {
            int count = stickers == null ? 0 : stickers.Length;
            VlbsCodecIO.WriteCount(writer, count, VlbsConstants.MaxStickerCounts, "stickers");
            for (int i = 0; i < count; i++)
            {
                VlbsStickerCount sticker = stickers[i] ?? new VlbsStickerCount();
                writer.WriteInt32(sticker.Id);
                writer.WriteInt32(sticker.Count);
            }
        }

        private static VlbsStickerCount[] ReadStickerCounts(VlbsReader reader)
        {
            int count = VlbsCodecIO.ReadCount(reader, VlbsConstants.MaxStickerCounts, "stickers");
            VlbsStickerCount[] stickers = new VlbsStickerCount[count];
            for (int i = 0; i < count; i++)
            {
                VlbsStickerCount sticker = new VlbsStickerCount();
                sticker.Id = reader.ReadInt32();
                sticker.Count = reader.ReadInt32();
                stickers[i] = sticker;
            }
            return stickers;
        }

        private static void WriteSmallInt(VlbsWriter writer, int value, string field)
        {
            if (value < 0 || value > 255)
            {
                throw new VlbsProtocolException(field + " is out of range");
            }
            writer.WriteByte((byte)value);
        }
    }
}
