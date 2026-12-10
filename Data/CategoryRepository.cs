using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;

namespace CoffeeShopManagement.Data
{
    public class Category
    {
        public long CategoryId { get; set; }
        public string CategoryName { get; set; } = "";
        public string? Description { get; set; }
    }

    public static class CategoryRepository
    {
        // ---------------------------------------------------------------
        // CREATE
        // ---------------------------------------------------------------
        public static long Insert(Category c)
        {
            try
            {
                using var conn = DatabaseConnection.GetConnection();
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = @"
INSERT INTO Categories (CategoryName, Description)
VALUES ($name, $desc);
SELECT last_insert_rowid();";
                cmd.Parameters.AddWithValue("$name", c.CategoryName);
                cmd.Parameters.AddWithValue("$desc",
                    (object?)c.Description ?? DBNull.Value);
                return (long)cmd.ExecuteScalar()!;
            }
            catch (SqliteException ex)
            {
                throw new InvalidOperationException(
                    "Failed to insert category.", ex);
            }
        }

        // ---------------------------------------------------------------
        // READ (all)
        // ---------------------------------------------------------------
        public static List<Category> GetAll()
        {
            var list = new List<Category>();
            try
            {
                using var conn = DatabaseConnection.GetConnection();
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = @"
SELECT CategoryId, CategoryName, Description
FROM Categories
ORDER BY CategoryName;";
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new Category
                    {
                        CategoryId = reader.GetInt64(0),
                        CategoryName = reader.GetString(1),
                        Description = reader.IsDBNull(2) ? null : reader.GetString(2)
                    });
                }
            }
            catch (SqliteException ex)
            {
                throw new InvalidOperationException(
                    "Failed to read categories.", ex);
            }
            return list;
        }

        // ---------------------------------------------------------------
        // READ (by id)
        // ---------------------------------------------------------------
        public static Category? GetById(long categoryId)
        {
            try
            {
                using var conn = DatabaseConnection.GetConnection();
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = @"
SELECT CategoryId, CategoryName, Description
FROM Categories WHERE CategoryId = $id;";
                cmd.Parameters.AddWithValue("$id", categoryId);
                using var reader = cmd.ExecuteReader();
                if (!reader.Read()) return null;
                return new Category
                {
                    CategoryId = reader.GetInt64(0),
                    CategoryName = reader.GetString(1),
                    Description = reader.IsDBNull(2) ? null : reader.GetString(2)
                };
            }
            catch (SqliteException ex)
            {
                throw new InvalidOperationException(
                    "Failed to read category.", ex);
            }
        }

        // ---------------------------------------------------------------
        // UPDATE
        // ---------------------------------------------------------------
        public static void Update(Category c)
        {
            try
            {
                using var conn = DatabaseConnection.GetConnection();
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = @"
UPDATE Categories
SET CategoryName = $name, Description = $desc
WHERE CategoryId = $id;";
                cmd.Parameters.AddWithValue("$name", c.CategoryName);
                cmd.Parameters.AddWithValue("$desc",
                    (object?)c.Description ?? DBNull.Value);
                cmd.Parameters.AddWithValue("$id", c.CategoryId);
                int rows = cmd.ExecuteNonQuery();
                if (rows == 0)
                    throw new InvalidOperationException(
                        $"Category {c.CategoryId} not found.");
            }
            catch (SqliteException ex)
            {
                throw new InvalidOperationException(
                    "Failed to update category.", ex);
            }
        }

        // ---------------------------------------------------------------
        // DELETE
        // ---------------------------------------------------------------
        public static void Delete(long categoryId)
        {
            try
            {
                using var conn = DatabaseConnection.GetConnection();
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText =
                    "DELETE FROM Categories WHERE CategoryId = $id;";
                cmd.Parameters.AddWithValue("$id", categoryId);
                cmd.ExecuteNonQuery();
            }
            catch (SqliteException ex)
            {
                // A category still referenced by Products will trigger a
                // FOREIGN KEY constraint failure (ON DELETE RESTRICT).
                throw new InvalidOperationException(
                    "Failed to delete category. It may still be in use.", ex);
            }
        }

        // ---------------------------------------------------------------
        // SEARCH
        // ---------------------------------------------------------------
        public static List<Category> Search(string keyword)
        {
            var list = new List<Category>();
            try
            {
                using var conn = DatabaseConnection.GetConnection();
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = @"
SELECT CategoryId, CategoryName, Description
FROM Categories
WHERE CategoryName LIKE $kw OR Description LIKE $kw
ORDER BY CategoryName;";
                cmd.Parameters.AddWithValue("$kw", "%" + keyword + "%");
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new Category
                    {
                        CategoryId = reader.GetInt64(0),
                        CategoryName = reader.GetString(1),
                        Description = reader.IsDBNull(2) ? null : reader.GetString(2)
                    });
                }
            }
            catch (SqliteException ex)
            {
                throw new InvalidOperationException(
                    "Failed to search categories.", ex);
            }
            return list;
        }
    }
}