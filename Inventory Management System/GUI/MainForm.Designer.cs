namespace Inventory_Management_System.GUI
{
    partial class MainForm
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
            panelSidebar = new Panel();
            btnSettings = new Button();
            btnReports = new Button();
            btnSuppliers = new Button();
            btnSales = new Button();
            btnStock = new Button();
            btnProducts = new Button();
            btnDashboard = new Button();
            panelLogo = new Panel();
            lblAppTitle = new Label();
            lblAppSubtitle = new Label();
            panelTopBar = new Panel();
            lblCurrentUser = new Label();
            lblCurrentDateTime = new Label();
            lblCurrentPage = new Label();
            panelContent = new Panel();
            panelSidebar.SuspendLayout();
            panelLogo.SuspendLayout();
            panelTopBar.SuspendLayout();
            SuspendLayout();
            // 
            // panelSidebar
            // 
            panelSidebar.BackColor = Color.FromArgb(45, 45, 48);
            panelSidebar.Controls.Add(btnSettings);
            panelSidebar.Controls.Add(btnReports);
            panelSidebar.Controls.Add(btnSuppliers);
            panelSidebar.Controls.Add(btnSales);
            panelSidebar.Controls.Add(btnStock);
            panelSidebar.Controls.Add(btnProducts);
            panelSidebar.Controls.Add(btnDashboard);
            panelSidebar.Controls.Add(panelLogo);
            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Location = new Point(0, 0);
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Size = new Size(220, 800);
            panelSidebar.TabIndex = 0;
            // 
            // btnSettings
            // 
            btnSettings.Dock = DockStyle.Top;
            btnSettings.FlatAppearance.BorderSize = 0;
            btnSettings.FlatAppearance.MouseOverBackColor = Color.FromArgb(62, 62, 66);
            btnSettings.FlatStyle = FlatStyle.Flat;
            btnSettings.Font = new Font("Segoe UI", 11F);
            btnSettings.ForeColor = Color.White;
            btnSettings.ImageAlign = ContentAlignment.MiddleLeft;
            btnSettings.Location = new Point(0, 490);
            btnSettings.Name = "btnSettings";
            btnSettings.Padding = new Padding(20, 0, 0, 0);
            btnSettings.Size = new Size(220, 60);
            btnSettings.TabIndex = 7;
            btnSettings.Text = "  ⚙️  Settings";
            btnSettings.TextAlign = ContentAlignment.MiddleLeft;
            btnSettings.UseVisualStyleBackColor = true;
            btnSettings.Click += btnSettings_Click;
            // 
            // btnReports
            // 
            btnReports.Dock = DockStyle.Top;
            btnReports.FlatAppearance.BorderSize = 0;
            btnReports.FlatAppearance.MouseOverBackColor = Color.FromArgb(62, 62, 66);
            btnReports.FlatStyle = FlatStyle.Flat;
            btnReports.Font = new Font("Segoe UI", 11F);
            btnReports.ForeColor = Color.White;
            btnReports.ImageAlign = ContentAlignment.MiddleLeft;
            btnReports.Location = new Point(0, 430);
            btnReports.Name = "btnReports";
            btnReports.Padding = new Padding(20, 0, 0, 0);
            btnReports.Size = new Size(220, 60);
            btnReports.TabIndex = 6;
            btnReports.Text = "  📊  Reports";
            btnReports.TextAlign = ContentAlignment.MiddleLeft;
            btnReports.UseVisualStyleBackColor = true;
            btnReports.Click += btnReports_Click;
            // 
            // btnSuppliers
            // 
            btnSuppliers.Dock = DockStyle.Top;
            btnSuppliers.FlatAppearance.BorderSize = 0;
            btnSuppliers.FlatAppearance.MouseOverBackColor = Color.FromArgb(62, 62, 66);
            btnSuppliers.FlatStyle = FlatStyle.Flat;
            btnSuppliers.Font = new Font("Segoe UI", 11F);
            btnSuppliers.ForeColor = Color.White;
            btnSuppliers.ImageAlign = ContentAlignment.MiddleLeft;
            btnSuppliers.Location = new Point(0, 370);
            btnSuppliers.Name = "btnSuppliers";
            btnSuppliers.Padding = new Padding(20, 0, 0, 0);
            btnSuppliers.Size = new Size(220, 60);
            btnSuppliers.TabIndex = 5;
            btnSuppliers.Text = "  🏢  Suppliers";
            btnSuppliers.TextAlign = ContentAlignment.MiddleLeft;
            btnSuppliers.UseVisualStyleBackColor = true;
            btnSuppliers.Click += btnSuppliers_Click;
            // 
            // btnSales
            // 
            btnSales.Dock = DockStyle.Top;
            btnSales.FlatAppearance.BorderSize = 0;
            btnSales.FlatAppearance.MouseOverBackColor = Color.FromArgb(62, 62, 66);
            btnSales.FlatStyle = FlatStyle.Flat;
            btnSales.Font = new Font("Segoe UI", 11F);
            btnSales.ForeColor = Color.White;
            btnSales.ImageAlign = ContentAlignment.MiddleLeft;
            btnSales.Location = new Point(0, 310);
            btnSales.Name = "btnSales";
            btnSales.Padding = new Padding(20, 0, 0, 0);
            btnSales.Size = new Size(220, 60);
            btnSales.TabIndex = 4;
            btnSales.Text = "  💵  Sales";
            btnSales.TextAlign = ContentAlignment.MiddleLeft;
            btnSales.UseVisualStyleBackColor = true;
            btnSales.Click += btnSales_Click;
            // 
            // btnStock
            // 
            btnStock.Dock = DockStyle.Top;
            btnStock.FlatAppearance.BorderSize = 0;
            btnStock.FlatAppearance.MouseOverBackColor = Color.FromArgb(62, 62, 66);
            btnStock.FlatStyle = FlatStyle.Flat;
            btnStock.Font = new Font("Segoe UI", 11F);
            btnStock.ForeColor = Color.White;
            btnStock.ImageAlign = ContentAlignment.MiddleLeft;
            btnStock.Location = new Point(0, 250);
            btnStock.Name = "btnStock";
            btnStock.Padding = new Padding(20, 0, 0, 0);
            btnStock.Size = new Size(220, 60);
            btnStock.TabIndex = 3;
            btnStock.Text = "  📦  Stock Movement";
            btnStock.TextAlign = ContentAlignment.MiddleLeft;
            btnStock.UseVisualStyleBackColor = true;
            btnStock.Click += btnStock_Click;
            // 
            // btnProducts
            // 
            btnProducts.Dock = DockStyle.Top;
            btnProducts.FlatAppearance.BorderSize = 0;
            btnProducts.FlatAppearance.MouseOverBackColor = Color.FromArgb(62, 62, 66);
            btnProducts.FlatStyle = FlatStyle.Flat;
            btnProducts.Font = new Font("Segoe UI", 11F);
            btnProducts.ForeColor = Color.White;
            btnProducts.ImageAlign = ContentAlignment.MiddleLeft;
            btnProducts.Location = new Point(0, 190);
            btnProducts.Name = "btnProducts";
            btnProducts.Padding = new Padding(20, 0, 0, 0);
            btnProducts.Size = new Size(220, 60);
            btnProducts.TabIndex = 2;
            btnProducts.Text = "  📦  Products";
            btnProducts.TextAlign = ContentAlignment.MiddleLeft;
            btnProducts.UseVisualStyleBackColor = true;
            btnProducts.Click += btnProducts_Click;
            // 
            // btnDashboard
            // 
            btnDashboard.Dock = DockStyle.Top;
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatAppearance.MouseOverBackColor = Color.FromArgb(62, 62, 66);
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Segoe UI", 11F);
            btnDashboard.ForeColor = Color.White;
            btnDashboard.ImageAlign = ContentAlignment.MiddleLeft;
            btnDashboard.Location = new Point(0, 130);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Padding = new Padding(20, 0, 0, 0);
            btnDashboard.Size = new Size(220, 60);
            btnDashboard.TabIndex = 1;
            btnDashboard.Text = "  🏠  Dashboard";
            btnDashboard.TextAlign = ContentAlignment.MiddleLeft;
            btnDashboard.UseVisualStyleBackColor = true;
            btnDashboard.Click += btnDashboard_Click;
            // 
            // panelLogo
            // 
            panelLogo.BackColor = Color.FromArgb(0, 120, 215);
            panelLogo.Controls.Add(lblAppTitle);
            panelLogo.Controls.Add(lblAppSubtitle);
            panelLogo.Dock = DockStyle.Top;
            panelLogo.Location = new Point(0, 0);
            panelLogo.Name = "panelLogo";
            panelLogo.Size = new Size(220, 130);
            panelLogo.TabIndex = 0;
            // 
            // lblAppTitle
            // 
            lblAppTitle.Dock = DockStyle.Top;
            lblAppTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblAppTitle.ForeColor = Color.White;
            lblAppTitle.Location = new Point(0, 0);
            lblAppTitle.Name = "lblAppTitle";
            lblAppTitle.Size = new Size(220, 70);
            lblAppTitle.TabIndex = 0;
            lblAppTitle.Text = "Inventory\r\nManagement";
            lblAppTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblAppSubtitle
            // 
            lblAppSubtitle.Dock = DockStyle.Bottom;
            lblAppSubtitle.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblAppSubtitle.ForeColor = Color.White;
            lblAppSubtitle.Location = new Point(0, 95);
            lblAppSubtitle.Name = "lblAppSubtitle";
            lblAppSubtitle.Size = new Size(220, 35);
            lblAppSubtitle.TabIndex = 1;
            lblAppSubtitle.Text = "System v1.0";
            lblAppSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelTopBar
            // 
            panelTopBar.BackColor = Color.White;
            panelTopBar.BorderStyle = BorderStyle.FixedSingle;
            panelTopBar.Controls.Add(lblCurrentUser);
            panelTopBar.Controls.Add(lblCurrentDateTime);
            panelTopBar.Controls.Add(lblCurrentPage);
            panelTopBar.Dock = DockStyle.Top;
            panelTopBar.Location = new Point(220, 0);
            panelTopBar.Name = "panelTopBar";
            panelTopBar.Size = new Size(1180, 60);
            panelTopBar.TabIndex = 1;
            // 
            // lblCurrentUser
            // 
            lblCurrentUser.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblCurrentUser.Font = new Font("Segoe UI", 9F);
            lblCurrentUser.ForeColor = Color.FromArgb(100, 100, 100);
            lblCurrentUser.Location = new Point(980, 35);
            lblCurrentUser.Name = "lblCurrentUser";
            lblCurrentUser.Size = new Size(180, 20);
            lblCurrentUser.TabIndex = 2;
            lblCurrentUser.Text = "👤 User: Administrator";
            lblCurrentUser.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblCurrentDateTime
            // 
            lblCurrentDateTime.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblCurrentDateTime.Font = new Font("Segoe UI", 9F);
            lblCurrentDateTime.ForeColor = Color.FromArgb(100, 100, 100);
            lblCurrentDateTime.Location = new Point(980, 10);
            lblCurrentDateTime.Name = "lblCurrentDateTime";
            lblCurrentDateTime.Size = new Size(180, 20);
            lblCurrentDateTime.TabIndex = 1;
            lblCurrentDateTime.Text = "📅 MM/DD/YYYY HH:MM";
            lblCurrentDateTime.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblCurrentPage
            // 
            lblCurrentPage.AutoSize = true;
            lblCurrentPage.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblCurrentPage.ForeColor = Color.FromArgb(45, 45, 48);
            lblCurrentPage.Location = new Point(20, 15);
            lblCurrentPage.Name = "lblCurrentPage";
            lblCurrentPage.Size = new Size(127, 30);
            lblCurrentPage.TabIndex = 0;
            lblCurrentPage.Text = "Dashboard";
            // 
            // panelContent
            // 
            panelContent.BackColor = Color.WhiteSmoke;
            panelContent.Dock = DockStyle.Fill;
            panelContent.Location = new Point(220, 60);
            panelContent.Name = "panelContent";
            panelContent.Padding = new Padding(10);
            panelContent.Size = new Size(1180, 740);
            panelContent.TabIndex = 2;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(panelContent);
            Controls.Add(panelTopBar);
            Controls.Add(panelSidebar);
            Name = "MainForm";
            Size = new Size(1400, 800);
            Load += MainForm_Load;
            panelSidebar.ResumeLayout(false);
            panelLogo.ResumeLayout(false);
            panelTopBar.ResumeLayout(false);
            panelTopBar.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelSidebar;
        private Panel panelLogo;
        private Label lblAppTitle;
        private Label lblAppSubtitle;
        private Button btnDashboard;
        private Button btnProducts;
        private Button btnStock;
        private Button btnSuppliers;
        private Button btnSales;
        private Button btnReports;
        private Button btnSettings;
        private Panel panelTopBar;
        private Label lblCurrentPage;
        private Label lblCurrentDateTime;
        private Label lblCurrentUser;
        private Panel panelContent;
    }
}
