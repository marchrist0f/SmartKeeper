using System;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Profit : Form
    {
        public Profit()
        {
            InitializeComponent();

            SetupProfitTable();
            LoadMonthlyProfit();

            btnDaily.Click += btnDaily_Click;
            btnWeekly.Click += btnWeekly_Click;
            btnMonthly.Click += btnMonthly_Click;
           
        }

        private void SetupProfitTable()
        {
            dgvProfit.Columns.Clear();

            dgvProfit.Columns.Add("Date", "Date");
            dgvProfit.Columns.Add("Revenue", "Revenue");
            dgvProfit.Columns.Add("Cost", "Cost");
            dgvProfit.Columns.Add("Profit", "Profit");
            dgvProfit.Columns.Add("Margin", "Margin");

            dgvProfit.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProfit.MultiSelect = false;
            dgvProfit.ReadOnly = true;
            dgvProfit.AllowUserToAddRows = false;
            dgvProfit.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void LoadMonthlyProfit()
        {
            dgvProfit.Rows.Clear();

            dgvProfit.Rows.Add("01/05/2026", "€620", "€390", "€230", "37.10%");
            dgvProfit.Rows.Add("02/05/2026", "€780", "€460", "€320", "41.03%");


            dgvProfit.Rows.Add("03/05/2026", "€850", "€500", "€350", "41.18%");
            dgvProfit.Rows.Add("04/05/2026", "€690", "€420", "€270", "39.13%");


            dgvProfit.Rows.Add("05/05/2026", "€920", "€540", "€380", "41.30%");

            dgvProfit.Rows.Add("06/05/2026", "€760", "€440", "€320", "42.11%");
            dgvProfit.Rows.Add("07/05/2026", "€630", "€370", "€260", "41.27%");

            lblTotalRevenue.Text = "Total Revenue: €5,250";
            lblTotalCost.Text = "Total Cost: €3,120";
            lblGrossProfit.Text = "Gross Profit: €2,130";
            lblProfitMargin.Text = "Profit Margin: 40.57%";
        }

        private void LoadDailyProfit()
        {
            dgvProfit.Rows.Clear();

            dgvProfit.Rows.Add("14/05/2026", "€850", "€500", "€350", "41.18%");

            lblTotalRevenue.Text = "Total Revenue: €850";
            lblTotalCost.Text = "Total Cost: €500";


            lblGrossProfit.Text = "Gross Profit: €350";
            lblProfitMargin.Text = "Profit Margin: 41.18%";
        }

        private void LoadWeeklyProfit()
        {
            dgvProfit.Rows.Clear();

            dgvProfit.Rows.Add("Monday", "€620", "€390", "€230", "37.10%");
            dgvProfit.Rows.Add("Tuesday", "€780", "€460", "€320", "41.03%");


            dgvProfit.Rows.Add("Wednesday", "€850", "€500", "€350", "41.18%");



            dgvProfit.Rows.Add("Thursday", "€690", "€420", "€270", "39.13%");
            dgvProfit.Rows.Add("Friday", "€920", "€540", "€380", "41.30%");

            lblTotalRevenue.Text = "Total Revenue: €3,860";
            lblTotalCost.Text = "Total Cost: €2,310";
            lblGrossProfit.Text = "Gross Profit: €1,550";
            lblProfitMargin.Text = "Profit Margin: 40.16%";
        }

        private void btnDaily_Click(object sender, EventArgs e)
        {
            LoadDailyProfit();
        }

        private void btnWeekly_Click(object sender, EventArgs e)
        {
            LoadWeeklyProfit();
        }

        private void btnMonthly_Click(object sender, EventArgs e)
        {
            LoadMonthlyProfit();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Profit_Load(object sender, EventArgs e)
        {

        }
    }
}