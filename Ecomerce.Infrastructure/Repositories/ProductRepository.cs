using Ecomerce.core.Entity.Product;
using Ecomerce.core.Interfaces;
using Ecomerce.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomerce.Infrastructure.Repositories
{
    public class ProductRepository : GenericRepositry<Product>, IProductRepository
    {
        public ProductRepository(AppDbContext context) : base(context)
        {
        }
    }
}
