using System;
using System.Collections.Generic;
using System.Text;
using Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.Identity.Client.RP;

namespace MiniShop.Context
{
    internal class CategoryEntityTypeConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.ToTable("Categories", schema: "Inventory");
            // NAME property
            builder.Property(cb => cb.Name)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(cb => cb.CategoryId)
                .UseIdentityColumn(10, 2)
                .HasColumnName("Id");

            // id property
            builder.HasKey(cb => cb.CategoryId);

            builder.HasAlternateKey(builder => builder.Name);
        }
    }
}
