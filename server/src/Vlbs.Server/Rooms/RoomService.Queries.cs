using System;
using System.Collections.Generic;
using Vlbs.Protocol;

namespace Vlbs.Server.Rooms
{
    public sealed partial class RoomService
    {
        private RoomDispatch QueryRooms(
            long accountId, VlbsRoomRequest request, bool isAdmin, bool find)
        {
            ParsedRoomFilter filter;
            VlbsErrorCode error = _rules.ValidateFilter(request.Filter, isAdmin, out filter);
            if (error != VlbsErrorCode.None)
            {
                return Fail(error);
            }
            IReadOnlyList<RoomState> rooms = _registry.SnapshotRooms();
            List<VlbsRoomSummary> summaries = new List<VlbsRoomSummary>();
            for (int i = 0; i < rooms.Count; i++)
            {
                RoomState room = rooms[i];
                if (!_rules.Matches(room, filter, isAdmin))
                {
                    continue;
                }
                if (summaries.Count >= VlbsConstants.MaxRoomList)
                {
                    break;
                }
                summaries.Add(_snapshots.Summary(room));
            }
            RoomState own = _registry.FindByAccount(accountId);
            if (own != null && own.Mode == RoomRules.MeetingMode && !isAdmin)
            {
                own = null;
            }
            VlbsRoomResponse response = new VlbsRoomResponse
            {
                Ok = true,
                ErrorCode = VlbsErrorCode.None,
                Room = own == null ? null : _snapshots.Detail(own),
                Rooms = summaries.ToArray(),
                SuggestCreate = find && summaries.Count == 0
            };
            return new RoomDispatch(response, Array.Empty<RoomSyncTarget>(), null);
        }

        private RoomDispatch QuickJoinRoom(
            long accountId,
            string login,
            string displayName,
            int peerId,
            VlbsRoomRequest request,
            bool isAdmin,
            DateTimeOffset now)
        {
            if (_registry.FindByAccount(accountId) != null)
            {
                return Fail(VlbsErrorCode.AlreadyInRoom);
            }
            ParsedRoomFilter filter;
            VlbsErrorCode error = _rules.ValidateFilter(request.Filter, isAdmin, out filter);
            if (error != VlbsErrorCode.None)
            {
                return Fail(error);
            }
            IReadOnlyList<RoomState> rooms = _registry.SnapshotRooms();
            RoomState best = null;
            int bestPlayers = -1;
            for (int i = 0; i < rooms.Count; i++)
            {
                RoomState room = rooms[i];
                if (!_rules.IsQuickJoinCandidate(room, filter, isAdmin))
                {
                    continue;
                }
                int players = room.Members.Count;
                if (best == null || players > bestPlayers
                    || (players == bestPlayers && room.RoomId < best.RoomId))
                {
                    best = room;
                    bestPlayers = players;
                }
            }
            if (best == null)
            {
                return Fail(VlbsErrorCode.RoomNotFound, true);
            }
            string name = PlayerName(displayName, login);
            return JoinExisting(best, accountId, name, peerId, string.Empty, isAdmin, now);
        }
    }
}
