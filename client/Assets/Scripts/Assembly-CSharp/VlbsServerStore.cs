using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using Vlbs.Protocol;

[Serializable]
public sealed class VlbsServerEntry
{
    public string Host = string.Empty;
    public int Port = VlbsConstants.DefaultPort;
    public string Name = string.Empty;

    public string Key
    {
        get { return Host + ":" + Port; }
    }
}

[Serializable]
public sealed class VlbsServerListData
{
    public List<VlbsServerEntry> Servers = new List<VlbsServerEntry>();
}

public static class VlbsServerStore
{
    private const string ServersKey = "vlbs_servers";
    private const string LegacyTokenKey = "vlbs_token";
    private const string LegacyLoginKey = "vlbs_login";
    private const string TokenPrefix = "vlbs_token_";
    private const string LoginPrefix = "vlbs_login_";

    public static List<VlbsServerEntry> Load()
    {
        List<VlbsServerEntry> servers = new List<VlbsServerEntry>();
        string json = PlayerPrefs.GetString(ServersKey, string.Empty);
        if (string.IsNullOrEmpty(json))
        {
            return servers;
        }
        VlbsServerListData data = null;
        try
        {
            data = JsonUtility.FromJson<VlbsServerListData>(json);
        }
        catch (Exception exception)
        {
            Debug.LogWarning("[VLBS] Failed to read server list: " + exception.Message);
            return servers;
        }
        if (data == null || data.Servers == null)
        {
            return servers;
        }
        for (int i = 0; i < data.Servers.Count; i++)
        {
            VlbsServerEntry entry = data.Servers[i];
            if (entry == null || string.IsNullOrEmpty(entry.Host) || entry.Port < 1 || entry.Port > 65535)
            {
                continue;
            }
            if (ContainsKey(servers, entry.Key))
            {
                continue;
            }
            if (string.IsNullOrEmpty(entry.Name))
            {
                entry.Name = entry.Host + ":" + entry.Port;
            }
            servers.Add(entry);
        }
        return servers;
    }

    public static bool Add(VlbsServerEntry entry)
    {
        if (entry == null || string.IsNullOrEmpty(entry.Host) || entry.Port < 1 || entry.Port > 65535)
        {
            return false;
        }
        List<VlbsServerEntry> servers = Load();
        if (ContainsKey(servers, entry.Key))
        {
            return false;
        }
        servers.Add(entry);
        Save(servers);
        return true;
    }

    public static bool Contains(string host, int port)
    {
        return ContainsKey(Load(), host + ":" + port);
    }

    public static bool Update(VlbsServerEntry original, VlbsServerEntry updated)
    {
        if (original == null || updated == null || string.IsNullOrEmpty(updated.Host)
            || updated.Port < 1 || updated.Port > 65535)
        {
            return false;
        }
        List<VlbsServerEntry> servers = Load();
        int index = FindIndex(servers, original.Key);
        if (index < 0)
        {
            return false;
        }
        bool keyChanged = updated.Key != original.Key;
        if (keyChanged && ContainsKey(servers, updated.Key))
        {
            return false;
        }
        if (string.IsNullOrEmpty(updated.Name))
        {
            updated.Name = updated.Host + ":" + updated.Port;
        }
        if (keyChanged)
        {
            MoveCredentials(original, updated);
        }
        servers[index] = updated;
        Save(servers);
        return true;
    }

    public static bool Delete(VlbsServerEntry entry)
    {
        if (entry == null)
        {
            return false;
        }
        List<VlbsServerEntry> servers = Load();
        int index = FindIndex(servers, entry.Key);
        if (index < 0)
        {
            return false;
        }
        servers.RemoveAt(index);
        Save(servers);
        PlayerPrefs.DeleteKey(TokenKey(entry));
        PlayerPrefs.DeleteKey(LoginKey(entry));
        PlayerPrefs.Save();
        return true;
    }

    public static string NextDefaultName()
    {
        int number = Load().Count + 1;
        return string.Format(CultureInfo.InvariantCulture, VlbsLocalization.Get("server_default_name"), number);
    }

    public static string GetToken(VlbsServerEntry entry)
    {
        string token = string.Empty;
        if (entry != null)
        {
            token = PlayerPrefs.GetString(TokenKey(entry), string.Empty);
        }
        if (token.Length == 0)
        {
            token = PlayerPrefs.GetString(LegacyTokenKey, string.Empty);
        }
        return token;
    }

    public static string GetLogin(VlbsServerEntry entry)
    {
        string login = string.Empty;
        if (entry != null)
        {
            login = PlayerPrefs.GetString(LoginKey(entry), string.Empty);
        }
        if (login.Length == 0)
        {
            login = PlayerPrefs.GetString(LegacyLoginKey, string.Empty);
        }
        return login;
    }

    public static void SaveCredentials(VlbsServerEntry entry, string token, string login)
    {
        if (entry == null)
        {
            return;
        }
        PlayerPrefs.SetString(TokenKey(entry), token ?? string.Empty);
        PlayerPrefs.SetString(LoginKey(entry), login ?? string.Empty);
        PlayerPrefs.DeleteKey(LegacyTokenKey);
        PlayerPrefs.DeleteKey(LegacyLoginKey);
        PlayerPrefs.Save();
    }

    public static void ClearServerToken(VlbsServerEntry entry)
    {
        if (entry == null)
        {
            return;
        }
        PlayerPrefs.DeleteKey(TokenKey(entry));
        PlayerPrefs.Save();
    }

    public static bool TryParseAddress(string text, out string host, out int port)
    {
        host = null;
        port = VlbsConstants.DefaultPort;
        if (string.IsNullOrEmpty(text))
        {
            return false;
        }
        string address = text.Trim();
        if (address.Length == 0)
        {
            return false;
        }
        int colon = address.IndexOf(':');
        if (colon >= 0)
        {
            if (address.IndexOf(':', colon + 1) >= 0)
            {
                return false;
            }
            string portText = address.Substring(colon + 1);
            address = address.Substring(0, colon).Trim();
            if (!TryParsePort(portText, out port))
            {
                return false;
            }
        }
        return TryParseIpv4(address, out host);
    }

    private static bool TryParsePort(string text, out int port)
    {
        port = 0;
        if (string.IsNullOrEmpty(text) || text.Length > 5)
        {
            return false;
        }
        for (int i = 0; i < text.Length; i++)
        {
            if (text[i] < '0' || text[i] > '9')
            {
                return false;
            }
        }
        if (text.Length > 1 && text[0] == '0')
        {
            return false;
        }
        if (!int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out port))
        {
            return false;
        }
        return port >= 1 && port <= 65535;
    }

    private static bool TryParseIpv4(string text, out string host)
    {
        host = null;
        if (string.IsNullOrEmpty(text))
        {
            return false;
        }
        string[] parts = text.Split('.');
        if (parts.Length != 4)
        {
            return false;
        }
        byte[] values = new byte[4];
        for (int i = 0; i < parts.Length; i++)
        {
            string part = parts[i];
            if (part.Length == 0 || part.Length > 3)
            {
                return false;
            }
            if (part.Length > 1 && part[0] == '0')
            {
                return false;
            }
            int value = 0;
            for (int j = 0; j < part.Length; j++)
            {
                char symbol = part[j];
                if (symbol < '0' || symbol > '9')
                {
                    return false;
                }
                value = value * 10 + (symbol - '0');
            }
            if (value > 255)
            {
                return false;
            }
            values[i] = (byte)value;
        }
        host = values[0] + "." + values[1] + "." + values[2] + "." + values[3];
        return true;
    }

    private static int FindIndex(List<VlbsServerEntry> servers, string key)
    {
        for (int i = 0; i < servers.Count; i++)
        {
            if (servers[i] != null && servers[i].Key == key)
            {
                return i;
            }
        }
        return -1;
    }

    private static void MoveCredentials(VlbsServerEntry original, VlbsServerEntry updated)
    {
        string tokenKey = TokenKey(original);
        string loginKey = LoginKey(original);
        string token = PlayerPrefs.GetString(tokenKey, string.Empty);
        string login = PlayerPrefs.GetString(loginKey, string.Empty);
        if (token.Length > 0)
        {
            PlayerPrefs.SetString(TokenKey(updated), token);
        }
        if (login.Length > 0)
        {
            PlayerPrefs.SetString(LoginKey(updated), login);
        }
        PlayerPrefs.DeleteKey(tokenKey);
        PlayerPrefs.DeleteKey(loginKey);
        PlayerPrefs.Save();
    }

    private static bool ContainsKey(List<VlbsServerEntry> servers, string key)
    {
        for (int i = 0; i < servers.Count; i++)
        {
            if (servers[i] != null && servers[i].Key == key)
            {
                return true;
            }
        }
        return false;
    }

    private static void Save(List<VlbsServerEntry> servers)
    {
        VlbsServerListData data = new VlbsServerListData { Servers = servers };
        PlayerPrefs.SetString(ServersKey, JsonUtility.ToJson(data));
        PlayerPrefs.Save();
    }

    private static string TokenKey(VlbsServerEntry entry)
    {
        return TokenPrefix + entry.Host + "_" + entry.Port;
    }

    private static string LoginKey(VlbsServerEntry entry)
    {
        return LoginPrefix + entry.Host + "_" + entry.Port;
    }
}
