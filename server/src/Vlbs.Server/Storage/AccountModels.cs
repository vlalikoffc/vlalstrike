using Vlbs.Server.Security;

namespace Vlbs.Server.Storage
{
    public sealed class Account
    {
        public long Id { get; set; }
        public string Login { get; set; }
        public string DisplayName { get; set; }
        public long Money { get; set; }
        public long Gold { get; set; }
        public long Xp { get; set; }
        public int Level { get; set; }
        public int Kills { get; set; }
        public int Deaths { get; set; }
        public int Headshots { get; set; }
        public long PlayTime { get; set; }
        public long Revision { get; set; }
        public bool StarterGranted { get; set; }
        public long LastNameChangeAt { get; set; }
        public long LastSeenAt { get; set; }
        public long SocialRevision { get; set; }
    }

    public sealed class AccountCredentials
    {
        public Account Account { get; set; }
        public PasswordHash Password { get; set; }
    }
}
