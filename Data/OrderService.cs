using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;

namespace CoffeeShopManagement.Data
{
    public class OrderLine
    {
        public long ProductId { get; set; }
        public string ProductName { get; set; } = "";
        public int Quantity { get; set; }
        public double UnitPrice { get; set; }
        public double Subtotal => Quantity * UnitPrice;
    }

    public class PaymentInfo
    {
        public string Method { get; set; } = "Cash";
        public double AmountPaid { get; set; }
    }

    public static class OrderService
    {
        /// <summary>
        /// Creates an order with details, deducts inventory via stock
        /// transactions, and records payment — all in one atomic transaction.
        /// Returns the new OrderId.
        /// </summary>
        public static long CreateOrder(
            long employeeId,
            long? customerId,
            List<OrderLine> lines,
            PaymentInfo payment)
        {
            if (lines == null || lines.Count == 0)
                throw new ArgumentException("Order must contain at least one line.");

            double total = 0;
            foreach (var l in lines) total += l.Subtotal;

            if (payment.AmountPaid < total)
                throw new InvalidOperationException("Amount paid is less than total.");

            double change = payment.AmountPaid - total;

            using var conn = DatabaseConnection.GetConnection();
            conn.Open();
            using var tx = conn.BeginTransaction();

            try
            {
                // 1. Insert order
                long orderId;
                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = tx;
                    cmd.CommandText = @"
INSERT INTO Orders (CustomerId, EmployeeId, Status, TotalAmount)
VALUES ($cid, $eid, 'Completed', $total);
SELECT last_insert_rowid();";
                    cmd.Parameters.AddWithValue("$cid",
                        (object?)customerId ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("$eid", employeeId);
                    cmd.Parameters.AddWithValue("$total", total);
                    orderId = (long)cmd.ExecuteScalar()!;
                }

                // 2. Insert order details + stock OUT transactions
                foreach (var line in lines)
                {
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.Transaction = tx;
                        cmd.CommandText = @"
INSERT INTO OrderDetails
    (OrderId, ProductId, Quantity, UnitPrice, Subtotal)
VALUES ($oid, $pid, $qty, $price, $sub);";
                        cmd.Parameters.AddWithValue("$oid", orderId);
                        cmd.Parameters.AddWithValue("$pid", line.ProductId);
                        cmd.Parameters.AddWithValue("$qty", line.Quantity);
                        cmd.Parameters.AddWithValue("$price", line.UnitPrice);
                        cmd.Parameters.AddWithValue("$sub", line.Subtotal);
                        cmd.ExecuteNonQuery();
                    }

                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.Transaction = tx;
                        cmd.CommandText = @"
INSERT INTO StockTransactions
    (ProductId, TransactionType, Quantity, Notes)
VALUES ($pid, 'OUT', $qty, $note);";
                        cmd.Parameters.AddWithValue("$pid", line.ProductId);
                        cmd.Parameters.AddWithValue("$qty", line.Quantity);
                        cmd.Parameters.AddWithValue("$note", $"Order #{orderId}");
                        cmd.ExecuteNonQuery();
                    }

                    // Deduct inventory (ignore if no inventory row yet)
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.Transaction = tx;
                        cmd.CommandText = @"
UPDATE Inventory
SET QuantityOnHand = QuantityOnHand - $qty,
    LastUpdated = datetime('now')
WHERE ProductId = $pid;";
                        cmd.Parameters.AddWithValue("$qty", line.Quantity);
                        cmd.Parameters.AddWithValue("$pid", line.ProductId);
                        cmd.ExecuteNonQuery();
                    }
                }

                // 3. Payment
                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = tx;
                    cmd.CommandText = @"
INSERT INTO Payments
    (OrderId, PaymentMethod, AmountPaid, ChangeGiven)
VALUES ($oid, $method, $paid, $change);";
                    cmd.Parameters.AddWithValue("$oid", orderId);
                    cmd.Parameters.AddWithValue("$method", payment.Method);
                    cmd.Parameters.AddWithValue("$paid", payment.AmountPaid);
                    cmd.Parameters.AddWithValue("$change", change);
                    cmd.ExecuteNonQuery();
                }

                tx.Commit();
                return orderId;
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        public static List<(long OrderId, string Date, string Status,
                           double Total, string? Customer)> GetRecent(int limit = 50)
        {
            var list = new List<(long, string, string, double, string?)>();
            using var conn = DatabaseConnection.GetConnection();
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
SELECT o.OrderId, o.OrderDate, o.Status, o.TotalAmount, c.FullName
FROM Orders o
LEFT JOIN Customers c ON c.CustomerId = o.CustomerId
ORDER BY o.OrderDate DESC LIMIT $lim;";
            cmd.Parameters.AddWithValue("$lim", limit);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add((
                    reader.GetInt64(0),
                    reader.GetString(1),
                    reader.GetString(2),
                    reader.GetDouble(3),
                    reader.IsDBNull(4) ? null : reader.GetString(4)
                ));
            }
            return list;
        }
    }
}