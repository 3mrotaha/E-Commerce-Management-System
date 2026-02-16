using Data.Context;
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
    internal enum HomeViewScreens
    {
        NO_Screen,
        Products_Screen,
        Categories_Screen,
        Orders_Screen,
        Cart_Screen,
        Account_Screen
    }
    public partial class HomeView : UserControl
    {
        private readonly AppDbContext _context;
        private readonly List<Product> _products = new List<Product>();
        public HomeView(AppDbContext context)
        {
            _context = context;
            InitializeComponent();
        }

        private HomeViewScreens currentScreen = HomeViewScreens.Products_Screen;

        private void HoverCurrentScreenBtn(HomeViewScreens screen)
        {
            switch (screen)
            {
                case HomeViewScreens.Products_Screen:
                    productsBtn.BackColor = Color.LightGray;
                    categoriesBtn.BackColor = Color.White;
                    ordersBtn.BackColor = Color.White;
                    cartBtn.BackColor = Color.White;
                    accountBtn.BackColor = Color.White;
                    break;
                case HomeViewScreens.Categories_Screen:
                    productsBtn.BackColor = Color.White;
                    categoriesBtn.BackColor = Color.LightGray;
                    ordersBtn.BackColor = Color.White;
                    cartBtn.BackColor = Color.White;
                    accountBtn.BackColor = Color.White;
                    break;
                case HomeViewScreens.Orders_Screen:
                    productsBtn.BackColor = Color.White;
                    categoriesBtn.BackColor = Color.White;
                    ordersBtn.BackColor = Color.LightGray;
                    cartBtn.BackColor = Color.White;
                    accountBtn.BackColor = Color.White;
                    break;
                case HomeViewScreens.Cart_Screen:
                    productsBtn.BackColor = Color.White;
                    categoriesBtn.BackColor = Color.White;
                    ordersBtn.BackColor = Color.White;
                    cartBtn.BackColor = Color.LightGray;
                    accountBtn.BackColor = Color.White;
                    break;
                case HomeViewScreens.Account_Screen:
                    productsBtn.BackColor = Color.White;
                    categoriesBtn.BackColor = Color.White;
                    ordersBtn.BackColor = Color.White;
                    cartBtn.BackColor = Color.White;
                    accountBtn.BackColor = Color.LightGray;
                    break;
                default:
                    break;
            }
        }


        private void homeViewPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void HomeView_Load(object sender, EventArgs e)
        {
            productsSearchTxtBox.LostFocus += productsSearchTxtBox_Leave;

            // first view products view
            currentScreen = HomeViewScreens.Products_Screen;
            homeViewPanel.Controls.Clear();
            var productsView = new ProductsView(_context, homeViewPanel);
            productsView.Dock = DockStyle.Fill;
            homeViewPanel.Controls.Add(productsView);
        }

        private void ProductsSearchTxtBox_LostFocus(object? sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void productsBtn_Click(object sender, EventArgs e)
        {
            if (currentScreen != HomeViewScreens.Products_Screen)
            {
                currentScreen = HomeViewScreens.Products_Screen;
                homeViewPanel.Controls.Clear();
                var productsView = new ProductsView(_context, homeViewPanel);
                productsView.Dock = DockStyle.Fill;
                homeViewPanel.Controls.Add(productsView);

                // hover effect for the button
                HoverCurrentScreenBtn(currentScreen);
            }
        }

        private void cartBtn_Click(object sender, EventArgs e)
        {
            if (currentScreen != HomeViewScreens.Cart_Screen)
            {
                currentScreen = HomeViewScreens.Cart_Screen;
                homeViewPanel.Controls.Clear();
                var cartView = new CartView(_context, homeViewPanel);
                cartView.Dock = DockStyle.Fill;
                homeViewPanel.Controls.Add(cartView);

                // hover effect
                HoverCurrentScreenBtn(currentScreen);
            }
        }

        private void ordersBtn_Click(object sender, EventArgs e)
        {
            if (currentScreen != HomeViewScreens.Orders_Screen)
            {
                currentScreen = HomeViewScreens.Orders_Screen;

                // load the orders view
                homeViewPanel.Controls.Clear();
                var ordersView = new OrdersView(_context, homeViewPanel);
                ordersView.Dock = DockStyle.Fill;
                homeViewPanel.Controls.Add(ordersView);

                HoverCurrentScreenBtn(currentScreen);
            }
        }

        private void accountBtn_Click(object sender, EventArgs e)
        {
            if (currentScreen != HomeViewScreens.Account_Screen)
            {
                currentScreen = HomeViewScreens.Account_Screen;

                // load the orders view
                homeViewPanel.Controls.Clear();
                var accountView = new ProfileUserControl(_context, LoginClientDetails.LoginCustomerId);
                accountView.Dock = DockStyle.Fill;
                homeViewPanel.Controls.Add(accountView);

                HoverCurrentScreenBtn(currentScreen);
            }
        }

        void reloadProductsView(UserControl control)
        {
            homeViewPanel.Controls.Clear();
            control.Dock = DockStyle.Fill;
            homeViewPanel.Controls.Add(control);
        }

        private void LoadProductPageOnSearchCardClick(Product product)
        {
            // clear the search result panel
            productsSearchFlowPanel.Controls.Clear();
            // clear the search text box
            productsSearchTxtBox.Text = string.Empty;

            ProductsView pv = new ProductsView(_context, homeViewPanel);
            // load product details page
            homeViewPanel.Controls.Clear();
            ProductPageView productPage = new ProductPageView(_context, product.ProductId, pv, homeViewPanel);
            productPage.NavigationRequested += reloadProductsView;
            homeViewPanel.Controls.Add(productPage);

            // current screen none
            currentScreen = HomeViewScreens.NO_Screen;
        }

        private void productsSearchTxtBox_TextChanged(object sender, EventArgs e)
        {
            if (productsSearchTxtBox.Text.Length >= 2)
            {
                _products.Clear();
                // load products that match the search text
                _products.AddRange(_context.Products
                    .Where(p => p.Name.Contains(productsSearchTxtBox.Text))
                    .ToList());
                // load cards
                productsSearchFlowPanel.Controls.Clear();
                if (_products.Count == 0)
                {
                    Label noResultsLbl = new Label()
                    {
                        Text = "No products found.",
                        AutoSize = true,
                        Font = new Font("Arial", 12, FontStyle.Bold),
                        ForeColor = Color.Red,
                        Margin = new Padding(10)
                    };
                    productsSearchFlowPanel.Controls.Add(noResultsLbl);
                    return;
                }

                foreach (var p in _products)
                {
                    ProductInSearchCard pc = new ProductInSearchCard(p, LoadProductPageOnSearchCardClick);                    
                    productsSearchFlowPanel.Controls.Add(pc);
                }
            }
        }

        private void productsSearchTxtBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(e.KeyChar == (char)Keys.Enter)
            {
                // do nothing if no products found & ding sound
                if (_products.Count == 0)
                {
                    return;
                }

                // prevent the ding sound on enter key press
                e.Handled = true;
                // load the products page filtered.
                homeViewPanel.Controls.Clear();
                var productsView = new ProductsView(_context, homeViewPanel, _products);
                _products.Clear();
                homeViewPanel.Controls.Add(productsView);
            }
        }

        private void productsSearchTxtBox_Leave(object sender, EventArgs e)
        {
            // clear the search box and results when it loses focus
            productsSearchFlowPanel.Controls.Clear();
        }
    }
}
