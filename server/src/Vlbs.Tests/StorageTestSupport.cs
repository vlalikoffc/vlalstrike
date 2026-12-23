using System;
using Microsoft.Data.Sqlite;
using Vlbs.Server.Security;

namespace Vlbs.Tests
{
    internal static class StorageTestSupport
    {
        public static SqliteConnection Open(string databasePath)
        {
            SqliteConnection connection = new SqliteConnection("Data Source=" + databasePath + ";Foreign Keys=True");
            connection.Open();
            return connection;
        }

        public static void Execute(string databasePath, string sql, Action<SqliteCommand> bind = null)
        {
            using SqliteConnection connection = Open(databasePath);
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = sql;
            bind?.Invoke(command);
            command.ExecuteNonQuery();
        }

        public static long Scalar(string databasePath, string sql, Action<SqliteCommand> bind = null)
        {
            using SqliteConnection connection = Open(databasePath);
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = sql;
            bind?.Invoke(command);
            return Convert.ToInt64(command.ExecuteScalar());
        }

        public static long InsertAccount(
            string databasePath,
            string login,
            long money,
            long gold,
            bool starterGranted,
            long revision = 0)
        {
            PasswordHash password = new PasswordHasher(1000).Hash("secret1");
            using SqliteConnection connection = Open(databasePath);
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = @"
INSERT INTO accounts (login, login_lower, display_name, password_salt, password_hash, password_iterations,
                      money, gold, created_at, starter_granted, revision)
VALUES ($login, $loginLower, $displayName, $salt, $hash, $iterations, $money, $gold, 100, $starterGranted, $revision);";
            command.Parameters.AddWithValue("$login", login);
            command.Parameters.AddWithValue("$loginLower", login.ToLowerInvariant());
            command.Parameters.AddWithValue("$displayName", login);
            command.Parameters.AddWithValue("$salt", Convert.ToBase64String(password.Salt));
            command.Parameters.AddWithValue("$hash", Convert.ToBase64String(password.Hash));
            command.Parameters.AddWithValue("$iterations", password.Iterations);
            command.Parameters.AddWithValue("$money", money);
            command.Parameters.AddWithValue("$gold", gold);
            command.Parameters.AddWithValue("$starterGranted", starterGranted ? 1 : 0);
            command.Parameters.AddWithValue("$revision", revision);
            command.ExecuteNonQuery();
            using SqliteCommand idCommand = connection.CreateCommand();
            idCommand.CommandText = "SELECT last_insert_rowid();";
            return (long)idCommand.ExecuteScalar();
        }

        public static long AccountCount(string databasePath, string table)
        {
            return Scalar(databasePath, "SELECT COUNT(*) FROM " + table);
        }
    }
}
