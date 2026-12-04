using System;
using System.Collections.Generic;
using System.Text;
using WarrantyTracker.Models;

namespace WarrantyTracker.Services
{
    public class ProductImageService : BaseJoinService<ProductImage>
    {
        private readonly ImageService _imageService;
        public ProductImageService(IDatabaseExecutor databaseExecutor, ImageService imageService) : base(databaseExecutor)
        {
            _imageService = imageService;
        }

        public async Task<Models.Image> GetFirstImageByProductIdAsync(int productId)
        {
            return await _databaseExecutor.ExecuteAsync(async () =>
            {
                ProductImage? productImage = await GetFirstByConditionAsync(pi => pi.ProductId == productId);
                if (productImage == null)
                    return new() { FilePath = "" };
                Models.Image? image = await _imageService.GetByIdAsync(productImage.ImageId);
                if(image == null)
                    return new() { FilePath = "" };
                return image;
            });
        }

        public async Task<List<Models.Image>> GetImagesByProductIdAsync(int productId)
        {
            return await _databaseExecutor.ExecuteAsync(async () =>
            {
                List<ProductImage> productImages = await GetAllByConditionAsync(pi => pi.ProductId == productId);
                List<Models.Image> images = new();
                foreach (var productImage in productImages)
                {
                    Models.Image? image = await _imageService.GetByIdAsync(productImage.ImageId);
                    if (image != null)
                        images.Add(image);
                }
                return images;
            });
        }
    }
}
