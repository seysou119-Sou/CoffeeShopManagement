using Microsoft.Data.Sqlite;
using System.Collections.Generic;

namespace CoffeeShopManagement.Data
{
    public class Customer
    {
        public long CustomerId { get; set; }
        public string FullName { get; set; } = "";
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public int LoyaltyPoints { get; set; }
    }

    public static class CustomerRepository
    {
        public static long Insert(Customer c)
        {
            using var conn = DatabaseConnection.GetConnection();
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
INSERT INTO Customers (FullName, Phone, Email)
VALUES ($n, $p, $e);
SELECT last_insert_rowid();";
            cmd.Parameters.AddWithValue("$n", c.FullName);
            cmd.Parameters.AddWithValue("$p", (object?)c.Phone ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$e", (object?)c.Email ?? DBNull.Value);
            return (long)cmd.ExecuteScalar()!;
        }

        public static List<Customer> Search(string kw)
        {
            var list = new List<Customer>();
            using var conn = DatabaseConnection.GetConnection();
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
SELECT CustomerId, FullName, Phone, Email, LoyaltyPoints
FROM Customers
WHERE FullName LIKE $kw OR Phone LIKE $kw OR Email LIKE $kw
ORDER BY FullName;";
            cmd.Parameters.AddWithValue("$kw", "%" + kw + "%");
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Customer
                {
                    CustomerId = reader.GetInt64(0),
                    FullName = reader.GetString(1),
                    Phone = reader.IsDBNull(2) ? null : reader.GetString(2),
                    Email = reader.IsDBNull(3) ? null : reader.GetString(3),
                    LoyaltyPoints = reader.GetInt32(4)
                });
            }
            return list;
        }

        public static void Update(Customer customer)
        {
            using var conn = DatabaseConnection.GetConnection();
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
UPDATE Customers
SET FullName = $name, Phone = $phone, Email = $email
WHERE CustomerId = $id;";
            cmd.Parameters.AddWithValue("$name", customer.FullName);
            cmd.Parameters.AddWithValue("$phone", (object?)customer.Phone ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$email", (object?)customer.Email ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$id", customer.CustomerId);
            if (cmd.ExecuteNonQuery() == 0)
                throw new InvalidOperationException($"Customer {customer.CustomerId} was not found.");
        }

        public static void Delete(long customerId)
        {
            using var conn = DatabaseConnection.GetConnection();
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Customers WHERE CustomerId = $id;";
            cmd.Parameters.AddWithValue("$id", customerId);
            cmd.ExecuteNonQuery();
        }
    }
}
