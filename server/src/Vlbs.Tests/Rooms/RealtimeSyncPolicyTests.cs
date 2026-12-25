using System;
using System.Collections.Generic;
using Vlbs.Protocol;
using Vlbs.Server.Realtime;
using Xunit;

namespace Vlbs.Tests
{
    public class RealtimeSyncPolicyTests
    {
        private static readonly DateTimeOffset Start =
            new DateTimeOffset(2026, 12, 24, 12, 0, 0, TimeSpan.Zero);

        [Fact]
        public void Defaults_MatchRealtimeInvariant()
        {
            RealtimeSyncPolicy policy = new RealtimeSyncPolicy();
            Assert.Equal(2000, VlbsConstants.RealtimeSyncIntervalMs);
            Assert.Equal(6000, VlbsConstants.RealtimeStaleTimeoutMs);
            Assert.Equal(TimeSpan.FromMilliseconds(2000), policy.Interval);
            Assert.Equal(TimeSpan.FromMilliseconds(6000), policy.StaleTimeout);
        }

        [Fact]
        public void IsDue_ChecksIntervalAndClockBackwards()
        {
            RealtimeSyncPolicy policy = new RealtimeSyncPolicy();
            Assert.False(policy.IsDue(Start, Start.AddMilliseconds(1999)));
            Assert.True(policy.IsDue(Start, Start.AddMilliseconds(2000)));
            Assert.True(policy.IsDue(Start, Start.AddSeconds(5)));
            Assert.True(policy.IsDue(Start.AddSeconds(1), Start));
        }

        [Fact]
        public void RunDue_CallsRegisteredSourcesAtInterval()
        {
            RealtimeSyncPolicy policy = new RealtimeSyncPolicy();
            List<DateTimeOffset> calls = new List<DateTimeOffset>();
            policy.Register("profile", Start, now => calls.Add(now));
            Assert.True(policy.HasSource("profile"));

            policy.RunDue(Start);
            policy.RunDue(Start.AddMilliseconds(1999));
            Assert.Empty(calls);

            policy.RunDue(Start.AddMilliseconds(2000));
            Assert.Single(calls);
            Assert.Equal(Start.AddMilliseconds(2000), calls[0]);

            policy.RunDue(Start.AddMilliseconds(2500));
            Assert.Single(calls);

            policy.RunDue(Start.AddMilliseconds(4000));
            Assert.Equal(2, calls.Count);

            policy.MarkSent("profile", Start.AddMilliseconds(5000));
            policy.RunDue(Start.AddMilliseconds(6000));
            Assert.Equal(2, calls.Count);
            policy.RunDue(Start.AddMilliseconds(7000));
            Assert.Equal(3, calls.Count);

            Assert.True(policy.Unregister("profile"));
            Assert.False(policy.HasSource("profile"));
            Assert.False(policy.Unregister("profile"));
            policy.RunDue(Start.AddSeconds(20));
            Assert.Equal(3, calls.Count);
        }

        [Fact]
        public void Register_RejectsInvalidSourcesAndNames()
        {
            RealtimeSyncPolicy policy = new RealtimeSyncPolicy();
            policy.Register("social", Start, now => { });
            Assert.Throws<InvalidOperationException>(
                () => policy.Register("social", Start, now => { }));
            Assert.Throws<ArgumentException>(
                () => policy.Register(" ", Start, now => { }));
            Assert.Throws<ArgumentNullException>(
                () => policy.Register("chat", Start, null));
            Assert.Throws<InvalidOperationException>(
                () => policy.MarkSent("unknown", Start));
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new RealtimeSyncPolicy(TimeSpan.Zero));
        }
    }
}
