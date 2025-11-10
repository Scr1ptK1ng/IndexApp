using System;
using System.Windows.Forms;
using IndexApp.Data;
using IndexApp.Models;
using Microsoft.EntityFrameworkCore;

namespace IndexApp
{
    public partial class MainForm : Form
    {
        private ApplicationDbContext _context;
        private DataGridView dataGridView;
        private Button addButton;
        private Button editButton;
        private Button deleteButton;
    private Button addToCartButton;
    private Button viewCartButton;
        
        public MainForm()
        {
            InitializeComponent();
            _context = new ApplicationDbContext();
            LoadProducts();
        }

        private void InitializeComponent()
        {
            this.Text = "Online Market";
            this.Size = new System.Drawing.Size(800, 600);

            // Initialize DataGridView (user-friendly columns)
            dataGridView = new DataGridView();
            dataGridView.Dock = DockStyle.Top;
            dataGridView.Height = 420;
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView.MultiSelect = false;
            dataGridView.ReadOnly = true;
            dataGridView.AutoGenerateColumns = false;
            dataGridView.AllowUserToAddRows = false;
            dataGridView.AllowUserToDeleteRows = false;

            // Define columns we want to show (hide internal Id)
            var colName = new DataGridViewTextBoxColumn()
            {
                HeaderText = "Name",
                DataPropertyName = "Name",
                FillWeight = 40
            };

            var colPrice = new DataGridViewTextBoxColumn()
            {
                HeaderText = "Price",
                DataPropertyName = "Price",
                DefaultCellStyle = { Format = "C" },
                FillWeight = 20
            };

            var colQty = new DataGridViewTextBoxColumn()
            {
                HeaderText = "Stock",
                DataPropertyName = "StockQuantity",
                FillWeight = 15
            };

            var colDesc = new DataGridViewTextBoxColumn()
            {
                HeaderText = "Description",
                DataPropertyName = "Description",
                FillWeight = 55,
                DefaultCellStyle = { WrapMode = DataGridViewTriState.True }
            };

            dataGridView.Columns.AddRange(new DataGridViewColumn[] { colName, colPrice, colQty, colDesc });
            dataGridView.RowTemplate.Height = 40;

            this.Controls.Add(dataGridView);

            // Create buttons panel
            Panel buttonPanel = new Panel();
            buttonPanel.Dock = DockStyle.Bottom;
            buttonPanel.Height = 50;
            this.Controls.Add(buttonPanel);

            // Initialize Buttons
            addButton = new Button();
            addButton.Text = "Add Product";
            addButton.Location = new System.Drawing.Point(10, 10);
            addButton.Click += AddButton_Click;
            buttonPanel.Controls.Add(addButton);

            editButton = new Button();
            editButton.Text = "Edit Product";
            editButton.Location = new System.Drawing.Point(120, 10);
            editButton.Click += EditButton_Click;
            buttonPanel.Controls.Add(editButton);

            deleteButton = new Button();
            deleteButton.Text = "Delete Product";
            deleteButton.Location = new System.Drawing.Point(230, 10);
            deleteButton.Click += DeleteButton_Click;
            buttonPanel.Controls.Add(deleteButton);

            addToCartButton = new Button();
            addToCartButton.Text = "Add to Cart";
            addToCartButton.Location = new System.Drawing.Point(340, 10);
            addToCartButton.Click += AddToCartButton_Click;
            buttonPanel.Controls.Add(addToCartButton);

            viewCartButton = new Button();
            viewCartButton.Text = "View Cart";
            viewCartButton.Location = new System.Drawing.Point(450, 10);
            viewCartButton.Click += ViewCartButton_Click;
            buttonPanel.Controls.Add(viewCartButton);
        }

        private void LoadProducts()
        {
            // Load products from DB and bind to the grid. We only show friendly columns defined above.
            var products = _context.Products.AsNoTracking().ToList();
            dataGridView.DataSource = products;
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            using (var form = new ProductForm(_context))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadProducts();
                }
            }
        }

        private void EditButton_Click(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count > 0)
            {
                var product = (Product)dataGridView.SelectedRows[0].DataBoundItem;
                using (var form = new ProductForm(_context, product))
                {
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        LoadProducts();
                    }
                }
            }
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count > 0)
            {
                var product = (Product)dataGridView.SelectedRows[0].DataBoundItem;
                if (MessageBox.Show($"Are you sure you want to delete {product.Name}?", 
                    "Confirm Delete", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    _context.Products.Remove(product);
                    _context.SaveChanges();
                    LoadProducts();
                }
            }
        }

        private void AddToCartButton_Click(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count > 0)
            {
                var product = (Product)dataGridView.SelectedRows[0].DataBoundItem;
                // Add single item by default
                Services.CartService.Add(product, 1);
                MessageBox.Show($"Added {product.Name} to cart");
            }
        }

        private void ViewCartButton_Click(object sender, EventArgs e)
        {
            using (var form = new CartForm(_context))
            {
                form.ShowDialog();
                LoadProducts();
            }
        }
    }
}