using System;
using System.Collections.Generic;
using System.Text;

namespace Data.Entities
{
    public class ProductReview
    {
        public int Id { get; set; }
        public int Rating { get; set; }

        public int ProductId { get; set; }
        public int? CustomerId { get; set; }
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        ///  the product id is a shadow property, as it's not 
        ///  accessable by the class directly, but EF core will
        ///  create it in the model, and track the change on it
        ///  
        /// and can be accessed using the ChangeTracker API
        /// </summary>
        public virtual Product? Product { get; set; }

        public virtual Customer? Customer { get; set; }
    }
}
