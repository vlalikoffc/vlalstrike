using System;
using System.Collections.Generic;
using Vlbs.Protocol;

namespace Vlbs.Server.Rooms
{
    public sealed class RoomRules
    {
        public const byte MeetingMode = 20;
        public const byte OnlyMode = 12;
        public const uint AllModeMask = ((1u << 23) - 1) & ~(1u << 13);
        private const int MaxCustomModes = 32;
        public const byte MaxRound = 3;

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

        public static uint AvailableModeMask => AllModeMask;

        public bool IsAdmin(string login)
        {
            return !string.IsNullOrEmpty(login) && _admins.Contains(login.Trim());
        }

        public static bool IsKnownMode(byte mode)
        {
            return mode <= 22 && mode != 13;
        }

        internal VlbsErrorCode ValidateSettings(
            VlbsRoomSettings settings, out ParsedRoomSettings parsed)
        {
            parsed = null;
            if (settings == null)
            {
                return VlbsErrorCode.InvalidRoomSettings;
            }
            string name = Trim(settings.Name);
            if (name.Length < 1 || name.Length > VlbsConstants.MaxRoomNameLength || HasControl(name))
            {
                return VlbsErrorCode.InvalidRoomSettings;
            }
            byte mode = settings.Mode;
            if (!IsKnownMode(mode))
            {
                return VlbsErrorCode.InvalidRoomSettings;
            }
            string mapName = Trim(settings.Map);
            if (!IsValidMapName(mapName, false))
            {
                return VlbsErrorCode.InvalidRoomSettings;
            }
            string previousMap = Trim(settings.PreviousMap);
            if (!IsValidMapName(previousMap, true))
            {
                return VlbsErrorCode.InvalidRoomSettings;
            }
            string nextMap = Trim(settings.NextMap);
            if (!IsValidMapName(nextMap, true))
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
            if (settings.Round > MaxRound)
            {
                return VlbsErrorCode.InvalidRoomSettings;
            }
            int[] customModes = settings.C1 ?? Array.Empty<int>();
            if (customModes.Length > MaxCustomModes)
            {
                return VlbsErrorCode.InvalidRoomSettings;
            }
            string bundleUrl = settings.C3 ?? string.Empty;
            if (bundleUrl.Length > VlbsConstants.MaxStringBytes)
            {
                return VlbsErrorCode.InvalidRoomSettings;
            }
            parsed = new ParsedRoomSettings
            {
                Name = name,
                Mode = mode,
                Map = mapName,
                MaxPlayers = (byte)maxPlayers,
                Password = password,
                ClearPassword = settings.ClearPassword,
                IsOpen = !settings.Closed,
                OnlyWeaponId = settings.OnlyWeaponId,
                Bomb2 = settings.Bomb2,
                Round = settings.Round,
                PreviousMap = previousMap,
                NextMap = nextMap,
                Of = settings.Of,
                Ml = settings.Ml,
                C1 = (int[])customModes.Clone(),
                C2 = settings.C2,
                C3 = bundleUrl
            };
            return VlbsErrorCode.None;
        }

        internal VlbsErrorCode ValidateMapSettings(
            VlbsRoomSettings settings, out ParsedMapSettings parsed)
        {
            parsed = null;
            if (settings == null)
            {
                return VlbsErrorCode.InvalidRoomSettings;
            }
            string map = Trim(settings.Map);
            if (!IsValidMapName(map, false))
            {
                return VlbsErrorCode.InvalidRoomSettings;
            }
            string previousMap = Trim(settings.PreviousMap);
            if (!IsValidMapName(previousMap, true))
            {
                return VlbsErrorCode.InvalidRoomSettings;
            }
            string nextMap = Trim(settings.NextMap);
            if (!IsValidMapName(nextMap, true))
            {
                return VlbsErrorCode.InvalidRoomSettings;
            }
            parsed = new ParsedMapSettings
            {
                Map = map,
                PreviousMap = previousMap,
                NextMap = nextMap
            };
            return VlbsErrorCode.None;
        }

        internal VlbsErrorCode ValidateFilter(
            VlbsRoomFilter filter, out ParsedRoomFilter parsed)
        {
            parsed = new ParsedRoomFilter();
            if (filter == null)
            {
                return VlbsErrorCode.None;
            }
            if ((filter.ModeMask & ~AllModeMask) != 0)
            {
                return VlbsErrorCode.InvalidRoomFilter;
            }
            string mapName = Trim(filter.Map);
            if (mapName.Length > VlbsConstants.MaxMapNameLength || HasControl(mapName))
            {
                return VlbsErrorCode.InvalidRoomFilter;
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
            parsed.Map = mapName;
            parsed.ModeMask = filter.ModeMask;
            parsed.MaxPlayers = filter.MaxPlayers;
            parsed.MinPlayers = filter.MinPlayers;
            parsed.OpenOnly = filter.OpenOnly;
            parsed.NoPassword = filter.NoPassword;
            parsed.JoinableOnly = filter.JoinableOnly;
            return VlbsErrorCode.None;
        }

        internal bool Matches(RoomState room, ParsedRoomFilter filter)
        {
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
            if (filter.JoinableOnly && (!room.IsOpen || room.HasPassword || room.IsFull))
            {
                return false;
            }
            return true;
        }

        internal bool IsQuickJoinCandidate(RoomState room, ParsedRoomFilter filter)
        {
            return Matches(room, filter)
                && room.IsOpen
                && !room.HasPassword
                && !room.IsFull;
        }

        private static string Trim(string value)
        {
            return (value ?? string.Empty).Trim();
        }

        private static bool IsValidMapName(string map, bool allowEmpty)
        {
            if (map.Length == 0)
            {
                return allowEmpty;
            }
            return map.Length <= VlbsConstants.MaxMapNameLength && !HasControl(map);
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
    }
}
