using System;
using System.Collections.Generic;
using System.Text.Json;
using Vlbs.Protocol;
using Xunit;

namespace Vlbs.Tests
{
    public class MenuProtocolTests
    {
        [Fact]
        public void ProtocolVersion_IsThree()
        {
            Assert.Equal(3, VlbsConstants.ProtocolVersion);
        }

        [Fact]
        public void V1Datagram_IsRejectedWithBadVersion()
        {
            byte[] datagram = VlbsMessageCodec.EncodeDatagram(VlbsPacketType.Ping, new VlbsPing { Nonce = 1 });
            Assert.Equal(3, datagram[4]);
            datagram[4] = 1;
            VlbsProtocolException error = Assert.Throws<VlbsProtocolException>(() => VlbsPacketCodec.Decode(datagram));
            Assert.Equal(VlbsErrorCode.BadVersion, error.ErrorCode);
        }

        [Fact]
        public void PacketTypes_AreInDisjointRanges()
        {
            Assert.Equal((byte)0x40, (byte)VlbsPacketType.MenuRequest);
            Assert.Equal((byte)0x41, (byte)VlbsPacketType.MenuResponse);
            Assert.Equal((byte)0x42, (byte)VlbsPacketType.ProfileSync);
            Assert.Equal((byte)0x50, (byte)VlbsPacketType.SocialRequest);
            Assert.Equal((byte)0x51, (byte)VlbsPacketType.SocialResponse);
            Assert.Equal((byte)0x52, (byte)VlbsPacketType.SocialSync);
            Assert.Equal((byte)0x60, (byte)VlbsPacketType.ChatSend);
            Assert.Equal((byte)0x61, (byte)VlbsPacketType.ChatResult);
            Assert.Equal((byte)0x62, (byte)VlbsPacketType.ChatHistory);
            Assert.Equal((byte)0x63, (byte)VlbsPacketType.ChatHistoryResult);
            Assert.Equal((byte)0x64, (byte)VlbsPacketType.ChatPush);

            HashSet<int> seen = new HashSet<int>();
            foreach (VlbsPacketType type in Enum.GetValues(typeof(VlbsPacketType)))
            {
                Assert.True(seen.Add((int)type), "Duplicate packet type " + type);
            }
        }

        [Fact]
        public void ErrorCodes_AreUniqueContiguousAndRoundtrip()
        {
            VlbsErrorCode[] values = (VlbsErrorCode[])Enum.GetValues(typeof(VlbsErrorCode));
            Assert.Equal(52, values.Length);
            for (int i = 0; i < values.Length; i++)
            {
                Assert.Equal(i, (int)values[i]);
            }
            foreach (VlbsErrorCode code in values)
            {
                byte[] payload = VlbsMessages.EncodeError(new VlbsError { Code = code, Message = "err-" + code });
                VlbsError decoded = VlbsMessages.ParseError(payload);
                Assert.Equal(code, decoded.Code);
                Assert.Equal("err-" + code, decoded.Message);
            }
        }

        [Fact]
        public void MenuMessages_RoundtripThroughCodec()
        {
            Roundtrip(VlbsPacketType.MenuRequest, new VlbsMenuRequest
            {
                RequestId = 1001, Action = (byte)VlbsMenuAction.AttachSticker, ItemId = 5, SubItemId = 12,
                Slot = 16, Extra = 63, Kind = 1, Text = "стикер"
            });
            Roundtrip(VlbsPacketType.MenuResponse, new VlbsMenuResponse
            {
                RequestId = 1002, Action = (byte)VlbsMenuAction.OpenCase, Ok = true,
                ErrorCode = VlbsErrorCode.None,
                Outcome = new VlbsMenuOutcome
                {
                    PrizeKind = 1, WeaponId = 12, SkinId = 3, StickerId = 7, Firestat = true,
                    GoldDelta = 2, MoneyDelta = -3000
                },
                Profile = BuildSampleProfile()
            });
            Roundtrip(VlbsPacketType.MenuResponse, new VlbsMenuResponse
            {
                RequestId = 1003, Action = (byte)VlbsMenuAction.BuyWeapon, Ok = false,
                ErrorCode = VlbsErrorCode.InsufficientFunds,
                Profile = BuildSampleProfile()
            });
            Roundtrip(VlbsPacketType.ProfileSync, new VlbsProfileSync { Revision = 55, Profile = BuildSampleProfile() });
        }

        [Fact]
        public void MenuActions_ContainNoForbiddenEntries()
        {
            string[] names = Enum.GetNames(typeof(VlbsMenuAction));
            Assert.Equal(11, names.Length);
            Assert.DoesNotContain("BuyWeaponSkin", names);
            Assert.DoesNotContain("ClaimIap", names);
            Assert.DoesNotContain("InAppPurchase", names);
            Assert.True(VlbsMenuActions.IsKnown((byte)VlbsMenuAction.BuyWeapon));
            Assert.True(VlbsMenuActions.IsKnown((byte)VlbsMenuAction.RefreshProfile));
            Assert.False(VlbsMenuActions.IsKnown(0));
            Assert.False(VlbsMenuActions.IsKnown(12));
        }

        [Fact]
        public void UnknownMenuAction_IsRejectedWithUnknownAction()
        {
            foreach (byte action in new byte[] { 0, 12, 99, 255 })
            {
                VlbsWriter writer = new VlbsWriter();
                writer.WriteUInt64(5);
                writer.WriteByte(action);
                writer.WriteInt32(0);
                writer.WriteInt32(0);
                writer.WriteInt32(0);
                writer.WriteInt32(0);
                writer.WriteByte(0);
                writer.WriteString(string.Empty);
                VlbsProtocolException error = Assert.Throws<VlbsProtocolException>(
                    () => VlbsMessageCodec.DecodePayload(VlbsPacketType.MenuRequest, writer.ToArray()));
                Assert.Equal(VlbsErrorCode.UnknownAction, error.ErrorCode);
            }
        }

        [Fact]
        public void MenuMessages_RejectTrailingBytesAndTruncation()
        {
            AssertRejectsTrailingAndTruncated(VlbsPacketType.MenuRequest, new VlbsMenuRequest
            {
                RequestId = 1, Action = (byte)VlbsMenuAction.ChangeName, Text = "Новый ник"
            });
            AssertRejectsTrailingAndTruncated(VlbsPacketType.MenuResponse, new VlbsMenuResponse
            {
                RequestId = 2, Action = (byte)VlbsMenuAction.BuyWeapon, Ok = true, Profile = BuildSampleProfile()
            });
            AssertRejectsTrailingAndTruncated(VlbsPacketType.ProfileSync, new VlbsProfileSync
            {
                Revision = 3, Profile = BuildSampleProfile()
            });
        }

        private static void Roundtrip(VlbsPacketType type, object message)
        {
            byte[] datagram = VlbsMessageCodec.EncodeDatagram(type, message, 77, 9);
            VlbsPacket packet = VlbsPacketCodec.Decode(datagram);
            Assert.Equal(type, packet.Type);
            object decoded = VlbsMessageCodec.DecodePayload(packet.Type, packet.Payload);
            Assert.Equal(JsonSerializer.Serialize(message), JsonSerializer.Serialize(decoded));
        }

        private static void AssertRejectsTrailingAndTruncated(VlbsPacketType type, object message)
        {
            byte[] payload = VlbsMessageCodec.EncodePayload(type, message);
            byte[] trailing = new byte[payload.Length + 1];
            Array.Copy(payload, trailing, payload.Length);
            Assert.Throws<VlbsProtocolException>(() => VlbsMessageCodec.DecodePayload(type, trailing));
            byte[] truncated = new byte[payload.Length - 1];
            Array.Copy(payload, truncated, truncated.Length);
            Assert.Throws<VlbsProtocolException>(() => VlbsMessageCodec.DecodePayload(type, truncated));
        }

        private static VlbsProfile BuildSampleProfile()
        {
            return new VlbsProfile
            {
                AccountId = 77, Login = "player_1", DisplayName = "Игрок", Money = 500000, Gold = 123,
                Xp = 900, Level = 12, Kills = 34, Deaths = 5, Headshots = 7, PlayTime = 3600,
                Revision = 9, SelectedRifle = 12, SelectedPistol = 3, SelectedKnife = 4, Session = 123456,
                Clan = "VLAL", Friends = new[] { 3, 4, 5 },
                PlayerSkin = new VlbsPlayerSkin
                {
                    Head = new[] { 0, 8, 19 }, Body = new[] { 0, 3 }, Legs = new[] { 0 },
                    SelectHead = 8, SelectBody = 3, SelectLegs = 0
                },
                Weapons = new[]
                {
                    new VlbsWeaponState
                    {
                        Id = 5, Owned = true, Skin = 2, LastSkin = 1,
                        OwnedSkins = new[] { 0, 1, 2 }, FireStats = new[] { -1, 4, 9 }
                    }
                },
                WeaponStickers = new[]
                {
                    new VlbsWeaponSticker
                    {
                        WeaponId = 5, SkinId = 2,
                        Slots = new[]
                        {
                            new VlbsStickerSlot { Slot = 1, StickerId = 5 },
                            new VlbsStickerSlot { Slot = 16, StickerId = 63 }
                        }
                    }
                },
                Stickers = new[]
                {
                    new VlbsStickerCount { Id = 5, Count = 2 },
                    new VlbsStickerCount { Id = 63, Count = 1 }
                }
            };
        }
    }
}
