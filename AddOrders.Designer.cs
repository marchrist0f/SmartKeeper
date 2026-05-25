namespace WinFormsApp1
{
    partial class AddOrders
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
            cmbSupplier = new ComboBox();
            dgvProducts = new DataGridView();
            dgvCart = new DataGridView();
            label3 = new Label();
            txtQuantity = new TextBox();
            btnAddToCart = new Button();
            btnRemoveFromCart = new Button();
            btnSaveOrder = new Button();
            lblOrderTotal = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.RosyBrown;
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1317, 82);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20F);
            label1.Location = new Point(282, 24);
            label1.Name = "label1";
            label1.Size = new Size(193, 46);
            label1.TabIndex = 0;
            label1.Text = "Add Orders";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 108);
            label2.Name = "label2";
            label2.Size = new Size(67, 20);
            label2.TabIndex = 1;
            label2.Text = "Supplier:";
            // 
            // cmbSupplier
            // 
            cmbSupplier.FormattingEnabled = true;
            cmbSupplier.Location = new Point(85, 108);
            cmbSupplier.Name = "cmbSupplier";
            cmbSupplier.Size = new Size(116, 28);
            cmbSupplier.TabIndex = 2;
            // 
            // dgvProducts
            // 
            dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProducts.Location = new Point(12, 152);
            dgvProducts.Name = "dgvProducts";
            dgvProducts.RowHeadersWidth = 51;
            dgvProducts.Size = new Size(492, 192);
            dgvProducts.TabIndex = 3;
            // 
            // dgvCart
            // 
            dgvCart.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCart.Location = new Point(555, 152);
            dgvCart.Name = "dgvCart";
            dgvCart.RowHeadersWidth = 51;
            dgvCart.Size = new Size(671, 192);
            dgvCart.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 355);
            label3.Name = "label3";
            label3.Size = new Size(68, 20);
            label3.TabIndex = 5;
            label3.Text = "Quantity:";
            // 
            // txtQuantity
            // 
            txtQuantity.Location = new Point(86, 355);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(187, 27);
            txtQuantity.TabIndex = 6;
            // 
            // btnAddToCart
            // 
            btnAddToCart.Location = new Point(39, 413);
            btnAddToCart.Name = "btnAddToCart";
            btnAddToCart.Size = new Size(133, 30);
            btnAddToCart.TabIndex = 7;
            btnAddToCart.Text = "Add to Order";
            btnAddToCart.UseVisualStyleBackColor = true;
            btnAddToCart.Click += btnAddToCart_Click;
            // 
            // btnRemoveFromCart
            // 
            btnRemoveFromCart.Location = new Point(195, 413);
            btnRemoveFromCart.Name = "btnRemoveFromCart";
            btnRemoveFromCart.Size = new Size(137, 30);
            btnRemoveFromCart.TabIndex = 8;
            btnRemoveFromCart.Text = "Remove from cart";
            btnRemoveFromCart.UseVisualStyleBackColor = true;
            btnRemoveFromCart.Click += btnRemoveFromCart_Click;
            // 
            // btnSaveOrder
            // 
            btnSaveOrder.Location = new Point(555, 423);
            btnSaveOrder.Name = "btnSaveOrder";
            btnSaveOrder.Size = new Size(115, 30);
            btnSaveOrder.TabIndex = 9;
            btnSaveOrder.Text = "Save Order";
            btnSaveOrder.UseVisualStyleBackColor = true;
            btnSaveOrder.Click += btnSaveOrder_Click;
            // 
            // lblOrderTotal
            // 
            lblOrderTotal.AutoSize = true;
            lblOrderTotal.Font = new Font("Segoe UI", 16F);
            lblOrderTotal.Location = new Point(555, 373);
            lblOrderTotal.Name = "lblOrderTotal";
            lblOrderTotal.Size = new Size(47, 37);
            lblOrderTotal.TabIndex = 10;
            lblOrderTotal.Text = "lbl";
            // 
            // AddOrders
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Tomato;
            ClientSize = new Size(1317, 518);
            Controls.Add(lblOrderTotal);
            Controls.Add(btnSaveOrder);
            Controls.Add(btnRemoveFromCart);
            Controls.Add(btnAddToCart);
            Controls.Add(txtQuantity);
            Controls.Add(label3);
            Controls.Add(dgvCart);
            Controls.Add(dgvProducts);
            Controls.Add(cmbSupplier);
            Controls.Add(label2);
            Controls.Add(panel1);
            Name = "AddOrders";
            Text = "AddOrders";
            Load += AddOrders_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Label label2;
        private ComboBox cmbSupplier;
        private DataGridView dgvProducts;
        private DataGridView dgvCart;
        private Label label3;
        private TextBox txtQuantity;
        private Button btnAddToCart;
        private Button btnRemoveFromCart;
        private Button btnSaveOrder;
        private Label lblOrderTotal;
    }
}