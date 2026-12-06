using System;
using System.Collections.Generic;
using System.Text;
using WarrantyTracker.Models;

namespace WarrantyTracker.Services
{
    public class ProductDocumentService : BaseJoinService<ProductDocument>
    {
        private readonly DocumentService _documentService;
        public ProductDocumentService(IDatabaseExecutor databaseExecutor, DocumentService documentService) : base(databaseExecutor)
        {
            _documentService = documentService;
        }
        public async Task<List<Document>> GetDocumentsByProductIdAsync(int productId)
        {
            var links = await base.GetAllByConditionAsync(link => link.ProductId == productId);
            var documents = new List<Document>();

            foreach (var link in links)
            {
                var document = await _documentService.GetByIdAsync(link.DocumentId);
                if (document is not null)
                    documents.Add(document);
            }

            return documents;
        }
    }
}
