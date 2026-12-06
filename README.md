# Book-Store

C# .NET 8 Windows Forms desktop application for managing a book store, using SQLite and an OOP structure.

## Features

- Books and inventory CRUD
- Book search
- Customer CRUD
- Point-of-sale checkout
- Automatic stock reduction
- Sales report
- Low-stock report

## Requirements

- Windows
- .NET 8 SDK

## Database

The application creates `BookStore.db` automatically when it starts.

The database file is stored in:

```text
bin/Debug/net8.0-windows/Data/BookStore.db
```

The optional SQLite schema file is:

```text
Database/sqlite_schema.sql
```

## Launch the application

Download or clone the project, then double-click:

[Launch-BookStore.bat](Launch-BookStore.bat)

You can also run it manually from the `BookStoreApp` folder:

```powershell
dotnet restore
dotnet run
```

## Hosted project page

[Open the Book Store project page](https://mohamedattamohamed.github.io/Book-Store/)
