using Ecomerce.core.Entity.Product;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomerce.Infrastructure.Data.Config
{
    public class CategoryConfig : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.Property(x => x.Name).IsRequired().HasMaxLength(30);
            builder.Property(x => x.id).IsRequired();
            builder.HasData(
                  new Category { id = 1, Name = "Electronics", Description = "Electronic devices and gadgets" },
                  new Category { id = 2, Name = "Clothing", Description = "Apparel and accessories" },
                  new Category { id = 3, Name = "Books", Description = "Books and literature" }
                );
        }
    }
}
