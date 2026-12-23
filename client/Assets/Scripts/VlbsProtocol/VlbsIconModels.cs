namespace Vlbs.Protocol
{
    public sealed class VlbsIconRequest
    {
        public ulong RequestId { get; set; }
        public int Offset { get; set; }
    }

    public sealed class VlbsIconChunk
    {
        public ulong RequestId { get; set; }
        public int Offset { get; set; }
        public int TotalSize { get; set; }
        public byte[] Data { get; set; } = new byte[0];
        public bool Last { get; set; }
    }
}
