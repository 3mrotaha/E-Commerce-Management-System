using Business.Services;
using Data.Context;
using Data.Entities;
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
    public partial class OrderCardView : UserControl
    {
        private readonly AppDbContext _context;
        private readonly OrderRepository _orderRepository;
        private readonly OrderService _orderService;
        private readonly Order _orderDetails;
        private readonly Panel _homeViewPanel;
        private UserControl _viewToReturnBack;
        public OrderCardView(AppDbContext context, Order orderDetails, Panel homeViewPanel, UserControl viewToReturnBack)
        {
            _homeViewPanel = homeViewPanel;
            _viewToReturnBack = viewToReturnBack;
            _context = context;
            _orderDetails = orderDetails;
            _orderRepository = new OrderRepository(
                _context,
                AppDbContext.AppContextLoggerFactory.CreateLogger<OrderRepository>()
            );
            _orderService = new OrderService(_context, true);
            InitializeComponent();
        }

        // events
        // genInvoiceBtn_Click
        private void genInvoiceBtn_Click(object? sender, EventArgs e)
        {
            // generate invoice logic
            var invoice = _orderService.GenerateAndGetInvoice();
        }

        private void genRecieptBtn_Click(object? sender, EventArgs e)
        {
            // generate receipt logic

            var recipet = _orderService.GenerateAndGetReciept();
        }

        private void orderNumberLbl_Click(object? sender, EventArgs e)
        {
            // go to order details view 
            OrderPageView orderPage = new OrderPageView(_context, _orderDetails, _viewToReturnBack, _homeViewPanel);
            orderPage.NavigationRequested += (view) =>
            {
                _homeViewPanel.Controls.Clear();
                _homeViewPanel.Controls.Add(view);
                view.Dock = DockStyle.Fill;
            };
            _homeViewPanel.Controls.Clear();
            _homeViewPanel.Controls.Add(orderPage);
            orderPage.Dock = DockStyle.Fill;
        }

        private void orderNumberLbl_Enter(object? sender, EventArgs e)
        {
            orderNumberLbl.ForeColor = Color.Blue;
            // underline text, bold text, 10pt
            orderNumberLbl.Font = new Font(orderNumberLbl.Font, FontStyle.Underline | FontStyle.Bold);          
        }

        private void orderNumberLbl_Leave(object? sender, EventArgs e)
        {
            orderNumberLbl.ForeColor = Color.Black;
            // remove underline, bold text, 10pt
            orderNumberLbl.Font = new Font(orderNumberLbl.Font, FontStyle.Regular | FontStyle.Bold);
        }

        private void OrderCardView_Load_1(object sender, EventArgs e)
        {
            // load order details
            orderNumberLbl.Text = $"#{_orderDetails.OrderId}";
            decimal totalPrice = _orderDetails.OrderItems?.Sum(oi => (oi.Product?.Price * oi.Quantity) ?? 0) ?? 0;
            orderTotalPriceLbl.Text = $"${totalPrice:F2}";
            orderDateLbl.Text = _orderDetails.OrderDate.ToString("MM/dd/yyyy");
            orderStatusLabel.Text = _orderDetails.OrderStatus.ToString();

            // button events
            genInvoiceBtn.Click += genInvoiceBtn_Click;
            genRecieptBtn.Click += genRecieptBtn_Click;

            // label click event
            orderNumberLbl.Click += orderNumberLbl_Click;
            // Label enter event
            orderNumberLbl.MouseEnter += orderNumberLbl_Enter;
            // Label leave event
            orderNumberLbl.MouseLeave += orderNumberLbl_Leave;
        }
    }
}
