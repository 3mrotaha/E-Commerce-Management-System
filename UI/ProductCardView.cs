using Business.Services;
using Data.Context;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace UI
{
    public partial class ProductCardView : UserControl
    {
        private readonly AppDbContext _context;
        private readonly CartService _cartService;
        private readonly UserControl _pageToReturnTo;
        private readonly Panel _homePanel;

        public ProductCardView(AppDbContext context, UserControl pageToReturnTo, Panel homePanel)
        {
            InitializeComponent();

            _homePanel = homePanel;
            _pageToReturnTo = pageToReturnTo;
            _context = context;
            _cartService = new CartService(_context, true);
            Product_Name = string.Empty;
        }

        private byte[]? Product_Image { get; set; }
        private string Product_Name { get; set; }
        private decimal Product_Price { get; set; }
        private uint Product_Stock { get; set; }
        private int Product_Id { get; set; }
        private uint User_Quantity { get; set; } = 1; // min quantity is 1

        public void SetProductData(int id, byte[]? image, string name, decimal price, uint stock)
        {
            Product_Image = image;
            Product_Id = id;
            Product_Name = name;
            Product_Price = price;
            Product_Stock = stock;

            label1.Text = name;
            label2.Text = $"${Math.Round(price, 2)}";

            if (image != null)
            {
                using (var ms = new System.IO.MemoryStream(image))
                {
                    pictureBox1.Image = Image.FromStream(ms);
                }
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            User_Quantity = (uint)numericUpDown1.Value;
        }

        private void prdCardAddToCartBtn_Click(object sender, EventArgs e)
        {
            if (LoginClientDetails.LoginCustomerId == 0)
            {
                MessageBox.Show("Please log in to add items to your cart.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (User_Quantity > Product_Stock)
            {
                MessageBox.Show("Requested quantity exceeds available stock.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            CartItemRequest cartItemReq = new CartItemRequest
            {
                CustomerId = LoginClientDetails.LoginCustomerId,
                ProductId = Product_Id,
                Quantity = User_Quantity
            };

            // nothing for now
            _cartService.AddCartItem(cartItemReq);
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            User_Quantity = (uint)numericUpDown1.Value;
        }

        private void ReloadView(UserControl control)
        {
            if (control != null)
            {
                _homePanel.Controls.Clear();
                control.Dock = DockStyle.Fill;
                // load a new instance of cart view
                _homePanel.Controls.Add(control);
            }
        }

        private void prdNameLbl_Click(object sender, EventArgs e)
        {
            // go to product page view
            if (_context != null)
            {
                ProductPageView productPageView;                
                productPageView = new ProductPageView(_context, Product_Id, _pageToReturnTo, _homePanel);
                productPageView.NavigationRequested += ReloadView;
                _homePanel.Controls.Clear();
                _homePanel.Controls.Add(productPageView);
            }
        }

        private void prdNameLbl_MouseEnter(object sender, EventArgs e)
        {
            // underline 
            label1.Font = new Font(label1.Font, FontStyle.Underline | FontStyle.Bold);
        }

        private void prdNameLbl_MouseLeave(object sender, EventArgs e)
        {
            // remove underline
            label1.Font = new Font(label1.Font, FontStyle.Bold);
        }
    }
}
