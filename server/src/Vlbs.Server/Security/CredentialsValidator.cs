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

        public static bool IsValidDisplayName(string displayName)
        {
            if (string.IsNullOrEmpty(displayName) || displayName.Length > VlbsConstants.MaxDisplayNameLength)
            {
                return false;
            }
            for (int i = 0; i < displayName.Length; i++)
            {
                if (char.IsControl(displayName[i]))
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
