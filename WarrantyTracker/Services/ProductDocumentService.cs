using System;
using System.Collections.Generic;
using System.Text;
using WarrantyTracker.Models;

namespace WarrantyTracker.Services
{
    internal class ProductDocumentService : BaseJoinService<ProductDocument>
    {
        public ProductDocumentService(IDatabaseExecutor databaseExecutor) : base(databaseExecutor)
        {

        }
    }
}
