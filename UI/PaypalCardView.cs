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
    public partial class PaypalCardView : UserControl, IViewSelectable
    {
        private PayPalPayment? _payPalPayment;
        public PaypalCardView()
        {
            InitializeComponent();

            _payPalPayment = null;
        }

        public event Action<IViewSelectable>? ViewClicked;


        private string _email = string.Empty;

        public void SetPayPalData(PayPalPayment paypal)
        {
            _payPalPayment = paypal;
            _email = paypal.Email;
            
            string temp = _email[0].ToString() + new string('*', Math.Max(0, _email.IndexOf('@') - 2)) +
                          _email.Substring(Math.Max(1, _email.IndexOf('@') - 1));
            _email = temp;            
            paypalAccEmailLbl.Text = _email;
        }

        public PayPalPayment? GetDetails()
        {
            return _payPalPayment;
        }

        private void selectionButton_CheckedChanged(object sender, EventArgs e)
        {            
            if(IsSelected())
                ViewClicked?.Invoke(this);
        }

        public bool IsSelected() => selectionButton.Checked;

        public void UnselectView()
        {
            selectionButton.Checked = false;
        }

        public bool Equals(IViewSelectable? other)
        {
            // simple reference equality check
            if(other is PaypalCardView otherView)
            {
                return _payPalPayment != null && otherView._payPalPayment != null &&
                   _payPalPayment.Email == otherView._payPalPayment.Email;
            }

            return false;
        }
    }
}
