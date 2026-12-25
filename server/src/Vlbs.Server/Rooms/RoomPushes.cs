using System.Collections.Generic;
using Vlbs.Protocol;

namespace Vlbs.Server.Rooms
{
    internal sealed class RoomPushes
    {
        internal IReadOnlyList<RoomSyncTarget> UpdatedSyncs(
            RoomState room, RoomSnapshots snapshots, int exceptPeerId)
        {
            VlbsRoomSync sync = new VlbsRoomSync
            {
                RoomId = room.RoomId,
                Revision = room.Revision,
                Event = (byte)VlbsRoomSyncEvent.Updated,
                Room = snapshots.Detail(room)
            };
            List<RoomSyncTarget> targets = new List<RoomSyncTarget>(room.Members.Count);
            for (int i = 0; i < room.Members.Count; i++)
            {
                RoomMember member = room.Members[i];
                if (!member.Online)
                {
                    continue;
                }
                targets.Add(new RoomSyncTarget(member.AccountId, sync, exceptPeerId));
            }
            return targets;
        }

        internal RoomSyncTarget ClosedSync(
            int roomId, ulong revision, long accountId, int exceptPeerId)
        {
            return new RoomSyncTarget(accountId, new VlbsRoomSync
            {
                RoomId = roomId,
                Revision = revision,
                Event = (byte)VlbsRoomSyncEvent.Closed,
                Room = null
            }, exceptPeerId);
        }

        internal RoomSyncTarget KickedSync(int roomId, ulong revision, long accountId)
        {
            return new RoomSyncTarget(accountId, new VlbsRoomSync
            {
                RoomId = roomId,
                Revision = revision,
                Event = (byte)VlbsRoomSyncEvent.Kicked,
                Room = null
            });
        }

        internal VlbsRoomListPush Upsert(ulong listRevision, VlbsRoomSummary summary)
        {
            return new VlbsRoomListPush
            {
                Revision = listRevision,
                Change = (byte)VlbsRoomListChange.Upsert,
                RoomId = summary.RoomId,
                Room = summary
            };
        }

        internal VlbsRoomListPush Remove(ulong listRevision, int roomId)
        {
            return new VlbsRoomListPush
            {
                Revision = listRevision,
                Change = (byte)VlbsRoomListChange.Remove,
                RoomId = roomId,
                Room = null
            };
        }
    }
}
