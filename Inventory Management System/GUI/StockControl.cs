using Inventory_Management_System.Data;
using Inventory_Management_System.Managers;
using Inventory_Management_System.Models;
using System;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Inventory_Management_System.GUI
{
    public partial class StockControl : UserControl
    {
        private readonly InventoryDbContext _context;
        private readonly StockMovementManager _stockMovementManager;
        private readonly ProductManager _productManager;

        private DataGridView _grid;
        private ComboBox _cmbProduct;
        private ComboBox _cmbType;
        private TextBox _txtQuantity;
        private TextBox _txtUnitPrice;
        private TextBox _txtNotes;
        private TextBox _txtUser;
        private Button _btnRecord;
        private Button _btnRefresh;
        private TextBox _txtSearch;
        private List<StockMovementRow> _allMovements = new();

        public StockControl(InventoryDbContext context)
        {
            InitializeComponent();
            Font = SystemFonts.MessageBoxFont;
            _context = context;
            _stockMovementManager = new StockMovementManager(_context);
            _productManager = new ProductManager(_context);
            InitializeLayout();
            Load += StockControl_Load;
        }

        private async void StockControl_Load(object sender, EventArgs e)
        {
            await LoadProductsAsync();
            await LoadMovementsAsync();
        }

        private void InitializeLayout()
        {
            BackColor = Color.WhiteSmoke;
            Padding = new Padding(20);

            var searchPanel = new Panel { Dock = DockStyle.Top, Height = 40, Padding = new Padding(10) };
            var lblSearch = new Label { Text = "Search", AutoSize = true, Location = new Point(0, 10) };
            _txtSearch = new TextBox { Width = 300, Location = new Point(60, 7) };
            _txtSearch.TextChanged += (_, _) => ApplyMovementFilter();
            searchPanel.Controls.AddRange(new Control[] { lblSearch, _txtSearch });

            var formPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 140,
                Padding = new Padding(10),
                ColumnCount = 4,
                RowCount = 3
            };
            formPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90));
            formPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
            formPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90));
            formPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
            formPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 35));
            formPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 35));
            formPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 35));

            _cmbProduct = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            _cmbType = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, DataSource = Enum.GetValues(typeof(MovementType)) };
            _txtQuantity = new TextBox();
            _txtUnitPrice = new TextBox();
            _txtNotes = new TextBox();
            _txtUser = new TextBox { Text = "System" };

            formPanel.Controls.Add(new Label { Text = "Product", AutoSize = true }, 0, 0);
            formPanel.Controls.Add(_cmbProduct, 1, 0);
            formPanel.Controls.Add(new Label { Text = "Type", AutoSize = true }, 2, 0);
            formPanel.Controls.Add(_cmbType, 3, 0);

            formPanel.Controls.Add(new Label { Text = "Quantity", AutoSize = true }, 0, 1);
            formPanel.Controls.Add(_txtQuantity, 1, 1);
            formPanel.Controls.Add(new Label { Text = "Unit Price", AutoSize = true }, 2, 1);
            formPanel.Controls.Add(_txtUnitPrice, 3, 1);

            formPanel.Controls.Add(new Label { Text = "Notes", AutoSize = true }, 0, 2);
            formPanel.Controls.Add(_txtNotes, 1, 2);
            formPanel.Controls.Add(new Label { Text = "User", AutoSize = true }, 2, 2);
            formPanel.Controls.Add(_txtUser, 3, 2);

            var buttonPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 40,
                Padding = new Padding(10),
                FlowDirection = FlowDirection.LeftToRight
            };
            _btnRecord = new Button { Text = "Record", Width = 90 };
            _btnRefresh = new Button { Text = "Refresh", Width = 90 };
            _btnRecord.Click += async (_, _) => await RecordMovementAsync();
            _btnRefresh.Click += async (_, _) => await LoadMovementsAsync();
            buttonPanel.Controls.AddRange(new Control[] { _btnRecord, _btnRefresh });

            _grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false
            };

            Controls.Add(_grid);
            Controls.Add(buttonPanel);
            Controls.Add(formPanel);
            Controls.Add(searchPanel);
        }

        private async Task LoadProductsAsync()
        {
            var products = await _productManager.GetAllProductsAsync();
            _cmbProduct.DataSource = products;
            _cmbProduct.DisplayMember = nameof(Product.Name);
            _cmbProduct.ValueMember = nameof(Product.Id);
        }

        private async Task LoadMovementsAsync()
        {
            var movements = await _stockMovementManager.GetAllMovementsAsync();
            _allMovements = movements.Select(m => new StockMovementRow
            {
                Date = m.MovementDate,
                Product = m.Product?.Name ?? "N/A",
                Type = m.Type.ToString(),
                Quantity = m.Quantity,
                UnitPrice = m.UnitPrice,
                User = m.User ?? string.Empty
            }).ToList();

            ApplyMovementFilter();
        }

        private void ApplyMovementFilter()
        {
            var term = _txtSearch?.Text?.Trim();
            var filtered = _allMovements;

            if (!string.IsNullOrWhiteSpace(term))
            {
                term = term.ToLowerInvariant();
                filtered = _allMovements
                    .Where(m =>
                        m.Product.ToLowerInvariant().Contains(term) ||
                        m.Type.ToLowerInvariant().Contains(term) ||
                        m.User.ToLowerInvariant().Contains(term))
                    .ToList();
            }

            _grid.DataSource = filtered;
        }

        private async Task RecordMovementAsync()
        {
            if (_cmbProduct.SelectedItem is not Product product)
            {
                MessageBox.Show("Select a product.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(_txtQuantity.Text, out var quantity))
            {
                MessageBox.Show("Enter a valid quantity.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal? unitPrice = null;
            if (!string.IsNullOrWhiteSpace(_txtUnitPrice.Text))
            {
                if (!decimal.TryParse(_txtUnitPrice.Text, out var parsed))
                {
                    MessageBox.Show("Enter a valid unit price.", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                unitPrice = parsed;
            }

            var movement = new StockMovement
            {
                ProductId = product.Id,
                Type = (MovementType)_cmbType.SelectedItem,
                Quantity = quantity,
                UnitPrice = unitPrice,
                MovementDate = DateTime.Now,
                Notes = _txtNotes.Text.Trim(),
                User = string.IsNullOrWhiteSpace(_txtUser.Text) ? "System" : _txtUser.Text.Trim()
            };

            var success = await _stockMovementManager.AddMovementAsync(movement);
            if (!success)
            {
                MessageBox.Show("Unable to record movement. Check stock availability.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            await LoadMovementsAsync();
            _txtQuantity.Clear();
            _txtUnitPrice.Clear();
            _txtNotes.Clear();
        }

        internal class StockMovementRow
        {
            public DateTime Date { get; set; }
            public string Product { get; set; } = string.Empty;
            public string Type { get; set; } = string.Empty;
            public int Quantity { get; set; }
            public decimal? UnitPrice { get; set; }
            public string User { get; set; } = string.Empty;
        }
    }
}
