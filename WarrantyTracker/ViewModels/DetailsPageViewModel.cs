using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WarrantyTracker.Models;
using WarrantyTracker.Pages;

namespace WarrantyTracker.ViewModels;

[QueryProperty(nameof(Product)), "Product"]
public partial class DetailsPageViewModel : ObservableObject
{
    private Product product;
    public Product Product
    {
        get { return product; }
        set { 
            product = value;
            BindingContext = product;
            OnPropertyChanged();
        }
    }
    

    public MainPageViewModel()
    {
        products = new();
    }
}
