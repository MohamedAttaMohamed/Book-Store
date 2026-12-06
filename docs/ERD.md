# Entity Relationship Diagram

```mermaid
erDiagram
    CUSTOMERS ||--o{ SALES : places
    SALES ||--|{ SALE_ITEMS : contains
    BOOKS ||--o{ SALE_ITEMS : included_in

    CUSTOMERS {
        INTEGER CustomerId PK
        TEXT FullName "NOT NULL"
        TEXT Phone
        TEXT Email
    }

    BOOKS {
        INTEGER BookId PK
        TEXT Title "NOT NULL"
        TEXT Author "NOT NULL"
        TEXT ISBN
        REAL Price "NOT NULL"
        INTEGER StockQuantity "NOT NULL"
    }

    SALES {
        INTEGER SaleId PK
        INTEGER CustomerId FK
        TEXT SaleDate "NOT NULL"
        REAL TotalAmount "NOT NULL"
    }

    SALE_ITEMS {
        INTEGER SaleItemId PK
        INTEGER SaleId FK
        INTEGER BookId FK
        INTEGER Quantity "NOT NULL"
        REAL UnitPrice "NOT NULL"
    }
```

## Relationships

- Each customer may have zero or many sales.
- Each sale belongs to zero or one customer. The database permits a guest sale with a null customer.
- Each sale contains one or more sale items.
- Each sale item belongs to one sale.
- Each book may appear in zero or many sale items.

## Constraints

- `Customers.FullName` must not be empty.
- `Books.Title` and `Books.Author` are required.
- `Books.Price` cannot be negative.
- `Books.StockQuantity` cannot be negative.
- `SaleItems.Quantity` must be greater than zero.
- Deleting a book or customer may be restricted if referenced by existing records.
