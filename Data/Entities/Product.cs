using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Data.Interfaces;
using System.Diagnostics.CodeAnalysis;

namespace Data.Entities
{
    [Table("Products", Schema = "Inventory")]
    public class Product : ISoftDeletable, IEqualityComparer<Product>
    {
        public int ProductId { get; set; }
        public string Name { get; set; } = null!;
        public byte[]? ProductImage { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int? CategoryId { get; set; }
        public DateTime CreatedAt { get; set; }
        public uint StockQuantity { get; set; } = 0;
        public bool IsDeleted { get; set; }
        public virtual Category? Category { get; set; }
        public virtual ICollection<ProductReview>? ProductReviews { get; set; } = new HashSet<ProductReview>();
        public virtual ICollection<OrderItem>? OrderItems { get; set; } = new HashSet<OrderItem>();
        public virtual ICollection<CartItem>? CartItems { get; set; } = new HashSet<CartItem>();

        public bool Equals(Product? x, Product? y)
        {
            if(x == null || y == null)
                return false;

            if(x.GetHashCode() == x.GetHashCode())
                return true;

            if(x.ProductId == y.ProductId)
                return true;


            return false;
        }

        public int GetHashCode([DisallowNull] Product obj)
        {
            int hashProductId = obj.ProductId.GetHashCode();
            hashProductId += 17;
            hashProductId += 23;

            return hashProductId;
        }

        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.AppendLine($"Product Id: {ProductId}");
            sb.AppendLine($"Name: {Name}");
            sb.AppendLine($"Price: {Price}");
            sb.AppendLine($"Category Id: {CategoryId}");
            sb.AppendLine($"Created At: {CreatedAt}");
            sb.AppendLine($"Is Deleted: {IsDeleted}");
            sb.AppendLine($"Product Reviews Count: {ProductReviews?.Count}");
            sb.AppendLine($"Order Items Count: {OrderItems?.Count}");
            return sb.ToString();
        }
    }
}
