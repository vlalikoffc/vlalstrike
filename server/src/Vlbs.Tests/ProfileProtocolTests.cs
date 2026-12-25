using System;
using System.Collections.Generic;
using System.Text.Json;
using Vlbs.Protocol;
using Xunit;

namespace Vlbs.Tests
{
    public class ProfileProtocolTests
    {
        [Fact]
        public void MaximumProfileSnapshot_StaysBelow20KB_AndRoundtrips()
        {
            VlbsProfile profile = BuildMaximumProfile();
            VlbsMenuResponse response = new VlbsMenuResponse
            {
                RequestId = 77, Action = (byte)VlbsMenuAction.OpenCase, Ok = true, Profile = profile
            };
            byte[] payload = VlbsMessageCodec.EncodePayload(VlbsPacketType.MenuResponse, response);
            Assert.True(payload.Length < 20000, "Maximum profile payload is " + payload.Length + " bytes");
            byte[] datagram = VlbsMessageCodec.EncodeDatagram(VlbsPacketType.MenuResponse, response);
            VlbsPacket packet = VlbsPacketCodec.Decode(datagram);
            VlbsMenuResponse decoded = (VlbsMenuResponse)VlbsMessageCodec.DecodePayload(packet.Type, packet.Payload);
            Assert.Equal(JsonSerializer.Serialize(response), JsonSerializer.Serialize(decoded));
            Assert.Equal(53, decoded.Profile.Weapons.Length);
            Assert.Equal(53, decoded.Profile.WeaponStickers.Length);
            Assert.Equal(11, decoded.Profile.WeaponStickers[10].WeaponId);
            Assert.Equal(769, CountOwnedSkins(decoded.Profile.Weapons));
            Assert.Equal(64, decoded.Profile.Stickers.Length);
            Assert.Equal(20, decoded.Profile.Friends.Length);
            Assert.Equal("VLAL", decoded.Profile.Clan);
        }

        [Fact]
        public void WeaponStickers_KeepWeaponIdForSharedSkin()
        {
            VlbsProfile profile = new VlbsProfile
            {
                WeaponStickers = new[]
                {
                    new VlbsWeaponSticker
                    {
                        WeaponId = 3, SkinId = 14,
                        Slots = new[] { new VlbsStickerSlot { Slot = 1, StickerId = 7 } }
                    },
                    new VlbsWeaponSticker
                    {
                        WeaponId = 31, SkinId = 14,
                        Slots = new[] { new VlbsStickerSlot { Slot = 2, StickerId = 8 } }
                    }
                }
            };
            VlbsWriter writer = new VlbsWriter();
            VlbsProfileCodec.Write(writer, profile);
            VlbsProfile decoded = VlbsProfileCodec.Read(new VlbsReader(writer.ToArray()));

            Assert.Equal(2, decoded.WeaponStickers.Length);
            Assert.Equal((3, 14), (decoded.WeaponStickers[0].WeaponId, decoded.WeaponStickers[0].SkinId));
            Assert.Equal((31, 14), (decoded.WeaponStickers[1].WeaponId, decoded.WeaponStickers[1].SkinId));
            Assert.Equal((1, 7), (decoded.WeaponStickers[0].Slots[0].Slot, decoded.WeaponStickers[0].Slots[0].StickerId));
            Assert.Equal((2, 8), (decoded.WeaponStickers[1].Slots[0].Slot, decoded.WeaponStickers[1].Slots[0].StickerId));
        }

        [Fact]
        public void ProfileCodec_RejectsOverLimitArraysOnRead()
        {
            AssertProfileReadRejected(w => w.WriteUInt16(VlbsConstants.MaxPlayerSkins + 1), false);
            AssertProfileReadRejected(w =>
            {
                w.WriteUInt16(0);
                w.WriteUInt16(VlbsConstants.MaxPlayerSkins + 1);
            }, false);
            AssertProfileReadRejected(w =>
            {
                w.WriteUInt16(0);
                w.WriteUInt16(0);
                w.WriteUInt16(VlbsConstants.MaxPlayerSkins + 1);
            }, false);
            AssertProfileReadRejected(w => w.WriteUInt16(VlbsConstants.MaxProfileWeapons + 1), true);
            AssertProfileReadRejected(w => WriteWeaponWithOwnedSkins(w, VlbsConstants.MaxOwnedSkins + 1), true);
            AssertProfileReadRejected(w => WriteWeaponWithFireStats(w, VlbsConstants.MaxFireStats + 1), true);
            AssertProfileReadRejected(w =>
            {
                w.WriteUInt16(0);
                w.WriteUInt16(VlbsConstants.MaxWeaponStickers + 1);
            }, true);
            AssertProfileReadRejected(w => WriteLayoutWithSlots(w, VlbsConstants.MaxStickerSlots + 1), true);
            AssertProfileReadRejected(w =>
            {
                w.WriteUInt16(0);
                w.WriteUInt16(0);
                w.WriteUInt16(VlbsConstants.MaxStickerCounts + 1);
            }, true);
            AssertProfileReadRejected(w =>
            {
                w.WriteUInt16(0);
                w.WriteUInt16(0);
                w.WriteUInt16(0);
                w.WriteUInt16(VlbsConstants.MaxProfileFriends + 1);
            }, true);
            Assert.Throws<VlbsProtocolException>(() => VlbsProfileCodec.Read(new VlbsReader(new byte[] { 1, 2, 3 })));
        }

        [Fact]
        public void ProfileCodec_RejectsOverLimitArraysOnWrite()
        {
            Assert.Throws<VlbsProtocolException>(() => VlbsProfileCodec.Write(new VlbsWriter(),
                new VlbsProfile { Friends = new int[VlbsConstants.MaxProfileFriends + 1] }));

            VlbsWeaponState weapon = new VlbsWeaponState
            {
                OwnedSkins = new int[VlbsConstants.MaxOwnedSkins + 1]
            };
            Assert.Throws<VlbsProtocolException>(() => VlbsProfileCodec.Write(new VlbsWriter(),
                new VlbsProfile { Weapons = new[] { weapon } }));

            VlbsWeaponSticker layout = new VlbsWeaponSticker
            {
                Slots = new VlbsStickerSlot[VlbsConstants.MaxStickerSlots + 1]
            };
            Assert.Throws<VlbsProtocolException>(() => VlbsProfileCodec.Write(new VlbsWriter(),
                new VlbsProfile { WeaponStickers = new[] { layout } }));

            VlbsStickerCount[] stickers = new VlbsStickerCount[VlbsConstants.MaxStickerCounts + 1];
            for (int i = 0; i < stickers.Length; i++)
            {
                stickers[i] = new VlbsStickerCount();
            }
            Assert.Throws<VlbsProtocolException>(() => VlbsProfileCodec.Write(new VlbsWriter(),
                new VlbsProfile { Stickers = stickers }));
        }

        private static void AssertProfileReadRejected(Action<VlbsWriter> writeTail, bool includeEmptyPlayerSkin)
        {
            byte[] payload = BuildProfilePayload(writeTail, includeEmptyPlayerSkin);
            Assert.Throws<VlbsProtocolException>(() => VlbsProfileCodec.Read(new VlbsReader(payload)));
        }

        private static byte[] BuildProfilePayload(Action<VlbsWriter> writeTail, bool includeEmptyPlayerSkin)
        {
            VlbsWriter writer = new VlbsWriter();
            writer.WriteInt64(1);
            writer.WriteString("login");
            writer.WriteString("name");
            writer.WriteInt64(0);
            writer.WriteInt64(0);
            writer.WriteInt64(0);
            writer.WriteInt32(1);
            writer.WriteInt32(0);
            writer.WriteInt32(0);
            writer.WriteInt32(0);
            writer.WriteInt64(0);
            writer.WriteUInt64(1);
            writer.WriteInt32(0);
            writer.WriteInt32(0);
            writer.WriteInt32(0);
            writer.WriteInt32(0);
            writer.WriteString("CLAN");
            if (includeEmptyPlayerSkin)
            {
                writer.WriteUInt16(0);
                writer.WriteUInt16(0);
                writer.WriteUInt16(0);
                writer.WriteInt32(0);
                writer.WriteInt32(0);
                writer.WriteInt32(0);
            }
            writeTail(writer);
            return writer.ToArray();
        }

        private static void WriteWeaponWithOwnedSkins(VlbsWriter writer, int count)
        {
            writer.WriteUInt16(1);
            writer.WriteInt32(5);
            writer.WriteBool(true);
            writer.WriteInt32(0);
            writer.WriteInt32(0);
            writer.WriteUInt16((ushort)count);
        }

        private static void WriteWeaponWithFireStats(VlbsWriter writer, int count)
        {
            writer.WriteUInt16(1);
            writer.WriteInt32(5);
            writer.WriteBool(true);
            writer.WriteInt32(0);
            writer.WriteInt32(0);
            writer.WriteUInt16(0);
            writer.WriteUInt16((ushort)count);
        }

        private static void WriteLayoutWithSlots(VlbsWriter writer, int count)
        {
            writer.WriteUInt16(0);
            writer.WriteUInt16(1);
            writer.WriteInt32(0);
            writer.WriteInt32(0);
            writer.WriteUInt16((ushort)count);
        }

        private static VlbsProfile BuildMaximumProfile()
        {
            List<VlbsWeaponState> weapons = new List<VlbsWeaponState>();
            for (int id = 1; id <= 53; id++)
            {
                int skinCount = id <= 27 ? 15 : 14;
                int[] owned = new int[skinCount];
                int[] fireStats = new int[skinCount];
                for (int i = 0; i < skinCount; i++)
                {
                    owned[i] = i;
                    fireStats[i] = i == 0 ? -1 : i * 3;
                }
                weapons.Add(new VlbsWeaponState
                {
                    Id = id, Owned = true, Skin = 0, LastSkin = 0, OwnedSkins = owned, FireStats = fireStats
                });
            }

            VlbsWeaponSticker[] layouts = new VlbsWeaponSticker[53];
            for (int i = 0; i < layouts.Length; i++)
            {
                VlbsStickerSlot[] slots = new VlbsStickerSlot[16];
                for (int j = 0; j < slots.Length; j++)
                {
                    slots[j] = new VlbsStickerSlot { Slot = j + 1, StickerId = (i * 16 + j) % 64 };
                }
                layouts[i] = new VlbsWeaponSticker { WeaponId = i + 1, SkinId = i, Slots = slots };
            }

            int[] head = new int[20];
            int[] body = new int[20];
            int[] legs = new int[12];
            for (int i = 0; i < head.Length; i++) head[i] = i;
            for (int i = 0; i < body.Length; i++) body[i] = i;
            for (int i = 0; i < legs.Length; i++) legs[i] = i;

            VlbsStickerCount[] stickers = new VlbsStickerCount[64];
            for (int i = 0; i < stickers.Length; i++)
            {
                stickers[i] = new VlbsStickerCount { Id = i, Count = 1 };
            }
            int[] friends = new int[20];
            for (int i = 0; i < friends.Length; i++) friends[i] = i + 1;

            return new VlbsProfile
            {
                AccountId = 42, Login = "player_one", DisplayName = "Игрок", Money = 999999, Gold = 999999,
                Xp = 123456, Level = 99, Kills = 1000, Deaths = 500, Headshots = 250, PlayTime = 777777,
                Revision = 9876543210UL, SelectedRifle = 12, SelectedPistol = 3, SelectedKnife = 4,
                Session = 777, Clan = "VLAL",
                PlayerSkin = new VlbsPlayerSkin
                {
                    Head = head, Body = body, Legs = legs, SelectHead = 19, SelectBody = 19, SelectLegs = 11
                },
                Weapons = weapons.ToArray(),
                WeaponStickers = layouts,
                Stickers = stickers,
                Friends = friends
            };
        }

        private static int CountOwnedSkins(VlbsWeaponState[] weapons)
        {
            int total = 0;
            for (int i = 0; i < weapons.Length; i++)
            {
                total += weapons[i].OwnedSkins.Length;
            }
            return total;
        }
    }
}
