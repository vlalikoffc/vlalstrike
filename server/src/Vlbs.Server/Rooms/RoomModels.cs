using System;
using System.Collections.Generic;
using Vlbs.Protocol;
using Vlbs.Server.Relay;

namespace Vlbs.Server.Rooms
{
    internal sealed class RoomMember
    {
        public long AccountId;
        public string Name;
        public bool Online;
        public bool HasOfflineDeadline;
        public DateTimeOffset OfflineDeadline;
        public VlbsPropsData Props;
    }

    internal sealed class RoomState
    {
        public int RoomId;
        public string Name;
        public byte Mode;
        public string Map;
        public byte MaxPlayers;
        public string Password;
        public bool IsOpen;
        public bool InMatch { get; set; }
        public int OnlyWeaponId;
        public bool Bomb2;
        public byte Round;
        public string PreviousMap = string.Empty;
        public string NextMap = string.Empty;
        public bool Of = false;
        public byte Ml = 0;
        public int[] C1 = new int[0];
        public int C2 = 0;
        public string C3 = string.Empty;
        public long MasterAccountId;
        public ulong Revision;
        public DateTimeOffset LastSyncAt;
        public readonly List<RoomMember> Members = new List<RoomMember>();

        public bool HasPassword => !string.IsNullOrEmpty(Password);

        public bool IsFull => Members.Count >= MaxPlayers;

        public int OnlineCount
        {
            get
            {
                int count = 0;
                for (int i = 0; i < Members.Count; i++)
                {
                    if (Members[i].Online)
                    {
                        count++;
                    }
                }
                return count;
            }
        }

        public RoomMember FindMember(long accountId)
        {
            for (int i = 0; i < Members.Count; i++)
            {
                if (Members[i].AccountId == accountId)
                {
                    return Members[i];
                }
            }
            return null;
        }
    }

    internal sealed class ParsedRoomSettings
    {
        public string Name;
        public byte Mode;
        public string Map;
        public byte MaxPlayers;
        public string Password;
        public bool ClearPassword;
        public bool IsOpen;
        public int OnlyWeaponId;
        public bool Bomb2;
        public byte Round;
        public string PreviousMap = string.Empty;
        public string NextMap = string.Empty;
        public bool Of;
        public byte Ml;
        public int[] C1 = new int[0];
        public int C2;
        public string C3 = string.Empty;
    }

    internal sealed class ParsedMapSettings
    {
        public string Map;
        public string PreviousMap = string.Empty;
        public string NextMap = string.Empty;
    }

    internal sealed class ParsedRoomFilter
    {
        public uint ModeMask;
        public string Map = string.Empty;
        public byte MaxPlayers;
        public byte MinPlayers;
        public bool OpenOnly;
        public bool NoPassword;
        public bool JoinableOnly;
    }

    public sealed class RoomSyncTarget
    {
        public long AccountId { get; }
        public VlbsRoomSync Sync { get; }
        public int ExceptPeerId { get; }

        public RoomSyncTarget(long accountId, VlbsRoomSync sync, int exceptPeerId = -1)
        {
            AccountId = accountId;
            Sync = sync;
            ExceptPeerId = exceptPeerId;
        }
    }

    public sealed class RoomDispatch
    {
        public VlbsRoomResponse Response { get; }
        public IReadOnlyList<RoomSyncTarget> Syncs { get; }
        public VlbsRoomListPush ListPush { get; }
        public int ClosedRoomId { get; }
        public int MasterChangedRoomId { get; }
        public long MasterChangedAccountId { get; }
        public int ResyncRoomId { get; }

        public RoomDispatch(
            VlbsRoomResponse response,
            IReadOnlyList<RoomSyncTarget> syncs,
            VlbsRoomListPush listPush,
            int closedRoomId = 0,
            int masterChangedRoomId = 0,
            long masterChangedAccountId = 0,
            int resyncRoomId = 0)
        {
            Response = response;
            Syncs = syncs ?? Array.Empty<RoomSyncTarget>();
            ListPush = listPush;
            ClosedRoomId = closedRoomId;
            MasterChangedRoomId = masterChangedRoomId;
            MasterChangedAccountId = masterChangedAccountId;
            ResyncRoomId = resyncRoomId;
        }
    }
}
