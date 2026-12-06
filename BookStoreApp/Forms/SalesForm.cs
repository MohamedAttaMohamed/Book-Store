using BookStoreApp.Models;
using BookStoreApp.Services;
using System.ComponentModel;

namespace BookStoreApp.Forms;

public sealed class SalesForm : Form
{
    private readonly BookStoreService _service;
    private readonly ComboBox _customer = new() { Location = new Point(100, 15), Width = 260 };
    private readonly ComboBox _book = new() { Location = new Point(100, 55), Width = 260 };
    private readonly NumericUpDown _quantity = new() { Location = new Point(370, 55), Width = 70, Minimum = 1, Maximum = 1000, Value = 1 };
    private readonly BindingList<CartItem> _cart = new();
    private readonly DataGridView _grid;
    private readonly Label _total = new() { Location = new Point(15, 300), Width = 250, Font = new Font("Segoe UI", 12, FontStyle.Bold) };

    public SalesForm(BookStoreService service)
    {
        _service = service;
        Text = "New Sale";
        Size = new Size(760, 450);
        StartPosition = FormStartPosition.CenterParent;

        _customer.DisplayMember = nameof(Customer.FullName);
        _customer.DataSource = _service.Customers.GetAll();
        _book.DisplayMember = nameof(Book.Title);
        _book.DataSource = _service.Books.GetAll();

        _grid = new DataGridView
        {
            Location = new Point(15, 95),
            Size = new Size(710, 190),
            ReadOnly = true,
            AutoGenerateColumns = true,
            DataSource = _cart
        };

        var add = new Button { Text = "Add to Cart", Location = new Point(450, 52), Width = 120 };
        var remove = new Button { Text = "Remove", Location = new Point(580, 52), Width = 100 };
        var checkout = new Button { Text = "Checkout", Location = new Point(580, 295), Width = 145, Height = 45 };

        add.Click += AddToCart;
        remove.Click += RemoveLine;
        checkout.Click += Checkout;
        _cart.ListChanged += (s, e) => UpdateTotal();

        Controls.AddRange([
            new Label { Text = "Customer", Location = new Point(15, 18), Width = 80 }, _customer,
            new Label { Text = "Book", Location = new Point(15, 58), Width = 80 }, _book, _quantity, add, remove,
            _grid, _total, checkout
        ]);
        UpdateTotal();
    }

    private void AddToCart(object? sender, EventArgs e)
    {
        if (_book.SelectedItem is not Book book) return;

        var quantity = (int)_quantity.Value;
        if (quantity > book.StockQuantity)
        {
            MessageBox.Show("Not enough stock for this book.");
            return;
        }

        var item = _cart.FirstOrDefault(line => line.BookId == book.Id);
        if (item != null)
        {
            AddMoreToExistingItem(item, quantity, book.StockQuantity);
            return;
        }

        _cart.Add(new CartItem
        {
            BookId = book.Id,
            Title = book.Title,
            Quantity = quantity,
            UnitPrice = book.Price
        });
    }

    private void AddMoreToExistingItem(CartItem item, int quantity, int stockQuantity)
    {
        var finalQuantity = item.Quantity + quantity;
        if (finalQuantity > stockQuantity)
        {
            MessageBox.Show("Cart quantity would exceed available stock.");
            return;
        }
        item.Quantity = finalQuantity;
        _grid.Refresh();
        UpdateTotal();
    }

    private void RemoveLine(object? sender, EventArgs e)
    {
        if (_grid.CurrentRow == null) return;
        if (_grid.CurrentRow.DataBoundItem is not CartItem item) return;
        _cart.Remove(item);
    }

    private void Checkout(object? sender, EventArgs e)
    {
        if (_cart.Count == 0)
        {
            MessageBox.Show("Add at least one book to the sale.");
            return;
        }
        if (_customer.SelectedItem is not Customer customer)
        {
            MessageBox.Show("Select a customer.");
            return;
        }

        var lines = _cart.Select(item => new SaleLine
        {
            BookId = item.BookId,
            Quantity = item.Quantity,
            UnitPrice = item.UnitPrice
        }).ToList();

        var saleId = _service.Sales.CreateSale(customer.Id, lines);
        if (saleId < 0)
        {
            MessageBox.Show("Sale cancelled: one or more books have insufficient stock.");
            return;
        }

        var total = lines.Sum(line => line.LineTotal);
        MessageBox.Show($"Sale #{saleId} completed.\nCustomer: {customer.FullName}\nTotal: {total:C}", "Receipt");
        _cart.Clear();
    }

    private void UpdateTotal()
    {
        _total.Text = $"Total: {_cart.Sum(item => item.LineTotal):C}";
    }
}
