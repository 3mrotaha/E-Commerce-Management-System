using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Data.Entities
{
    public abstract class PaymentMethod
    {
        public int PaymentMethodId { get; set; }
        public int CustomerId { get; set; }
        public virtual Customer? Customer { get; set; }
        public override string ToString()
        {
            return $"PaymentMethod Id: {PaymentMethodId}, Customer Id: {CustomerId}";
        }
    }

    public class CreditCardPayment : PaymentMethod
    {
        [DataType(DataType.CreditCard)]
        [CreditCard]
        public string CardNumber { get; set; } = null!;

        [DataType(DataType.DateTime)]
        public DateTime ExpirationDate { get; set; }

        public override string ToString()
        {
            return $"{base.ToString()}, Card Number: {CardNumber}, Expiration Date: {ExpirationDate}";
        }
    }

    public class PayPalPayment : PaymentMethod
    {
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; } = null!;

        public override string ToString()
        {
            return $"{base.ToString()}, PayPal Email: {Email}";
        }
    }
}
