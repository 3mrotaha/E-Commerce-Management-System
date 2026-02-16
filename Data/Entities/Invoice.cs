using Data.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Data.Entities
{
    public class Invoice
    {
        public int InvoiceId { get; set; }
        public DateTime InvoiceDate { get; set; }
        public int? OrderId { get; set; }
        public virtual Order? Order { get; set; } = null!;
        public virtual ICollection<Payment>? Payments { get; set; } = new HashSet<Payment>();
        public override string ToString()
        {
            return $"Invoice Id: {InvoiceId}, Invoice Date: {InvoiceDate}, Order Id: {OrderId}";
        }
    }
}
