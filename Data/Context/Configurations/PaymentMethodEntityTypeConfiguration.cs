using Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace MiniShop.Context
{
    internal class PaymentMethodEntityTypeConfiguration : IEntityTypeConfiguration<PaymentMethod>
    {
        public void Configure(EntityTypeBuilder<PaymentMethod> builder)
        {
            builder.ToTable("PaymentMathods", schema: "Payments");

            builder.Property(pm => pm.PaymentMethodId)
                .HasColumnName("Id");
            /// ---------------------------------------------
            /// assigning discriminator for the basetype and
            /// dicriminator values for each sub type
            ///----------------------------------------------
            builder.HasDiscriminator<string>("payment_type")
                .HasValue<PaymentMethod>("GeneralPaymentMethod")
                .HasValue<CreditCardPayment>("CreditCard")
                .HasValue<PayPalPayment>("PayPal");

            builder.Property("payment_type")
                .HasColumnName("paymentType")
                .HasMaxLength(50);

            builder.HasOne(pm => pm.Customer)
                .WithMany(a => a.PaymentMethods)
                .HasForeignKey(pm => pm.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
