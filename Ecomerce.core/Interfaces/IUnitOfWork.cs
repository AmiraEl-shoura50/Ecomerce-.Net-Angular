using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomerce.core.Interfaces
{
    public interface IUnitOfWork
    {
        ICategoryRepository CategoryRepository { get; }
        IPhotoRepository PhotoRepository { get; }
        IProductRepository ProductRepository { get; }
    }
}
