using Inventory_Management_System.Data;
using Inventory_Management_System.Managers;
using Inventory_Management_System.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Inventory_Management_System.GUI
{
    public partial class ProductControl : UserControl
    {
        private readonly InventoryDbContext _context;
        private readonly ProductManager _productManager;
        private readonly CategoryManager _categoryManager;
        private readonly SupplierManager _supplierManager;
        private int _selectedProductId = -1;

        private DataGridView _grid;
        private TextBox _txtSearch;
        private TextBox _txtSku;
        private TextBox _txtName;
        private TextBox _txtDescription;
        private TextBox _txtPrice;
        private TextBox _txtCurrentStock;
        private TextBox _txtMinimumStock;
        private ComboBox _cmbCategory;
        private ComboBox _cmbSupplier;
        private Button _btnAdd;
        private Button _btnUpdate;
        private Button _btnDelete;
        private Button _btnClear;
        private Button _btnRefresh;
        private ComboBox _cmbSort;

        public ProductControl(InventoryDbContext context)
        {
            InitializeComponent();
            Font = SystemFonts.MessageBoxFont;
            _context = context;
            _productManager = new ProductManager(_context);
            _categoryManager = new CategoryManager(_context);
            _supplierManager = new SupplierManager(_context);
            InitializeLayout();
            Load += ProductControl_Load;
        }

        private async void ProductControl_Load(object sender, EventArgs e)
        {
            await LoadLookupDataAsync();
            await LoadProductsAsync();
        }

        private void InitializeLayout()
        {
            BackColor = Color.WhiteSmoke;
            Padding = new Padding(20);

            var searchPanel = new Panel { Dock = DockStyle.Top, Height = 40, Padding = new Padding(10) };
            var lblSearch = new Label { Text = "Search", AutoSize = true, Location = new Point(10, 10) };
            _txtSearch = new TextBox { Width = 300, Location = new Point(70, 7) };
            _txtSearch.TextChanged += async (_, _) => await LoadProductsAsync(_txtSearch.Text);

            var lblSort = new Label { Text = "Sort", AutoSize = true, Location = new Point(390, 10) };
            _cmbSort = new ComboBox
            {
                Width = 180,
                Location = new Point(430, 7),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            _cmbSort.Items.AddRange(new object[]
            {
                "Name (A-Z)",
                "Name (Z-A)",
                "SKU (Low-High)",
                "SKU (High-Low)",
                "Price (Low-High)",
                "Price (High-Low)",
                "Stock (Low-High)",
                "Stock (High-Low)"
            });
            _cmbSort.SelectedIndex = 0;
            _cmbSort.SelectedIndexChanged += async (_, _) => await LoadProductsAsync(_txtSearch.Text);

            _btnRefresh = new Button { Text = "Refresh", Width = 90, Location = new Point(620, 5) };
            _btnRefresh.Click += async (_, _) => await LoadProductsAsync(_txtSearch.Text);
            searchPanel.Controls.AddRange(new Control[] { lblSearch, _txtSearch, lblSort, _cmbSort, _btnRefresh });

            var formPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 180,
                Padding = new Padding(10),
                ColumnCount = 4,
                RowCount = 4
            };
            formPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90));
            formPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
            formPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90));
            formPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
            formPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 35));
            formPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 35));
            formPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 35));
            formPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 35));

            _txtSku = new TextBox();
            _txtName = new TextBox();
            _txtDescription = new TextBox();
            _txtPrice = new TextBox();
            _txtCurrentStock = new TextBox();
            _txtMinimumStock = new TextBox();
            _cmbCategory = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            _cmbSupplier = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };

            formPanel.Controls.Add(new Label { Text = "SKU", AutoSize = true }, 0, 0);
            formPanel.Controls.Add(_txtSku, 1, 0);
            formPanel.Controls.Add(new Label { Text = "Name", AutoSize = true }, 2, 0);
            formPanel.Controls.Add(_txtName, 3, 0);

            formPanel.Controls.Add(new Label { Text = "Price", AutoSize = true }, 0, 1);
            formPanel.Controls.Add(_txtPrice, 1, 1);
            formPanel.Controls.Add(new Label { Text = "Description", AutoSize = true }, 2, 1);
            formPanel.Controls.Add(_txtDescription, 3, 1);

            formPanel.Controls.Add(new Label { Text = "Current", AutoSize = true }, 0, 2);
            formPanel.Controls.Add(_txtCurrentStock, 1, 2);
            formPanel.Controls.Add(new Label { Text = "Minimum", AutoSize = true }, 2, 2);
            formPanel.Controls.Add(_txtMinimumStock, 3, 2);

            formPanel.Controls.Add(new Label { Text = "Category", AutoSize = true }, 0, 3);
            formPanel.Controls.Add(_cmbCategory, 1, 3);
            formPanel.Controls.Add(new Label { Text = "Supplier", AutoSize = true }, 2, 3);
            formPanel.Controls.Add(_cmbSupplier, 3, 3);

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
            _btnAdd.Click += async (_, _) => await AddProductAsync();
            _btnUpdate.Click += async (_, _) => await UpdateProductAsync();
            _btnDelete.Click += async (_, _) => await DeleteProductAsync();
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

        private async Task LoadLookupDataAsync()
        {
            var categories = await _categoryManager.GetAllCategoriesAsync();
            if (categories.Count == 0)
            {
                await _categoryManager.AddCategoryAsync(new Category { Name = "General", Description = "Default category" });
                await _categoryManager.AddCategoryAsync(new Category { Name = "Electronics", Description = "Electronics" });
                await _categoryManager.AddCategoryAsync(new Category { Name = "Office", Description = "Office supplies" });
                categories = await _categoryManager.GetAllCategoriesAsync();
            }

            _cmbCategory.DataSource = categories;
            _cmbCategory.DisplayMember = nameof(Category.Name);
            _cmbCategory.ValueMember = nameof(Category.Id);

            var suppliers = await _supplierManager.GetAllSuppliersAsync();
            suppliers.Insert(0, new Supplier { Id = 0, Name = "No Supplier" });
            _cmbSupplier.DataSource = suppliers;
            _cmbSupplier.DisplayMember = nameof(Supplier.Name);
            _cmbSupplier.ValueMember = nameof(Supplier.Id);
        }

        private async Task LoadProductsAsync(string? search = null)
        {
            var products = string.IsNullOrWhiteSpace(search)
                ? await _productManager.GetAllProductsAsync()
                : await _productManager.SearchProductsAsync(search);

            products = ApplySort(products);
            _grid.DataSource = products;

            if (_grid.Columns.Contains(nameof(Product.Id)))
            {
                _grid.Columns[nameof(Product.Id)].Visible = false;
            }
            if (_grid.Columns.Contains(nameof(Product.CategoryId)))
            {
                _grid.Columns[nameof(Product.CategoryId)].Visible = false;
            }
            if (_grid.Columns.Contains(nameof(Product.SupplierId)))
            {
                _grid.Columns[nameof(Product.SupplierId)].Visible = false;
            }
            if (_grid.Columns.Contains(nameof(Product.Category)))
            {
                _grid.Columns[nameof(Product.Category)].Visible = false;
            }
            if (_grid.Columns.Contains(nameof(Product.Supplier)))
            {
                _grid.Columns[nameof(Product.Supplier)].Visible = false;
            }
            if (_grid.Columns.Contains(nameof(Product.StockMovements)))
            {
                _grid.Columns[nameof(Product.StockMovements)].Visible = false;
            }
        }

        private void Grid_SelectionChanged(object sender, EventArgs e)
        {
            if (_grid.CurrentRow?.DataBoundItem is not Product product)
            {
                return;
            }

            _selectedProductId = product.Id;
            _txtSku.Text = product.SKU;
            _txtName.Text = product.Name;
            _txtDescription.Text = product.Description;
            _txtPrice.Text = product.Price.ToString();
            _txtCurrentStock.Text = product.CurrentStock.ToString();
            _txtMinimumStock.Text = product.MinimumStock.ToString();
            _cmbCategory.SelectedValue = product.CategoryId;
            _cmbSupplier.SelectedValue = product.SupplierId ?? 0;
        }

        private async Task AddProductAsync()
        {
            if (!TryBuildProduct(out var product))
            {
                return;
            }

            var success = await _productManager.AddProductAsync(product);
            if (!success)
            {
                MessageBox.Show("Unable to add product. Check SKU uniqueness.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            await LoadProductsAsync(_txtSearch.Text);
            ClearForm();
        }

        private async Task UpdateProductAsync()
        {
            if (_selectedProductId <= 0)
            {
                MessageBox.Show("Select a product to update.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var existing = await _productManager.GetProductByIdAsync(_selectedProductId);
            if (existing == null)
            {
                return;
            }

            if (!TryBuildProduct(out var updated))
            {
                return;
            }

            existing.SKU = updated.SKU;
            existing.Name = updated.Name;
            existing.Description = updated.Description;
            existing.Price = updated.Price;
            existing.CurrentStock = updated.CurrentStock;
            existing.MinimumStock = updated.MinimumStock;
            existing.CategoryId = updated.CategoryId;
            existing.SupplierId = updated.SupplierId;

            var success = await _productManager.UpdateProductAsync(existing);
            if (!success)
            {
                MessageBox.Show("Unable to update product. Check SKU uniqueness.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            await LoadProductsAsync(_txtSearch.Text);
        }

        private async Task DeleteProductAsync()
        {
            if (_selectedProductId <= 0)
            {
                MessageBox.Show("Select a product to delete.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show("Delete selected product?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes)
            {
                return;
            }

            var success = await _productManager.DeleteProductAsync(_selectedProductId);
            if (!success)
            {
                MessageBox.Show("Unable to delete product.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            await LoadProductsAsync(_txtSearch.Text);
            ClearForm();
        }

        private bool TryBuildProduct(out Product product)
        {
            product = new Product();

            if (string.IsNullOrWhiteSpace(_txtSku.Text) || string.IsNullOrWhiteSpace(_txtName.Text))
            {
                MessageBox.Show("SKU and Name are required.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!decimal.TryParse(_txtPrice.Text, out var price))
            {
                MessageBox.Show("Enter a valid price.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(_txtCurrentStock.Text, out var currentStock) ||
                !int.TryParse(_txtMinimumStock.Text, out var minimumStock))
            {
                MessageBox.Show("Enter valid stock values.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (_cmbCategory.SelectedItem is not Category category)
            {
                MessageBox.Show("Select a category.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            product.SKU = _txtSku.Text.Trim();
            product.Name = _txtName.Text.Trim();
            product.Description = _txtDescription.Text.Trim();
            product.Price = price;
            product.CurrentStock = currentStock;
            product.MinimumStock = minimumStock;
            product.CategoryId = category.Id;

            if (_cmbSupplier.SelectedItem is Supplier supplier && supplier.Id > 0)
            {
                product.SupplierId = supplier.Id;
            }
            else
            {
                product.SupplierId = null;
            }

            return true;
        }

        private void ClearForm()
        {
            _selectedProductId = -1;
            _txtSku.Clear();
            _txtName.Clear();
            _txtDescription.Clear();
            _txtPrice.Clear();
            _txtCurrentStock.Clear();
            _txtMinimumStock.Clear();
            if (_cmbCategory.Items.Count > 0)
            {
                _cmbCategory.SelectedIndex = 0;
            }
            if (_cmbSupplier.Items.Count > 0)
            {
                _cmbSupplier.SelectedIndex = 0;
            }
        }

        private List<Product> ApplySort(List<Product> products)
        {
            if (_cmbSort == null || _cmbSort.SelectedItem == null)
            {
                return products;
            }

            return _cmbSort.SelectedItem.ToString() switch
            {
                "Name (A-Z)" => products.OrderBy(p => p.Name).ToList(),
                "Name (Z-A)" => products.OrderByDescending(p => p.Name).ToList(),
                "SKU (Low-High)" => products.OrderBy(p => p.SKU).ToList(),
                "SKU (High-Low)" => products.OrderByDescending(p => p.SKU).ToList(),
                "Price (Low-High)" => products.OrderBy(p => p.Price).ToList(),
                "Price (High-Low)" => products.OrderByDescending(p => p.Price).ToList(),
                "Stock (Low-High)" => products.OrderBy(p => p.CurrentStock).ToList(),
                "Stock (High-Low)" => products.OrderByDescending(p => p.CurrentStock).ToList(),
                _ => products
            };
        }
    }
}
