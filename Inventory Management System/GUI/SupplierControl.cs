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
    public partial class SupplierControl : UserControl
    {
        private readonly InventoryDbContext _context;
        private readonly SupplierManager _supplierManager;
        private int _selectedSupplierId = -1;

        private DataGridView _grid;
        private TextBox _txtSearch;
        private TextBox _txtName;
        private TextBox _txtContact;
        private TextBox _txtEmail;
        private TextBox _txtPhone;
        private TextBox _txtAddress;
        private Button _btnAdd;
        private Button _btnUpdate;
        private Button _btnDelete;
        private Button _btnClear;
        private Button _btnRefresh;

        public SupplierControl(InventoryDbContext context)
        {
            InitializeComponent();
            Font = SystemFonts.MessageBoxFont;
            _context = context;
            _supplierManager = new SupplierManager(_context);
            InitializeLayout();
            Load += SupplierControl_Load;
        }

        private async void SupplierControl_Load(object sender, EventArgs e)
        {
            await LoadSuppliersAsync();
        }

        private void InitializeLayout()
        {
            BackColor = Color.WhiteSmoke;
            Padding = new Padding(20);

            var searchPanel = new Panel { Dock = DockStyle.Top, Height = 40, Padding = new Padding(10) };
            var lblSearch = new Label { Text = "Search", AutoSize = true, Location = new Point(10, 10) };
            _txtSearch = new TextBox { Width = 300, Location = new Point(70, 7) };
            _txtSearch.TextChanged += async (_, _) => await LoadSuppliersAsync(_txtSearch.Text);
            _btnRefresh = new Button { Text = "Refresh", Width = 90, Location = new Point(380, 5) };
            _btnRefresh.Click += async (_, _) => await LoadSuppliersAsync(_txtSearch.Text);
            searchPanel.Controls.AddRange(new Control[] { lblSearch, _txtSearch, _btnRefresh });

            var formPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 150,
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

            _txtName = new TextBox();
            _txtContact = new TextBox();
            _txtEmail = new TextBox();
            _txtPhone = new TextBox();
            _txtAddress = new TextBox();

            formPanel.Controls.Add(new Label { Text = "Name", AutoSize = true }, 0, 0);
            formPanel.Controls.Add(_txtName, 1, 0);
            formPanel.Controls.Add(new Label { Text = "Contact", AutoSize = true }, 2, 0);
            formPanel.Controls.Add(_txtContact, 3, 0);

            formPanel.Controls.Add(new Label { Text = "Email", AutoSize = true }, 0, 1);
            formPanel.Controls.Add(_txtEmail, 1, 1);
            formPanel.Controls.Add(new Label { Text = "Phone", AutoSize = true }, 2, 1);
            formPanel.Controls.Add(_txtPhone, 3, 1);

            formPanel.Controls.Add(new Label { Text = "Address", AutoSize = true }, 0, 2);
            formPanel.Controls.Add(_txtAddress, 1, 2);
            formPanel.SetColumnSpan(_txtAddress, 3);

            var buttonPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 40,
                Padding = new Padding(10),
                FlowDirection = FlowDirection.LeftToRight
            };
            _btnAdd = new Button { Text = "Add", Width = 80 };
            _btnUpdate = new Button { Text = "Update", Width = 80 };
            _btnDelete = new Button { Text = "Delete", Width = 80 };
            _btnClear = new Button { Text = "Clear", Width = 80 };
            _btnAdd.Click += async (_, _) => await AddSupplierAsync();
            _btnUpdate.Click += async (_, _) => await UpdateSupplierAsync();
            _btnDelete.Click += async (_, _) => await DeleteSupplierAsync();
            _btnClear.Click += (_, _) => ClearForm();
            buttonPanel.Controls.AddRange(new Control[] { _btnAdd, _btnUpdate, _btnDelete, _btnClear });

            _grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false
            };
            _grid.SelectionChanged += Grid_SelectionChanged;

            Controls.Add(_grid);
            Controls.Add(buttonPanel);
            Controls.Add(formPanel);
            Controls.Add(searchPanel);
        }

        private async Task LoadSuppliersAsync(string? search = null)
        {
            var suppliers = string.IsNullOrWhiteSpace(search)
                ? await _supplierManager.GetAllSuppliersAsync()
                : await _supplierManager.SearchSuppliersAsync(search);

            _grid.DataSource = suppliers;

            if (_grid.Columns.Contains(nameof(Supplier.Id)))
            {
                _grid.Columns[nameof(Supplier.Id)].Visible = false;
            }
            if (_grid.Columns.Contains(nameof(Supplier.Products)))
            {
                _grid.Columns[nameof(Supplier.Products)].Visible = false;
            }
        }

        private void Grid_SelectionChanged(object sender, EventArgs e)
        {
            if (_grid.CurrentRow?.DataBoundItem is not Supplier supplier)
            {
                return;
            }

            _selectedSupplierId = supplier.Id;
            _txtName.Text = supplier.Name;
            _txtContact.Text = supplier.ContactPerson;
            _txtEmail.Text = supplier.Email;
            _txtPhone.Text = supplier.Phone;
            _txtAddress.Text = supplier.Address;
        }

        private async Task AddSupplierAsync()
        {
            if (!TryBuildSupplier(out var supplier))
            {
                return;
            }

            var success = await _supplierManager.AddSupplierAsync(supplier);
            if (!success)
            {
                MessageBox.Show("Unable to add supplier. Check name uniqueness.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            await LoadSuppliersAsync(_txtSearch.Text);
            ClearForm();
        }

        private async Task UpdateSupplierAsync()
        {
            if (_selectedSupplierId <= 0)
            {
                MessageBox.Show("Select a supplier to update.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var existing = await _supplierManager.GetSupplierByIdAsync(_selectedSupplierId);
            if (existing == null)
            {
                return;
            }

            if (!TryBuildSupplier(out var updated))
            {
                return;
            }

            existing.Name = updated.Name;
            existing.ContactPerson = updated.ContactPerson;
            existing.Email = updated.Email;
            existing.Phone = updated.Phone;
            existing.Address = updated.Address;

            var success = await _supplierManager.UpdateSupplierAsync(existing);
            if (!success)
            {
                MessageBox.Show("Unable to update supplier. Check name uniqueness.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            await LoadSuppliersAsync(_txtSearch.Text);
        }

        private async Task DeleteSupplierAsync()
        {
            if (_selectedSupplierId <= 0)
            {
                MessageBox.Show("Select a supplier to delete.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show("Delete selected supplier?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes)
            {
                return;
            }

            var success = await _supplierManager.DeleteSupplierAsync(_selectedSupplierId);
            if (!success)
            {
                MessageBox.Show("Unable to delete supplier.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            await LoadSuppliersAsync(_txtSearch.Text);
            ClearForm();
        }

        private bool TryBuildSupplier(out Supplier supplier)
        {
            supplier = new Supplier();

            if (string.IsNullOrWhiteSpace(_txtName.Text))
            {
                MessageBox.Show("Name is required.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            supplier.Name = _txtName.Text.Trim();
            supplier.ContactPerson = _txtContact.Text.Trim();
            supplier.Email = _txtEmail.Text.Trim();
            supplier.Phone = _txtPhone.Text.Trim();
            supplier.Address = _txtAddress.Text.Trim();
            supplier.CreatedAt = DateTime.Now;

            return true;
        }

        private void ClearForm()
        {
            _selectedSupplierId = -1;
            _txtName.Clear();
            _txtContact.Clear();
            _txtEmail.Clear();
            _txtPhone.Clear();
            _txtAddress.Clear();
        }
    }
}
