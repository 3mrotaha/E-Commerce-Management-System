using Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace MiniShop.Context
{
    internal class InvoiceEntityTypeConfiguration : IEntityTypeConfiguration<Invoice>
    {
        public void Configure(EntityTypeBuilder<Invoice> builder)
        {
            builder.ToTable("Invoices", schema: "Sales");

            builder.HasKey(i => i.InvoiceId);

            builder.HasOne(i => i.Order)
                   .WithOne(o => o.Invoice)
                   .HasForeignKey<Invoice>(i => i.OrderId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(i => i.Payments)
                .WithOne(p => p.Invoice)
                .HasForeignKey(p => p.InvoiceId)
                .OnDelete(DeleteBehavior.Cascade);
                
                

            //builder.HasOne(i => i.Reciept)
            //            .WithOne()
            //            .HasForeignKey<Invoice>(i => i.RecieptId)
            //            .OnDelete(DeleteBehavior.SetNull);


            // required navigation properties
            builder.Navigation(i => i.Order).AutoInclude();
        }
    }
}
