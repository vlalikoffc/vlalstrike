using Vlbs.Protocol;

namespace Vlbs.Server.Net
{
    public sealed partial class VlbsServer
    {
        private void HandleIconRequest(ClientSession session, VlbsIconRequest request)
        {
            VlbsIconChunk chunk = _iconStore.ReadChunk(request.RequestId, request.Offset);
            Send(session, VlbsPacketType.IconChunk, chunk);
        }
    }
}
