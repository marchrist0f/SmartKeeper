namespace WinFormsApp1
{
    partial class Profit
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
            lblTotalRevenue = new Label();
            lblTotalCost = new Label();
            lblGrossProfit = new Label();
            lblProfitMargin = new Label();
            dgvProfit = new DataGridView();
            btnDaily = new Button();
            btnWeekly = new Button();
            btnMonthly = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProfit).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Gray;
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(702, 73);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20F);
            label1.Location = new Point(305, 27);
            label1.Name = "label1";
            label1.Size = new Size(102, 46);
            label1.TabIndex = 0;
            label1.Text = "Profit";
            // 
            // lblTotalRevenue
            // 
            lblTotalRevenue.AutoSize = true;
            lblTotalRevenue.Font = new Font("Segoe UI", 13F);
            lblTotalRevenue.Location = new Point(12, 102);
            lblTotalRevenue.Name = "lblTotalRevenue";
            lblTotalRevenue.Size = new Size(153, 30);
            lblTotalRevenue.TabIndex = 1;
            lblTotalRevenue.Text = "Total Revenue:";
            // 
            // lblTotalCost
            // 
            lblTotalCost.AutoSize = true;
            lblTotalCost.Font = new Font("Segoe UI", 13F);
            lblTotalCost.Location = new Point(12, 143);
            lblTotalCost.Name = "lblTotalCost";
            lblTotalCost.Size = new Size(162, 30);
            lblTotalCost.TabIndex = 2;
            lblTotalCost.Text = "Total Spending:";
            // 
            // lblGrossProfit
            // 
            lblGrossProfit.AutoSize = true;
            lblGrossProfit.Font = new Font("Segoe UI", 13F);
            lblGrossProfit.Location = new Point(12, 185);
            lblGrossProfit.Name = "lblGrossProfit";
            lblGrossProfit.Size = new Size(130, 30);
            lblGrossProfit.TabIndex = 3;
            lblGrossProfit.Text = "Gross Profit:";
            // 
            // lblProfitMargin
            // 
            lblProfitMargin.AutoSize = true;
            lblProfitMargin.Font = new Font("Segoe UI", 13F);
            lblProfitMargin.Location = new Point(12, 215);
            lblProfitMargin.Name = "lblProfitMargin";
            lblProfitMargin.Size = new Size(145, 30);
            lblProfitMargin.TabIndex = 4;
            lblProfitMargin.Text = "Profit Margin:";
            // 
            // dgvProfit
            // 
            dgvProfit.AllowUserToDeleteRows = false;
            dgvProfit.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProfit.Location = new Point(23, 263);
            dgvProfit.Name = "dgvProfit";
            dgvProfit.ReadOnly = true;
            dgvProfit.RowHeadersWidth = 51;
            dgvProfit.Size = new Size(660, 160);
            dgvProfit.TabIndex = 5;
            // 
            // btnDaily
            // 
            btnDaily.Location = new Point(38, 429);
            btnDaily.Name = "btnDaily";
            btnDaily.Size = new Size(94, 29);
            btnDaily.TabIndex = 6;
            btnDaily.Text = "Daily";
            btnDaily.UseVisualStyleBackColor = true;
            // 
            // btnWeekly
            // 
            btnWeekly.Location = new Point(138, 429);
            btnWeekly.Name = "btnWeekly";
            btnWeekly.Size = new Size(94, 29);
            btnWeekly.TabIndex = 7;
            btnWeekly.Text = "Weekly";
            btnWeekly.UseVisualStyleBackColor = true;
            // 
            // btnMonthly
            // 
            btnMonthly.Location = new Point(238, 429);
            btnMonthly.Name = "btnMonthly";
            btnMonthly.Size = new Size(94, 29);
            btnMonthly.TabIndex = 8;
            btnMonthly.Text = "Monthly";
            btnMonthly.UseVisualStyleBackColor = true;
            // 
            // Profit
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Tomato;
            ClientSize = new Size(702, 533);
            Controls.Add(btnMonthly);
            Controls.Add(btnWeekly);
            Controls.Add(btnDaily);
            Controls.Add(dgvProfit);
            Controls.Add(lblProfitMargin);
            Controls.Add(lblGrossProfit);
            Controls.Add(lblTotalCost);
            Controls.Add(lblTotalRevenue);
            Controls.Add(panel1);
            Name = "Profit";
            Text = "Profit";
            Load += Profit_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProfit).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Label lblTotalRevenue;
        private Label lblTotalCost;
        private Label lblGrossProfit;
        private Label lblProfitMargin;
        private DataGridView dgvProfit;
        private Button btnDaily;
        private Button btnWeekly;
        private Button btnMonthly;
    }
}