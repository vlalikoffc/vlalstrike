using System;
using System.Collections.Generic;
using Vlbs.Protocol;

namespace Vlbs.Server.Rooms
{
    public sealed partial class RoomService
    {
        public IReadOnlyList<RoomDispatch> NotifyOnline(
            long accountId, string displayName, DateTimeOffset now)
        {
            RoomState room = _registry.FindByAccount(accountId);
            if (room == null)
            {
                return Array.Empty<RoomDispatch>();
            }
            RoomMember member = room.FindMember(accountId);
            if (member == null || member.Online)
            {
                return Array.Empty<RoomDispatch>();
            }
            member.Online = true;
            member.HasOfflineDeadline = false;
            member.OfflineDeadline = default(DateTimeOffset);
            if (!string.IsNullOrWhiteSpace(displayName))
            {
                member.Name = PlayerName(displayName, null);
            }
            room.Revision++;
            int resyncRoomId = NeedsSnapshot(room) ? room.RoomId : 0;
            RoomDispatch dispatch = Changed(room, -1, null, now, null, 0, resyncRoomId);
            return new[] { dispatch };
        }

        public IReadOnlyList<RoomDispatch> NotifyOffline(long accountId, DateTimeOffset now)
        {
            RoomState room = _registry.FindByAccount(accountId);
            if (room == null)
            {
                return Array.Empty<RoomDispatch>();
            }
            RoomMember member = room.FindMember(accountId);
            if (member == null || !member.Online)
            {
                return Array.Empty<RoomDispatch>();
            }
            member.Online = false;
            if (_roomGrace <= TimeSpan.Zero)
            {
                RemoveMember(room, accountId);
                if (room.Members.Count == 0)
                {
                    room.Revision++;
                    RoomDispatch closed = Closed(room, null, now);
                    return new[] { closed };
                }
            }
            else
            {
                member.HasOfflineDeadline = true;
                member.OfflineDeadline = now + _roomGrace;
            }
            long masterChanged = MaintainMaster(room);
            room.Revision++;
            RoomDispatch dispatch = Changed(room, -1, null, now, null, masterChanged);
            return new[] { dispatch };
        }

        public IReadOnlyList<RoomDispatch> Tick(DateTimeOffset now)
        {
            List<RoomDispatch> effects = ExpireOfflineMembers(now);
            AppendPeriodicRoomSyncs(now, effects);
            AppendPeriodicListPushes(now, effects);
            return effects;
        }

        private List<RoomDispatch> ExpireOfflineMembers(DateTimeOffset now)
        {
            List<RoomDispatch> effects = new List<RoomDispatch>();
            IReadOnlyList<RoomState> rooms = _registry.SnapshotRooms();
            for (int i = 0; i < rooms.Count; i++)
            {
                RoomState room = rooms[i];
                List<long> expired = FindExpired(room, now);
                if (expired.Count == 0)
                {
                    continue;
                }
                for (int j = 0; j < expired.Count; j++)
                {
                    RemoveMember(room, expired[j]);
                }
                if (room.Members.Count == 0)
                {
                    room.Revision++;
                    effects.Add(Closed(room, null, now));
                    continue;
                }
                long masterChanged = MaintainMaster(room);
                room.Revision++;
                effects.Add(Changed(room, -1, null, now, null, masterChanged));
            }
            return effects;
        }

        private static List<long> FindExpired(RoomState room, DateTimeOffset now)
        {
            List<long> expired = new List<long>();
            for (int i = 0; i < room.Members.Count; i++)
            {
                RoomMember member = room.Members[i];
                if (!member.Online && member.HasOfflineDeadline && now >= member.OfflineDeadline)
                {
                    expired.Add(member.AccountId);
                }
            }
            return expired;
        }
    }
}
