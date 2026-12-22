using System;
using System.Security.Cryptography;
using Vlbs.Server.Security;
using Xunit;

namespace Vlbs.Tests
{
    public class SecurityTests
    {
        [Fact]
        public void PasswordHasher_HashesAndVerifies()
        {
            PasswordHasher hasher = new PasswordHasher(2000);
            PasswordHash first = hasher.Hash("secret1");
            PasswordHash second = hasher.Hash("secret1");

            Assert.Equal(16, first.Salt.Length);
            Assert.Equal(32, first.Hash.Length);
            Assert.Equal(2000, first.Iterations);
            Assert.NotEqual(Convert.ToBase64String(first.Salt), Convert.ToBase64String(second.Salt));
            Assert.NotEqual(Convert.ToBase64String(first.Hash), Convert.ToBase64String(second.Hash));
            Assert.True(hasher.Verify("secret1", first));
            Assert.True(hasher.Verify("secret1", second));
            Assert.False(hasher.Verify("secret2", first));
            Assert.False(hasher.Verify(null, first));
            Assert.False(hasher.Verify("secret1", null));
        }

        [Fact]
        public void PasswordHasher_RejectsCorruptedStoredHash()
        {
            PasswordHasher hasher = new PasswordHasher(2000);
            Assert.False(hasher.Verify("secret1", new PasswordHash { Salt = new byte[4], Hash = new byte[32], Iterations = 2000 }));
            Assert.False(hasher.Verify("secret1", new PasswordHash { Salt = new byte[16], Hash = new byte[4], Iterations = 2000 }));
            Assert.False(hasher.Verify("secret1", new PasswordHash { Salt = new byte[16], Hash = new byte[32], Iterations = 10 }));
            Assert.Throws<ArgumentOutOfRangeException>(() => new PasswordHasher(999));
        }

        [Theory]
        [InlineData("abc", true)]
        [InlineData("A-B_c9", true)]
        [InlineData("abcdefghijklmnop", true)]
        [InlineData("ab", false)]
        [InlineData("abcdefghijklmnopq", false)]
        [InlineData("a b c", false)]
        [InlineData("abc!", false)]
        [InlineData("абв", false)]
        [InlineData(null, false)]
        public void CredentialsValidator_Login(string login, bool expected)
        {
            Assert.Equal(expected, CredentialsValidator.IsValidLogin(login));
        }

        [Theory]
        [InlineData("123456", true)]
        [InlineData("pass word 1", true)]
        [InlineData("12345", false)]
        [InlineData("", false)]
        [InlineData(null, false)]
        [InlineData("12345\t", false)]
        public void CredentialsValidator_Password(string password, bool expected)
        {
            Assert.Equal(expected, CredentialsValidator.IsValidPassword(password));
        }

        [Fact]
        public void CredentialsValidator_DisplayName()
        {
            Assert.True(CredentialsValidator.IsValidDisplayName("Игрок 🚀"));
            Assert.False(CredentialsValidator.IsValidDisplayName(""));
            Assert.False(CredentialsValidator.IsValidDisplayName(null));
            Assert.False(CredentialsValidator.IsValidDisplayName(new string('a', 33)));
            Assert.False(CredentialsValidator.IsValidDisplayName("a\rb"));
        }

        [Fact]
        public void CredentialsValidator_NormalizesLogin()
        {
            Assert.Equal("player_1", CredentialsValidator.NormalizeLogin("Player_1"));
        }

        [Fact]
        public void TokenGenerator_ProducesUniqueHexTokensAndStableSha256()
        {
            string first = TokenGenerator.GenerateToken();
            string second = TokenGenerator.GenerateToken();
            Assert.Equal(64, first.Length);
            Assert.Matches("^[0-9a-f]{64}$", first);
            Assert.NotEqual(first, second);

            string hash = TokenGenerator.HashToken(first);
            Assert.Equal(64, hash.Length);
            Assert.Equal(hash, TokenGenerator.HashToken(first));
            Assert.Equal(Convert.ToHexString(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(first))).ToLowerInvariant(), hash);
        }
    }
}
