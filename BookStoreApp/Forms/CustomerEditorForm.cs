using BookStoreApp.Models;

namespace BookStoreApp.Forms;

public sealed class CustomerEditorForm : Form
{
    private readonly Customer _customer;

    public CustomerEditorForm(Customer customer)
    {
        _customer = customer;
        Text = customer.Id == 0 ? "Add Customer" : "Edit Customer";
        Size = new Size(430, 280);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;

        var name = new TextBox { Text = customer.FullName, Location = new Point(120, 30), Width = 260 };
        var phone = new TextBox { Text = customer.Phone, Location = new Point(120, 80), Width = 260 };
        var email = new TextBox { Text = customer.Email, Location = new Point(120, 130), Width = 260 };
        Controls.AddRange([
            new Label { Text = "Name", Location = new Point(30, 33), Width = 80 }, name,
            new Label { Text = "Phone", Location = new Point(30, 83), Width = 80 }, phone,
            new Label { Text = "Email", Location = new Point(30, 133), Width = 80 }, email
        ]);

        var save = new Button { Text = "Save", DialogResult = DialogResult.OK, Location = new Point(120, 180), Width = 100 };
        var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Location = new Point(230, 180), Width = 100 };
        save.Click += (s, e) =>
        {
            _customer.FullName = name.Text.Trim();
            _customer.Phone = phone.Text.Trim();
            _customer.Email = email.Text.Trim();
        };
        Controls.Add(save);
        Controls.Add(cancel);
        AcceptButton = save;
        CancelButton = cancel;
    }
}
