using E_Commerce.Domain.Entities.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace E_Commerce.Infrastructure.Data.Configurations.Orders
{
    public class OrderItemConfiguration
        : IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {
            builder.Property(x => x.Price)
                .HasColumnType("decimal(8,2)");

            builder.OwnsOne(x => x.Product, product =>
            {
                product.WithOwner();

                product.Property(x => x.ProductName)
                    .HasMaxLength(100)
                    .IsRequired();

                product.Property(x => x.PictureUrl)
                    .HasMaxLength(200);
            });
        }
    }
}
