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
            Assert.Equal(0x85, (int)VlbsPacketType.RelayRequest);
            Assert.Equal(0x86, (int)VlbsPacketType.RelayEvent);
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
            Assert.Equal(52, (int)VlbsErrorCode.RelayForbidden);
            Assert.Equal(53, (int)VlbsErrorCode.SnapshotTooLarge);
            Assert.Equal(54, (int)VlbsErrorCode.RoomNameTaken);

            VlbsErrorCode[] codes = (VlbsErrorCode[])Enum.GetValues(typeof(VlbsErrorCode));
            Assert.Equal(55, codes.Length);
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
            Assert.Equal(4096, VlbsConstants.MaxEventBytes);
            Assert.Equal(24 * 1024, VlbsConstants.MaxSnapshotChunkBytes);
            Assert.Equal(64 * 1024, VlbsConstants.MaxSnapshotBytes);
            Assert.Equal((byte)11, (byte)VlbsRoomAction.Resync);
            Assert.Equal((byte)12, (byte)VlbsRoomAction.SetMap);
            Assert.Equal((byte)13, (byte)VlbsRoomAction.TransferMaster);
            Assert.False(Enum.IsDefined(typeof(VlbsRoomAction), (byte)10));

            for (byte action = 1; action <= 9; action++)
            {
                Assert.True(VlbsRoomActions.IsKnown(action));
            }
            for (byte action = 11; action <= 13; action++)
            {
                Assert.True(VlbsRoomActions.IsKnown(action));
            }
            Assert.False(VlbsRoomActions.IsKnown(0));
            Assert.False(VlbsRoomActions.IsKnown(10));
            Assert.False(VlbsRoomActions.IsKnown(14));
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
                Bomb2 = true,
                Round = 2,
                PreviousMap = "Office",
                NextMap = "Dust 2",
                Of = true,
                Ml = 12,
                C1 = new[] { 0, 12, 22 },
                C2 = 123456,
                C3 = "bundle-url-test"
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
                RoomName = "Комната 😀",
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

        [Fact]
        public void RelayAndSnapshotMessages_RoundtripThroughCodec()
        {
            RoomProtocolChecks.Roundtrip(VlbsPacketType.MatchSnapshot, new VlbsMatchSnapshot
            {
                RoomId = 5,
                SnapshotId = 1234567890123UL,
                Seq = 42,
                ChunkIndex = 1,
                ChunkCount = 3,
                TotalBytes = 50000,
                Data = new byte[] { 1, 2, 3, 4 }
            });
            RoomProtocolChecks.Roundtrip(VlbsPacketType.RelayRequest, new VlbsRelayRequest
            {
                RoomId = 5,
                EventCode = 200,
                Flags = 3,
                TargetActor = 77,
                Payload = new byte[] { 5, 6, 7 }
            });
            RoomProtocolChecks.Roundtrip(VlbsPacketType.RelayEvent, new VlbsRelayEvent
            {
                RoomId = 5,
                Seq = 100,
                SenderActor = 77,
                EventCode = 201,
                Flags = 1,
                TargetActor = 0,
                Payload = new byte[] { 8, 9 }
            });
        }

        [Fact]
        public void RelayRouting_MapsEventsToChannelsAndServerOnlyCodes()
        {
            Assert.Equal((byte)0, VlbsRelayRouting.ChannelReliable);
            Assert.Equal((byte)1, VlbsRelayRouting.ChannelUnordered);
            Assert.Equal((byte)2, VlbsRelayRouting.ChannelEphemeral);
            Assert.Equal((byte)1, VlbsRelayRouting.ChannelFor(201));
            foreach (byte code in new byte[]
                     {
                         0, 42, 199, 200, 202, 203, 204, 206, 207, 208, 209, 210, 212,
                         226, 248, 253, 254, 255
                     })
            {
                Assert.Equal((byte)0, VlbsRelayRouting.ChannelFor(code));
            }
            foreach (byte code in new byte[] { 42, 200, 201, 202, 203, 204, 206, 207, 208, 209, 210, 212 })
            {
                Assert.False(VlbsRelayRouting.IsServerOnly(code));
            }
            foreach (byte code in new byte[] { 226, 248, 253, 254, 255 })
            {
                Assert.True(VlbsRelayRouting.IsServerOnly(code));
            }
        }
    }
}
