using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class ViewStock : Form
    {
        private List<StockItem> stockItems = new List<StockItem>();

        public ViewStock()
        {
            InitializeComponent();

            SetupStockGrid();
            LoadFakeStockData();
            LoadCategories();
            LoadStockGrid(stockItems);

            txtSearch.TextChanged += txtSearch_TextChanged;
            cmbCategory.SelectedIndexChanged += cmbCategory_SelectedIndexChanged;
            btnRefresh.Click += btnRefresh_Click;
            btnAddStock.Click += btnAddStock_Click;
            btnRemoveStock.Click += btnRemoveStock_Click;

        }

        private class StockItem
        {
            public int ProductID { get; set; }
            public string ProductName { get; set; }
            public string Category { get; set; }
            public string Supplier { get; set; }
            public int StockLevel { get; set; }

            public int ReorderLevel { get; set; }
            public string Status { get; set; }
        }

        private void SetupStockGrid()
        {
            dgvStock.Columns.Clear();
            dgvStock.AutoGenerateColumns = false;
            dgvStock.AllowUserToAddRows = false;
            dgvStock.ReadOnly = true;
            dgvStock.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStock.MultiSelect = false;
            dgvStock.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvStock.Columns.Add("ProductID", "Product ID");
            dgvStock.Columns.Add("ProductName", "Product Name");
            dgvStock.Columns.Add("Category", "Category");



            dgvStock.Columns.Add("Supplier", "Supplier");
            dgvStock.Columns.Add("StockLevel", "Stock Level");


            dgvStock.Columns.Add("ReorderLevel", "Reorder Level");
            dgvStock.Columns.Add("Status", "Status");
        }

        private void LoadFakeStockData()
        {
            stockItems = new List<StockItem>
            {
                new StockItem { ProductID = 101, ProductName = "Water Bottle", Category = "Drinks", Supplier = "Nestle", StockLevel = 120, ReorderLevel = 30 },
                new StockItem { ProductID = 102, ProductName = "Coca Cola Can", Category = "Drinks", Supplier = "Coca Cola", StockLevel = 80, ReorderLevel = 25 },
                new StockItem { ProductID = 103, ProductName = "Pepsi Can", Category = "Drinks", Supplier = "PepsiCo", StockLevel = 65, ReorderLevel = 25 },

                new StockItem { ProductID = 104, ProductName = "Doritos", Category = "Snacks", Supplier = "PepsiCo", StockLevel = 18, ReorderLevel = 20 },
                new StockItem { ProductID = 105, ProductName = "Chocolate Bar", Category = "Snacks", Supplier = "Nestle", StockLevel = 45, ReorderLevel = 15 },
                new StockItem { ProductID = 106, ProductName = "Croissant", Category = "Bakery", Supplier = "Local Bakery", StockLevel = 12, ReorderLevel = 20 },
                new StockItem { ProductID = 107, ProductName = "Sandwich", Category = "Food", Supplier = "Fresh Foods Ltd", StockLevel = 0, ReorderLevel = 10 },
                new StockItem { ProductID = 108, ProductName = "Coffee Cup", Category = "Coffee", Supplier = "SmartCafe", StockLevel = 55, ReorderLevel = 20 },
                new StockItem { ProductID = 109, ProductName = "Energy Drink", Category = "Drinks", Supplier = "Red Bull", StockLevel = 25, ReorderLevel = 15 },
                new StockItem { ProductID = 110, ProductName = "Chips Packet", Category = "Snacks", Supplier = "Lays", StockLevel = 8, ReorderLevel = 20 }
            };

            foreach (StockItem item in stockItems)
            {
                item.Status = GetStockStatus(item);
            }
        }

        private string GetStockStatus(StockItem item)
        {
            if (item.StockLevel == 0)
            {
                return "Out of Stock";
            }
            else if (item.StockLevel <= item.ReorderLevel)
            {
                return "Low Stock";
            }
            else
            {
                return "Available";
            }
        }

        private void LoadCategories()
        {
            cmbCategory.Items.Clear();
            cmbCategory.Items.Add("All Categories");
            cmbCategory.Items.Add("Drinks");



            cmbCategory.Items.Add("Snacks");



            cmbCategory.Items.Add("Bakery");
            cmbCategory.Items.Add("Food");
            cmbCategory.Items.Add("Coffee");

            cmbCategory.SelectedIndex = 0;
        }

        private void LoadStockGrid(List<StockItem> items)
        {
            dgvStock.Rows.Clear();

            foreach (StockItem item in items)
            {
                dgvStock.Rows.Add(
                    item.ProductID,
                    item.ProductName,
                    item.Category,
                    item.Supplier,
                    item.StockLevel,
                    item.ReorderLevel,
                    item.Status
                );
            }

            ColorStockRows();
            UpdateSummaryLabels(items);
        }

        private void ColorStockRows()
        {
            foreach (DataGridViewRow row in dgvStock.Rows)
            {
                string status = row.Cells["Status"].Value.ToString();

                if (status == "Out of Stock")
                {
                    row.DefaultCellStyle.BackColor = Color.LightCoral;
                }
                else if (status == "Low Stock")
                {
                    row.DefaultCellStyle.BackColor = Color.LightYellow;
                }
                else
                {
                    row.DefaultCellStyle.BackColor = Color.White;
                }
            }
        }

        private void UpdateSummaryLabels(List<StockItem> items)
        {
            int totalProducts = items.Count;
            int lowStock = items.Count(x => x.Status == "Low Stock");


            int outOfStock = items.Count(x => x.Status == "Out of Stock");

            lblTotalProducts.Text = "Total Products: " + totalProducts;

        }

        private void ApplyFilters()
        {
            string searchText = txtSearch.Text.ToLower();
            string selectedCategory = cmbCategory.SelectedItem.ToString();

            List<StockItem> filteredItems = stockItems
                .Where(item =>
                    item.ProductName.ToLower().Contains(searchText) &&
                    (selectedCategory == "All Categories" || item.Category == selectedCategory)
                )
                .ToList();

            LoadStockGrid(filteredItems);
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            cmbCategory.SelectedIndex = 0;


            LoadStockGrid(stockItems);
        }

        private void btnAddStock_Click(object sender, EventArgs e)
        {
            if (dgvStock.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a product first.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtQuantity.Text))
            {
                MessageBox.Show("Please enter the quantity to add.");
                return;
            }

            int quantityToAdd;

            if (!int.TryParse(txtQuantity.Text, out quantityToAdd))
            {
                MessageBox.Show("Quantity must be a number.");
                return;
            }

            if (quantityToAdd <= 0)
            {
                MessageBox.Show("Quantity must be greater than 0.");
                return;
            }

            int productID = Convert.ToInt32(dgvStock.SelectedRows[0].Cells["ProductID"].Value);

            StockItem item = stockItems.FirstOrDefault(x => x.ProductID == productID);

            if (item != null)
            {



                item.StockLevel += quantityToAdd;
                item.Status = GetStockStatus(item);

                ApplyFilters();

                MessageBox.Show(quantityToAdd + " units added to " + item.ProductName);

                txtQuantity.Clear();
            }
        }

        private void btnRemoveStock_Click(object sender, EventArgs e)
        {
            if (dgvStock.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a product first.");
                return;
            }



            if (string.IsNullOrWhiteSpace(txtQuantity.Text))
            {
                MessageBox.Show("Please enter the quantity to remove.");
                return;
            }

            int quantityToRemove;

            if (!int.TryParse(txtQuantity.Text, out quantityToRemove))
            {
                MessageBox.Show("Quantity must be a number.");
                return;
            }

            if (quantityToRemove <= 0)
            {
                MessageBox.Show("Quantity must be greater than 0.");
                return;
            }

            int productID = Convert.ToInt32(dgvStock.SelectedRows[0].Cells["ProductID"].Value);

            StockItem item = stockItems.FirstOrDefault(x => x.ProductID == productID);

            if (item != null)
            {
                if (item.StockLevel >= quantityToRemove)
                {
                    item.StockLevel -= quantityToRemove;
                }
                else
                {
                    item.StockLevel = 0;
                }

                item.Status = GetStockStatus(item);

                ApplyFilters();

                MessageBox.Show(quantityToRemove + " units removed from " + item.ProductName);

                txtQuantity.Clear();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ViewStock_Load(object sender, EventArgs e)
        {

        }
    }
}