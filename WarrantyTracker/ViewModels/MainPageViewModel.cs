using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WarrantyTracker.Models;
using WarrantyTracker.Pages;

namespace WarrantyTracker.ViewModels;

public partial class MainPageViewModel : ObservableObject
{
    [ObservableProperty]
    ObservableCollection<Product> products;

    [ObservableProperty]
    Product selectedProduct;
    
    [ObservableProperty]
    Product editedProduct;

    [ObservableProperty]
    string searchQuery;

    public MainPageViewModel()
    {
        products = new();
    }

    [RelayCommand]
    public async Task ProductDetails(Product? product)
    {
        if (selectedProduct == null)
            return;

        // Navigate to the details page
        await Shell.Current.GoToAsync(nameof(DetailsPage), new Dictionary<string, object>
        {
            { "Product", product }
        });
    }
}
