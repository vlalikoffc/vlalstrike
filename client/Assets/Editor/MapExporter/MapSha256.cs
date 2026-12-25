using System.Security.Cryptography;
using System.Text;

public static class MapSha256
{
    public static byte[] Hash(byte[] bytes)
    {
        using (SHA256 sha = SHA256.Create())
        {
            return sha.ComputeHash(bytes);
        }
    }

    public static string Hex(byte[] bytes)
    {
        byte[] hash = Hash(bytes);
        StringBuilder builder = new StringBuilder(hash.Length * 2);
        for (int i = 0; i < hash.Length; i++)
        {
            builder.Append(hash[i].ToString("x2"));
        }
        return builder.ToString();
    }
}
