using System.IO;
using Microsoft.Data.Sqlite;

namespace Vlbs.Server.Storage
{
    internal static class SqliteDatabase
    {
        public static string BuildConnectionString(string databasePath)
        {
            string fullPath = Path.GetFullPath(databasePath);
            string directory = Path.GetDirectoryName(fullPath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }
            return "Data Source=" + fullPath + ";Foreign Keys=True;Default Timeout=5";
        }

        public static SqliteConnection Open(string connectionString)
        {
            SqliteConnection connection = new SqliteConnection(connectionString);
            connection.Open();
            return connection;
        }
    }
}
