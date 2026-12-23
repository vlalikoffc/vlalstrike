using System;
using System.IO;
using System.Text;
using Vlbs.Protocol;

namespace Vlbs.Server.Storage
{
    public sealed class FriendRow
    {
        public long AccountId { get; set; }
        public string Name { get; set; }
        public int Level { get; set; }
        public long LastSeenAt { get; set; }
    }

    public sealed class FriendRequestRow
    {
        public long AccountId { get; set; }
        public string Name { get; set; }
        public long CreatedAt { get; set; }
    }

    public sealed class ClanRow
    {
        public long Id { get; set; }
        public string Tag { get; set; }
        public string Name { get; set; }
        public long LeaderId { get; set; }
        public long CreatedAt { get; set; }
    }

    public sealed class ClanMemberRow
    {
        public long AccountId { get; set; }
        public string Name { get; set; }
        public int Level { get; set; }
        public long LastSeenAt { get; set; }
        public long JoinedAt { get; set; }
    }

    public sealed class ClanInviteRow
    {
        public long ClanId { get; set; }
        public string Tag { get; set; }
        public string Name { get; set; }
        public long AccountId { get; set; }
        public long InvitedBy { get; set; }
        public string InviterName { get; set; }
        public long CreatedAt { get; set; }
        public long ExpiresAt { get; set; }
    }

    public sealed class ClanMessageRow
    {
        public long Id { get; set; }
        public long ClanId { get; set; }
        public long AccountId { get; set; }
        public string Name { get; set; }
        public string Text { get; set; }
        public long CreatedAt { get; set; }
    }

    public sealed class ClanMessageInsert
    {
        public ClanMessageRow Row { get; set; }
        public bool Created { get; set; }
    }

    public sealed class SocialReceipt
    {
        private const byte ReceiptVersion = 1;

        public bool Ok { get; set; }
        public VlbsErrorCode Error { get; set; }
        public long TargetId { get; set; }
        public long MessageId { get; set; }
        public bool Flag { get; set; }

        public static SocialReceipt Success(long targetId = 0, long messageId = 0, bool flag = false)
        {
            return new SocialReceipt
            {
                Ok = true,
                Error = VlbsErrorCode.None,
                TargetId = targetId,
                MessageId = messageId,
                Flag = flag
            };
        }

        public static SocialReceipt Fail(VlbsErrorCode error)
        {
            return new SocialReceipt { Ok = false, Error = error };
        }

        public byte[] ToBytes()
        {
            using MemoryStream stream = new MemoryStream();
            using (BinaryWriter writer = new BinaryWriter(stream, Encoding.UTF8, leaveOpen: true))
            {
                writer.Write(ReceiptVersion);
                writer.Write(Ok);
                writer.Write((byte)Error);
                writer.Write(TargetId);
                writer.Write(MessageId);
                writer.Write(Flag);
            }
            return stream.ToArray();
        }

        public static SocialReceipt FromBytes(byte[] data)
        {
            if (data == null || data.Length == 0)
            {
                throw new InvalidDataException("Social receipt is empty");
            }
            try
            {
                using MemoryStream stream = new MemoryStream(data);
                using BinaryReader reader = new BinaryReader(stream, Encoding.UTF8, leaveOpen: false);
                byte version = reader.ReadByte();
                if (version != ReceiptVersion)
                {
                    throw new InvalidDataException("Unsupported social receipt version " + version);
                }
                return new SocialReceipt
                {
                    Ok = reader.ReadBoolean(),
                    Error = (VlbsErrorCode)reader.ReadByte(),
                    TargetId = reader.ReadInt64(),
                    MessageId = reader.ReadInt64(),
                    Flag = reader.ReadBoolean()
                };
            }
            catch (EndOfStreamException exception)
            {
                throw new InvalidDataException("Social receipt is truncated", exception);
            }
        }
    }

    public sealed class SocialExecuteResult
    {
        public SocialReceipt Receipt { get; }
        public bool Replayed { get; }

        public SocialExecuteResult(SocialReceipt receipt, bool replayed)
        {
            Receipt = receipt;
            Replayed = replayed;
        }
    }
}
