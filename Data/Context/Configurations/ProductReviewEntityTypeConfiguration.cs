using Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace MiniShop.Context
{
    public class ProductReviewEntityTypeConfiguration : IEntityTypeConfiguration<ProductReview>
    {
        public void Configure(EntityTypeBuilder<ProductReview> builder)
        {
            builder.ToTable("ProductReviews");

            /// ---------------------------------------
            /// setting a primary key
            /// ---------------------------------------
            builder.HasKey(pr => new { pr.Id });

            /// ---------------------------------------
            /// relationship with product
            /// ---------------------------------------
            builder.HasOne(r => r.Product)
                .WithMany(p => p.ProductReviews)
                .HasForeignKey(r => r.ProductId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(pr => pr.Customer)
                .WithMany(c => c.ProductReviews)
                .HasForeignKey(pr => pr.CustomerId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            /// ---------------------------------------
            /// making the Id property an identity column
            /// and seeding it from 1
            /// ---------------------------------------
            builder.Property(pr => pr.Id)
                .UseIdentityColumn(1);

            /// ---------------------------------------
            /// required properties with max length set
            /// ---------------------------------------
            builder.Property(pr => pr.Comment)
                .IsRequired()
                .HasMaxLength(250);

            builder.Property(pr => pr.Rating)
                .IsRequired();

            // optional navigation property
            builder.Navigation(pr => pr.Product)
                .IsRequired(false);
        }
    }
}
