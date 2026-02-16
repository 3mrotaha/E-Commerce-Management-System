using Data.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace UI
{
    public partial class ProductInSearchCard : UserControl
    {
        private readonly Product _product;
        private readonly Action<Product> _onUserClick;
        public ProductInSearchCard(Product product, Action<Product> onUserClick)
        {
            _product = product;
            _onUserClick += onUserClick;

            InitializeComponent();
        }

        private void ProductInSearchCard_Load(object sender, EventArgs e)
        {
            // forward events to all childs
            foreach(Control control in this.Controls)
            {
                control.Click += (s, args) => ProductInSearchCard_Click(s, args);
                control.MouseEnter += (s, args) => ProductInSearchCard_MouseEnter(s, args);
                control.MouseLeave += (s, args) => ProductInSearchCard_MouseLeave(s, args);
            }
            // view product details
            if (_product.ProductImage != null)
            {
                using (var ms = new System.IO.MemoryStream(_product.ProductImage))
                {
                    imageBox.Image = Image.FromStream(ms);
                }
            }
            nameLbl.Text = _product.Name;
            priceLbl.Text = $"${_product.Price:F2}";
            if (_product.StockQuantity > 0)
            {
                inStockLbl.Text = "In Stock";
                inStockLbl.ForeColor = Color.Green;
            }
            else
            {
                inStockLbl.Text = "Out of Stock";
                inStockLbl.ForeColor = Color.Red;
            }
        }

        private void ProductInSearchCard_MouseEnter(object sender, EventArgs e)
        {
            this.BackColor = Color.LightGray;
            inStockLbl.BackColor = Color.LightGray;
            nameLbl.BackColor = Color.LightGray;
            priceLbl.BackColor = Color.LightGray;
            panel1.BackColor = Color.LightGray;
        }

        private void ProductInSearchCard_MouseLeave(object sender, EventArgs e)
        {
            this.BackColor = SystemColors.Control;
            inStockLbl.BackColor = SystemColors.Control;
            nameLbl.BackColor = SystemColors.Control;
            priceLbl.BackColor = SystemColors.Control;
            panel1.BackColor = SystemColors.Control;
        }

        private void ProductInSearchCard_Click(object sender, EventArgs e)
        {
            _onUserClick.Invoke(_product);
        }
    }
}
