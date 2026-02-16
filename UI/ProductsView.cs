using Business.Services;
using Data.Context;
using Data.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Design;
using System.Text;
using System.Windows.Forms;

namespace UI
{
    public partial class ProductsView : UserControl
    {
        private readonly AppDbContext _context;
        private readonly ProductService _productService;
        private readonly List<Product> _products = new List<Product>();
        private readonly Panel _homePanel;
        private int currentOffset = 0;
        private int pageSize = 10;
        public ProductsView(AppDbContext context, Panel homePanel)
        {
            InitializeComponent();

            _context = context;
            _homePanel = homePanel;
            _productService = new ProductService(_context, true);
        }

        public ProductsView(AppDbContext context, Panel homePanel, List<Product> products) : this(context, homePanel)
        {
            _products = new List<Product>(products);
        }


        private void button1_Click(object sender, EventArgs e)
        {
            if(currentOffset - pageSize < 0)
            {
                // disable previous button
                button1.Enabled = false;
                return;
            }

            // view previous 10
            var products = _products.Count > 0 ?
                _productService.GetNextNProducts(_products, pageSize, currentOffset - pageSize):
                _productService.GetNextNProducts(pageSize, currentOffset - pageSize);

            if (products.Count() > 0)
            {

                currentOffset -= pageSize;
                // enable next button
                button2.Enabled = true;

                flowLayoutPanel1.Controls.Clear();
                foreach (var product in products)
                {
                    var productCard = new ProductCardView(_context, this, _homePanel);
                    productCard.SetProductData(product.ProductId, product.ProductImage, product.Name, product.Price, product.StockQuantity);
                    flowLayoutPanel1.Controls.Add(productCard);
                }
            }
            else
            {
                // disable previous button
                button1.Enabled = false;
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            // view next 10
            var products = _products.Count > 0 ?
                _productService.GetNextNProducts(_products, pageSize, currentOffset + pageSize) :
                _productService.GetNextNProducts(pageSize, currentOffset + pageSize);

            if (products.Count() > 0)
            {

                currentOffset += pageSize;
                // enable previous button
                button1.Enabled = true;

                flowLayoutPanel1.Controls.Clear();
                foreach (var product in products)
                {
                    var productCard = new ProductCardView(_context, this, _homePanel);
                    productCard.SetProductData(product.ProductId, product.ProductImage, product.Name, product.Price, product.StockQuantity);
                    flowLayoutPanel1.Controls.Add(productCard);
                }
            }
            else
            {
                // disable next button
                button2.Enabled = false;
            }
        }

        private void ProductsView_Load(object sender, EventArgs e)
        {
            // page size combo box
            pageSizeComboBox.Items.AddRange(new object[] { 10, 20, 50, 100 });            
            pageSizeComboBox.SelectedItem = pageSize;

            // get first 10 products
            var products = _products.Count > 0 ?
                            _productService.GetNextNProducts(_products, pageSize, 0) :
                            _productService.GetNextNProducts(pageSize, 0);

            foreach (var product in products)
            {
                var productCard = new ProductCardView(_context, this, _homePanel);
                productCard.SetProductData(product.ProductId, product.ProductImage, product.Name, product.Price, product.StockQuantity);
                flowLayoutPanel1.Controls.Add(productCard);
            }

            // disable previous button
            button1.Enabled = false;
            // enable next button if more than 10 products
            button2.Enabled = products.Count() >= pageSize;
        }

        private void pageSizeComboBox_SelectedValueChanged(object sender, EventArgs e)
        {
            if (pageSize == (int)(pageSizeComboBox?.SelectedItem ?? 10))
                return;

            pageSize = (int)(pageSizeComboBox?.SelectedItem ?? 10);
            currentOffset = 0;

            // update the product view
            var products = _products.Count > 0 ?
                            _productService.GetNextNProducts(_products, pageSize, currentOffset) :
                            _productService.GetNextNProducts(pageSize, currentOffset);
            // enable/disable buttons based on current offset and product count
            button1.Enabled = currentOffset > 0;
            button2.Enabled = products.Count() >= pageSize;

            if (products.Count() == 0)
                return;

            flowLayoutPanel1.Controls.Clear();
            foreach (var product in products)
            {
                var productCard = new ProductCardView(_context, this, _homePanel);
                productCard.SetProductData(product.ProductId, product.ProductImage, product.Name, product.Price, product.StockQuantity);
                flowLayoutPanel1.Controls.Add(productCard);
            }


        }
    }
}
