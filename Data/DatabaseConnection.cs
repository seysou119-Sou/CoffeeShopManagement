using Microsoft.Data.Sqlite;

namespace CoffeeShopManagement.Data
{
    public static class DatabaseConnection
    {
        private static readonly string connectionString =
            "Data Source=CoffeeShopDB.db";

        /// <summary>
        /// Returns a new, closed SqliteConnection with foreign keys enabled
        /// once opened.
        /// </summary>
        public static SqliteConnection GetConnection()
        {
            var connection = new SqliteConnection(connectionString);
            // Ensure FK enforcement on every new connection.
            connection.StateChange += (s, e) =>
            {
                if (e.CurrentState == System.Data.ConnectionState.Open)
                {
                    using var cmd = connection.CreateCommand();
                    cmd.CommandText = "PRAGMA foreign_keys = ON;";
                    cmd.ExecuteNonQuery();
                }
            };
            return connection;
        }
    }
}