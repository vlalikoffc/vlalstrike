namespace Vlbs.Protocol
{
    public static class VlbsRelayRouting
    {
        public const byte ChannelReliable = 0;
        public const byte ChannelUnordered = 1;
        public const byte ChannelEphemeral = 2;

        public static byte ChannelFor(byte eventCode)
        {
            // Только 201 (view-state) идёт ненадёжным каналом, остальные события — надёжным.
            return eventCode == 201 ? ChannelUnordered : ChannelReliable;
        }

        public static bool IsServerOnly(byte eventCode)
        {
            // Служебные события Photon: 226, 248, 253, 254, 255 приходят только от сервера.
            switch (eventCode)
            {
                case 226:
                case 248:
                case 253:
                case 254:
                case 255:
                    return true;
                default:
                    return false;
            }
        }
    }
}
