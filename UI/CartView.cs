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
using System.Text;
using System.Windows.Forms;

namespace UI
{
    public partial class CartView : UserControl
    {
        private readonly AppDbContext _context;
        private readonly CartService _cartService;
        private readonly CartItemRepository _cartItemRepository;
        private readonly OrderService _orderService;
        private readonly CartRepository _cartRepository;
        private readonly CustomerRepository _customerRepository;

        private List<CartItem>? cartItems = new List<CartItem>();

        private bool saveAsYourAddress = false;
        private decimal cartTotalsCalculated = 0;
        private decimal subtotalCost = 0;
        private decimal shippingFee = 0;

        private Address shippingAddress = new Address();

        private Panel HomePanel;
        public CartView(AppDbContext context, Panel homePanel)
        {
            InitializeComponent();

            HomePanel = homePanel;

            _context = context;

            _cartRepository = new CartRepository(
                _context,
                AppDbContext.AppContextLoggerFactory.CreateLogger<CartRepository>()
            );

            _cartItemRepository = new CartItemRepository(
                _context,
                AppDbContext.AppContextLoggerFactory.CreateLogger<CartItemRepository>()
            );

            _customerRepository = new CustomerRepository(
                _context,
                AppDbContext.AppContextLoggerFactory.CreateLogger<CustomerRepository>()
            );

            _cartService = new CartService(_context, true);

            _orderService = new OrderService(_context, true);
        }


        private void CartView_Load(object sender, EventArgs e)
        {
            if (LoginClientDetails.LoginCustomerId == 0)
            {
                MessageBox.Show("Please log in to view your cart.", "Not Logged In", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // get the cart id
            int cartId = _cartService.GetActiveCartId(LoginClientDetails.LoginCustomerId);
            if (cartId != 0)
            { // there's an active cart with active items
                // load cart items
                cartItems = _cartItemRepository.GetCartItems(cartId);
                if (cartItems != null && cartItems.Count > 0)
                {
                    // create cart items cards
                    cartItemsPanel.Controls.Clear();

                    foreach (var item in cartItems)
                    {
                        CartItemCard cartItemCard = new CartItemCard(_context);
                        cartItemCard.setCartItemData(item);
                        cartItemCard.Width = cartItemsPanel.ClientSize.Width - cartItemCard.Margin.Horizontal;
                        cartItemsPanel.Controls.Add(cartItemCard);
                    }

                    // calculate cart totals
                    subtotalCost = cartItems.Sum(ci => ci.Product != null ? ci.Product.Price * ci.Quantity : 0);

                    decimal shippingCost = 0;
                    var customer = _customerRepository.Get(LoginClientDetails.LoginCustomerId);
                    if (customer != null && customer.UserAddress?.State != null && customer.UserAddress?.City != null)
                    {
                        shippingAddressLbl.Text = customer.UserAddress.ToString();
                        shippingAddress = customer.UserAddress;
                        shippingCost = _orderService.CalculateShippingCost(customer.UserAddress);
                    }

                    cartTotalsCalculated = subtotalCost + shippingCost;

                    cartSubtotalValueLbl.Text = $"${Math.Round(subtotalCost, 2)}";
                    if (customer?.IsVip == true)
                    {
                        cartShippingValueLbl.Text = "$0.00 \n(VIP Free Shipping)";
                        calcShippingLnkdLbl.Visible = false;
                    }
                    else
                    {
                        cartShippingValueLbl.Text = $"${Math.Round(shippingCost, 2)}";
                        shippingFee = shippingCost;
                    }
                    cartTotalValueLbl.Text = $"${Math.Round(cartTotalsCalculated, 2)}";
                }

            }
        }

        private void calcShippingLnkdLbl_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // view the panel
            AddressEntryPanel.Visible = true;

            // load states to states combo box
            statesComboBox.Items.Clear();
            var states = _orderService.GetAllStates();
            statesComboBox.Items.AddRange(states.ToArray());
        }

        private void saveAsYourAddressChkBox_CheckedChanged(object sender, EventArgs e)
        {
            saveAsYourAddress = saveAsYourAddressChkBox.Checked;
        }

        private void saveAddressBtn_Click(object sender, EventArgs e)
        {
            Address address = new Address
            {
                Street = streetTextBox.Text,
                City = cityTextBox.Text,
                State = statesComboBox.SelectedItem?.ToString(),
                ZipCode = zipCodeTextBox.Text
            };

            if (saveAsYourAddress)
            {
                var customer = _customerRepository.Get(LoginClientDetails.LoginCustomerId);
                // save as customer's address
                if (customer != null)
                {
                    customer.UserAddress = address;
                    _customerRepository.Update(customer);
                }
            }

            // calculate shipping cost
            shippingFee = _orderService.CalculateShippingCost(address);
            if (shippingFee > 0)
            {
                cartShippingValueLbl.Text = $"${Math.Round(shippingFee, 2)}";
            }

            cartTotalsCalculated = shippingFee + subtotalCost;
            cartTotalValueLbl.Text = $"${Math.Round(cartTotalsCalculated, 2)}";
            shippingAddressLbl.Text = address.ToString();
            shippingAddress = address;
        }

        private void updateCartBtn_Click(object sender, EventArgs e)
        {
            // remove items of quantity 0
            var itemsToDelete = cartItems?.Where(i => i.Quantity == 0).ToList();

            foreach (var item in itemsToDelete ?? new List<CartItem>())
            {
                _cartService.DeleteCartItem(item.CartId, item.Id);
                cartItems?.Remove(item);
            }

            // refresh the items panel
            cartItemsPanel.Controls.Clear();

            if (cartItems == null || cartItems.Count == 0)
            {
                shippingFee = 0;
                shippingAddressLbl.Text = "No address";
                cartTotalValueLbl.Text = "0.0000";
                cartSubtotalValueLbl.Text = "0.0000";
                cartShippingValueLbl.Text = "0.0000";
                // mark the cart as deleted
                _cartRepository.Delete(_cartService.GetActiveCartId(LoginClientDetails.LoginCustomerId));

                return;
            }

            foreach (var item in cartItems ?? new List<CartItem>())
            {
                _cartService.UpdateCartItemQuantity(item.CartId, item.Id, item.Quantity);
                var itemCard = new CartItemCard(_context);
                itemCard.setCartItemData(item);
                itemCard.Width = cartItemsPanel.ClientSize.Width - itemCard.Margin.Horizontal;
                cartItemsPanel.Controls.Add(itemCard);
            }

            // recalculate totals            
            subtotalCost = cartItems?.Sum(ci => ci.Product != null ? ci.Product.Price * ci.Quantity : 0) ?? 0;
            cartTotalsCalculated = shippingFee + subtotalCost;
            cartTotalValueLbl.Text = $"${Math.Round(cartTotalsCalculated, 2)}";
            cartSubtotalValueLbl.Text = $"${Math.Round(subtotalCost, 2)}";
        }

        private void emptyCartBtn_Click(object sender, EventArgs e)
        {
            cartItemsPanel.Controls.Clear();

            shippingFee = 0;
            shippingAddressLbl.Text = "No address";
            cartTotalValueLbl.Text = "0.0000";
            cartSubtotalValueLbl.Text = "0.0000";
            cartShippingValueLbl.Text = "0.0000";

            // mark the cart as deleted
            _cartRepository.Delete(_cartService.GetActiveCartId(LoginClientDetails.LoginCustomerId));
        }

        private void cartItemsPanel_SizeChanged(object sender, EventArgs e)
        {
            foreach (Control c in cartItemsPanel.Controls)
            {
                c.Width = cartItemsPanel.ClientSize.Width - c.Margin.Horizontal;
            }
        }

        private void checkoutBtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(shippingAddress.State))
            {
                MessageBox.Show("Please provide a shipping address before proceeding to checkout.", "No Shipping Address", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // go to checkout view
            HomePanel.Controls.Clear();            
            var checkoutView = new CheckoutPageView(_context, shippingFee, subtotalCost, shippingAddress, this);
            checkoutView.NavigationRequested += ReloadCartView;
            HomePanel.Controls.Add(checkoutView);

        }

        private void ReloadCartView(UserControl control)
        {
            HomePanel.Controls.Clear();
            //load a new instance of cart view
            CartView newCartView = new CartView(_context, HomePanel);
            HomePanel.Controls.Add(newCartView);
            // dispose the old control
            this.Dispose();
        }
    }
}
