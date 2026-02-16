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
    public partial class CheckoutPageView : UserControl, INavigatable
    {
        private decimal shippingCost = 0;
        private decimal subTotal = 0;
        private Address address;
        private readonly AppDbContext _context;
        private readonly CustomerRepository _customerRepository;
        private readonly PaymentMethodService _paymentService;
        private readonly OrderService _orderService;
        private readonly CartService _cartService;
        private List<PayPalPayment> payPalPayments = new List<PayPalPayment>();
        private List<CreditCardPayment> creditCardPayments = new List<CreditCardPayment>();
        private List<IViewSelectable> viewSelectables = new List<IViewSelectable>();

        public event Action<UserControl>? NavigationRequested;
        private UserControl? _userControlToReturnTo;

        public CheckoutPageView(AppDbContext context, decimal shippingCost, decimal subTotal, Address address, UserControl? userControlToReturnTo = null)
        {
            InitializeComponent();
            _userControlToReturnTo = userControlToReturnTo;
            _context = context;
            _customerRepository = new CustomerRepository(
                _context,
                AppDbContext.AppContextLoggerFactory.CreateLogger<CustomerRepository>()
            );

            _orderService = new OrderService(_context, true);
            _paymentService = new PaymentMethodService(_context, true);
            _cartService = new CartService(_context, true);
            this.shippingCost = shippingCost;
            this.subTotal = subTotal;
            this.address = address;
        }

        private void ReloadPaymentMethods(UserControl ViewToBack)
        {
            if (ViewToBack is CheckoutPageView control)
            {
                // get customer payment methods
                _paymentService.GetCustomerPaymentMethods(
                    LoginClientDetails.LoginCustomerId,
                    out payPalPayments,
                    out creditCardPayments
                );

                control.flowLayoutPanel1.Controls.Clear();
                control.viewSelectables.Clear();

                // display payment methods
                foreach (var paypal in payPalPayments)
                {
                    var paymentView = new PaypalCardView();
                    paymentView.SetPayPalData(paypal);
                    paymentView.ViewClicked += OnViewClicked;
                    control.flowLayoutPanel1.Controls.Add(paymentView);
                    control.viewSelectables.Add(paymentView);
                }

                foreach (var creditCard in creditCardPayments)
                {
                    var paymentView = new CreditCardView();
                    paymentView.SetCardData(creditCard);
                    paymentView.ViewClicked += OnViewClicked;
                    control.flowLayoutPanel1.Controls.Add(paymentView);
                    control.viewSelectables.Add(paymentView);
                }

                linkLabel1.Enabled = true;
            }
        }
        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // disable link
            linkLabel1.Enabled = false;

            // clear payment methods view and show add payment method view
            flowLayoutPanel1.Controls.Clear();
            AddPaymentMethodView addPaymentMethodView = new AddPaymentMethodView(_context, this);
            addPaymentMethodView.NavigationRequested += ReloadPaymentMethods;
            flowLayoutPanel1.Controls.Add(addPaymentMethodView);
        }

        void OnViewClicked(IViewSelectable u)
        {
            foreach (var item in viewSelectables)
            {
                if (item.IsSelected() && !u.Equals(item))
                {
                    item.UnselectView();
                }
            }
        }

        private void CheckoutPageView_Load(object sender, EventArgs e)
        {
            shippingFeeLbl.Text = $"${Math.Round(shippingCost, 2)}";
            subtotalLbl.Text = $"${Math.Round(subTotal, 2)}";
            totalLbl.Text = $"${Math.Round(shippingCost + subTotal, 2)}";

            contactInfoAddress.Text = address.ToString();

            // load customer
            var customer = _customerRepository.Get(LoginClientDetails.LoginCustomerId);
            if (customer != null)
            {
                contactInfoEmail.Text = customer.Email;
                contactInfoCustName.Text = $"{customer.FirstName} {customer.LastName}";
                contactInfoPhone.Text = customer.Phone;
            }

            // get customer payment methods
            _paymentService.GetCustomerPaymentMethods(
                LoginClientDetails.LoginCustomerId,
                out payPalPayments,
                out creditCardPayments
            );

            flowLayoutPanel1.Controls.Clear();

            // display payment methods
            foreach (var paypal in payPalPayments)
            {
                var paymentView = new PaypalCardView();
                paymentView.SetPayPalData(paypal);
                paymentView.ViewClicked += OnViewClicked;
                flowLayoutPanel1.Controls.Add(paymentView);
                viewSelectables.Add(paymentView);
            }

            foreach (var creditCard in creditCardPayments)
            {
                var paymentView = new CreditCardView();
                paymentView.SetCardData(creditCard);
                paymentView.ViewClicked += OnViewClicked;
                flowLayoutPanel1.Controls.Add(paymentView);
                viewSelectables.Add(paymentView);
            }

        }

        private void payButton_Click(object sender, EventArgs e)
        {
            // check if there are any payment methods
            if (viewSelectables.Count == 0)
            {
                MessageBox.Show("Please add a payment method before proceeding.", "No Payment Methods", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // check if user selected a payment method
            var selectedPayment = viewSelectables.Where(v => v.IsSelected()).FirstOrDefault();
            if (selectedPayment == null)
            {
                MessageBox.Show("Please select a payment method to proceed.", "No Payment Method Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // proceed to payment processing (not implemented)
            int PaymentMethodId = 0;
            if (selectedPayment is PaypalCardView paypalView)
            {
                PaymentMethodId = paypalView.GetDetails()?.PaymentMethodId ?? -1;
            }
            else if (selectedPayment is CreditCardView creditCardView)
            {
                PaymentMethodId = creditCardView.getCardData()?.PaymentMethodId ?? -1;
            }


            OrderRequest orderRequest = new OrderRequest
            {
                CustomerId = LoginClientDetails.LoginCustomerId,
                ShippingAddress = address,
                PaymentMethodId = PaymentMethodId
            };

            int orderId;
            if (_orderService.CreateNewOrder(orderRequest, out orderId) != OrderCreationStatus.Success)
            {
                MessageBox.Show("An error occurred while processing your order. Please try again.", "Order Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // assign order items
            // get active cart
            int cartId = _cartService.GetActiveCartId(LoginClientDetails.LoginCustomerId);
            // get the cart items
            var cartItems = _cartService.GetCartItems(cartId);

            List<OrderItemRequest> orderItemRequests = new List<OrderItemRequest>();
            foreach (var cartItem in cartItems)
            {
                orderItemRequests.Add(new OrderItemRequest()
                {
                    OrderId = orderId,
                    ProductId = cartItem.ProductId,
                    Quantity = cartItem.Quantity
                });
            }

            if (_orderService.AddOrderItemList(orderItemRequests.ToArray()) != OrderItemAddStatus.Success)
            {
                MessageBox.Show($"An error occurred while adding items to your order. Please try again.", "Order Item Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // clear cart
            _cartService.ClearCart(cartId);

            try
            {
                Invoice invoice = new Invoice
                {
                    InvoiceDate = DateTime.Now,
                    OrderId = orderId
                };

                _context.Invoices.Add(invoice);
                _context.SaveChanges();

                _context.Payments.Add(new Payment
                {
                    PaymentDate = DateTime.Now,
                    InvoiceId = _context.Invoices.Where(i => i.OrderId == orderId).FirstOrDefault()?.InvoiceId ?? -1,
                    paymentValue = shippingCost + subTotal
                });

                _context.SaveChanges();
                // mark order as processing
                _orderService.changeOrderStatus(orderId, OrderStatus.Processing);

                // show success message
                MessageBox.Show("Your order has been placed successfully!", "Order Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while processing your payment: {ex.Message}", "Payment Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


            // navigate back to previous view
            if (_userControlToReturnTo != null)
            {
                NavigationRequested?.Invoke(_userControlToReturnTo);
            }
        }

        private void backToCart_Click(object sender, EventArgs e)
        {            
            if(_userControlToReturnTo != null)
            {
                NavigationRequested?.Invoke(_userControlToReturnTo);
            }
        }
    }
}
