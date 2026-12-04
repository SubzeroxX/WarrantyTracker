using System;
using System.Collections.Generic;
using System.Text;
using WarrantyTracker.Models;

namespace WarrantyTracker.Services
{
    public sealed class CategoryService : BaseService<Category>
    {
        public CategoryService(IDatabaseExecutor databaseExecutor) : base(databaseExecutor)
        {
        }
    }
}
