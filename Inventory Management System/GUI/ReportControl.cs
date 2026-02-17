using Inventory_Management_System.Data;
using Inventory_Management_System.Services;
using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Inventory_Management_System.GUI
{
    public partial class ReportControl : UserControl
    {
        private readonly InventoryDbContext _context;
        private readonly ReportService _reportService;

        private Label _lblProducts;
        private Label _lblCategories;
        private Label _lblSuppliers;
        private Label _lblStockValue;
        private Label _lblLowStock;
        private Label _lblOutOfStock;
        private Button _btnRefresh;
        private DataGridView _gridLowStock;

        public ReportControl(InventoryDbContext context)
        {
            InitializeComponent();
            Font = SystemFonts.MessageBoxFont;
            _context = context;
            _reportService = new ReportService(_context);
            InitializeLayout();
            Load += ReportControl_Load;
        }

        private async void ReportControl_Load(object sender, EventArgs e)
        {
            await LoadReportsAsync();
        }

        private void InitializeLayout()
        {
            BackColor = Color.WhiteSmoke;
            Padding = new Padding(20);

            var summaryPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 120,
                Padding = new Padding(10),
                ColumnCount = 3,
                RowCount = 2
            };
            summaryPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33));
            summaryPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33));
            summaryPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34));
            summaryPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
            summaryPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));

            _lblProducts = new Label { AutoSize = true };
            _lblCategories = new Label { AutoSize = true };
            _lblSuppliers = new Label { AutoSize = true };
            _lblStockValue = new Label { AutoSize = true };
            _lblLowStock = new Label { AutoSize = true };
            _lblOutOfStock = new Label { AutoSize = true };

            summaryPanel.Controls.Add(_lblProducts, 0, 0);
            summaryPanel.Controls.Add(_lblCategories, 1, 0);
            summaryPanel.Controls.Add(_lblSuppliers, 2, 0);
            summaryPanel.Controls.Add(_lblStockValue, 0, 1);
            summaryPanel.Controls.Add(_lblLowStock, 1, 1);
            summaryPanel.Controls.Add(_lblOutOfStock, 2, 1);

            var buttonPanel = new Panel { Dock = DockStyle.Top, Height = 40, Padding = new Padding(10) };
            _btnRefresh = new Button { Text = "Refresh", Width = 90, Location = new Point(10, 5) };
            _btnRefresh.Click += async (_, _) => await LoadReportsAsync();
            buttonPanel.Controls.Add(_btnRefresh);

            _gridLowStock = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false
            };

            Controls.Add(_gridLowStock);
            Controls.Add(buttonPanel);
            Controls.Add(summaryPanel);
        }

        private async Task LoadReportsAsync()
        {
            var summary = await _reportService.GenerateInventorySummaryReportAsync();
            _lblProducts.Text = $"Total Products: {summary.TotalProducts}";
            _lblCategories.Text = $"Total Categories: {summary.TotalCategories}";
            _lblSuppliers.Text = $"Total Suppliers: {summary.TotalSuppliers}";
            _lblStockValue.Text = $"Stock Value: {summary.TotalStockValue:C2}";
            _lblLowStock.Text = $"Low Stock: {summary.LowStockProducts}";
            _lblOutOfStock.Text = $"Out of Stock: {summary.OutOfStockProducts}";

            var lowStock = await _reportService.GenerateLowStockReportAsync();
            _gridLowStock.DataSource = lowStock;
        }
    }
}
