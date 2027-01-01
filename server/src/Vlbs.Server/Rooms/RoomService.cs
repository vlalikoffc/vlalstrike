using System;
using System.Collections.Generic;
using Vlbs.Protocol;
using Vlbs.Server.Realtime;
using Vlbs.Server.Relay;

namespace Vlbs.Server.Rooms
{
    public sealed partial class RoomService
    {
        private sealed class CachedResponse
        {
            public ulong RequestId;
            public VlbsRoomResponse Response;
        }

        private const int CachePerAccount = 16;

        private readonly RoomRegistry _registry;
        private readonly RoomRules _rules;
        private readonly RoomSnapshots _snapshots;
        private readonly RoomPushes _pushes;
        private readonly RoomRateLimiter _limiter;
        private readonly RealtimeSyncPolicy _syncPolicy;
        private readonly Func<int, bool> _hasRelayState;
        private readonly TimeSpan _roomGrace;
        private DateTimeOffset _lastListSyncAt;
        private bool _listSyncInitialized;
        private readonly Dictionary<long, List<CachedResponse>> _responseCache =
            new Dictionary<long, List<CachedResponse>>();

        public RoomService(
            RoomRegistry registry,
            RoomRules rules,
            RoomRateLimiter limiter,
            TimeSpan roomGrace,
            RealtimeSyncPolicy syncPolicy = null,
            Func<int, bool> hasRelayState = null)
            : this(registry, rules, new RoomSnapshots(), new RoomPushes(), limiter, roomGrace, syncPolicy, hasRelayState)
        {
        }

        internal RoomService(
            RoomRegistry registry,
            RoomRules rules,
            RoomSnapshots snapshots,
            RoomPushes pushes,
            RoomRateLimiter limiter,
            TimeSpan roomGrace,
            RealtimeSyncPolicy syncPolicy = null,
            Func<int, bool> hasRelayState = null)
        {
            _registry = registry ?? throw new ArgumentNullException(nameof(registry));
            _rules = rules ?? throw new ArgumentNullException(nameof(rules));
            _snapshots = snapshots ?? throw new ArgumentNullException(nameof(snapshots));
            _pushes = pushes ?? throw new ArgumentNullException(nameof(pushes));
            _limiter = limiter ?? throw new ArgumentNullException(nameof(limiter));
            _syncPolicy = syncPolicy ?? new RealtimeSyncPolicy();
            _hasRelayState = hasRelayState;
            if (roomGrace < TimeSpan.Zero)
            {
                throw new ArgumentOutOfRangeException(nameof(roomGrace));
            }
            _roomGrace = roomGrace;
        }

        public int RoomCount => _registry.Count;

        public bool IsAdmin(string login)
        {
            return _rules.IsAdmin(login);
        }

        public uint AvailableModeMask => RoomRules.AvailableModeMask;

        public RoomDispatch Handle(
            long accountId,
            string login,
            string displayName,
            int peerId,
            VlbsRoomRequest request,
            DateTimeOffset now)
        {
            if (request == null)
            {
                throw new ArgumentNullException(nameof(request));
            }
            bool cacheable = (VlbsRoomAction)request.Action != VlbsRoomAction.Resync;
            VlbsRoomResponse cached = cacheable ? FindCached(accountId, request.RequestId) : null;
            if (cached != null)
            {
                return new RoomDispatch(cached, Array.Empty<RoomSyncTarget>(), null);
            }
            if (!_limiter.Allow(accountId, now))
            {
                return Single(ErrorResponse(VlbsErrorCode.RateLimited), request);
            }
            RoomDispatch dispatch = Execute(
                accountId, login, displayName, peerId, request, now);
            ApplyEnvelope(dispatch.Response, request);
            if (cacheable)
            {
                Remember(accountId, request.RequestId, dispatch.Response);
            }
            return dispatch;
        }

        private RoomDispatch Execute(
            long accountId,
            string login,
            string displayName,
            int peerId,
            VlbsRoomRequest request,
            DateTimeOffset now)
        {
            switch ((VlbsRoomAction)request.Action)
            {
                case VlbsRoomAction.List:
                    return QueryRooms(accountId, request, false);
                case VlbsRoomAction.Find:
                    return QueryRooms(accountId, request, true);
                case VlbsRoomAction.Create:
                    return CreateRoom(accountId, login, displayName, peerId, request, now);
                case VlbsRoomAction.Join:
                    return JoinRoom(accountId, login, displayName, peerId, request, now);
                case VlbsRoomAction.QuickJoin:
                    return QuickJoinRoom(accountId, login, displayName, peerId, request, now);
                case VlbsRoomAction.Leave:
                    return LeaveRoom(accountId, peerId, request, now);
                case VlbsRoomAction.Kick:
                    return KickMember(accountId, peerId, request, now);
                case VlbsRoomAction.SetSettings:
                    return SetSettings(accountId, peerId, request, now);
                case VlbsRoomAction.SetOpen:
                    return SetOpen(accountId, peerId, request, now);
                case VlbsRoomAction.Resync:
                    return ResyncRoom(accountId, request);
                case VlbsRoomAction.SetMap:
                    return SetMap(accountId, peerId, request, now);
                case VlbsRoomAction.TransferMaster:
                    return TransferMaster(accountId, peerId, request, now);
                default:
                    return Fail(VlbsErrorCode.UnknownAction);
            }
        }

        private RoomDispatch Fail(VlbsErrorCode error, bool suggestCreate = false)
        {
            return new RoomDispatch(
                ErrorResponse(error, suggestCreate), Array.Empty<RoomSyncTarget>(), null);
        }

        private static VlbsRoomResponse ErrorResponse(VlbsErrorCode error, bool suggestCreate = false)
        {
            return new VlbsRoomResponse
            {
                Ok = false,
                ErrorCode = error,
                Rooms = Array.Empty<VlbsRoomSummary>(),
                SuggestCreate = suggestCreate
            };
        }

        private static VlbsRoomResponse OkResponse(VlbsRoomDetail room)
        {
            return new VlbsRoomResponse
            {
                Ok = true,
                ErrorCode = VlbsErrorCode.None,
                Room = room,
                Rooms = Array.Empty<VlbsRoomSummary>()
            };
        }

        private RoomDispatch Single(
            VlbsRoomResponse response, VlbsRoomRequest request)
        {
            ApplyEnvelope(response, request);
            return new RoomDispatch(response, Array.Empty<RoomSyncTarget>(), null);
        }

        private void ApplyEnvelope(
            VlbsRoomResponse response, VlbsRoomRequest request)
        {
            response.RequestId = request.RequestId;
            response.Action = request.Action;
            response.AvailableModeMask = RoomRules.AvailableModeMask;
            if (response.Rooms == null)
            {
                response.Rooms = Array.Empty<VlbsRoomSummary>();
            }
        }

        private RoomDispatch Changed(
            RoomState room,
            int exceptPeerId,
            VlbsRoomResponse response,
            DateTimeOffset now,
            IReadOnlyList<RoomSyncTarget> extraSyncs = null,
            long masterChangedAccountId = 0,
            int resyncRoomId = 0)
        {
            room.LastSyncAt = now;
            ResetListSync(now);
            ulong listRevision = _registry.BumpListRevision();
            List<RoomSyncTarget> syncs = new List<RoomSyncTarget>();
            if (extraSyncs != null)
            {
                for (int i = 0; i < extraSyncs.Count; i++)
                {
                    syncs.Add(extraSyncs[i]);
                }
            }
            IReadOnlyList<RoomSyncTarget> updated = _pushes.UpdatedSyncs(room, _snapshots, exceptPeerId);
            for (int i = 0; i < updated.Count; i++)
            {
                syncs.Add(updated[i]);
            }
            VlbsRoomListPush push = _pushes.Upsert(listRevision, _snapshots.Summary(room));
            return new RoomDispatch(
                response,
                syncs,
                push,
                masterChangedRoomId: masterChangedAccountId == 0 ? 0 : room.RoomId,
                masterChangedAccountId: masterChangedAccountId,
                resyncRoomId: resyncRoomId);
        }

        private bool NeedsSnapshot(RoomState room)
        {
            if (room.Round != 0 || room.InMatch || HasActorProps(room))
            {
                return true;
            }
            return _hasRelayState != null && _hasRelayState(room.RoomId);
        }

        private static bool HasActorProps(RoomState room)
        {
            for (int i = 0; i < room.Members.Count; i++)
            {
                VlbsPropsData props = room.Members[i].Props;
                if (props != null && props.Count > 0)
                {
                    return true;
                }
            }
            return false;
        }

        private RoomDispatch Closed(
            RoomState room,
            VlbsRoomResponse response,
            DateTimeOffset now,
            IReadOnlyList<RoomSyncTarget> extraSyncs = null)
        {
            ResetListSync(now);
            int roomId = room.RoomId;
            _registry.Remove(roomId);
            ulong listRevision = _registry.BumpListRevision();
            VlbsRoomListPush push = _pushes.Remove(listRevision, roomId);
            return new RoomDispatch(
                response,
                extraSyncs ?? Array.Empty<RoomSyncTarget>(),
                push,
                closedRoomId: roomId);
        }

        private VlbsRoomResponse FindCached(long accountId, ulong requestId)
        {
            if (requestId == 0)
            {
                return null;
            }
            List<CachedResponse> entries;
            if (!_responseCache.TryGetValue(accountId, out entries))
            {
                return null;
            }
            for (int i = 0; i < entries.Count; i++)
            {
                if (entries[i].RequestId == requestId)
                {
                    return entries[i].Response;
                }
            }
            return null;
        }

        private void Remember(long accountId, ulong requestId, VlbsRoomResponse response)
        {
            if (requestId == 0 || response == null)
            {
                return;
            }
            List<CachedResponse> entries;
            if (!_responseCache.TryGetValue(accountId, out entries))
            {
                entries = new List<CachedResponse>();
                _responseCache[accountId] = entries;
            }
            if (entries.Count >= CachePerAccount)
            {
                entries.RemoveAt(0);
            }
            entries.Add(new CachedResponse { RequestId = requestId, Response = response });
        }

        private static string PlayerName(string displayName, string login)
        {
            string name = (displayName ?? string.Empty).Trim();
            if (name.Length == 0)
            {
                name = (login ?? string.Empty).Trim();
            }
            if (name.Length == 0)
            {
                name = "Player";
            }
            if (name.Length > VlbsConstants.MaxDisplayNameLength)
            {
                name = name.Substring(0, VlbsConstants.MaxDisplayNameLength);
            }
            return name;
        }

        private bool RemoveMember(RoomState room, long accountId)
        {
            RoomMember member = room.FindMember(accountId);
            if (member == null)
            {
                return false;
            }
            room.Members.Remove(member);
            _registry.UnindexMember(accountId);
            return true;
        }

        private long MaintainMaster(RoomState room)
        {
            if (room.Members.Count == 0)
            {
                return 0;
            }
            RoomMember current = room.FindMember(room.MasterAccountId);
            RoomMember firstOnline = null;
            for (int i = 0; i < room.Members.Count; i++)
            {
                if (room.Members[i].Online)
                {
                    firstOnline = room.Members[i];
                    break;
                }
            }
            if (current != null && (current.Online || firstOnline == null))
            {
                return 0;
            }
            RoomMember chosen = firstOnline ?? room.Members[0];
            if (chosen.AccountId == room.MasterAccountId)
            {
                return 0;
            }
            room.MasterAccountId = chosen.AccountId;
            return chosen.AccountId;
        }

        private RoomState OwnedRoom(long accountId, int roomId, out VlbsErrorCode error)
        {
            error = VlbsErrorCode.None;
            RoomState room = _registry.FindByAccount(accountId);
            if (room == null)
            {
                error = VlbsErrorCode.NotInRoom;
                return null;
            }
            if (roomId != 0 && room.RoomId != roomId)
            {
                error = VlbsErrorCode.RoomNotFound;
                return null;
            }
            return room;
        }
    }
}
