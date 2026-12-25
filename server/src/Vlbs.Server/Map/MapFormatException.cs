using System;
using System.IO;

namespace Vlbs.Server.Map
{
    public sealed class MapFormatException : IOException
    {
        public string SourcePath { get; }
        public long Offset { get; }

        public MapFormatException(string message, string sourcePath, long offset = -1)
            : base(BuildMessage(message, sourcePath, offset))
        {
            SourcePath = sourcePath ?? string.Empty;
            Offset = offset;
        }

        private static string BuildMessage(string message, string sourcePath, long offset)
        {
            string location = string.IsNullOrEmpty(sourcePath) ? "<данные>" : sourcePath;
            if (offset < 0)
            {
                return "Карта " + location + ": " + message;
            }
            return "Карта " + location + " (смещение " + offset + "): " + message;
        }
    }
}
