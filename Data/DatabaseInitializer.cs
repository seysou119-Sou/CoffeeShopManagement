using Microsoft.Data.Sqlite;
using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace CoffeeShopManagement.Data
{
    public static class DatabaseInitializer
    {
        private const string DbFile = "CoffeeShopDB.db";

        public static void Initialize()
        {
            bool dbExists = File.Exists(DbFile);

            using var connection = DatabaseConnection.GetConnection();
            connection.Open();

            // Foreign keys (also set via StateChange, but explicit here is fine).
            Execute(connection, "PRAGMA foreign_keys = ON;");

            CreateTables(connection);

            if (!dbExists)
            {
                Console.WriteLine("New database created.");
            }

            SeedDefaultCategories(connection);
            SeedDefaultAdmin(connection);
        }

        // ---------------------------------------------------------------
        // Table creation
        // ---------------------------------------------------------------
        private static void CreateTables(SqliteConnection connection)
        {
            string schema = @"
CREATE TABLE IF NOT EXISTS Users (
    UserId       INTEGER PRIMARY KEY AUTOINCREMENT,
    Username     TEXT    NOT NULL UNIQUE,
    PasswordHash TEXT    NOT NULL,
    Salt         TEXT    NOT NULL,
    Role         TEXT    NOT NULL DEFAULT 'Employee',
    IsActive     INTEGER NOT NULL DEFAULT 1,
    CreatedAt    TEXT    NOT NULL DEFAULT (datetime('now'))
);

CREATE TABLE IF NOT EXISTS Employees (
    EmployeeId  INTEGER PRIMARY KEY AUTOINCREMENT,
    UserId      INTEGER NOT NULL UNIQUE,
    FullName    TEXT    NOT NULL,
    Phone       TEXT,
    Email       TEXT,
    Position    TEXT    NOT NULL DEFAULT 'Staff',
    HireDate    TEXT    NOT NULL DEFAULT (date('now')),
    Salary      REAL    NOT NULL DEFAULT 0,
    FOREIGN KEY (UserId) REFERENCES Users(UserId) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS Customers (
    CustomerId  INTEGER PRIMARY KEY AUTOINCREMENT,
    FullName    TEXT    NOT NULL,
    Phone       TEXT    UNIQUE,
    Email       TEXT    UNIQUE,
    LoyaltyPoints INTEGER NOT NULL DEFAULT 0,
    CreatedAt   TEXT    NOT NULL DEFAULT (datetime('now'))
);

CREATE TABLE IF NOT EXISTS Categories (
    CategoryId   INTEGER PRIMARY KEY AUTOINCREMENT,
    CategoryName TEXT    NOT NULL UNIQUE,
    Description  TEXT
);

CREATE TABLE IF NOT EXISTS Products (
    ProductId   INTEGER PRIMARY KEY AUTOINCREMENT,
    CategoryId  INTEGER NOT NULL,
    ProductName TEXT    NOT NULL,
    Price       REAL    NOT NULL DEFAULT 0 CHECK (Price >= 0),
    IsAvailable INTEGER NOT NULL DEFAULT 1,
    FOREIGN KEY (CategoryId) REFERENCES Categories(CategoryId) ON DELETE RESTRICT
);

CREATE TABLE IF NOT EXISTS Orders (
    OrderId     INTEGER PRIMARY KEY AUTOINCREMENT,
    CustomerId  INTEGER,
    EmployeeId  INTEGER NOT NULL,
    OrderDate   TEXT    NOT NULL DEFAULT (datetime('now')),
    Status      TEXT    NOT NULL DEFAULT 'Pending',
    TotalAmount REAL    NOT NULL DEFAULT 0 CHECK (TotalAmount >= 0),
    FOREIGN KEY (CustomerId) REFERENCES Customers(CustomerId) ON DELETE SET NULL,
    FOREIGN KEY (EmployeeId) REFERENCES Employees(EmployeeId) ON DELETE RESTRICT
);

CREATE TABLE IF NOT EXISTS OrderDetails (
    OrderDetailId INTEGER PRIMARY KEY AUTOINCREMENT,
    OrderId       INTEGER NOT NULL,
    ProductId     INTEGER NOT NULL,
    Quantity      INTEGER NOT NULL CHECK (Quantity > 0),
    UnitPrice     REAL    NOT NULL CHECK (UnitPrice >= 0),
    Subtotal      REAL    NOT NULL CHECK (Subtotal >= 0),
    FOREIGN KEY (OrderId)   REFERENCES Orders(OrderId)   ON DELETE CASCADE,
    FOREIGN KEY (ProductId) REFERENCES Products(ProductId) ON DELETE RESTRICT
);

CREATE TABLE IF NOT EXISTS Payments (
    PaymentId     INTEGER PRIMARY KEY AUTOINCREMENT,
    OrderId       INTEGER NOT NULL UNIQUE,
    PaymentMethod TEXT    NOT NULL DEFAULT 'Cash',
    AmountPaid    REAL    NOT NULL CHECK (AmountPaid >= 0),
    ChangeGiven   REAL    NOT NULL DEFAULT 0 CHECK (ChangeGiven >= 0),
    PaymentDate   TEXT    NOT NULL DEFAULT (datetime('now')),
    FOREIGN KEY (OrderId) REFERENCES Orders(OrderId) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS Inventory (
    InventoryId   INTEGER PRIMARY KEY AUTOINCREMENT,
    ProductId     INTEGER NOT NULL UNIQUE,
    QuantityOnHand INTEGER NOT NULL DEFAULT 0 CHECK (QuantityOnHand >= 0),
    ReorderLevel  INTEGER NOT NULL DEFAULT 0 CHECK (ReorderLevel >= 0),
    LastUpdated   TEXT    NOT NULL DEFAULT (datetime('now')),
    FOREIGN KEY (ProductId) REFERENCES Products(ProductId) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS StockTransactions (
    TransactionId   INTEGER PRIMARY KEY AUTOINCREMENT,
    ProductId       INTEGER NOT NULL,
    TransactionType TEXT    NOT NULL CHECK (TransactionType IN ('IN','OUT','ADJUST')),
    Quantity        INTEGER NOT NULL CHECK (Quantity > 0),
    TransactionDate TEXT    NOT NULL DEFAULT (datetime('now')),
    Notes           TEXT,
    FOREIGN KEY (ProductId) REFERENCES Products(ProductId) ON DELETE CASCADE
);

CREATE INDEX IF NOT EXISTS IX_Orders_Customer   ON Orders(CustomerId);
CREATE INDEX IF NOT EXISTS IX_Orders_Employee   ON Orders(EmployeeId);
CREATE INDEX IF NOT EXISTS IX_OrderDetails_Order ON OrderDetails(OrderId);
CREATE INDEX IF NOT EXISTS IX_StockTx_Product   ON StockTransactions(ProductId);
";
            Execute(connection, schema);
        }

        // ---------------------------------------------------------------
        // Seed data
        // ---------------------------------------------------------------
        private static void SeedDefaultCategories(SqliteConnection connection)
        {
            using var check = connection.CreateCommand();
            check.CommandText = "SELECT COUNT(*) FROM Categories;";
            long count = (long)check.ExecuteScalar()!;
            if (count > 0) return;

            var categories = new (string Name, string Desc)[]
            {
                ("Coffee",    "Espresso-based and brewed coffee drinks"),
                ("Tea",       "Hot and iced teas"),
                ("Pastries",  "Cakes, croissants, and baked goods"),
                ("Cold Drinks","Iced beverages and smoothies"),
                ("Snacks",    "Sandwiches and light bites")
            };

            using var tx = connection.BeginTransaction();
            using var cmd = connection.CreateCommand();
            cmd.Transaction = tx;
            cmd.CommandText =
                "INSERT INTO Categories (CategoryName, Description) VALUES ($n, $d);";
            var pN = cmd.CreateParameter(); pN.ParameterName = "$n"; cmd.Parameters.Add(pN);
            var pD = cmd.CreateParameter(); pD.ParameterName = "$d"; cmd.Parameters.Add(pD);

            foreach (var c in categories)
            {
                pN.Value = c.Name;
                pD.Value = c.Desc;
                cmd.ExecuteNonQuery();
            }
            tx.Commit();
        }

        /// <summary>
        /// Creates a default admin user with a securely hashed password
        /// (PBKDF2 + per-user salt). Default credentials: admin / Admin@123
        /// </summary>
        private static void SeedDefaultAdmin(SqliteConnection connection)
        {
            using var check = connection.CreateCommand();
            check.CommandText = "SELECT COUNT(*) FROM Users WHERE Username = 'admin';";
            long count = (long)check.ExecuteScalar()!;
            if (count > 0) return;

            const string defaultPassword = "Admin@123";
            byte[] saltBytes = RandomNumberGenerator.GetBytes(16);
            string salt = Convert.ToBase64String(saltBytes);
            string hash = HashPassword(defaultPassword, saltBytes);

            using var tx = connection.BeginTransaction();

            // 1. Insert user
            long userId;
            using (var cmd = connection.CreateCommand())
            {
                cmd.Transaction = tx;
                cmd.CommandText = @"
INSERT INTO Users (Username, PasswordHash, Salt, Role)
VALUES ('admin', $hash, $salt, 'Admin');
SELECT last_insert_rowid();";
                cmd.Parameters.AddWithValue("$hash", hash);
                cmd.Parameters.AddWithValue("$salt", salt);
                userId = (long)cmd.ExecuteScalar()!;
            }

            // 2. Insert matching employee record
            using (var cmd = connection.CreateCommand())
            {
                cmd.Transaction = tx;
                cmd.CommandText = @"
INSERT INTO Employees (UserId, FullName, Position)
VALUES ($uid, 'System Administrator', 'Admin');";
                cmd.Parameters.AddWithValue("$uid", userId);
                cmd.ExecuteNonQuery();
            }

            tx.Commit();
            Console.WriteLine("Default admin created (username: admin, password: Admin@123)");
        }

        // ---------------------------------------------------------------
        // Password hashing helper (PBKDF2 / SHA256, 100k iterations)
        // ---------------------------------------------------------------
        public static string HashPassword(string password, byte[] salt)
        {
            using var pbkdf2 = new Rfc2898DeriveBytes(
                password, salt, 100_000, HashAlgorithmName.SHA256);
            return Convert.ToBase64String(pbkdf2.GetBytes(32));
        }

        public static bool VerifyPassword(string password, string saltBase64, string hashBase64)
        {
            byte[] salt = Convert.FromBase64String(saltBase64);
            string computed = HashPassword(password, salt);
            return CryptographicOperations.FixedTimeEquals(
                Convert.FromBase64String(computed),
                Convert.FromBase64String(hashBase64));
        }

        // ---------------------------------------------------------------
        private static void Execute(SqliteConnection connection, string sql)
        {
            using var cmd = connection.CreateCommand();
            cmd.CommandText = sql;
            cmd.ExecuteNonQuery();
        }
    }
}