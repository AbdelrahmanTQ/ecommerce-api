using System;
using System.Collections.Generic;
using System.Text;
using Ecom.Core.Entities.Product;

namespace Ecom.Core.Interfaces
{
    public interface ICategoryRepository : IGenericRepository<Category>
    {
        // for future use if we want to add any specific methods for category repository
    }
}
