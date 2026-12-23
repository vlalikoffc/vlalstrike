namespace Vlbs.Protocol
{
    public static class VlbsSocialMessages
    {
        public static byte[] EncodeRequest(VlbsSocialRequest message)
        {
            VlbsWriter writer = new VlbsWriter();
            writer.WriteUInt64(message.RequestId);
            writer.WriteByte(message.Action);
            writer.WriteInt32(message.TargetId);
            writer.WriteInt32(message.Value);
            writer.WriteUInt64(message.ClientMessageId);
            writer.WriteInt64(message.Cursor);
            writer.WriteString(message.Text ?? string.Empty);
            writer.WriteString(message.Extra ?? string.Empty);
            return writer.ToArray();
        }

        public static VlbsSocialRequest ParseRequest(byte[] payload)
        {
            VlbsReader reader = new VlbsReader(payload);
            VlbsSocialRequest message = new VlbsSocialRequest();
            message.RequestId = reader.ReadUInt64();
            message.Action = reader.ReadByte();
            message.TargetId = reader.ReadInt32();
            message.Value = reader.ReadInt32();
            message.ClientMessageId = reader.ReadUInt64();
            message.Cursor = reader.ReadInt64();
            message.Text = reader.ReadString();
            message.Extra = reader.ReadString();
            reader.EnsureEnded();
            return message;
        }

        public static byte[] EncodeResponse(VlbsSocialResponse message)
        {
            VlbsWriter writer = new VlbsWriter();
            writer.WriteUInt64(message.RequestId);
            writer.WriteByte(message.Action);
            writer.WriteBool(message.Ok);
            writer.WriteByte((byte)message.Error);
            writer.WriteBool(message.Friends != null);
            if (message.Friends != null)
            {
                WriteFriendsSnapshot(writer, message.Friends);
            }
            writer.WriteBool(message.Clan != null);
            if (message.Clan != null)
            {
                WriteClanSnapshot(writer, message.Clan);
            }
            writer.WriteBool(message.PlayerInfo != null);
            if (message.PlayerInfo != null)
            {
                WritePlayerInfo(writer, message.PlayerInfo);
            }
            writer.WriteBool(message.Message != null);
            if (message.Message != null)
            {
                VlbsChatMessages.WriteMessage(writer, message.Message);
            }
            writer.WriteBool(message.ChatHistory != null);
            if (message.ChatHistory != null)
            {
                VlbsCodecIO.WriteCount(writer, message.ChatHistory.Length, VlbsConstants.MaxChatHistory, "chat history");
                for (int i = 0; i < message.ChatHistory.Length; i++)
                {
                    VlbsChatMessages.WriteMessage(writer, message.ChatHistory[i]);
                }
            }
            return writer.ToArray();
        }

        public static VlbsSocialResponse ParseResponse(byte[] payload)
        {
            VlbsReader reader = new VlbsReader(payload);
            VlbsSocialResponse message = new VlbsSocialResponse();
            message.RequestId = reader.ReadUInt64();
            message.Action = reader.ReadByte();
            message.Ok = reader.ReadBool();
            message.Error = (VlbsErrorCode)reader.ReadByte();
            if (reader.ReadBool())
            {
                message.Friends = ReadFriendsSnapshot(reader);
            }
            if (reader.ReadBool())
            {
                message.Clan = ReadClanSnapshot(reader);
            }
            if (reader.ReadBool())
            {
                message.PlayerInfo = ReadPlayerInfo(reader);
            }
            if (reader.ReadBool())
            {
                message.Message = VlbsChatMessages.ReadMessage(reader);
            }
            if (reader.ReadBool())
            {
                message.ChatHistory = ReadChatHistory(reader);
            }
            reader.EnsureEnded();
            return message;
        }

        public static byte[] EncodeSync(VlbsSocialSync message)
        {
            VlbsWriter writer = new VlbsWriter();
            writer.WriteUInt64(message.SyncId);
            writer.WriteByte(message.Event);
            writer.WriteInt32(message.AccountId);
            writer.WriteBool(message.Online);
            writer.WriteBool(message.Playing);
            writer.WriteInt64(message.LastSeenAt);
            writer.WriteString(message.Name ?? string.Empty);
            writer.WriteBool(message.Friends != null);
            if (message.Friends != null)
            {
                WriteFriendsSnapshot(writer, message.Friends);
            }
            writer.WriteBool(message.Clan != null);
            if (message.Clan != null)
            {
                WriteClanSnapshot(writer, message.Clan);
            }
            writer.WriteBool(message.Invite != null);
            if (message.Invite != null)
            {
                WriteClanInvite(writer, message.Invite);
            }
            writer.WriteBool(message.Chat != null);
            if (message.Chat != null)
            {
                VlbsChatMessages.WriteMessage(writer, message.Chat);
            }
            return writer.ToArray();
        }

        public static VlbsSocialSync ParseSync(byte[] payload)
        {
            VlbsReader reader = new VlbsReader(payload);
            VlbsSocialSync message = new VlbsSocialSync();
            message.SyncId = reader.ReadUInt64();
            message.Event = reader.ReadByte();
            message.AccountId = reader.ReadInt32();
            message.Online = reader.ReadBool();
            message.Playing = reader.ReadBool();
            message.LastSeenAt = reader.ReadInt64();
            message.Name = reader.ReadString();
            if (reader.ReadBool())
            {
                message.Friends = ReadFriendsSnapshot(reader);
            }
            if (reader.ReadBool())
            {
                message.Clan = ReadClanSnapshot(reader);
            }
            if (reader.ReadBool())
            {
                message.Invite = ReadClanInvite(reader);
            }
            if (reader.ReadBool())
            {
                message.Chat = VlbsChatMessages.ReadMessage(reader);
            }
            reader.EnsureEnded();
            return message;
        }

        private static void WriteFriendsSnapshot(VlbsWriter writer, VlbsFriendsSnapshot snapshot)
        {
            VlbsFriendEntry[] friends = snapshot.Friends ?? new VlbsFriendEntry[0];
            VlbsCodecIO.WriteCount(writer, friends.Length, VlbsConstants.MaxSocialEntries, "friends");
            for (int i = 0; i < friends.Length; i++)
            {
                WriteFriendEntry(writer, friends[i] ?? new VlbsFriendEntry());
            }
            WriteRequestEntries(writer, snapshot.Incoming, "incoming requests");
            WriteRequestEntries(writer, snapshot.Outgoing, "outgoing requests");
            writer.WriteUInt64(snapshot.Revision);
        }

        private static VlbsFriendsSnapshot ReadFriendsSnapshot(VlbsReader reader)
        {
            VlbsFriendsSnapshot snapshot = new VlbsFriendsSnapshot();
            int count = VlbsCodecIO.ReadCount(reader, VlbsConstants.MaxSocialEntries, "friends");
            VlbsFriendEntry[] friends = new VlbsFriendEntry[count];
            for (int i = 0; i < count; i++)
            {
                friends[i] = ReadFriendEntry(reader);
            }
            snapshot.Friends = friends;
            snapshot.Incoming = ReadRequestEntries(reader, "incoming requests");
            snapshot.Outgoing = ReadRequestEntries(reader, "outgoing requests");
            snapshot.Revision = reader.ReadUInt64();
            return snapshot;
        }

        private static void WriteFriendEntry(VlbsWriter writer, VlbsFriendEntry entry)
        {
            writer.WriteInt32(entry.AccountId);
            writer.WriteString(entry.Name ?? string.Empty);
            writer.WriteInt32(entry.Level);
            writer.WriteBool(entry.Online);
            writer.WriteBool(entry.Playing);
            writer.WriteInt64(entry.LastSeenAt);
        }

        private static VlbsFriendEntry ReadFriendEntry(VlbsReader reader)
        {
            VlbsFriendEntry entry = new VlbsFriendEntry();
            entry.AccountId = reader.ReadInt32();
            entry.Name = reader.ReadString();
            entry.Level = reader.ReadInt32();
            entry.Online = reader.ReadBool();
            entry.Playing = reader.ReadBool();
            entry.LastSeenAt = reader.ReadInt64();
            return entry;
        }

        private static void WriteRequestEntries(VlbsWriter writer, VlbsFriendRequestEntry[] entries, string field)
        {
            entries = entries ?? new VlbsFriendRequestEntry[0];
            VlbsCodecIO.WriteCount(writer, entries.Length, VlbsConstants.MaxSocialEntries, field);
            for (int i = 0; i < entries.Length; i++)
            {
                VlbsFriendRequestEntry entry = entries[i] ?? new VlbsFriendRequestEntry();
                writer.WriteInt32(entry.AccountId);
                writer.WriteString(entry.Name ?? string.Empty);
                writer.WriteInt64(entry.CreatedAt);
            }
        }

        private static VlbsFriendRequestEntry[] ReadRequestEntries(VlbsReader reader, string field)
        {
            int count = VlbsCodecIO.ReadCount(reader, VlbsConstants.MaxSocialEntries, field);
            VlbsFriendRequestEntry[] entries = new VlbsFriendRequestEntry[count];
            for (int i = 0; i < count; i++)
            {
                VlbsFriendRequestEntry entry = new VlbsFriendRequestEntry();
                entry.AccountId = reader.ReadInt32();
                entry.Name = reader.ReadString();
                entry.CreatedAt = reader.ReadInt64();
                entries[i] = entry;
            }
            return entries;
        }

        private static void WritePlayerInfo(VlbsWriter writer, VlbsPlayerInfo info)
        {
            writer.WriteInt32(info.AccountId);
            writer.WriteString(info.Name ?? string.Empty);
            writer.WriteInt32(info.Level);
            writer.WriteInt32(info.Xp);
            writer.WriteInt32(info.Kills);
            writer.WriteInt32(info.Deaths);
            writer.WriteInt32(info.Headshots);
            writer.WriteInt64(info.PlaySeconds);
            writer.WriteInt64(info.LastSeenAt);
            writer.WriteBool(info.Online);
        }

        private static VlbsPlayerInfo ReadPlayerInfo(VlbsReader reader)
        {
            VlbsPlayerInfo info = new VlbsPlayerInfo();
            info.AccountId = reader.ReadInt32();
            info.Name = reader.ReadString();
            info.Level = reader.ReadInt32();
            info.Xp = reader.ReadInt32();
            info.Kills = reader.ReadInt32();
            info.Deaths = reader.ReadInt32();
            info.Headshots = reader.ReadInt32();
            info.PlaySeconds = reader.ReadInt64();
            info.LastSeenAt = reader.ReadInt64();
            info.Online = reader.ReadBool();
            return info;
        }

        private static void WriteClanSnapshot(VlbsWriter writer, VlbsClanSnapshot snapshot)
        {
            writer.WriteBool(snapshot.InClan);
            writer.WriteInt32(snapshot.ClanId);
            writer.WriteString(snapshot.Tag ?? string.Empty);
            writer.WriteString(snapshot.Name ?? string.Empty);
            writer.WriteInt32(snapshot.LeaderId);
            WriteClanMembers(writer, snapshot.Members);
            WriteClanInvites(writer, snapshot.Invites);
            writer.WriteUInt64(snapshot.Revision);
        }

        private static VlbsClanSnapshot ReadClanSnapshot(VlbsReader reader)
        {
            VlbsClanSnapshot snapshot = new VlbsClanSnapshot();
            snapshot.InClan = reader.ReadBool();
            snapshot.ClanId = reader.ReadInt32();
            snapshot.Tag = reader.ReadString();
            snapshot.Name = reader.ReadString();
            snapshot.LeaderId = reader.ReadInt32();
            snapshot.Members = ReadClanMembers(reader);
            snapshot.Invites = ReadClanInvites(reader);
            snapshot.Revision = reader.ReadUInt64();
            return snapshot;
        }

        private static void WriteClanMembers(VlbsWriter writer, VlbsClanMember[] members)
        {
            members = members ?? new VlbsClanMember[0];
            VlbsCodecIO.WriteCount(writer, members.Length, VlbsConstants.MaxSocialEntries, "clan members");
            for (int i = 0; i < members.Length; i++)
            {
                VlbsClanMember member = members[i] ?? new VlbsClanMember();
                writer.WriteInt32(member.AccountId);
                writer.WriteString(member.Name ?? string.Empty);
                writer.WriteInt32(member.Level);
                writer.WriteBool(member.Online);
                writer.WriteInt64(member.LastSeenAt);
            }
        }

        private static VlbsClanMember[] ReadClanMembers(VlbsReader reader)
        {
            int count = VlbsCodecIO.ReadCount(reader, VlbsConstants.MaxSocialEntries, "clan members");
            VlbsClanMember[] members = new VlbsClanMember[count];
            for (int i = 0; i < count; i++)
            {
                VlbsClanMember member = new VlbsClanMember();
                member.AccountId = reader.ReadInt32();
                member.Name = reader.ReadString();
                member.Level = reader.ReadInt32();
                member.Online = reader.ReadBool();
                member.LastSeenAt = reader.ReadInt64();
                members[i] = member;
            }
            return members;
        }

        private static void WriteClanInvites(VlbsWriter writer, VlbsClanInvite[] invites)
        {
            invites = invites ?? new VlbsClanInvite[0];
            VlbsCodecIO.WriteCount(writer, invites.Length, VlbsConstants.MaxSocialEntries, "clan invites");
            for (int i = 0; i < invites.Length; i++)
            {
                WriteClanInvite(writer, invites[i] ?? new VlbsClanInvite());
            }
        }

        private static VlbsClanInvite[] ReadClanInvites(VlbsReader reader)
        {
            int count = VlbsCodecIO.ReadCount(reader, VlbsConstants.MaxSocialEntries, "clan invites");
            VlbsClanInvite[] invites = new VlbsClanInvite[count];
            for (int i = 0; i < count; i++)
            {
                invites[i] = ReadClanInvite(reader);
            }
            return invites;
        }

        private static void WriteClanInvite(VlbsWriter writer, VlbsClanInvite invite)
        {
            writer.WriteInt32(invite.ClanId);
            writer.WriteString(invite.Tag ?? string.Empty);
            writer.WriteString(invite.Name ?? string.Empty);
            writer.WriteInt32(invite.InvitedBy);
            writer.WriteString(invite.InviterName ?? string.Empty);
            writer.WriteInt64(invite.ExpiresAt);
        }

        private static VlbsClanInvite ReadClanInvite(VlbsReader reader)
        {
            VlbsClanInvite invite = new VlbsClanInvite();
            invite.ClanId = reader.ReadInt32();
            invite.Tag = reader.ReadString();
            invite.Name = reader.ReadString();
            invite.InvitedBy = reader.ReadInt32();
            invite.InviterName = reader.ReadString();
            invite.ExpiresAt = reader.ReadInt64();
            return invite;
        }

        private static VlbsChatMessage[] ReadChatHistory(VlbsReader reader)
        {
            int count = VlbsCodecIO.ReadCount(reader, VlbsConstants.MaxChatHistory, "chat history");
            VlbsChatMessage[] messages = new VlbsChatMessage[count];
            for (int i = 0; i < count; i++)
            {
                messages[i] = VlbsChatMessages.ReadMessage(reader);
            }
            return messages;
        }
    }
}
