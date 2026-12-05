using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WarrantyTracker.Data;
using WarrantyTracker.Models;
using WarrantyTracker.Pages;
using WarrantyTracker.Services;

namespace WarrantyTracker.ViewModels;

[QueryProperty(nameof(EditedProduct), "EditedProduct")]
public partial class MainPageViewModel : ObservableObject
{
    [ObservableProperty]
    ObservableCollection<Product> products;

    [ObservableProperty]
    Product? selectedProduct;

    [ObservableProperty]
    public Product editedProduct;

    [ObservableProperty]
    string searchQuery;
    private ProductService _productService;
    private WarrantyTypeService _warrantyTypeService;
    private ProductImageService _productImageService;
    //private DatabaseSeeder _databaseSeeder; SEEDER
    public MainPageViewModel(ProductService productService, WarrantyTypeService warrantyTypeService, ProductImageService productImageService/*, DatabaseSeeder databaseSeeder*/)
    {
        _productService = productService;
        _warrantyTypeService = warrantyTypeService;
        _productImageService = productImageService;
        //_databaseSeeder = databaseSeeder; SEEDER
    }

    async partial void OnEditedProductChanged(Product value)
    {
        if (value == null)
            return;

        if (SelectedProduct != null)
        {
            Products.Remove(SelectedProduct);
            SelectedProduct = null;
            await _productService.UpdateAsync(value); // TODO: test
        }
        else
        {
            await _productService.CreateAsync(value); // TODO: test
        }
        Products.Add(value);
    }

    [RelayCommand]
    public async Task LoadAsync()
    {
        //await _databaseSeeder.SeedAsync(); SEEDER
        List<Product> products = await _productService.GetAllAsync();
        List<WarrantyType> warrantyTypes = await _warrantyTypeService.GetAllAsync();
        Products = new ObservableCollection<Product>(products);
        foreach (Product product in Products)
        {
            product.WarrantyTypeName = warrantyTypes.FirstOrDefault(w => w.Id == product.WarrantyTypeId)?.Name ?? "Unknown";
            Models.Image image = await _productImageService.GetFirstImageByProductIdAsync(product.Id);
            product.FirstImage = image.FilePath;
        }
    }

    [RelayCommand]
    public async Task ProductDetails()
    {
        if (SelectedProduct == null)
            return;

        Product productToOpen = SelectedProduct;
        SelectedProduct = null;

        // Navigate to the details page
        await Shell.Current.GoToAsync(nameof(DetailsPage), new Dictionary<string, object>
        {
            { "DisplayProduct", productToOpen }
        });
    }

    [RelayCommand]
    public async Task NewProduct()
    {
        // Navigate to the details page with a new product
        await Shell.Current.GoToAsync(nameof(EditorPage), new Dictionary<string, object>
        {
            { "Product", new Product() }
        });
    }
}
