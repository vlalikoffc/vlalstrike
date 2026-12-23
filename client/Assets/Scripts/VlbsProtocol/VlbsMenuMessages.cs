namespace Vlbs.Protocol
{
    public static class VlbsMenuMessages
    {
        public static byte[] EncodeRequest(VlbsMenuRequest message)
        {
            VlbsWriter writer = new VlbsWriter();
            writer.WriteUInt64(message.RequestId);
            writer.WriteByte(message.Action);
            writer.WriteInt32(message.ItemId);
            writer.WriteInt32(message.SubItemId);
            writer.WriteInt32(message.Slot);
            writer.WriteInt32(message.Extra);
            writer.WriteByte(message.Kind);
            writer.WriteString(message.Text ?? string.Empty);
            return writer.ToArray();
        }

        public static VlbsMenuRequest ParseRequest(byte[] payload)
        {
            VlbsReader reader = new VlbsReader(payload);
            VlbsMenuRequest message = new VlbsMenuRequest();
            message.RequestId = reader.ReadUInt64();
            byte action = reader.ReadByte();
            if (!VlbsMenuActions.IsKnown(action))
            {
                throw new VlbsProtocolException("Unknown menu action", VlbsErrorCode.UnknownAction);
            }
            message.Action = action;
            message.ItemId = reader.ReadInt32();
            message.SubItemId = reader.ReadInt32();
            message.Slot = reader.ReadInt32();
            message.Extra = reader.ReadInt32();
            message.Kind = reader.ReadByte();
            message.Text = reader.ReadString();
            reader.EnsureEnded();
            return message;
        }

        public static byte[] EncodeResponse(VlbsMenuResponse message)
        {
            VlbsWriter writer = new VlbsWriter();
            writer.WriteUInt64(message.RequestId);
            writer.WriteByte(message.Action);
            writer.WriteBool(message.Ok);
            writer.WriteByte((byte)message.ErrorCode);
            WriteOutcome(writer, message.Outcome ?? new VlbsMenuOutcome());
            VlbsProfileCodec.Write(writer, message.Profile);
            return writer.ToArray();
        }

        public static VlbsMenuResponse ParseResponse(byte[] payload)
        {
            VlbsReader reader = new VlbsReader(payload);
            VlbsMenuResponse message = new VlbsMenuResponse();
            message.RequestId = reader.ReadUInt64();
            message.Action = reader.ReadByte();
            message.Ok = reader.ReadBool();
            message.ErrorCode = (VlbsErrorCode)reader.ReadByte();
            message.Outcome = ReadOutcome(reader);
            message.Profile = VlbsProfileCodec.Read(reader);
            reader.EnsureEnded();
            return message;
        }

        public static byte[] EncodeProfileSync(VlbsProfileSync message)
        {
            VlbsWriter writer = new VlbsWriter();
            writer.WriteUInt64(message.Revision);
            VlbsProfileCodec.Write(writer, message.Profile);
            return writer.ToArray();
        }

        public static VlbsProfileSync ParseProfileSync(byte[] payload)
        {
            VlbsReader reader = new VlbsReader(payload);
            VlbsProfileSync message = new VlbsProfileSync();
            message.Revision = reader.ReadUInt64();
            message.Profile = VlbsProfileCodec.Read(reader);
            reader.EnsureEnded();
            return message;
        }

        private static void WriteOutcome(VlbsWriter writer, VlbsMenuOutcome outcome)
        {
            writer.WriteByte(outcome.PrizeKind);
            writer.WriteInt32(outcome.WeaponId);
            writer.WriteInt32(outcome.SkinId);
            writer.WriteInt32(outcome.StickerId);
            writer.WriteBool(outcome.Firestat);
            writer.WriteInt32(outcome.GoldDelta);
            writer.WriteInt32(outcome.MoneyDelta);
        }

        private static VlbsMenuOutcome ReadOutcome(VlbsReader reader)
        {
            VlbsMenuOutcome outcome = new VlbsMenuOutcome();
            outcome.PrizeKind = reader.ReadByte();
            outcome.WeaponId = reader.ReadInt32();
            outcome.SkinId = reader.ReadInt32();
            outcome.StickerId = reader.ReadInt32();
            outcome.Firestat = reader.ReadBool();
            outcome.GoldDelta = reader.ReadInt32();
            outcome.MoneyDelta = reader.ReadInt32();
            return outcome;
        }
    }
}
