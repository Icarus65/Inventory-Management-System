namespace Inventory_Management_System.GUI
{
    partial class DashboardControl
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            btnRefresh = new Button();
            panelKPIs = new Panel();
            panelKPI4 = new Panel();
            lblCriticalAlertsValue = new Label();
            lblCriticalAlerts = new Label();
            panelKPI3 = new Panel();
            lblOutOfStockValue = new Label();
            lblOutOfStock = new Label();
            panelKPI2 = new Panel();
            lblLowStockValue = new Label();
            lblLowStock = new Label();
            panelKPI1 = new Panel();
            lblTotalValueAmount = new Label();
            lblTotalValue = new Label();
            groupBoxRecentActivity = new GroupBox();
            dgvRecentMovements = new DataGridView();
            groupBoxAlerts = new GroupBox();
            dgvAlerts = new DataGridView();
            groupBoxQuickStats = new GroupBox();
            lblSupplierCount = new Label();
            lblCategoryCount = new Label();
            lblProductCount = new Label();
            lblSuppliersValue = new Label();
            lblCategoriesValue = new Label();
            lblProductsValue = new Label();
            lblProfitLabel = new Label();
            lblProfitValue = new Label();
            groupBoxTopProducts = new GroupBox();
            dgvTopProducts = new DataGridView();
            lblLastUpdated = new Label();
            panelKPIs.SuspendLayout();
            panelKPI4.SuspendLayout();
            panelKPI3.SuspendLayout();
            panelKPI2.SuspendLayout();
            panelKPI1.SuspendLayout();
            groupBoxRecentActivity.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecentMovements).BeginInit();
            groupBoxAlerts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAlerts).BeginInit();
            groupBoxQuickStats.SuspendLayout();
            groupBoxTopProducts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTopProducts).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(0, 120, 215);
            lblTitle.Location = new Point(20, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(138, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Dashboard";
            // 
            // btnRefresh
            // 
            btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRefresh.BackColor = Color.FromArgb(0, 120, 215);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(983, 24);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(120, 35);
            btnRefresh.TabIndex = 1;
            btnRefresh.Text = "🔄 Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // panelKPIs
            // 
            panelKPIs.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelKPIs.Controls.Add(panelKPI4);
            panelKPIs.Controls.Add(panelKPI3);
            panelKPIs.Controls.Add(panelKPI2);
            panelKPIs.Controls.Add(panelKPI1);
            panelKPIs.Location = new Point(20, 70);
            panelKPIs.Name = "panelKPIs";
            panelKPIs.Size = new Size(1111, 100);
            panelKPIs.TabIndex = 2;
            // 
            // panelKPI4
            // 
            panelKPI4.BackColor = Color.FromArgb(255, 59, 48);
            panelKPI4.Controls.Add(lblCriticalAlertsValue);
            panelKPI4.Controls.Add(lblCriticalAlerts);
            panelKPI4.Location = new Point(840, 0);
            panelKPI4.Name = "panelKPI4";
            panelKPI4.Size = new Size(260, 100);
            panelKPI4.TabIndex = 3;
            // 
            // lblCriticalAlertsValue
            // 
            lblCriticalAlertsValue.Dock = DockStyle.Fill;
            lblCriticalAlertsValue.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblCriticalAlertsValue.ForeColor = Color.White;
            lblCriticalAlertsValue.Location = new Point(0, 28);
            lblCriticalAlertsValue.Name = "lblCriticalAlertsValue";
            lblCriticalAlertsValue.Size = new Size(260, 72);
            lblCriticalAlertsValue.TabIndex = 1;
            lblCriticalAlertsValue.Text = "0";
            lblCriticalAlertsValue.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblCriticalAlerts
            // 
            lblCriticalAlerts.Dock = DockStyle.Top;
            lblCriticalAlerts.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCriticalAlerts.ForeColor = Color.White;
            lblCriticalAlerts.Location = new Point(0, 0);
            lblCriticalAlerts.Name = "lblCriticalAlerts";
            lblCriticalAlerts.Padding = new Padding(0, 6, 0, 0);
            lblCriticalAlerts.Size = new Size(260, 28);
            lblCriticalAlerts.TabIndex = 0;
            lblCriticalAlerts.Text = "🚨 Critical Alerts";
            lblCriticalAlerts.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelKPI3
            // 
            panelKPI3.BackColor = Color.FromArgb(255, 149, 0);
            panelKPI3.Controls.Add(lblOutOfStockValue);
            panelKPI3.Controls.Add(lblOutOfStock);
            panelKPI3.Location = new Point(560, 0);
            panelKPI3.Name = "panelKPI3";
            panelKPI3.Size = new Size(260, 100);
            panelKPI3.TabIndex = 2;
            // 
            // lblOutOfStockValue
            // 
            lblOutOfStockValue.Dock = DockStyle.Fill;
            lblOutOfStockValue.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblOutOfStockValue.ForeColor = Color.White;
            lblOutOfStockValue.Location = new Point(0, 28);
            lblOutOfStockValue.Name = "lblOutOfStockValue";
            lblOutOfStockValue.Size = new Size(260, 72);
            lblOutOfStockValue.TabIndex = 1;
            lblOutOfStockValue.Text = "0";
            lblOutOfStockValue.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblOutOfStock
            // 
            lblOutOfStock.Dock = DockStyle.Top;
            lblOutOfStock.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblOutOfStock.ForeColor = Color.White;
            lblOutOfStock.Location = new Point(0, 0);
            lblOutOfStock.Name = "lblOutOfStock";
            lblOutOfStock.Padding = new Padding(0, 6, 0, 0);
            lblOutOfStock.Size = new Size(260, 28);
            lblOutOfStock.TabIndex = 0;
            lblOutOfStock.Text = "📦 Out of Stock";
            lblOutOfStock.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelKPI2
            // 
            panelKPI2.BackColor = Color.FromArgb(255, 204, 0);
            panelKPI2.Controls.Add(lblLowStockValue);
            panelKPI2.Controls.Add(lblLowStock);
            panelKPI2.Location = new Point(280, 0);
            panelKPI2.Name = "panelKPI2";
            panelKPI2.Size = new Size(260, 100);
            panelKPI2.TabIndex = 1;
            // 
            // lblLowStockValue
            // 
            lblLowStockValue.Dock = DockStyle.Fill;
            lblLowStockValue.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblLowStockValue.ForeColor = Color.White;
            lblLowStockValue.Location = new Point(0, 28);
            lblLowStockValue.Name = "lblLowStockValue";
            lblLowStockValue.Size = new Size(260, 72);
            lblLowStockValue.TabIndex = 1;
            lblLowStockValue.Text = "0";
            lblLowStockValue.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblLowStock
            // 
            lblLowStock.Dock = DockStyle.Top;
            lblLowStock.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblLowStock.ForeColor = Color.White;
            lblLowStock.Location = new Point(0, 0);
            lblLowStock.Name = "lblLowStock";
            lblLowStock.Padding = new Padding(0, 6, 0, 0);
            lblLowStock.Size = new Size(260, 28);
            lblLowStock.TabIndex = 0;
            lblLowStock.Text = "⚠️ Low Stock Items";
            lblLowStock.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelKPI1
            // 
            panelKPI1.BackColor = Color.FromArgb(52, 199, 89);
            panelKPI1.Controls.Add(lblTotalValueAmount);
            panelKPI1.Controls.Add(lblTotalValue);
            panelKPI1.Location = new Point(0, 0);
            panelKPI1.Name = "panelKPI1";
            panelKPI1.Size = new Size(260, 100);
            panelKPI1.TabIndex = 0;
            // 
            // lblTotalValueAmount
            // 
            lblTotalValueAmount.Dock = DockStyle.Fill;
            lblTotalValueAmount.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblTotalValueAmount.ForeColor = Color.White;
            lblTotalValueAmount.Location = new Point(0, 28);
            lblTotalValueAmount.Name = "lblTotalValueAmount";
            lblTotalValueAmount.Size = new Size(260, 72);
            lblTotalValueAmount.TabIndex = 1;
            lblTotalValueAmount.Text = "$0.00";
            lblTotalValueAmount.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTotalValue
            // 
            lblTotalValue.Dock = DockStyle.Top;
            lblTotalValue.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotalValue.ForeColor = Color.White;
            lblTotalValue.Location = new Point(0, 0);
            lblTotalValue.Name = "lblTotalValue";
            lblTotalValue.Padding = new Padding(0, 6, 0, 0);
            lblTotalValue.Size = new Size(260, 28);
            lblTotalValue.TabIndex = 0;
            lblTotalValue.Text = "💰 Total Stock Value";
            lblTotalValue.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // groupBoxRecentActivity
            // 
            groupBoxRecentActivity.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxRecentActivity.Controls.Add(dgvRecentMovements);
            groupBoxRecentActivity.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            groupBoxRecentActivity.Location = new Point(20, 390);
            groupBoxRecentActivity.Name = "groupBoxRecentActivity";
            groupBoxRecentActivity.Size = new Size(687, 280);
            groupBoxRecentActivity.TabIndex = 3;
            groupBoxRecentActivity.TabStop = false;
            groupBoxRecentActivity.Text = "Recent Stock Movements";
            // 
            // dgvRecentMovements
            // 
            dgvRecentMovements.AllowUserToAddRows = false;
            dgvRecentMovements.AllowUserToDeleteRows = false;
            dgvRecentMovements.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRecentMovements.BackgroundColor = Color.White;
            dgvRecentMovements.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRecentMovements.Dock = DockStyle.Fill;
            dgvRecentMovements.Location = new Point(3, 21);
            dgvRecentMovements.Name = "dgvRecentMovements";
            dgvRecentMovements.ReadOnly = true;
            dgvRecentMovements.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRecentMovements.Size = new Size(681, 256);
            dgvRecentMovements.TabIndex = 0;
            dgvRecentMovements.CellContentClick += dgvRecentMovements_CellContentClick;
            // 
            // groupBoxAlerts
            // 
            groupBoxAlerts.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            groupBoxAlerts.Controls.Add(dgvAlerts);
            groupBoxAlerts.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            groupBoxAlerts.Location = new Point(727, 390);
            groupBoxAlerts.Name = "groupBoxAlerts";
            groupBoxAlerts.Size = new Size(370, 273);
            groupBoxAlerts.TabIndex = 4;
            groupBoxAlerts.TabStop = false;
            groupBoxAlerts.Text = "Active Alerts";
            // 
            // dgvAlerts
            // 
            dgvAlerts.AllowUserToAddRows = false;
            dgvAlerts.AllowUserToDeleteRows = false;
            dgvAlerts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAlerts.BackgroundColor = Color.White;
            dgvAlerts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAlerts.Dock = DockStyle.Fill;
            dgvAlerts.Location = new Point(3, 21);
            dgvAlerts.Name = "dgvAlerts";
            dgvAlerts.ReadOnly = true;
            dgvAlerts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAlerts.Size = new Size(364, 249);
            dgvAlerts.TabIndex = 0;
            // 
            // groupBoxQuickStats
            // 
            groupBoxQuickStats.Controls.Add(lblSupplierCount);
            groupBoxQuickStats.Controls.Add(lblCategoryCount);
            groupBoxQuickStats.Controls.Add(lblProductCount);
            groupBoxQuickStats.Controls.Add(lblSuppliersValue);
            groupBoxQuickStats.Controls.Add(lblCategoriesValue);
            groupBoxQuickStats.Controls.Add(lblProductsValue);
            groupBoxQuickStats.Controls.Add(lblProfitLabel);
            groupBoxQuickStats.Controls.Add(lblProfitValue);
            groupBoxQuickStats.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            groupBoxQuickStats.Location = new Point(20, 190);
            groupBoxQuickStats.Name = "groupBoxQuickStats";
            groupBoxQuickStats.Size = new Size(360, 200);
            groupBoxQuickStats.TabIndex = 5;
            groupBoxQuickStats.TabStop = false;
            groupBoxQuickStats.Text = "Quick Statistics";
            // 
            // lblSupplierCount
            // 
            lblSupplierCount.Font = new Font("Segoe UI", 9F);
            lblSupplierCount.Location = new Point(20, 130);
            lblSupplierCount.Name = "lblSupplierCount";
            lblSupplierCount.Size = new Size(150, 20);
            lblSupplierCount.TabIndex = 5;
            lblSupplierCount.Text = "Total Suppliers:";
            // 
            // lblCategoryCount
            // 
            lblCategoryCount.Font = new Font("Segoe UI", 9F);
            lblCategoryCount.Location = new Point(20, 85);
            lblCategoryCount.Name = "lblCategoryCount";
            lblCategoryCount.Size = new Size(150, 20);
            lblCategoryCount.TabIndex = 4;
            lblCategoryCount.Text = "Total Categories:";
            // 
            // lblProductCount
            // 
            lblProductCount.Font = new Font("Segoe UI", 9F);
            lblProductCount.Location = new Point(20, 40);
            lblProductCount.Name = "lblProductCount";
            lblProductCount.Size = new Size(150, 20);
            lblProductCount.TabIndex = 3;
            lblProductCount.Text = "Total Products:";
            // 
            // lblSuppliersValue
            // 
            lblSuppliersValue.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblSuppliersValue.ForeColor = Color.FromArgb(0, 120, 215);
            lblSuppliersValue.Location = new Point(180, 125);
            lblSuppliersValue.Name = "lblSuppliersValue";
            lblSuppliersValue.Size = new Size(160, 25);
            lblSuppliersValue.TabIndex = 2;
            lblSuppliersValue.Text = "0";
            lblSuppliersValue.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblCategoriesValue
            // 
            lblCategoriesValue.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCategoriesValue.ForeColor = Color.FromArgb(0, 120, 215);
            lblCategoriesValue.Location = new Point(180, 80);
            lblCategoriesValue.Name = "lblCategoriesValue";
            lblCategoriesValue.Size = new Size(160, 25);
            lblCategoriesValue.TabIndex = 1;
            lblCategoriesValue.Text = "0";
            lblCategoriesValue.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblProductsValue
            // 
            lblProductsValue.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblProductsValue.ForeColor = Color.FromArgb(0, 120, 215);
            lblProductsValue.Location = new Point(180, 35);
            lblProductsValue.Name = "lblProductsValue";
            lblProductsValue.Size = new Size(160, 25);
            lblProductsValue.TabIndex = 0;
            lblProductsValue.Text = "0";
            lblProductsValue.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblProfitLabel
            // 
            lblProfitLabel.Font = new Font("Segoe UI", 9F);
            lblProfitLabel.Location = new Point(20, 155);
            lblProfitLabel.Name = "lblProfitLabel";
            lblProfitLabel.Size = new Size(150, 20);
            lblProfitLabel.TabIndex = 6;
            lblProfitLabel.Text = "Gross Profit:";
            // 
            // lblProfitValue
            // 
            lblProfitValue.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblProfitValue.ForeColor = Color.FromArgb(0, 120, 215);
            lblProfitValue.Location = new Point(180, 150);
            lblProfitValue.Name = "lblProfitValue";
            lblProfitValue.Size = new Size(160, 25);
            lblProfitValue.TabIndex = 7;
            lblProfitValue.Text = "$0.00";
            lblProfitValue.TextAlign = ContentAlignment.MiddleRight;
            // 
            // groupBoxTopProducts
            // 
            groupBoxTopProducts.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxTopProducts.Controls.Add(dgvTopProducts);
            groupBoxTopProducts.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            groupBoxTopProducts.Location = new Point(20, 690);
            groupBoxTopProducts.Name = "groupBoxTopProducts";
            groupBoxTopProducts.Size = new Size(1111, 300);
            groupBoxTopProducts.TabIndex = 6;
            groupBoxTopProducts.TabStop = false;
            groupBoxTopProducts.Text = "Top Selling Products";
            // 
            // dgvTopProducts
            // 
            dgvTopProducts.AllowUserToAddRows = false;
            dgvTopProducts.AllowUserToDeleteRows = false;
            dgvTopProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTopProducts.BackgroundColor = Color.White;
            dgvTopProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTopProducts.Dock = DockStyle.Fill;
            dgvTopProducts.Location = new Point(3, 21);
            dgvTopProducts.Name = "dgvTopProducts";
            dgvTopProducts.ReadOnly = true;
            dgvTopProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTopProducts.Size = new Size(1105, 276);
            dgvTopProducts.TabIndex = 0;
            // 
            // lblLastUpdated
            // 
            lblLastUpdated.AutoSize = true;
            lblLastUpdated.Font = new Font("Segoe UI", 8F, FontStyle.Italic);
            lblLastUpdated.ForeColor = Color.Gray;
            lblLastUpdated.Location = new Point(20, 1000);
            lblLastUpdated.Name = "lblLastUpdated";
            lblLastUpdated.Size = new Size(70, 13);
            lblLastUpdated.TabIndex = 8;
            lblLastUpdated.Text = "Last updated:";
            // 
            // DashboardControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.WhiteSmoke;
            Controls.Add(lblLastUpdated);
            Controls.Add(groupBoxTopProducts);
            Controls.Add(groupBoxQuickStats);
            Controls.Add(groupBoxAlerts);
            Controls.Add(groupBoxRecentActivity);
            Controls.Add(panelKPIs);
            Controls.Add(btnRefresh);
            Controls.Add(lblTitle);
            Name = "DashboardControl";
            Size = new Size(1117, 690);
            Load += DashboardControl_Load;
            panelKPIs.ResumeLayout(false);
            panelKPI4.ResumeLayout(false);
            panelKPI3.ResumeLayout(false);
            panelKPI2.ResumeLayout(false);
            panelKPI1.ResumeLayout(false);
            groupBoxRecentActivity.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRecentMovements).EndInit();
            groupBoxAlerts.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvAlerts).EndInit();
            groupBoxQuickStats.ResumeLayout(false);
            groupBoxTopProducts.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTopProducts).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Button btnRefresh;
        private Panel panelKPIs;
        private Panel panelKPI1;
        private Label lblTotalValue;
        private Label lblTotalValueAmount;
        private Panel panelKPI2;
        private Label lblLowStockValue;
        private Label lblLowStock;
        private Panel panelKPI3;
        private Label lblOutOfStockValue;
        private Label lblOutOfStock;
        private Panel panelKPI4;
        private Label lblCriticalAlertsValue;
        private Label lblCriticalAlerts;
        private GroupBox groupBoxRecentActivity;
        private DataGridView dgvRecentMovements;
        private GroupBox groupBoxAlerts;
        private DataGridView dgvAlerts;
        private GroupBox groupBoxQuickStats;
        private Label lblProductsValue;
        private Label lblCategoriesValue;
        private Label lblSuppliersValue;
        private Label lblSupplierCount;
        private Label lblCategoryCount;
        private Label lblProductCount;
        private Label lblProfitLabel;
        private Label lblProfitValue;
        private GroupBox groupBoxTopProducts;
        private DataGridView dgvTopProducts;
        private Label lblLastUpdated;
    }
}
