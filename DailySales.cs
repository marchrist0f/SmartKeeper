using System;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace WinFormsApp1
{
    public partial class DailySales : Form
    {
        public DailySales()
        {
            InitializeComponent();

            LoadDailySalesChart();
        }

        private void LoadDailySalesChart()
        {
            chartDailySales.Series.Clear();
            chartDailySales.ChartAreas.Clear();
            chartDailySales.Titles.Clear();
            chartDailySales.Legends.Clear();

            ChartArea chartArea = new ChartArea("DailySalesArea");
            chartDailySales.ChartAreas.Add(chartArea);

            Series series = new Series("Daily Sales");
            series.ChartType = SeriesChartType.Column;
            series.IsValueShownAsLabel = true;
            series.IsXValueIndexed = true;

            series.Points.AddXY("Monday", 350);
            series.Points.AddXY("Tuesday", 420);
            series.Points.AddXY("Wednesday", 280);
            series.Points.AddXY("Thursday", 500);
            series.Points.AddXY("Friday", 750);
            series.Points.AddXY("Saturday", 900);
            series.Points.AddXY("Sunday", 620);

            chartDailySales.Series.Add(series);

            chartArea.AxisX.Title = "Day";
            chartArea.AxisY.Title = "Sales (€)";
            chartArea.AxisX.Interval = 1;
            chartArea.AxisX.MajorGrid.Enabled = false;

            chartDailySales.Titles.Add("Fake Daily Sales This Week");
        }

        private void DailySales_Load(object sender, EventArgs e)
        {

        }
    }
}