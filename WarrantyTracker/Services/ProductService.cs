using System;
using System.Collections.Generic;
using System.Text;
using WarrantyTracker.Models;

namespace WarrantyTracker.Services
{
    public class ProductService : BaseService<Product>
    {
        public ProductService(IDatabaseExecutor databaseExecutor) : base(databaseExecutor)
        {

        }
    }
}
