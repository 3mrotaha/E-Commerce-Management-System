using Data.Context;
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
    public partial class OrdersView : UserControl
    {
        private readonly AppDbContext _context;
        private readonly OrderRepository _orderRepository;
        private readonly ProductRepository _productRepository;
        private readonly Panel _homeViewPanel;
        public OrdersView(AppDbContext context, Panel HomeViewPanel)
        {
            _context = context;
            _homeViewPanel = HomeViewPanel;
            _orderRepository = new OrderRepository(
                _context,
                AppDbContext.AppContextLoggerFactory.CreateLogger<OrderRepository>()
            );

            _productRepository = new ProductRepository(
                _context,
                AppDbContext.AppContextLoggerFactory.CreateLogger<ProductRepository>()
            );

            InitializeComponent();
        }

        private void CenterControlInFlowPanel(Control control, FlowLayoutPanel panel)
        {
            int leftMargin = (panel.Width - control.Width) / 2;
            control.Margin = new Padding(leftMargin, 5, 0, 5);
        }

        private void OrdersView_Load(object sender, EventArgs e)
        {
            // load all orders from database (for the client)
            var orders = _orderRepository.GetAll(o => o.CustomerId == LoginClientDetails.LoginCustomerId);
            if (orders != null && orders.Count > 0)
            {
                foreach (var order in orders)
                {
                    var orderCard = new OrderCardView(_context, order, _homeViewPanel, this);
                    ordersFlowPanel.Controls.Add(orderCard);
                    CenterControlInFlowPanel(orderCard, ordersFlowPanel);
                }

                // load products purchased by this client
                var products = orders.SelectMany(o => o.OrderItems.Select(oi => oi.Product))
                                     .OrderBy(p =>
                                     {
                                         var rev = p.ProductReviews?.Where(r => r.CustomerId == LoginClientDetails.LoginCustomerId)
                                                        .FirstOrDefault();
                                         return rev != null && rev.Rating > 0;
                                     })
                                    .Distinct();

                if (products != null && products.Count() > 0)
                {
                    // View products review cards
                    foreach (var product in products)
                    {
                        if (product == null)
                            continue;

                        var productReviewCard = new ReviewProductView(_context, product, this);
                        productsReviewFlowPanel.Controls.Add(productReviewCard);
                    }
                }
            }

        }

        private void ordersFlowPanel_SizeChanged(object sender, EventArgs e)
        {
            // recenter items
            foreach (Control control in ordersFlowPanel.Controls)
            {
                CenterControlInFlowPanel(control, ordersFlowPanel);
            }
        }
    }
}
