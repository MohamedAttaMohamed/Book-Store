using BookStoreApp.Models;
using Microsoft.Data.Sqlite;

namespace BookStoreApp.Data;

public sealed class CustomerRepository
{
    private readonly Database _database;

    public CustomerRepository(Database database)
    {
        _database = database;
    }

    public List<Customer> GetAll()
    {
        var customers = new List<Customer>();
        using var connection = _database.CreateConnection();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT CustomerId, FullName, Phone, Email FROM Customers ORDER BY FullName";
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            customers.Add(new Customer
            {
                Id = reader.GetInt32(0),
                FullName = reader.GetString(1),
                Phone = reader.IsDBNull(2) ? "" : reader.GetString(2),
                Email = reader.IsDBNull(3) ? "" : reader.GetString(3)
            });
        }
        return customers;
    }

    public void Add(Customer customer)
    {
        using var connection = _database.CreateConnection();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "INSERT INTO Customers (FullName, Phone, Email) VALUES (@Name, @Phone, @Email)";
        AddParameters(command, customer);
        command.ExecuteNonQuery();
    }

    public void Update(Customer customer)
    {
        using var connection = _database.CreateConnection();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "UPDATE Customers SET FullName=@Name, Phone=@Phone, Email=@Email WHERE CustomerId=@Id";
        AddParameters(command, customer);
        command.Parameters.AddWithValue("@Id", customer.Id);
        command.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        using var connection = _database.CreateConnection();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Customers WHERE CustomerId=@Id";
        command.Parameters.AddWithValue("@Id", id);
        command.ExecuteNonQuery();
    }

    private static void AddParameters(SqliteCommand command, Customer customer)
    {
        command.Parameters.AddWithValue("@Name", customer.FullName);
        command.Parameters.AddWithValue("@Phone", customer.Phone);
        command.Parameters.AddWithValue("@Email", customer.Email);
    }
}
