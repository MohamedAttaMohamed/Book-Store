using BookStoreApp.Models;

namespace BookStoreApp.Forms;

public sealed class BookEditorForm : Form
{
    private readonly Book _book;
    private readonly TextBox _title;
    private readonly TextBox _author;
    private readonly TextBox _isbn;
    private readonly TextBox _price;
    private readonly TextBox _stock;

    public BookEditorForm(Book book)
    {
        _book = book;
        Text = book.Id == 0 ? "Add Book" : "Edit Book";
        Size = new Size(430, 330);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;

        _title = CreateTextBox(20, book.Title);
        _author = CreateTextBox(70, book.Author);
        _isbn = CreateTextBox(120, book.ISBN);
        _price = CreateTextBox(170, book.Price.ToString("0.00"));
        _stock = CreateTextBox(220, book.StockQuantity.ToString());

        var save = new Button { Text = "Save", DialogResult = DialogResult.OK, Location = new Point(100, 260), Size = new Size(100, 35) };
        var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Location = new Point(210, 260), Size = new Size(100, 35) };
        save.Click += SaveBook;

        Controls.AddRange([
            CreateLabel("Title", 20), _title,
            CreateLabel("Author", 70), _author,
            CreateLabel("ISBN", 120), _isbn,
            CreateLabel("Price", 170), _price,
            CreateLabel("Stock", 220), _stock,
            save, cancel
        ]);
        AcceptButton = save;
        CancelButton = cancel;
    }

    private TextBox CreateTextBox(int y, string value)
    {
        return new TextBox { Location = new Point(100, y), Width = 280, Text = value };
    }

    private Label CreateLabel(string text, int y)
    {
        return new Label { Text = text, Location = new Point(20, y + 3), Width = 70 };
    }

    private void SaveBook(object? sender, EventArgs e)
    {
        _book.Title = _title.Text.Trim();
        _book.Author = _author.Text.Trim();
        _book.ISBN = _isbn.Text.Trim();
        decimal.TryParse(_price.Text, out var parsedPrice);
        int.TryParse(_stock.Text, out var parsedStock);
        _book.Price = parsedPrice;
        _book.StockQuantity = parsedStock;
    }
}
