using BookStoreApp.Models;
using BookStoreApp.Services;

namespace BookStoreApp.Forms;

public sealed class CustomersForm : Form
{
    private readonly BookStoreService _service;
    private readonly DataGridView _grid = new() { Dock = DockStyle.Bottom, Height = 320, ReadOnly = true, AutoGenerateColumns = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect };

    public CustomersForm(BookStoreService service)
    {
        _service = service;
        Text = "Customers";
        Size = new Size(700, 480);
        StartPosition = FormStartPosition.CenterParent;

        var add = new Button { Text = "Add", Location = new Point(15, 15), Width = 100 };
        var edit = new Button { Text = "Edit", Location = new Point(125, 15), Width = 100 };
        var delete = new Button { Text = "Delete", Location = new Point(235, 15), Width = 100 };
        add.Click += (s, e) => OpenEditor(new Customer());
        edit.Click += (s, e) => EditSelected();
        delete.Click += (s, e) => DeleteSelected();

        Controls.Add(add);
        Controls.Add(edit);
        Controls.Add(delete);
        Controls.Add(_grid);
        LoadCustomers();
    }

    private void LoadCustomers()
    {
        _grid.DataSource = _service.Customers.GetAll();
    }

    private void EditSelected()
    {
        if (_grid.CurrentRow == null) return;
        if (_grid.CurrentRow.DataBoundItem is not Customer customer) return;
        OpenEditor(customer);
    }

    private void DeleteSelected()
    {
        if (_grid.CurrentRow == null) return;
        if (_grid.CurrentRow.DataBoundItem is not Customer customer) return;
        var answer = MessageBox.Show($"Delete '{customer.FullName}'?", "Confirm", MessageBoxButtons.YesNo);
        if (answer != DialogResult.Yes) return;
        _service.Customers.Delete(customer.Id);
        LoadCustomers();
    }

    private void OpenEditor(Customer customer)
    {
        using var form = new CustomerEditorForm(customer);
        if (form.ShowDialog(this) != DialogResult.OK) return;
        var error = _service.ValidateCustomer(customer);
        if (error.Length > 0)
        {
            MessageBox.Show(error);
            return;
        }
        if (customer.Id == 0) _service.Customers.Add(customer);
        if (customer.Id > 0) _service.Customers.Update(customer);
        LoadCustomers();
    }
}
