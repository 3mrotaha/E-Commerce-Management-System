using System;
using System.Collections.Generic;
using System.Text;

namespace Data.Entities
{
    public class ShippingCost
    {
        public int Id { get; set; }
        public string State { get; set; } = null!;
        public decimal Cost { get; set; }
        public virtual ICollection<Order> Orders { get; set; } = new HashSet<Order>();
    }
}
