using System;
using Vlbs.Server.Security;
using Xunit;

namespace Vlbs.Tests
{
    public class RateLimiterTests
    {
        private static readonly DateTimeOffset Start = new DateTimeOffset(2026, 12, 22, 12, 0, 0, TimeSpan.Zero);

        [Fact]
        public void Allow_BlocksAfterLimitWithinWindow()
        {
            RateLimiter limiter = new RateLimiter(3, TimeSpan.FromSeconds(60));
            Assert.True(limiter.Allow("a", Start));
            Assert.True(limiter.Allow("a", Start.AddSeconds(1)));
            Assert.True(limiter.Allow("a", Start.AddSeconds(2)));
            Assert.False(limiter.Allow("a", Start.AddSeconds(3)));
            Assert.False(limiter.Allow("a", Start.AddSeconds(59)));
        }

        [Fact]
        public void Allow_ResetsAfterWindow()
        {
            RateLimiter limiter = new RateLimiter(2, TimeSpan.FromSeconds(60));
            Assert.True(limiter.Allow("a", Start));
            Assert.True(limiter.Allow("a", Start));
            Assert.False(limiter.Allow("a", Start.AddSeconds(30)));
            Assert.True(limiter.Allow("a", Start.AddSeconds(60)));
            Assert.True(limiter.Allow("a", Start.AddSeconds(61)));
            Assert.False(limiter.Allow("a", Start.AddSeconds(62)));
        }

        [Fact]
        public void Allow_TracksKeysIndependently()
        {
            RateLimiter limiter = new RateLimiter(1, TimeSpan.FromSeconds(60));
            Assert.True(limiter.Allow("a", Start));
            Assert.True(limiter.Allow("b", Start));
            Assert.False(limiter.Allow("a", Start));
            Assert.True(limiter.Allow(null, Start));
            Assert.False(limiter.Allow(null, Start));
        }

        [Fact]
        public void Allow_CleansUpOldEntries()
        {
            RateLimiter limiter = new RateLimiter(1, TimeSpan.FromSeconds(10));
            for (int i = 0; i < 300; i++)
            {
                Assert.True(limiter.Allow("old-" + i, Start));
            }
            Assert.True(limiter.Allow("fresh", Start.AddSeconds(100)));
            Assert.True(limiter.Allow("old-0", Start.AddSeconds(100)));
        }

        [Fact]
        public void Constructor_ValidatesArguments()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new RateLimiter(0));
            Assert.Throws<ArgumentOutOfRangeException>(() => new RateLimiter(1, TimeSpan.Zero));
        }
    }
}
