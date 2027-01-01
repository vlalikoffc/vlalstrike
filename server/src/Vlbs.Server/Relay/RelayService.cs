using System;
using System.Collections.Generic;
using Vlbs.Protocol;
using Vlbs.Server.Rooms;

namespace Vlbs.Server.Relay
{
    internal sealed class RelayDispatch
    {
        public VlbsErrorCode Error { get; }
        public VlbsRelayEvent Event { get; }
        public IReadOnlyList<long> RecipientAccountIds { get; }

        private RelayDispatch(
            VlbsErrorCode error, VlbsRelayEvent relayEvent, IReadOnlyList<long> recipients)
        {
            Error = error;
            Event = relayEvent;
            RecipientAccountIds = recipients ?? Array.Empty<long>();
        }

        public static RelayDispatch Fail(VlbsErrorCode error)
        {
            return new RelayDispatch(error, null, null);
        }

        public static RelayDispatch Ok(VlbsRelayEvent relayEvent, IReadOnlyList<long> recipients)
        {
            return new RelayDispatch(VlbsErrorCode.None, relayEvent, recipients);
        }
    }

    internal sealed class RelayPublish
    {
        public VlbsRelayEvent Event { get; }
        public IReadOnlyList<long> RecipientAccountIds { get; }

        public RelayPublish(VlbsRelayEvent relayEvent, IReadOnlyList<long> recipients)
        {
            Event = relayEvent;
            RecipientAccountIds = recipients;
        }
    }

    internal sealed class RelaySnapshot
    {
        public VlbsErrorCode Error { get; }
        public VlbsMatchSnapshot[] Chunks { get; }

        private RelaySnapshot(VlbsErrorCode error, VlbsMatchSnapshot[] chunks)
        {
            Error = error;
            Chunks = chunks ?? Array.Empty<VlbsMatchSnapshot>();
        }

        public static RelaySnapshot Fail(VlbsErrorCode error)
        {
            return new RelaySnapshot(error, null);
        }

        public static RelaySnapshot Ok(VlbsMatchSnapshot[] chunks)
        {
            return new RelaySnapshot(VlbsErrorCode.None, chunks);
        }
    }

    public sealed class RelayService
    {
        public const byte MasterChangedEventCode = 208;
        public const byte InternalPropsEventCode = 249;

        private readonly RoomRegistry _rooms;
        private readonly RelayRateLimiter _limiter;
        private readonly Dictionary<int, RelayRoomState> _states = new Dictionary<int, RelayRoomState>();

        public RelayService(RoomRegistry rooms, RelayRateLimiter limiter = null)
        {
            _rooms = rooms ?? throw new ArgumentNullException(nameof(rooms));
            _limiter = limiter ?? new RelayRateLimiter();
        }

        internal RelayDispatch HandleRequest(
            long accountId, VlbsRelayRequest request, DateTimeOffset now)
        {
            if (request == null)
            {
                throw new ArgumentNullException(nameof(request));
            }
            RoomState room = _rooms.FindByAccount(accountId);
            if (room == null || (request.RoomId != 0 && room.RoomId != request.RoomId))
            {
                return RelayDispatch.Fail(VlbsErrorCode.RelayForbidden);
            }
            byte eventCode = request.EventCode;
            if (VlbsRelayRouting.IsServerOnly(eventCode) || eventCode == MasterChangedEventCode)
            {
                return RelayDispatch.Fail(VlbsErrorCode.RelayForbidden);
            }
            byte[] payload = request.Payload ?? new byte[0];
            if (payload.Length > VlbsConstants.MaxEventBytes)
            {
                return RelayDispatch.Fail(VlbsErrorCode.BadProtocol);
            }
            if (!_limiter.Allow(accountId, now))
            {
                return RelayDispatch.Fail(VlbsErrorCode.RateLimited);
            }
            bool cacheable;
            VlbsErrorCode payloadError = ValidatePayload(
                room, accountId, eventCode, payload, out cacheable);
            if (payloadError != VlbsErrorCode.None)
            {
                return RelayDispatch.Fail(payloadError);
            }
            RelayRoomState state = GetOrCreate(room.RoomId);
            RelayEventRecord record = state.Append(
                (int)accountId, eventCode, request.Flags, request.TargetActor, payload, cacheable);
            List<long> recipients = CollectRecipients(room, accountId, request.TargetActor);
            return RelayDispatch.Ok(ToMessage(room.RoomId, record), recipients);
        }

        public bool HasCachedEvents(int roomId)
        {
            RelayRoomState state;
            return _states.TryGetValue(roomId, out state) && state.HasBufferedEvents;
        }

        // 247 в корне включает кэш для broadcast-событий. 249 не кэшируется: props
        // участников доставляются через снапшот v2, а не через буфер событий.
        private static VlbsErrorCode ValidatePayload(
            RoomState room, long accountId, byte eventCode, byte[] payload, out bool cacheable)
        {
            cacheable = false;
            VlbsPropsData rootProps;
            if (!VlbsEventPayload.TryParseRootProps(payload, out rootProps))
            {
                return VlbsErrorCode.None;
            }
            if (eventCode == InternalPropsEventCode)
            {
                return ApplyInternalProps(room, accountId, rootProps)
                    ? VlbsErrorCode.None
                    : VlbsErrorCode.RelayForbidden;
            }
            cacheable = VlbsEventPayload.IsCacheable(rootProps);
            return VlbsErrorCode.None;
        }

        // 249: {253: actorId, 251: props}. Храним только props этого участника.
        // Комнатные props (actorId == 0) и нераспознанные конверты просто ретранслируются.
        private static bool ApplyInternalProps(
            RoomState room, long accountId, VlbsPropsData rootProps)
        {
            int actorId;
            VlbsPropsData props;
            if (!VlbsEventPayload.TryReadInternalProps(rootProps, out actorId, out props))
            {
                return true;
            }
            if (actorId == 0)
            {
                return true;
            }
            if (actorId != ActorFromAccount(accountId))
            {
                return false;
            }
            RoomMember member = room.FindMember(accountId);
            if (member == null)
            {
                return false;
            }
            if (props.Count == 0)
            {
                return true;
            }
            if (!ValidateTeam(room, accountId, props))
            {
                return false;
            }
            VlbsPropsData merged = member.Props != null ? member.Props.Clone() : new VlbsPropsData();
            merged.MergeFrom(props);
            if (merged.EncodedLength() > VlbsConstants.MaxEventBytes)
            {
                return false;
            }
            member.Props = merged;
            return true;
        }

        // Правила выбора команды 1:1 с MonoBehaviour059.Method01753 (по другим участникам).
        private static bool ValidateTeam(RoomState room, long senderAccountId, VlbsPropsData props)
        {
            byte[] rawTeam;
            if (!props.TryGet(VlbsPropKey.String("t"), out rawTeam))
            {
                return true;
            }
            int team;
            if (!VlbsEventPayload.TryReadByteOrInt(rawTeam, out team) || team < 0 || team > 2)
            {
                return false;
            }
            if (team == 0)
            {
                return true;
            }
            int blue = CountTeam(room, senderAccountId, 1);
            int red = CountTeam(room, senderAccountId, 2);
            int half = room.MaxPlayers / 2;
            if (team == 1)
            {
                return blue - red < 1 && blue != half;
            }
            return red - blue < 1 && red != half;
        }

        private static int CountTeam(RoomState room, long exceptAccountId, int team)
        {
            int count = 0;
            for (int i = 0; i < room.Members.Count; i++)
            {
                RoomMember member = room.Members[i];
                if (member.AccountId == exceptAccountId || member.Props == null)
                {
                    continue;
                }
                byte[] raw;
                int value;
                if (member.Props.TryGet(VlbsPropKey.String("t"), out raw)
                    && VlbsEventPayload.TryReadByteOrInt(raw, out value)
                    && value == team)
                {
                    count++;
                }
            }
            return count;
        }

        private static int ActorFromAccount(long accountId)
        {
            return 1 + (int)(accountId & 0xFFFFF);
        }

        internal RelayPublish PublishMasterChanged(int roomId, long masterAccountId)
        {
            RoomState room = _rooms.Find(roomId);
            if (room == null)
            {
                return null;
            }
            RelayRoomState state = GetOrCreate(roomId);
            byte[] payload = EncodeInt32((int)masterAccountId);
            RelayEventRecord record = state.Append(
                0, MasterChangedEventCode, 0, 0, payload, cacheable: false);
            List<long> recipients = new List<long>(room.Members.Count);
            for (int i = 0; i < room.Members.Count; i++)
            {
                if (room.Members[i].Online)
                {
                    recipients.Add(room.Members[i].AccountId);
                }
            }
            return new RelayPublish(ToMessage(roomId, record), recipients);
        }

        internal RelaySnapshot BuildSnapshot(int roomId)
        {
            RoomState room = _rooms.Find(roomId);
            if (room == null)
            {
                return RelaySnapshot.Fail(VlbsErrorCode.RoomNotFound);
            }
            RelayRoomState state = GetOrCreate(roomId);
            byte[] data = MatchSnapshots.Build(room, state);
            if (data.Length > VlbsConstants.MaxSnapshotBytes)
            {
                return RelaySnapshot.Fail(VlbsErrorCode.SnapshotTooLarge);
            }
            ulong snapshotId = state.NextSnapshotId();
            return RelaySnapshot.Ok(MatchSnapshots.Split(roomId, snapshotId, state.Seq, data));
        }

        internal void RemoveRoom(int roomId)
        {
            _states.Remove(roomId);
        }

        private RelayRoomState GetOrCreate(int roomId)
        {
            RelayRoomState state;
            if (!_states.TryGetValue(roomId, out state))
            {
                state = new RelayRoomState(roomId);
                _states[roomId] = state;
            }
            return state;
        }

        private static List<long> CollectRecipients(
            RoomState room, long senderAccountId, int targetActor)
        {
            List<long> recipients = new List<long>();
            for (int i = 0; i < room.Members.Count; i++)
            {
                RoomMember member = room.Members[i];
                if (!member.Online || member.AccountId == senderAccountId)
                {
                    continue;
                }
                if (targetActor != 0 && member.AccountId != targetActor)
                {
                    continue;
                }
                recipients.Add(member.AccountId);
            }
            return recipients;
        }

        private static VlbsRelayEvent ToMessage(int roomId, RelayEventRecord record)
        {
            return new VlbsRelayEvent
            {
                RoomId = roomId,
                Seq = record.Seq,
                SenderActor = record.SenderActor,
                EventCode = record.EventCode,
                Flags = record.Flags,
                TargetActor = record.TargetActor,
                Payload = record.Payload
            };
        }

        private static byte[] EncodeInt32(int value)
        {
            return new[]
            {
                (byte)(value & 0xFF),
                (byte)((value >> 8) & 0xFF),
                (byte)((value >> 16) & 0xFF),
                (byte)((value >> 24) & 0xFF)
            };
        }
    }
}
