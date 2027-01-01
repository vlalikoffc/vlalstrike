using System;
using System.Reflection;
using System.Text.Json;
using Vlbs.Protocol;
using Xunit;

namespace Vlbs.Tests
{
    internal static class RoomProtocolChecks
    {
        internal static object SampleFor(VlbsPacketType type)
        {
            switch (type)
            {
                case VlbsPacketType.RoomRequest:
                    return new VlbsRoomRequest
                    {
                        RequestId = 1,
                        Action = (byte)VlbsRoomAction.List,
                        Filter = new VlbsRoomFilter { ModeMask = 1, Map = "Dust 2" }
                    };
                case VlbsPacketType.RoomResponse:
                    return new VlbsRoomResponse
                    {
                        RequestId = 2,
                        Action = (byte)VlbsRoomAction.Find,
                        Ok = true,
                        SuggestCreate = true,
                        Rooms = new[] { BuildSummary("Комната", 1) }
                    };
                case VlbsPacketType.RoomSync:
                    return new VlbsRoomSync
                    {
                        RoomId = 1,
                        Revision = 2,
                        Event = (byte)VlbsRoomSyncEvent.Closed
                    };
                case VlbsPacketType.MatchSnapshot:
                    return new VlbsMatchSnapshot
                    {
                        RoomId = 1,
                        SnapshotId = 77,
                        Seq = 9,
                        ChunkIndex = 1,
                        ChunkCount = 3,
                        TotalBytes = 50000,
                        Data = new byte[] { 1, 2, 3 }
                    };
                case VlbsPacketType.RelayRequest:
                    return new VlbsRelayRequest
                    {
                        RoomId = 1,
                        EventCode = 200,
                        Flags = 1,
                        TargetActor = 2,
                        Payload = new byte[] { 4, 5, 6 }
                    };
                case VlbsPacketType.RelayEvent:
                    return new VlbsRelayEvent
                    {
                        RoomId = 1,
                        Seq = 10,
                        SenderActor = 2,
                        EventCode = 201,
                        Flags = 0,
                        TargetActor = 0,
                        Payload = new byte[] { 7, 8 }
                    };
                default:
                    return new VlbsRoomListPush
                    {
                        Revision = 3,
                        Change = (byte)VlbsRoomListChange.Remove,
                        RoomId = 1
                    };
            }
        }

        internal static VlbsRoomSummary BuildSummary(string name, int roomId)
        {
            return new VlbsRoomSummary
            {
                RoomId = roomId,
                Name = name,
                Mode = 12,
                Map = "Dust 2",
                MaxPlayers = 24,
                PlayerCount = 3,
                OnlineCount = 2,
                IsOpen = true,
                HasPassword = true,
                InMatch = false,
                Bomb2 = true,
                OnlyWeaponId = 7,
                MasterAccountId = 100,
                Revision = 9,
                PreviousMap = "Office",
                NextMap = "Dust 2",
                Round = 2,
                Of = true,
                Ml = 12,
                C1 = new[] { 0, 12, 22 },
                C2 = 123456,
                C3 = "bundle-url-test"
            };
        }

        internal static VlbsRoomDetail BuildDetail(string name, int roomId, int players)
        {
            VlbsRoomPlayer[] list = new VlbsRoomPlayer[players];
            for (int i = 0; i < players; i++)
            {
                list[i] = new VlbsRoomPlayer
                {
                    AccountId = 100 + i,
                    Name = "Игрок-" + i + " 😀",
                    IsMaster = i == 0,
                    Online = i % 2 == 0
                };
            }
            return new VlbsRoomDetail { Summary = BuildSummary(name, roomId), Players = list };
        }

        internal static void AssertNoPasswordProperty(Type type)
        {
            foreach (PropertyInfo property in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                Assert.NotEqual("password", property.Name.ToLowerInvariant());
            }
        }

        internal static void Roundtrip(VlbsPacketType type, object message)
        {
            byte[] datagram = VlbsMessageCodec.EncodeDatagram(type, message, 66, 4);
            VlbsPacket packet = VlbsPacketCodec.Decode(datagram);
            Assert.Equal(type, packet.Type);
            object decoded = VlbsMessageCodec.DecodePayload(packet.Type, packet.Payload);
            Assert.Equal(JsonSerializer.Serialize(message), JsonSerializer.Serialize(decoded));
        }

        internal static void AssertRejectsTrailingAndTruncated(VlbsPacketType type, object message)
        {
            byte[] payload = VlbsMessageCodec.EncodePayload(type, message);
            byte[] trailing = new byte[payload.Length + 1];
            Array.Copy(payload, trailing, payload.Length);
            Assert.Throws<VlbsProtocolException>(() => VlbsMessageCodec.DecodePayload(type, trailing));
            byte[] truncated = new byte[payload.Length - 1];
            Array.Copy(payload, truncated, truncated.Length);
            Assert.Throws<VlbsProtocolException>(() => VlbsMessageCodec.DecodePayload(type, truncated));
        }
    }
}
