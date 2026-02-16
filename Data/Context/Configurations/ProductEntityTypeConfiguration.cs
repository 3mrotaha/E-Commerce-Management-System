using Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Text;

namespace MiniShop.Context
{
    internal class ProductEntityTypeConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.ToTable("Products", schema: "Inventory")
                .HasKey(p => p.ProductId);

            builder.Property(p => p.ProductImage)
                .HasColumnType("VARBINARY(MAX)");

            builder.Property(p => p.ProductId)
                .HasColumnName("Id");

            builder.Property(p => p.Price)
                .HasColumnType("MONEY")
                .IsRequired();

            builder.HasQueryFilter(p => !p.IsDeleted);

            /// ---------------------------------------
            /// Generate a value on the add of a new entity
            /// the default is to ignore any value set to this
            /// after it's created.
            /// ---------------------------------------
            //builder.Property(p => p.CreatedAt)
            //    .ValueGeneratedOnAdd();

            /// ---------------------------------------
            /// generating a value on the add of a new entity
            /// and overriding the generation to save the 
            /// update of the value after the entity is created
            /// and not to ignore it (default).
            /// ---------------------------------------
            builder.Property(p => p.IsDeleted)
                .HasColumnName("isDeleted")
                .Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Save);

            /// ---------------------------------------
            /// defining the relationship between
            /// the Product and Category entities
            /// the foreign key is CategoryId in the Product entity
            /// and a category can have many products
            /// 
            /// using an alternate key (Name) in the principal entity (Category) 
            /// as it's applying uniqueness constraint on it.
            /// ---------------------------------------
            builder.HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
