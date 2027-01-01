using Vlbs.Protocol;

namespace Vlbs.Server.Rooms
{
    internal sealed class RoomSnapshots
    {
        internal VlbsRoomSummary Summary(RoomState room)
        {
            return new VlbsRoomSummary
            {
                RoomId = room.RoomId,
                Name = room.Name,
                Mode = room.Mode,
                Map = room.Map,
                MaxPlayers = room.MaxPlayers,
                PlayerCount = (byte)room.Members.Count,
                OnlineCount = (byte)room.OnlineCount,
                IsOpen = room.IsOpen,
                HasPassword = room.HasPassword,
                InMatch = room.InMatch,
                Bomb2 = room.Bomb2,
                Round = room.Round,
                OnlyWeaponId = room.OnlyWeaponId,
                MasterAccountId = (int)room.MasterAccountId,
                Revision = room.Revision,
                PreviousMap = room.PreviousMap ?? string.Empty,
                NextMap = room.NextMap ?? string.Empty,
                Of = room.Of,
                Ml = room.Ml,
                C1 = room.C1 ?? new int[0],
                C2 = room.C2,
                C3 = room.C3 ?? string.Empty
            };
        }

        internal VlbsRoomDetail Detail(RoomState room)
        {
            VlbsRoomPlayer[] players = new VlbsRoomPlayer[room.Members.Count];
            for (int i = 0; i < room.Members.Count; i++)
            {
                RoomMember member = room.Members[i];
                players[i] = new VlbsRoomPlayer
                {
                    AccountId = (int)member.AccountId,
                    Name = member.Name,
                    IsMaster = member.AccountId == room.MasterAccountId,
                    Online = member.Online
                };
            }
            return new VlbsRoomDetail
            {
                Summary = Summary(room),
                Players = players
            };
        }
    }
}
