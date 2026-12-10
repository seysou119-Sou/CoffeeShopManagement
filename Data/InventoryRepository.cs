using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;

namespace CoffeeShopManagement.Data
{
    public class InventoryItem
    {
        public long ProductId { get; set; }
        public string ProductName { get; set; } = "";
        public int QuantityOnHand { get; set; }
        public int ReorderLevel { get; set; }
        public bool NeedsReorder => QuantityOnHand <= ReorderLevel;
    }

    public static class InventoryRepository
    {
        public static void EnsureRow(long productId, int reorderLevel = 0)
        {
            using var conn = DatabaseConnection.GetConnection();
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
INSERT INTO Inventory (ProductId, QuantityOnHand, ReorderLevel)
VALUES ($pid, 0, $rl)
ON CONFLICT(ProductId) DO NOTHING;";
            cmd.Parameters.AddWithValue("$pid", productId);
            cmd.Parameters.AddWithValue("$rl", reorderLevel);
            cmd.ExecuteNonQuery();
        }

        public static void StockIn(long productId, int qty, string? notes = null)
        {
            if (qty <= 0) throw new ArgumentException("Quantity must be positive.");

            using var conn = DatabaseConnection.GetConnection();
            conn.Open();
            using var tx = conn.BeginTransaction();
            try
            {
                EnsureRow(productId);

                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = tx;
                    cmd.CommandText = @"
UPDATE Inventory
SET QuantityOnHand = QuantityOnHand + $qty,
    LastUpdated = datetime('now')
WHERE ProductId = $pid;";
                    cmd.Parameters.AddWithValue("$qty", qty);
                    cmd.Parameters.AddWithValue("$pid", productId);
                    cmd.ExecuteNonQuery();
                }

                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = tx;
                    cmd.CommandText = @"
INSERT INTO StockTransactions
    (ProductId, TransactionType, Quantity, Notes)
VALUES ($pid, 'IN', $qty, $note);";
                    cmd.Parameters.AddWithValue("$pid", productId);
                    cmd.Parameters.AddWithValue("$qty", qty);
                    cmd.Parameters.AddWithValue("$note",
                        (object?)notes ?? DBNull.Value);
                    cmd.ExecuteNonQuery();
                }

                tx.Commit();
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        public static List<InventoryItem> GetAll()
        {
            var list = new List<InventoryItem>();
            using var conn = DatabaseConnection.GetConnection();
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
SELECT p.ProductId, p.ProductName,
       COALESCE(i.QuantityOnHand, 0), COALESCE(i.ReorderLevel, 0)
FROM Products p
LEFT JOIN Inventory i ON i.ProductId = p.ProductId
ORDER BY p.ProductName;";
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new InventoryItem
                {
                    ProductId = reader.GetInt64(0),
                    ProductName = reader.GetString(1),
                    QuantityOnHand = reader.GetInt32(2),
                    ReorderLevel = reader.GetInt32(3)
                });
            }
            return list;
        }
    }
}