using Ecomerce.core.Interfaces;
using Ecomerce.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomerce.Infrastructure.Repositories
{
    public class UnitOFWork : IUnitOfWork
    {
        public ICategoryRepository CategoryRepository { get; }

        public IPhotoRepository PhotoRepository { get; }

        public IProductRepository ProductRepository { get; }

       

        private readonly AppDbContext _context;  

        public UnitOFWork(AppDbContext context)
        {

           _context = context;
            CategoryRepository = new CategoryRepository(_context);
            PhotoRepository = new PhotoRepository(_context);
            ProductRepository = new ProductRepository(_context);
        }
    }
}
