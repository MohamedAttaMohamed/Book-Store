CREATE DATABASE BookStoreDB;
GO

USE BookStoreDB;
GO

CREATE TABLE Customers (
    CustomerId INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(150) NOT NULL,
    Phone NVARCHAR(30) NULL,
    Email NVARCHAR(150) NULL
);

CREATE TABLE Books (
    BookId INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(200) NOT NULL,
    Author NVARCHAR(150) NOT NULL,
    ISBN NVARCHAR(30) NULL,
    Price DECIMAL(10,2) NOT NULL,
    StockQuantity INT NOT NULL DEFAULT 0,
    CONSTRAINT CK_Books_Price CHECK (Price >= 0),
    CONSTRAINT CK_Books_Stock CHECK (StockQuantity >= 0)
);

CREATE TABLE Sales (
    SaleId INT IDENTITY(1,1) PRIMARY KEY,
    CustomerId INT NULL,
    SaleDate DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    TotalAmount DECIMAL(12,2) NOT NULL,
    CONSTRAINT FK_Sales_Customers FOREIGN KEY (CustomerId) REFERENCES Customers(CustomerId)
);

CREATE TABLE SaleItems (
    SaleItemId INT IDENTITY(1,1) PRIMARY KEY,
    SaleId INT NOT NULL,
    BookId INT NOT NULL,
    Quantity INT NOT NULL,
    UnitPrice DECIMAL(10,2) NOT NULL,
    CONSTRAINT FK_SaleItems_Sales FOREIGN KEY (SaleId) REFERENCES Sales(SaleId),
    CONSTRAINT FK_SaleItems_Books FOREIGN KEY (BookId) REFERENCES Books(BookId),
    CONSTRAINT CK_SaleItems_Quantity CHECK (Quantity > 0)
);

INSERT INTO Customers (FullName, Phone, Email) VALUES
('Walk-in Customer', '', ''),
('Ahmed Ali', '0500000000', 'ahmed@example.com');

INSERT INTO Books (Title, Author, ISBN, Price, StockQuantity) VALUES
('Clean Code', 'Robert C. Martin', '978-0132350884', 55.00, 12),
('The Pragmatic Programmer', 'Andrew Hunt', '978-0201616224', 48.00, 8),
('Introduction to Algorithms', 'Thomas H. Cormen', '978-0262046305', 95.00, 3);
GO
