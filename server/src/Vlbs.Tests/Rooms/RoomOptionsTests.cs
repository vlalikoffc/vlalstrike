using System;
using Vlbs.Protocol;
using Vlbs.Server;
using Vlbs.Server.Rooms;
using Xunit;

namespace Vlbs.Tests
{
    public class RoomOptionsTests
    {
        private static readonly DateTimeOffset Now =
            new DateTimeOffset(2026, 12, 24, 12, 0, 0, TimeSpan.Zero);

        [Fact]
        public void Options_DefaultsMatchContract()
        {
            ServerOptions options = ServerOptions.Parse(Array.Empty<string>());
            Assert.Equal(1536, options.MaxPlayers);
            Assert.Equal(128, options.MaxRooms);
            Assert.Equal(30, options.RoomGraceSeconds);
            Assert.Equal(50, options.TickRate);
            Assert.Equal(1, options.SimWorkers);
            Assert.Equal(128, options.MaxBots);
            Assert.Equal(300, options.LagCompMs);
            Assert.Empty(options.Admins);
            Assert.False(options.IsAdmin("player"));
            Assert.Contains("--max-rooms 128", ServerOptions.Usage);
            Assert.Contains("--tick-rate 50", ServerOptions.Usage);
            Assert.Contains("--admins a,b", ServerOptions.Usage);
        }

        [Fact]
        public void Options_ParsesRoomAndMatchFlags()
        {
            ServerOptions options = ServerOptions.Parse(new[]
            {
                "--max-players", "4096",
                "--max-rooms", "64",
                "--room-grace-seconds", "15",
                "--tick-rate", "60",
                "--sim-workers", "2",
                "--max-bots", "32",
                "--lagcomp-ms", "250",
                "--admins", "Admin1, admin2"
            });
            Assert.Equal(4096, options.MaxPlayers);
            Assert.Equal(64, options.MaxRooms);
            Assert.Equal(15, options.RoomGraceSeconds);
            Assert.Equal(60, options.TickRate);
            Assert.Equal(2, options.SimWorkers);
            Assert.Equal(32, options.MaxBots);
            Assert.Equal(250, options.LagCompMs);
            Assert.Equal(new[] { "Admin1", "admin2" }, options.Admins);
            Assert.True(options.IsAdmin("admin1"));
            Assert.True(options.IsAdmin("  ADMIN2 "));
            Assert.False(options.IsAdmin("admin"));
            Assert.False(options.IsAdmin(null));
            Assert.False(options.IsAdmin(" "));
        }

        [Fact]
        public void Options_RejectsInvalidLimitsAndAdmins()
        {
            AssertInvalid("--max-players", "0");
            AssertInvalid("--max-players", "4097");
            AssertInvalid("--max-rooms", "0");
            AssertInvalid("--max-rooms", "129");
            AssertInvalid("--room-grace-seconds", "-1");
            AssertInvalid("--room-grace-seconds", "3601");
            AssertInvalid("--tick-rate", "0");
            AssertInvalid("--tick-rate", "201");
            AssertInvalid("--sim-workers", "0");
            AssertInvalid("--sim-workers", "65");
            AssertInvalid("--max-bots", "-1");
            AssertInvalid("--max-bots", "4097");
            AssertInvalid("--lagcomp-ms", "-1");
            AssertInvalid("--lagcomp-ms", "1001");
            AssertInvalid("--admins", "");
            AssertInvalid("--admins", " , ");
            AssertInvalid("--admins", "ab");
            AssertInvalid("--admins", "good,thisLoginIsWayTooLong");
            AssertInvalid("--admins");
        }

        [Fact]
        public void RoomRules_AllGameModesKnownWithoutMapCatalog()
        {
            Assert.Equal(((1u << 23) - 1) & ~(1u << 13), RoomRules.AllModeMask);
            Assert.Equal(RoomRules.AllModeMask, RoomRules.AvailableModeMask);
            int known = 0;
            for (int mode = 0; mode <= 22; mode++)
            {
                if (mode == 13)
                {
                    Assert.False(RoomRules.IsKnownMode((byte)mode), "mode " + mode);
                    continue;
                }
                Assert.True(RoomRules.IsKnownMode((byte)mode), "mode " + mode);
                known++;
            }
            Assert.Equal(22, known);
            Assert.True(RoomRules.IsKnownMode(17));
            Assert.True(RoomRules.IsKnownMode(20));
            foreach (byte mode in new byte[] { 23, 31, 32, 255 })
            {
                Assert.False(RoomRules.IsKnownMode(mode), "mode " + mode);
            }
        }

        [Fact]
        public void AvailableModeMask_AllowsAllModesForEveryone()
        {
            RoomService service = NewService(new[] { "Boss" });
            uint regular = service.AvailableModeMask;
            uint admin = service.AvailableModeMask;
            Assert.Equal(RoomRules.AllModeMask, regular);
            Assert.Equal(RoomRules.AllModeMask, admin);
            Assert.NotEqual(0u, regular & (1u << 20));
            Assert.NotEqual(0u, regular & (1u << 17));
            Assert.NotEqual(0u, admin & (1u << 20));
            Assert.Equal(0u, regular & (1u << 13));
            Assert.True(service.IsAdmin("BOSS"));
            Assert.False(service.IsAdmin("player"));
        }

        [Fact]
        public void Create_MeetingAndAnyModeAllowedForRegularPlayers()
        {
            RoomService service = NewService(new[] { "Boss" });
            VlbsRoomResponse meeting = Send(service, 1, "player",
                RoomRequest(VlbsRoomAction.Create, 1, Settings("Сходка", 20, "Meeting", 12)));
            Assert.True(meeting.Ok, "create failed: " + meeting.ErrorCode);
            Assert.Equal(20, meeting.Room.Summary.Mode);
            Assert.Equal("Meeting", meeting.Room.Summary.Map);

            VlbsRoomResponse meetingOtherMap = Send(service, 2, "player2",
                RoomRequest(VlbsRoomAction.Create, 2, Settings("Сходка 2", 20, "Dust 2", 12)));
            Assert.True(meetingOtherMap.Ok, "create failed: " + meetingOtherMap.ErrorCode);
            Assert.Equal("Dust 2", meetingOtherMap.Room.Summary.Map);

            VlbsRoomResponse buildBattle = Send(service, 3, "player3",
                RoomRequest(VlbsRoomAction.Create, 3, Settings("BB", 17, "Dust 2", 12)));
            Assert.True(buildBattle.Ok, "create failed: " + buildBattle.ErrorCode);
            Assert.Equal(17, buildBattle.Room.Summary.Mode);
            Assert.Equal(3, service.RoomCount);

            VlbsRoomResponse unknownMode = Send(service, 4, "player4",
                RoomRequest(VlbsRoomAction.Create, 4, Settings("Неизвестный", 13, "Dust 2", 12)));
            Assert.Equal(VlbsErrorCode.InvalidRoomSettings, unknownMode.ErrorCode);
        }

        [Fact]
        public void Create_CustomMapsAndLimitsValidated()
        {
            RoomService service = NewService();
            string[] maps = { "c1", "C2", "c3", "custom", "CustomMap", "Nowhere", "My Arena" };
            for (int i = 0; i < maps.Length; i++)
            {
                VlbsRoomResponse allowed = Send(service, 10 + i, "player" + i,
                    RoomRequest(VlbsRoomAction.Create, (ulong)(10 + i),
                        Settings("Своя " + i, 0, maps[i], 12)));
                Assert.True(allowed.Ok, "create failed for " + maps[i] + ": " + allowed.ErrorCode);
                Assert.Equal(maps[i], allowed.Room.Summary.Map);
            }
            VlbsRoomResponse football = Send(service, 30, "player30",
                RoomRequest(VlbsRoomAction.Create, 30, Settings("Футбол", 0, "Football", 12)));
            Assert.True(football.Ok);
            Assert.Equal("Football", football.Room.Summary.Map);

            VlbsRoomResponse emptyMap = Send(service, 31, "player31",
                RoomRequest(VlbsRoomAction.Create, 31, Settings("Пустая", 0, "   ", 12)));
            Assert.Equal(VlbsErrorCode.InvalidRoomSettings, emptyMap.ErrorCode);
            VlbsRoomResponse controlMap = Send(service, 32, "player32",
                RoomRequest(VlbsRoomAction.Create, 32, Settings("Контроль", 0, "Dust\n2", 12)));
            Assert.Equal(VlbsErrorCode.InvalidRoomSettings, controlMap.ErrorCode);

            VlbsRoomResponse tooSmall = Send(service, 33, "player33",
                RoomRequest(VlbsRoomAction.Create, 33, Settings("Малая", 0, "Dust 2", 3)));
            Assert.Equal(VlbsErrorCode.InvalidRoomSettings, tooSmall.ErrorCode);
            VlbsRoomResponse tooBig = Send(service, 34, "player34",
                RoomRequest(VlbsRoomAction.Create, 34, Settings("Большая", 0, "Dust 2", 13)));
            Assert.Equal(VlbsErrorCode.InvalidRoomSettings, tooBig.ErrorCode);
            VlbsRoomResponse onlyTooBig = Send(service, 35, "player35",
                RoomRequest(VlbsRoomAction.Create, 35, Settings("Only", 12, "Dust 2", 33)));
            Assert.Equal(VlbsErrorCode.InvalidRoomSettings, onlyTooBig.ErrorCode);

            VlbsRoomResponse standard = Send(service, 36, "player36",
                RoomRequest(VlbsRoomAction.Create, 36, Settings("Стандарт", 0, "Dust 2", 4)));
            Assert.True(standard.Ok);
            VlbsRoomResponse only = Send(service, 37, "player37",
                RoomRequest(VlbsRoomAction.Create, 37, Settings("Only32", 12, "Dust 2", 32)));
            Assert.True(only.Ok);
            Assert.Equal(32, only.Room.Summary.MaxPlayers);
        }

        [Fact]
        public void Settings_ValidationBoundaries()
        {
            RoomService service = NewService();
            Assert.Equal(VlbsErrorCode.InvalidRoomSettings, CreateWith(service, Settings(null, 0, "Dust 2", 12)).ErrorCode);
            Assert.Equal(VlbsErrorCode.InvalidRoomSettings, CreateWith(service, Settings("   ", 0, "Dust 2", 12)).ErrorCode);
            Assert.Equal(VlbsErrorCode.InvalidRoomSettings, CreateWith(service,
                Settings(new string('A', 33), 0, "Dust 2", 12)).ErrorCode);
            Assert.Equal(VlbsErrorCode.InvalidRoomSettings, CreateWith(service,
                Settings("Плохое\nимя", 0, "Dust 2", 12)).ErrorCode);
            Assert.Equal(VlbsErrorCode.InvalidRoomSettings, CreateWith(service,
                Settings("ok", 0, new string('m', 65), 12)).ErrorCode);
            Assert.Equal(VlbsErrorCode.InvalidRoomSettings, CreateWith(service,
                Settings("ok", 0, "Dust 2", 12, new string('p', 33))).ErrorCode);

            VlbsRoomRequest clearAndSet = RoomRequest(VlbsRoomAction.Create, 20,
                Settings("ok", 0, "Dust 2", 12, "secret", false, true));
            Assert.Equal(VlbsErrorCode.InvalidRoomSettings,
                Send(service, 1, "player", clearAndSet).ErrorCode);

            VlbsRoomRequest negativeWeapon = RoomRequest(VlbsRoomAction.Create, 21,
                Settings("ok", 0, "Dust 2", 12));
            negativeWeapon.Settings.OnlyWeaponId = -1;
            Assert.Equal(VlbsErrorCode.InvalidRoomSettings,
                Send(service, 1, "player", negativeWeapon).ErrorCode);

            VlbsRoomRequest nullSettings = RoomRequest(VlbsRoomAction.Create, 22, null);
            Assert.Equal(VlbsErrorCode.InvalidRoomSettings,
                Send(service, 1, "player", nullSettings).ErrorCode);

            VlbsRoomRequest badPrevious = RoomRequest(VlbsRoomAction.Create, 25,
                Settings("ok", 0, "Dust 2", 12));
            badPrevious.Settings.PreviousMap = new string('m', 65);
            Assert.Equal(VlbsErrorCode.InvalidRoomSettings,
                Send(service, 1, "player", badPrevious).ErrorCode);
            VlbsRoomRequest badNext = RoomRequest(VlbsRoomAction.Create, 26,
                Settings("ok", 0, "Dust 2", 12));
            badNext.Settings.NextMap = "Mi\nrage";
            Assert.Equal(VlbsErrorCode.InvalidRoomSettings,
                Send(service, 1, "player", badNext).ErrorCode);
            VlbsRoomRequest badCustomModes = RoomRequest(VlbsRoomAction.Create, 27,
                Settings("ok", 0, "Dust 2", 12));
            badCustomModes.Settings.C1 = new int[33];
            Assert.Equal(VlbsErrorCode.InvalidRoomSettings,
                Send(service, 1, "player", badCustomModes).ErrorCode);
            VlbsRoomRequest badBundle = RoomRequest(VlbsRoomAction.Create, 28,
                Settings("ok", 0, "Dust 2", 12));
            badBundle.Settings.C3 = new string('u', VlbsConstants.MaxStringBytes + 1);
            Assert.Equal(VlbsErrorCode.InvalidRoomSettings,
                Send(service, 1, "player", badBundle).ErrorCode);

            VlbsRoomResponse unicode = CreateWith(service,
                Settings(new string('Я', 32), 0, "Dust 2", 12));
            Assert.True(unicode.Ok);
            Assert.Equal(32, unicode.Room.Summary.Name.Length);

            VlbsRoomResponse unknown = Send(service, 2, "player2",
                new VlbsRoomRequest { RequestId = 23, Action = 200 });
            Assert.False(unknown.Ok);
            Assert.Equal(VlbsErrorCode.UnknownAction, unknown.ErrorCode);

            VlbsRoomResponse startMatch = Send(service, 2, "player2",
                new VlbsRoomRequest { RequestId = 24, Action = 10 });
            Assert.False(startMatch.Ok);
            Assert.Equal(VlbsErrorCode.UnknownAction, startMatch.ErrorCode);
        }

        [Fact]
        public void SetSettings_MeetingModeCannotChangeThroughUpdate()
        {
            RoomService service = NewService(new[] { "Boss" });
            VlbsRoomResponse created = Send(service, 1, "boss",
                RoomRequest(VlbsRoomAction.Create, 1, Settings("Зал", 0, "Dust 2", 12)));
            Assert.True(created.Ok);
            int roomId = created.Room.Summary.RoomId;

            VlbsRoomResponse toMeeting = Send(service, 1, "boss",
                RoomRequest(VlbsRoomAction.SetSettings, 2,
                    Settings("Сходка", 20, "Meeting", 12), roomId));
            Assert.False(toMeeting.Ok);
            Assert.Equal(VlbsErrorCode.InvalidRoomSettings, toMeeting.ErrorCode);

            VlbsRoomResponse meeting = Send(service, 2, "boss",
                RoomRequest(VlbsRoomAction.Create, 3, Settings("Сходка", 20, "Meeting", 12)));
            Assert.True(meeting.Ok);
            int meetingId = meeting.Room.Summary.RoomId;
            VlbsRoomResponse fromMeeting = Send(service, 2, "boss",
                RoomRequest(VlbsRoomAction.SetSettings, 4,
                    Settings("Обычная", 0, "Dust 2", 12), meetingId));
            Assert.Equal(VlbsErrorCode.InvalidRoomSettings, fromMeeting.ErrorCode);

            VlbsRoomResponse rename = Send(service, 2, "boss",
                RoomRequest(VlbsRoomAction.SetSettings, 5,
                    Settings("Новое имя", 20, "Meeting", 12), meetingId));
            Assert.True(rename.Ok);
            Assert.Equal("Новое имя", rename.Room.Summary.Name);
        }

        private static RoomService NewService(string[] admins = null, int maxRooms = 128, int limit = 1000)
        {
            return new RoomService(
                new RoomRegistry(maxRooms),
                new RoomRules(admins),
                new RoomRateLimiter(limit, TimeSpan.FromSeconds(10)),
                TimeSpan.FromSeconds(30));
        }

        private static VlbsRoomResponse Send(
            RoomService service, long accountId, string login, VlbsRoomRequest request)
        {
            RoomDispatch dispatch = service.Handle(
                accountId, login, login, 100 + (int)accountId, request, Now);
            return dispatch.Response;
        }

        private static ulong _createRequestId = 100;

        private static VlbsRoomResponse CreateWith(RoomService service, VlbsRoomSettings settings)
        {
            return Send(service, 1, "player",
                RoomRequest(VlbsRoomAction.Create, (ulong)System.Threading.Interlocked.Increment(ref _createRequestId), settings));
        }

        private static VlbsRoomRequest RoomRequest(
            VlbsRoomAction action, ulong requestId, VlbsRoomSettings settings, int roomId = 0)
        {
            return new VlbsRoomRequest
            {
                RequestId = requestId,
                Action = (byte)action,
                RoomId = roomId,
                Settings = settings
            };
        }

        private static VlbsRoomSettings Settings(
            string name, byte mode, string map, byte maxPlayers,
            string password = "", bool closed = false, bool clearPassword = false)
        {
            return new VlbsRoomSettings
            {
                Name = name,
                Mode = mode,
                Map = map,
                MaxPlayers = maxPlayers,
                Password = password,
                Closed = closed,
                ClearPassword = clearPassword
            };
        }

        private static void AssertInvalid(params string[] args)
        {
            Assert.Throws<ArgumentException>(() => ServerOptions.Parse(args));
        }
    }
}
