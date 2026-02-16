using System;
using System.Collections.Generic;
using System.Text;

namespace Data.Entities
{
    public class OrderItem
    {
        public int OrderItemId { get; set; }
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public uint Quantity { get; set; }

        public virtual Order? Order { get; set; }
        public virtual Product? Product { get; set; }


        public override string ToString()
        {
            return $"orderItemId: {OrderItemId}, OrderId: {OrderId}, ProductId: {ProductId}, Quantity: {Quantity}";
        }
    }
}
