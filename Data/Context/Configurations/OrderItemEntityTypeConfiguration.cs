using Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace MiniShop.Context
{
    internal class OrderItemEntityTypeConfiguration : IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {
            /// ----------------------------------------
            /// establishing a composite primary key
            /// for the OrderItem entity.
            /// the orderItem is under the Sales schema
            /// ----------------------------------------
            builder.ToTable("OrderItems", schema: "Sales")
                .HasKey(oi => new { oi.OrderItemId, oi.OrderId});

            builder.Property(oi => oi.OrderItemId)
                .UseIdentityColumn(seed: 1, increment: 1);

            builder.HasOne(o => o.Product)
                .WithMany(p => p.OrderItems)
                .HasForeignKey(oi => oi.ProductId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);        

            builder.HasOne(oi => oi.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(oi => oi.OrderId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);


            /// ----------------------------------------
            /// setting a precision for a decimal property
            /// the total number of digits is 10 with 2 digits
            /// as decimal places
            /// ----------------------------------------
            //builder.Property(oi => oi.UnitPrice)
            //    .IsRequired()
            //    .HasPrecision(10, 2);

            builder.Property(oi => oi.OrderItemId)
                .HasColumnName("Id");

            builder.Navigation(oi => oi.Product)
                .IsRequired(false);            
        }
    }
}
