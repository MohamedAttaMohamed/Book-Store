using BookStoreApp.Services;

namespace BookStoreApp.Forms;

public sealed class ReportsForm : Form
{
    private readonly BookStoreService _service;
    private readonly TabControl _tabs = new() { Dock = DockStyle.Fill };

    public ReportsForm(BookStoreService service)
    {
        _service = service;
        Text = "Reports";
        Size = new Size(850, 520);
        StartPosition = FormStartPosition.CenterParent;

        var salesPage = new TabPage("Sales Report");
        var salesGrid = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AutoGenerateColumns = true };
        salesGrid.DataSource = _service.Sales.GetSalesReport();
        salesPage.Controls.Add(salesGrid);

        var stockPage = new TabPage("Low Stock (Below 5)");
        var stockGrid = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AutoGenerateColumns = true };
        stockGrid.DataSource = _service.Sales.GetLowStockReport();
        stockPage.Controls.Add(stockGrid);

        _tabs.TabPages.Add(salesPage);
        _tabs.TabPages.Add(stockPage);
        Controls.Add(_tabs);
    }
}
