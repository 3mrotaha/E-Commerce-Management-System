using System;
using System.Collections.Generic;
using System.Text;

namespace Data.Entities
{
    public class Category
    {
        public int CategoryId { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; } = null;
        public virtual ICollection<Product>? Products { get; set; } = new HashSet<Product>();        


        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.AppendLine($"Category Id: {CategoryId}");
            sb.AppendLine($"Name: {Name}");
            sb.AppendLine($"Description: {Description}");
            sb.AppendLine($"Products Count: {Products?.Count}");
            return sb.ToString();
        }
    }
}
