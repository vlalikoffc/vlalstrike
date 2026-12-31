using Vlbs.Protocol;

public static class VlbsErrorText
{
    public static string For(VlbsErrorCode code)
    {
        switch (code)
        {
            case VlbsErrorCode.NotAuthenticated: return VlbsLocalization.Get("menu_error_not_authenticated");
            case VlbsErrorCode.SessionExpired: return VlbsLocalization.Get("menu_error_not_authenticated");
            case VlbsErrorCode.ItemNotFound: return VlbsLocalization.Get("menu_error_item_not_found");
            case VlbsErrorCode.AlreadyOwned: return VlbsLocalization.Get("menu_error_already_owned");
            case VlbsErrorCode.InsufficientFunds: return VlbsLocalization.Get("menu_error_insufficient_funds");
            case VlbsErrorCode.NotOwned: return VlbsLocalization.Get("menu_error_not_owned");
            case VlbsErrorCode.Locked: return VlbsLocalization.Get("menu_error_locked");
            case VlbsErrorCode.Cooldown: return VlbsLocalization.Get("menu_error_cooldown");
            case VlbsErrorCode.BadState: return VlbsLocalization.Get("menu_error_bad_state");
            case VlbsErrorCode.NotAvailable: return VlbsLocalization.Get("menu_error_not_available");
            case VlbsErrorCode.RateLimited: return VlbsLocalization.Get("menu_error_rate_limit");
            case VlbsErrorCode.InvalidName: return VlbsLocalization.Get("menu_error_invalid_name");
            case VlbsErrorCode.UnknownAction: return VlbsLocalization.Get("social_error_unknown_action");
            case VlbsErrorCode.RoomNotFound: return VlbsLocalization.Get("room_error_not_found");
            case VlbsErrorCode.RoomFull: return VlbsLocalization.Get("room_error_full");
            case VlbsErrorCode.AlreadyInRoom: return VlbsLocalization.Get("room_error_already_in_room");
            case VlbsErrorCode.NotInRoom: return VlbsLocalization.Get("room_error_not_in_room");
            case VlbsErrorCode.NotRoomMaster: return VlbsLocalization.Get("room_error_not_master");
            case VlbsErrorCode.InvalidRoomSettings: return VlbsLocalization.Get("room_error_invalid_settings");
            case VlbsErrorCode.BadRoomPassword: return VlbsLocalization.Get("room_error_bad_password");
            case VlbsErrorCode.RoomLocked: return VlbsLocalization.Get("room_error_locked");
            case VlbsErrorCode.RoomLimitReached: return VlbsLocalization.Get("room_error_limit_reached");
            case VlbsErrorCode.MatchUnavailable: return VlbsLocalization.Get("room_error_match_unavailable");
            case VlbsErrorCode.NotAdmin: return VlbsLocalization.Get("room_error_not_admin");
            case VlbsErrorCode.CustomMapForbidden: return VlbsLocalization.Get("room_error_custom_map_forbidden");
            case VlbsErrorCode.RoomPasswordRequired: return VlbsLocalization.Get("room_error_password_required");
            case VlbsErrorCode.RoomClosed: return VlbsLocalization.Get("room_error_room_closed");
            case VlbsErrorCode.InvalidRoomFilter: return VlbsLocalization.Get("room_error_invalid_filter");
            case VlbsErrorCode.RelayForbidden: return VlbsLocalization.Get("room_error_relay_forbidden");
            case VlbsErrorCode.SnapshotTooLarge: return VlbsLocalization.Get("room_error_snapshot_too_large");
            case VlbsErrorCode.RoomNameTaken: return VlbsLocalization.Get("room_error_name_taken");
            case VlbsErrorCode.NotAllowed: return VlbsLocalization.Get("social_error_not_allowed");
            case VlbsErrorCode.PlayerNotFound: return VlbsLocalization.Get("social_error_player_not_found");
            case VlbsErrorCode.AlreadyFriends: return VlbsLocalization.Get("social_error_already_friends");
            case VlbsErrorCode.FriendListFull: return VlbsLocalization.Get("social_error_friend_list_full");
            case VlbsErrorCode.AlreadyRequested: return VlbsLocalization.Get("social_error_already_requested");
            case VlbsErrorCode.RequestNotFound: return VlbsLocalization.Get("social_error_request_not_found");
            case VlbsErrorCode.AlreadyInClan: return VlbsLocalization.Get("social_error_already_in_clan");
            case VlbsErrorCode.NotInClan: return VlbsLocalization.Get("social_error_not_in_clan");
            case VlbsErrorCode.ClanTagTaken: return VlbsLocalization.Get("social_error_clan_tag_taken");
            case VlbsErrorCode.ClanFull: return VlbsLocalization.Get("social_error_clan_full");
            case VlbsErrorCode.NotClanLeader: return VlbsLocalization.Get("social_error_not_clan_leader");
            case VlbsErrorCode.InviteNotFound: return VlbsLocalization.Get("social_error_invite_not_found");
            case VlbsErrorCode.LeaderCannotLeave: return VlbsLocalization.Get("social_error_leader_cannot_leave");
            case VlbsErrorCode.MessageTooLong: return VlbsLocalization.Get("social_error_message_too_long");
            case VlbsErrorCode.InvalidText: return VlbsLocalization.Get("social_error_invalid_text");
            case VlbsErrorCode.InvalidTag: return VlbsLocalization.Get("social_error_invalid_tag");
            default: return VlbsLocalization.Get("menu_error_internal");
        }
    }

    public static string For(VlbsClientError error)
    {
        switch (error)
        {
            case VlbsClientError.Timeout: return VlbsLocalization.Get("menu_error_timeout");
            case VlbsClientError.Disconnected: return VlbsLocalization.Get("menu_error_disconnected");
            case VlbsClientError.Busy: return VlbsLocalization.Get("menu_error_busy");
            case VlbsClientError.BadResponse: return VlbsLocalization.Get("menu_error_bad_response");
            case VlbsClientError.ServerNotFound: return VlbsLocalization.Get("menu_error_not_connected");
            default: return VlbsLocalization.Get("menu_error_internal");
        }
    }

    public static string NotConnected()
    {
        return VlbsLocalization.Get("menu_error_not_connected");
    }
}
