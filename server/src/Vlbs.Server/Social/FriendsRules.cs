using System;
using Vlbs.Protocol;

namespace Vlbs.Server.Social
{
    public static class FriendsRules
    {
        public const int MaxFriends = 20;
        public const int MaxOutgoingRequests = 50;

        public static void CanonicalPair(long firstId, long secondId, out long lowId, out long highId)
        {
            lowId = Math.Min(firstId, secondId);
            highId = Math.Max(firstId, secondId);
        }

        public static VlbsErrorCode ValidateTarget(long selfId, long targetId)
        {
            if (targetId == selfId)
            {
                return VlbsErrorCode.BadState;
            }
            if (targetId <= 0)
            {
                return VlbsErrorCode.PlayerNotFound;
            }
            return VlbsErrorCode.None;
        }

        public static VlbsErrorCode CheckCanAddFriend(int firstFriendCount, int secondFriendCount)
        {
            if (firstFriendCount >= MaxFriends || secondFriendCount >= MaxFriends)
            {
                return VlbsErrorCode.FriendListFull;
            }
            return VlbsErrorCode.None;
        }

        public static bool IsOutgoingLimitReached(int outgoingCount)
        {
            return outgoingCount >= MaxOutgoingRequests;
        }
    }
}
