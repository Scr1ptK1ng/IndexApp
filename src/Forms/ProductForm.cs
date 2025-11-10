using System;
using System.Windows.Forms;
using IndexApp.Models;
using IndexApp.Data;

namespace IndexApp
{
    public class ProductForm : Form
    {
        private TextBox nameTextBox;
        private TextBox priceTextBox;
        private TextBox descriptionTextBox;
        private TextBox quantityTextBox;
        private Button saveButton;
        private Button cancelButton;
        private ApplicationDbContext _context;
        private Product _product;

        public ProductForm(ApplicationDbContext context, Product product = null)
        {
            _context = context;
            _product = product;
            InitializeComponent();
            if (product != null)
            {
                // Режим редактирования
                nameTextBox.Text = product.Name;
                priceTextBox.Text = product.Price.ToString();
                descriptionTextBox.Text = product.Description;
                quantityTextBox.Text = product.StockQuantity.ToString();
                Text = "Edit Product";
            }
            else
            {
                Text = "Add Product";
            }
        }

        private void InitializeComponent()
        {
            this.Size = new System.Drawing.Size(400, 300);
            this.StartPosition = FormStartPosition.CenterParent;

            // Name
            Label nameLabel = new Label();
            nameLabel.Text = "Name:";
            nameLabel.Location = new System.Drawing.Point(10, 10);
            nameLabel.AutoSize = true;

            nameTextBox = new TextBox();
            nameTextBox.Location = new System.Drawing.Point(10, 30);
            nameTextBox.Size = new System.Drawing.Size(360, 20);

            // Price
            Label priceLabel = new Label();
            priceLabel.Text = "Price:";
            priceLabel.Location = new System.Drawing.Point(10, 60);
            priceLabel.AutoSize = true;

            priceTextBox = new TextBox();
            priceTextBox.Location = new System.Drawing.Point(10, 80);
            priceTextBox.Size = new System.Drawing.Size(360, 20);

            // Description
            Label descriptionLabel = new Label();
            descriptionLabel.Text = "Description:";
            descriptionLabel.Location = new System.Drawing.Point(10, 110);
            descriptionLabel.AutoSize = true;

            descriptionTextBox = new TextBox();
            descriptionTextBox.Location = new System.Drawing.Point(10, 130);
            descriptionTextBox.Size = new System.Drawing.Size(360, 20);
            descriptionTextBox.Multiline = true;
            descriptionTextBox.Height = 60;

            // Quantity
            Label quantityLabel = new Label();
            quantityLabel.Text = "Quantity:";
            quantityLabel.Location = new System.Drawing.Point(10, 200);
            quantityLabel.AutoSize = true;

            quantityTextBox = new TextBox();
            quantityTextBox.Location = new System.Drawing.Point(10, 220);
            quantityTextBox.Size = new System.Drawing.Size(360, 20);

            // Buttons
            saveButton = new Button();
            saveButton.Text = "Save";
            saveButton.DialogResult = DialogResult.OK;
            saveButton.Location = new System.Drawing.Point(200, 250);
            saveButton.Click += SaveButton_Click;

            cancelButton = new Button();
            cancelButton.Text = "Cancel";
            cancelButton.DialogResult = DialogResult.Cancel;
            cancelButton.Location = new System.Drawing.Point(290, 250);

            // Add controls to form
            this.Controls.AddRange(new Control[] {
                nameLabel, nameTextBox,
                priceLabel, priceTextBox,
                descriptionLabel, descriptionTextBox,
                quantityLabel, quantityTextBox,
                saveButton, cancelButton
            });
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(nameTextBox.Text))
            {
                MessageBox.Show("Please enter a name for the product.");
                return;
            }

            if (!decimal.TryParse(priceTextBox.Text, out decimal price))
            {
                MessageBox.Show("Please enter a valid price.");
                return;
            }

            if (!int.TryParse(quantityTextBox.Text, out int quantity))
            {
                MessageBox.Show("Please enter a valid quantity.");
                return;
            }

            if (_product == null)
                _product = new Product();

            _product.Name = nameTextBox.Text;
            _product.Price = price;
            _product.Description = descriptionTextBox.Text;
            _product.StockQuantity = quantity;

            if (_product.Id == 0)
                _context.Products.Add(_product);

            _context.SaveChanges();
        }
    }
}