# Book Store System

C# .NET 8 Windows Forms desktop application with SQLite and an OOP structure.

## Requirements

- Windows
- .NET 8 SDK

## Database setup

The application creates `BookStore.db` automatically when it starts.

The database file is stored in:

```text
bin/Debug/net8.0-windows/Data/BookStore.db
```

The optional SQL schema file is:

```text
Database/sqlite_schema.sql
```

## Run the application

From the `BookStoreApp` folder:

```powershell
dotnet restore
dotnet run
```

## Features

- Books and inventory CRUD
- Book search
- Customer CRUD
- Point-of-sale checkout
- Automatic stock reduction
- Sales report
- Low-stock report
