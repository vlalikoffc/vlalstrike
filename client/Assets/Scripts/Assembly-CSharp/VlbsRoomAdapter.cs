using ExitGames.Client.Photon;
using Vlbs.Protocol;

public sealed class VlbsRoomInfo : Class329
{
    public VlbsRoomSummary Summary { get; private set; }

    public VlbsRoomInfo(VlbsRoomSummary summary)
        : base(summary != null ? (summary.Name ?? string.Empty) : string.Empty, BuildProps(summary))
    {
        Summary = summary;
    }

    private static Hashtable BuildProps(VlbsRoomSummary summary)
    {
        Hashtable props = new Hashtable();
        if (summary == null)
        {
            return props;
        }
        props["g"] = (byte)summary.Mode;
        props["s"] = summary.Map ?? string.Empty;
        props["o"] = (byte)summary.OnlyWeaponId;
        props["p"] = summary.HasPassword ? "1" : string.Empty;
        props["of"] = false;
        props["ml"] = (byte)0;
        props[byte.MaxValue] = summary.MaxPlayers;
        props[(byte)252] = summary.PlayerCount;
        props[(byte)253] = summary.IsOpen;
        props[(byte)254] = true;
        return props;
    }
}

public static class VlbsRoomAdapter
{
    public static Class329[] BuildRoomInfos()
    {
        VlbsRoomSummary[] rooms = VlbsRoomStore.GetRooms();
        Class329[] result = new Class329[rooms.Length];
        for (int i = 0; i < rooms.Length; i++)
        {
            result[i] = new VlbsRoomInfo(rooms[i]);
        }
        return result;
    }

    public static bool TryGetSummary(Class329 room, out VlbsRoomSummary summary)
    {
        VlbsRoomInfo info = room as VlbsRoomInfo;
        if (info != null && info.Summary != null)
        {
            summary = info.Summary;
            return true;
        }
        summary = null;
        return false;
    }

    public static int GetRoomId(Class329 room)
    {
        VlbsRoomSummary summary;
        return TryGetSummary(room, out summary) ? summary.RoomId : 0;
    }
}
