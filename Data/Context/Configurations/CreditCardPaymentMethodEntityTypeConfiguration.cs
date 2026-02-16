using Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace MiniShop.Context
{
    internal class CreditCardPaymentMethodEntityTypeConfiguration : IEntityTypeConfiguration<CreditCardPayment>
    {
        public void Configure(EntityTypeBuilder<CreditCardPayment> builder)
        {
            builder.Property(cc => cc.CardNumber)
                   .IsRequired()
                   .HasMaxLength(16);

            builder.Property(cc => cc.ExpirationDate)
                     .IsRequired()
                     .HasColumnName("ExpiryDate");
        }
    }
}
