using System;
using System.Collections.Generic;
using Vlbs.Protocol;
using Vlbs.Server.Rooms;

namespace Vlbs.Server.Net
{
    public sealed class RoomDispatchResult
    {
        public VlbsRoomResponse Response { get; }
        public RoomDispatch Dispatch { get; }

        public RoomDispatchResult(RoomDispatch dispatch)
        {
            Dispatch = dispatch ?? throw new ArgumentNullException(nameof(dispatch));
            Response = dispatch.Response;
        }
    }

    public sealed class RoomRequestHandler
    {
        private readonly RoomService _service;
        private readonly Func<DateTimeOffset> _clock;
        private readonly Action<string> _log;

        public RoomRequestHandler(
            RoomService service, Func<DateTimeOffset> clock, Action<string> log = null)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
            _log = log ?? (_ => { });
        }

        public int RoomCount => _service.RoomCount;

        public RoomDispatchResult Handle(
            int peerId,
            long accountId,
            string login,
            string displayName,
            VlbsRoomRequest request)
        {
            if (accountId == 0)
            {
                return Reject(request, VlbsErrorCode.NotAuthenticated, login);
            }
            RoomDispatch dispatch;
            try
            {
                dispatch = _service.Handle(
                    accountId, login, displayName, peerId, request, _clock());
            }
            catch (Exception exception)
            {
                _log("room request failed (account " + accountId + ", action " + request.Action + "): "
                    + exception.GetType().Name);
                return Reject(request, VlbsErrorCode.Internal, login);
            }
            return new RoomDispatchResult(dispatch);
        }

        public IReadOnlyList<RoomDispatch> NotifyOnline(
            long accountId, string displayName, DateTimeOffset now)
        {
            return _service.NotifyOnline(accountId, displayName, now);
        }

        public IReadOnlyList<RoomDispatch> NotifyOffline(long accountId, DateTimeOffset now)
        {
            return _service.NotifyOffline(accountId, now);
        }

        public IReadOnlyList<RoomDispatch> Tick(DateTimeOffset now)
        {
            return _service.Tick(now);
        }

        private RoomDispatchResult Reject(VlbsRoomRequest request, VlbsErrorCode error, string login)
        {
            VlbsRoomResponse response = new VlbsRoomResponse
            {
                RequestId = request.RequestId,
                Action = request.Action,
                Ok = false,
                ErrorCode = error,
                Rooms = Array.Empty<VlbsRoomSummary>(),
                AvailableModeMask = _service.AvailableModeMask(login)
            };
            return new RoomDispatchResult(
                new RoomDispatch(response, Array.Empty<RoomSyncTarget>(), null));
        }
    }
}
