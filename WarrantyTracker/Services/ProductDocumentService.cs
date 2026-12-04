using System;
using System.Collections.Generic;
using System.Text;
using WarrantyTracker.Models;

namespace WarrantyTracker.Services
{
    public class ProductDocumentService : BaseJoinService<ProductDocument>
    {
        public ProductDocumentService(IDatabaseExecutor databaseExecutor) : base(databaseExecutor)
        {

        }
    }
}
