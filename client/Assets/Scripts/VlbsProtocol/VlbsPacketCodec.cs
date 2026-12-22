using System;

namespace Vlbs.Protocol
{
    public static class VlbsPacketCodec
    {
        private static readonly byte[] Magic = { 0x56, 0x4C, 0x42, 0x53 };

        public static byte[] Encode(VlbsPacket packet)
        {
            if (packet == null)
            {
                throw new ArgumentNullException(nameof(packet));
            }
            byte[] payload = packet.Payload ?? new byte[0];
            if (payload.Length > VlbsConstants.MaxPayloadLength)
            {
                throw new VlbsProtocolException("Payload is too large");
            }

            VlbsWriter writer = new VlbsWriter(VlbsConstants.HeaderSize + payload.Length);
            writer.WriteRaw(Magic);
            writer.WriteByte(VlbsConstants.ProtocolVersion);
            writer.WriteByte((byte)packet.Type);
            writer.WriteUInt16(packet.Flags);
            writer.WriteUInt64(packet.SessionId);
            writer.WriteUInt32(packet.Sequence);
            writer.WriteUInt16((ushort)payload.Length);
            writer.WriteRaw(payload);
            return writer.ToArray();
        }

        public static VlbsPacket Decode(byte[] data)
        {
            if (data == null || data.Length < VlbsConstants.HeaderSize)
            {
                throw new VlbsProtocolException("Packet is too short");
            }
            VlbsReader reader = new VlbsReader(data);
            for (int i = 0; i < Magic.Length; i++)
            {
                if (reader.ReadByte() != Magic[i])
                {
                    throw new VlbsProtocolException("Bad packet magic");
                }
            }
            byte version = reader.ReadByte();
            if (version != VlbsConstants.ProtocolVersion)
            {
                throw new VlbsProtocolException("Unsupported protocol version", VlbsErrorCode.BadVersion);
            }
            VlbsPacket packet = new VlbsPacket();
            packet.Type = (VlbsPacketType)reader.ReadByte();
            packet.Flags = reader.ReadUInt16();
            packet.SessionId = reader.ReadUInt64();
            packet.Sequence = reader.ReadUInt32();
            int payloadLength = reader.ReadUInt16();
            if (payloadLength != reader.Remaining)
            {
                throw new VlbsProtocolException("Payload length mismatch");
            }
            packet.Payload = new byte[payloadLength];
            for (int i = 0; i < payloadLength; i++)
            {
                packet.Payload[i] = reader.ReadByte();
            }
            return packet;
        }
    }
}
