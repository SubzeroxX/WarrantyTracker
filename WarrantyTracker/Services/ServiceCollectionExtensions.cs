using System;
using System.Collections.Generic;
using System.Text;
using WarrantyTracker.Models;
using WarrantyTracker.ViewModels;

namespace WarrantyTracker.Services
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddDatabaseExecutor(this IServiceCollection services)
        {
            services.AddSingleton<SQLiteDatabaseExecutor>();
            services.AddSingleton<IDatabaseExecutor>(provider => provider.GetRequiredService<SQLiteDatabaseExecutor>());
            return services;
        }
        public static IServiceCollection AddWarrantyServices(this IServiceCollection services)
        {
            services.AddSingleton<IService<Brand>, BrandService>();
            services.AddSingleton<IService<Category>, CategoryService>();
            services.AddSingleton<IService<Document>, DocumentService>();
            services.AddSingleton<IService<Product>, ProductService>();
            services.AddSingleton<IJoinService<ProductDocument>, ProductDocumentService>();
            services.AddSingleton<IJoinService<ProductImage>, ProductImageService>();
            services.AddSingleton<IService<WarrantyType>, WarrantyTypeService>();
            return services;
        }

        public static IServiceCollection AddWarrantyPages(this IServiceCollection services)
        {
            services.AddSingleton<MainPageViewModel>();
            services.AddSingleton<MainPage>();
            return services;
        }
    }
}
