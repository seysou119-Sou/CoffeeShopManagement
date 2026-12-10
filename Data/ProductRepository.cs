using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;

namespace CoffeeShopManagement.Data
{
    public class Product
    {
        public long ProductId { get; set; }
        public long CategoryId { get; set; }
        public string ProductName { get; set; } = "";
        public double Price { get; set; }
        public bool IsAvailable { get; set; } = true;
    }

    public class ProductRepository
    {
        public long Insert(Product p)
        {
            try
            {
                using var conn = DatabaseConnection.GetConnection();
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = @"
INSERT INTO Products (CategoryId, ProductName, Price, IsAvailable)
VALUES ($cat, $name, $price, $avail);
SELECT last_insert_rowid();";
                cmd.Parameters.AddWithValue("$cat", p.CategoryId);
                cmd.Parameters.AddWithValue("$name", p.ProductName);
                cmd.Parameters.AddWithValue("$price", p.Price);
                cmd.Parameters.AddWithValue("$avail", p.IsAvailable ? 1 : 0);
                return (long)cmd.ExecuteScalar()!;
            }
            catch (SqliteException ex)
            {
                throw new InvalidOperationException("Failed to insert product.", ex);
            }
        }

        public List<Product> GetAll()
        {
            var list = new List<Product>();
            try
            {
                using var conn = DatabaseConnection.GetConnection();
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = @"
SELECT ProductId, CategoryId, ProductName, Price, IsAvailable
FROM Products ORDER BY ProductName;";
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new Product
                    {
                        ProductId = reader.GetInt64(0),
                        CategoryId = reader.GetInt64(1),
                        ProductName = reader.GetString(2),
                        Price = reader.GetDouble(3),
                        IsAvailable = reader.GetInt32(4) == 1
                    });
                }
            }
            catch (SqliteException ex)
            {
                throw new InvalidOperationException("Failed to read products.", ex);
            }
            return list;
        }

        public void Update(Product p)
        {
            try
            {
                using var conn = DatabaseConnection.GetConnection();
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = @"
UPDATE Products
SET CategoryId = $cat, ProductName = $name,
    Price = $price, IsAvailable = $avail
WHERE ProductId = $id;";
                cmd.Parameters.AddWithValue("$cat", p.CategoryId);
                cmd.Parameters.AddWithValue("$name", p.ProductName);
                cmd.Parameters.AddWithValue("$price", p.Price);
                cmd.Parameters.AddWithValue("$avail", p.IsAvailable ? 1 : 0);
                cmd.Parameters.AddWithValue("$id", p.ProductId);
                cmd.ExecuteNonQuery();
            }
            catch (SqliteException ex)
            {
                throw new InvalidOperationException("Failed to update product.", ex);
            }
        }

        public void Delete(long productId)
        {
            try
            {
                using var conn = DatabaseConnection.GetConnection();
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "DELETE FROM Products WHERE ProductId = $id;";
                cmd.Parameters.AddWithValue("$id", productId);
                cmd.ExecuteNonQuery();
            }
            catch (SqliteException ex)
            {
                throw new InvalidOperationException("Failed to delete product.", ex);
            }
        }

        public List<Product> Search(string keyword)
        {
            var list = new List<Product>();
            try
            {
                using var conn = DatabaseConnection.GetConnection();
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = @"
SELECT ProductId, CategoryId, ProductName, Price, IsAvailable
FROM Products
WHERE ProductName LIKE $kw
ORDER BY ProductName;";
                cmd.Parameters.AddWithValue("$kw", "%" + keyword + "%");
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new Product
                    {
                        ProductId = reader.GetInt64(0),
                        CategoryId = reader.GetInt64(1),
                        ProductName = reader.GetString(2),
                        Price = reader.GetDouble(3),
                        IsAvailable = reader.GetInt32(4) == 1
                    });
                }
            }
            catch (SqliteException ex)
            {
                throw new InvalidOperationException("Failed to search products.", ex);
            }
            return list;
        }
    }
}