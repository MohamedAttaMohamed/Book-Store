# Book Store System Test Cases

## TC-001: Launch Application

**Steps:**
1. Double-click `Launch-BookStore.bat`.

**Expected:** The main application window opens successfully.

## TC-002: Database Initialization

**Steps:**
1. Run the application for the first time.
2. Open `BookStoreApp/bin/Debug/net8.0-windows/Data`.

**Expected:** `BookStore.db` is created and sample data is available.

## TC-003: Add Book

**Precondition:** Application is open.

**Steps:**
1. Open **Books & Inventory**.
2. Click **Add**.
3. Enter title, author, ISBN, price, and stock.
4. Click **Save**.

**Expected:** The new book appears in the books grid.

## TC-004: Reject Empty Book Title

**Steps:**
1. Open the add-book form.
2. Leave title empty.
3. Enter valid author and stock values.
4. Save.

**Expected:** The system displays "Book title is required." and does not save the book.

## TC-005: Reject Negative Book Stock

**Steps:**
1. Open the add-book form.
2. Enter valid title and author values.
3. Enter negative stock.
4. Save.

**Expected:** The system displays "Stock cannot be negative." and does not save the book.

## TC-006: Search Book

**Steps:**
1. Open **Books & Inventory**.
2. Enter a known title, author, or ISBN in the search box.
3. Click **Search**.

**Expected:** Only matching books are displayed.

## TC-007: Edit Book

**Steps:**
1. Select an existing book.
2. Click **Edit**.
3. Change the price or stock.
4. Click **Save**.

**Expected:** Updated values appear in the books grid.

## TC-008: Delete Book

**Steps:**
1. Select a book.
2. Click **Delete**.
3. Confirm deletion.

**Expected:** The book is removed from the grid and database.

## TC-009: Add Customer

**Steps:**
1. Open **Customers**.
2. Click **Add**.
3. Enter name, phone, and email.
4. Save.

**Expected:** The customer appears in the customer grid.

## TC-010: Reject Empty Customer Name

**Steps:**
1. Open the add-customer form.
2. Leave name empty.
3. Save.

**Expected:** The system displays "Customer name is required." and does not save the customer.

## TC-011: Complete Sale

**Steps:**
1. Open **New Sale**.
2. Select a customer.
3. Select a book.
4. Enter a valid quantity.
5. Click **Add to Cart**.
6. Click **Checkout**.

**Expected:** A receipt displays the sale number and total. Stock is reduced and the cart is cleared.

## TC-012: Reject Sale Without Cart Items

**Steps:**
1. Open **New Sale**.
2. Click **Checkout** without adding a book.

**Expected:** The system displays "Add at least one book to the sale." No sale is created.

## TC-013: Reject Sale Without Customer

**Steps:**
1. Open **New Sale**.
2. Add a book to the cart.
3. Do not select a customer.
4. Click **Checkout**.

**Expected:** The system displays "Select a customer." No sale is created.

## TC-014: Reject Quantity Above Stock

**Steps:**
1. Open **New Sale**.
2. Select a book.
3. Enter a quantity greater than available stock.
4. Add to cart.

**Expected:** The system displays an insufficient-stock message and does not add the item.

## TC-015: Automatic Stock Reduction

**Precondition:** A book has known stock quantity.

**Steps:**
1. Add one unit of the book to the cart.
2. Complete the sale.
3. Open **Books & Inventory**.

**Expected:** The book stock decreases by the sold quantity.

## TC-016: View Sales Report

**Steps:**
1. Open **Reports**.
2. Select **Sales Report**.

**Expected:** Completed sales are shown with sale number, date, customer, and total.

## TC-017: View Low-Stock Report

**Steps:**
1. Open **Reports**.
2. Select **Low Stock (Below 5)**.

**Expected:** Books with stock less than five are displayed.

## Test Summary

| Area | Test Cases |
|---|---|
| Application startup | TC-001, TC-002 |
| Book management | TC-003 to TC-008 |
| Customer management | TC-009, TC-010 |
| Sales | TC-011 to TC-015 |
| Reports | TC-016, TC-017 |
