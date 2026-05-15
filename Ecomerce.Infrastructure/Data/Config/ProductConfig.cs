using Ecomerce.core.Entity.Product;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomerce.Infrastructure.Data.Config
{
    public class ProductConfig : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.Property(x => x.Name).IsRequired();
            builder.Property(x => x.Description).IsRequired();
            builder.Property(x => x.Price).HasColumnType("decimal(18,2)");
            builder.HasData(
                 new Product
                 {
                     id = 1,
                     Name = "Product 1",
                     Description = "Description for Product 1",
                     Price = 9.99m,
                     CategoryId = 1,
                    
                 },
                    new Product
                    { 
                        id = 2,
                        Name = "Product 2",
                        Description = "Description for Product 2",
                        Price = 19.99m,
                        CategoryId = 1
                    },
                    new Product
                    {
                        id = 3,
                        Name = "Product 3",
                        Description = "Description for Product 3",
                        Price = 29.99m,
                        CategoryId = 2
                    }

                );
        }
    }
}
