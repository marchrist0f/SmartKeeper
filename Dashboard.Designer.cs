namespace WinFormsApp1
{
    partial class Dashboard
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            panel1 = new Panel();
            btnViewStock = new Button();
            btnStock = new Button();
            btnPredict = new Button();
            button1 = new Button();
            btnStats = new Button();
            btnDaily = new Button();
            btnSales = new Button();
            btnProfit = new Button();
            btnPrograme = new Button();
            btnAddOrder = new Button();
            btnOrders = new Button();
            btnViewStaff = new Button();
            btnViewOrder = new Button();
            btnStaff = new Button();
            panel2 = new Panel();
            label1 = new Label();
            chartTopSellingItems = new System.Windows.Forms.DataVisualization.Charting.Chart();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            btnShelf = new Button();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartTopSellingItems).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.PeachPuff;
            panel1.Controls.Add(btnShelf);
            panel1.Controls.Add(btnViewStock);
            panel1.Controls.Add(btnStock);
            panel1.Controls.Add(btnPredict);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(btnStats);
            panel1.Controls.Add(btnDaily);
            panel1.Controls.Add(btnSales);
            panel1.Controls.Add(btnProfit);
            panel1.Controls.Add(btnPrograme);
            panel1.Controls.Add(btnAddOrder);
            panel1.Controls.Add(btnOrders);
            panel1.Controls.Add(btnViewStaff);
            panel1.Controls.Add(btnViewOrder);
            panel1.Controls.Add(btnStaff);
            panel1.Location = new Point(0, 49);
            panel1.Margin = new Padding(3, 2, 3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(811, 87);
            panel1.TabIndex = 0;
            // 
            // btnViewStock
            // 
            btnViewStock.Location = new Point(368, 26);
            btnViewStock.Name = "btnViewStock";
            btnViewStock.Size = new Size(75, 20);
            btnViewStock.TabIndex = 11;
            btnViewStock.Text = "View";
            btnViewStock.UseVisualStyleBackColor = true;
            btnViewStock.Click += btnViewStock_Click;
            // 
            // btnStock
            // 
            btnStock.Location = new Point(368, 3);
            btnStock.Name = "btnStock";
            btnStock.Size = new Size(75, 20);
            btnStock.TabIndex = 10;
            btnStock.Text = "Stock";
            btnStock.UseVisualStyleBackColor = true;
            btnStock.Click += btnStock_Click;
            // 
            // btnPredict
            // 
            btnPredict.Location = new Point(466, 3);
            btnPredict.Name = "btnPredict";
            btnPredict.Size = new Size(88, 20);
            btnPredict.TabIndex = 8;
            btnPredict.Text = "Prediction";
            btnPredict.UseVisualStyleBackColor = true;
            btnPredict.Click += btnPredict_Click;
            // 
            // button1
            // 
            button1.BackgroundImage = Properties.Resources.images__3_;
            button1.BackgroundImageLayout = ImageLayout.Stretch;
            button1.Location = new Point(736, 13);
            button1.Margin = new Padding(3, 2, 3, 2);
            button1.Name = "button1";
            button1.Size = new Size(65, 35);
            button1.TabIndex = 3;
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // btnStats
            // 
            btnStats.Location = new Point(466, 27);
            btnStats.Name = "btnStats";
            btnStats.Size = new Size(88, 21);
            btnStats.TabIndex = 9;
            btnStats.Text = "Stats";
            btnStats.UseVisualStyleBackColor = true;
            btnStats.Click += button2_Click;
            // 
            // btnDaily
            // 
            btnDaily.Location = new Point(125, 27);
            btnDaily.Margin = new Padding(3, 2, 3, 2);
            btnDaily.Name = "btnDaily";
            btnDaily.Size = new Size(109, 21);
            btnDaily.TabIndex = 3;
            btnDaily.Text = "Daily Sales";
            btnDaily.UseVisualStyleBackColor = true;
            btnDaily.Click += btnDaily_Click;
            // 
            // btnSales
            // 
            btnSales.Location = new Point(125, 3);
            btnSales.Margin = new Padding(3, 2, 3, 2);
            btnSales.Name = "btnSales";
            btnSales.Size = new Size(109, 20);
            btnSales.TabIndex = 3;
            btnSales.Text = "Sales";
            btnSales.UseVisualStyleBackColor = true;
            btnSales.Click += btnSales_Click;
            // 
            // btnProfit
            // 
            btnProfit.Location = new Point(125, 52);
            btnProfit.Margin = new Padding(3, 2, 3, 2);
            btnProfit.Name = "btnProfit";
            btnProfit.Size = new Size(109, 21);
            btnProfit.TabIndex = 4;
            btnProfit.Text = "Profit";
            btnProfit.UseVisualStyleBackColor = true;
            btnProfit.Click += btnProfit_Click;
            // 
            // btnPrograme
            // 
            btnPrograme.Location = new Point(238, 52);
            btnPrograme.Margin = new Padding(3, 2, 3, 2);
            btnPrograme.Name = "btnPrograme";
            btnPrograme.Size = new Size(109, 21);
            btnPrograme.TabIndex = 7;
            btnPrograme.Text = "Programe";
            btnPrograme.UseVisualStyleBackColor = true;
            btnPrograme.Click += btnPrograme_Click;
            // 
            // btnAddOrder
            // 
            btnAddOrder.Location = new Point(3, 49);
            btnAddOrder.Margin = new Padding(3, 2, 3, 2);
            btnAddOrder.Name = "btnAddOrder";
            btnAddOrder.Size = new Size(109, 24);
            btnAddOrder.TabIndex = 1;
            btnAddOrder.Text = "Add Order";
            btnAddOrder.UseVisualStyleBackColor = true;
            btnAddOrder.Click += btnAddOrder_Click;
            // 
            // btnOrders
            // 
            btnOrders.Location = new Point(3, 2);
            btnOrders.Margin = new Padding(3, 2, 3, 2);
            btnOrders.Name = "btnOrders";
            btnOrders.Size = new Size(109, 21);
            btnOrders.TabIndex = 0;
            btnOrders.Text = "Orders";
            btnOrders.UseVisualStyleBackColor = true;
            btnOrders.Click += btnOrders_Click;
            // 
            // btnViewStaff
            // 
            btnViewStaff.Location = new Point(240, 26);
            btnViewStaff.Margin = new Padding(3, 2, 3, 2);
            btnViewStaff.Name = "btnViewStaff";
            btnViewStaff.Size = new Size(109, 22);
            btnViewStaff.TabIndex = 6;
            btnViewStaff.Text = "View Staff";
            btnViewStaff.UseVisualStyleBackColor = true;
            btnViewStaff.Click += btnViewStaff_Click;
            // 
            // btnViewOrder
            // 
            btnViewOrder.Location = new Point(3, 26);
            btnViewOrder.Margin = new Padding(3, 2, 3, 2);
            btnViewOrder.Name = "btnViewOrder";
            btnViewOrder.Size = new Size(109, 20);
            btnViewOrder.TabIndex = 2;
            btnViewOrder.Text = "View Order";
            btnViewOrder.UseVisualStyleBackColor = true;
            btnViewOrder.Click += btnViewOrder_Click;
            // 
            // btnStaff
            // 
            btnStaff.Location = new Point(240, 3);
            btnStaff.Margin = new Padding(3, 2, 3, 2);
            btnStaff.Name = "btnStaff";
            btnStaff.Size = new Size(109, 20);
            btnStaff.TabIndex = 5;
            btnStaff.Text = "Staff";
            btnStaff.UseVisualStyleBackColor = true;
            btnStaff.Click += btnStaff_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.RosyBrown;
            panel2.Controls.Add(label1);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Margin = new Padding(3, 2, 3, 2);
            panel2.Name = "panel2";
            panel2.Size = new Size(811, 50);
            panel2.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20F);
            label1.Location = new Point(238, 7);
            label1.Name = "label1";
            label1.Size = new Size(306, 37);
            label1.TabIndex = 0;
            label1.Text = "SmartKeeper Dashboard";
            // 
            // chartTopSellingItems
            // 
            chartTopSellingItems.BackColor = Color.NavajoWhite;
            chartTopSellingItems.BorderlineColor = Color.Yellow;
            chartArea1.Name = "ChartArea1";
            chartTopSellingItems.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chartTopSellingItems.Legends.Add(legend1);
            chartTopSellingItems.Location = new Point(212, 174);
            chartTopSellingItems.Margin = new Padding(3, 2, 3, 2);
            chartTopSellingItems.Name = "chartTopSellingItems";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartTopSellingItems.Series.Add(series1);
            chartTopSellingItems.Size = new Size(373, 174);
            chartTopSellingItems.TabIndex = 2;
            chartTopSellingItems.Text = "chart1";
            chartTopSellingItems.Click += chartTopSellingItems_Click;
            // 
            // btnShelf
            // 
            btnShelf.Location = new Point(368, 52);
            btnShelf.Name = "btnShelf";
            btnShelf.Size = new Size(75, 21);
            btnShelf.TabIndex = 12;
            btnShelf.Text = "Shelfs";
            btnShelf.UseVisualStyleBackColor = true;
            btnShelf.Click += btnShelf_Click;
            // 
            // Dashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Tomato;
            ClientSize = new Size(811, 398);
            Controls.Add(chartTopSellingItems);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Margin = new Padding(3, 2, 3, 2);
            Name = "Dashboard";
            Text = "Dashboard";
            Load += Dashboard_Load;
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chartTopSellingItems).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button btnViewOrder;
        private Button btnAddOrder;
        private Button btnOrders;
        private Panel panel2;
        private Label label1;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartTopSellingItems;
        private Button btnProfit;
        private Button btnDaily;
        private Button btnSales;
        private Button button1;
        private Button btnPrograme;
        private Button btnViewStaff;
        private Button btnStaff;
        private Button btnStats;
        private Button btnPredict;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private Button btnViewStock;
        private Button btnStock;
        private Button btnShelf;
    }
}