# Class Diagram

## System Overview

```mermaid
classDiagram
    class AppConfiguration {
        +string ConnectionString
    }

    class Database {
        -string connectionString
        +CreateConnection() SqliteConnection
        -InitializeDatabase()
    }

    class Book {
        +int Id
        +string Title
        +string Author
        +string ISBN
        +decimal Price
        +int StockQuantity
    }

    class Customer {
        +int Id
        +string FullName
        +string Phone
        +string Email
    }

    class Sale {
        +int Id
        +int CustomerId
        +DateTime SaleDate
        +decimal TotalAmount
    }

    class SaleLine {
        +int BookId
        +int Quantity
        +decimal UnitPrice
        +decimal LineTotal
    }

    class CartItem {
        +int BookId
        +string Title
        +int Quantity
        +decimal UnitPrice
        +decimal LineTotal
    }

    class BookRepository {
        +GetAll(search) List~Book~
        +Add(book)
        +Update(book)
        +Delete(id)
    }

    class CustomerRepository {
        +GetAll() List~Customer~
        +Add(customer)
        +Update(customer)
        +Delete(id)
    }

    class SaleRepository {
        +CreateSale(customerId, lines) int
        +GetSalesReport() DataTable
        +GetLowStockReport() DataTable
    }

    class BookStoreService {
        +BookRepository Books
        +CustomerRepository Customers
        +SaleRepository Sales
        +ValidateBook(book) string
        +ValidateCustomer(customer) string
    }

    class MainForm
    class BooksForm
    class BookEditorForm
    class CustomersForm
    class CustomerEditorForm
    class SalesForm
    class ReportsForm

    AppConfiguration --> Database
    Database --> BookRepository
    Database --> CustomerRepository
    Database --> SaleRepository

    BookStoreService --> BookRepository
    BookStoreService --> CustomerRepository
    BookStoreService --> SaleRepository

    BookRepository --> Book
    CustomerRepository --> Customer
    SaleRepository --> Sale
    SaleRepository --> SaleLine

    MainForm --> BookStoreService
    BooksForm --> BookStoreService
    CustomersForm --> BookStoreService
    SalesForm --> BookStoreService
    ReportsForm --> BookStoreService

    BooksForm --> BookEditorForm
    CustomersForm --> CustomerEditorForm
    SalesForm --> CartItem
```

## Relationships

- `BookStoreService` provides the repositories to the forms.
- `BookRepository` manages `Book` objects.
- `CustomerRepository` manages `Customer` objects.
- `SaleRepository` processes `Sale` and `SaleLine` objects.
- `SalesForm` uses `CartItem` objects before checkout.
- `Database` creates SQLite connections and initializes the schema.
