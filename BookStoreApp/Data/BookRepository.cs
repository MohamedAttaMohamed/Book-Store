using BookStoreApp.Models;
using Microsoft.Data.Sqlite;

namespace BookStoreApp.Data;

public sealed class BookRepository
{
    private readonly Database _database;

    public BookRepository(Database database)
    {
        _database = database;
    }

    public List<Book> GetAll(string searchText = "")
    {
        var books = new List<Book>();
        using var connection = _database.CreateConnection();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT BookId, Title, Author, ISBN, Price, StockQuantity FROM Books WHERE (@Search = '' OR Title LIKE @Search OR Author LIKE @Search OR ISBN LIKE @Search) ORDER BY Title";
        command.Parameters.AddWithValue("@Search", searchText.Length == 0 ? "" : $"%{searchText}%");
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            books.Add(new Book
            {
                Id = reader.GetInt32(0),
                Title = reader.GetString(1),
                Author = reader.GetString(2),
                ISBN = reader.IsDBNull(3) ? "" : reader.GetString(3),
                Price = Convert.ToDecimal(reader.GetDouble(4)),
                StockQuantity = reader.GetInt32(5)
            });
        }
        return books;
    }

    public void Add(Book book)
    {
        using var connection = _database.CreateConnection();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "INSERT INTO Books (Title, Author, ISBN, Price, StockQuantity) VALUES (@Title, @Author, @ISBN, @Price, @Stock)";
        AddParameters(command, book);
        command.ExecuteNonQuery();
    }

    public void Update(Book book)
    {
        using var connection = _database.CreateConnection();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "UPDATE Books SET Title=@Title, Author=@Author, ISBN=@ISBN, Price=@Price, StockQuantity=@Stock WHERE BookId=@Id";
        AddParameters(command, book);
        command.Parameters.AddWithValue("@Id", book.Id);
        command.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        using var connection = _database.CreateConnection();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Books WHERE BookId=@Id";
        command.Parameters.AddWithValue("@Id", id);
        command.ExecuteNonQuery();
    }

    private static void AddParameters(SqliteCommand command, Book book)
    {
        command.Parameters.AddWithValue("@Title", book.Title);
        command.Parameters.AddWithValue("@Author", book.Author);
        command.Parameters.AddWithValue("@ISBN", book.ISBN);
        command.Parameters.AddWithValue("@Price", (double)book.Price);
        command.Parameters.AddWithValue("@Stock", book.StockQuantity);
    }
}
