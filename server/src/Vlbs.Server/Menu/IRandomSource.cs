using System;
using System.Security.Cryptography;

namespace Vlbs.Server.Menu
{
    public interface IRandomSource
    {
        int Next(int maxExclusive);
    }

    public sealed class SecureRandomSource : IRandomSource
    {
        public int Next(int maxExclusive)
        {
            if (maxExclusive <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(maxExclusive));
            }
            return RandomNumberGenerator.GetInt32(maxExclusive);
        }
    }
}
