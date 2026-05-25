using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class ShelfLayout : Form
    {
        private List<Shelf> shelves = new List<Shelf>();

        public ShelfLayout()
        {
            InitializeComponent();

            SetupRichTextBox();

            LoadFakeShelves();
            LoadShelfComboBox();

            cmbShelf.SelectedIndexChanged += cmbShelf_SelectedIndexChanged;
            cmbCategory.SelectedIndexChanged += cmbCategory_SelectedIndexChanged;

            btnAddProduct.Click += btnAddProduct_Click;
            btnRemoveProduct.Click += btnRemoveProduct_Click;
        }

        private class Shelf
        {
            public string ShelfName { get; set; }
            public List<Category> Categories { get; set; }
        }

        private class Category
        {
            public string CategoryName { get; set; }
            public List<string> Products { get; set; }
        }

        private void SetupRichTextBox()
        {
            rtbShelfLayout.Font = new Font("Consolas", 11);
            rtbShelfLayout.ReadOnly = true;
            rtbShelfLayout.WordWrap = false;
            rtbShelfLayout.ScrollBars = RichTextBoxScrollBars.Both;
        }

        private void LoadFakeShelves()
        {
            shelves.Clear();

            shelves.Add(new Shelf
            {
                ShelfName = "Shelf 1 - Hot Drinks",
                Categories = new List<Category>
                {
                    new Category
                    {
                        CategoryName = "Coffee",
                        Products = new List<string>
                        {
                            "Nescafe",
                            "Espresso",
                            "Cappuccino",
                            "Latte"
                        }
                    },
                    new Category
                    {
                        CategoryName = "Tea",
                        Products = new List<string>
                        {
                            "Green Tea",
                            "Black Tea",
                            "Chamomile",
                            "Mint Tea"
                        }
                    },
                    new Category
                    {
                        CategoryName = "Hot Chocolate",
                        Products = new List<string>
                        {
                            "Cadbury Cocoa",
                            "Galaxy Hot Chocolate",
                            "Instant Cocoa"
                        }
                    }
                }
            });

            shelves.Add(new Shelf
            {
                ShelfName = "Shelf 2 - Cold Drinks",
                Categories = new List<Category>
                {
                    new Category
                    {
                        CategoryName = "Soft Drinks",
                        Products = new List<string>
                        {
                            "Coca Cola",
                            "Pepsi",
                            "Sprite",
                            "Fanta"
                        }
                    },
                    new Category
                    {
                        CategoryName = "Water",
                        Products = new List<string>
                        {
                            "Mineral Water",
                            "Sparkling Water",
                            "Flavoured Water"
                        }
                    },
                    new Category
                    {
                        CategoryName = "Juices",
                        Products = new List<string>
                        {
                            "Orange Juice",
                            "Apple Juice",
                            "Mango Juice"
                        }
                    }
                }
            });

            shelves.Add(new Shelf
            {
                ShelfName = "Shelf 3 - Snacks",
                Categories = new List<Category>
                {
                    new Category
                    {
                        CategoryName = "Chips",
                        Products = new List<string>
                        {
                            "Doritos",
                            "Pringles",
                            "Lays",
                            "Cheetos"
                        }
                    },
                    new Category
                    {
                        CategoryName = "Chocolate",
                        Products = new List<string>
                        {
                            "Mars",
                            "KitKat",
                            "Twix",
                            "Snickers"
                        }
                    },
                    new Category
                    {
                        CategoryName = "Biscuits",
                        Products = new List<string>
                        {
                            "Oreo",
                            "Digestives",
                            "Cookies",
                            "Wafer Rolls"
                        }
                    }
                }
            });

            shelves.Add(new Shelf
            {
                ShelfName = "Shelf 4 - Bakery",
                Categories = new List<Category>
                {
                    new Category
                    {
                        CategoryName = "Bread",
                        Products = new List<string>
                        {
                            "White Bread",
                            "Brown Bread",
                            "Baguette",
                            "Toast Bread"
                        }
                    },
                    new Category
                    {
                        CategoryName = "Pastries",
                        Products = new List<string>
                        {
                            "Croissant",
                            "Cheese Pie",
                            "Sausage Roll",
                            "Donut"
                        }
                    },
                    new Category
                    {
                        CategoryName = "Cakes",
                        Products = new List<string>
                        {
                            "Chocolate Cake",
                            "Vanilla Muffin",
                            "Brownie",
                            "Cupcake"
                        }
                    }
                }
            });

            shelves.Add(new Shelf
            {
                ShelfName = "Shelf 5 - Dairy",
                Categories = new List<Category>
                {
                    new Category
                    {
                        CategoryName = "Milk",
                        Products = new List<string>
                        {
                            "Fresh Milk",
                            "Low Fat Milk",
                            "Chocolate Milk"
                        }
                    },
                    new Category
                    {
                        CategoryName = "Yogurt",
                        Products = new List<string>
                        {
                            "Greek Yogurt",
                            "Strawberry Yogurt",
                            "Vanilla Yogurt"
                        }
                    },
                    new Category
                    {
                        CategoryName = "Cheese",
                        Products = new List<string>
                        {
                            "Halloumi",
                            "Cheddar",
                            "Feta",
                            "Cream Cheese"
                        }
                    }
                }
            });

            shelves.Add(new Shelf
            {
                ShelfName = "Shelf 6 - Cleaning Products",
                Categories = new List<Category>
                {
                    new Category
                    {
                        CategoryName = "Detergents",
                        Products = new List<string>
                        {
                            "Ariel",
                            "Persil",
                            "Tide"
                        }
                    },
                    new Category
                    {
                        CategoryName = "Surface Cleaners",
                        Products = new List<string>
                        {
                            "Dettol",
                            "Ajax",
                            "Cif"
                        }
                    },
                    new Category
                    {
                        CategoryName = "Paper Products",
                        Products = new List<string>
                        {
                            "Kitchen Roll",
                            "Toilet Paper",
                            "Napkins"
                        }
                    }
                }
            });

            shelves.Add(new Shelf
            {
                ShelfName = "Shelf 7 - Personal Care",
                Categories = new List<Category>
                {
                    new Category
                    {
                        CategoryName = "Shampoo",
                        Products = new List<string>
                        {
                            "Head & Shoulders",
                            "Dove Shampoo",
                            "Pantene"
                        }
                    },
                    new Category
                    {
                        CategoryName = "Tooth Care",
                        Products = new List<string>
                        {
                            "Colgate",
                            "Sensodyne",
                            "Oral-B"
                        }
                    },
                    new Category
                    {
                        CategoryName = "Soap",
                        Products = new List<string>
                        {
                            "Dove Soap",
                            "Nivea Shower Gel",
                            "Palmolive"
                        }
                    }
                }
            });

            shelves.Add(new Shelf
            {
                ShelfName = "Shelf 8 - Frozen Food",
                Categories = new List<Category>
                {
                    new Category
                    {
                        CategoryName = "Frozen Pizza",
                        Products = new List<string>
                        {
                            "Margherita Pizza",
                            "Pepperoni Pizza",
                            "Four Cheese Pizza"
                        }
                    },
                    new Category
                    {
                        CategoryName = "Frozen Vegetables",
                        Products = new List<string>
                        {
                            "Peas",
                            "Mixed Vegetables",
                            "Sweet Corn"
                        }
                    },
                    new Category
                    {
                        CategoryName = "Ice Cream",
                        Products = new List<string>
                        {
                            "Vanilla Tub",
                            "Chocolate Tub",
                            "Strawberry Cones"
                        }
                    }
                }
            });
        }

        private void LoadShelfComboBox()
        {
            cmbShelf.Items.Clear();

            for (int i = 0; i < shelves.Count; i++)
            {
                cmbShelf.Items.Add(shelves[i].ShelfName);
            }

            if (cmbShelf.Items.Count > 0)
            {
                cmbShelf.SelectedIndex = 0;
            }
        }

        private void LoadCategoryComboBox()
        {
            cmbCategory.Items.Clear();

            if (cmbShelf.SelectedIndex < 0)
            {
                return;
            }

            Shelf selectedShelf = shelves[cmbShelf.SelectedIndex];

            for (int i = 0; i < selectedShelf.Categories.Count; i++)
            {
                cmbCategory.Items.Add(selectedShelf.Categories[i].CategoryName);
            }

            if (cmbCategory.Items.Count > 0)
            {
                cmbCategory.SelectedIndex = 0;
            }
        }

        private void cmbShelf_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadCategoryComboBox();
            DisplaySelectedShelf();
        }

        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtProductName.Clear();
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            if (cmbShelf.SelectedIndex < 0)
            {
                MessageBox.Show("Please select a shelf.");
                return;
            }

            if (cmbCategory.SelectedIndex < 0)
            {
                MessageBox.Show("Please select a category.");
                return;
            }

            string productName = txtProductName.Text.Trim();

            if (productName == "")
            {
                MessageBox.Show("Please enter a product name.");
                return;
            }

            Shelf selectedShelf = shelves[cmbShelf.SelectedIndex];
            Category selectedCategory = selectedShelf.Categories[cmbCategory.SelectedIndex];

            selectedCategory.Products.Add(productName);

            txtProductName.Clear();
            DisplaySelectedShelf();

            MessageBox.Show("Product added successfully.");
        }

        private void btnRemoveProduct_Click(object sender, EventArgs e)
        {
            if (cmbShelf.SelectedIndex < 0)
            {
                MessageBox.Show("Please select a shelf.");
                return;
            }

            if (cmbCategory.SelectedIndex < 0)
            {
                MessageBox.Show("Please select a category.");
                return;
            }

            string productName = txtProductName.Text.Trim();

            if (productName == "")
            {
                MessageBox.Show("Please enter the product name you want to remove.");
                return;
            }

            Shelf selectedShelf = shelves[cmbShelf.SelectedIndex];
            Category selectedCategory = selectedShelf.Categories[cmbCategory.SelectedIndex];

            bool removed = selectedCategory.Products.Remove(productName);

            if (removed)
            {
                txtProductName.Clear();
                DisplaySelectedShelf();

                MessageBox.Show("Product removed successfully.");
            }
            else
            {
                MessageBox.Show("Product not found in this category.");
            }
        }

        private void DisplaySelectedShelf()
        {
            if (cmbShelf.SelectedIndex < 0)
            {
                return;
            }

            Shelf selectedShelf = shelves[cmbShelf.SelectedIndex];

            StringBuilder text = new StringBuilder();

            text.AppendLine("=============== SMARTKEEPER SHELF LAYOUT ===============");
            text.AppendLine();
            text.AppendLine(selectedShelf.ShelfName);
            text.AppendLine();

            foreach (Category category in selectedShelf.Categories)
            {
                text.Append($"[ {category.CategoryName} ]".PadRight(25));
            }

            text.AppendLine();
            text.AppendLine(new string('-', 75));

            int maxProducts = GetMaxProductCount(selectedShelf);

            for (int i = 0; i < maxProducts; i++)
            {
                foreach (Category category in selectedShelf.Categories)
                {
                    if (i < category.Products.Count)
                    {
                        text.Append(category.Products[i].PadRight(25));
                    }
                    else
                    {
                        text.Append("".PadRight(25));
                    }
                }

                text.AppendLine();
            }

            text.AppendLine();
            text.AppendLine("=========================================================");
            
            text.AppendLine("Select a shelf and category. Type a product name to add or remove.");

            rtbShelfLayout.Text = text.ToString();
        }

        private int GetMaxProductCount(Shelf shelf)
        {
            int max = 0;

            foreach (Category category in shelf.Categories)
            {
                if (category.Products.Count > max)
                {
                    max = category.Products.Count;
                }
            }

            return max;
        }

        private void ShelfLayout_Load(object sender, EventArgs e)
        {

        }
    }
}