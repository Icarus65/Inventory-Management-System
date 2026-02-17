using Inventory_Management_System.Data;
using Inventory_Management_System.Models;
using Inventory_Management_System.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Inventory_Management_System.GUI
{
    public partial class SalesControl : UserControl
    {
        private readonly InventoryDbContext _context;
        private readonly ReportService _reportService;

        private DateTimePicker _dtStart;
        private DateTimePicker _dtEnd;
        private Button _btnApply;
        private Button _btnRefresh;
        private Label _lblTotalSales;
        private Label _lblTotalQuantity;
        private Label _lblTotalRevenue;
        private Label _lblAverageOrder;
        private DataGridView _grid;

        public SalesControl(InventoryDbContext context)
        {
            InitializeComponent();
            Font = SystemFonts.MessageBoxFont;
            _context = context;
            _reportService = new ReportService(_context);
            InitializeLayout();
            Load += SalesControl_Load;
        }

        private async void SalesControl_Load(object sender, EventArgs e)
        {
            await LoadSalesAsync();
        }

        private void InitializeLayout()
        {
            BackColor = Color.WhiteSmoke;
            Padding = new Padding(20);

            var filterPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 40,
                Padding = new Padding(10),
                FlowDirection = FlowDirection.LeftToRight
            };

            _dtStart = new DateTimePicker { Width = 140 };
            _dtEnd = new DateTimePicker { Width = 140 };
            _btnApply = new Button { Text = "Apply", Width = 80 };
            _btnRefresh = new Button { Text = "Refresh", Width = 80 };
            _btnApply.Click += async (_, _) => await LoadSalesAsync();
            _btnRefresh.Click += async (_, _) =>
            {
                _dtStart.Value = DateTime.Today.AddDays(-30);
                _dtEnd.Value = DateTime.Today;
                await LoadSalesAsync();
            };

            filterPanel.Controls.AddRange(new Control[]
            {
                new Label { Text = "Start", AutoSize = true, Padding = new Padding(0, 6, 0, 0) },
                _dtStart,
                new Label { Text = "End", AutoSize = true, Padding = new Padding(10, 6, 0, 0) },
                _dtEnd,
                _btnApply,
                _btnRefresh
            });

            var summaryPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 70,
                Padding = new Padding(10),
                ColumnCount = 4,
                RowCount = 1
            };
            summaryPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            summaryPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            summaryPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            summaryPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));

            _lblTotalSales = new Label { AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            _lblTotalQuantity = new Label { AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            _lblTotalRevenue = new Label { AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            _lblAverageOrder = new Label { AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };

            summaryPanel.Controls.Add(_lblTotalSales, 0, 0);
            summaryPanel.Controls.Add(_lblTotalQuantity, 1, 0);
            summaryPanel.Controls.Add(_lblTotalRevenue, 2, 0);
            summaryPanel.Controls.Add(_lblAverageOrder, 3, 0);

            _grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false
            };

            Controls.Add(_grid);
            Controls.Add(summaryPanel);
            Controls.Add(filterPanel);

            _dtStart.Value = DateTime.Today.AddDays(-30);
            _dtEnd.Value = DateTime.Today;
        }

        private async Task LoadSalesAsync()
        {
            var start = _dtStart.Value.Date;
            var end = _dtEnd.Value.Date.AddDays(1).AddTicks(-1);

            var report = await _reportService.GenerateSalesReportAsync(start, end);
            _lblTotalSales.Text = $"Sales: {report.TotalSales}";
            _lblTotalQuantity.Text = $"Quantity: {report.TotalQuantitySold}";
            _lblTotalRevenue.Text = $"Revenue: {report.TotalRevenue:C2}";
            _lblAverageOrder.Text = $"Avg Order: {report.AverageOrderValue:C2}";

            var sales = await _context.StockMovements
                .Include(sm => sm.Product)
                .Where(sm => sm.Type == MovementType.Sale && sm.MovementDate >= start && sm.MovementDate <= end)
                .OrderByDescending(sm => sm.MovementDate)
                .Select(sm => new
                {
                    Date = sm.MovementDate,
                    Product = sm.Product != null ? sm.Product.Name : "N/A",
                    Quantity = sm.Quantity,
                    UnitPrice = sm.UnitPrice,
                    Total = sm.UnitPrice.HasValue ? sm.UnitPrice.Value * sm.Quantity : 0m,
                    User = sm.User
                })
                .ToListAsync();

            _grid.DataSource = sales;
        }
    }
}
