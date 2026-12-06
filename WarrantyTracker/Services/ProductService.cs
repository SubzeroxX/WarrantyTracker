using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using WarrantyTracker.Models;

namespace WarrantyTracker.Services
{
    public class ProductService : BaseService<Product>
    {
        private readonly ProductDocumentService _productDocumentService;
        private readonly ProductImageService _productImageService;
        private readonly IService<Document> _documentService;
        private readonly IService<Models.Image> _imageService;
        private readonly IService<Category> _categoryService;
        private readonly IService<Brand> _brandService;
        public ProductService(
            IDatabaseExecutor databaseExecutor,
            ProductDocumentService productDocumentService,
            ProductImageService productImageService,
            IService<Document> documentService,
            IService<Models.Image> imageService,
            IService<Category> categoryService,
            IService<Brand> brandService
            ) : base(databaseExecutor)
        {
            _productDocumentService = productDocumentService;
            _productImageService = productImageService;
            _documentService = documentService;
            _imageService = imageService;
            _categoryService = categoryService;
            _brandService = brandService;
        }

        public override async Task<Product> CreateAsync(Product target)
        {
            var createdProduct = await base.CreateAsync(target);
            return await _databaseExecutor.ExecuteAsync(async () =>
            {
                if(target.Documents is { Count: > 0})
                    await SaveDocumentsAsync([.. target.Documents], target.Id);
                if(target.Images is { Count: > 0})
                    await SaveImagesAsync([.. target.Images], target.Id);
                return target;
            });
        }

        public override async Task<Product> UpdateAsync(Product target)
        {
            await base.UpdateAsync(target);
            return await _databaseExecutor.ExecuteAsync(async () =>
            {
                await RemoveDeletedDocumentsAsync(target);
                if (target.Documents is { Count: > 0 })
                    await SaveDocumentsAsync([.. target.Documents], target.Id);

                await RemoveDeletedImagesAsync(target);
                if (target.Images is { Count: > 0 })
                    await SaveImagesAsync([.. target.Images], target.Id);

                return target;
            });
        }

        public override async Task<bool> DeleteAsync(Product target)
        {
            if (!await base.DeleteAsync(target))
                return false;

            var remainingProducts = await GetAllAsync();
            if (!remainingProducts.Any(product => product.CategoryId == target.CategoryId))
            {
                var category = await _categoryService.GetByIdAsync(target.CategoryId);
                if (category is not null)
                    await _categoryService.DeleteAsync(category);
            }

            if (!remainingProducts.Any(product => product.BrandId == target.BrandId))
            {
                var brand = await _brandService.GetByIdAsync(target.BrandId);
                if(brand is not null)
                    await _brandService.DeleteAsync(brand);
            }

            return true;
        }

        private async Task RemoveDeletedImagesAsync(Product product)
        {
            int productId = product.Id;
            var existingLinks = await _productImageService.GetAllByConditionAsync(link => link.ProductId == productId);
            var retainedImageIds = product.Images
                .Where(image => image.Id != 0)
                .Select(image => image.Id)
                .ToHashSet();

            foreach (var removedImageLinks in existingLinks
                .Where(link => !retainedImageIds.Contains(link.ImageId))
                .GroupBy(link => link.ImageId))
            {
                int imageId = removedImageLinks.Key;
                var image = await _imageService.GetByIdAsync(imageId);
                var linksFromOtherProducts = await _productImageService.GetAllByConditionAsync(
                    link => link.ImageId == imageId && link.ProductId != productId);

                if (image is not null && linksFromOtherProducts.Count == 0)
                    File.Delete(image.FilePath);

                foreach (var link in removedImageLinks)
                    await _productImageService.UnlinkAsync(link);

                if (image is not null && linksFromOtherProducts.Count == 0)
                    await _imageService.DeleteAsync(image);
            }
        }

        private async Task RemoveDeletedDocumentsAsync(Product product)
        {
            var existingLinks = await _productDocumentService.GetAllByConditionAsync(link => link.ProductId == product.Id);
            var retainedDocumentIds = product.Documents
                .Where(document => document.Id != 0)
                .Select(document => document.Id)
                .ToHashSet();

            foreach (var removedDocumentLinks in existingLinks
                .Where(link => !retainedDocumentIds.Contains(link.DocumentId))
                .GroupBy(link => link.DocumentId))
            {
                int documentId = removedDocumentLinks.Key;
                var document = await _documentService.GetByIdAsync(documentId);
                var linksFromOtherProducts = await _productDocumentService.GetAllByConditionAsync(
                    link => link.DocumentId == documentId && link.ProductId != product.Id);

                foreach (var link in removedDocumentLinks)
                    await _productDocumentService.UnlinkAsync(link);

                if (document is not null && linksFromOtherProducts.Count == 0)
                {
                    await _documentService.DeleteAsync(document);

                    if (!string.IsNullOrWhiteSpace(document.Location))
                        File.Delete(document.Location);
                }
            }
        }

        private async Task SaveDocumentsAsync(List<Document> documents, int productId)
        {
            foreach (Document document in documents.FindAll(x =>
                !string.IsNullOrWhiteSpace(x.Name) && !string.IsNullOrWhiteSpace(x.Location)))
            {
                if (document.Id == 0 || await _documentService.GetByIdAsync(document.Id) is null)
                    await _documentService.CreateAsync(document);

                var existingLink = await _productDocumentService.GetFirstByConditionAsync(
                    link => link.ProductId == productId && link.DocumentId == document.Id);
                if (existingLink is null)
                {
                    await _productDocumentService.LinkAsync(new ProductDocument
                    {
                        ProductId = productId,
                        DocumentId = document.Id
                    });
                }
            }
        }

        private async Task SaveImagesAsync(List<Models.Image> images, int productId)
        {
            foreach (Models.Image image in images)
            {
                if(image.Id == 0 || await _imageService.GetByIdAsync(image.Id) is null)
                    await _imageService.CreateAsync(image);

                var existingLink = await _productImageService.GetFirstByConditionAsync(
                    link => link.ProductId == productId && link.ImageId == image.Id);
                if (existingLink is null)
                {
                    await _productImageService.LinkAsync(new ProductImage
                    {
                        ProductId = productId,
                        ImageId = image.Id
                    });
                }
            }
        }
    }
}
