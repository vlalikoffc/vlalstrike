using System;
using System.Collections.Generic;
using Vlbs.Protocol;

namespace Vlbs.Server.Rooms
{
    public sealed class RoomRules
    {
        public const byte MeetingMode = 20;
        public const byte OnlyMode = 12;

        private const uint GeneralModeMask =
            (1u << 0) | (1u << 1) | (1u << 2) | (1u << 3) | (1u << 4)
            | (1u << 8) | (1u << 9) | (1u << 12) | (1u << 14) | (1u << 16)
            | (1u << 19) | (1u << 21) | (1u << 22);

        private static readonly uint RegularModeMask = GeneralModeMask
            | (1u << 5) | (1u << 6) | (1u << 7) | (1u << 10)
            | (1u << 11) | (1u << 15) | (1u << 18);

        private static readonly uint AllModeMask = RegularModeMask | (1u << MeetingMode);

        private sealed class MapDefinition
        {
            public string Name;
            public uint ModeMask;
        }

        private static readonly MapDefinition[] Maps = BuildMaps();
        private static readonly Dictionary<string, MapDefinition> MapIndex = BuildMapIndex();
        private static readonly string[] MapNames = BuildMapNames();
        private readonly HashSet<string> _admins = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        public RoomRules(IEnumerable<string> admins)
        {
            if (admins == null)
            {
                return;
            }
            foreach (string admin in admins)
            {
                if (!string.IsNullOrWhiteSpace(admin))
                {
                    _admins.Add(admin.Trim());
                }
            }
        }

        public static IReadOnlyList<string> MapCatalog => MapNames;

        public bool IsAdmin(string login)
        {
            return !string.IsNullOrEmpty(login) && _admins.Contains(login.Trim());
        }

        public uint AvailableModeMask(bool isAdmin)
        {
            return isAdmin ? AllModeMask : RegularModeMask;
        }

        public static bool IsKnownMode(byte mode)
        {
            return mode < 32 && (AllModeMask & (1u << mode)) != 0;
        }

        public static bool IsKnownMap(string map)
        {
            MapDefinition definition;
            return TryGetMap(map, out definition);
        }

        public static bool IsCustomMapName(string map)
        {
            if (string.IsNullOrWhiteSpace(map))
            {
                return false;
            }
            string value = map.Trim();
            if (value.Equals("c1", StringComparison.OrdinalIgnoreCase)
                || value.Equals("c2", StringComparison.OrdinalIgnoreCase)
                || value.Equals("c3", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
            return value.StartsWith("custom", StringComparison.OrdinalIgnoreCase);
        }

        internal VlbsErrorCode ValidateSettings(
            VlbsRoomSettings settings, bool isAdmin, out ParsedRoomSettings parsed)
        {
            parsed = null;
            if (settings == null)
            {
                return VlbsErrorCode.InvalidRoomSettings;
            }
            string name = (settings.Name ?? string.Empty).Trim();
            if (name.Length < 1 || name.Length > VlbsConstants.MaxRoomNameLength || HasControl(name))
            {
                return VlbsErrorCode.InvalidRoomSettings;
            }
            byte mode = settings.Mode;
            if (!IsKnownMode(mode))
            {
                return VlbsErrorCode.InvalidRoomSettings;
            }
            if (mode == MeetingMode && !isAdmin)
            {
                return VlbsErrorCode.NotAdmin;
            }
            string mapName = (settings.Map ?? string.Empty).Trim();
            if (mapName.Length < 1 || mapName.Length > VlbsConstants.MaxMapNameLength)
            {
                return VlbsErrorCode.InvalidRoomSettings;
            }
            if (IsCustomMapName(mapName))
            {
                return VlbsErrorCode.CustomMapForbidden;
            }
            MapDefinition map;
            if (!TryGetMap(mapName, out map) || (map.ModeMask & (1u << mode)) == 0)
            {
                return VlbsErrorCode.InvalidRoomSettings;
            }
            int maxPlayers = settings.MaxPlayers;
            int upper = mode == OnlyMode
                ? VlbsConstants.MaxRoomPlayers
                : VlbsConstants.StandardRoomPlayers;
            if (maxPlayers < VlbsConstants.MinRoomPlayers || maxPlayers > upper)
            {
                return VlbsErrorCode.InvalidRoomSettings;
            }
            string password = settings.Password ?? string.Empty;
            if (password.Length > VlbsConstants.MaxRoomPasswordLength)
            {
                return VlbsErrorCode.InvalidRoomSettings;
            }
            if (settings.ClearPassword && password.Length > 0)
            {
                return VlbsErrorCode.InvalidRoomSettings;
            }
            if (settings.OnlyWeaponId < 0)
            {
                return VlbsErrorCode.InvalidRoomSettings;
            }
            parsed = new ParsedRoomSettings
            {
                Name = name,
                Mode = mode,
                Map = map.Name,
                MaxPlayers = (byte)maxPlayers,
                Password = password,
                ClearPassword = settings.ClearPassword,
                IsOpen = !settings.Closed,
                OnlyWeaponId = settings.OnlyWeaponId,
                Bomb2 = settings.Bomb2
            };
            return VlbsErrorCode.None;
        }

        internal VlbsErrorCode ValidateFilter(
            VlbsRoomFilter filter, bool isAdmin, out ParsedRoomFilter parsed)
        {
            parsed = new ParsedRoomFilter();
            if (filter == null)
            {
                return VlbsErrorCode.None;
            }
            uint allowed = AvailableModeMask(isAdmin);
            if ((filter.ModeMask & ~allowed) != 0)
            {
                return VlbsErrorCode.InvalidRoomFilter;
            }
            string mapName = (filter.Map ?? string.Empty).Trim();
            if (mapName.Length > VlbsConstants.MaxMapNameLength)
            {
                return VlbsErrorCode.InvalidRoomFilter;
            }
            if (mapName.Length > 0)
            {
                if (IsCustomMapName(mapName))
                {
                    return VlbsErrorCode.CustomMapForbidden;
                }
                MapDefinition map;
                if (!TryGetMap(mapName, out map))
                {
                    return VlbsErrorCode.InvalidRoomFilter;
                }
                parsed.Map = map.Name;
            }
            if (filter.MinPlayers > VlbsConstants.MaxRoomPlayers
                || filter.MaxPlayers > VlbsConstants.MaxRoomPlayers)
            {
                return VlbsErrorCode.InvalidRoomFilter;
            }
            if (filter.MinPlayers > 0 && filter.MaxPlayers > 0
                && filter.MinPlayers > filter.MaxPlayers)
            {
                return VlbsErrorCode.InvalidRoomFilter;
            }
            parsed.ModeMask = filter.ModeMask;
            parsed.MaxPlayers = filter.MaxPlayers;
            parsed.MinPlayers = filter.MinPlayers;
            parsed.OpenOnly = filter.OpenOnly;
            parsed.NoPassword = filter.NoPassword;
            parsed.JoinableOnly = filter.JoinableOnly;
            return VlbsErrorCode.None;
        }

        internal bool Matches(RoomState room, ParsedRoomFilter filter, bool isAdmin)
        {
            if (room.Mode == MeetingMode && !isAdmin)
            {
                return false;
            }
            if (filter.ModeMask != 0 && (filter.ModeMask & (1u << room.Mode)) == 0)
            {
                return false;
            }
            if (filter.Map.Length > 0
                && !string.Equals(room.Map, filter.Map, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }
            if (filter.MinPlayers > 0 && room.MaxPlayers < filter.MinPlayers)
            {
                return false;
            }
            if (filter.MaxPlayers > 0 && room.MaxPlayers > filter.MaxPlayers)
            {
                return false;
            }
            if (filter.OpenOnly && !room.IsOpen)
            {
                return false;
            }
            if (filter.NoPassword && room.HasPassword)
            {
                return false;
            }
            if (filter.JoinableOnly
                && (!room.IsOpen || room.HasPassword || room.InMatch || room.IsFull))
            {
                return false;
            }
            return true;
        }

        internal bool IsQuickJoinCandidate(RoomState room, ParsedRoomFilter filter, bool isAdmin)
        {
            return Matches(room, filter, isAdmin)
                && room.IsOpen
                && !room.InMatch
                && !room.HasPassword
                && !room.IsFull;
        }

        private static bool HasControl(string value)
        {
            for (int i = 0; i < value.Length; i++)
            {
                if (char.IsControl(value[i]))
                {
                    return true;
                }
            }
            return false;
        }

        private static bool TryGetMap(string map, out MapDefinition definition)
        {
            if (string.IsNullOrWhiteSpace(map))
            {
                definition = null;
                return false;
            }
            return MapIndex.TryGetValue(map.Trim(), out definition);
        }

        private static MapDefinition[] BuildMaps()
        {
            List<MapDefinition> maps = new List<MapDefinition>();
            AddMaps(maps, new[]
            {
                "100HP", "3000", "Aim", "Apache", "Carnage", "Casta", "Compact", "District",
                "Dust 2", "Dust 2x2", "Dust", "Factory", "Gravity", "India", "Lenstown", "Mirage",
                "Nauts", "Office", "Pool", "Range", "Rast", "Sector", "Skyline", "Snow", "Storage",
                "Tecaza", "Turbine", "Upload", "Villa"
            }, GeneralModeMask);
            AddMaps(maps, new[]
            {
                "Better", "Eazy", "Fall", "Harder", "Jumpout", "Speed", "Stronger", "Trainer", "Various"
            }, 1u << 10);
            AddMaps(maps, new[]
            {
                "Ciald", "Delay", "Firati", "Fractal", "Grade", "Jacuda", "Journey", "Long", "Simple", "Stander"
            }, 1u << 5);
            AddMaps(maps, new[] { "Coliseum", "Labyrinth", "Pyramids" }, 1u << 11);
            AddMaps(maps, new[] { "Hill", "Military Range", "Rise" }, 1u << 6);
            AddMaps(maps, new[] { "Meeting" }, 1u << MeetingMode);
            AddMaps(maps, new[]
            {
                "50Traps", "BlockParty", "Football", "Hot Knife", "Push", "Spleef", "Tennis"
            }, 1u << 18);
            AddMaps(maps, new[] { "Deep", "Jet" }, 1u << 15);
            AddMaps(maps, new[] { "Battleforce", "Escape", "Playground", "Upland" }, 1u << 7);
            return maps.ToArray();
        }

        private static void AddMaps(List<MapDefinition> maps, string[] names, uint modeMask)
        {
            for (int i = 0; i < names.Length; i++)
            {
                maps.Add(new MapDefinition { Name = names[i], ModeMask = modeMask });
            }
        }

        private static Dictionary<string, MapDefinition> BuildMapIndex()
        {
            Dictionary<string, MapDefinition> index =
                new Dictionary<string, MapDefinition>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < Maps.Length; i++)
            {
                index[Maps[i].Name] = Maps[i];
            }
            return index;
        }

        private static string[] BuildMapNames()
        {
            string[] names = new string[Maps.Length];
            for (int i = 0; i < Maps.Length; i++)
            {
                names[i] = Maps[i].Name;
            }
            return names;
        }
    }
}
