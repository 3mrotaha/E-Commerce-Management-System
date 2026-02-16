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
    public partial class CreditCardView : UserControl, IViewSelectable
    {
        private CreditCardPayment? _creditCardPayment;
        private string _cardNumber = string.Empty;
        public CreditCardView()
        {
            InitializeComponent();

            _creditCardPayment = null;
        }

        public event Action<IViewSelectable>? ViewClicked;

        public bool IsSelected() => selectionButton.Checked;

        public void UnselectView()
        {
            selectionButton.Checked = false;
        }

        public void SetCardData(CreditCardPayment creditCardPayment)
        {
            _creditCardPayment = creditCardPayment;

            _cardNumber = creditCardPayment.CardNumber;
            cardNumberLbl.Text = $"**** **** **** {_cardNumber[^4..]}";
        }

        public CreditCardPayment? getCardData()
        {
            return _creditCardPayment;
        }

        private void selectionButton_CheckedChanged(object sender, EventArgs e)
        {
            if(IsSelected())
                ViewClicked?.Invoke(this);
        }

        public bool Equals(IViewSelectable? other)
        {
            // Two CreditCardView are considered equal if they represent the same credit card
            if (other is CreditCardView otherView)
            {
                return _creditCardPayment != null && otherView._creditCardPayment != null &&
                       _creditCardPayment.CardNumber == otherView._creditCardPayment.CardNumber;
            }

            return false;
        }
    }
}
