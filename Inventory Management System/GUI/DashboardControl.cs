using Inventory_Management_System.Data;
using Inventory_Management_System.Managers;
using Inventory_Management_System.Services;
using Inventory_Management_System.Models;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Inventory_Management_System.GUI
{
    public partial class DashboardControl : UserControl
    {
        private readonly InventoryDbContext _context;
        private readonly ProductManager _productManager;
        private readonly StockMovementManager _stockMovementManager;
        private readonly AlertService _alertService;
        private readonly ReportService _reportService;

        public DashboardControl(InventoryDbContext context)
        {
            InitializeComponent();
            Font = SystemFonts.MessageBoxFont;
            _context = context;
            _productManager = new ProductManager(_context);
            _stockMovementManager = new StockMovementManager(_context);
            _alertService = new AlertService(_context);
            _reportService = new ReportService(_context);
            panelKPIs.SizeChanged += (_, _) => ApplyKpiLayout();
            SizeChanged += (_, _) => ApplyDashboardLayout();
            ApplyDashboardLayout();
            ApplyKpiLayout();
        }

        private void ApplyDashboardLayout()
        {
            var margin = 20;
            var clientWidth = ClientSize.Width;

            lblTitle.Location = new Point(margin, margin);
            btnRefresh.Location = new Point(clientWidth - margin - btnRefresh.Width, margin);

            panelKPIs.Location = new Point(margin, lblTitle.Bottom + margin);
            panelKPIs.Size = new Size(clientWidth - margin * 2, panelKPIs.Height);

            groupBoxQuickStats.Location = new Point(margin, panelKPIs.Bottom + margin);

            var topProductsX = groupBoxQuickStats.Right + margin;
            var topProductsWidth = Math.Max(200, clientWidth - margin - topProductsX);
            groupBoxTopProducts.Location = new Point(topProductsX, groupBoxQuickStats.Top);
            groupBoxTopProducts.Size = new Size(topProductsWidth, groupBoxTopProducts.Height);

            var alertsHeight = groupBoxAlerts.Height;
            groupBoxRecentActivity.Location = new Point(margin, groupBoxQuickStats.Bottom + margin);
            groupBoxRecentActivity.Size = new Size(Math.Max(200, clientWidth - margin * 3 - groupBoxAlerts.Width), alertsHeight);

            groupBoxAlerts.Location = new Point(clientWidth - margin - groupBoxAlerts.Width, groupBoxRecentActivity.Top);

            groupBoxTopProducts.Location = new Point(margin, groupBoxRecentActivity.Bottom + margin);
            groupBoxTopProducts.Size = new Size(clientWidth - margin * 2, groupBoxTopProducts.Height);

            lblLastUpdated.Location = new Point(margin, groupBoxTopProducts.Bottom + margin);
        }

        private void DashboardControl_Load(object sender, EventArgs e)
        {
            LoadDashboardData();
        }

        private async void LoadDashboardData()
        {
            try
            {
                // Show loading state
                Cursor = Cursors.WaitCursor;

                // Load inventory report
                var inventoryReport = await _reportService.GenerateInventorySummaryReportAsync();
                var profitReport = await _reportService.GenerateProfitReportAsync();

                // Update KPIs
                lblTotalValueAmount.Text = inventoryReport.TotalStockValue.ToString("C2");
                lblLowStockValue.Text = inventoryReport.LowStockProducts.ToString();
                lblOutOfStockValue.Text = inventoryReport.OutOfStockProducts.ToString();
                lblProfitValue.Text = profitReport.GrossProfit.ToString("C2");

                // Load alert summary
                var alertSummary = await _alertService.GetAlertSummaryAsync();
                lblCriticalAlertsValue.Text = alertSummary.CriticalAlerts.ToString();

                // Update quick stats
                lblProductsValue.Text = inventoryReport.TotalProducts.ToString();
                lblCategoriesValue.Text = inventoryReport.TotalCategories.ToString();
                lblSuppliersValue.Text = inventoryReport.TotalSuppliers.ToString();

                // Load recent movements
                var recentMovements = await _stockMovementManager.GetRecentMovementsAsync(10);
                var movementDisplay = recentMovements.Select(m => new
                {
                    Date = m.MovementDate.ToString("MM/dd/yyyy HH:mm"),
                    Product = m.Product?.Name ?? "N/A",
                    Type = m.Type.ToString(),
                    Quantity = m.Quantity,
                    User = m.User
                }).ToList();

                dgvRecentMovements.DataSource = movementDisplay;
                FormatRecentMovementsGrid();

                // Load alerts
                var alerts = await _alertService.GetAlertsBySeverityAsync(Models.AlertSeverity.Critical);
                if (alerts.Count == 0)
                {
                    // If no critical, show warnings
                    alerts = await _alertService.GetAlertsBySeverityAsync(Models.AlertSeverity.Warning);
                }

                var alertDisplay = alerts.Take(10).Select(a => new
                {
                    Severity = GetSeverityIcon(a.Severity),
                    Product = a.ProductName,
                    Status = a.AlertType.ToString()
                }).ToList();

                dgvAlerts.DataSource = alertDisplay;
                FormatAlertsGrid();

                // Load top products by stock value
                var topProducts = await _productManager.GetAllProductsAsync();
                var topProductsDisplay = topProducts
                    .OrderByDescending(p => p.CurrentStock * p.Price)
                    .Take(5)
                    .Select(p => new
                    {
                        SKU = p.SKU,
                        Product = p.Name,
                        Stock = p.CurrentStock,
                        Price = p.Price.ToString("C2"),
                        Value = (p.CurrentStock * p.Price).ToString("C2")
                    }).ToList();

                dgvTopProducts.DataSource = topProductsDisplay;
                FormatTopProductsGrid();

                // Update last updated timestamp
                lblLastUpdated.Text = $"Last updated: {DateTime.Now:g}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading dashboard: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void FormatRecentMovementsGrid()
        {
            if (dgvRecentMovements.Columns.Count > 0)
            {
                dgvRecentMovements.Columns["Date"].HeaderText = "Date & Time";
                dgvRecentMovements.Columns["Date"].Width = 130;
                dgvRecentMovements.Columns["Product"].HeaderText = "Product";
                dgvRecentMovements.Columns["Product"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dgvRecentMovements.Columns["Type"].HeaderText = "Type";
                dgvRecentMovements.Columns["Type"].Width = 100;
                dgvRecentMovements.Columns["Quantity"].HeaderText = "Qty";
                dgvRecentMovements.Columns["Quantity"].Width = 60;
                dgvRecentMovements.Columns["User"].HeaderText = "User";
                dgvRecentMovements.Columns["User"].Width = 100;

                dgvRecentMovements.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 215);
                dgvRecentMovements.DefaultCellStyle.SelectionForeColor = Color.White;
            }
        }

        private void FormatAlertsGrid()
        {
            if (dgvAlerts.Columns.Count > 0)
            {
                dgvAlerts.Columns["Severity"].HeaderText = "";
                dgvAlerts.Columns["Severity"].Width = 40;
                dgvAlerts.Columns["Product"].HeaderText = "Product";
                dgvAlerts.Columns["Product"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dgvAlerts.Columns["Status"].HeaderText = "Status";
                dgvAlerts.Columns["Status"].Width = 100;

                dgvAlerts.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 59, 48);
                dgvAlerts.DefaultCellStyle.SelectionForeColor = Color.White;
            }
        }

        private void FormatTopProductsGrid()
        {
            if (dgvTopProducts.Columns.Count > 0)
            {
                dgvTopProducts.Columns["SKU"].HeaderText = "SKU";
                dgvTopProducts.Columns["SKU"].Width = 80;
                dgvTopProducts.Columns["Product"].HeaderText = "Product Name";
                dgvTopProducts.Columns["Product"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dgvTopProducts.Columns["Stock"].HeaderText = "Stock";
                dgvTopProducts.Columns["Stock"].Width = 70;
                dgvTopProducts.Columns["Price"].HeaderText = "Price";
                dgvTopProducts.Columns["Price"].Width = 80;
                dgvTopProducts.Columns["Value"].HeaderText = "Total Value";
                dgvTopProducts.Columns["Value"].Width = 100;

                dgvTopProducts.DefaultCellStyle.SelectionBackColor = Color.FromArgb(52, 199, 89);
                dgvTopProducts.DefaultCellStyle.SelectionForeColor = Color.White;
            }
        }

        private string GetSeverityIcon(Models.AlertSeverity severity)
        {
            return severity switch
            {
                Models.AlertSeverity.Critical => "🔴",
                Models.AlertSeverity.Warning => "🟡",
                Models.AlertSeverity.Info => "🔵",
                _ => "⚪"
            };
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadDashboardData();
        }

        private void dgvTopProducts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvRecentMovements_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void ApplyKpiLayout()
        {
            var panels = new[] { panelKPI1, panelKPI2, panelKPI3, panelKPI4 };
            var spacing = 10;
            var totalSpacing = spacing * (panels.Length - 1);
            var width = Math.Max(0, panelKPIs.ClientSize.Width - totalSpacing);
            var panelWidth = width / panels.Length;

            var x = 0;
            foreach (var panel in panels)
            {
                panel.Location = new Point(x, 0);
                panel.Size = new Size(panelWidth, panelKPIs.Height);
                x += panelWidth + spacing;
            }
        }
    }
}