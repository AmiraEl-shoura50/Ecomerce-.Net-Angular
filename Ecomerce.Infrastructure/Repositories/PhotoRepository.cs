using Ecomerce.core.Entity.Product;
using Ecomerce.core.Interfaces;
using Ecomerce.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomerce.Infrastructure.Repositories
{
    public class PhotoRepository : GenericRepositry<Photo>, IPhotoRepository
    {
        public PhotoRepository(AppDbContext context) : base(context)
        {
        }
    }
}
