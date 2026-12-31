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
                    RoomName = new string('R', VlbsConstants.MaxRoomNameLength + 1)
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
            Assert.Throws<VlbsProtocolException>(() => VlbsRoomMessages.EncodeRequest(
                new VlbsRoomRequest
                {
                    Settings = new VlbsRoomSettings
                    {
                        PreviousMap = new string('p', VlbsConstants.MaxMapNameLength + 1)
                    }
                }));
            Assert.Throws<VlbsProtocolException>(() => VlbsRoomMessages.EncodeRequest(
                new VlbsRoomRequest
                {
                    Settings = new VlbsRoomSettings
                    {
                        NextMap = new string('n', VlbsConstants.MaxMapNameLength + 1)
                    }
                }));
            Assert.Throws<VlbsProtocolException>(() => VlbsRoomMessages.EncodeRequest(
                new VlbsRoomRequest
                {
                    Settings = new VlbsRoomSettings
                    {
                        C1 = new int[33]
                    }
                }));
            Assert.Throws<VlbsProtocolException>(() => VlbsRoomMessages.EncodeRequest(
                new VlbsRoomRequest
                {
                    Settings = new VlbsRoomSettings
                    {
                        C3 = new string('u', VlbsConstants.MaxStringBytes + 1)
                    }
                }));
        }

        [Fact]
        public void Parse_RejectsUnknownActionBadEventsAndBadCounts()
        {
            foreach (byte badAction in new byte[] { 10, 99 })
            {
                VlbsWriter actionWriter = new VlbsWriter();
                actionWriter.WriteUInt64(1);
                actionWriter.WriteByte(badAction);
                VlbsProtocolException unknownAction = Assert.Throws<VlbsProtocolException>(
                    () => VlbsRoomMessages.ParseRequest(actionWriter.ToArray()));
                Assert.Equal(VlbsErrorCode.UnknownAction, unknownAction.ErrorCode);
            }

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
            RoomProtocolChecks.AssertRejectsTrailingAndTruncated(
                VlbsPacketType.MatchSnapshot, RoomProtocolChecks.SampleFor(VlbsPacketType.MatchSnapshot));
            RoomProtocolChecks.AssertRejectsTrailingAndTruncated(
                VlbsPacketType.RelayRequest, RoomProtocolChecks.SampleFor(VlbsPacketType.RelayRequest));
            RoomProtocolChecks.AssertRejectsTrailingAndTruncated(
                VlbsPacketType.RelayEvent, RoomProtocolChecks.SampleFor(VlbsPacketType.RelayEvent));
        }

        [Fact]
        public void Codec_RoutesRoomAndRelayTypes_AndRejectsUnknownTypes()
        {
            VlbsPacketType[] supportedTypes =
            {
                VlbsPacketType.RoomRequest, VlbsPacketType.RoomResponse,
                VlbsPacketType.RoomSync, VlbsPacketType.RoomListPush,
                VlbsPacketType.MatchSnapshot, VlbsPacketType.RelayRequest, VlbsPacketType.RelayEvent
            };
            foreach (VlbsPacketType type in supportedTypes)
            {
                object message = RoomProtocolChecks.SampleFor(type);
                byte[] datagram = VlbsMessageCodec.EncodeDatagram(type, message, 55, 7);
                VlbsPacket packet = VlbsPacketCodec.Decode(datagram);
                Assert.Equal(55UL, packet.SessionId);
                Assert.Equal(7u, packet.Sequence);
                Assert.Equal(JsonSerializer.Serialize(message),
                    JsonSerializer.Serialize(VlbsMessageCodec.DecodePayload(type, packet.Payload)));
            }

            VlbsPacketType[] unsupportedTypes =
            {
                VlbsPacketType.MatchInput, VlbsPacketType.MatchCommand, VlbsPacketType.MatchState,
                VlbsPacketType.MatchEvent, VlbsPacketType.MatchReady, (VlbsPacketType)0x87
            };
            foreach (VlbsPacketType type in unsupportedTypes)
            {
                VlbsProtocolException encodeError = Assert.Throws<VlbsProtocolException>(
                    () => VlbsMessageCodec.EncodePayload(type, new object()));
                Assert.Equal(VlbsErrorCode.BadProtocol, encodeError.ErrorCode);
                Assert.Equal("Unsupported packet type " + type, encodeError.Message);
                VlbsProtocolException decodeError = Assert.Throws<VlbsProtocolException>(
                    () => VlbsMessageCodec.DecodePayload(type, new byte[0]));
                Assert.Equal(VlbsErrorCode.BadProtocol, decodeError.ErrorCode);
                Assert.Equal("Unsupported packet type " + type, decodeError.Message);
            }
        }

        [Fact]
        public void RelayMessages_EnforcePayloadLimit()
        {
            VlbsRelayRequest maxRequest = new VlbsRelayRequest
            {
                RoomId = 1,
                EventCode = 200,
                Flags = 1,
                TargetActor = 2,
                Payload = new byte[VlbsConstants.MaxEventBytes]
            };
            RoomProtocolChecks.Roundtrip(VlbsPacketType.RelayRequest, maxRequest);

            VlbsRelayEvent maxEvent = new VlbsRelayEvent
            {
                RoomId = 1,
                Seq = 3,
                SenderActor = 2,
                EventCode = 200,
                Flags = 1,
                TargetActor = 3,
                Payload = new byte[VlbsConstants.MaxEventBytes]
            };
            RoomProtocolChecks.Roundtrip(VlbsPacketType.RelayEvent, maxEvent);

            VlbsProtocolException encodeError = Assert.Throws<VlbsProtocolException>(
                () => VlbsMatchMessages.EncodeRelayRequest(new VlbsRelayRequest
                {
                    Payload = new byte[VlbsConstants.MaxEventBytes + 1]
                }));
            Assert.Equal(VlbsErrorCode.BadProtocol, encodeError.ErrorCode);
            Assert.Throws<VlbsProtocolException>(
                () => VlbsMatchMessages.EncodeRelayEvent(new VlbsRelayEvent
                {
                    Payload = new byte[VlbsConstants.MaxEventBytes + 1]
                }));

            VlbsWriter tooLong = new VlbsWriter();
            tooLong.WriteInt32(1);
            tooLong.WriteByte(200);
            tooLong.WriteByte(0);
            tooLong.WriteInt32(0);
            tooLong.WriteBytes(new byte[VlbsConstants.MaxEventBytes + 1]);
            Assert.Throws<VlbsProtocolException>(
                () => VlbsMatchMessages.ParseRelayRequest(tooLong.ToArray()));
        }

        [Fact]
        public void SnapshotMessages_EnforceChunkRangeAndSizeLimits()
        {
            VlbsMatchSnapshot maxChunk = new VlbsMatchSnapshot
            {
                RoomId = 1,
                SnapshotId = 2,
                Seq = 3,
                ChunkIndex = 0,
                ChunkCount = 1,
                TotalBytes = VlbsConstants.MaxSnapshotChunkBytes,
                Data = new byte[VlbsConstants.MaxSnapshotChunkBytes]
            };
            RoomProtocolChecks.Roundtrip(VlbsPacketType.MatchSnapshot, maxChunk);

            VlbsProtocolException chunkTooLarge = Assert.Throws<VlbsProtocolException>(
                () => VlbsMatchMessages.EncodeSnapshot(new VlbsMatchSnapshot
                {
                    ChunkCount = 1,
                    Data = new byte[VlbsConstants.MaxSnapshotChunkBytes + 1]
                }));
            Assert.Equal(VlbsErrorCode.SnapshotTooLarge, chunkTooLarge.ErrorCode);

            VlbsProtocolException totalTooLarge = Assert.Throws<VlbsProtocolException>(
                () => VlbsMatchMessages.EncodeSnapshot(new VlbsMatchSnapshot
                {
                    ChunkCount = 1,
                    TotalBytes = VlbsConstants.MaxSnapshotBytes + 1
                }));
            Assert.Equal(VlbsErrorCode.SnapshotTooLarge, totalTooLarge.ErrorCode);

            foreach (VlbsMatchSnapshot badRange in new[]
                     {
                         new VlbsMatchSnapshot { ChunkIndex = 0, ChunkCount = 0 },
                         new VlbsMatchSnapshot { ChunkIndex = 1, ChunkCount = 1 },
                         new VlbsMatchSnapshot { ChunkIndex = 3, ChunkCount = 2 }
                     })
            {
                VlbsProtocolException rangeError = Assert.Throws<VlbsProtocolException>(
                    () => VlbsMatchMessages.EncodeSnapshot(badRange));
                Assert.Equal(VlbsErrorCode.BadProtocol, rangeError.ErrorCode);
            }

            byte[] rawLargeTotal = SnapshotPayload(
                1, 2, 3, 0, 1, VlbsConstants.MaxSnapshotBytes + 1, new byte[0]);
            VlbsProtocolException decodeTotalError = Assert.Throws<VlbsProtocolException>(
                () => VlbsMatchMessages.ParseSnapshot(rawLargeTotal));
            Assert.Equal(VlbsErrorCode.SnapshotTooLarge, decodeTotalError.ErrorCode);

            byte[] rawLargeChunk = SnapshotPayload(
                1, 2, 3, 0, 1, 100, new byte[VlbsConstants.MaxSnapshotChunkBytes + 1]);
            VlbsProtocolException decodeChunkError = Assert.Throws<VlbsProtocolException>(
                () => VlbsMatchMessages.ParseSnapshot(rawLargeChunk));
            Assert.Equal(VlbsErrorCode.SnapshotTooLarge, decodeChunkError.ErrorCode);

            byte[] rawBadRange = SnapshotPayload(1, 2, 3, 1, 1, 0, new byte[0]);
            VlbsProtocolException decodeRangeError = Assert.Throws<VlbsProtocolException>(
                () => VlbsMatchMessages.ParseSnapshot(rawBadRange));
            Assert.Equal(VlbsErrorCode.BadProtocol, decodeRangeError.ErrorCode);
        }

        private static byte[] SnapshotPayload(
            int roomId,
            ulong snapshotId,
            uint seq,
            ushort chunkIndex,
            ushort chunkCount,
            uint totalBytes,
            byte[] data)
        {
            VlbsWriter writer = new VlbsWriter();
            writer.WriteInt32(roomId);
            writer.WriteUInt64(snapshotId);
            writer.WriteUInt32(seq);
            writer.WriteUInt16(chunkIndex);
            writer.WriteUInt16(chunkCount);
            writer.WriteUInt32(totalBytes);
            writer.WriteBytes(data);
            return writer.ToArray();
        }
    }
}
