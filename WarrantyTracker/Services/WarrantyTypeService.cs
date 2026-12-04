using System;
using System.Collections.Generic;
using System.Text;
using WarrantyTracker.Models;

namespace WarrantyTracker.Services
{
    internal sealed class WarrantyTypeService : BaseService<WarrantyType>
    {
        public WarrantyTypeService(IDatabaseExecutor databaseExecutor) : base(databaseExecutor)
        {
        }
    }
}
