using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Data.DTOs
{
    [Keyless]
    public class storedProcedureReturnedMessage
    {
        [Column("StatusMessage")]
        public string Message { get; set; }
    }
}
