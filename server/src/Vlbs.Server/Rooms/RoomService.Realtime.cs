using System;
using System.Collections.Generic;
using Vlbs.Protocol;

namespace Vlbs.Server.Rooms
{
    public sealed partial class RoomService
    {
        private void ResetListSync(DateTimeOffset now)
        {
            _lastListSyncAt = now;
            _listSyncInitialized = true;
        }

        private void AppendPeriodicRoomSyncs(DateTimeOffset now, List<RoomDispatch> effects)
        {
            IReadOnlyList<RoomState> rooms = _registry.SnapshotRooms();
            for (int i = 0; i < rooms.Count; i++)
            {
                RoomState room = rooms[i];
                if (!_syncPolicy.IsDue(room.LastSyncAt, now))
                {
                    continue;
                }
                room.LastSyncAt = now;
                IReadOnlyList<RoomSyncTarget> syncs = _pushes.UpdatedSyncs(room, _snapshots, -1);
                if (syncs.Count == 0)
                {
                    continue;
                }
                effects.Add(new RoomDispatch(null, syncs, null));
            }
        }

        private void AppendPeriodicListPushes(DateTimeOffset now, List<RoomDispatch> effects)
        {
            if (!_listSyncInitialized)
            {
                ResetListSync(now);
                return;
            }
            if (!_syncPolicy.IsDue(_lastListSyncAt, now))
            {
                return;
            }
            _lastListSyncAt = now;
            IReadOnlyList<RoomState> rooms = _registry.SnapshotRooms();
            ulong listRevision = _registry.ListRevision;
            for (int i = 0; i < rooms.Count; i++)
            {
                RoomState room = rooms[i];
                VlbsRoomListPush push = _pushes.Upsert(listRevision, _snapshots.Summary(room));
                effects.Add(new RoomDispatch(
                    null, Array.Empty<RoomSyncTarget>(), push, room.Mode == RoomRules.MeetingMode));
            }
        }
    }
}
