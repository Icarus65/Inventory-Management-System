using Inventory_Management_System.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Inventory_Management_System.GUI
{
    public partial class MainForm : UserControl
    {
        private InventoryDbContext _context;
        private Button _currentActiveButton;
        private UserControl _currentControl;
        private System.Windows.Forms.Timer _clockTimer;

        public MainForm()
        {
            InitializeComponent();
            Font = SystemFonts.MessageBoxFont;
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            try
            {
                var dbPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "inventory.db");
                var optionsBuilder = new DbContextOptionsBuilder<InventoryDbContext>();
                optionsBuilder.UseSqlite($"Data Source={dbPath}");

                _context = new InventoryDbContext(optionsBuilder.Options);

                if (!_context.Database.GetMigrations().Any())
                {
                    _context.Database.EnsureCreated();
                }
                else
                {
                    _context.Database.Migrate();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database initialization error: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            // Initialize clock timer
            _clockTimer = new System.Windows.Forms.Timer
            {
                Interval = 1000 // Update every second
            };
            _clockTimer.Tick += ClockTimer_Tick;
            _clockTimer.Start();

            // Update date/time immediately
            UpdateDateTime();

            // Load dashboard by default
            btnDashboard_Click(this, EventArgs.Empty);
        }

        private void ClockTimer_Tick(object sender, EventArgs e)
        {
            UpdateDateTime();
        }

        private void UpdateDateTime()
        {
            lblCurrentDateTime.Text = $"📅 {DateTime.Now:MMMM dd, yyyy HH:mm:ss}";
        }

        private void LoadControl(UserControl control, string pageName)
        {
            // Clear current control
            if (_currentControl != null)
            {
                panelContent.Controls.Remove(_currentControl);
                _currentControl.Dispose();
            }

            // Load new control
            _currentControl = control;
            control.Dock = DockStyle.Fill;
            panelContent.Controls.Add(control);
            control.BringToFront();

            // Update page title
            lblCurrentPage.Text = pageName;
        }

        private void HighlightButton(Button button)
        {
            // Reset previous button
            if (_currentActiveButton != null)
            {
                _currentActiveButton.BackColor = Color.FromArgb(45, 45, 48);
                _currentActiveButton.ForeColor = Color.White;
            }

            // Highlight current button
            button.BackColor = Color.FromArgb(0, 120, 215);
            button.ForeColor = Color.White;
            _currentActiveButton = button;
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            HighlightButton(btnDashboard);
            LoadControl(new DashboardControl(_context), "Dashboard");
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            HighlightButton(btnProducts);
            LoadControl(new ProductControl(_context), "Products Management");
        }

        private void btnStock_Click(object sender, EventArgs e)
        {
            HighlightButton(btnStock);
            LoadControl(new StockControl(_context), "Stock Movement");
        }

        private void btnSuppliers_Click(object sender, EventArgs e)
        {
            HighlightButton(btnSuppliers);
            LoadControl(new SupplierControl(_context), "Suppliers Management");
        }

        private void btnSales_Click(object sender, EventArgs e)
        {
            HighlightButton(btnSales);
            LoadControl(new SalesControl(_context), "Sales Tracking");
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            HighlightButton(btnReports);
            LoadControl(new ReportControl(_context), "Reports & Analytics");
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            HighlightButton(btnSettings);
            MessageBox.Show("Settings functionality coming soon!", "Settings",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        //protected override void Dispose(bool disposing)
        //{
        //    if (disposing)
        //    {
        //        _clockTimer?.Stop();
        //        _clockTimer?.Dispose();
        //        _currentControl?.Dispose();
        //        _context?.Dispose();
        //        components?.Dispose();
        //    }
        //    base.Dispose(disposing);
        //}
    }
}
