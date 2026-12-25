using System;

namespace Vlbs.Server.Match
{
    public sealed class MatchConfig
    {
        public const int DefaultTickRate = 50;
        public const int MinTickRate = 10;
        public const int MaxTickRate = 100;
        public const int DefaultMaxPlayers = 12;
        public const int MaxActors = 32;
        public const int DefaultInputHoldMs = 120;
        public const int MinInputHoldMs = 100;
        public const int MaxInputHoldMs = 150;
        public const int DefaultRoundsToWin = 5;
        public const int DefaultRoundSeconds = 180;
        public const int DefaultOfflineGraceSeconds = 30;

        public int RoomId;
        public int Mode;
        public string MapId = string.Empty;
        public string MapHash = string.Empty;
        public int TickRate = DefaultTickRate;
        public uint Seed;
        public int MaxPlayers = DefaultMaxPlayers;
        public int OnlyWeaponId;
        public bool Bomb2;
        public int RoundsToWin = DefaultRoundsToWin;
        public int RoundSeconds = DefaultRoundSeconds;
        public int InputHoldMs = DefaultInputHoldMs;
        public int OfflineGraceSeconds = DefaultOfflineGraceSeconds;

        public int InputHoldTicks
        {
            get { return Math.Max(1, (TickRate * InputHoldMs + 500) / 1000); }
        }

        public int OfflineGraceTicks
        {
            get { return Math.Max(1, TickRate * OfflineGraceSeconds); }
        }

        public void Validate()
        {
            if (string.IsNullOrWhiteSpace(MapId))
            {
                throw new ArgumentException("В MatchConfig не указана карта (MapId)");
            }
            if (string.IsNullOrWhiteSpace(MapHash))
            {
                throw new ArgumentException("В MatchConfig не указан хэш карты (MapHash)");
            }
            if (TickRate < MinTickRate || TickRate > MaxTickRate)
            {
                throw new ArgumentOutOfRangeException(nameof(TickRate),
                    "Частота тика " + TickRate + " вне диапазона " + MinTickRate + ".." + MaxTickRate);
            }
            if (MaxPlayers < 1 || MaxPlayers > MaxActors)
            {
                throw new ArgumentOutOfRangeException(nameof(MaxPlayers),
                    "Лимит игроков " + MaxPlayers + " вне диапазона 1.." + MaxActors);
            }
            if (InputHoldMs < MinInputHoldMs || InputHoldMs > MaxInputHoldMs)
            {
                throw new ArgumentOutOfRangeException(nameof(InputHoldMs),
                    "Удержание ввода " + InputHoldMs + " мс вне диапазона "
                    + MinInputHoldMs + ".." + MaxInputHoldMs + " мс");
            }
            if (RoundsToWin < 1 || RoundsToWin > 99)
            {
                throw new ArgumentOutOfRangeException(nameof(RoundsToWin), "Число раундов до победы вне диапазона 1..99");
            }
            if (RoundSeconds < 1 || RoundSeconds > 3600)
            {
                throw new ArgumentOutOfRangeException(nameof(RoundSeconds), "Длительность раунда вне диапазона 1..3600 с");
            }
            if (OfflineGraceSeconds < 1 || OfflineGraceSeconds > 600)
            {
                throw new ArgumentOutOfRangeException(nameof(OfflineGraceSeconds), "Grace офлайна вне диапазона 1..600 с");
            }
        }
    }
}
