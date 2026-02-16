using System;
using System.Collections.Generic;
using System.Text;

namespace Data.DTOs
{
    public class TopSellingProducts
    {
        public int ProductID { get; set; }

        public string ProductName { get; set; }

        public int TotalQuantitySold { get; set; }
    }
}
