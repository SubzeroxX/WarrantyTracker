using System;
using System.Collections.Generic;
using System.Text;
using WarrantyTracker.Models;

namespace WarrantyTracker.Services
{
    public sealed class BrandService : BaseService<Brand>
    {
        public BrandService(IDatabaseExecutor databaseExecutor) : base(databaseExecutor)
        {
        }
    }
}
