using E_Commerce.Domain.Entities.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace E_Commerce.Infrastructure.Data.Configurations.Orders
{
    public class DeliveryMethodConfiguration
        : IEntityTypeConfiguration<DeliveryMethod>
    {
        public void Configure(EntityTypeBuilder<DeliveryMethod> builder)
        {
            builder.Property(x => x.ShortName)
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(x => x.Description)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(x => x.DeliveryTime)
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(x => x.Price)
                .HasColumnType("decimal(8,2)");

            builder.HasData(
                new DeliveryMethod
                {
                    Id = 1,
                    ShortName = "Standard",
                    Description = "Standard Delivery",
                    DeliveryTime = "3-5 Days",
                    Price = 50
                },
                new DeliveryMethod
                {
                    Id = 2,
                    ShortName = "Express",
                    Description = "Express Delivery",
                    DeliveryTime = "1-2 Days",
                    Price = 100
                }
            );
        }
    }
}