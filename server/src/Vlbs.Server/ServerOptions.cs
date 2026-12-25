using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Vlbs.Protocol;

namespace Vlbs.Server
{
    public sealed class ServerOptions
    {
        public int Port { get; set; } = VlbsConstants.DefaultPort;
        public string DatabasePath { get; set; } = "data/vlbs.db";
        public string ServerName { get; set; } = VlbsConstants.DefaultServerName;
        public int MaxPlayers { get; set; } = VlbsConstants.DefaultMaxPlayers;
        public int TickDelayMs { get; set; } = 5;
        public int StartMoney { get; set; } = 999999;
        public int StartGold { get; set; } = 999999;
        public string IconPath { get; set; } = Path.Combine("data", "icon.jpg");
        public int MaxRooms { get; set; } = VlbsConstants.MaxRooms;
        public int RoomGraceSeconds { get; set; } = 30;
        public int TickRate { get; set; } = 50;
        public int SimWorkers { get; set; } = 1;
        public int MaxBots { get; set; } = 128;
        public int LagCompMs { get; set; } = 300;
        public string[] Admins { get; set; } = Array.Empty<string>();

        public bool IsAdmin(string login)
        {
            if (string.IsNullOrWhiteSpace(login) || Admins == null)
            {
                return false;
            }
            string candidate = login.Trim();
            for (int i = 0; i < Admins.Length; i++)
            {
                if (string.Equals(Admins[i], candidate, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }

        public static ServerOptions Parse(string[] args)
        {
            ServerOptions options = new ServerOptions();
            for (int i = 0; i < args.Length; i++)
            {
                string arg = args[i];
                if (arg == "--help" || arg == "-h")
                {
                    throw new HelpRequestedException();
                }
                if (arg == "--port")
                {
                    options.Port = ParseInt(ReadValue(args, ref i, arg), arg);
                }
                else if (arg == "--db")
                {
                    options.DatabasePath = ReadValue(args, ref i, arg);
                }
                else if (arg == "--name")
                {
                    options.ServerName = ReadValue(args, ref i, arg);
                }
                else if (arg == "--max-players")
                {
                    options.MaxPlayers = ParseInt(ReadValue(args, ref i, arg), arg);
                }
                else if (arg == "--start-money")
                {
                    options.StartMoney = ParseInt(ReadValue(args, ref i, arg), arg);
                }
                else if (arg == "--start-gold")
                {
                    options.StartGold = ParseInt(ReadValue(args, ref i, arg), arg);
                }
                else if (arg == "--icon")
                {
                    options.IconPath = ReadValue(args, ref i, arg);
                }
                else if (arg == "--max-rooms")
                {
                    options.MaxRooms = ParseInt(ReadValue(args, ref i, arg), arg);
                }
                else if (arg == "--room-grace-seconds")
                {
                    options.RoomGraceSeconds = ParseInt(ReadValue(args, ref i, arg), arg);
                }
                else if (arg == "--tick-rate")
                {
                    options.TickRate = ParseInt(ReadValue(args, ref i, arg), arg);
                }
                else if (arg == "--sim-workers")
                {
                    options.SimWorkers = ParseInt(ReadValue(args, ref i, arg), arg);
                }
                else if (arg == "--max-bots")
                {
                    options.MaxBots = ParseInt(ReadValue(args, ref i, arg), arg);
                }
                else if (arg == "--lagcomp-ms")
                {
                    options.LagCompMs = ParseInt(ReadValue(args, ref i, arg), arg);
                }
                else if (arg == "--admins")
                {
                    options.Admins = ParseAdmins(ReadValue(args, ref i, arg));
                }
                else
                {
                    throw new ArgumentException("Unknown argument: " + arg);
                }
            }
            options.Validate();
            return options;
        }

        public void Validate()
        {
            if (Port < 1 || Port > 65535)
            {
                throw new ArgumentException("Port must be in range 1..65535");
            }
            if (string.IsNullOrWhiteSpace(DatabasePath))
            {
                throw new ArgumentException("Database path is empty");
            }
            if (string.IsNullOrWhiteSpace(ServerName) || ServerName.Length > 64)
            {
                throw new ArgumentException("Server name must contain 1..64 characters");
            }
            if (MaxPlayers < 1 || MaxPlayers > VlbsConstants.MaxServerPlayers)
            {
                throw new ArgumentException(
                    "Max players must be in range 1.." + VlbsConstants.MaxServerPlayers);
            }
            if (TickDelayMs < 1 || TickDelayMs > 1000)
            {
                throw new ArgumentException("Tick delay must be in range 1..1000 ms");
            }
            if (StartMoney < 0)
            {
                throw new ArgumentException("Start money must be 0 or greater");
            }
            if (StartGold < 0)
            {
                throw new ArgumentException("Start gold must be 0 or greater");
            }
            if (string.IsNullOrWhiteSpace(IconPath))
            {
                throw new ArgumentException("Icon path is empty");
            }
            ValidateRooms();
            ValidateMatch();
        }

        private void ValidateRooms()
        {
            if (MaxRooms < 1 || MaxRooms > VlbsConstants.MaxRooms)
            {
                throw new ArgumentException(
                    "Max rooms must be in range 1.." + VlbsConstants.MaxRooms);
            }
            if (RoomGraceSeconds < 0 || RoomGraceSeconds > 3600)
            {
                throw new ArgumentException("Room grace seconds must be in range 0..3600");
            }
            string[] admins = Admins ?? Array.Empty<string>();
            for (int i = 0; i < admins.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(admins[i])
                    || admins[i].Length < VlbsConstants.MinLoginLength
                    || admins[i].Length > VlbsConstants.MaxLoginLength)
                {
                    throw new ArgumentException("Invalid admin login");
                }
            }
        }

        private void ValidateMatch()
        {
            if (TickRate < 1 || TickRate > 200)
            {
                throw new ArgumentException("Tick rate must be in range 1..200 Hz");
            }
            if (SimWorkers < 1 || SimWorkers > 64)
            {
                throw new ArgumentException("Sim workers must be in range 1..64");
            }
            if (MaxBots < 0 || MaxBots > VlbsConstants.MaxServerPlayers)
            {
                throw new ArgumentException(
                    "Max bots must be in range 0.." + VlbsConstants.MaxServerPlayers);
            }
            if (LagCompMs < 0 || LagCompMs > 1000)
            {
                throw new ArgumentException("Lag compensation must be in range 0..1000 ms");
            }
        }

        public static string Usage =>
            "Usage: Vlbs.Server [--port 14883] [--db data/vlbs.db] [--name \"VLBS Server\"] [--max-players 1536]"
            + " [--start-money 999999] [--start-gold 999999] [--icon data/icon.jpg]"
            + " [--max-rooms 128] [--room-grace-seconds 30] [--tick-rate 50] [--sim-workers 1]"
            + " [--max-bots 128] [--lagcomp-ms 300] [--admins a,b]";

        private static string ReadValue(string[] args, ref int index, string option)
        {
            if (index + 1 >= args.Length)
            {
                throw new ArgumentException("Missing value for " + option);
            }
            index++;
            return args[index];
        }

        private static int ParseInt(string text, string option)
        {
            int value;
            if (!int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out value))
            {
                throw new ArgumentException("Invalid integer for " + option + ": " + text);
            }
            return value;
        }

        private static string[] ParseAdmins(string text)
        {
            List<string> admins = new List<string>();
            string[] parts = (text ?? string.Empty).Split(',');
            for (int i = 0; i < parts.Length; i++)
            {
                string login = parts[i].Trim();
                if (login.Length == 0)
                {
                    continue;
                }
                if (login.Length < VlbsConstants.MinLoginLength
                    || login.Length > VlbsConstants.MaxLoginLength)
                {
                    throw new ArgumentException("Invalid admin login");
                }
                admins.Add(login);
            }
            if (admins.Count == 0)
            {
                throw new ArgumentException("Admin list is empty");
            }
            return admins.ToArray();
        }
    }

    public sealed class HelpRequestedException : Exception
    {
    }
}
