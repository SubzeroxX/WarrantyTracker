using System;
using System.Collections.Generic;
using System.Text;
using WarrantyTracker.Models;

namespace WarrantyTracker.Services
{
    internal sealed class DocumentService : BaseService<Document>
    {
        public DocumentService(IDatabaseExecutor databaseExecutor) : base(databaseExecutor)
        {
        }
    }
}
