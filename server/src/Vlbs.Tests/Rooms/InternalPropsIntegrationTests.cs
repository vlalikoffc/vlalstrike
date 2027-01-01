using System;
using Vlbs.Protocol;
using Xunit;

namespace Vlbs.Tests
{
    public class InternalPropsIntegrationTests
    {
        [Fact]
        public void InternalProps_TeamRules_ActorChecks_AndSnapshotStorage()
        {
            using TestServer server = TestServer.Start(withRooms: true);
            TestClient[] clients = new TestClient[4];
            VlbsProfile[] profiles = new VlbsProfile[4];
            try
            {
                for (int i = 0; i < clients.Length; i++)
                {
                    clients[i] = RoomUdp.Connect(server.Port);
                    profiles[i] = RoomUdp.Register(clients[i], "player" + (i + 1), "Игрок" + (i + 1));
                }
                VlbsRoomResponse created = RoomUdp.Send(
                    clients[0], VlbsRoomAction.Create,
                    settings: RoomUdp.Settings("Команды", maxPlayers: 4));
                Assert.True(created.Ok, "create failed: " + created.ErrorCode);
                int roomId = created.Room.Summary.RoomId;
                for (int i = 1; i < clients.Length; i++)
                {
                    Assert.True(RoomUdp.Join(clients[i], "Команды").Ok);
                }
                for (int i = 0; i < clients.Length; i++)
                {
                    RoomUdp.Drain(clients[i]);
                }

                SendAccepted(clients, 0, roomId, Envelope(profiles[0], Team(1)));
                ExpectRejected(clients, 1, roomId, Envelope(profiles[1], Team(1)));
                SendAccepted(clients, 1, roomId, Envelope(profiles[1], Team(2)));
                SendAccepted(clients, 2, roomId, Envelope(profiles[2], Team(2)));
                ExpectRejected(clients, 3, roomId, Envelope(profiles[3], Team(2)));
                SendAccepted(clients, 0, roomId, Envelope(profiles[0], Team(1)));
                SendAccepted(clients, 3, roomId, Envelope(profiles[3], Team(1)));
                SendAccepted(clients, 3, roomId, Envelope(profiles[3], Team(1)));
                SendAccepted(clients, 3, roomId, Envelope(profiles[3], Team(0)));
                ExpectRejected(clients, 3, roomId, Envelope(profiles[3], Team(3)));
                ExpectRejected(clients, 3, roomId, Envelope(
                    profiles[3], PropsPayload.Props(
                        PropsPayload.StringKey("t", PropsPayload.IntValue(-1)))));
                ExpectRejected(clients, 3, roomId, Envelope(
                    profiles[3], PropsPayload.Props(
                        PropsPayload.StringKey("t", PropsPayload.StringValue("1")))));
                SendAccepted(clients, 0, roomId, Envelope(
                    profiles[0],
                    PropsPayload.Props(PropsPayload.ByteKey(5, PropsPayload.ByteValue(9)))));
                ExpectRejected(clients, 0, roomId, PropsPayload.InternalProps(
                    SnapshotTestSupport.ActorFromAccount(profiles[1].AccountId),
                    PropsPayload.Props(PropsPayload.ByteKey(5, PropsPayload.ByteValue(1)))));
                SendAccepted(clients, 0, roomId, PropsPayload.InternalProps(
                    0, PropsPayload.Props(PropsPayload.StringKey("t", PropsPayload.ByteValue(1)))));
                SendAccepted(clients, 0, roomId, new byte[] { 1, 2, 3 });
                SendAccepted(clients, 0, roomId, PropsPayload.Props(
                    PropsPayload.ByteKey(253, PropsPayload.IntValue(
                        SnapshotTestSupport.ActorFromAccount(profiles[0].AccountId)))));
                SendAccepted(clients, 0, roomId, PropsPayload.Props(
                    PropsPayload.ByteKey(253, PropsPayload.IntValue(
                        SnapshotTestSupport.ActorFromAccount(profiles[0].AccountId))),
                    PropsPayload.ByteKey(251, new byte[] { 16, 0 })));

                byte[] bigValue = new byte[4000];
                bigValue[0] = 42;
                bigValue[3999] = 7;
                SendAccepted(clients, 0, roomId, Envelope(
                    profiles[0],
                    PropsPayload.Props(PropsPayload.ByteKey(10, PropsPayload.BytesValue(bigValue)))));
                ExpectRejected(clients, 0, roomId, Envelope(
                    profiles[0],
                    PropsPayload.Props(
                        PropsPayload.ByteKey(11, PropsPayload.BytesValue(new byte[200])))));

                VlbsRoomResponse resync = RoomUdp.Resync(clients[1], roomId);
                Assert.True(resync.Ok, "resync failed: " + resync.ErrorCode);
                SnapshotChunks snapshot = SnapshotTestSupport.Collect(clients[1]);
                byte[] firstProps = PropsPayload.Props(
                    PropsPayload.StringKey("t", PropsPayload.ByteValue(1)),
                    PropsPayload.ByteKey(5, PropsPayload.ByteValue(9)),
                    PropsPayload.ByteKey(10, PropsPayload.BytesValue(bigValue)));
                byte[] secondProps = Team(2);
                byte[] thirdProps = Team(2);
                byte[] fourthProps = Team(0);

                VlbsReader reader = new VlbsReader(snapshot.Data);
                Assert.Equal(2, reader.ReadByte());
                SnapshotTestSupport.SkipProperties(reader);
                Assert.Equal(4, reader.ReadUInt16());
                AssertMember(reader, profiles[0], "Игрок1", true, true, firstProps);
                AssertMember(reader, profiles[1], "Игрок2", true, false, secondProps);
                AssertMember(reader, profiles[2], "Игрок3", true, false, thirdProps);
                AssertMember(reader, profiles[3], "Игрок4", true, false, fourthProps);
                Assert.Equal(0, reader.ReadUInt16());
                reader.EnsureEnded();
            }
            finally
            {
                for (int i = 0; i < clients.Length; i++)
                {
                    clients[i]?.Dispose();
                }
            }
        }

        [Fact]
        public void MemberProps_AreDroppedOnLeaveAndKick_AndNotRestoredOnRejoin()
        {
            using RelayFixture fixture = new RelayFixture(3);
            int roomId = fixture.RoomId;
            VlbsProfile first = fixture.Profiles[0];
            VlbsProfile second = fixture.Profiles[1];
            VlbsProfile third = fixture.Profiles[2];
            byte[] secondProps = Team(1);
            byte[] thirdProps = PropsPayload.Props(
                PropsPayload.ByteKey(1, PropsPayload.ByteValue(7)));

            SendFixtureInternal(fixture, 1, roomId,
                PropsPayload.InternalProps(
                    SnapshotTestSupport.ActorFromAccount(second.AccountId), secondProps));
            SendFixtureInternal(fixture, 2, roomId,
                PropsPayload.InternalProps(
                    SnapshotTestSupport.ActorFromAccount(third.AccountId), thirdProps));

            VlbsRoomResponse left = RoomUdp.Leave(fixture.Clients[1], roomId);
            Assert.True(left.Ok, "leave failed: " + left.ErrorCode);
            fixture.DrainAll();

            VlbsRoomResponse rejoined = RoomUdp.Join(fixture.Clients[1], fixture.Room.Summary.Name);
            Assert.True(rejoined.Ok, "rejoin failed: " + rejoined.ErrorCode);
            SnapshotChunks afterLeave = SnapshotTestSupport.Collect(fixture.Clients[1]);
            AssertMembers(afterLeave, new[]
            {
                new MemberExpectation(first.AccountId, "Игрок1", true, new byte[0]),
                new MemberExpectation(third.AccountId, "Игрок3", false, thirdProps),
                new MemberExpectation(second.AccountId, "Игрок2", false, new byte[0])
            });
            fixture.DrainAll();

            VlbsRoomResponse kicked = RoomUdp.Kick(fixture.Clients[0], roomId, second.AccountId);
            Assert.True(kicked.Ok, "kick failed: " + kicked.ErrorCode);
            fixture.DrainAll();

            VlbsRoomResponse joinedAgain = RoomUdp.Join(fixture.Clients[1], fixture.Room.Summary.Name);
            Assert.True(joinedAgain.Ok, "second rejoin failed: " + joinedAgain.ErrorCode);
            SnapshotChunks afterKick = SnapshotTestSupport.Collect(fixture.Clients[1]);
            AssertMembers(afterKick, new[]
            {
                new MemberExpectation(first.AccountId, "Игрок1", true, new byte[0]),
                new MemberExpectation(third.AccountId, "Игрок3", false, thirdProps),
                new MemberExpectation(second.AccountId, "Игрок2", false, new byte[0])
            });
        }

        private static byte[] Team(byte team)
        {
            return PropsPayload.Props(
                PropsPayload.StringKey("t", PropsPayload.ByteValue(team)));
        }

        private static byte[] Envelope(VlbsProfile profile, byte[] props)
        {
            return PropsPayload.InternalProps(
                SnapshotTestSupport.ActorFromAccount(profile.AccountId), props);
        }

        private static void SendAccepted(
            TestClient[] clients, int senderIndex, int roomId, byte[] payload)
        {
            RoomUdp.SendRelay(clients[senderIndex], roomId, 249, payload);
            for (int i = 0; i < clients.Length; i++)
            {
                if (i == senderIndex)
                {
                    continue;
                }
                VlbsRelayEvent relayed = RoomUdp.ExpectRelayEvent(clients[i]);
                Assert.Equal((byte)249, relayed.EventCode);
                Assert.Equal(payload, relayed.Payload);
            }
            RoomUdp.Drain(clients[senderIndex]);
        }

        private static void ExpectRejected(
            TestClient[] clients, int senderIndex, int roomId, byte[] payload)
        {
            RoomUdp.SendRelay(clients[senderIndex], roomId, 249, payload);
            VlbsError error = RoomUdp.ExpectError(clients[senderIndex]);
            Assert.Equal(VlbsErrorCode.RelayForbidden, error.Code);
            for (int i = 0; i < clients.Length; i++)
            {
                if (i != senderIndex)
                {
                    RoomUdp.ExpectNoPacket(clients[i], 120);
                }
            }
        }

        private static void SendFixtureInternal(
            RelayFixture fixture, int senderIndex, int roomId, byte[] payload)
        {
            RoomUdp.SendRelay(fixture.Clients[senderIndex], roomId, 249, payload);
            for (int i = 0; i < fixture.Clients.Length; i++)
            {
                if (i != senderIndex)
                {
                    Assert.Equal(
                        payload, RoomUdp.ExpectRelayEvent(fixture.Clients[i]).Payload);
                }
            }
            fixture.DrainAll();
        }

        private static void AssertMember(
            VlbsReader reader, VlbsProfile profile, string name, bool online, bool isMaster,
            byte[] props)
        {
            Assert.Equal((int)profile.AccountId, reader.ReadInt32());
            Assert.Equal(name, reader.ReadString());
            Assert.Equal(online, reader.ReadBool());
            Assert.Equal(isMaster, reader.ReadBool());
            Assert.Equal(props, reader.ReadBytes(VlbsConstants.MaxEventBytes));
        }

        private sealed class MemberExpectation
        {
            public readonly long AccountId;
            public readonly string Name;
            public readonly bool IsMaster;
            public readonly byte[] Props;

            public MemberExpectation(long accountId, string name, bool isMaster, byte[] props)
            {
                AccountId = accountId;
                Name = name;
                IsMaster = isMaster;
                Props = props;
            }
        }

        private static void AssertMembers(SnapshotChunks snapshot, MemberExpectation[] expected)
        {
            VlbsReader reader = new VlbsReader(snapshot.Data);
            Assert.Equal(2, reader.ReadByte());
            SnapshotTestSupport.SkipProperties(reader);
            Assert.Equal(expected.Length, reader.ReadUInt16());
            for (int i = 0; i < expected.Length; i++)
            {
                Assert.Equal((int)expected[i].AccountId, reader.ReadInt32());
                Assert.Equal(expected[i].Name, reader.ReadString());
                Assert.True(reader.ReadBool());
                Assert.Equal(expected[i].IsMaster, reader.ReadBool());
                Assert.Equal(expected[i].Props, reader.ReadBytes(VlbsConstants.MaxEventBytes));
            }
            Assert.Equal(0, reader.ReadUInt16());
            reader.EnsureEnded();
        }
    }
}
