using System;
using System.Security.Cryptography;

namespace Vlbs.Server.Security
{
    public sealed class PasswordHash
    {
        public byte[] Salt { get; set; }
        public byte[] Hash { get; set; }
        public int Iterations { get; set; }
    }

    public sealed class PasswordHasher
    {
        public const int DefaultIterations = 100000;
        private const int SaltSize = 16;
        private const int HashSize = 32;

        private readonly int _iterations;

        public PasswordHasher(int iterations = DefaultIterations)
        {
            if (iterations < 1000)
            {
                throw new ArgumentOutOfRangeException(nameof(iterations));
            }
            _iterations = iterations;
        }

        public PasswordHash Hash(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
            byte[] hash = Derive(password, salt, _iterations);
            return new PasswordHash
            {
                Salt = salt,
                Hash = hash,
                Iterations = _iterations
            };
        }

        public bool Verify(string password, PasswordHash stored)
        {
            if (password == null || stored == null)
            {
                return false;
            }
            if (stored.Salt == null || stored.Hash == null || stored.Salt.Length != SaltSize)
            {
                return false;
            }
            if (stored.Iterations < 1000 || stored.Hash.Length != HashSize)
            {
                return false;
            }
            byte[] candidate = Derive(password, stored.Salt, stored.Iterations);
            return CryptographicOperations.FixedTimeEquals(candidate, stored.Hash);
        }

        private static byte[] Derive(string password, byte[] salt, int iterations)
        {
            return Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, HashSize);
        }
    }
}
