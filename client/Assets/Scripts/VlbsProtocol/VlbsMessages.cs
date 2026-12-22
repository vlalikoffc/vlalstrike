namespace Vlbs.Protocol
{
    public static class VlbsMessages
    {
        public static byte[] EncodeDiscover(VlbsDiscover message)
        {
            VlbsWriter writer = new VlbsWriter();
            writer.WriteUInt64(message.Nonce);
            return writer.ToArray();
        }

        public static VlbsDiscover ParseDiscover(byte[] payload)
        {
            VlbsReader reader = new VlbsReader(payload);
            VlbsDiscover message = new VlbsDiscover { Nonce = reader.ReadUInt64() };
            reader.EnsureEnded();
            return message;
        }

        public static byte[] EncodeServerInfo(VlbsServerInfo message)
        {
            VlbsWriter writer = new VlbsWriter();
            writer.WriteUInt64(message.Nonce);
            writer.WriteUInt64(message.ServerId);
            writer.WriteString(message.ServerName);
            writer.WriteUInt16(message.ProtocolVersion);
            writer.WriteString(message.AppVersion);
            writer.WriteUInt16(message.Players);
            writer.WriteUInt16(message.MaxPlayers);
            writer.WriteUInt16(message.Rooms);
            writer.WriteUInt32(message.Features);
            writer.WriteInt64(message.Timestamp);
            return writer.ToArray();
        }

        public static VlbsServerInfo ParseServerInfo(byte[] payload)
        {
            VlbsReader reader = new VlbsReader(payload);
            VlbsServerInfo message = new VlbsServerInfo
            {
                Nonce = reader.ReadUInt64(),
                ServerId = reader.ReadUInt64(),
                ServerName = reader.ReadString(),
                ProtocolVersion = reader.ReadUInt16(),
                AppVersion = reader.ReadString(),
                Players = reader.ReadUInt16(),
                MaxPlayers = reader.ReadUInt16(),
                Rooms = reader.ReadUInt16(),
                Features = reader.ReadUInt32(),
                Timestamp = reader.ReadInt64()
            };
            reader.EnsureEnded();
            return message;
        }

        public static byte[] EncodeHello(VlbsHello message)
        {
            VlbsWriter writer = new VlbsWriter();
            writer.WriteUInt16(message.ClientVersion);
            writer.WriteString(message.ClientId);
            writer.WriteUInt64(message.Nonce);
            return writer.ToArray();
        }

        public static VlbsHello ParseHello(byte[] payload)
        {
            VlbsReader reader = new VlbsReader(payload);
            VlbsHello message = new VlbsHello
            {
                ClientVersion = reader.ReadUInt16(),
                ClientId = reader.ReadString(),
                Nonce = reader.ReadUInt64()
            };
            reader.EnsureEnded();
            return message;
        }

        public static byte[] EncodeWelcome(VlbsWelcome message)
        {
            VlbsWriter writer = new VlbsWriter();
            writer.WriteUInt64(message.SessionId);
            writer.WriteString(message.ServerName);
            writer.WriteInt64(message.ServerTime);
            writer.WriteUInt16(message.MaxPlayers);
            writer.WriteUInt16(message.HeartbeatMs);
            return writer.ToArray();
        }

        public static VlbsWelcome ParseWelcome(byte[] payload)
        {
            VlbsReader reader = new VlbsReader(payload);
            VlbsWelcome message = new VlbsWelcome
            {
                SessionId = reader.ReadUInt64(),
                ServerName = reader.ReadString(),
                ServerTime = reader.ReadInt64(),
                MaxPlayers = reader.ReadUInt16(),
                HeartbeatMs = reader.ReadUInt16()
            };
            reader.EnsureEnded();
            return message;
        }

        public static byte[] EncodeAuthRegister(VlbsAuthRegister message)
        {
            VlbsWriter writer = new VlbsWriter();
            writer.WriteString(message.Login);
            writer.WriteString(message.Password);
            writer.WriteString(message.DisplayName);
            return writer.ToArray();
        }

        public static VlbsAuthRegister ParseAuthRegister(byte[] payload)
        {
            VlbsReader reader = new VlbsReader(payload);
            VlbsAuthRegister message = new VlbsAuthRegister
            {
                Login = reader.ReadString(),
                Password = reader.ReadString(),
                DisplayName = reader.ReadString()
            };
            reader.EnsureEnded();
            return message;
        }

        public static byte[] EncodeAuthLogin(VlbsAuthLogin message)
        {
            VlbsWriter writer = new VlbsWriter();
            writer.WriteString(message.Login);
            writer.WriteString(message.Password);
            return writer.ToArray();
        }

        public static VlbsAuthLogin ParseAuthLogin(byte[] payload)
        {
            VlbsReader reader = new VlbsReader(payload);
            VlbsAuthLogin message = new VlbsAuthLogin
            {
                Login = reader.ReadString(),
                Password = reader.ReadString()
            };
            reader.EnsureEnded();
            return message;
        }

        public static byte[] EncodeAuthResume(VlbsAuthResume message)
        {
            VlbsWriter writer = new VlbsWriter();
            writer.WriteString(message.Token);
            return writer.ToArray();
        }

        public static VlbsAuthResume ParseAuthResume(byte[] payload)
        {
            VlbsReader reader = new VlbsReader(payload);
            VlbsAuthResume message = new VlbsAuthResume { Token = reader.ReadString() };
            reader.EnsureEnded();
            return message;
        }

        public static byte[] EncodeAuthResult(VlbsAuthResult message)
        {
            VlbsProfile profile = message.Profile ?? new VlbsProfile();
            VlbsWriter writer = new VlbsWriter();
            writer.WriteBool(message.Ok);
            writer.WriteByte((byte)message.ErrorCode);
            writer.WriteString(message.Token ?? string.Empty);
            writer.WriteInt64(profile.AccountId);
            writer.WriteString(profile.Login ?? string.Empty);
            writer.WriteString(profile.DisplayName ?? string.Empty);
            writer.WriteInt64(profile.Money);
            writer.WriteInt64(profile.Gold);
            writer.WriteInt64(profile.Xp);
            writer.WriteInt32(profile.Level);
            writer.WriteInt32(profile.Kills);
            writer.WriteInt32(profile.Deaths);
            writer.WriteInt32(profile.Headshots);
            writer.WriteInt64(profile.PlayTime);
            return writer.ToArray();
        }

        public static VlbsAuthResult ParseAuthResult(byte[] payload)
        {
            VlbsReader reader = new VlbsReader(payload);
            VlbsAuthResult message = new VlbsAuthResult
            {
                Ok = reader.ReadBool(),
                ErrorCode = (VlbsErrorCode)reader.ReadByte(),
                Token = reader.ReadString(),
                Profile = new VlbsProfile
                {
                    AccountId = reader.ReadInt64(),
                    Login = reader.ReadString(),
                    DisplayName = reader.ReadString(),
                    Money = reader.ReadInt64(),
                    Gold = reader.ReadInt64(),
                    Xp = reader.ReadInt64(),
                    Level = reader.ReadInt32(),
                    Kills = reader.ReadInt32(),
                    Deaths = reader.ReadInt32(),
                    Headshots = reader.ReadInt32(),
                    PlayTime = reader.ReadInt64()
                }
            };
            reader.EnsureEnded();
            return message;
        }

        public static byte[] EncodePing(VlbsPing message)
        {
            VlbsWriter writer = new VlbsWriter();
            writer.WriteUInt64(message.Nonce);
            return writer.ToArray();
        }

        public static VlbsPing ParsePing(byte[] payload)
        {
            VlbsReader reader = new VlbsReader(payload);
            VlbsPing message = new VlbsPing { Nonce = reader.ReadUInt64() };
            reader.EnsureEnded();
            return message;
        }

        public static byte[] EncodePong(VlbsPong message)
        {
            VlbsWriter writer = new VlbsWriter();
            writer.WriteUInt64(message.Nonce);
            writer.WriteInt64(message.ServerTime);
            return writer.ToArray();
        }

        public static VlbsPong ParsePong(byte[] payload)
        {
            VlbsReader reader = new VlbsReader(payload);
            VlbsPong message = new VlbsPong
            {
                Nonce = reader.ReadUInt64(),
                ServerTime = reader.ReadInt64()
            };
            reader.EnsureEnded();
            return message;
        }

        public static byte[] EncodeError(VlbsError message)
        {
            VlbsWriter writer = new VlbsWriter();
            writer.WriteByte((byte)message.Code);
            writer.WriteString(message.Message ?? string.Empty);
            return writer.ToArray();
        }

        public static VlbsError ParseError(byte[] payload)
        {
            VlbsReader reader = new VlbsReader(payload);
            VlbsError message = new VlbsError
            {
                Code = (VlbsErrorCode)reader.ReadByte(),
                Message = reader.ReadString()
            };
            reader.EnsureEnded();
            return message;
        }
    }
}
