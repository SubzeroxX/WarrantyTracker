using System;
using CommunityToolkit.Mvvm.ComponentModel;
using SQLite;
namespace WarrantyTracker.Models;

public partial class Product : ObservableObject
{
    [ObservableProperty]
    [property: PrimaryKey]
    [property: AutoIncrement]
    public partial int Id { get; set; }
    [ObservableProperty]
    public partial string Name { get; set; }
    [ObservableProperty]
    public partial int BrandId { get; set; }
    [ObservableProperty]
    public partial int CategoryId { get; set; }
    [ObservableProperty]
    public partial float Latitude { get; set; }
    [ObservableProperty]
    public partial float Longitude { get; set; }
    [ObservableProperty]
    public partial string ShopAddress { get; set; }
    [ObservableProperty]
    public partial string ShopName { get; set; }
    [ObservableProperty]
    public partial DateTime DateOfPurchase { get; set; }
    [ObservableProperty]
    public partial string Note {get; set;}
    [ObservableProperty]
    public partial int WarrantyAmount { get; set; }
    [ObservableProperty]
    public partial int WarrantyTypeId { get; set; }    
}
