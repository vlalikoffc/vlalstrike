using System.Globalization;

public static class VlbsServerListTexts
{
    public static string EditTitle
    {
        get { return Get("server_edit_title", "Редактировать сервер"); }
    }

    public static string EditConfirm
    {
        get { return Get("server_edit_confirm", "Сохранить"); }
    }

    public static string DeleteTitle
    {
        get { return Get("server_delete_title", "Удалить сервер"); }
    }

    public static string DeleteConfirm
    {
        get { return Get("server_delete_confirm", "Удалить"); }
    }

    public static string PingUnknown
    {
        get { return Get("server_ping_unknown", "Ping: —"); }
    }

    public static string PlayersUnknown
    {
        get { return Get("server_players_unknown", "–/–"); }
    }

    public static string DeleteMessage(string serverName)
    {
        string format = Get("server_delete_message", "Вы точно хотите удалить сервер \"{0}\"?");
        return string.Format(CultureInfo.InvariantCulture, format, serverName ?? string.Empty);
    }

    public static string FormatPing(int pingMs)
    {
        string format = Get("server_ping", "Ping: {0} ms");
        return string.Format(CultureInfo.InvariantCulture, format, pingMs);
    }

    private static string Get(string key, string fallback)
    {
        string value = VlbsLocalization.Get(key);
        return string.IsNullOrEmpty(value) || value == key ? fallback : value;
    }
}
