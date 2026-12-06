using BookStoreApp.Data;
using BookStoreApp.Models;

namespace BookStoreApp.Services;

public sealed class BookStoreService
{
    public BookRepository Books { get; }
    public CustomerRepository Customers { get; }
    public SaleRepository Sales { get; }

    public BookStoreService(Database database)
    {
        Books = new BookRepository(database);
        Customers = new CustomerRepository(database);
        Sales = new SaleRepository(database);
    }

    public string ValidateBook(Book book)
    {
        if (string.IsNullOrWhiteSpace(book.Title)) return "Book title is required.";
        if (string.IsNullOrWhiteSpace(book.Author)) return "Author is required.";
        if (book.Price < 0) return "Price cannot be negative.";
        if (book.StockQuantity < 0) return "Stock cannot be negative.";
        return "";
    }

    public string ValidateCustomer(Customer customer)
    {
        if (string.IsNullOrWhiteSpace(customer.FullName)) return "Customer name is required.";
        return "";
    }
}
