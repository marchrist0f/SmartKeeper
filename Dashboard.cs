using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;


namespace WinFormsApp1
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();


            LoadTopSellingItemsChart();

            btnAddOrder.Visible = false;
            btnViewOrder.Visible = false;
            btnDaily.Visible = false;
            btnProfit.Visible = false;
            btnPrograme.Visible = false;
            btnViewStaff.Visible = false;
            btnStats.Visible = false;

            btnViewStock.Visible = false;

            btnShelf.Visible = false;
        }



        private void LoadTopSellingItemsChart()
        {
            chartTopSellingItems.Series.Clear();
            chartTopSellingItems.ChartAreas.Clear();
            chartTopSellingItems.Titles.Clear();
            chartTopSellingItems.Legends.Clear();

            ChartArea chartArea = new ChartArea("MainArea");
            chartTopSellingItems.ChartAreas.Add(chartArea);

            Series series = new Series("Items Sold");
            series.ChartType = SeriesChartType.Column;
            series.IsValueShownAsLabel = true;
            series.IsXValueIndexed = true;

            series.Points.AddXY("Water Bottle", 120);
            series.Points.AddXY("Coca Cola Can", 95);
            series.Points.AddXY("Doritos", 80);
            series.Points.AddXY("Pepsi Can", 70);
            series.Points.AddXY("Chocolate Bar", 55);

            chartTopSellingItems.Series.Add(series);

            chartArea.AxisX.Interval = 1;
            chartArea.AxisX.LabelStyle.Angle = -45;
            chartArea.AxisX.MajorGrid.Enabled = false;

            chartArea.AxisY.Title = "Sales";
            chartArea.AxisX.Title = "Products";

            chartTopSellingItems.Titles.Add("Top 5 Most Sold Items");
        }




        private void Dashboard_Load(object sender, EventArgs e)
        {

        }

        private void btnOrders_Click(object sender, EventArgs e)
        {
            btnAddOrder.Visible = !btnAddOrder.Visible;
            btnViewOrder.Visible = !btnViewOrder.Visible;
        }

        private void btnAddOrder_Click(object sender, EventArgs e)
        {
            AddOrders addorders = new AddOrders();
            addorders.Show();
        }

        private void btnViewOrder_Click(object sender, EventArgs e)
        {
            ViewOrders vieworders = new ViewOrders();
            vieworders.Show();

        }

        private void chartTopSellingItems_Click(object sender, EventArgs e)
        {

        }

        private void btnSales_Click(object sender, EventArgs e)
        {
            btnDaily.Visible = !btnDaily.Visible;
            btnProfit.Visible = !btnProfit.Visible;
        }

        private void btnDaily_Click(object sender, EventArgs e)
        {
            DailySales dailySales = new DailySales();
            dailySales.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Email email = new Email();
            email.Show();
        }

        private void btnProfit_Click(object sender, EventArgs e)
        {
            Profit profit = new Profit();
            profit.Show();
        }

        private void btnStaff_Click(object sender, EventArgs e)
        {
            btnViewStaff.Visible = !btnViewStaff.Visible;
            btnPrograme.Visible = !btnPrograme.Visible;
        }

        private void btnViewStaff_Click(object sender, EventArgs e)
        {
            AllStaff allStaff = new AllStaff();
            allStaff.Show();
        }

        private void btnPrograme_Click(object sender, EventArgs e)
        {
            Programme progme = new Programme();
            progme.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            FormStats stats = new FormStats();
            stats.Show();
        }

        private void btnPredict_Click(object sender, EventArgs e)
        {
            btnStats.Visible = !btnStats.Visible;
        }

        private void btnViewStock_Click(object sender, EventArgs e)
        {
            ViewStock stock = new ViewStock();
            stock.Show();
        }

        private void btnStock_Click(object sender, EventArgs e)
        {
            btnViewStock.Visible = !btnViewStock.Visible;
            btnShelf.Visible = !btnShelf.Visible;
        }

        private void btnShelf_Click(object sender, EventArgs e)
        {
            ShelfLayout shelf = new ShelfLayout();
            shelf.Show();
        }
    }
}
