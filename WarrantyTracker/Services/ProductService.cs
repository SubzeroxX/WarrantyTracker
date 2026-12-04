using System;
using System.Collections.Generic;
using System.Text;
using WarrantyTracker.Models;

namespace WarrantyTracker.Services
{
    internal sealed class ProductService : BaseService<Product>
    {
        public ProductService(IDatabaseExecutor databaseExecutor) : base(databaseExecutor)
        {

        }
    }
}
