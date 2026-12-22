using Vlbs.Protocol;

namespace Vlbs.Server.Auth
{
    public sealed class AuthOutcome
    {
        public bool Ok { get; set; }
        public VlbsErrorCode Error { get; set; }
        public string Token { get; set; } = string.Empty;
        public VlbsProfile Profile { get; set; } = new VlbsProfile();

        public static AuthOutcome Fail(VlbsErrorCode error)
        {
            return new AuthOutcome { Ok = false, Error = error };
        }

        public static AuthOutcome Success(string token, VlbsProfile profile)
        {
            return new AuthOutcome { Ok = true, Error = VlbsErrorCode.None, Token = token, Profile = profile };
        }

        public VlbsAuthResult ToResult()
        {
            return new VlbsAuthResult
            {
                Ok = Ok,
                ErrorCode = Error,
                Token = Token ?? string.Empty,
                Profile = Profile ?? new VlbsProfile()
            };
        }
    }
}
