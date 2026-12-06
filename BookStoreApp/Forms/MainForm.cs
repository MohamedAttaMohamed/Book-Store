using BookStoreApp.Data;
using BookStoreApp.Services;

namespace BookStoreApp.Forms;

public sealed class MainForm : Form
{
    private readonly BookStoreService _service;

    public MainForm()
    {
        Text = "Book Store System";
        Size = new Size(700, 430);
        StartPosition = FormStartPosition.CenterScreen;

        var database = new Database(new AppConfiguration());
        _service = new BookStoreService(database);

        var title = new Label
        {
            Text = "Book Store Management System",
            Font = new Font("Segoe UI", 18, FontStyle.Bold),
            Dock = DockStyle.Top,
            Height = 70,
            TextAlign = ContentAlignment.MiddleCenter
        };

        var panel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            Padding = new Padding(190, 25, 20, 20)
        };

        panel.Controls.Add(CreateButton("Books & Inventory", OpenBooks));
        panel.Controls.Add(CreateButton("Customers", OpenCustomers));
        panel.Controls.Add(CreateButton("New Sale", OpenSales));
        panel.Controls.Add(CreateButton("Reports", OpenReports));
        Controls.Add(panel);
        Controls.Add(title);
    }

    private Button CreateButton(string text, EventHandler handler)
    {
        var button = new Button
        {
            Text = text,
            Size = new Size(300, 55),
            Margin = new Padding(0, 8, 0, 8)
        };
        button.Click += handler;
        return button;
    }

    private void OpenBooks(object? sender, EventArgs e)
    {
        using var form = new BooksForm(_service);
        form.ShowDialog(this);
    }

    private void OpenCustomers(object? sender, EventArgs e)
    {
        using var form = new CustomersForm(_service);
        form.ShowDialog(this);
    }

    private void OpenSales(object? sender, EventArgs e)
    {
        using var form = new SalesForm(_service);
        form.ShowDialog(this);
    }

    private void OpenReports(object? sender, EventArgs e)
    {
        using var form = new ReportsForm(_service);
        form.ShowDialog(this);
    }
}
