using BookStoreApp.Models;
using BookStoreApp.Services;

namespace BookStoreApp.Forms;

public sealed class BooksForm : Form
{
    private readonly BookStoreService _service;
    private readonly DataGridView _grid = new() { Dock = DockStyle.Bottom, Height = 300, ReadOnly = true, AutoGenerateColumns = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect };

    public BooksForm(BookStoreService service)
    {
        _service = service;
        Text = "Books & Inventory";
        Size = new Size(900, 520);
        StartPosition = FormStartPosition.CenterParent;

        var search = new TextBox { Location = new Point(15, 15), Width = 300 };
        var searchButton = new Button { Text = "Search", Location = new Point(325, 13), Width = 90 };
        var addButton = new Button { Text = "Add", Location = new Point(430, 13), Width = 90 };
        var editButton = new Button { Text = "Edit", Location = new Point(530, 13), Width = 90 };
        var deleteButton = new Button { Text = "Delete", Location = new Point(630, 13), Width = 90 };

        searchButton.Click += (s, e) => LoadBooks(search.Text);
        addButton.Click += (s, e) => OpenEditor(new Book());
        editButton.Click += (s, e) => EditSelected();
        deleteButton.Click += (s, e) => DeleteSelected();

        Controls.Add(search);
        Controls.Add(searchButton);
        Controls.Add(addButton);
        Controls.Add(editButton);
        Controls.Add(deleteButton);
        Controls.Add(_grid);
        LoadBooks();
    }

    private void LoadBooks(string search = "")
    {
        _grid.DataSource = _service.Books.GetAll(search);
    }

    private void EditSelected()
    {
        if (_grid.CurrentRow == null) return;
        if (_grid.CurrentRow.DataBoundItem is not Book book) return;
        OpenEditor(book);
    }

    private void DeleteSelected()
    {
        if (_grid.CurrentRow == null) return;
        if (_grid.CurrentRow.DataBoundItem is not Book book) return;
        var answer = MessageBox.Show($"Delete '{book.Title}'?", "Confirm", MessageBoxButtons.YesNo);
        if (answer != DialogResult.Yes) return;
        _service.Books.Delete(book.Id);
        LoadBooks();
    }

    private void OpenEditor(Book book)
    {
        using var form = new BookEditorForm(book);
        if (form.ShowDialog(this) != DialogResult.OK) return;
        var error = _service.ValidateBook(book);
        if (error.Length > 0)
        {
            MessageBox.Show(error);
            return;
        }
        if (book.Id == 0) _service.Books.Add(book);
        if (book.Id > 0) _service.Books.Update(book);
        LoadBooks();
    }
}
