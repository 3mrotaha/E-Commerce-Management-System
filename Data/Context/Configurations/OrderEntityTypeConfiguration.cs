using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Data.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MiniShop.Context
{
    public class OrderEntityTypeConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            /// ----------------------------------------
            /// defining the table and schema for the Order entity
            /// ----------------------------------------
            builder.ToTable("Orders", schema: "Sales");
            builder.HasKey(x => x.OrderId);

            builder.HasOne(o => o.PaymentMethod)
                .WithMany()
                .IsRequired()
                .HasForeignKey(o => o.PaymentMethodId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(o => o.Customer)
                .WithMany(c => c.Orders)
                .IsRequired()
                .HasForeignKey(o => o.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.OwnsOne(o => o.ShippingAddress);
            /// ----------------------------------------
            /// generating a value on the add of a new entity
            /// the default is to ignore any value set to this
            /// after it's created.
            /// ----------------------------------------
            builder.Property(o => o.OrderDate)
                .ValueGeneratedOnAdd();

            builder.Property(o => o.OrderId)
                .HasColumnName("Id");
        }
    }
}
