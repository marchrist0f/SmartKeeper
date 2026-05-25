using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class AddOrders : Form
    {
        private List<Product> products = new List<Product>();

        public AddOrders()
        {
            InitializeComponent();

            LoadSuppliers();
            SetupProductsGrid();
            SetupCartGrid();
            LoadProducts();

            cmbSupplier.SelectedIndexChanged += cmbSupplier_SelectedIndexChanged;
            btnAddToCart.Click += btnAddToCart_Click;
            btnRemoveFromCart.Click += btnRemoveFromCart_Click;
            btnSaveOrder.Click += btnSaveOrder_Click;

            UpdateOrderTotal();
        }

        private class Product
        {
            public int ProductID { get; set; }
            public string ProductName { get; set; } = "";
            public string Supplier { get; set; } = "";
            public decimal Price { get; set; }
            public int Stock { get; set; }
        }

        private void LoadSuppliers()
        {
            cmbSupplier.Items.Clear();

            cmbSupplier.Items.Add("All Suppliers");
            cmbSupplier.Items.Add("Nestle");
            cmbSupplier.Items.Add("Coca Cola");
            cmbSupplier.Items.Add("PepsiCo");

            cmbSupplier.SelectedIndex = 0;
        }

        private void SetupProductsGrid()
        {
            dgvProducts.Columns.Clear();

            dgvProducts.Columns.Add("ProductID", "Product ID");
            dgvProducts.Columns.Add("ProductName", "Product Name");
            dgvProducts.Columns.Add("Supplier", "Supplier");
            dgvProducts.Columns.Add("Price", "Price");
            dgvProducts.Columns.Add("Stock", "Stock");

            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.ReadOnly = true;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.MultiSelect = false;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvProducts.Columns["Price"].DefaultCellStyle.Format = "€0.00";
        }

        private void SetupCartGrid()
        {
            dgvCart.Columns.Clear();

            dgvCart.Columns.Add("ProductID", "Product ID");
            dgvCart.Columns.Add("ProductName", "Product Name");
            dgvCart.Columns.Add("Supplier", "Supplier");
            dgvCart.Columns.Add("Quantity", "Quantity");
            dgvCart.Columns.Add("Price", "Price");
            dgvCart.Columns.Add("Total", "Total");

            dgvCart.AllowUserToAddRows = false;
            dgvCart.ReadOnly = true;
            dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCart.MultiSelect = false;
            dgvCart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvCart.Columns["Price"].DefaultCellStyle.Format = "€0.00";
            dgvCart.Columns["Total"].DefaultCellStyle.Format = "€0.00";
        }

        private void LoadProducts()
        {
            products.Clear();

            products.Add(new Product
            {
                ProductID = 1,
                ProductName = "Water Bottle",
                Supplier = "Nestle",
                Price = 1.00m,
                Stock = 100
            });

            products.Add(new Product
            {
                ProductID = 2,
                ProductName = "Chocolate Bar",
                Supplier = "Nestle",
                Price = 1.50m,
                Stock = 80
            });

            products.Add(new Product
            {
                ProductID = 3,
                ProductName = "Coca Cola Can",
                Supplier = "Coca Cola",
                Price = 0.90m,
                Stock = 120
            });

            products.Add(new Product
            {
                ProductID = 4,
                ProductName = "Sprite",
                Supplier = "Coca Cola",
                Price = 0.85m,
                Stock = 100
            });

            products.Add(new Product
            {
                ProductID = 5,
                ProductName = "Pepsi Can",
                Supplier = "PepsiCo",
                Price = 0.90m,
                Stock = 110
            });

            products.Add(new Product
            {
                ProductID = 6,
                ProductName = "Doritos",
                Supplier = "PepsiCo",
                Price = 2.00m,
                Stock = 60
            });

            DisplayProducts(products);
        }

        private void DisplayProducts(List<Product> productList)
        {
            dgvProducts.Rows.Clear();

            foreach (Product product in productList)
            {
                dgvProducts.Rows.Add(
                    product.ProductID,
                    product.ProductName,
                    product.Supplier,
                    product.Price,
                    product.Stock
                );
            }
        }

        private void FilterProductsBySupplier()
        {
            string selectedSupplier = cmbSupplier.Text;

            if (selectedSupplier == "All Suppliers")
            {
                DisplayProducts(products);
            }
            else
            {
                List<Product> filteredProducts = products
                    .Where(product => product.Supplier == selectedSupplier)
                    .ToList();

                DisplayProducts(filteredProducts);
            }
        }

        private void cmbSupplier_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dgvCart.Rows.Count > 0)
            {
                DialogResult result = MessageBox.Show(
                    "Changing supplier will clear the cart. Continue?",
                    "Clear Cart",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result == DialogResult.No)
                {
                    return;
                }

                RestoreStockFromCart();
                dgvCart.Rows.Clear();
                UpdateOrderTotal();
            }

            FilterProductsBySupplier();
        }

        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a product.");
                return;
            }

            if (!int.TryParse(txtQuantity.Text, out int quantity))
            {
                MessageBox.Show("Quantity must be a number.");
                return;
            }

            if (quantity <= 0)
            {
                MessageBox.Show("Quantity must be greater than 0.");
                return;
            }

            DataGridViewRow selectedRow = dgvProducts.SelectedRows[0];

            int productId = Convert.ToInt32(selectedRow.Cells["ProductID"].Value);

            Product selectedProduct = products.FirstOrDefault(p => p.ProductID == productId);

            if (selectedProduct == null)
            {
                MessageBox.Show("Product not found.");
                return;
            }

            if (cmbSupplier.Text == "All Suppliers")
            {
                cmbSupplier.Text = selectedProduct.Supplier;
                FilterProductsBySupplier();
            }

            if (cmbSupplier.Text != selectedProduct.Supplier)
            {
                MessageBox.Show("This product does not belong to the selected supplier.");
                return;
            }

            if (quantity > selectedProduct.Stock)
            {
                MessageBox.Show("Not enough stock.");
                return;
            }

            DataGridViewRow existingCartRow = FindProductInCart(productId);

            if (existingCartRow != null)
            {
                int oldQuantity = Convert.ToInt32(existingCartRow.Cells["Quantity"].Value);
                int newQuantity = oldQuantity + quantity;
                decimal newTotal = newQuantity * selectedProduct.Price;

                existingCartRow.Cells["Quantity"].Value = newQuantity;
                existingCartRow.Cells["Total"].Value = newTotal;
            }
            else
            {
                decimal total = quantity * selectedProduct.Price;

                dgvCart.Rows.Add(
                    selectedProduct.ProductID,
                    selectedProduct.ProductName,
                    selectedProduct.Supplier,
                    quantity,
                    selectedProduct.Price,
                    total
                );
            }

            selectedProduct.Stock -= quantity;

            FilterProductsBySupplier();

            txtQuantity.Clear();
            txtQuantity.Focus();

            UpdateOrderTotal();
        }

        private DataGridViewRow FindProductInCart(int productId)
        {
            foreach (DataGridViewRow row in dgvCart.Rows)
            {
                int cartProductId = Convert.ToInt32(row.Cells["ProductID"].Value);

                if (cartProductId == productId)
                {
                    return row;
                }
            }

            return null;
        }

        private void btnRemoveFromCart_Click(object sender, EventArgs e)
        {
            if (dgvCart.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an item from the cart.");
                return;
            }

            DataGridViewRow selectedCartRow = dgvCart.SelectedRows[0];

            int productId = Convert.ToInt32(selectedCartRow.Cells["ProductID"].Value);
            int quantity = Convert.ToInt32(selectedCartRow.Cells["Quantity"].Value);

            Product product = products.FirstOrDefault(p => p.ProductID == productId);

            if (product != null)
            {
                product.Stock += quantity;
            }

            dgvCart.Rows.Remove(selectedCartRow);

            FilterProductsBySupplier();
            UpdateOrderTotal();
        }

        private decimal GetOrderTotal()
        {
            decimal orderTotal = 0;

            foreach (DataGridViewRow row in dgvCart.Rows)
            {
                orderTotal += Convert.ToDecimal(row.Cells["Total"].Value);
            }

            return orderTotal;
        }

        private void UpdateOrderTotal()
        {
            decimal orderTotal = GetOrderTotal();

            lblOrderTotal.Text = "Total: €" + orderTotal.ToString("0.00");
        }

        private void RestoreStockFromCart()
        {
            foreach (DataGridViewRow row in dgvCart.Rows)
            {
                int productId = Convert.ToInt32(row.Cells["ProductID"].Value);
                int quantity = Convert.ToInt32(row.Cells["Quantity"].Value);

                Product product = products.FirstOrDefault(p => p.ProductID == productId);

                if (product != null)
                {
                    product.Stock += quantity;
                }
            }
        }

        private void btnSaveOrder_Click(object sender, EventArgs e)
        {
            if (cmbSupplier.Text == "All Suppliers" || string.IsNullOrWhiteSpace(cmbSupplier.Text))
            {
                MessageBox.Show("Please choose a specific supplier.");
                return;
            }

            if (dgvCart.Rows.Count == 0)
            {
                MessageBox.Show("Cart is empty.");
                return;
            }

            string supplier = cmbSupplier.Text;
            decimal orderTotal = GetOrderTotal();

            Order newOrder = new Order
            {
                OrderID = OrderData.GetNextOrderID(),
                Supplier = supplier,
                OrderDate = DateTime.Now,
                TotalAmount = orderTotal
            };

            foreach (DataGridViewRow row in dgvCart.Rows)
            {
                OrderItem item = new OrderItem
                {
                    ProductID = Convert.ToInt32(row.Cells["ProductID"].Value),
                    ProductName = row.Cells["ProductName"].Value.ToString(),
                    Supplier = row.Cells["Supplier"].Value.ToString(),
                    Quantity = Convert.ToInt32(row.Cells["Quantity"].Value),
                    Price = Convert.ToDecimal(row.Cells["Price"].Value)
                };

                newOrder.Items.Add(item);
            }

            OrderData.Orders.Add(newOrder);

            MessageBox.Show(
                "Order saved successfully!" +
                "\nOrder ID: " + newOrder.OrderID +
                "\nSupplier: " + supplier +
                "\nTotal: €" + orderTotal.ToString("0.00")
            );

            dgvCart.Rows.Clear();
            UpdateOrderTotal();

            cmbSupplier.SelectedIndex = 0;
            FilterProductsBySupplier();
        }

        private void AddOrders_Load(object sender, EventArgs e)
        {

        }
    }
}