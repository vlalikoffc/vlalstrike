using System;
using System.Collections.Generic;
using Vlbs.Protocol;

namespace Vlbs.Server.Rooms
{
    public sealed partial class RoomService
    {
        private RoomDispatch CreateRoom(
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
            ParsedRoomSettings settings;
            VlbsErrorCode error = _rules.ValidateSettings(request.Settings, isAdmin, out settings);
            if (error != VlbsErrorCode.None)
            {
                return Fail(error);
            }
            if (!_registry.HasCapacity)
            {
                return Fail(VlbsErrorCode.RoomLimitReached);
            }
            RoomState room = new RoomState
            {
                RoomId = _registry.NextRoomId(),
                Name = settings.Name,
                Mode = settings.Mode,
                Map = settings.Map,
                MaxPlayers = settings.MaxPlayers,
                Password = settings.Password,
                IsOpen = settings.IsOpen,
                OnlyWeaponId = settings.OnlyWeaponId,
                Bomb2 = settings.Bomb2,
                MasterAccountId = accountId,
                Revision = 1
            };
            room.Members.Add(new RoomMember
            {
                AccountId = accountId,
                Name = PlayerName(displayName, login),
                Online = true
            });
            _registry.Add(room);
            return Changed(room, peerId, OkResponse(_snapshots.Detail(room)), now);
        }

        private RoomDispatch JoinRoom(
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
            if (request.RoomId <= 0)
            {
                return Fail(VlbsErrorCode.RoomNotFound);
            }
            RoomState room = _registry.Find(request.RoomId);
            if (room == null)
            {
                return Fail(VlbsErrorCode.RoomNotFound);
            }
            string name = PlayerName(displayName, login);
            return JoinExisting(room, accountId, name, peerId, request.Password, isAdmin, now);
        }

        private RoomDispatch JoinExisting(
            RoomState room,
            long accountId,
            string playerName,
            int peerId,
            string password,
            bool isAdmin,
            DateTimeOffset now)
        {
            if (room.Mode == RoomRules.MeetingMode && !isAdmin)
            {
                return Fail(VlbsErrorCode.NotAdmin);
            }
            if (!room.IsOpen)
            {
                return Fail(VlbsErrorCode.RoomClosed);
            }
            if (room.InMatch)
            {
                return Fail(VlbsErrorCode.RoomLocked);
            }
            if (room.IsFull)
            {
                return Fail(VlbsErrorCode.RoomFull);
            }
            if (room.HasPassword)
            {
                if (string.IsNullOrEmpty(password))
                {
                    return Fail(VlbsErrorCode.RoomPasswordRequired);
                }
                if (!string.Equals(room.Password, password, StringComparison.Ordinal))
                {
                    return Fail(VlbsErrorCode.BadRoomPassword);
                }
            }
            room.Members.Add(new RoomMember
            {
                AccountId = accountId,
                Name = playerName,
                Online = true
            });
            _registry.IndexMember(accountId, room.RoomId);
            MaintainMaster(room);
            room.Revision++;
            return Changed(room, peerId, OkResponse(_snapshots.Detail(room)), now);
        }

        private RoomDispatch LeaveRoom(
            long accountId, int peerId, VlbsRoomRequest request, DateTimeOffset now)
        {
            VlbsErrorCode error;
            RoomState room = OwnedRoom(accountId, request.RoomId, out error);
            if (room == null)
            {
                return Fail(error);
            }
            RemoveMember(room, accountId);
            List<RoomSyncTarget> syncs = new List<RoomSyncTarget>();
            if (room.Members.Count == 0)
            {
                room.Revision++;
                syncs.Add(_pushes.ClosedSync(room.RoomId, room.Revision, accountId, peerId));
                return Closed(room, OkResponse(null), now, syncs);
            }
            MaintainMaster(room);
            room.Revision++;
            syncs.Add(_pushes.ClosedSync(room.RoomId, room.Revision, accountId, peerId));
            return Changed(room, peerId, OkResponse(null), now, syncs);
        }

        private RoomDispatch KickMember(
            long accountId, int peerId, VlbsRoomRequest request, DateTimeOffset now)
        {
            VlbsErrorCode error;
            RoomState room = OwnedRoom(accountId, request.RoomId, out error);
            if (room == null)
            {
                return Fail(error);
            }
            if (room.MasterAccountId != accountId)
            {
                return Fail(VlbsErrorCode.NotRoomMaster);
            }
            long targetId = request.TargetAccountId;
            if (targetId <= 0)
            {
                return Fail(VlbsErrorCode.PlayerNotFound);
            }
            if (targetId == accountId)
            {
                return Fail(VlbsErrorCode.NotAllowed);
            }
            if (room.FindMember(targetId) == null)
            {
                return Fail(VlbsErrorCode.PlayerNotFound);
            }
            RemoveMember(room, targetId);
            room.Revision++;
            List<RoomSyncTarget> syncs = new List<RoomSyncTarget>();
            syncs.Add(_pushes.KickedSync(room.RoomId, room.Revision, targetId));
            return Changed(room, peerId, OkResponse(_snapshots.Detail(room)), now, syncs);
        }

        private RoomDispatch SetSettings(
            long accountId, int peerId, VlbsRoomRequest request, bool isAdmin, DateTimeOffset now)
        {
            VlbsErrorCode error;
            RoomState room = OwnedRoom(accountId, request.RoomId, out error);
            if (room == null)
            {
                return Fail(error);
            }
            if (room.MasterAccountId != accountId)
            {
                return Fail(VlbsErrorCode.NotRoomMaster);
            }
            ParsedRoomSettings settings;
            error = _rules.ValidateSettings(request.Settings, isAdmin, out settings);
            if (error != VlbsErrorCode.None)
            {
                return Fail(error);
            }
            if ((room.Mode == RoomRules.MeetingMode) != (settings.Mode == RoomRules.MeetingMode))
            {
                return Fail(VlbsErrorCode.InvalidRoomSettings);
            }
            if (room.Members.Count > settings.MaxPlayers)
            {
                return Fail(VlbsErrorCode.InvalidRoomSettings);
            }
            room.Name = settings.Name;
            room.Mode = settings.Mode;
            room.Map = settings.Map;
            room.MaxPlayers = settings.MaxPlayers;
            room.IsOpen = settings.IsOpen;
            room.OnlyWeaponId = settings.OnlyWeaponId;
            room.Bomb2 = settings.Bomb2;
            if (settings.ClearPassword)
            {
                room.Password = string.Empty;
            }
            else if (settings.Password.Length > 0)
            {
                room.Password = settings.Password;
            }
            room.Revision++;
            return Changed(room, peerId, OkResponse(_snapshots.Detail(room)), now);
        }

        private RoomDispatch SetOpen(
            long accountId, int peerId, VlbsRoomRequest request, DateTimeOffset now)
        {
            VlbsErrorCode error;
            RoomState room = OwnedRoom(accountId, request.RoomId, out error);
            if (room == null)
            {
                return Fail(error);
            }
            if (room.MasterAccountId != accountId)
            {
                return Fail(VlbsErrorCode.NotRoomMaster);
            }
            room.IsOpen = request.Open;
            room.Revision++;
            return Changed(room, peerId, OkResponse(_snapshots.Detail(room)), now);
        }
    }
}
