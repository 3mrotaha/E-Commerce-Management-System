using System;
using System.Collections.Generic;
using System.Text;

namespace Data.Interfaces
{
    public interface ISoftDeletable
    {
        public bool IsDeleted { get; set; }
    }
}
