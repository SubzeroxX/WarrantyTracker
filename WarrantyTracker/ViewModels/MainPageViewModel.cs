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
    ObservableCollection<Product> displayProducts;
    [ObservableProperty]
    ObservableCollection<Product> products;

    [ObservableProperty]
    Product? selectedProduct;

    [ObservableProperty]
    Product editedProduct;

    [ObservableProperty]
    string searchQuery;
    private ProductService _productService;
    private WarrantyTypeService _warrantyTypeService;
    private ProductImageService _productImageService;
    private DatabaseSeeder _databaseSeeder; //SEEDER
    public MainPageViewModel(ProductService productService, WarrantyTypeService warrantyTypeService, ProductImageService productImageService, DatabaseSeeder databaseSeeder)
    {
        _productService = productService;
        _warrantyTypeService = warrantyTypeService;
        _productImageService = productImageService;
        _databaseSeeder = databaseSeeder; //SEEDER
    }

    async partial void OnEditedProductChanged(Product value)
    {
        if (value == null)
            return;

        if (SelectedProduct != null)
        {
            Products.Remove(SelectedProduct);
            SelectedProduct = null;
            await _productService.UpdateAsync(value);
        }
        else
        {
            await _productService.CreateAsync(value);
        }
        Products.Add(value);
    }
    async partial void OnProductsChanged(ObservableCollection<Product> value)
    {
        DisplayProducts = new ObservableCollection<Product>(value);
    }
    async partial void OnSearchQueryChanged(string value)
    {
        DisplayProducts = new ObservableCollection<Product>(Products.Where(p => p.Name.Contains(value, StringComparison.OrdinalIgnoreCase)));
    }

    [RelayCommand]
    public async Task LoadAsync()
    {
        await _databaseSeeder.SeedAsync(); //SEEDER
        await RefreshAsync();
    }

    public async Task RefreshAsync()
    {
        List<Product> products = await _productService.GetAllAsync();
        List<WarrantyType> warrantyTypes = await _warrantyTypeService.GetAllAsync();
        foreach (Product product in products)
        {
            product.WarrantyTypeName = warrantyTypes.FirstOrDefault(w => w.Id == product.WarrantyTypeId)?.Name ?? "Unknown";
            product.WarrantyTypeInDays = warrantyTypes.FirstOrDefault(w => w.Id == product.WarrantyTypeId)?.TypeInDays ?? 0;
            Models.Image image = await _productImageService.GetFirstImageByProductIdAsync(product.Id);
            product.FirstImage = image.FilePath;
        }

        Products = new ObservableCollection<Product>(products);
    }
    [RelayCommand]
    private void HideDelete(Product? product)
    {
        if (product is not null)
            product.IsDeleteVisible = false;
    }

    [RelayCommand]
    private void ShowDelete(Product? product)
    {
        if (product is not null)
            product.IsDeleteVisible = true;
    }

    [RelayCommand]
    private async Task DeleteProduct(Product? product)
    {
        if (product is null)
            return;

        Products.Remove(product);
        DisplayProducts.Remove(product);
        await _productService.DeleteAsync(product);
    }

    [RelayCommand]
    public async Task ProductDetails(Product? product)
    {
        if (product != null)
            SelectedProduct = product;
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
        SelectedProduct = null;
        await Shell.Current.GoToAsync(nameof(EditorPage), new Dictionary<string, object>
        {
            { "Product", new Product() }
        });
    }

    [RelayCommand]
    public async Task Bills()
    {
        await Shell.Current.GoToAsync(nameof(InvoicePage));
    }
}
