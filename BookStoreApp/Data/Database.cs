using Microsoft.Data.Sqlite;

namespace BookStoreApp.Data;

public sealed class Database
{
    private readonly string _connectionString;

    public Database(AppConfiguration configuration)
    {
        _connectionString = configuration.ConnectionString;
        InitializeDatabase();
    }

    public SqliteConnection CreateConnection()
    {
        return new SqliteConnection(_connectionString);
    }

    private void InitializeDatabase()
    {
        using var connection = CreateConnection();
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = @"
            PRAGMA foreign_keys = ON;

            CREATE TABLE IF NOT EXISTS Customers (
                CustomerId INTEGER PRIMARY KEY AUTOINCREMENT,
                FullName TEXT NOT NULL,
                Phone TEXT,
                Email TEXT
            );

            CREATE TABLE IF NOT EXISTS Books (
                BookId INTEGER PRIMARY KEY AUTOINCREMENT,
                Title TEXT NOT NULL,
                Author TEXT NOT NULL,
                ISBN TEXT,
                Price REAL NOT NULL CHECK (Price >= 0),
                StockQuantity INTEGER NOT NULL DEFAULT 0 CHECK (StockQuantity >= 0)
            );

            CREATE TABLE IF NOT EXISTS Sales (
                SaleId INTEGER PRIMARY KEY AUTOINCREMENT,
                CustomerId INTEGER,
                SaleDate TEXT NOT NULL,
                TotalAmount REAL NOT NULL,
                FOREIGN KEY (CustomerId) REFERENCES Customers(CustomerId)
            );

            CREATE TABLE IF NOT EXISTS SaleItems (
                SaleItemId INTEGER PRIMARY KEY AUTOINCREMENT,
                SaleId INTEGER NOT NULL,
                BookId INTEGER NOT NULL,
                Quantity INTEGER NOT NULL CHECK (Quantity > 0),
                UnitPrice REAL NOT NULL,
                FOREIGN KEY (SaleId) REFERENCES Sales(SaleId),
                FOREIGN KEY (BookId) REFERENCES Books(BookId)
            );

            INSERT INTO Customers (FullName, Phone, Email)
            SELECT 'Walk-in Customer', '', ''
            WHERE NOT EXISTS (SELECT 1 FROM Customers);

            INSERT INTO Books (Title, Author, ISBN, Price, StockQuantity)
            SELECT 'Clean Code', 'Robert C. Martin', '978-0132350884', 55.00, 12
            WHERE NOT EXISTS (SELECT 1 FROM Books);

            INSERT INTO Books (Title, Author, ISBN, Price, StockQuantity)
            SELECT 'The Pragmatic Programmer', 'Andrew Hunt', '978-0201616224', 48.00, 8
            WHERE NOT EXISTS (SELECT 1 FROM Books WHERE Title = 'The Pragmatic Programmer');

            INSERT INTO Books (Title, Author, ISBN, Price, StockQuantity)
            SELECT 'Introduction to Algorithms', 'Thomas H. Cormen', '978-0262046305', 95.00, 3
            WHERE NOT EXISTS (SELECT 1 FROM Books WHERE Title = 'Introduction to Algorithms');";
        command.ExecuteNonQuery();
    }
}
