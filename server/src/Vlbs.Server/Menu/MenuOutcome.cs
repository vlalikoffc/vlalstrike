using System.IO;
using System.Text;
using Vlbs.Protocol;

namespace Vlbs.Server.Menu
{
    public sealed class MenuOutcome
    {
        private const byte ReceiptVersion = 1;

        public bool Ok { get; set; }
        public VlbsErrorCode ErrorCode { get; set; }
        public byte PrizeKind { get; set; }
        public int WeaponId { get; set; }
        public int SkinId { get; set; }
        public int StickerId { get; set; }
        public bool Firestat { get; set; }
        public int GoldDelta { get; set; }
        public int MoneyDelta { get; set; }

        public byte[] ToBytes()
        {
            using MemoryStream stream = new MemoryStream();
            using (BinaryWriter writer = new BinaryWriter(stream, Encoding.UTF8, leaveOpen: true))
            {
                writer.Write(ReceiptVersion);
                writer.Write(Ok);
                writer.Write((byte)ErrorCode);
                writer.Write(PrizeKind);
                writer.Write(WeaponId);
                writer.Write(SkinId);
                writer.Write(StickerId);
                writer.Write(Firestat);
                writer.Write(GoldDelta);
                writer.Write(MoneyDelta);
            }
            return stream.ToArray();
        }

        public static MenuOutcome FromBytes(byte[] data)
        {
            if (data == null || data.Length == 0)
            {
                throw new InvalidDataException("Menu receipt is empty");
            }
            try
            {
                using MemoryStream stream = new MemoryStream(data);
                using BinaryReader reader = new BinaryReader(stream, Encoding.UTF8, leaveOpen: false);
                byte version = reader.ReadByte();
                if (version != ReceiptVersion)
                {
                    throw new InvalidDataException("Unsupported menu receipt version " + version);
                }
                return new MenuOutcome
                {
                    Ok = reader.ReadBoolean(),
                    ErrorCode = (VlbsErrorCode)reader.ReadByte(),
                    PrizeKind = reader.ReadByte(),
                    WeaponId = reader.ReadInt32(),
                    SkinId = reader.ReadInt32(),
                    StickerId = reader.ReadInt32(),
                    Firestat = reader.ReadBoolean(),
                    GoldDelta = reader.ReadInt32(),
                    MoneyDelta = reader.ReadInt32()
                };
            }
            catch (EndOfStreamException exception)
            {
                throw new InvalidDataException("Menu receipt is truncated", exception);
            }
        }
    }
}
