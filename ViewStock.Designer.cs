namespace WinFormsApp1
{
    partial class ViewStock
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            label1 = new Label();
            label2 = new Label();
            txtSearch = new TextBox();
            cmbCategory = new ComboBox();
            dgvStock = new DataGridView();
            lblTotalProducts = new Label();
            btnAddStock = new Button();
            btnRemoveStock = new Button();
            btnRefresh = new Button();
            label3 = new Label();
            txtQuantity = new TextBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStock).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.DarkGray;
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(660, 93);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20F);
            label1.Location = new Point(312, 56);
            label1.Name = "label1";
            label1.Size = new Size(145, 37);
            label1.TabIndex = 0;
            label1.Text = "View Stock";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 13F);
            label2.Location = new Point(12, 117);
            label2.Name = "label2";
            label2.Size = new Size(135, 25);
            label2.TabIndex = 1;
            label2.Text = "Search Product:";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(153, 120);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(164, 23);
            txtSearch.TabIndex = 2;
            // 
            // cmbCategory
            // 
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(344, 120);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(127, 23);
            cmbCategory.TabIndex = 3;
            // 
            // dgvStock
            // 
            dgvStock.AllowUserToAddRows = false;
            dgvStock.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStock.Location = new Point(26, 166);
            dgvStock.Name = "dgvStock";
            dgvStock.ReadOnly = true;
            dgvStock.Size = new Size(617, 229);
            dgvStock.TabIndex = 4;
            // 
            // lblTotalProducts
            // 
            lblTotalProducts.AutoSize = true;
            lblTotalProducts.Font = new Font("Segoe UI", 13F);
            lblTotalProducts.Location = new Point(26, 416);
            lblTotalProducts.Name = "lblTotalProducts";
            lblTotalProducts.Size = new Size(128, 25);
            lblTotalProducts.TabIndex = 5;
            lblTotalProducts.Text = "Total Products:";
            // 
            // btnAddStock
            // 
            btnAddStock.Location = new Point(26, 460);
            btnAddStock.Name = "btnAddStock";
            btnAddStock.Size = new Size(107, 26);
            btnAddStock.TabIndex = 6;
            btnAddStock.Text = "Add Stock";
            btnAddStock.UseVisualStyleBackColor = true;
            // 
            // btnRemoveStock
            // 
            btnRemoveStock.Location = new Point(153, 460);
            btnRemoveStock.Name = "btnRemoveStock";
            btnRemoveStock.Size = new Size(107, 26);
            btnRemoveStock.TabIndex = 7;
            btnRemoveStock.Text = "Remove Stock";
            btnRemoveStock.UseVisualStyleBackColor = true;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(281, 460);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(107, 26);
            btnRefresh.TabIndex = 8;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 13F);
            label3.Location = new Point(394, 416);
            label3.Name = "label3";
            label3.Size = new Size(84, 25);
            label3.TabIndex = 9;
            label3.Text = "Quantity:";
            // 
            // txtQuantity
            // 
            txtQuantity.Location = new Point(484, 419);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(136, 23);
            txtQuantity.TabIndex = 10;
            // 
            // ViewStock
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Tomato;
            ClientSize = new Size(660, 545);
            Controls.Add(txtQuantity);
            Controls.Add(label3);
            Controls.Add(btnRefresh);
            Controls.Add(btnRemoveStock);
            Controls.Add(btnAddStock);
            Controls.Add(lblTotalProducts);
            Controls.Add(dgvStock);
            Controls.Add(cmbCategory);
            Controls.Add(txtSearch);
            Controls.Add(label2);
            Controls.Add(panel1);
            Name = "ViewStock";
            Text = "ViewStock";
            Load += ViewStock_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStock).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Label label2;
        private TextBox txtSearch;
        private ComboBox cmbCategory;
        private DataGridView dgvStock;
        private Label lblTotalProducts;
        private Button btnAddStock;
        private Button btnRemoveStock;
        private Button btnRefresh;
        private Label label3;
        private TextBox txtQuantity;
    }
}