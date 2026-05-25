using System;
using System.Linq;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class ViewOrders : Form
    {
        public ViewOrders()
        {
            InitializeComponent();

            SetupOrdersGrid();
            SetupOrderItemsGrid();

            LoadOrders();

            dgvOrders.SelectionChanged += dgvOrders_SelectionChanged;
        }

        private void SetupOrdersGrid()
        {
            dgvOrders.Columns.Clear();

            dgvOrders.Columns.Add("OrderID", "Order ID");
            dgvOrders.Columns.Add("Supplier", "Supplier");


            dgvOrders.Columns.Add("OrderDate", "Order Date");
            dgvOrders.Columns.Add("TotalAmount", "Total Amount");

            dgvOrders.AllowUserToAddRows = false;
            dgvOrders.ReadOnly = true;
            dgvOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrders.MultiSelect = false;
            dgvOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvOrders.Columns["TotalAmount"].DefaultCellStyle.Format = "€0.00";
        }

        private void SetupOrderItemsGrid()
        {
            dgvOrderItems.Columns.Clear();

            dgvOrderItems.Columns.Add("ProductID", "Product ID");



            dgvOrderItems.Columns.Add("ProductName", "Product Name");
            dgvOrderItems.Columns.Add("Supplier", "Supplier");
            dgvOrderItems.Columns.Add("Quantity", "Quantity");

            dgvOrderItems.Columns.Add("Price", "Price");


            dgvOrderItems.Columns.Add("Total", "Total");

            dgvOrderItems.AllowUserToAddRows = false;
            dgvOrderItems.ReadOnly = true;
            dgvOrderItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrderItems.MultiSelect = false;
            dgvOrderItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvOrderItems.Columns["Price"].DefaultCellStyle.Format = "€0.00";
            dgvOrderItems.Columns["Total"].DefaultCellStyle.Format = "€0.00";
        }

        private void LoadOrders()
        {
            dgvOrders.Rows.Clear();

            foreach (Order order in OrderData.Orders)
            {
                dgvOrders.Rows.Add(
                    order.OrderID,
                    order.Supplier,
                    order.OrderDate.ToString("dd/MM/yyyy HH:mm"),
                    order.TotalAmount
                );
            }

            dgvOrderItems.Rows.Clear();
        }

        private void dgvOrders_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvOrders.SelectedRows.Count == 0)
            {
                return;
            }

            DataGridViewRow selectedRow = dgvOrders.SelectedRows[0];

            int orderId = Convert.ToInt32(selectedRow.Cells["OrderID"].Value);

            Order selectedOrder = OrderData.Orders.FirstOrDefault(order => order.OrderID == orderId);

            if (selectedOrder == null)
            {
                return;
            }

            DisplayOrderItems(selectedOrder);
        }

        private void DisplayOrderItems(Order order)
        {
            dgvOrderItems.Rows.Clear();

            foreach (OrderItem item in order.Items)
            {
                dgvOrderItems.Rows.Add(
                    item.ProductID,
                    item.ProductName,
                    item.Supplier,
                    item.Quantity,
                    item.Price,
                    item.Total
                );
            }
        }

        private void ViewOrders_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Map map = new Map();
            map.Show();
        }
    }
}