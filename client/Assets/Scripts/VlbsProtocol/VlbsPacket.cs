namespace Vlbs.Protocol
{
    public sealed class VlbsPacket
    {
        public VlbsPacketType Type { get; set; }
        public ushort Flags { get; set; }
        public ulong SessionId { get; set; }
        public uint Sequence { get; set; }
        public byte[] Payload { get; set; }
    }
}
