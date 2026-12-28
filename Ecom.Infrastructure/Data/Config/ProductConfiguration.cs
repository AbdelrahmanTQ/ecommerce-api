using System;
using System.Collections.Generic;
using System.Text;
using Ecom.Core.Entities.Product;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ecom.Infrastructure.Data.Config
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(p => p.Description)
                .HasMaxLength(500);

            builder.Property(p => p.Price)
                .HasColumnType("decimal(18,2)");    

            builder.HasData(
                new Product { Id = 1, Name = "Smartphone", Description = "Latest smartphone with advanced features", Price = 699.99m, CategoryId = 1, CreatedAt = new DateTime(2023, 1, 1) },
                new Product { Id = 2, Name = "Laptop", Description = "High-performance laptop for work and gaming", Price = 1299.99m, CategoryId = 1, CreatedAt = new DateTime(2023, 2, 1) }
            );
        }
    }
}
