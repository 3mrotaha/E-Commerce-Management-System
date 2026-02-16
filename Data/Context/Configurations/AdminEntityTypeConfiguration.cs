using Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace MiniShop.Context
{
    internal class AdminEntityTypeConfiguration : IEntityTypeConfiguration<Admin>
    {
        public void Configure(EntityTypeBuilder<Admin> builder)
        {
            builder.ToTable("Admins", schema: "Security");
            builder.Property(a => a.Id)
                .UseIdentityColumn(seed: 2001, increment: 2);
            builder.HasBaseType<Account>();
        
        }
    }
}
