using Data.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Data.Entities
{
    public class Cart : ISoftDeletable
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime Date {  get; set; }
        public virtual ICollection<CartItem>? CartItems { get; set; } = new HashSet<CartItem>();
        public virtual Customer? Customer { get; set; }
    }
}
