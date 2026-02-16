using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Data.Entities
{
    [Owned]
    public class Address
    {
        public string? Street { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? ZipCode { get; set; }

        public override string ToString()
        {
            return $"{Street ?? "NA"}, {City ?? "NA"}, {State ?? "NA"}, {ZipCode ?? "NA"}";
        }
    }


}
