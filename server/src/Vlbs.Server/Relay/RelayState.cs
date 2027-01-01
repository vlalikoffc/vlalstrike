using System.Collections.Generic;
using Vlbs.Protocol;

namespace Vlbs.Server.Relay
{
    internal sealed class RelayEventRecord
    {
        public uint Seq;
        public int SenderActor;
        public byte EventCode;
        public byte Flags;
        public int TargetActor;
        public byte[] Payload;
    }

    internal sealed class RelayRoomState
    {
        private readonly Queue<RelayEventRecord> _buffer = new Queue<RelayEventRecord>();

        public RelayRoomState(int roomId)
        {
            RoomId = roomId;
        }

        public int RoomId { get; }

        public uint Seq { get; private set; }

        public ulong SnapshotId { get; private set; }

        public RelayEventRecord Append(
            int senderActor, byte eventCode, byte flags, int targetActor, byte[] payload, bool cacheable)
        {
            Seq++;
            RelayEventRecord record = new RelayEventRecord
            {
                Seq = Seq,
                SenderActor = senderActor,
                EventCode = eventCode,
                Flags = flags,
                TargetActor = targetActor,
                Payload = payload ?? new byte[0]
            };
            if (targetActor == 0 && cacheable)
            {
                _buffer.Enqueue(record);
                while (_buffer.Count > VlbsConstants.MaxBufferedEvents)
                {
                    _buffer.Dequeue();
                }
            }
            return record;
        }

        public bool HasBufferedEvents => _buffer.Count > 0;

        public RelayEventRecord[] BufferSnapshot()
        {
            return _buffer.ToArray();
        }

        public ulong NextSnapshotId()
        {
            SnapshotId++;
            return SnapshotId;
        }
    }
}
