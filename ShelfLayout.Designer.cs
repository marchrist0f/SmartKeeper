namespace WinFormsApp1
{
    partial class ShelfLayout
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
            cmbShelf = new ComboBox();
            label3 = new Label();
            label4 = new Label();
            cmbCategory = new ComboBox();
            txtProductName = new TextBox();
            btnAddProduct = new Button();
            btnRemoveProduct = new Button();
            rtbShelfLayout = new RichTextBox();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.DarkGray;
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(676, 82);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20F);
            label1.Location = new Point(322, 35);
            label1.Name = "label1";
            label1.Size = new Size(162, 37);
            label1.TabIndex = 0;
            label1.Text = "Shelf Layout";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 13F);
            label2.Location = new Point(12, 96);
            label2.Name = "label2";
            label2.Size = new Size(106, 25);
            label2.TabIndex = 1;
            label2.Text = "Select Shelf:";
            // 
            // cmbShelf
            // 
            cmbShelf.FormattingEnabled = true;
            cmbShelf.Location = new Point(114, 99);
            cmbShelf.Name = "cmbShelf";
            cmbShelf.Size = new Size(112, 23);
            cmbShelf.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 13F);
            label3.Location = new Point(12, 144);
            label3.Name = "label3";
            label3.Size = new Size(88, 25);
            label3.TabIndex = 3;
            label3.Text = "Category:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 13F);
            label4.Location = new Point(12, 186);
            label4.Name = "label4";
            label4.Size = new Size(78, 25);
            label4.TabIndex = 4;
            label4.Text = "Product:";
            // 
            // cmbCategory
            // 
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(106, 147);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(120, 23);
            cmbCategory.TabIndex = 5;
            // 
            // txtProductName
            // 
            txtProductName.Location = new Point(106, 189);
            txtProductName.Name = "txtProductName";
            txtProductName.Size = new Size(120, 23);
            txtProductName.TabIndex = 6;
            // 
            // btnAddProduct
            // 
            btnAddProduct.Location = new Point(12, 232);
            btnAddProduct.Name = "btnAddProduct";
            btnAddProduct.Size = new Size(88, 20);
            btnAddProduct.TabIndex = 7;
            btnAddProduct.Text = "Add Product";
            btnAddProduct.UseVisualStyleBackColor = true;
            // 
            // btnRemoveProduct
            // 
            btnRemoveProduct.Location = new Point(106, 232);
            btnRemoveProduct.Name = "btnRemoveProduct";
            btnRemoveProduct.Size = new Size(107, 20);
            btnRemoveProduct.TabIndex = 8;
            btnRemoveProduct.Text = "Remove Product";
            btnRemoveProduct.UseVisualStyleBackColor = true;
            // 
            // rtbShelfLayout
            // 
            rtbShelfLayout.Location = new Point(24, 262);
            rtbShelfLayout.Name = "rtbShelfLayout";
            rtbShelfLayout.Size = new Size(584, 233);
            rtbShelfLayout.TabIndex = 9;
            rtbShelfLayout.Text = "";
            // 
            // ShelfLayout
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Tomato;
            ClientSize = new Size(676, 551);
            Controls.Add(rtbShelfLayout);
            Controls.Add(btnRemoveProduct);
            Controls.Add(btnAddProduct);
            Controls.Add(txtProductName);
            Controls.Add(cmbCategory);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(cmbShelf);
            Controls.Add(label2);
            Controls.Add(panel1);
            Name = "ShelfLayout";
            Text = "ShelfLayout";
            Load += ShelfLayout_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Label label2;
        private ComboBox cmbShelf;
        private Label label3;
        private Label label4;
        private ComboBox cmbCategory;
        private TextBox txtProductName;
        private Button btnAddProduct;
        private Button btnRemoveProduct;
        private RichTextBox rtbShelfLayout;
    }
}