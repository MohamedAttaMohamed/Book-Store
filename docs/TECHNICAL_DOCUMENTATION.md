# Technical Documentation

## Architecture

The project follows a simple object-oriented layered structure:

- **Models:** Data objects such as `Book`, `Customer`, `Sale`, `SaleLine`, and `CartItem`
- **Data:** SQLite repositories and database initialization
- **Services:** Validation and coordination between forms and repositories
- **Forms:** Windows Forms user interface

## Project Structure

```text
BookStoreApp/
├── Models/
├── Data/
├── Services/
├── Forms/
├── AppConfiguration.cs
└── Program.cs

Database/
├── sqlite_schema.sql
└── setup.sql

docs/
├── USER_GUIDE.md
├── TEST_CASES.md
└── TECHNICAL_DOCUMENTATION.md
```

## Database

SQLite is used instead of an external database server. The database location is configured in `AppConfiguration.cs`.

Database initialization is handled by `Database.cs`. It creates tables if they do not exist and inserts sample records when needed.

## Tables

### Customers

- `CustomerId`
- `FullName`
- `Phone`
- `Email`

### Books

- `BookId`
- `Title`
- `Author`
- `ISBN`
- `Price`
- `StockQuantity`

### Sales

- `SaleId`
- `CustomerId`
- `SaleDate`
- `TotalAmount`

### SaleItems

- `SaleItemId`
- `SaleId`
- `BookId`
- `Quantity`
- `UnitPrice`

## Sales Process

1. Select a customer.
2. Select a book and quantity.
3. Add the item to the cart.
4. Recheck available stock.
5. Insert the sale and sale items using a transaction.
6. Reduce stock quantities.
7. Commit the transaction.

The sale is not completed if one or more cart quantities exceed available stock.

## Package

The project uses:

```xml
<PackageReference Include="Microsoft.Data.Sqlite" Version="8.0.11" />
```

## Build

```powershell
cd BookStoreApp
dotnet restore
dotnet build
dotnet run
```
