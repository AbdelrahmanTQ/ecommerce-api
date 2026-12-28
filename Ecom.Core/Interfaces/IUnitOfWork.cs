using System;
using System.Collections.Generic;
using System.Text;

namespace Ecom.Core.Interfaces
{
    public interface IUnitOfWork 
    {
        ICategoryRepository Categories { get; }
        IProductRepository Products { get; }
        IPhotoRepository Photos { get; }

        Task<bool> CompleteAsync();
    }
}
