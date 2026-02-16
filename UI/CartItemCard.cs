using Business.Services;
using Data.Context;
using Data.Entities;
using Data.Migrations;
using Data.Repositories;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;

namespace UI
{
    public partial class CartItemCard : UserControl
    {
        private readonly AppDbContext _context;
        private readonly ProductService _productService;
        private readonly ProductRepository _productRepository;
        private CartItem? _cartItem = null;
        private Product? _product = null;
        public CartItemCard(AppDbContext context)
        {
            InitializeComponent();

            _context = context;

            _productService = new ProductService(_context, true);

            _productRepository = new ProductRepository(
                _context,
                AppDbContext.AppContextLoggerFactory.CreateLogger<ProductRepository>()
            );
        }

        public void setCartItemData(CartItem cartItem)
        {
            _cartItem = cartItem;
        }

        private void CartItemCard_Load(object sender, EventArgs e)
        {
            if(_cartItem == null)
            {
                MessageBox.Show("Cart item data is not set.");
                return;
            }

            _product = _productRepository.Get(_cartItem.ProductId);

            if (_product != null)
            {
                cartItemPrdName.Text = _product.Name;
                cartItemPrdUnitPrice.Text = $"${Math.Round(_product.Price, 2)}";
                cartItemPrdCountLbl.Text = _cartItem.Quantity.ToString();
                cartItemSubtotalPrice.Text = $"${Math.Round(_product.Price * _cartItem.Quantity, 2)}";

                // image
                if (_product.ProductImage != null)
                {
                    using (var ms = new System.IO.MemoryStream(_product.ProductImage))
                    {
                        cartItemPrdImage.Image = Image.FromStream(ms);
                    }
                }
            }
            else
            {
                MessageBox.Show("Product data not found for the cart item.");
            }
        }

        private void cartItemPrdIncrement_Click(object sender, EventArgs e)
        {
            _cartItem?.Quantity += 1;

            // update quantity label
            cartItemPrdCountLbl.Text = _cartItem?.Quantity.ToString();

            // update subtotal price
            cartItemSubtotalPrice.Text = $"${Math.Round((_product?.Price * _cartItem?.Quantity) ?? 0, 2)}";
        }

        private void cartItemPrdDecrement_Click(object sender, EventArgs e)
        {
            if (_cartItem?.Quantity <= 0)
                return;

            _cartItem?.Quantity -= 1;

            // update quantity label
            cartItemPrdCountLbl.Text = _cartItem?.Quantity.ToString();

            // update subtotal price
            cartItemSubtotalPrice.Text = $"${Math.Round((_product?.Price * _cartItem?.Quantity) ?? 0, 2)}";
        }
    }
}
