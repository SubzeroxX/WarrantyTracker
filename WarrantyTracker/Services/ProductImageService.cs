using System;
using System.Collections.Generic;
using System.Text;
using WarrantyTracker.Models;

namespace WarrantyTracker.Services
{
    internal class ProductImageService : BaseJoinService<ProductImage>
    {
        public ProductImageService(IDatabaseExecutor databaseExecutor) : base(databaseExecutor)
        {
        }
    }
}
