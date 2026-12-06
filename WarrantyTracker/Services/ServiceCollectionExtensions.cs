using System;
using System.Collections.Generic;
using System.Text;
using WarrantyTracker.Data;
using WarrantyTracker.Models;
using WarrantyTracker.Pages;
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
            services.AddSingleton<DocumentService>();
            services.AddSingleton<IService<Document>>(provider => provider.GetRequiredService<DocumentService>());
            services.AddSingleton<WarrantyTypeService>();
            services.AddSingleton<IService<WarrantyType>>(provider => provider.GetRequiredService<WarrantyTypeService>());
            services.AddSingleton<ProductService>();
            services.AddSingleton<IService<Product>>(provider => provider.GetRequiredService<ProductService>());
            services.AddSingleton<ImageService>();
            services.AddSingleton<IService<Models.Image>>(provider => provider.GetRequiredService<ImageService>());
            services.AddSingleton<ProductDocumentService>();
            services.AddSingleton<IJoinService<ProductDocument>>(provider => provider.GetRequiredService<ProductDocumentService>());
            services.AddSingleton<ProductImageService>();
            services.AddSingleton<IShopPlaceService, OpenStreetMapPlaceService>();
            services.AddTransient<DatabaseSeeder>(); //SEEDER
            return services;
        }

        public static IServiceCollection AddWarrantyPages(this IServiceCollection services)
        {
            services.AddSingleton<MainPageViewModel>();
            services.AddSingleton<MainPage>();
            services.AddTransient<DetailsPageViewModel>();
            services.AddTransient<DetailsPage>();
            services.AddTransient<EditorPageViewModel>();
            services.AddTransient<EditorPage>();
            services.AddTransient<InvoicePageViewModel>();
            services.AddTransient<InvoicePage>();
            return services;
        }
    }
}
