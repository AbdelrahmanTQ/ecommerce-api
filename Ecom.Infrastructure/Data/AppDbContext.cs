using System;
using System.Collections.Generic;
using System.Text;
using Ecom.Core.Entities.Product;
using Microsoft.EntityFrameworkCore;

namespace Ecom.Infrastructure.Data
{
    internal class AppDbContext : DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Photo> Photos { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Configure your entity mappings here
        }
    }
}
