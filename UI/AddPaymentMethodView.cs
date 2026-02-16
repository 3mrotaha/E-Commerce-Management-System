using Business.Services;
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
    public partial class AddPaymentMethodView : UserControl, INavigatable
    {
        private UserControl _viewToNavigateOnSave;
        private string[] paymentMethodTypes = { "Credit Card", "PayPal" };
        private string selectedPaymentMethodType = "Credit Card";

        private readonly AppDbContext _context;
        private readonly PaymentMethodService _pmService;

        public AddPaymentMethodView(AppDbContext context, UserControl viewToNavigateOnSave)
        {
            _viewToNavigateOnSave = viewToNavigateOnSave;
            _context = context;
            _pmService = new PaymentMethodService(_context, true);
            InitializeComponent();
        }

        public event Action<UserControl>? NavigationRequested;

        private void AddPaymentMethodView_Load(object sender, EventArgs e)
        {
            // load payment method types
            paymentMethodTypeCombobox.Items.AddRange(paymentMethodTypes);
            paymentMethodTypeCombobox.SelectedIndex = 0;

            // set card info panel visible by default
            cardInfoPanel.Visible = true;

            // set email/card number label
            emailOrCardNumberLbl.Text = "Card Number";
            emailOrCardNumberLbl.Visible = true;
            // text box limits
            cardNumberPayPalEmailTxtBox.MaxLength = 16;
            cardEXPMTxtBox.MaxLength = 2;
            cardEXPYTxtBox.MaxLength = 2;
            cardCVVTxtBox.MaxLength = 3;
            cardCVVTxtBox.UseSystemPasswordChar = true;
        }

        private void saveBtn_Click(object sender, EventArgs e)
        {
            // validate inputs
            if (selectedPaymentMethodType == "Credit Card")
            {
                // validate credit card inputs
                if (string.IsNullOrWhiteSpace(cardNumberPayPalEmailTxtBox.Text) ||
                    cardNumberPayPalEmailTxtBox.Text.Length != 16 ||
                    cardNumberPayPalEmailTxtBox.Text.StartsWith("0") ||
                    cardEXPMTxtBox.Text.Length != 2 ||
                    cardEXPYTxtBox.Text.Length != 2 ||
                    cardCVVTxtBox.Text.Length != 3 ||
                    string.IsNullOrWhiteSpace(cardEXPMTxtBox.Text) ||
                    string.IsNullOrWhiteSpace(cardEXPYTxtBox.Text) ||
                    string.IsNullOrWhiteSpace(cardCVVTxtBox.Text))
                {
                    MessageBox.Show("Please fill in all credit card fields Correctly.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                CreditCardPayment cc = new CreditCardPayment
                {
                    CardNumber = cardNumberPayPalEmailTxtBox.Text,
                    ExpirationDate = new DateTime(
                        ((DateTime.Now.Year / 100) * 100) + int.Parse(cardEXPYTxtBox.Text),
                        int.Parse(cardEXPMTxtBox.Text),
                        1),
                    CustomerId = LoginClientDetails.LoginCustomerId
                };

                _pmService.AddPaymentMethod(cc);
            }
            else if (selectedPaymentMethodType == "PayPal")
            {
                // validate PayPal inputs

                if (string.IsNullOrWhiteSpace(cardNumberPayPalEmailTxtBox.Text) ||
                    !cardNumberPayPalEmailTxtBox.Text.Contains("@") ||
                    !cardNumberPayPalEmailTxtBox.Text.Contains("."))
                {
                    MessageBox.Show("Please enter a valid PayPal email.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                PayPalPayment pp = new PayPalPayment
                {
                    Email = cardNumberPayPalEmailTxtBox.Text,
                    CustomerId = LoginClientDetails.LoginCustomerId
                };

                _pmService.AddPaymentMethod(pp);
            }

            NavigationRequested?.Invoke(_viewToNavigateOnSave);
        }

        private void paymentMethodTypeCombobox_SelectedValueChanged(object sender, EventArgs e)
        {
            if (paymentMethodTypeCombobox.SelectedItem != null)
            {
                selectedPaymentMethodType = paymentMethodTypeCombobox.SelectedItem.ToString() ?? "Credit Card";
                if (selectedPaymentMethodType == "Credit Card")
                {
                    // show card info panel
                    cardInfoPanel.Visible = true;
                    // set email/card number label
                    emailOrCardNumberLbl.Text = "Card Number";
                    emailOrCardNumberLbl.Visible = true;

                    // set text box limits
                    cardNumberPayPalEmailTxtBox.MaxLength = 16;
                }
                else if (selectedPaymentMethodType == "PayPal")
                {
                    // hide card info panel
                    cardInfoPanel.Visible = false;
                    // set email/card number label
                    emailOrCardNumberLbl.Text = "PayPal Email";
                    emailOrCardNumberLbl.Visible = true;

                    // set text box limits
                    cardNumberPayPalEmailTxtBox.MaxLength = 50;
                }
            }
        }

        private void cancelBtn_Click(object sender, EventArgs e)
        {
            NavigationRequested?.Invoke(_viewToNavigateOnSave);
        }
    }
}
