using Vlbs.Protocol;

namespace Vlbs.Server.Security
{
    public static class CredentialsValidator
    {
        public static bool IsValidLogin(string login)
        {
            if (login == null || login.Length < VlbsConstants.MinLoginLength || login.Length > VlbsConstants.MaxLoginLength)
            {
                return false;
            }
            for (int i = 0; i < login.Length; i++)
            {
                char c = login[i];
                bool isLetter = (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z');
                bool isDigit = c >= '0' && c <= '9';
                if (!isLetter && !isDigit && c != '_' && c != '-')
                {
                    return false;
                }
            }
            return true;
        }

        public static bool IsValidPassword(string password)
        {
            if (password == null)
            {
                return false;
            }
            if (password.Length < VlbsConstants.MinPasswordLength || password.Length > VlbsConstants.MaxPasswordLength)
            {
                return false;
            }
            for (int i = 0; i < password.Length; i++)
            {
                if (char.IsControl(password[i]))
                {
                    return false;
                }
            }
            return true;
        }

        public const int MinDisplayNameLength = 2;

        public static bool IsValidDisplayName(string displayName)
        {
            if (displayName == null)
            {
                return false;
            }
            string trimmed = displayName.Trim();
            if (trimmed.Length < MinDisplayNameLength || trimmed.Length > VlbsConstants.MaxDisplayNameLength)
            {
                return false;
            }
            for (int i = 0; i < trimmed.Length; i++)
            {
                char c = trimmed[i];
                if (char.IsControl(c))
                {
                    return false;
                }
                // Двоеточие ломает формат чата «Имя: текст», скобки — разметку NGUI.
                if (c == ':' || c == '[' || c == ']' || c == '<' || c == '>')
                {
                    return false;
                }
            }
            return true;
        }

        public static string NormalizeLogin(string login)
        {
            return login.ToLowerInvariant();
        }
    }
}
