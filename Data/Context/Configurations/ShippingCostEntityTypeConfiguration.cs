using Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;

namespace Data.Context.Configurations
{
    public class ShippingCostEntityTypeConfiguration : IEntityTypeConfiguration<ShippingCost>
    {
        public void Configure(EntityTypeBuilder<ShippingCost> builder)
        {
            builder.ToTable("ShippingCosts", schema: "Sales")
                .HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .UseIdentityColumn(seed: 1, 1);

            builder.HasAlternateKey(x => x.State);

            builder.Property(x => x.Cost)
                .HasColumnType("MONEY");

            builder.HasMany(x => x.Orders)
                .WithOne(o => o.ShippingCost)
                .HasForeignKey(o => o.ShippingCostId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasData(
                    new { Id = 1, State = "Alexandria", Cost = 20m },
                    new { Id = 2, State = "Aswan", Cost = 200m },
                    new { Id = 3, State = "Asyut", Cost = 210m },
                    new { Id = 4, State = "Beheira", Cost = 80m },
                    new { Id = 5, State = "Beni Suef", Cost = 250m },
                    new { Id = 6, State = "Cairo", Cost = 50m },
                    new { Id = 7, State = "Dakahlia", Cost = 90m },
                    new { Id = 8, State = "Damietta", Cost = 100m },
                    new { Id = 9, State = "Faiyum",     Cost = 120m },
                    new { Id = 10, State = "Gharbia", Cost = 100m },
                    new { Id = 11, State = "Giza", Cost = 50m },
                    new { Id = 12, State = "Ismailia",  Cost = 100m },
                    new { Id = 13, State = "Kafr El Sheikh", Cost = 110m },
                    new { Id = 14, State = "Luxor", Cost = 220m },
                    new { Id = 15, State = "Matruh", Cost = 200m },
                    new { Id = 16, State = "Minya", Cost = 150m },
                    new { Id = 17, State = "Monufia", Cost = 110m },
                    new { Id = 18, State = "New Valley", Cost = 180m },
                    new { Id = 19, State = "North Sinai", Cost = 300m },
                    new { Id = 20, State = "Port Said", Cost = 150m },
                    new { Id = 21, State = "Qalyubia", Cost = 60m },
                    new { Id = 22, State = "Qena", Cost = 70m },
                    new { Id = 23, State = "Red Sea", Cost = 200m },
                    new { Id = 24, State = "Sharqia", Cost = 150m },
                    new { Id = 25, State = "Sohag", Cost = 180m },
                    new { Id = 26, State = "South Sinai", Cost = 300m },
                    new { Id = 27, State = "Suez", Cost = 130m }
            );
        }
    }
}
