using System;
using System.Collections.Generic;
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
        public void RoomRules_MapCatalogAndKnownModes()
        {
            IReadOnlyList<string> maps = RoomRules.MapCatalog;
            HashSet<string> unique = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (string map in maps)
            {
                Assert.True(unique.Add(map), "duplicate map " + map);
            }
            Assert.Equal(68, maps.Count);
            Assert.Contains("Dust 2", maps);
            Assert.Contains("Battleforce", maps);
            Assert.Contains("Football", maps);
            Assert.Contains("Meeting", maps);
            Assert.Contains("Hill", maps);
            Assert.Contains("3000", maps);
            Assert.DoesNotContain("c1", maps);
            Assert.True(RoomRules.IsKnownMap("dust 2"));
            Assert.True(RoomRules.IsKnownMap(" DUST 2 "));
            Assert.False(RoomRules.IsKnownMap("Custom1"));
            Assert.False(RoomRules.IsKnownMap(""));

            foreach (byte mode in new byte[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 14, 15, 16, 18, 19, 20, 21, 22 })
            {
                Assert.True(RoomRules.IsKnownMode(mode), "mode " + mode);
            }
            foreach (byte mode in new byte[] { 13, 17, 23, 31, 32, 255 })
            {
                Assert.False(RoomRules.IsKnownMode(mode), "mode " + mode);
            }

            Assert.True(RoomRules.IsCustomMapName("c1"));
            Assert.True(RoomRules.IsCustomMapName("C2"));
            Assert.True(RoomRules.IsCustomMapName(" c3 "));
            Assert.True(RoomRules.IsCustomMapName("custom"));
            Assert.True(RoomRules.IsCustomMapName("CustomMap42"));
            Assert.False(RoomRules.IsCustomMapName("Dust 2"));
            Assert.False(RoomRules.IsCustomMapName(""));
            Assert.False(RoomRules.IsCustomMapName(null));
        }

        [Fact]
        public void AvailableModeMask_HidesMeetingAndBuildBattleFromRegularPlayers()
        {
            RoomService service = NewService(new[] { "Boss" });
            uint regular = service.AvailableModeMask("player");
            uint admin = service.AvailableModeMask("boss");
            Assert.Equal(0u, regular & (1u << 20));
            Assert.Equal(0u, admin & (1u << 17));
            Assert.Equal(0u, regular & (1u << 17));
            Assert.NotEqual(0u, admin & (1u << 20));
            Assert.True(service.IsAdmin("BOSS"));
            Assert.False(service.IsAdmin("player"));
        }

        [Fact]
        public void Create_MeetingOnlyAdmin()
        {
            RoomService service = NewService(new[] { "Boss" });
            VlbsRoomResponse regular = Send(service, 1, "player",
                RoomRequest(VlbsRoomAction.Create, 1, Settings("Сходка", 20, "Meeting", 12)));
            Assert.False(regular.Ok);
            Assert.Equal(VlbsErrorCode.NotAdmin, regular.ErrorCode);
            Assert.Equal(0, service.RoomCount);

            VlbsRoomResponse regularNormal = Send(service, 1, "player",
                RoomRequest(VlbsRoomAction.Create, 2, Settings("Обычная", 0, "Dust 2", 12)));
            Assert.True(regularNormal.Ok);
            Assert.Equal(1, service.RoomCount);

            VlbsRoomResponse admin = Send(service, 2, "boss",
                RoomRequest(VlbsRoomAction.Create, 3, Settings("Сходка", 20, "Meeting", 12)));
            Assert.True(admin.Ok);
            Assert.Equal(20, admin.Room.Summary.Mode);
            Assert.Equal("Meeting", admin.Room.Summary.Map);
            Assert.Equal(2, service.RoomCount);

            VlbsRoomResponse badMap = Send(service, 3, "boss",
                RoomRequest(VlbsRoomAction.Create, 4, Settings("Сходка2", 20, "Dust 2", 12)));
            Assert.Equal(VlbsErrorCode.InvalidRoomSettings, badMap.ErrorCode);

            VlbsRoomResponse buildBattle = Send(service, 3, "boss",
                RoomRequest(VlbsRoomAction.Create, 5, Settings("BB", 17, "Dust 2", 12)));
            Assert.Equal(VlbsErrorCode.InvalidRoomSettings, buildBattle.ErrorCode);
        }

        [Fact]
        public void Create_CustomMapsForbiddenAndLimitsValidated()
        {
            RoomService service = NewService();
            foreach (string map in new[] { "c1", "C2", "c3", "custom", "CustomMap" })
            {
                VlbsRoomResponse forbidden = Send(service, 1, "player",
                    RoomRequest(VlbsRoomAction.Create, 10, Settings("Своя", 0, map, 12)));
                Assert.False(forbidden.Ok);
                Assert.Equal(VlbsErrorCode.CustomMapForbidden, forbidden.ErrorCode);
            }

            VlbsRoomResponse unknownMap = Send(service, 1, "player",
                RoomRequest(VlbsRoomAction.Create, 11, Settings("Неизвестная", 0, "Nowhere", 12)));
            Assert.Equal(VlbsErrorCode.InvalidRoomSettings, unknownMap.ErrorCode);

            VlbsRoomResponse wrongModeMap = Send(service, 1, "player",
                RoomRequest(VlbsRoomAction.Create, 12, Settings("Футбол", 0, "Football", 12)));
            Assert.Equal(VlbsErrorCode.InvalidRoomSettings, wrongModeMap.ErrorCode);

            VlbsRoomResponse tooSmall = Send(service, 1, "player",
                RoomRequest(VlbsRoomAction.Create, 13, Settings("Малая", 0, "Dust 2", 3)));
            Assert.Equal(VlbsErrorCode.InvalidRoomSettings, tooSmall.ErrorCode);

            VlbsRoomResponse tooBig = Send(service, 1, "player",
                RoomRequest(VlbsRoomAction.Create, 14, Settings("Большая", 0, "Dust 2", 13)));
            Assert.Equal(VlbsErrorCode.InvalidRoomSettings, tooBig.ErrorCode);

            VlbsRoomResponse onlyTooBig = Send(service, 1, "player",
                RoomRequest(VlbsRoomAction.Create, 15, Settings("Only", 12, "Dust 2", 33)));
            Assert.Equal(VlbsErrorCode.InvalidRoomSettings, onlyTooBig.ErrorCode);

            VlbsRoomResponse standard = Send(service, 1, "player",
                RoomRequest(VlbsRoomAction.Create, 16, Settings("Стандарт", 0, "Dust 2", 4)));
            Assert.True(standard.Ok);

            VlbsRoomResponse only = Send(service, 2, "player2",
                RoomRequest(VlbsRoomAction.Create, 17, Settings("Only32", 12, "Dust 2", 32)));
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

            VlbsRoomResponse unicode = CreateWith(service,
                Settings(new string('Я', 32), 0, "Dust 2", 12));
            Assert.True(unicode.Ok);
            Assert.Equal(32, unicode.Room.Summary.Name.Length);

            VlbsRoomResponse unknown = Send(service, 2, "player2",
                new VlbsRoomRequest { RequestId = 23, Action = 200 });
            Assert.False(unknown.Ok);
            Assert.Equal(VlbsErrorCode.UnknownAction, unknown.ErrorCode);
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
