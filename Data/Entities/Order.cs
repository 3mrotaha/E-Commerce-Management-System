using Data.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Data.Entities
{
    public enum OrderStatus
    {
        Pending = 1,
        Processing = 2,
        Shipped = 3,
        Delivered = 4,
        Cancelled = 5
    }

    public class Order
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }        
        public OrderStatus OrderStatus { get; set; }
        public int PaymentMethodId { get; set; }
        public int? InvoiceId { get; set; }
        public int CustomerId { get; set; }
        public int? ShippingCostId { get; set; }
        public Address ShippingAddress { get; set; } = null!;
        public virtual ShippingCost? ShippingCost { get; set; }
        public virtual PaymentMethod? PaymentMethod { get; set; }
        public virtual Invoice? Invoice { get; set; }
        public virtual Customer? Customer { get; set; }
        public virtual ICollection<OrderItem>? OrderItems { get; set; } = new HashSet<OrderItem>();

        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.AppendLine($"Order Id: {OrderId}");
            sb.AppendLine($"Order Date: {OrderDate}");
            sb.AppendLine($"Order Status: {OrderStatus}");
            sb.AppendLine($"Payment Method Id: {PaymentMethodId}");
            sb.AppendLine($"Invoice Id: {InvoiceId}");
            sb.AppendLine($"Customer Id: {CustomerId}");
            sb.AppendLine($"Shipping Address: {ShippingAddress}");
            sb.AppendLine($"Order Items Count: {OrderItems?.Count}");
            foreach (var item in OrderItems!)
            {
                sb.AppendLine($"  - {item}");
            }

            return sb.ToString();
        }
    }
}
