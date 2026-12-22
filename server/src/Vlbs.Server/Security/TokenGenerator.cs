using System;
using System.Security.Cryptography;
using System.Text;

namespace Vlbs.Server.Security
{
    public static class TokenGenerator
    {
        private const int TokenBytes = 32;

        public static string GenerateToken()
        {
            return ToHex(RandomNumberGenerator.GetBytes(TokenBytes));
        }

        public static string HashToken(string token)
        {
            byte[] digest = SHA256.HashData(Encoding.UTF8.GetBytes(token));
            return ToHex(digest);
        }

        private static string ToHex(byte[] bytes)
        {
            StringBuilder builder = new StringBuilder(bytes.Length * 2);
            for (int i = 0; i < bytes.Length; i++)
            {
                builder.Append(bytes[i].ToString("x2"));
            }
            return builder.ToString();
        }
    }
}
