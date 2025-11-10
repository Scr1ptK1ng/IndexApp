using System;
using System.Linq;
using System.Windows.Forms;
using IndexApp.Services;
using IndexApp.Data;
using IndexApp.Models;

namespace IndexApp
{
    public class CartForm : Form
    {
        private DataGridView dgv;
        private Button checkoutButton;
        private Button removeButton;
        private ApplicationDbContext _context;

        public CartForm(ApplicationDbContext context)
        {
            _context = context;
            InitializeComponent();
            LoadCart();
        }

        private void InitializeComponent()
        {
            this.Size = new System.Drawing.Size(600, 400);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Cart";

            dgv = new DataGridView();
            dgv.Dock = DockStyle.Top;
            dgv.Height = 300;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.Controls.Add(dgv);

            removeButton = new Button();
            removeButton.Text = "Remove Selected";
            removeButton.Location = new System.Drawing.Point(10, 320);
            removeButton.Click += RemoveButton_Click;
            this.Controls.Add(removeButton);

            checkoutButton = new Button();
            checkoutButton.Text = "Checkout";
            checkoutButton.Location = new System.Drawing.Point(450, 320);
            checkoutButton.Click += CheckoutButton_Click;
            this.Controls.Add(checkoutButton);
        }

        private void LoadCart()
        {
            var items = CartService.Items.Select(i => new
            {
                Name = i.Product.Name,
                Price = i.Product.Price,
                Quantity = i.Quantity,
                Total = i.Product.Price * i.Quantity,
                ProductId = i.Product.Id
            }).ToList();

            dgv.DataSource = items;
            dgv.Columns[4].Visible = false; // hide ProductId
        }

        private void RemoveButton_Click(object sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count > 0)
            {
                var productId = (int)dgv.SelectedRows[0].Cells[4].Value;
                var product = _context.Products.Find(productId);
                if (product != null)
                {
                    CartService.Remove(product);
                    LoadCart();
                }
            }
        }

        private void CheckoutButton_Click(object sender, EventArgs e)
        {
            if (!CartService.Items.Any())
            {
                MessageBox.Show("Cart is empty");
                return;
            }

            // Simple prompt for customer name
            string name = Microsoft.VisualBasic.Interaction.InputBox("Enter customer name:", "Checkout", "Customer");
            if (string.IsNullOrWhiteSpace(name)) return;

            var order = new Order
            {
                CustomerName = name,
                CustomerAddress = "",
                CreatedAt = DateTime.UtcNow,
                Total = CartService.Total()
            };

            foreach (var it in CartService.Items)
            {
                order.Items.Add(new OrderItem
                {
                    ProductId = it.Product.Id,
                    Quantity = it.Quantity,
                    UnitPrice = it.Product.Price
                });
            }

            _context.Orders.Add(order);
            _context.SaveChanges();
            CartService.Clear();
            LoadCart();
            MessageBox.Show("Order placed. Thank you!");
        }
    }
}
