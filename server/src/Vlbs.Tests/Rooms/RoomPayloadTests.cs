using System;
using System.Reflection;
using System.Text.Json;
using Vlbs.Protocol;
using Xunit;

namespace Vlbs.Tests
{
    public class RoomPayloadTests
    {
        [Fact]
        public void MaximumRoomsAndPlayers_FitIntoPayloadLimits()
        {
            VlbsRoomSummary[] rooms = new VlbsRoomSummary[VlbsConstants.MaxRoomList];
            string longName = new string('Я', VlbsConstants.MaxRoomNameLength);
            string longMap = new string('М', VlbsConstants.MaxMapNameLength);
            for (int i = 0; i < rooms.Length; i++)
            {
                rooms[i] = RoomProtocolChecks.BuildSummary(longName, i + 1);
                rooms[i].Map = longMap;
            }
            VlbsRoomResponse response = new VlbsRoomResponse
            {
                RequestId = 77,
                Action = (byte)VlbsRoomAction.List,
                Ok = true,
                Rooms = rooms,
                AvailableModeMask = 0xFFFFFFFF
            };
            byte[] datagram = VlbsMessageCodec.EncodeDatagram(VlbsPacketType.RoomResponse, response);
            Assert.True(datagram.Length <= VlbsConstants.HeaderSize + VlbsConstants.MaxPayloadLength);
            VlbsRoomResponse decoded = (VlbsRoomResponse)VlbsMessageCodec.DecodePayload(
                VlbsPacketType.RoomResponse, VlbsPacketCodec.Decode(datagram).Payload);
            Assert.Equal(rooms.Length, decoded.Rooms.Length);
            Assert.Equal(longName, decoded.Rooms[0].Name);
            Assert.Equal(longMap, decoded.Rooms[0].Map);
            Assert.Equal(rooms[rooms.Length - 1].RoomId, decoded.Rooms[rooms.Length - 1].RoomId);

            VlbsRoomDetail detail = RoomProtocolChecks.BuildDetail(longName, 1, VlbsConstants.MaxRoomPlayersInDetail);
            RoomProtocolChecks.Roundtrip(VlbsPacketType.RoomSync, new VlbsRoomSync
            {
                RoomId = 1,
                Revision = 5,
                Event = (byte)VlbsRoomSyncEvent.Updated,
                Room = detail
            });

            VlbsRoomResponse tooManyRooms = new VlbsRoomResponse
            {
                Rooms = new VlbsRoomSummary[VlbsConstants.MaxRoomList + 1]
            };
            Assert.Throws<VlbsProtocolException>(
                () => VlbsRoomMessages.EncodeResponse(tooManyRooms));

            VlbsRoomDetail tooManyPlayers = new VlbsRoomDetail
            {
                Summary = RoomProtocolChecks.BuildSummary("Комната", 1),
                Players = new VlbsRoomPlayer[VlbsConstants.MaxRoomPlayersInDetail + 1]
            };
            Assert.Throws<VlbsProtocolException>(
                () => VlbsRoomMessages.EncodeResponse(new VlbsRoomResponse { Room = tooManyPlayers }));

            Assert.Throws<VlbsProtocolException>(() => VlbsRoomMessages.EncodeListPush(
                new VlbsRoomListPush
                {
                    Change = (byte)VlbsRoomListChange.Upsert,
                    Room = RoomProtocolChecks.BuildSummary(new string('A', VlbsConstants.MaxRoomNameLength + 1), 1)
                }));
            Assert.Throws<VlbsProtocolException>(() => VlbsRoomMessages.EncodeRequest(
                new VlbsRoomRequest
                {
                    Password = new string('p', VlbsConstants.MaxRoomPasswordLength + 1)
                }));
            Assert.Throws<VlbsProtocolException>(() => VlbsRoomMessages.EncodeRequest(
                new VlbsRoomRequest
                {
                    Settings = new VlbsRoomSettings
                    {
                        Name = "ok",
                        Map = new string('m', VlbsConstants.MaxMapNameLength + 1)
                    }
                }));
        }

        [Fact]
        public void Parse_RejectsUnknownActionBadEventsAndBadCounts()
        {
            VlbsWriter actionWriter = new VlbsWriter();
            actionWriter.WriteUInt64(1);
            actionWriter.WriteByte(99);
            VlbsProtocolException unknownAction = Assert.Throws<VlbsProtocolException>(
                () => VlbsRoomMessages.ParseRequest(actionWriter.ToArray()));
            Assert.Equal(VlbsErrorCode.UnknownAction, unknownAction.ErrorCode);

            foreach (byte badEvent in new byte[] { 0, 4, 255 })
            {
                VlbsWriter syncWriter = new VlbsWriter();
                syncWriter.WriteInt32(1);
                syncWriter.WriteUInt64(1);
                syncWriter.WriteByte(badEvent);
                syncWriter.WriteBool(false);
                Assert.Throws<VlbsProtocolException>(
                    () => VlbsRoomMessages.ParseSync(syncWriter.ToArray()));
            }

            foreach (byte badChange in new byte[] { 0, 3 })
            {
                VlbsWriter pushWriter = new VlbsWriter();
                pushWriter.WriteUInt64(1);
                pushWriter.WriteByte(badChange);
                pushWriter.WriteInt32(1);
                pushWriter.WriteBool(false);
                Assert.Throws<VlbsProtocolException>(
                    () => VlbsRoomMessages.ParseListPush(pushWriter.ToArray()));
            }

            VlbsWriter roomCountWriter = new VlbsWriter();
            roomCountWriter.WriteUInt64(1);
            roomCountWriter.WriteByte((byte)VlbsRoomAction.List);
            roomCountWriter.WriteBool(true);
            roomCountWriter.WriteByte(0);
            roomCountWriter.WriteUInt32(0);
            roomCountWriter.WriteBool(false);
            roomCountWriter.WriteBool(false);
            roomCountWriter.WriteUInt16(VlbsConstants.MaxRoomList + 1);
            Assert.Throws<VlbsProtocolException>(
                () => VlbsRoomMessages.ParseResponse(roomCountWriter.ToArray()));
        }

        [Fact]
        public void RoomMessages_RejectTrailingBytesAndTruncation()
        {
            VlbsRoomDetail detail = RoomProtocolChecks.BuildDetail("Комната", 1, 1);
            RoomProtocolChecks.AssertRejectsTrailingAndTruncated(VlbsPacketType.RoomRequest, new VlbsRoomRequest
            {
                RequestId = 1,
                Action = (byte)VlbsRoomAction.Create,
                Filter = new VlbsRoomFilter { ModeMask = 3, Map = "Dust 2" },
                Settings = new VlbsRoomSettings
                {
                    Name = "Комната",
                    Mode = 0,
                    Map = "Dust 2",
                    MaxPlayers = 12,
                    Password = "secret"
                }
            });
            RoomProtocolChecks.AssertRejectsTrailingAndTruncated(VlbsPacketType.RoomResponse, new VlbsRoomResponse
            {
                RequestId = 2,
                Action = (byte)VlbsRoomAction.Create,
                Ok = true,
                Room = detail,
                Rooms = new[] { detail.Summary },
                AvailableModeMask = 0xFFFFF
            });
            RoomProtocolChecks.AssertRejectsTrailingAndTruncated(VlbsPacketType.RoomSync, new VlbsRoomSync
            {
                RoomId = 1,
                Revision = 2,
                Event = (byte)VlbsRoomSyncEvent.Updated,
                Room = detail
            });
            RoomProtocolChecks.AssertRejectsTrailingAndTruncated(VlbsPacketType.RoomListPush, new VlbsRoomListPush
            {
                Revision = 3,
                Change = (byte)VlbsRoomListChange.Upsert,
                RoomId = 1,
                Room = detail.Summary
            });
        }

        [Fact]
        public void Codec_RoutesRoomTypes_AndRejectsMatchTypes()
        {
            VlbsPacketType[] roomTypes =
            {
                VlbsPacketType.RoomRequest, VlbsPacketType.RoomResponse,
                VlbsPacketType.RoomSync, VlbsPacketType.RoomListPush
            };
            foreach (VlbsPacketType type in roomTypes)
            {
                object message = RoomProtocolChecks.SampleFor(type);
                byte[] datagram = VlbsMessageCodec.EncodeDatagram(type, message, 55, 7);
                VlbsPacket packet = VlbsPacketCodec.Decode(datagram);
                Assert.Equal(55UL, packet.SessionId);
                Assert.Equal(7u, packet.Sequence);
                Assert.Equal(JsonSerializer.Serialize(message),
                    JsonSerializer.Serialize(VlbsMessageCodec.DecodePayload(type, packet.Payload)));
            }

            VlbsPacketType[] matchTypes =
            {
                VlbsPacketType.MatchSnapshot, VlbsPacketType.MatchInput, VlbsPacketType.MatchCommand,
                VlbsPacketType.MatchState, VlbsPacketType.MatchEvent, VlbsPacketType.MatchReady
            };
            foreach (VlbsPacketType type in matchTypes)
            {
                Assert.Throws<VlbsProtocolException>(
                    () => VlbsMessageCodec.EncodePayload(type, new object()));
                Assert.Throws<VlbsProtocolException>(
                    () => VlbsMessageCodec.DecodePayload(type, new byte[0]));
            }
            Assert.Throws<VlbsProtocolException>(
                () => VlbsMessageCodec.EncodePayload((VlbsPacketType)0x85, new object()));
        }
    }
}
