using Vlbs.Protocol;

namespace Vlbs.Server.Social
{
    public static class ClanRules
    {
        public const int MaxMembers = 20;
        public const int MaxActiveInvites = 20;
        public const long InviteLifetimeSeconds = 24 * 60 * 60;
        public const long CreationCostGold = 250;

        public static VlbsErrorCode ValidateTag(string rawTag, out string tag)
        {
            tag = string.Empty;
            if (rawTag == null)
            {
                return VlbsErrorCode.InvalidTag;
            }
            string trimmed = rawTag.Trim();
            if (trimmed.Length < 1 || trimmed.Length > 6)
            {
                return VlbsErrorCode.InvalidTag;
            }
            char[] upper = new char[trimmed.Length];
            for (int i = 0; i < trimmed.Length; i++)
            {
                char symbol = char.ToUpperInvariant(trimmed[i]);
                bool isUpperLetter = symbol >= 'A' && symbol <= 'Z';
                bool isDigit = symbol >= '0' && symbol <= '9';
                if (!isUpperLetter && !isDigit)
                {
                    return VlbsErrorCode.InvalidTag;
                }
                upper[i] = symbol;
            }
            tag = new string(upper);
            return VlbsErrorCode.None;
        }

        public static VlbsErrorCode ValidateName(string rawName, out string name)
        {
            name = string.Empty;
            if (rawName == null)
            {
                return VlbsErrorCode.InvalidName;
            }
            string trimmed = rawName.Trim();
            if (trimmed.Length < 2 || trimmed.Length > 15)
            {
                return VlbsErrorCode.InvalidName;
            }
            for (int i = 0; i < trimmed.Length; i++)
            {
                char symbol = trimmed[i];
                bool isLetter = (symbol >= 'A' && symbol <= 'Z') || (symbol >= 'a' && symbol <= 'z');
                bool isDigit = symbol >= '0' && symbol <= '9';
                bool isSeparator = symbol == ' ' || symbol == '-';
                if (!isLetter && !isDigit && !isSeparator)
                {
                    return VlbsErrorCode.InvalidName;
                }
            }
            name = trimmed;
            return VlbsErrorCode.None;
        }
    }
}
