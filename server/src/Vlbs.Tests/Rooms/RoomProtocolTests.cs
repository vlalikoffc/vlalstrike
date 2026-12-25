using System;
using System.Reflection;
using Vlbs.Protocol;
using Xunit;

namespace Vlbs.Tests
{
    public class RoomProtocolTests
    {
        [Fact]
        public void PacketTypesAndErrorCodes_MatchContract()
        {
            Assert.Equal(0x80, (int)VlbsPacketType.RoomRequest);
            Assert.Equal(0x81, (int)VlbsPacketType.RoomResponse);
            Assert.Equal(0x82, (int)VlbsPacketType.RoomSync);
            Assert.Equal(0x83, (int)VlbsPacketType.RoomListPush);
            Assert.Equal(0x84, (int)VlbsPacketType.MatchSnapshot);
            Assert.Equal(0x90, (int)VlbsPacketType.MatchInput);
            Assert.Equal(0x91, (int)VlbsPacketType.MatchCommand);
            Assert.Equal(0x92, (int)VlbsPacketType.MatchState);
            Assert.Equal(0x93, (int)VlbsPacketType.MatchEvent);
            Assert.Equal(0x94, (int)VlbsPacketType.MatchReady);

            Assert.Equal(37, (int)VlbsErrorCode.RoomNotFound);
            Assert.Equal(38, (int)VlbsErrorCode.RoomFull);
            Assert.Equal(39, (int)VlbsErrorCode.AlreadyInRoom);
            Assert.Equal(40, (int)VlbsErrorCode.NotInRoom);
            Assert.Equal(41, (int)VlbsErrorCode.NotRoomMaster);
            Assert.Equal(42, (int)VlbsErrorCode.InvalidRoomSettings);
            Assert.Equal(43, (int)VlbsErrorCode.BadRoomPassword);
            Assert.Equal(44, (int)VlbsErrorCode.RoomLocked);
            Assert.Equal(45, (int)VlbsErrorCode.RoomLimitReached);
            Assert.Equal(46, (int)VlbsErrorCode.MatchUnavailable);
            Assert.Equal(47, (int)VlbsErrorCode.NotAdmin);
            Assert.Equal(48, (int)VlbsErrorCode.CustomMapForbidden);
            Assert.Equal(49, (int)VlbsErrorCode.RoomPasswordRequired);
            Assert.Equal(50, (int)VlbsErrorCode.RoomClosed);
            Assert.Equal(51, (int)VlbsErrorCode.InvalidRoomFilter);

            VlbsErrorCode[] codes = (VlbsErrorCode[])Enum.GetValues(typeof(VlbsErrorCode));
            Assert.Equal(52, codes.Length);
            for (int i = 0; i < codes.Length; i++)
            {
                Assert.Equal(i, (int)codes[i]);
            }

            Assert.Equal(128, VlbsConstants.MaxRooms);
            Assert.Equal(4, VlbsConstants.MinRoomPlayers);
            Assert.Equal(12, VlbsConstants.StandardRoomPlayers);
            Assert.Equal(32, VlbsConstants.MaxRoomPlayers);
            Assert.Equal(32, VlbsConstants.MaxRoomNameLength);
            Assert.Equal(64, VlbsConstants.MaxMapNameLength);
            Assert.Equal(32, VlbsConstants.MaxRoomPasswordLength);
            Assert.Equal(128, VlbsConstants.MaxRoomList);
            Assert.Equal(32, VlbsConstants.MaxRoomPlayersInDetail);
            Assert.Equal(1u, VlbsConstants.FeatureRooms);
            Assert.Equal(2u, VlbsConstants.FeatureMatch);
            Assert.Equal(1536, VlbsConstants.DefaultMaxPlayers);
            Assert.Equal(4096, VlbsConstants.MaxServerPlayers);

            for (byte action = 1; action <= 10; action++)
            {
                Assert.True(VlbsRoomActions.IsKnown(action));
            }
            Assert.False(VlbsRoomActions.IsKnown(0));
            Assert.False(VlbsRoomActions.IsKnown(11));
            Assert.False(VlbsRoomActions.IsKnown(255));
        }

        [Fact]
        public void RoomMessages_RoundtripThroughCodec()
        {
            VlbsRoomSettings settings = new VlbsRoomSettings
            {
                Name = "Комната 😀",
                Mode = 12,
                Map = "Dust 2",
                MaxPlayers = 24,
                Password = "Пароль-123",
                ClearPassword = true,
                Closed = true,
                OnlyWeaponId = 7,
                Bomb2 = true
            };
            VlbsRoomFilter filter = new VlbsRoomFilter
            {
                ModeMask = 0x1FF001,
                Map = "Dust 2",
                MaxPlayers = 24,
                MinPlayers = 4,
                OpenOnly = true,
                NoPassword = true,
                JoinableOnly = true
            };
            RoomProtocolChecks.Roundtrip(VlbsPacketType.RoomRequest, new VlbsRoomRequest
            {
                RequestId = 9001,
                Action = (byte)VlbsRoomAction.SetSettings,
                RoomId = 5,
                TargetAccountId = 77,
                Open = true,
                Password = "join-пароль",
                Filter = filter,
                Settings = settings
            });

            VlbsRoomDetail detail = RoomProtocolChecks.BuildDetail("Комната 😀", 5, 2);
            RoomProtocolChecks.Roundtrip(VlbsPacketType.RoomResponse, new VlbsRoomResponse
            {
                RequestId = 9002,
                Action = (byte)VlbsRoomAction.List,
                Ok = true,
                ErrorCode = VlbsErrorCode.None,
                Room = detail,
                Rooms = new[] { detail.Summary, RoomProtocolChecks.BuildSummary("Вторая", 6) },
                SuggestCreate = true,
                AvailableModeMask = 0x1FFFFF
            });
            RoomProtocolChecks.Roundtrip(VlbsPacketType.RoomResponse, new VlbsRoomResponse
            {
                RequestId = 9003,
                Action = (byte)VlbsRoomAction.Join,
                Ok = false,
                ErrorCode = VlbsErrorCode.BadRoomPassword,
                Rooms = new VlbsRoomSummary[0],
                AvailableModeMask = 0xFFF7FE
            });

            RoomProtocolChecks.Roundtrip(VlbsPacketType.RoomSync, new VlbsRoomSync
            {
                RoomId = 5,
                Revision = 12,
                Event = (byte)VlbsRoomSyncEvent.Updated,
                Room = detail
            });
            RoomProtocolChecks.Roundtrip(VlbsPacketType.RoomSync, new VlbsRoomSync
            {
                RoomId = 5,
                Revision = 13,
                Event = (byte)VlbsRoomSyncEvent.Closed
            });
            RoomProtocolChecks.Roundtrip(VlbsPacketType.RoomSync, new VlbsRoomSync
            {
                RoomId = 5,
                Revision = 14,
                Event = (byte)VlbsRoomSyncEvent.Kicked
            });

            RoomProtocolChecks.Roundtrip(VlbsPacketType.RoomListPush, new VlbsRoomListPush
            {
                Revision = 21,
                Change = (byte)VlbsRoomListChange.Upsert,
                RoomId = 5,
                Room = detail.Summary
            });
            RoomProtocolChecks.Roundtrip(VlbsPacketType.RoomListPush, new VlbsRoomListPush
            {
                Revision = 22,
                Change = (byte)VlbsRoomListChange.Remove,
                RoomId = 5
            });
        }

        [Fact]
        public void SummaryAndPushModels_DoNotExposePasswordField()
        {
            RoomProtocolChecks.AssertNoPasswordProperty(typeof(VlbsRoomSummary));
            RoomProtocolChecks.AssertNoPasswordProperty(typeof(VlbsRoomPlayer));
            RoomProtocolChecks.AssertNoPasswordProperty(typeof(VlbsRoomDetail));
            RoomProtocolChecks.AssertNoPasswordProperty(typeof(VlbsRoomResponse));
            RoomProtocolChecks.AssertNoPasswordProperty(typeof(VlbsRoomSync));
            RoomProtocolChecks.AssertNoPasswordProperty(typeof(VlbsRoomListPush));
            Assert.NotNull(typeof(VlbsRoomSummary).GetProperty("HasPassword"));
        }

    }
}
