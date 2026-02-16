using System;
using System.Collections.Generic;
using System.Text;

namespace Data.Entities
{
    public class Payment
    {
        public int Id { get; set; }
        public int InvoiceId { get; set; }
        public DateTime PaymentDate { get; set; }
        public decimal paymentValue { get; set; }        
        public virtual Invoice? Invoice { get; set; } = null!;        
    }
}
