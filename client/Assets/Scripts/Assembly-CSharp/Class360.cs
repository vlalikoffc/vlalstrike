using System.Collections.Generic;
using Vlbs.Protocol;

public static class Class360
{
    public const int MaxMembers = 20;
    public const int MinTagLength = 1;
    public const int MaxTagLength = 6;
    public const int MinNameLength = 2;
    public const int MaxNameLength = 15;

    // Поля оставлены для MonoBehaviour116 из сцены: он подсвечивает лидера по number883.
    public static int number883;
    public static string text276;
    public static string text277;
    public static List<int> listOfNumber16;

    public static VlbsClanSnapshot Clan
    {
        get { return VlbsSocialStore.Clan; }
    }

    public static bool InClan
    {
        get
        {
            VlbsClanSnapshot clan = VlbsSocialStore.Clan;
            return clan != null && clan.InClan;
        }
    }

    public static void RefreshFromStore()
    {
        VlbsClanSnapshot clan = VlbsSocialStore.Clan;
        if (listOfNumber16 == null)
        {
            listOfNumber16 = new List<int>();
        }
        listOfNumber16.Clear();
        if (clan == null || !clan.InClan)
        {
            number883 = 0;
            text276 = string.Empty;
            text277 = string.Empty;
            return;
        }
        number883 = clan.LeaderId;
        text276 = clan.Name ?? string.Empty;
        text277 = clan.Tag ?? string.Empty;
        VlbsClanMember[] members = clan.Members ?? new VlbsClanMember[0];
        for (int i = 0; i < members.Length; i++)
        {
            if (members[i] != null)
            {
                listOfNumber16.Add(members[i].AccountId);
            }
        }
    }

    public static string DisplayTitle(VlbsClanSnapshot clan)
    {
        if (clan == null || !clan.InClan)
        {
            return string.Empty;
        }
        string tag = clan.Tag ?? string.Empty;
        string name = clan.Name ?? string.Empty;
        if (string.IsNullOrEmpty(tag))
        {
            return name;
        }
        if (string.IsNullOrEmpty(name))
        {
            return tag;
        }
        return tag + " " + name;
    }

    public static bool IsLeader(int accountId)
    {
        VlbsClanSnapshot clan = VlbsSocialStore.Clan;
        return clan != null && clan.InClan && accountId != 0 && clan.LeaderId == accountId;
    }

    public static bool IsMember(int accountId)
    {
        VlbsClanSnapshot clan = VlbsSocialStore.Clan;
        if (clan == null || !clan.InClan || clan.Members == null)
        {
            return false;
        }
        for (int i = 0; i < clan.Members.Length; i++)
        {
            VlbsClanMember member = clan.Members[i];
            if (member != null && member.AccountId == accountId)
            {
                return true;
            }
        }
        return false;
    }

    public static int MemberCount()
    {
        VlbsClanSnapshot clan = VlbsSocialStore.Clan;
        if (clan == null || clan.Members == null)
        {
            return 0;
        }
        int count = 0;
        for (int i = 0; i < clan.Members.Length; i++)
        {
            if (clan.Members[i] != null)
            {
                count++;
            }
        }
        return count;
    }

    public static bool TryValidateTag(string rawTag, out string tag)
    {
        tag = string.Empty;
        if (rawTag == null)
        {
            return false;
        }
        string trimmed = rawTag.Trim();
        if (trimmed.Length < MinTagLength || trimmed.Length > MaxTagLength)
        {
            return false;
        }
        char[] upper = new char[trimmed.Length];
        for (int i = 0; i < trimmed.Length; i++)
        {
            char symbol = char.ToUpperInvariant(trimmed[i]);
            bool isLetter = symbol >= 'A' && symbol <= 'Z';
            bool isDigit = symbol >= '0' && symbol <= '9';
            if (!isLetter && !isDigit)
            {
                return false;
            }
            upper[i] = symbol;
        }
        tag = new string(upper);
        return true;
    }

    public static bool TryValidateName(string rawName, out string name)
    {
        name = string.Empty;
        if (rawName == null)
        {
            return false;
        }
        string trimmed = rawName.Trim();
        if (trimmed.Length < MinNameLength || trimmed.Length > MaxNameLength)
        {
            return false;
        }
        for (int i = 0; i < trimmed.Length; i++)
        {
            char symbol = trimmed[i];
            bool isLetter = (symbol >= 'A' && symbol <= 'Z') || (symbol >= 'a' && symbol <= 'z');
            bool isDigit = symbol >= '0' && symbol <= '9';
            bool isSeparator = symbol == ' ' || symbol == '-';
            if (!isLetter && !isDigit && !isSeparator)
            {
                return false;
            }
        }
        name = trimmed;
        return true;
    }
}
