namespace Vlbs.Protocol
{
    public static class VlbsRoomMessages
    {
        private const int MaxCustomModes = 32;

        public static byte[] EncodeRequest(VlbsRoomRequest message)
        {
            VlbsWriter writer = new VlbsWriter();
            writer.WriteUInt64(message.RequestId);
            writer.WriteByte(message.Action);
            writer.WriteInt32(message.RoomId);
            WriteLimitedString(writer, message.RoomName, VlbsConstants.MaxRoomNameLength, "room name");
            writer.WriteInt32(message.TargetAccountId);
            writer.WriteBool(message.Open);
            WriteLimitedString(writer, message.Password, VlbsConstants.MaxRoomPasswordLength, "password");
            writer.WriteBool(message.Filter != null);
            if (message.Filter != null)
            {
                WriteFilter(writer, message.Filter);
            }
            writer.WriteBool(message.Settings != null);
            if (message.Settings != null)
            {
                WriteSettings(writer, message.Settings);
            }
            return writer.ToArray();
        }

        public static VlbsRoomRequest ParseRequest(byte[] payload)
        {
            VlbsReader reader = new VlbsReader(payload);
            VlbsRoomRequest message = new VlbsRoomRequest();
            message.RequestId = reader.ReadUInt64();
            byte action = reader.ReadByte();
            if (!VlbsRoomActions.IsKnown(action))
            {
                throw new VlbsProtocolException("Unknown room action", VlbsErrorCode.UnknownAction);
            }
            message.Action = action;
            message.RoomId = reader.ReadInt32();
            message.RoomName = ReadLimitedString(reader, VlbsConstants.MaxRoomNameLength, "room name");
            message.TargetAccountId = reader.ReadInt32();
            message.Open = reader.ReadBool();
            message.Password = ReadLimitedString(reader, VlbsConstants.MaxRoomPasswordLength, "password");
            if (reader.ReadBool())
            {
                message.Filter = ReadFilter(reader);
            }
            if (reader.ReadBool())
            {
                message.Settings = ReadSettings(reader);
            }
            reader.EnsureEnded();
            return message;
        }

        public static byte[] EncodeResponse(VlbsRoomResponse message)
        {
            VlbsWriter writer = new VlbsWriter();
            writer.WriteUInt64(message.RequestId);
            writer.WriteByte(message.Action);
            writer.WriteBool(message.Ok);
            writer.WriteByte((byte)message.ErrorCode);
            writer.WriteUInt32(message.AvailableModeMask);
            writer.WriteBool(message.SuggestCreate);
            writer.WriteBool(message.Room != null);
            if (message.Room != null)
            {
                WriteDetail(writer, message.Room);
            }
            VlbsRoomSummary[] rooms = message.Rooms ?? new VlbsRoomSummary[0];
            VlbsCodecIO.WriteCount(writer, rooms.Length, VlbsConstants.MaxRoomList, "rooms");
            for (int i = 0; i < rooms.Length; i++)
            {
                WriteSummary(writer, rooms[i] ?? new VlbsRoomSummary());
            }
            return writer.ToArray();
        }

        public static VlbsRoomResponse ParseResponse(byte[] payload)
        {
            VlbsReader reader = new VlbsReader(payload);
            VlbsRoomResponse message = new VlbsRoomResponse();
            message.RequestId = reader.ReadUInt64();
            message.Action = reader.ReadByte();
            message.Ok = reader.ReadBool();
            message.ErrorCode = (VlbsErrorCode)reader.ReadByte();
            message.AvailableModeMask = reader.ReadUInt32();
            message.SuggestCreate = reader.ReadBool();
            if (reader.ReadBool())
            {
                message.Room = ReadDetail(reader);
            }
            int count = VlbsCodecIO.ReadCount(reader, VlbsConstants.MaxRoomList, "rooms");
            VlbsRoomSummary[] rooms = new VlbsRoomSummary[count];
            for (int i = 0; i < count; i++)
            {
                rooms[i] = ReadSummary(reader);
            }
            message.Rooms = rooms;
            reader.EnsureEnded();
            return message;
        }

        public static byte[] EncodeSync(VlbsRoomSync message)
        {
            VlbsWriter writer = new VlbsWriter();
            writer.WriteInt32(message.RoomId);
            writer.WriteUInt64(message.Revision);
            writer.WriteByte(message.Event);
            writer.WriteBool(message.Room != null);
            if (message.Room != null)
            {
                WriteDetail(writer, message.Room);
            }
            return writer.ToArray();
        }

        public static VlbsRoomSync ParseSync(byte[] payload)
        {
            VlbsReader reader = new VlbsReader(payload);
            VlbsRoomSync message = new VlbsRoomSync();
            message.RoomId = reader.ReadInt32();
            message.Revision = reader.ReadUInt64();
            byte syncEvent = reader.ReadByte();
            if (syncEvent < (byte)VlbsRoomSyncEvent.Updated || syncEvent > (byte)VlbsRoomSyncEvent.Kicked)
            {
                throw new VlbsProtocolException("Unknown room sync event");
            }
            message.Event = syncEvent;
            if (reader.ReadBool())
            {
                message.Room = ReadDetail(reader);
            }
            reader.EnsureEnded();
            return message;
        }

        public static byte[] EncodeListPush(VlbsRoomListPush message)
        {
            VlbsWriter writer = new VlbsWriter();
            writer.WriteUInt64(message.Revision);
            writer.WriteByte(message.Change);
            writer.WriteInt32(message.RoomId);
            writer.WriteBool(message.Room != null);
            if (message.Room != null)
            {
                WriteSummary(writer, message.Room);
            }
            return writer.ToArray();
        }

        public static VlbsRoomListPush ParseListPush(byte[] payload)
        {
            VlbsReader reader = new VlbsReader(payload);
            VlbsRoomListPush message = new VlbsRoomListPush();
            message.Revision = reader.ReadUInt64();
            byte change = reader.ReadByte();
            if (change < (byte)VlbsRoomListChange.Upsert || change > (byte)VlbsRoomListChange.Remove)
            {
                throw new VlbsProtocolException("Unknown room list change");
            }
            message.Change = change;
            message.RoomId = reader.ReadInt32();
            if (reader.ReadBool())
            {
                message.Room = ReadSummary(reader);
            }
            reader.EnsureEnded();
            return message;
        }

        private static void WriteFilter(VlbsWriter writer, VlbsRoomFilter filter)
        {
            writer.WriteUInt32(filter.ModeMask);
            WriteLimitedString(writer, filter.Map, VlbsConstants.MaxMapNameLength, "map");
            writer.WriteByte(filter.MaxPlayers);
            writer.WriteByte(filter.MinPlayers);
            writer.WriteBool(filter.OpenOnly);
            writer.WriteBool(filter.NoPassword);
            writer.WriteBool(filter.JoinableOnly);
        }

        private static VlbsRoomFilter ReadFilter(VlbsReader reader)
        {
            VlbsRoomFilter filter = new VlbsRoomFilter();
            filter.ModeMask = reader.ReadUInt32();
            filter.Map = ReadLimitedString(reader, VlbsConstants.MaxMapNameLength, "map");
            filter.MaxPlayers = reader.ReadByte();
            filter.MinPlayers = reader.ReadByte();
            filter.OpenOnly = reader.ReadBool();
            filter.NoPassword = reader.ReadBool();
            filter.JoinableOnly = reader.ReadBool();
            return filter;
        }

        private static void WriteSettings(VlbsWriter writer, VlbsRoomSettings settings)
        {
            WriteLimitedString(writer, settings.Name, VlbsConstants.MaxRoomNameLength, "room name");
            writer.WriteByte(settings.Mode);
            WriteLimitedString(writer, settings.Map, VlbsConstants.MaxMapNameLength, "map");
            writer.WriteByte(settings.MaxPlayers);
            WriteLimitedString(writer, settings.Password, VlbsConstants.MaxRoomPasswordLength, "password");
            writer.WriteBool(settings.ClearPassword);
            writer.WriteBool(settings.Closed);
            writer.WriteInt32(settings.OnlyWeaponId);
            writer.WriteBool(settings.Bomb2);
            WriteLimitedString(writer, settings.PreviousMap, VlbsConstants.MaxMapNameLength, "previous map");
            WriteLimitedString(writer, settings.NextMap, VlbsConstants.MaxMapNameLength, "next map");
            writer.WriteBool(settings.Of);
            writer.WriteByte(settings.Ml);
            VlbsCodecIO.WriteIntArray(writer, settings.C1, MaxCustomModes, "custom modes");
            writer.WriteInt32(settings.C2);
            WriteLimitedString(writer, settings.C3, VlbsConstants.MaxStringBytes, "bundle url");
            writer.WriteByte(settings.Round);
        }

        private static VlbsRoomSettings ReadSettings(VlbsReader reader)
        {
            VlbsRoomSettings settings = new VlbsRoomSettings();
            settings.Name = ReadLimitedString(reader, VlbsConstants.MaxRoomNameLength, "room name");
            settings.Mode = reader.ReadByte();
            settings.Map = ReadLimitedString(reader, VlbsConstants.MaxMapNameLength, "map");
            settings.MaxPlayers = reader.ReadByte();
            settings.Password = ReadLimitedString(reader, VlbsConstants.MaxRoomPasswordLength, "password");
            settings.ClearPassword = reader.ReadBool();
            settings.Closed = reader.ReadBool();
            settings.OnlyWeaponId = reader.ReadInt32();
            settings.Bomb2 = reader.ReadBool();
            settings.PreviousMap = ReadLimitedString(
                reader, VlbsConstants.MaxMapNameLength, "previous map");
            settings.NextMap = ReadLimitedString(
                reader, VlbsConstants.MaxMapNameLength, "next map");
            settings.Of = reader.ReadBool();
            settings.Ml = reader.ReadByte();
            settings.C1 = VlbsCodecIO.ReadIntArray(reader, MaxCustomModes, "custom modes");
            settings.C2 = reader.ReadInt32();
            settings.C3 = ReadLimitedString(reader, VlbsConstants.MaxStringBytes, "bundle url");
            settings.Round = reader.ReadByte();
            return settings;
        }

        private static void WriteSummary(VlbsWriter writer, VlbsRoomSummary summary)
        {
            writer.WriteInt32(summary.RoomId);
            WriteLimitedString(writer, summary.Name, VlbsConstants.MaxRoomNameLength, "room name");
            writer.WriteByte(summary.Mode);
            WriteLimitedString(writer, summary.Map, VlbsConstants.MaxMapNameLength, "map");
            writer.WriteByte(summary.MaxPlayers);
            writer.WriteByte(summary.PlayerCount);
            writer.WriteByte(summary.OnlineCount);
            writer.WriteBool(summary.IsOpen);
            writer.WriteBool(summary.HasPassword);
            writer.WriteBool(summary.InMatch);
            writer.WriteBool(summary.Bomb2);
            writer.WriteInt32(summary.OnlyWeaponId);
            writer.WriteInt32(summary.MasterAccountId);
            writer.WriteUInt64(summary.Revision);
            WriteLimitedString(writer, summary.PreviousMap, VlbsConstants.MaxMapNameLength, "previous map");
            WriteLimitedString(writer, summary.NextMap, VlbsConstants.MaxMapNameLength, "next map");
            writer.WriteBool(summary.Of);
            writer.WriteByte(summary.Ml);
            VlbsCodecIO.WriteIntArray(writer, summary.C1, MaxCustomModes, "custom modes");
            writer.WriteInt32(summary.C2);
            WriteLimitedString(writer, summary.C3, VlbsConstants.MaxStringBytes, "bundle url");
            writer.WriteByte(summary.Round);
        }

        private static VlbsRoomSummary ReadSummary(VlbsReader reader)
        {
            VlbsRoomSummary summary = new VlbsRoomSummary();
            summary.RoomId = reader.ReadInt32();
            summary.Name = ReadLimitedString(reader, VlbsConstants.MaxRoomNameLength, "room name");
            summary.Mode = reader.ReadByte();
            summary.Map = ReadLimitedString(reader, VlbsConstants.MaxMapNameLength, "map");
            summary.MaxPlayers = reader.ReadByte();
            summary.PlayerCount = reader.ReadByte();
            summary.OnlineCount = reader.ReadByte();
            summary.IsOpen = reader.ReadBool();
            summary.HasPassword = reader.ReadBool();
            summary.InMatch = reader.ReadBool();
            summary.Bomb2 = reader.ReadBool();
            summary.OnlyWeaponId = reader.ReadInt32();
            summary.MasterAccountId = reader.ReadInt32();
            summary.Revision = reader.ReadUInt64();
            summary.PreviousMap = ReadLimitedString(
                reader, VlbsConstants.MaxMapNameLength, "previous map");
            summary.NextMap = ReadLimitedString(
                reader, VlbsConstants.MaxMapNameLength, "next map");
            summary.Of = reader.ReadBool();
            summary.Ml = reader.ReadByte();
            summary.C1 = VlbsCodecIO.ReadIntArray(reader, MaxCustomModes, "custom modes");
            summary.C2 = reader.ReadInt32();
            summary.C3 = ReadLimitedString(reader, VlbsConstants.MaxStringBytes, "bundle url");
            summary.Round = reader.ReadByte();
            return summary;
        }

        private static void WriteDetail(VlbsWriter writer, VlbsRoomDetail detail)
        {
            WriteSummary(writer, detail.Summary ?? new VlbsRoomSummary());
            VlbsRoomPlayer[] players = detail.Players ?? new VlbsRoomPlayer[0];
            VlbsCodecIO.WriteCount(
                writer, players.Length, VlbsConstants.MaxRoomPlayersInDetail, "room players");
            for (int i = 0; i < players.Length; i++)
            {
                WritePlayer(writer, players[i] ?? new VlbsRoomPlayer());
            }
        }

        private static VlbsRoomDetail ReadDetail(VlbsReader reader)
        {
            VlbsRoomDetail detail = new VlbsRoomDetail();
            detail.Summary = ReadSummary(reader);
            int count = VlbsCodecIO.ReadCount(
                reader, VlbsConstants.MaxRoomPlayersInDetail, "room players");
            VlbsRoomPlayer[] players = new VlbsRoomPlayer[count];
            for (int i = 0; i < count; i++)
            {
                players[i] = ReadPlayer(reader);
            }
            detail.Players = players;
            return detail;
        }

        private static void WritePlayer(VlbsWriter writer, VlbsRoomPlayer player)
        {
            writer.WriteInt32(player.AccountId);
            WriteLimitedString(writer, player.Name, VlbsConstants.MaxDisplayNameLength, "player name");
            writer.WriteBool(player.IsMaster);
            writer.WriteBool(player.Online);
        }

        private static VlbsRoomPlayer ReadPlayer(VlbsReader reader)
        {
            VlbsRoomPlayer player = new VlbsRoomPlayer();
            player.AccountId = reader.ReadInt32();
            player.Name = ReadLimitedString(
                reader, VlbsConstants.MaxDisplayNameLength, "player name");
            player.IsMaster = reader.ReadBool();
            player.Online = reader.ReadBool();
            return player;
        }

        private static void WriteLimitedString(VlbsWriter writer, string value, int maxLength, string field)
        {
            string text = value ?? string.Empty;
            if (text.Length > maxLength)
            {
                throw new VlbsProtocolException(field + " is too long");
            }
            writer.WriteString(text);
        }

        private static string ReadLimitedString(VlbsReader reader, int maxLength, string field)
        {
            string text = reader.ReadString();
            if (text.Length > maxLength)
            {
                throw new VlbsProtocolException(field + " is too long");
            }
            return text;
        }
    }
}
