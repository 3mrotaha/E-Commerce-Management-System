using Data.Context;
using Data.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace UI
{
    public partial class OrderPageView : UserControl, INavigatable
    {
        private readonly UserControl _viewToReturn;
        private readonly Order _orderDetails;
        private readonly AppDbContext _context;
        private readonly Panel _homeViewPanel;

        public OrderPageView(Order orderDetails, UserControl viewToReturnTo)
        {
            _orderDetails = orderDetails;
            _viewToReturn = viewToReturnTo;
            InitializeComponent();
        }

        public OrderPageView(AppDbContext context, Order orderDetails, UserControl viewToReturnTo, Panel homeViewPanel)
        {
            _context = context;
            _orderDetails = orderDetails;
            _viewToReturn = viewToReturnTo;
            _homeViewPanel = homeViewPanel;
            InitializeComponent();
        }

        public event Action<UserControl>? NavigationRequested;

        private void backBtn_Click(object? sender, EventArgs e)
        {
            NavigationRequested?.Invoke(_viewToReturn);
        }

        private void productNameLbl_MouseEnter(object? sender, EventArgs e)
        {
            if (sender is Label label)
            {
                label.Font = new Font(label.Font, FontStyle.Underline | FontStyle.Bold);
                label.ForeColor = Color.Blue;
            }
        }

        private void productNameLbl_MouseLeave(object? sender, EventArgs e)
        {
            if (sender is Label label)
            {
                label.Font = new Font(label.Font, FontStyle.Bold);
                label.ForeColor = Color.Black;
            }
        }

        private void productNameLbl_Click(object? sender, EventArgs e)
        {
            if (sender is Label label && label.Tag is Product product)
            {
                if (_homeViewPanel != null && _context != null)
                {
                    var productPageView = new ProductPageView(_context, product, this, _homeViewPanel);
                    productPageView.NavigationRequested += (view) =>
                    {
                        _homeViewPanel.Controls.Clear();
                        _homeViewPanel.Controls.Add(view);
                    };
                    _homeViewPanel.Controls.Clear();
                    _homeViewPanel.Controls.Add(productPageView);
                }
            }
        }

        private void OrderPageView_Load(object sender, EventArgs e)
        {
            // Set up the back button click event
            backBtn.Click += backBtn_Click;

            // Subscribe to the NavigationRequested event
            NavigationRequested += (view) =>
            {
                if (_homeViewPanel != null)
                {
                    _homeViewPanel.Controls.Clear();
                    _homeViewPanel.Controls.Add(view);
                }
            };

            // Display order header information
            CreateOrderHeader();

            // Create order items table
            CreateOrderItemsTable();
        }

        private void CreateOrderHeader()
        {
            var headerPanel = new Panel
            {
                Location = new Point(20, 20),
                Size = new Size(1200, 150),
                BorderStyle = BorderStyle.FixedSingle
            };

            var orderIdLbl = new Label
            {
                Text = $"Order #{_orderDetails.OrderId}",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Location = new Point(10, 10),
                AutoSize = true
            };

            var orderDateLbl = new Label
            {
                Text = $"Order Date: {_orderDetails.OrderDate:MM/dd/yyyy}",
                Font = new Font("Segoe UI", 12),
                Location = new Point(10, 50),
                AutoSize = true
            };

            var orderStatusLbl = new Label
            {
                Text = $"Status: {_orderDetails.OrderStatus}",
                Font = new Font("Segoe UI", 12),
                Location = new Point(10, 80),
                AutoSize = true
            };

            decimal totalPrice = _orderDetails.OrderItems?.Sum(oi => (oi.Product?.Price * oi.Quantity) ?? 0) ?? 0;
            var orderTotalLbl = new Label
            {
                Text = $"Total: ${totalPrice:F2}",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(10, 110),
                AutoSize = true
            };

            headerPanel.Controls.Add(orderIdLbl);
            headerPanel.Controls.Add(orderDateLbl);
            headerPanel.Controls.Add(orderStatusLbl);
            headerPanel.Controls.Add(orderTotalLbl);

            Controls.Add(headerPanel);
        }

        private void CreateOrderItemsTable()
        {
            var tablePanel = new Panel
            {
                Location = new Point(20, 190),
                Size = new Size(1200, 600),
                AutoScroll = true,
                BorderStyle = BorderStyle.FixedSingle
            };

            // Header row
            var headerRow = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(1180, 40),
                BackColor = Color.LightGray
            };

            var productHeaderLbl = new Label
            {
                Text = "Product Name",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(10, 10),
                Size = new Size(600, 25)
            };

            var quantityHeaderLbl = new Label
            {
                Text = "Quantity",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(620, 10),
                Size = new Size(200, 25),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var priceHeaderLbl = new Label
            {
                Text = "Unit Price",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(830, 10),
                Size = new Size(150, 25),
                TextAlign = ContentAlignment.MiddleRight
            };

            var totalHeaderLbl = new Label
            {
                Text = "Total",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(990, 10),
                Size = new Size(150, 25),
                TextAlign = ContentAlignment.MiddleRight
            };

            headerRow.Controls.Add(productHeaderLbl);
            headerRow.Controls.Add(quantityHeaderLbl);
            headerRow.Controls.Add(priceHeaderLbl);
            headerRow.Controls.Add(totalHeaderLbl);

            tablePanel.Controls.Add(headerRow);

            // Order items rows
            int yPosition = 45;
            if (_orderDetails.OrderItems != null)
            {
                foreach (var orderItem in _orderDetails.OrderItems)
                {
                    if (orderItem.Product == null) continue;

                    var itemRow = new Panel
                    {
                        Location = new Point(0, yPosition),
                        Size = new Size(1180, 50),
                        BorderStyle = BorderStyle.FixedSingle
                    };

                    var productNameLbl = new Label
                    {
                        Text = orderItem.Product.Name,
                        Font = new Font("Segoe UI", 11, FontStyle.Bold),
                        Location = new Point(10, 15),
                        Size = new Size(600, 25),
                        Cursor = Cursors.Hand,
                        Tag = orderItem.Product
                    };

                    productNameLbl.MouseEnter += productNameLbl_MouseEnter;
                    productNameLbl.MouseLeave += productNameLbl_MouseLeave;
                    productNameLbl.Click += productNameLbl_Click;

                    var quantityLbl = new Label
                    {
                        Text = orderItem.Quantity.ToString(),
                        Font = new Font("Segoe UI", 11),
                        Location = new Point(620, 15),
                        Size = new Size(200, 25),
                        TextAlign = ContentAlignment.MiddleCenter
                    };

                    var priceLbl = new Label
                    {
                        Text = $"${orderItem.Product.Price:F2}",
                        Font = new Font("Segoe UI", 11),
                        Location = new Point(830, 15),
                        Size = new Size(150, 25),
                        TextAlign = ContentAlignment.MiddleRight
                    };

                    decimal itemTotal = orderItem.Product.Price * orderItem.Quantity;
                    var totalLbl = new Label
                    {
                        Text = $"${itemTotal:F2}",
                        Font = new Font("Segoe UI", 11, FontStyle.Bold),
                        Location = new Point(990, 15),
                        Size = new Size(150, 25),
                        TextAlign = ContentAlignment.MiddleRight
                    };

                    itemRow.Controls.Add(productNameLbl);
                    itemRow.Controls.Add(quantityLbl);
                    itemRow.Controls.Add(priceLbl);
                    itemRow.Controls.Add(totalLbl);

                    tablePanel.Controls.Add(itemRow);
                    yPosition += 52;
                }
            }

            Controls.Add(tablePanel);
        }
    }
}
