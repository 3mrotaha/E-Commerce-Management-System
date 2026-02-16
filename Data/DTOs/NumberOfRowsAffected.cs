using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Data.DTOs
{
    [Keyless]
    public class NumberOfRowsAffected
    {
        [Column("Count")]
        public int Count { get; set; }
    }
}
