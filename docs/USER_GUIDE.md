# Book Store System User Guide

## 1. Overview

The Book Store System is a C# Windows Forms desktop application for managing books, customers, sales, inventory, and reports.

## 2. Requirements

- Windows operating system
- .NET 8 Desktop Runtime or .NET 8 SDK
- No separate SQL Server installation
- SQLite database support through Microsoft.Data.Sqlite

## 3. Launch

### Method 1: Launcher

1. Open the project folder.
2. Double-click `Launch-BookStore.bat`.

### Method 2: Command Line

```powershell
cd BookStoreApp
dotnet restore
dotnet run
```

## 4. Main Features

### Books and Inventory

- Add a book
- Edit an existing book
- Delete a book
- Search by title, author, or ISBN
- View the current stock quantity

### Customers

- Add a customer
- Edit customer details
- Delete a customer
- Store name, phone, and email

### Sales

- Select a customer
- Select a book
- Enter a quantity
- Add books to the cart
- Remove cart items
- Complete checkout
- Receive the sale total and sale number
- Automatically reduce book stock

### Reports

- View recent sales
- View books with stock below five units

## 5. Data Storage

The application creates `BookStore.db` automatically. The file is located in:

```text
BookStoreApp/bin/Debug/net8.0-windows/Data/BookStore.db
```

The database tables are:

- `Customers`
- `Books`
- `Sales`
- `SaleItems`

An optional schema is available in `Database/sqlite_schema.sql`.

## 6. Common Problems

### Application does not open

- Install the .NET 8 Desktop Runtime or SDK.
- Run `dotnet restore` inside `BookStoreApp`.

### Database errors

- Ensure the application folder is writable.
- Do not delete `BookStore.db` while the application is running.

### Insufficient stock

- A sale cannot exceed the current stock quantity.
- Update the stock in the Books screen before another sale.
