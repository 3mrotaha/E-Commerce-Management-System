using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Data.Entities
{
    [Owned]
    public class BirthDate
    {
        public int Day { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }


        public override string ToString()
        {
            return $"{Day:D2}/{Month:D2}/{Year}";
        }
    }
}
