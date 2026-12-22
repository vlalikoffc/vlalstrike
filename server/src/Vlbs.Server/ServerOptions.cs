using System;
using System.Globalization;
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
            if (MaxPlayers < 1 || MaxPlayers > 1024)
            {
                throw new ArgumentException("Max players must be in range 1..1024");
            }
            if (TickDelayMs < 1 || TickDelayMs > 1000)
            {
                throw new ArgumentException("Tick delay must be in range 1..1000 ms");
            }
        }

        public static string Usage =>
            "Usage: Vlbs.Server [--port 14883] [--db data/vlbs.db] [--name \"VLBS Server\"] [--max-players 64]";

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
    }

    public sealed class HelpRequestedException : Exception
    {
    }
}
