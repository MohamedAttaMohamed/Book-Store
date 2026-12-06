using BookStoreApp.Models;
using Microsoft.Data.Sqlite;
using System.Data;

namespace BookStoreApp.Data;

public sealed class SaleRepository
{
    private readonly Database _database;

    public SaleRepository(Database database)
    {
        _database = database;
    }

    public int CreateSale(int customerId, IReadOnlyList<SaleLine> lines)
    {
        using var connection = _database.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction();

        foreach (var line in lines)
        {
            using var stockCommand = connection.CreateCommand();
            stockCommand.Transaction = transaction;
            stockCommand.CommandText = "SELECT StockQuantity FROM Books WHERE BookId=@Id";
            stockCommand.Parameters.AddWithValue("@Id", line.BookId);
            var stock = Convert.ToInt32(stockCommand.ExecuteScalar() ?? 0);
            if (stock < line.Quantity)
            {
                transaction.Rollback();
                return -1;
            }
        }

        var total = lines.Sum(line => line.LineTotal);
        using var saleCommand = connection.CreateCommand();
        saleCommand.Transaction = transaction;
        saleCommand.CommandText = "INSERT INTO Sales (CustomerId, SaleDate, TotalAmount) VALUES (@CustomerId, @SaleDate, @Total); SELECT last_insert_rowid();";
        saleCommand.Parameters.AddWithValue("@CustomerId", customerId);
        saleCommand.Parameters.AddWithValue("@SaleDate", DateTime.UtcNow.ToString("O"));
        saleCommand.Parameters.AddWithValue("@Total", (double)total);
        var saleId = Convert.ToInt32(saleCommand.ExecuteScalar());

        foreach (var line in lines)
        {
            using var itemCommand = connection.CreateCommand();
            itemCommand.Transaction = transaction;
            itemCommand.CommandText = "INSERT INTO SaleItems (SaleId, BookId, Quantity, UnitPrice) VALUES (@SaleId, @BookId, @Quantity, @UnitPrice)";
            itemCommand.Parameters.AddWithValue("@SaleId", saleId);
            itemCommand.Parameters.AddWithValue("@BookId", line.BookId);
            itemCommand.Parameters.AddWithValue("@Quantity", line.Quantity);
            itemCommand.Parameters.AddWithValue("@UnitPrice", (double)line.UnitPrice);
            itemCommand.ExecuteNonQuery();

            using var updateCommand = connection.CreateCommand();
            updateCommand.Transaction = transaction;
            updateCommand.CommandText = "UPDATE Books SET StockQuantity = StockQuantity - @Quantity WHERE BookId=@BookId";
            updateCommand.Parameters.AddWithValue("@Quantity", line.Quantity);
            updateCommand.Parameters.AddWithValue("@BookId", line.BookId);
            updateCommand.ExecuteNonQuery();
        }

        transaction.Commit();
        return saleId;
    }

    public DataTable GetSalesReport()
    {
        using var connection = _database.CreateConnection();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT s.SaleId, s.SaleDate, c.FullName AS Customer, s.TotalAmount FROM Sales s LEFT JOIN Customers c ON c.CustomerId=s.CustomerId ORDER BY s.SaleDate DESC";
        using var reader = command.ExecuteReader();
        var table = new DataTable();
        table.Load(reader);
        return table;
    }

    public DataTable GetLowStockReport()
    {
        using var connection = _database.CreateConnection();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Title, Author, StockQuantity FROM Books WHERE StockQuantity < 5 ORDER BY StockQuantity, Title";
        using var reader = command.ExecuteReader();
        var table = new DataTable();
        table.Load(reader);
        return table;
    }
}
