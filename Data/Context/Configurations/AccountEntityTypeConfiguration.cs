using Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace MiniShop.Context
{
    internal class AccountEntityTypeConfiguration : IEntityTypeConfiguration<Account>
    {
        public void Configure(EntityTypeBuilder<Account> builder)
        {
            builder.UseTptMappingStrategy().ToTable("Accounts", schema: "Security");                            
            builder.HasKey(a => a.Id);

            builder.HasIndex(a => a.Email)
                .IsUnique();

            //builder.HasDiscriminator<string>("AccountType")
            //    .HasValue<Account>("GeneralAccount")
            //    .HasValue<Customer>("Customer");

            builder.OwnsOne(a => a.UserAddress);
            builder.OwnsOne(a => a.LoginCreds);
            builder.OwnsOne(a => a.UserBirthDate);

            builder.Navigation(a => a.UserAddress)
                .IsRequired();

            builder.Navigation(a => a.UserBirthDate)
                .IsRequired();
        }
    }
}
