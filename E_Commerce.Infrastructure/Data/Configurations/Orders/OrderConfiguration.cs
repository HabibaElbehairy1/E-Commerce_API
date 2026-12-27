using E_Commerce.Domain.Entities.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace E_Commerce.Infrastructure.Data.Configurations.Orders
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.Property(x => x.UserEmail)
                .IsRequired();

            builder.Property(x => x.SubTotal)
                .HasColumnType("decimal(8,2)");

            builder.Property(x => x.Status)
                .HasConversion<string>();

            builder.OwnsOne(x => x.ShippingAddress, address =>
            {
                address.WithOwner();

                address.Property(x => x.FirstName)
                    .HasMaxLength(50)
                    .IsRequired();

                address.Property(x => x.LastName)
                    .HasMaxLength(50)
                    .IsRequired();

                address.Property(x => x.Street)
                    .HasMaxLength(100)
                    .IsRequired();

                address.Property(x => x.City)
                    .HasMaxLength(50)
                    .IsRequired();

                address.Property(x => x.Country)
                    .HasMaxLength(50)
                    .IsRequired();
            });

            builder.HasMany(x => x.Items)
                .WithOne(x => x.Order)
                .HasForeignKey(x => x.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.DeliveryMethod)
                .WithMany()
                .HasForeignKey(x => x.DeliveryMethodId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
