using System;
using System.Collections.Generic;

namespace Vlbs.Server.Rooms
{
    public sealed class RoomRegistry
    {
        private readonly int _maxRooms;
        private readonly Dictionary<int, RoomState> _rooms = new Dictionary<int, RoomState>();
        private readonly Dictionary<long, int> _roomByAccount = new Dictionary<long, int>();
        private int _nextRoomId = 1;
        private ulong _listRevision;

        public RoomRegistry(int maxRooms)
        {
            if (maxRooms < 1)
            {
                throw new System.ArgumentOutOfRangeException(nameof(maxRooms));
            }
            _maxRooms = maxRooms;
        }

        public int Count => _rooms.Count;

        public int MaxRooms => _maxRooms;

        public ulong ListRevision => _listRevision;

        internal bool HasCapacity => _rooms.Count < _maxRooms;

        internal int NextRoomId()
        {
            return _nextRoomId++;
        }

        internal RoomState Find(int roomId)
        {
            RoomState room;
            return _rooms.TryGetValue(roomId, out room) ? room : null;
        }

        internal RoomState FindByName(string name)
        {
            string value = (name ?? string.Empty).Trim();
            if (value.Length == 0)
            {
                return null;
            }
            foreach (RoomState room in _rooms.Values)
            {
                if (string.Equals(room.Name, value, StringComparison.Ordinal))
                {
                    return room;
                }
            }
            return null;
        }

        internal RoomState FindByAccount(long accountId)
        {
            int roomId;
            if (!_roomByAccount.TryGetValue(accountId, out roomId))
            {
                return null;
            }
            return Find(roomId);
        }

        internal IReadOnlyList<RoomState> SnapshotRooms()
        {
            List<int> ids = new List<int>(_rooms.Keys);
            ids.Sort();
            List<RoomState> rooms = new List<RoomState>(ids.Count);
            for (int i = 0; i < ids.Count; i++)
            {
                rooms.Add(_rooms[ids[i]]);
            }
            return rooms;
        }

        internal void Add(RoomState room)
        {
            _rooms[room.RoomId] = room;
            for (int i = 0; i < room.Members.Count; i++)
            {
                _roomByAccount[room.Members[i].AccountId] = room.RoomId;
            }
        }

        internal void Remove(int roomId)
        {
            RoomState room;
            if (!_rooms.TryGetValue(roomId, out room))
            {
                return;
            }
            for (int i = 0; i < room.Members.Count; i++)
            {
                _roomByAccount.Remove(room.Members[i].AccountId);
            }
            _rooms.Remove(roomId);
        }

        internal void IndexMember(long accountId, int roomId)
        {
            _roomByAccount[accountId] = roomId;
        }

        internal void UnindexMember(long accountId)
        {
            _roomByAccount.Remove(accountId);
        }

        internal ulong BumpListRevision()
        {
            return ++_listRevision;
        }
    }
}
