using Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace MiniShop.Context
{
    internal class PayPalPaymentMethodEntityTypeConfiguration : IEntityTypeConfiguration<PayPalPayment>
    {
        public void Configure(EntityTypeBuilder<PayPalPayment> builder)
        {
            builder.Property(p => p.Email)
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnName("PayPalEmail");
                //.HasAnnotation("EmailAddress", true);
        }
    }
}
