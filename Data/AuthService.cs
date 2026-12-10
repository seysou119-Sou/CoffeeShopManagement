using Microsoft.Data.Sqlite;
using System;

namespace CoffeeShopManagement.Data
{
    public class AuthenticatedUser
    {
        public long UserId { get; set; }
        public string Username { get; set; } = "";
        public string Role { get; set; } = "";
    }

    public static class AuthService
    {
        /// <summary>
        /// Returns the authenticated user, or null if credentials are invalid.
        /// </summary>
        public static AuthenticatedUser? Login(string username, string password)
        {
            try
            {
                using var conn = DatabaseConnection.GetConnection();
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = @"
SELECT UserId, Username, PasswordHash, Salt, Role, IsActive
FROM Users WHERE Username = $u;";
                cmd.Parameters.AddWithValue("$u", username);

                using var reader = cmd.ExecuteReader();
                if (!reader.Read()) return null;

                bool isActive = reader.GetInt32(5) == 1;
                if (!isActive) return null;

                string hash = reader.GetString(2);
                string salt = reader.GetString(3);

                if (!DatabaseInitializer.VerifyPassword(password, salt, hash))
                    return null;

                return new AuthenticatedUser
                {
                    UserId = reader.GetInt64(0),
                    Username = reader.GetString(1),
                    Role = reader.GetString(4)
                };
            }
            catch (SqliteException ex)
            {
                throw new InvalidOperationException("Login failed.", ex);
            }
        }

        public static long CreateUser(string username, string password,
                                      string role, long employeeId = 0)
        {
            byte[] saltBytes = System.Security.Cryptography
                .RandomNumberGenerator.GetBytes(16);
            string salt = Convert.ToBase64String(saltBytes);
            string hash = DatabaseInitializer.HashPassword(password, saltBytes);

            using var conn = DatabaseConnection.GetConnection();
            conn.Open();
            using var tx = conn.BeginTransaction();
            try
            {
                long userId;
                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = tx;
                    cmd.CommandText = @"
INSERT INTO Users (Username, PasswordHash, Salt, Role)
VALUES ($u, $h, $s, $r);
SELECT last_insert_rowid();";
                    cmd.Parameters.AddWithValue("$u", username);
                    cmd.Parameters.AddWithValue("$h", hash);
                    cmd.Parameters.AddWithValue("$s", salt);
                    cmd.Parameters.AddWithValue("$r", role);
                    userId = (long)cmd.ExecuteScalar()!;
                }

                if (employeeId > 0)
                {
                    using var cmd = conn.CreateCommand();
                    cmd.Transaction = tx;
                    cmd.CommandText =
                        "UPDATE Employees SET UserId = $uid WHERE EmployeeId = $eid;";
                    cmd.Parameters.AddWithValue("$uid", userId);
                    cmd.Parameters.AddWithValue("$eid", employeeId);
                    cmd.ExecuteNonQuery();
                }

                tx.Commit();
                return userId;
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        public static void ChangePassword(long userId, string newPassword)
        {
            byte[] saltBytes = System.Security.Cryptography
                .RandomNumberGenerator.GetBytes(16);
            string salt = Convert.ToBase64String(saltBytes);
            string hash = DatabaseInitializer.HashPassword(newPassword, saltBytes);

            using var conn = DatabaseConnection.GetConnection();
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
UPDATE Users SET PasswordHash = $h, Salt = $s WHERE UserId = $id;";
            cmd.Parameters.AddWithValue("$h", hash);
            cmd.Parameters.AddWithValue("$s", salt);
            cmd.Parameters.AddWithValue("$id", userId);
            cmd.ExecuteNonQuery();
        }
    }
}