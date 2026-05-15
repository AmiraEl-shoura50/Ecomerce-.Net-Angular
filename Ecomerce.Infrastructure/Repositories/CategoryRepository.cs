using Ecomerce.core.Entity.Product;
using Ecomerce.core.Interfaces;
using Ecomerce.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomerce.Infrastructure.Repositories
{
    public class CategoryRepository : GenericRepositry<Category>, ICategoryRepository
    {
        public CategoryRepository(AppDbContext context) : base(context)
        {
        }
    }
}
