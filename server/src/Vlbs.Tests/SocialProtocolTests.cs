using System;
using System.Text.Json;
using Vlbs.Protocol;
using Xunit;

namespace Vlbs.Tests
{
    public class SocialProtocolTests
    {
        [Fact]
        public void SocialMessages_RoundtripThroughCodec()
        {
            Roundtrip(VlbsPacketType.SocialRequest, new VlbsSocialRequest
            {
                RequestId = 501, Action = (byte)VlbsSocialAction.ClanCreate, TargetId = 12, Value = 1,
                ClientMessageId = 99001, Cursor = 42, Text = "VLAL", Extra = "Клан Влала"
            });
            Roundtrip(VlbsPacketType.SocialResponse, new VlbsSocialResponse
            {
                RequestId = 502, Action = (byte)VlbsSocialAction.GetSocial, Ok = true,
                Error = VlbsErrorCode.None,
                Friends = BuildFriends(),
                Clan = BuildClan(),
                PlayerInfo = BuildPlayerInfo(),
                Message = BuildMessage(10),
                ChatHistory = new[] { BuildMessage(10), BuildMessage(11) }
            });
            Roundtrip(VlbsPacketType.SocialResponse, new VlbsSocialResponse
            {
                RequestId = 503, Action = (byte)VlbsSocialAction.ClanInvite, Ok = false,
                Error = VlbsErrorCode.NotClanLeader, Clan = BuildClan()
            });
            Roundtrip(VlbsPacketType.SocialSync, BuildFriendsSync());
            Roundtrip(VlbsPacketType.SocialSync, BuildPresenceSync());
            Roundtrip(VlbsPacketType.SocialSync, BuildClanSync());
            Roundtrip(VlbsPacketType.SocialSync, BuildInviteSync());
            Roundtrip(VlbsPacketType.SocialSync, BuildClanChatSync());
            Roundtrip(VlbsPacketType.SocialSync, BuildNameSync());
        }

        [Fact]
        public void SocialCodec_RejectsOverLimitArraysOnRead()
        {
            AssertResponseReadRejected(w =>
            {
                w.WriteBool(true);
                w.WriteUInt16(VlbsConstants.MaxSocialEntries + 1);
            });
            AssertResponseReadRejected(w =>
            {
                w.WriteBool(false);
                w.WriteBool(true);
                WriteClanPrefix(w);
                w.WriteUInt16(VlbsConstants.MaxSocialEntries + 1);
            });
            AssertResponseReadRejected(w =>
            {
                w.WriteBool(false);
                w.WriteBool(true);
                WriteClanPrefix(w);
                w.WriteUInt16(0);
                w.WriteUInt16(VlbsConstants.MaxSocialEntries + 1);
            });
            AssertResponseReadRejected(w =>
            {
                w.WriteBool(false);
                w.WriteBool(false);
                w.WriteBool(false);
                w.WriteBool(false);
                w.WriteBool(true);
                w.WriteUInt16(VlbsConstants.MaxChatHistory + 1);
            });
            Assert.Throws<VlbsProtocolException>(() => VlbsSocialMessages.ParseResponse(new byte[] { 1, 2, 3 }));
            Assert.Throws<VlbsProtocolException>(() => VlbsSocialMessages.ParseSync(new byte[] { 1, 2, 3 }));
        }

        [Fact]
        public void SocialCodec_RejectsOverLimitArraysOnWrite()
        {
            VlbsFriendsSnapshot friends = new VlbsFriendsSnapshot
            {
                Friends = new VlbsFriendEntry[VlbsConstants.MaxSocialEntries + 1]
            };
            Assert.Throws<VlbsProtocolException>(() => VlbsSocialMessages.EncodeResponse(
                new VlbsSocialResponse { Friends = friends }));

            VlbsClanSnapshot clan = new VlbsClanSnapshot
            {
                Members = new VlbsClanMember[VlbsConstants.MaxSocialEntries + 1]
            };
            Assert.Throws<VlbsProtocolException>(() => VlbsSocialMessages.EncodeResponse(
                new VlbsSocialResponse { Clan = clan }));

            VlbsClanSnapshot invites = new VlbsClanSnapshot
            {
                Invites = new VlbsClanInvite[VlbsConstants.MaxSocialEntries + 1]
            };
            Assert.Throws<VlbsProtocolException>(() => VlbsSocialMessages.EncodeResponse(
                new VlbsSocialResponse { Clan = invites }));

            VlbsChatMessage[] history = new VlbsChatMessage[VlbsConstants.MaxChatHistory + 1];
            Assert.Throws<VlbsProtocolException>(() => VlbsSocialMessages.EncodeResponse(
                new VlbsSocialResponse { ChatHistory = history }));
        }

        [Fact]
        public void ClanSnapshotWith50LongMessages_FitsIntoPayloadLimit()
        {
            VlbsClanSnapshot clan = BuildClan();
            VlbsClanMember[] members = new VlbsClanMember[20];
            for (int i = 0; i < members.Length; i++)
            {
                members[i] = new VlbsClanMember
                {
                    AccountId = i + 1, Name = "Игрок-" + i, Level = i + 1,
                    Online = i % 2 == 0, LastSeenAt = 1700000000000L + i
                };
            }
            clan.Members = members;
            VlbsClanInvite[] invites = new VlbsClanInvite[20];
            for (int i = 0; i < invites.Length; i++)
            {
                invites[i] = new VlbsClanInvite
                {
                    ClanId = 9, Tag = "CLAN", Name = "Клан", InvitedBy = i + 1,
                    InviterName = "Лидер", ExpiresAt = 1700000000000L + i
                };
            }
            clan.Invites = invites;

            VlbsChatMessage[] history = new VlbsChatMessage[50];
            string longText = new string('я', 200);
            for (int i = 0; i < history.Length; i++)
            {
                history[i] = new VlbsChatMessage
                {
                    Id = i + 1, AccountId = i + 1, Name = new string('И', 32),
                    Text = longText, SentAt = 1700000000000L + i
                };
            }

            VlbsSocialResponse response = new VlbsSocialResponse
            {
                RequestId = 10, Action = (byte)VlbsSocialAction.GetClan, Ok = true,
                Clan = clan, ChatHistory = history
            };
            byte[] datagram = VlbsMessageCodec.EncodeDatagram(VlbsPacketType.SocialResponse, response);
            VlbsPacket packet = VlbsPacketCodec.Decode(datagram);
            Assert.True(packet.Payload.Length < VlbsConstants.MaxPayloadLength);
            VlbsSocialResponse decoded = (VlbsSocialResponse)VlbsMessageCodec.DecodePayload(packet.Type, packet.Payload);
            Assert.Equal(JsonSerializer.Serialize(response), JsonSerializer.Serialize(decoded));
        }

        [Fact]
        public void SocialMessages_RejectTrailingBytesAndTruncation()
        {
            AssertRejectsTrailingAndTruncated(VlbsPacketType.SocialRequest, new VlbsSocialRequest
            {
                RequestId = 7, Action = (byte)VlbsSocialAction.GetClan, Text = "текст"
            });
            AssertRejectsTrailingAndTruncated(VlbsPacketType.SocialResponse, new VlbsSocialResponse
            {
                RequestId = 8, Action = (byte)VlbsSocialAction.GetSocial, Ok = true,
                Friends = BuildFriends(), Clan = BuildClan()
            });
            AssertRejectsTrailingAndTruncated(VlbsPacketType.SocialSync, BuildClanChatSync());
        }

        private static void Roundtrip(VlbsPacketType type, object message)
        {
            byte[] datagram = VlbsMessageCodec.EncodeDatagram(type, message, 55, 3);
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

        private static void AssertResponseReadRejected(Action<VlbsWriter> writeSections)
        {
            VlbsWriter writer = new VlbsWriter();
            writer.WriteUInt64(1);
            writer.WriteByte((byte)VlbsSocialAction.GetClan);
            writer.WriteBool(true);
            writer.WriteByte((byte)VlbsErrorCode.None);
            writeSections(writer);
            byte[] payload = writer.ToArray();
            Assert.Throws<VlbsProtocolException>(() => VlbsSocialMessages.ParseResponse(payload));
        }

        private static void WriteClanPrefix(VlbsWriter writer)
        {
            writer.WriteBool(true);
            writer.WriteInt32(9);
            writer.WriteString("CLAN");
            writer.WriteString("Клан");
            writer.WriteInt32(1);
        }

        private static VlbsFriendsSnapshot BuildFriends()
        {
            return new VlbsFriendsSnapshot
            {
                Friends = new[]
                {
                    new VlbsFriendEntry
                    {
                        AccountId = 2, Name = "Друг", Level = 10, Online = true,
                        Playing = true, LastSeenAt = 1700000000000L
                    },
                    new VlbsFriendEntry
                    {
                        AccountId = 3, Name = "Offline", Level = 1, Online = false,
                        Playing = false, LastSeenAt = 0
                    }
                },
                Incoming = new[] { new VlbsFriendRequestEntry { AccountId = 4, Name = "In", CreatedAt = 111 } },
                Outgoing = new[] { new VlbsFriendRequestEntry { AccountId = 5, Name = "Out", CreatedAt = 222 } },
                Revision = 7
            };
        }

        private static VlbsClanSnapshot BuildClan()
        {
            return new VlbsClanSnapshot
            {
                InClan = true, ClanId = 9, Tag = "VLAL", Name = "Клан Влала", LeaderId = 1,
                Members = new[]
                {
                    new VlbsClanMember { AccountId = 1, Name = "Лидер", Level = 30, Online = true, LastSeenAt = 1700000000000L },
                    new VlbsClanMember { AccountId = 2, Name = "Участник", Level = 5, Online = false, LastSeenAt = 1699999999999L }
                },
                Invites = new[]
                {
                    new VlbsClanInvite
                    {
                        ClanId = 9, Tag = "VLAL", Name = "Клан Влала", InvitedBy = 1,
                        InviterName = "Лидер", ExpiresAt = 1700003600000L
                    }
                },
                Revision = 11
            };
        }

        private static VlbsPlayerInfo BuildPlayerInfo()
        {
            return new VlbsPlayerInfo
            {
                AccountId = 2, Name = "Друг", Level = 10, Xp = 900, Kills = 34, Deaths = 5,
                Headshots = 7, PlaySeconds = 3600, LastSeenAt = 1700000000000L, Online = true
            };
        }

        private static VlbsChatMessage BuildMessage(long id)
        {
            return new VlbsChatMessage
            {
                Id = id, AccountId = 2, Name = "Друг", Text = "Привет, клан!", SentAt = 1700000000000L + id
            };
        }

        private static VlbsSocialSync BuildFriendsSync()
        {
            return new VlbsSocialSync
            {
                SyncId = 101, Event = (byte)VlbsSocialEvent.FriendsChanged, AccountId = 2,
                Friends = BuildFriends()
            };
        }

        private static VlbsSocialSync BuildPresenceSync()
        {
            return new VlbsSocialSync
            {
                SyncId = 102, Event = (byte)VlbsSocialEvent.FriendPresence, AccountId = 2,
                Online = true, Playing = true, LastSeenAt = 1700000000000L
            };
        }

        private static VlbsSocialSync BuildClanSync()
        {
            return new VlbsSocialSync
            {
                SyncId = 103, Event = (byte)VlbsSocialEvent.ClanChanged, AccountId = 1, Clan = BuildClan()
            };
        }

        private static VlbsSocialSync BuildInviteSync()
        {
            return new VlbsSocialSync
            {
                SyncId = 104, Event = (byte)VlbsSocialEvent.ClanInviteNew, AccountId = 1,
                Invite = new VlbsClanInvite
                {
                    ClanId = 9, Tag = "VLAL", Name = "Клан Влала", InvitedBy = 1,
                    InviterName = "Лидер", ExpiresAt = 1700003600000L
                }
            };
        }

        private static VlbsSocialSync BuildClanChatSync()
        {
            return new VlbsSocialSync
            {
                SyncId = 105, Event = (byte)VlbsSocialEvent.ClanChatMessage, AccountId = 2,
                Chat = BuildMessage(20)
            };
        }

        private static VlbsSocialSync BuildNameSync()
        {
            return new VlbsSocialSync
            {
                SyncId = 106, Event = (byte)VlbsSocialEvent.PlayerNameChanged, AccountId = 2,
                Name = "Новое имя"
            };
        }
    }
}
